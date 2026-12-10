using System.IO.Ports;
using System.Net.Sockets;
using System.Text;

namespace TJBX.TestSender;

internal sealed class MainForm : Form
{
    private readonly ComboBox _linkCombo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
    private readonly ComboBox _portCombo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly ComboBox _baudCombo = new() { Width = 90 };
    private readonly Button _refreshButton = new() { Text = "Segarkan", AutoSize = true };
    private readonly Button _openButton = new() { Text = "Buka port", AutoSize = true };
    private readonly Label _statusLabel = new() { AutoSize = true, Text = "Port tertutup", Padding = new Padding(8, 6, 0, 0) };

    // $000 — dalam bus (screen 2)
    private readonly CheckBox _indoorEnabled = new() { Text = "Kirim", Checked = true, AutoSize = true };
    private readonly CheckBox _indoorStaticEnabled = new() { Text = "Statis", Checked = false, AutoSize = true };
    private readonly ComboBox _indoorStaticColor = ColorCombo();
    private readonly TextBox _indoorStaticText = new() { Text = "" };
    private readonly ComboBox _indoorColor = ColorCombo();
    private readonly TextBox _indoorText = new() { Text = "Menuju Blok M" };

    // $100 — samping (screen 3 & 4)
    private readonly CheckBox _sideEnabled = new() { Text = "Kirim", Checked = true, AutoSize = true };
    private readonly CheckBox _sideStaticEnabled = new() { Text = "Statis", Checked = false, AutoSize = true };
    private readonly ComboBox _sideStaticColor = ColorCombo();
    private readonly TextBox _sideStaticText = new() { Text = "1K|" };
    private readonly ComboBox _sideDynamicColor = ColorCombo();
    private readonly TextBox _sideDynamicText = new() { Text = "Cibubur - Blok M" };

    // $200 — depan (screen 1)
    private readonly CheckBox _frontEnabled = new() { Text = "Kirim", Checked = true, AutoSize = true };
    private readonly CheckBox _frontStaticEnabled = new() { Text = "Statis", Checked = false, AutoSize = true };
    private readonly ComboBox _frontStaticColor = ColorCombo();
    private readonly TextBox _frontStaticText = new() { Text = "1K|" };
    private readonly ComboBox _frontDynamicColor = ColorCombo();
    private readonly TextBox _frontDynamicText = new() { Text = "Cibubur - Blok M" };

    private readonly TextBox _preview = new() { Multiline = true, ReadOnly = true, WordWrap = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, Font = new Font(FontFamily.GenericMonospace, 10f) };
    private readonly Button _sendButton = new() { Text = "Kirim", AutoSize = true, Enabled = false };
    private readonly TextBox _log = new() { Multiline = true, ReadOnly = true, WordWrap = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, Font = new Font(FontFamily.GenericMonospace, 9f) };

    private SerialPort? _port;
    private TcpClient? _tcp;

    public MainForm()
    {
        Text = "Pengirim Serial TJBX";
        ClientSize = new Size(760, 720);
        MinimumSize = new Size(680, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9f);

        _linkCombo.Items.AddRange(new object[] { "Langsung ke TJBX", "Port serial" });
        _linkCombo.SelectedIndex = 0;
        _linkCombo.SelectedIndexChanged += (_, _) => UpdateLinkMode();
        _baudCombo.Items.AddRange(new object[] { "2400", "4800", "9600", "19200", "38400", "57600", "115200" });
        _baudCombo.Text = "2400";

        Controls.Add(BuildLog());
        Controls.Add(BuildPreview());
        Controls.Add(BuildChannels());
        Controls.Add(BuildConnection());

        WirePreviewUpdates();
        _refreshButton.Click += (_, _) => RefreshPorts();
        _openButton.Click += (_, _) => TogglePort();
        _sendButton.Click += (_, _) => SendPreview();
        FormClosing += (_, _) => ClosePort();

        RefreshPorts();
        UpdateLinkMode();
        UpdatePreview();
    }

    private bool DirectLink => _linkCombo.SelectedIndex == 0;

