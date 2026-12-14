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

    public static Settings Load()
    {
        try
        {
            var loaded = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath));
            if (loaded is not null && NormalizeUrl(loaded.Url) is { } url)
                return new Settings { Url = url };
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
