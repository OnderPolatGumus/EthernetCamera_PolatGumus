using System.Diagnostics;
using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text;

namespace EthernetCameraClient;

public partial class MainForm : Form
{
    private const int LengthPrefixBytes = 4;
    private const int MaxFrameBytes = 20 * 1024 * 1024;

    private CancellationTokenSource? _streamCancellation;
    private int _frameCount;
    private DateTimeOffset? _lastFrameAt;

    public MainForm()
    {
        InitializeComponent();
        SetStreamingState(false);
        UpdateEndpointPreview();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _streamCancellation?.Cancel();
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            {
                _streamCancellation?.Cancel();
                _streamCancellation?.Dispose();
                cameraPictureBox.Image?.Dispose();
                components?.Dispose();
            }

        base.Dispose(disposing);
    }

    private async void StartButton_Click(object? sender, EventArgs e)
    {
        if (_streamCancellation is not null)
        {
            return;
        }

        if (!TryReadSettings(out var settings, out var error))
        {
            SetStatus(error, isError: true);
            return;
        }

        _frameCount = 0;
        _lastFrameAt = null;
        _streamCancellation = new CancellationTokenSource();
        SetStreamingState(true);
        SetStatus($"Requesting TCP frames from {settings.Host}:{settings.Port}");

        try
        {
            await RunFrameLoopAsync(settings, _streamCancellation.Token);
        }
        catch (OperationCanceledException)
        {
            // Normal when the user presses Stop or closes the form.
        }
        finally
        {
            _streamCancellation?.Dispose();
            _streamCancellation = null;
            SetStreamingState(false);
            SetStatus("Stopped");
        }
    }

    private void StopButton_Click(object? sender, EventArgs e)
    {
        _streamCancellation?.Cancel();
        SetStatus("Stopping...");
    }

    private async void CaptureButton_Click(object? sender, EventArgs e)
    {
        if (!TryReadSettings(out var settings, out var error))
        {
            SetStatus(error, isError: true);
            return;
        }

        captureButton.Enabled = false;
        SetStatus($"Requesting one TCP frame from {settings.Host}:{settings.Port}");

        try
        {
            using var cancellation = new CancellationTokenSource();
            var frame = await RequestFrameAsync(settings, cancellation.Token);
            ShowFrame(frame);
            SetStatus("Single frame received");
        }
        catch (OperationCanceledException)
        {
            SetStatus("Single frame request canceled", isError: true);
        }
        catch (Exception ex)
        {
            SetStatus($"Frame request failed: {ex.Message}", isError: true);
        }
        finally
        {
            captureButton.Enabled = _streamCancellation is null;
        }
    }

    private void SettingsChanged(object? sender, EventArgs e)
    {
        UpdateEndpointPreview();
    }

