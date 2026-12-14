using Microsoft.Web.WebView2.Core;

namespace ClockSaver;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var (mode, hwnd) = ParseArgs(args);
        switch (mode)
        {
            case 's':
                RunScreenSaver(Settings.Load().Url);
                break;
            case 'p':
                if (hwnd != IntPtr.Zero)
                    Application.Run(new PreviewForm(hwnd));
                break;
            default:
                Application.Run(new SettingsForm(Settings.Load()));
                break;
        }
    }

    // Windows가 넘겨주는 인자: /s, /c, /c:1234, /p 1234, /P:1234 (대소문자 무관)
    private static (char Mode, IntPtr Hwnd) ParseArgs(string[] args)
    {
        if (args.Length == 0) return ('c', IntPtr.Zero);

        var first = args[0].Trim().TrimStart('/', '-').ToLowerInvariant();
        if (first.Length == 0) return ('c', IntPtr.Zero);

        var mode = first[0];
        string? handleText = first.Length > 2 && first[1] == ':' ? first[2..]
                           : args.Length > 1 ? args[1] : null;

        var hwnd = long.TryParse(handleText, out var h) ? new IntPtr(h) : IntPtr.Zero;
        return (mode, hwnd);
    }

    private static void RunScreenSaver(string url)
    {
        // WebView2 환경은 모니터들이 함께 씀. 런타임이 없으면 null → 기본 시계로 대체.
        Task<CoreWebView2Environment?> env = CreateEnvironment();

        var forms = Screen.AllScreens
            .Select(s => new ScreenSaverForm(s.Bounds, url, env))
            .ToList();

        foreach (var f in forms)
        {
            f.FormClosed += (_, _) => Application.Exit();
            f.Show();
        }

        var exitWatcher = new InputWatcher();
        exitWatcher.InputDetected += (_, _) => Application.Exit();

        Application.Run();
    }

    public static async Task<CoreWebView2Environment?> CreateEnvironment()
    {
        try
        {
            Directory.CreateDirectory(Settings.WebViewDataFolder);
            return await CoreWebView2Environment.CreateAsync(null, Settings.WebViewDataFolder);
        }
        catch
        {
            return null;
        }
    }
}
