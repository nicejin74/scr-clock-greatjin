using System.Text.Json;

namespace ClockSaver;

/// <summary>%LOCALAPPDATA%\ClockSaver\settings.json 에 저장되는 사용자 설정.</summary>
internal sealed class Settings
{
    public static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ClockSaver");

    /// <summary>화면보호기와 설정용 브라우저 창이 함께 쓰는 WebView2 프로필(쿠키, localStorage).</summary>
    public static readonly string WebViewDataFolder = Path.Combine(Folder, "WebView2");

    private static readonly string FilePath = Path.Combine(Folder, "settings.json");

    public string Url { get; set; } = Strings.DefaultUrl;

    /// <summary>그래픽카드 가속. 끄면 WebView2를 --disable-gpu로 띄워 CPU로 그린다.</summary>
    public bool HardwareAcceleration { get; set; } = true;

    /// <summary>동영상 재생. 끄면 시계 사이트의 동영상 배경을 끄고, 페이지의 동영상도 막는다.</summary>
    public bool PlayVideo { get; set; } = true;

    public static Settings Load()
    {
        try
        {
            var loaded = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath));
            if (loaded is not null)
            {
                loaded.Url = NormalizeUrl(loaded.Url) ?? Strings.DefaultUrl;
                return loaded;
            }
        }
        catch
        {
            // 파일이 없거나 깨졌으면 기본값
        }
        return new Settings();
    }

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }

    /// <summary>
    /// 화면보호기가 실제로 열 주소. 동영상을 끄면 clock.greatjin.net에는 video=none을 붙인다
    /// (사이트는 주소의 값이 저장된 설정보다 우선이고, 저장된 설정은 바꾸지 않는다).
    /// </summary>
    public string ScreenSaverUrl()
    {
        if (PlayVideo || !Uri.TryCreate(Url, UriKind.Absolute, out var uri)) return Url;

        var host = uri.Host.ToLowerInvariant();
        if (host != "clock.greatjin.net" && !host.EndsWith(".clock.greatjin.net")) return Url;

        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
        query["video"] = "none";
        return new UriBuilder(uri) { Query = query.ToString() }.Uri.AbsoluteUri;
    }

    /// <summary>"example.com" 같은 입력에 https://를 붙이고, http/https/file 이 아니면 null.</summary>
    public static string? NormalizeUrl(string? text)
    {
        text = text?.Trim();
        if (string.IsNullOrEmpty(text)) return null;
        if (!text.Contains("://")) text = "https://" + text;

        return Uri.TryCreate(text, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeFile)
            ? uri.AbsoluteUri
            : null;
    }
}