    private async Task RunFrameLoopAsync(CameraRequestSettings settings, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                SetStatus($"Opening TCP stream to {settings.Host}:{settings.Port}");

                using var client = new TcpClient
                {
                    NoDelay = true
                };

                using (var connectCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
                {
                    connectCancellation.CancelAfter(settings.RequestTimeout);
                    await client.ConnectAsync(settings.Host, settings.Port, connectCancellation.Token)
                        .ConfigureAwait(false);
                }

                await using var networkStream = client.GetStream();
                SetStatus($"TCP stream open: {settings.Host}:{settings.Port}");

                while (!cancellationToken.IsCancellationRequested)
                {
                    var frameTimer = Stopwatch.StartNew();
                    var frame = await RequestFrameOverStreamAsync(settings, networkStream, cancellationToken)
                        .ConfigureAwait(false);
                    ShowFrame(frame);

                    var remainingDelay = settings.PollInterval - frameTimer.Elapsed;
                    if (remainingDelay > TimeSpan.Zero)
                    {
                        await Task.Delay(remainingDelay, cancellationToken).ConfigureAwait(false);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                SetStatus($"TCP stream failed: {ex.Message}. Reconnecting...", isError: true);
                await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static async Task<CameraFrame> RequestFrameAsync(CameraRequestSettings settings, CancellationToken cancellationToken)
    {
        using var timeoutCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCancellation.CancelAfter(settings.RequestTimeout);

        using var client = new TcpClient
        {
            NoDelay = true
        };

        await client.ConnectAsync(settings.Host, settings.Port, timeoutCancellation.Token)
            .ConfigureAwait(false);

        await using var networkStream = client.GetStream();
        return await RequestFrameOverStreamAsync(settings, networkStream, timeoutCancellation.Token)
            .ConfigureAwait(false);
    }

    private static async Task<CameraFrame> RequestFrameOverStreamAsync(
        CameraRequestSettings settings,
        NetworkStream networkStream,
        CancellationToken cancellationToken)
    {
        using var timeoutCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCancellation.CancelAfter(settings.RequestTimeout);

        var commandBytes = Encoding.ASCII.GetBytes(settings.Command + "\n");
        await networkStream.WriteAsync(commandBytes, timeoutCancellation.Token)
            .ConfigureAwait(false);
        await networkStream.FlushAsync(timeoutCancellation.Token).ConfigureAwait(false);

        var lengthBuffer = new byte[LengthPrefixBytes];
        await ReadExactlyAsync(networkStream, lengthBuffer, timeoutCancellation.Token).ConfigureAwait(false);

        var frameLength = BinaryPrimitives.ReadInt32BigEndian(lengthBuffer);
        if (frameLength <= 0)
        {
            throw new InvalidOperationException($"Camera server returned invalid frame length: {frameLength}.");
        }

        if (frameLength > MaxFrameBytes)
        {
            throw new InvalidOperationException($"Camera frame is too large: {frameLength:N0} bytes.");
        }

        var bytes = new byte[frameLength];
        await ReadExactlyAsync(networkStream, bytes, timeoutCancellation.Token).ConfigureAwait(false);

        using var imageStream = new MemoryStream(bytes);
        using var image = Image.FromStream(imageStream, useEmbeddedColorManagement: false, validateImageData: true);
        return new CameraFrame(new Bitmap(image), bytes.Length, "image/jpeg over TCP");
    }

    private static async Task ReadExactlyAsync(NetworkStream stream, Memory<byte> buffer, CancellationToken cancellationToken)
    {
        while (!buffer.IsEmpty)
        {
            var bytesRead = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
            if (bytesRead == 0)
            {
                throw new EndOfStreamException("Camera server closed the TCP connection before the full frame was received.");
            }

            buffer = buffer[bytesRead..];
        }
    }

    private bool TryReadSettings(out CameraRequestSettings settings, out string error)
    {
        settings = default;
        error = string.Empty;

        var host = hostTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(host))
        {
            error = "Enter the Raspberry Pi IP address or host name.";
            return false;
        }

        if (host.Contains("://", StringComparison.Ordinal))
        {
            error = "Enter only the host/IP in the address box, for example raspberrypi.local or 192.168.1.50.";
            return false;
        }

        var command = NormalizeCommand(pathTextBox.Text);
        if (string.IsNullOrWhiteSpace(command))
        {
            error = "Enter the TCP command to request a camera frame, for example FRAME.";
            return false;
        }

        if (command.Contains('\r') || command.Contains('\n'))
        {
            error = "The TCP command cannot contain a new line.";
            return false;
        }

        settings = new CameraRequestSettings(
            host,
            (int)portNumericUpDown.Value,
            command,
            TimeSpan.FromMilliseconds((double)intervalNumericUpDown.Value),
            TimeSpan.FromMilliseconds((double)timeoutNumericUpDown.Value));
        return true;
    }

    private void UpdateEndpointPreview()
    {
        if (TryReadSettings(out var settings, out var error))
        {
            endpointValueLabel.ForeColor = SystemColors.ControlText;
            endpointValueLabel.Text = $"tcp://{settings.Host}:{settings.Port} | command: {settings.Command} | response: 4-byte length + JPEG bytes";
            return;
        }

        endpointValueLabel.ForeColor = Color.Firebrick;
        endpointValueLabel.Text = error;
    }

    private static string NormalizeCommand(string value)
    {
        var command = value.Trim();
        if (string.IsNullOrWhiteSpace(command))
        {
            return "FRAME";
        }

        return command;
    }

    private void ShowFrame(CameraFrame frame)
    {
        if (IsDisposed)
        {
            frame.Image.Dispose();
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(() => ShowFrame(frame));
            }
            catch (InvalidOperationException)
            {
                frame.Image.Dispose();
            }

            return;
        }

        var previousImage = cameraPictureBox.Image;
        cameraPictureBox.Image = frame.Image;
        previousImage?.Dispose();

        _frameCount++;
        _lastFrameAt = DateTimeOffset.Now;
        frameStatusLabel.Text = $"Frames: {_frameCount} | Last: {frame.Bytes:N0} bytes | {frame.ContentType}";
        lastFrameLabel.Text = $"Last frame: {_lastFrameAt:HH:mm:ss}";
        SetStatus("Receiving TCP frames");
    }

    private void SetStatus(string text, bool isError = false)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(() => SetStatus(text, isError));
            }
            catch (InvalidOperationException)
            {
                // Form is closing.
            }

            return;
        }

        connectionStatusLabel.Text = text;
        connectionStatusLabel.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }

    private void SetStreamingState(bool isStreaming)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(() => SetStreamingState(isStreaming));
            }
            catch (InvalidOperationException)
            {
                // Form is closing.
            }

            return;
        }

        startButton.Enabled = !isStreaming;
        captureButton.Enabled = !isStreaming;
        stopButton.Enabled = isStreaming;
        hostTextBox.Enabled = !isStreaming;
        portNumericUpDown.Enabled = !isStreaming;
        pathTextBox.Enabled = !isStreaming;
        intervalNumericUpDown.Enabled = !isStreaming;
        timeoutNumericUpDown.Enabled = !isStreaming;
    }

    private void cameraPictureBox_Click(object sender, EventArgs e)
    {

    }

    private readonly record struct CameraRequestSettings(
        string Host,
        int Port,
        string Command,
        TimeSpan PollInterval,
        TimeSpan RequestTimeout);

    private sealed record CameraFrame(Bitmap Image, int Bytes, string ContentType);
}
