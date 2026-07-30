namespace EthernetCameraClient;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        mainLayout = new TableLayoutPanel();
        controlsPanel = new TableLayoutPanel();
        hostLabel = new Label();
        hostTextBox = new TextBox();
        portLabel = new Label();
        portNumericUpDown = new NumericUpDown();
        pathLabel = new Label();
        pathTextBox = new TextBox();
        intervalLabel = new Label();
        intervalNumericUpDown = new NumericUpDown();
        timeoutLabel = new Label();
        timeoutNumericUpDown = new NumericUpDown();
        startButton = new Button();
        stopButton = new Button();
        captureButton = new Button();
        endpointLabel = new Label();
        endpointValueLabel = new Label();
        cameraPictureBox = new PictureBox();
        statusStrip = new StatusStrip();
        connectionStatusLabel = new ToolStripStatusLabel();
        statusSeparatorLabel = new ToolStripStatusLabel();
        frameStatusLabel = new ToolStripStatusLabel();
        lastFrameLabel = new ToolStripStatusLabel();
        mainLayout.SuspendLayout();
        controlsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)portNumericUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)intervalNumericUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)timeoutNumericUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cameraPictureBox).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(controlsPanel, 0, 0);
        mainLayout.Controls.Add(cameraPictureBox, 0, 1);
        mainLayout.Controls.Add(statusStrip, 0, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.Size = new Size(1100, 720);
        mainLayout.TabIndex = 0;
        // 
        // controlsPanel
        // 
        controlsPanel.AutoSize = true;
        controlsPanel.BackColor = SystemColors.Control;
        controlsPanel.ColumnCount = 13;
        controlsPanel.ColumnStyles.Add(new ColumnStyle());
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle());
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle());
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle());
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle());
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle());
        controlsPanel.ColumnStyles.Add(new ColumnStyle());
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        controlsPanel.Controls.Add(hostLabel, 0, 0);
        controlsPanel.Controls.Add(hostTextBox, 1, 0);
        controlsPanel.Controls.Add(portLabel, 2, 0);
        controlsPanel.Controls.Add(portNumericUpDown, 3, 0);
        controlsPanel.Controls.Add(pathLabel, 4, 0);
        controlsPanel.Controls.Add(pathTextBox, 5, 0);
        controlsPanel.Controls.Add(intervalLabel, 6, 0);
        controlsPanel.Controls.Add(intervalNumericUpDown, 7, 0);
        controlsPanel.Controls.Add(timeoutLabel, 8, 0);
        controlsPanel.Controls.Add(timeoutNumericUpDown, 9, 0);
        controlsPanel.Controls.Add(startButton, 10, 0);
        controlsPanel.Controls.Add(stopButton, 11, 0);
        controlsPanel.Controls.Add(captureButton, 12, 0);
        controlsPanel.Controls.Add(endpointLabel, 0, 1);
        controlsPanel.Controls.Add(endpointValueLabel, 1, 1);
        controlsPanel.Dock = DockStyle.Fill;
        controlsPanel.Location = new Point(0, 0);
        controlsPanel.Margin = new Padding(0);
        controlsPanel.Name = "controlsPanel";
        controlsPanel.Padding = new Padding(12, 10, 12, 10);
        controlsPanel.RowCount = 2;
        controlsPanel.RowStyles.Add(new RowStyle());
        controlsPanel.RowStyles.Add(new RowStyle());
        controlsPanel.Size = new Size(1100, 72);
        controlsPanel.TabIndex = 0;
        // 
        // hostLabel
        // 
        hostLabel.Anchor = AnchorStyles.Left;
        hostLabel.AutoSize = true;
        hostLabel.Location = new Point(15, 18);
        hostLabel.Name = "hostLabel";
        hostLabel.Size = new Size(43, 15);
        hostLabel.TabIndex = 0;
        hostLabel.Text = "Pi host";
        // 
        // hostTextBox
        // 
        hostTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        hostTextBox.Location = new Point(76, 14);
        hostTextBox.Name = "hostTextBox";
        hostTextBox.Size = new Size(174, 23);
        hostTextBox.TabIndex = 1;
        hostTextBox.Text = "raspberrypi.local";
        hostTextBox.TextChanged += SettingsChanged;
        // 
        // portLabel
        // 
        portLabel.Anchor = AnchorStyles.Left;
        portLabel.AutoSize = true;
        portLabel.Location = new Point(256, 18);
        portLabel.Name = "portLabel";
        portLabel.Size = new Size(29, 15);
        portLabel.TabIndex = 2;
        portLabel.Text = "Port";
        // 
        // portNumericUpDown
        // 
        portNumericUpDown.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        portNumericUpDown.Location = new Point(291, 14);
        portNumericUpDown.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        portNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        portNumericUpDown.Name = "portNumericUpDown";
        portNumericUpDown.Size = new Size(74, 23);
        portNumericUpDown.TabIndex = 3;
        portNumericUpDown.Value = new decimal(new int[] { 5001, 0, 0, 0 });
        portNumericUpDown.ValueChanged += SettingsChanged;
        // 
        // pathLabel
        // 
        pathLabel.Anchor = AnchorStyles.Left;
        pathLabel.AutoSize = true;
        pathLabel.Location = new Point(371, 18);
        pathLabel.Name = "pathLabel";
        pathLabel.Size = new Size(31, 15);
        pathLabel.TabIndex = 4;
        pathLabel.Text = "Command";
        // 
        // pathTextBox
        // 
        pathTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pathTextBox.Location = new Point(408, 14);
        pathTextBox.Name = "pathTextBox";
        pathTextBox.Size = new Size(134, 23);
        pathTextBox.TabIndex = 5;
        pathTextBox.Text = "FRAME";
        pathTextBox.TextChanged += SettingsChanged;
        // 
        // intervalLabel
        // 
        intervalLabel.Anchor = AnchorStyles.Left;
        intervalLabel.AutoSize = true;
        intervalLabel.Location = new Point(548, 18);
        intervalLabel.Name = "intervalLabel";
        intervalLabel.Size = new Size(65, 15);
        intervalLabel.TabIndex = 6;
        intervalLabel.Text = "Interval ms";
        // 
        // intervalNumericUpDown
        // 
        intervalNumericUpDown.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        intervalNumericUpDown.Increment = new decimal(new int[] { 50, 0, 0, 0 });
        intervalNumericUpDown.Location = new Point(619, 14);
        intervalNumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        intervalNumericUpDown.Minimum = new decimal(new int[] { 33, 0, 0, 0 });
        intervalNumericUpDown.Name = "intervalNumericUpDown";
        intervalNumericUpDown.Size = new Size(84, 23);
        intervalNumericUpDown.TabIndex = 7;
        intervalNumericUpDown.Value = new decimal(new int[] { 200, 0, 0, 0 });
        intervalNumericUpDown.ValueChanged += SettingsChanged;
        // 
        // timeoutLabel
        // 
        timeoutLabel.Anchor = AnchorStyles.Left;
        timeoutLabel.AutoSize = true;
        timeoutLabel.Location = new Point(709, 18);
        timeoutLabel.Name = "timeoutLabel";
        timeoutLabel.Size = new Size(70, 15);
        timeoutLabel.TabIndex = 8;
        timeoutLabel.Text = "Timeout ms";
        // 
        // timeoutNumericUpDown
        // 
        timeoutNumericUpDown.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        timeoutNumericUpDown.Increment = new decimal(new int[] { 500, 0, 0, 0 });
        timeoutNumericUpDown.Location = new Point(785, 14);
        timeoutNumericUpDown.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
        timeoutNumericUpDown.Minimum = new decimal(new int[] { 500, 0, 0, 0 });
        timeoutNumericUpDown.Name = "timeoutNumericUpDown";
        timeoutNumericUpDown.Size = new Size(84, 23);
        timeoutNumericUpDown.TabIndex = 9;
        timeoutNumericUpDown.Value = new decimal(new int[] { 3000, 0, 0, 0 });
        timeoutNumericUpDown.ValueChanged += SettingsChanged;
        // 
        // startButton
        // 
        startButton.Anchor = AnchorStyles.Left;
        startButton.AutoSize = true;
        startButton.Location = new Point(875, 13);
        startButton.Name = "startButton";
        startButton.Size = new Size(58, 25);
        startButton.TabIndex = 10;
        startButton.Text = "Start";
        startButton.UseVisualStyleBackColor = true;
        startButton.Click += StartButton_Click;
        // 
        // stopButton
        // 
        stopButton.Anchor = AnchorStyles.Left;
        stopButton.AutoSize = true;
        stopButton.Enabled = false;
        stopButton.Location = new Point(939, 13);
        stopButton.Name = "stopButton";
        stopButton.Size = new Size(57, 25);
        stopButton.TabIndex = 11;
        stopButton.Text = "Stop";
        stopButton.UseVisualStyleBackColor = true;
        stopButton.Click += StopButton_Click;
        // 
        // captureButton
        // 
        captureButton.Anchor = AnchorStyles.Left;
        captureButton.AutoSize = true;
        captureButton.Location = new Point(1002, 13);
        captureButton.Name = "captureButton";
        captureButton.Size = new Size(78, 25);
        captureButton.TabIndex = 12;
        captureButton.Text = "Get frame";
        captureButton.UseVisualStyleBackColor = true;
        captureButton.Click += CaptureButton_Click;
        // 
        // endpointLabel
        // 
        endpointLabel.Anchor = AnchorStyles.Left;
        endpointLabel.AutoSize = true;
        endpointLabel.Location = new Point(15, 44);
        endpointLabel.Name = "endpointLabel";
        endpointLabel.Size = new Size(55, 15);
        endpointLabel.TabIndex = 13;
        endpointLabel.Text = "Endpoint";
        // 
        // endpointValueLabel
        // 
        endpointValueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        endpointValueLabel.AutoEllipsis = true;
        controlsPanel.SetColumnSpan(endpointValueLabel, 12);
        endpointValueLabel.Location = new Point(76, 41);
        endpointValueLabel.Name = "endpointValueLabel";
        endpointValueLabel.Size = new Size(1009, 21);
        endpointValueLabel.TabIndex = 14;
        endpointValueLabel.Text = "tcp://raspberrypi.local:5001 | command: FRAME";
        endpointValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cameraPictureBox
        // 
        cameraPictureBox.BackColor = Color.Black;
        cameraPictureBox.BorderStyle = BorderStyle.FixedSingle;
        cameraPictureBox.Dock = DockStyle.Fill;
        cameraPictureBox.Location = new Point(12, 84);
        cameraPictureBox.Margin = new Padding(12);
        cameraPictureBox.Name = "cameraPictureBox";
        cameraPictureBox.Size = new Size(1076, 602);
        cameraPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        cameraPictureBox.TabIndex = 1;
        cameraPictureBox.TabStop = false;
        cameraPictureBox.Click += cameraPictureBox_Click;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { connectionStatusLabel, statusSeparatorLabel, frameStatusLabel, lastFrameLabel });
        statusStrip.Location = new Point(0, 698);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1100, 22);
        statusStrip.TabIndex = 2;
        statusStrip.Text = "statusStrip";
        // 
        // connectionStatusLabel
        // 
        connectionStatusLabel.Name = "connectionStatusLabel";
        connectionStatusLabel.Size = new Size(39, 17);
        connectionStatusLabel.Text = "Ready";
        // 
        // statusSeparatorLabel
        // 
        statusSeparatorLabel.Name = "statusSeparatorLabel";
        statusSeparatorLabel.Size = new Size(10, 17);
        statusSeparatorLabel.Text = "|";
        // 
        // frameStatusLabel
        // 
        frameStatusLabel.Name = "frameStatusLabel";
        frameStatusLabel.Size = new Size(57, 17);
        frameStatusLabel.Text = "Frames: 0";
        // 
        // lastFrameLabel
        // 
        lastFrameLabel.Name = "lastFrameLabel";
        lastFrameLabel.Size = new Size(78, 17);
        lastFrameLabel.Text = "Last frame: --";
        // 
        // MainForm
        // 
        AcceptButton = startButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 720);
        Controls.Add(mainLayout);
        MinimumSize = new Size(1080, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ethernet Camera Client";
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        controlsPanel.ResumeLayout(false);
        controlsPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)portNumericUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)intervalNumericUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)timeoutNumericUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)cameraPictureBox).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel mainLayout;
    private TableLayoutPanel controlsPanel;
    private Label hostLabel;
    private TextBox hostTextBox;
    private Label portLabel;
    private NumericUpDown portNumericUpDown;
    private Label pathLabel;
    private TextBox pathTextBox;
    private Label intervalLabel;
    private NumericUpDown intervalNumericUpDown;
    private Label timeoutLabel;
    private NumericUpDown timeoutNumericUpDown;
    private Button startButton;
    private Button stopButton;
    private Button captureButton;
    private Label endpointLabel;
    private Label endpointValueLabel;
    private PictureBox cameraPictureBox;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel connectionStatusLabel;
    private ToolStripStatusLabel statusSeparatorLabel;
    private ToolStripStatusLabel frameStatusLabel;
    private ToolStripStatusLabel lastFrameLabel;
}
