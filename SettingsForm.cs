namespace ClockSaver;

/// <summary>화면보호기 설정 창 (/c 모드, 또는 Windows 설정의 "설정" 버튼).</summary>
internal sealed class SettingsForm : Form
{
    private readonly Settings _settings;
    private readonly CheckBox _acceleration = new() { Text = Strings.Acceleration, AutoSize = true, Margin = new Padding(3, 12, 3, 0) };
    private readonly CheckBox _playVideo = new() { Text = Strings.PlayVideo, AutoSize = true, Margin = new Padding(3, 4, 3, 0) };
    private readonly TextBox _url = new() { Width = 520, Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(3, 4, 3, 8) };

    public SettingsForm(Settings settings)
    {
        _settings = settings;

        Text = Strings.SettingsTitle;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(16);
        Font = new Font("Segoe UI", 9f);

        _url.Text = settings.Url;
        _acceleration.Checked = settings.HardwareAcceleration;
        _playVideo.Checked = settings.PlayVideo;

        var openSite = new Button { Text = Strings.OpenSite, AutoSize = true };
        openSite.Click += (_, _) => OpenSite();

        var reset = new Button { Text = Strings.Reset, AutoSize = true };
        reset.Click += (_, _) => _url.Text = Strings.DefaultUrl;

        var ok = new Button { Text = Strings.Ok, AutoSize = true, MinimumSize = new Size(80, 0) };
        ok.Click += (_, _) => Save();

        var cancel = new Button { Text = Strings.Cancel, AutoSize = true, MinimumSize = new Size(80, 0), DialogResult = DialogResult.Cancel };

        AcceptButton = ok;
        CancelButton = cancel;

        var layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Dock = DockStyle.Fill };
        layout.Controls.Add(new Label { Text = Strings.UrlLabel, AutoSize = true });
        layout.Controls.Add(_url);
        layout.Controls.Add(Row(FlowDirection.LeftToRight, openSite, reset));
        layout.Controls.Add(_acceleration);
        layout.Controls.Add(_playVideo);
        layout.Controls.Add(new Label
        {
            AutoSize = true,
            MaximumSize = new Size(520, 0),
            Margin = new Padding(3, 8, 3, 16),
            ForeColor = SystemColors.GrayText,
            Text = Strings.Help,
        });
        layout.Controls.Add(Row(FlowDirection.RightToLeft, cancel, ok));
        Controls.Add(layout);
    }

    private static FlowLayoutPanel Row(FlowDirection direction, params Control[] controls)
    {
        var row = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = direction,
            Margin = Padding.Empty,
            WrapContents = false,
        };
        row.Controls.AddRange(controls);
        return row;
    }

    private void OpenSite()
    {
        var url = Settings.NormalizeUrl(_url.Text);
        if (url is null)
        {
            ShowInvalidUrl();
            return;
        }

        using var browser = new BrowserForm(url, _acceleration.Checked);
        browser.ShowDialog(this);
        if (browser.FinalUrl is { } final)
            _url.Text = final;
    }

    private void Save()
    {
        var url = Settings.NormalizeUrl(_url.Text);
        if (url is null)
        {
            ShowInvalidUrl();
            return;
        }

        _settings.Url = url;
        _settings.HardwareAcceleration = _acceleration.Checked;
        _settings.PlayVideo = _playVideo.Checked;
        try
        {
            _settings.Save();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"{Strings.SaveFailed}\n\n{ex.Message}", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }

    private void ShowInvalidUrl()
    {
        MessageBox.Show(this, Strings.InvalidUrl, Text,
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        _url.Focus();
        _url.SelectAll();
    }
}
