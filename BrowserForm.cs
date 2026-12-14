using Microsoft.Web.WebView2.WinForms;

namespace ClockSaver;

/// <summary>
/// 화면보호기와 같은 WebView2 프로필로 페이지를 여는 일반 브라우저 창.
/// 여기서 바꾼 사이트 설정(localStorage, 쿠키)이 화면보호기에도 적용된다.
/// </summary>
internal sealed class BrowserForm : Form
{
    private readonly string _startUrl;
    private readonly bool _hardwareAcceleration;
    private readonly TextBox _address = new() { Dock = DockStyle.Fill, Margin = new Padding(4, 6, 4, 6) };
    private readonly WebView2 _web = new() { Dock = DockStyle.Fill };

    /// <summary>창을 닫을 때 보고 있던 주소.</summary>
    public string? FinalUrl { get; private set; }

    public BrowserForm(string url, bool hardwareAcceleration)
    {
        _startUrl = url;
        _hardwareAcceleration = hardwareAcceleration;

        Text = Strings.BrowserTitle;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1280, 800);
        MinimumSize = new Size(640, 400);

        var back = new Button { Text = "←", Width = 36, Margin = new Padding(4, 4, 0, 4) };
        back.Click += (_, _) => { if (_web.CoreWebView2?.CanGoBack == true) _web.CoreWebView2.GoBack(); };

        var done = new Button { Text = Strings.UseThisAddress, AutoSize = true, Margin = new Padding(0, 4, 4, 4) };
        done.Click += (_, _) => Close();

        _address.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (Settings.NormalizeUrl(_address.Text) is { } target) _web.CoreWebView2?.Navigate(target);
        };

        var bar = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3 };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.Controls.Add(back, 0, 0);
        bar.Controls.Add(_address, 1, 0);
        bar.Controls.Add(done, 2, 0);

        Controls.Add(_web);
        Controls.Add(bar);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _address.Text = _startUrl;

        var env = await Program.CreateEnvironment(_hardwareAcceleration);
        if (env is null)
        {
            MessageBox.Show(this, Strings.WebViewMissing, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        try
        {
            await _web.EnsureCoreWebView2Async(env);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"{Strings.BrowserFailed}\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }
        if (IsDisposed) return;

        var core = _web.CoreWebView2;
        // 사이트는 설정을 바꿀 때 history.replaceState로 주소를 갱신하므로 SourceChanged로 따라간다.
        core.SourceChanged += (_, _) =>
        {
            FinalUrl = core.Source;
            if (!_address.Focused) _address.Text = core.Source;
        };
        // 새 창 대신 이 창에서 연다.
        core.NewWindowRequested += (_, a) =>
        {
            a.Handled = true;
            core.Navigate(a.Uri);
        };
        core.Navigate(_startUrl);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _web.Dispose();
        base.Dispose(disposing);
    }
}
