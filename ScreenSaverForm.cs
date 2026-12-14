using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ClockSaver;

/// <summary>모니터 하나를 덮는 전체 화면 창. 설정한 웹페이지를 WebView2로 표시.</summary>
internal sealed class ScreenSaverForm : Form
{
    // 페이지 안에서 키·클릭·휠을 감지해 호스트에 알리고 커서를 숨긴다.
    private const string InputScript = """
        (() => {
          const quit = () => { try { window.chrome.webview.postMessage('exit'); } catch {} };
          for (const t of ['keydown', 'mousedown', 'pointerdown', 'wheel', 'touchstart'])
            addEventListener(t, quit, { capture: true, passive: true });
          const hideCursor = () => {
            const s = document.createElement('style');
            s.textContent = '*, *::before, *::after { cursor: none !important; }';
            (document.head || document.documentElement).appendChild(s);
          };
          if (document.readyState === 'loading') addEventListener('DOMContentLoaded', hideCursor);
          else hideCursor();
        })();
        """;

    // 동영상을 끄면: 페이지의 video/audio와 유튜브·비메오 iframe을 멈추고 없앤다(나중에 추가되는 것 포함).
    private const string NoVideoScript = """
        (() => {
          const embed = /(^|\.)(youtube\.com|youtube-nocookie\.com|vimeo\.com)$/;
          const isVideo = el => el.matches('video, audio')
            || (el.matches('iframe') && (() => { try { return embed.test(new URL(el.src).hostname); } catch { return false; } })());
          const drop = el => {
            if (el.matches('video, audio')) { try { el.pause(); el.removeAttribute('src'); el.load(); } catch {} }
            el.remove();
          };
          const sweep = root => root.querySelectorAll?.('video, audio, iframe').forEach(el => { if (isVideo(el)) drop(el); });
          new MutationObserver(records => {
            for (const r of records) for (const n of r.addedNodes)
              if (n.nodeType === 1) { if (isVideo(n)) drop(n); else sweep(n); }
          }).observe(document, { childList: true, subtree: true });
          sweep(document);
        })();
        """;

    // 오프라인일 때 보여줄 기본 시계
    private const string FallbackHtml = """
        <!DOCTYPE html><html><head><meta charset="utf-8"><style>
          html,body{margin:0;height:100%;background:#000;color:#eee;cursor:none;
            font-family:'Segoe UI',sans-serif;display:flex;align-items:center;justify-content:center}
          #t{font-size:18vw;font-weight:200;font-variant-numeric:tabular-nums;letter-spacing:-.02em}
          #d{font-size:2.5vw;opacity:.6;text-align:center}
        </style></head><body><div><div id="t"></div><div id="d"></div></div><script>
          const f=n=>String(n).padStart(2,'0');
          const tick=()=>{const n=new Date();
            t.textContent=f(n.getHours())+':'+f(n.getMinutes());
            d.textContent=n.toLocaleDateString(__LOCALE__,{year:'numeric',month:'long',day:'numeric',weekday:'long'});};
          tick();setInterval(tick,1000);
        </script></body></html>
        """;

    private readonly string _url;
    private readonly bool _playVideo;
    private readonly Task<CoreWebView2Environment?> _environment;
    private readonly WebView2 _web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.Black, Visible = false };
    private readonly System.Windows.Forms.Timer _repaint = new() { Interval = 1000 };
    private bool _webReady;
    private bool _fallbackShown;

    public ScreenSaverForm(Rectangle bounds, string url, bool playVideo, Task<CoreWebView2Environment?> environment)
    {
        _url = url;
        _playVideo = playVideo;
        _environment = environment;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = bounds;
        BackColor = Color.Black;
        TopMost = true;
        ShowInTaskbar = false;
        KeyPreview = true;
        DoubleBuffered = true;
        Controls.Add(_web);

        // WebView2가 준비되기 전이나 실패했을 때는 창이 직접 시계를 그린다.
        _repaint.Tick += (_, _) => { if (!_webReady) Invalidate(); };
        _repaint.Start();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Cursor.Hide();

        var env = await _environment;
        if (env is null || IsDisposed) return;

        try
        {
            await _web.EnsureCoreWebView2Async(env);
        }
        catch
        {
            return; // 기본 시계 유지
        }
        if (IsDisposed) return;

        var core = _web.CoreWebView2;
        var settings = core.Settings;
        settings.AreDefaultContextMenusEnabled = false;
        settings.AreDevToolsEnabled = false;
        settings.IsStatusBarEnabled = false;
        settings.IsZoomControlEnabled = false;
        settings.AreBrowserAcceleratorKeysEnabled = false;
        settings.IsPinchZoomEnabled = false;
        settings.IsSwipeNavigationEnabled = false;

        await core.AddScriptToExecuteOnDocumentCreatedAsync(InputScript);
        if (!_playVideo) await core.AddScriptToExecuteOnDocumentCreatedAsync(NoVideoScript);
        core.WebMessageReceived += (_, _) => Close();
        core.NewWindowRequested += (_, a) => a.Handled = true;
        core.NavigationCompleted += (_, a) =>
        {
            if (!a.IsSuccess && !_fallbackShown)
            {
                _fallbackShown = true;
                core.NavigateToString(FallbackHtml.Replace("__LOCALE__", Strings.JsLocale));
            }
        };

        _web.Visible = true;
        _webReady = true;
        core.Navigate(_url);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (!_webReady) ClockPainter.Draw(e.Graphics, ClientRectangle);
    }

    protected override void OnKeyDown(KeyEventArgs e) => Close();
    protected override void OnMouseDown(MouseEventArgs e) => Close();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _repaint.Dispose();
            _web.Dispose();
        }
        base.Dispose(disposing);
    }
}
