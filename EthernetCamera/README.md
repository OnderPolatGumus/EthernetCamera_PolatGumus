# Ethernet Camera

Part 1 is a Windows Forms camera client written in C# for Visual Studio and .NET.

## Expected Raspberry Pi TCP server

The client requests JPEG frames over Ethernet with a plain TCP socket.

```text
PC -> RPi: FRAME\n
RPi -> PC: 4-byte big-endian JPEG length
RPi -> PC: JPEG bytes
```

The streaming mode keeps one TCP connection open and repeats the same request/response sequence on that connection.

Defaults:

- Host: `raspberrypi.local`
- Port: `5001`
- Command: `FRAME`
- Poll interval: `200 ms`

Part 2 can be a small Raspberry Pi OS TCP server that listens on port `5001`, waits for `FRAME\n`, captures a camera frame, then returns the 4-byte length prefix followed by the JPEG bytes.

The Part 2 server is in `rpi/camera_tcp_server.py`.

## Run

Open `EthernetCamera.sln` in Visual Studio, or run:

```powershell
dotnet run --project .\src\EthernetCameraClient\EthernetCameraClient.csproj
```

Set the Raspberry Pi IP/host, port, and command, then use **Get frame** for one snapshot or **Start** for continuous polling.

## Raspberry Pi

Run the TCP camera server on Raspberry Pi OS:

```bash
python3 rpi/camera_tcp_server.py --port 5001
```

Find the Raspberry Pi IP:

```bash
hostname -I
ip -4 addr show eth0
```

Probe the TCP server from the PC:

```powershell
python .\tools\tcp_frame_probe.py --host <raspberry-pi-ip> --port 5001 --output test-frame.jpg
```

## Speed Tips

- Lower the Windows client poll interval. For example, `50 ms` is about 20 requests/second if the camera and network can keep up.
- Reduce frame size on the Raspberry Pi, for example `--width 640 --height 480`.
- Lower JPEG quality, for example `--quality 70`.
- If the Raspberry Pi reports camera buffer errors, increase `--min-frame-ms`, for example `--min-frame-ms 80`.
- Use a wired Ethernet link and the Raspberry Pi Ethernet IP, not Wi-Fi, when possible.
- Keep the TCP server and client on the same subnet to avoid router/firewall overhead.