    private Control BuildConnection()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(12, 12, 12, 4),
            WrapContents = false
        };
        panel.Controls.Add(new Label { Text = "Sambungan", AutoSize = true, Padding = new Padding(0, 6, 8, 0) });
        panel.Controls.Add(_linkCombo);
        panel.Controls.Add(new Label { Text = "Port", AutoSize = true, Padding = new Padding(8, 6, 0, 0) });
        panel.Controls.Add(_portCombo);
        panel.Controls.Add(_refreshButton);
        panel.Controls.Add(new Label { Text = "Baud", AutoSize = true, Padding = new Padding(12, 6, 0, 0) });
        panel.Controls.Add(_baudCombo);
        panel.Controls.Add(_openButton);
        panel.Controls.Add(_statusLabel);
        return panel;
    }

    private Control BuildChannels()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            Padding = new Padding(12, 0, 12, 0),
            RowCount = 3
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.Controls.Add(BuildChannel("$000  dalam bus (screen 2)", "BTID $000. Teks halte atau informasi penumpang.", _indoorEnabled, _indoorStaticEnabled, _indoorStaticColor, _indoorStaticText, _indoorColor, _indoorText), 0, 0);
        panel.Controls.Add(BuildChannel("$100  samping (screen 3 & 4)", "BTID $100. Dua panel samping menerima kanal ini.", _sideEnabled, _sideStaticEnabled, _sideStaticColor, _sideStaticText, _sideDynamicColor, _sideDynamicText), 0, 1);
        panel.Controls.Add(BuildChannel("$200  depan (screen 1)", "BTID $200. Panel depan 128\u00d732.", _frontEnabled, _frontStaticEnabled, _frontStaticColor, _frontStaticText, _frontDynamicColor, _frontDynamicText), 0, 2);
        return panel;
    }

    private static Control BuildChannel(string title, string hint, CheckBox enabled, CheckBox staticEnabled, ComboBox staticColor, TextBox staticText, ComboBox dynamicColor, TextBox dynamicText)
    {
        var group = new GroupBox { Text = title, Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(10) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        staticText.Dock = DockStyle.Fill;
        dynamicText.Dock = DockStyle.Fill;

        // Row 0: static (optional)
        layout.Controls.Add(enabled, 0, 0);
        layout.Controls.Add(staticEnabled, 1, 0);
        layout.Controls.Add(staticColor, 2, 0);
        layout.Controls.Add(staticText, 3, 0);
        layout.SetColumnSpan(staticText, 2);

        // Row 1: dynamic (main text)
        layout.Controls.Add(new Label { Text = "Bergerak", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, 1, 1);
        layout.Controls.Add(dynamicColor, 2, 1);
        layout.Controls.Add(dynamicText, 3, 1);
        layout.SetColumnSpan(dynamicText, 2);

        // Row 2: hint
        var hintLabel = new Label { Text = hint, AutoSize = true, MaximumSize = new Size(680, 0), Padding = new Padding(0, 4, 0, 0) };
        layout.Controls.Add(hintLabel, 0, 2);
        layout.SetColumnSpan(hintLabel, 5);

        // Toggle static fields enabled state
        staticEnabled.CheckedChanged += (_, _) =>
        {
            staticColor.Enabled = staticEnabled.Checked;
            staticText.Enabled = staticEnabled.Checked;
        };
        staticColor.Enabled = staticEnabled.Checked;
        staticText.Enabled = staticEnabled.Checked;

        group.Controls.Add(layout);
        return group;
    }

    private Control BuildPreview()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 132,
            ColumnCount = 1,
            Padding = new Padding(12, 4, 12, 4)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var header = new Label
        {
            Text = "Pratinjau yang dikirim. Setiap pesan diakhiri %.",
            AutoSize = true,
            Padding = new Padding(0, 0, 0, 4)
        };
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        buttons.Controls.Add(_sendButton);
        panel.Controls.Add(header, 0, 0);
        panel.Controls.Add(_preview, 0, 1);
        panel.Controls.Add(buttons, 0, 2);
        return panel;
    }

    private Control BuildLog()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            Padding = new Padding(12, 0, 12, 12)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label { Text = "Log", AutoSize = true }, 0, 0);
        panel.Controls.Add(_log, 0, 1);
        return panel;
    }

    private void WirePreviewUpdates()
    {
        void Watch(Control control)
        {
            if (control is TextBox textBox)
            {
                textBox.TextChanged += (_, _) => UpdatePreview();
            }
            else if (control is ComboBox combo)
            {
                combo.SelectedIndexChanged += (_, _) => UpdatePreview();
            }
            else if (control is CheckBox check)
            {
                check.CheckedChanged += (_, _) => UpdatePreview();
            }
        }

        Watch(_indoorEnabled);
        Watch(_indoorStaticEnabled);
        Watch(_indoorStaticColor);
        Watch(_indoorStaticText);
        Watch(_indoorColor);
        Watch(_indoorText);
        Watch(_sideEnabled);
        Watch(_sideStaticEnabled);
        Watch(_sideStaticColor);
        Watch(_sideStaticText);
        Watch(_sideDynamicColor);
        Watch(_sideDynamicText);
        Watch(_frontEnabled);
        Watch(_frontStaticEnabled);
        Watch(_frontStaticColor);
        Watch(_frontStaticText);
        Watch(_frontDynamicColor);
        Watch(_frontDynamicText);
    }

    private void RefreshPorts()
    {
        var selected = _portCombo.SelectedItem as string;
        var names = SerialPort.GetPortNames().OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();
        _portCombo.Items.Clear();
        _portCombo.Items.AddRange(names);
        if (selected != null && names.Contains(selected))
        {
            _portCombo.SelectedItem = selected;
        }
        else if (names.Contains("COM3"))
        {
            _portCombo.SelectedItem = "COM3";
        }
        else if (names.Length > 0)
        {
            _portCombo.SelectedIndex = 0;
        }
    }

    private void UpdateLinkMode()
    {
        var serial = !DirectLink && _tcp == null && _port == null;
        _portCombo.Enabled = serial;
        _baudCombo.Enabled = serial;
        _refreshButton.Enabled = serial;
        if (_tcp == null && _port == null)
        {
            _openButton.Text = DirectLink ? "Sambungkan" : "Buka port";
        }
        if (DirectLink && _tcp == null)
        {
            _statusLabel.Text = "Siap menyambung ke 127.0.0.1:5000";
        }
    }

    private void TogglePort()
    {
        if (_port?.IsOpen == true || _tcp != null)
        {
            ClosePort();
            return;
        }

        if (DirectLink)
        {
            OpenDirectLink();
            return;
        }

        if (_portCombo.SelectedItem is not string portName)
        {
            MessageBox.Show(this, "Tidak ada port serial yang terdeteksi.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!int.TryParse(_baudCombo.Text.Trim(), out var baud) || baud <= 0)
        {
            MessageBox.Show(this, "Baud harus berupa angka.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var port = new SerialPort(portName, baud, Parity.None, 8, StopBits.One)
        {
            Encoding = Encoding.ASCII,
            NewLine = "%",
            ReadTimeout = 500,
            WriteTimeout = 1000
        };
        port.DataReceived += OnDataReceived;
        try
        {
            port.Open();
        }
        catch (Exception ex)
        {
            port.DataReceived -= OnDataReceived;
            port.Dispose();
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _port = port;
        _openButton.Text = "Tutup port";
        _linkCombo.Enabled = false;
        _portCombo.Enabled = false;
        _baudCombo.Enabled = false;
        _refreshButton.Enabled = false;
        _sendButton.Enabled = true;
        _statusLabel.Text = portName + " terbuka, " + baud + " baud, 8N1";
        AppendLog("Buka " + portName + " @ " + baud);
    }

    private void OpenDirectLink()
    {
        var client = new TcpClient();
        try
        {
            client.Connect("127.0.0.1", 5000);
        }
        catch (Exception ex)
        {
            client.Dispose();
            MessageBox.Show(this, "TJBX belum menunggu di 127.0.0.1:5000. Jalankan TJBX.Rebuild.exe terlebih dahulu.\r\n\r\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _tcp = client;
        _openButton.Text = "Putuskan";
        _linkCombo.Enabled = false;
        _portCombo.Enabled = false;
        _baudCombo.Enabled = false;
        _refreshButton.Enabled = false;
        _sendButton.Enabled = true;
        _statusLabel.Text = "Tersambung ke 127.0.0.1:5000";
        AppendLog("Tersambung ke 127.0.0.1:5000");
    }

    private void ClosePort()
    {
        var port = _port;
        _port = null;
        if (port != null)
        {
            port.DataReceived -= OnDataReceived;
            try
            {
                if (port.IsOpen)
                {
                    port.Close();
                }
            }
            catch (Exception ex)
            {
                AppendLog("Gagal menutup port: " + ex.Message);
            }
            port.Dispose();
        }

        var tcp = _tcp;
        _tcp = null;
        if (tcp != null)
        {
            tcp.Close();
        }

        _openButton.Text = "Buka port";
        _linkCombo.Enabled = true;
        _sendButton.Enabled = false;
        _statusLabel.Text = DirectLink ? "Siap menyambung ke 127.0.0.1:5000" : "Port tertutup";
        UpdateLinkMode();
    }

    private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (sender is not SerialPort port)
        {
            return;
        }

        try
        {
            var count = port.BytesToRead;
            if (count <= 0)
            {
                return;
            }

            var buffer = new byte[count];
            var read = port.Read(buffer, 0, count);
            var text = Encoding.ASCII.GetString(buffer, 0, read);
            BeginInvoke(() => AppendLog("Terima: " + text));
        }
        catch (Exception ex)
        {
            BeginInvoke(() => AppendLog("Gagal membaca: " + ex.Message));
        }
    }

    private void SendPreview()
    {
        var port = _port;
        var tcp = _tcp;
        if ((port == null || !port.IsOpen) && tcp == null)
        {
            MessageBox.Show(this, "Buka sambungan terlebih dahulu.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var payload = _preview.Text;
        if (payload.Length == 0)
        {
            MessageBox.Show(this, "Tidak ada pesan yang dipilih.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (payload.Any(ch => ch > 127))
        {
            MessageBox.Show(this, "TJBX membaca port ini sebagai ASCII. Gunakan huruf yang ada di ASCII.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var bytes = Encoding.ASCII.GetBytes(payload);
            if (tcp != null)
            {
                tcp.GetStream().Write(bytes, 0, bytes.Length);
            }
            else
            {
                port!.Write(bytes, 0, bytes.Length);
            }
            AppendLog("Kirim " + bytes.Length + " byte: " + payload);
        }
        catch (Exception ex)
        {
            AppendLog("Gagal mengirim: " + ex.Message);
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdatePreview()
    {
        var frames = new List<string>();
        if (_indoorEnabled.Checked)
        {
            frames.Add(BuildFrame("$000", _indoorStaticEnabled.Checked, _indoorStaticColor, _indoorStaticText.Text, _indoorColor, _indoorText.Text));
        }

        if (_sideEnabled.Checked)
        {
            frames.Add(BuildFrame("$100", _sideStaticEnabled.Checked, _sideStaticColor, _sideStaticText.Text, _sideDynamicColor, _sideDynamicText.Text));
        }

        if (_frontEnabled.Checked)
        {
            frames.Add(BuildFrame("$200", _frontStaticEnabled.Checked, _frontStaticColor, _frontStaticText.Text, _frontDynamicColor, _frontDynamicText.Text));
        }

        _preview.Text = string.Concat(frames);
    }

    private static string BuildFrame(string btid, bool hasStatic, ComboBox staticColor, string staticText, ComboBox dynamicColor, string dynamicText)
    {
        if (hasStatic && staticText.Length > 0)
        {
            return btid + ColorCode(staticColor) + staticText + ColorCode(dynamicColor) + dynamicText + "%";
        }
        return btid + ColorCode(dynamicColor) + dynamicText + "%";
    }

    private static ComboBox ColorCombo()
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
        combo.Items.AddRange(new object[] { "Kuning (~)", "Merah ({)", "Hijau (})" });
        combo.SelectedIndex = 0;
        return combo;
    }

    private static char ColorCode(ComboBox combo)
    {
        return combo.SelectedIndex switch
        {
            1 => '{',
            2 => '}',
            _ => '~'
        };
    }

    private void AppendLog(string message)
    {
        _log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + message + Environment.NewLine);
    }
}
