using System.Globalization;

namespace ClockSaver;

/// <summary>
/// 화면 문구. Windows 표시 언어나 지역 형식 중 하나라도 한국어면 한국어, 그 밖에는 영어.
/// (영어 Windows + 한국 지역 형식 조합을 쓰는 경우가 많아서 지역도 본다)
/// </summary>
internal static class Strings
{
    public static readonly bool IsKorean = DetectKorean();

    private static bool DetectKorean()
    {
        // CLOCKSAVER_LANG=ko|en 으로 강제 가능 (테스트용)
        var forced = Environment.GetEnvironmentVariable("CLOCKSAVER_LANG");
        if (!string.IsNullOrEmpty(forced)) return forced == "ko";

        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ko"
            || CultureInfo.CurrentCulture.TwoLetterISOLanguageName == "ko";
    }

    /// <summary>내장 시계의 날짜 표기에 쓰는 JS 로캘 인자.</summary>
    public static string JsLocale => IsKorean ? "'ko-KR'" : "undefined";

    private static string T(string ko, string en) => IsKorean ? ko : en;

    // 언어에 맞는 기본 주소 (clock.greatjin.net은 / 가 영어, /ko/ 가 한국어)
    public static string DefaultUrl => T("https://clock.greatjin.net/ko/", "https://clock.greatjin.net/");

    // 설정 창
    public static string SettingsTitle => T("ClockSaverGreatJIN 설정", "ClockSaverGreatJIN Settings");
    public static string UrlLabel => T("화면보호기에 표시할 웹페이지 주소", "Web page to show as the screen saver");
    public static string OpenSite => T("사이트에서 설정하기…", "Set up on the site…");
    public static string Reset => T("기본값", "Default");
    public static string Acceleration => T(
        "그래픽카드 가속 사용 (그래픽 드라이버가 불안정하면 끄세요)",
        "Use hardware acceleration (turn off if graphics are unstable)");
    public static string PlayVideo => T(
        "동영상 재생 (시계 사이트의 동영상 배경 포함)",
        "Play videos (including the clock site's video background)");
    public static string Ok => T("확인", "OK");
    public static string Cancel => T("취소", "Cancel");
    public static string Help => T(
        "‘사이트에서 설정하기’는 화면보호기와 같은 브라우저 저장소를 씁니다. " +
        "그 창에서 바꾼 사이트 설정(테마, 표시 방식 등)이 화면보호기에도 그대로 적용되고, " +
        "창을 닫으면 마지막으로 보던 주소가 위 칸에 들어옵니다.\n\n" +
        "화면보호기 중에는 마우스를 움직이거나 아무 키나 누르면 종료됩니다.",
        "‘Set up on the site’ uses the same browser storage as the screen saver. " +
        "Site settings you change there (theme, layout and so on) carry over to the screen saver, " +
        "and when you close that window, the last address you were on goes into the box above.\n\n" +
        "Move the mouse or press any key to leave the screen saver.");
    public static string InvalidUrl => T(
        "http://, https:// 또는 file:// 로 시작하는 주소를 입력해 주세요.",
        "Enter an address that starts with http://, https:// or file://.");
    public static string SaveFailed => T("설정을 저장하지 못했습니다.", "Couldn't save the settings.");

    // 사이트 설정용 브라우저 창
    public static string BrowserTitle => T(
        "사이트에서 설정하기 — 다 바꿨으면 창을 닫으세요",
        "Set up on the site — close this window when you're done");
    public static string UseThisAddress => T("이 주소 사용", "Use this address");
    public static string WebViewMissing => T(
        "WebView2 런타임을 찾을 수 없습니다.",
        "The WebView2 Runtime couldn't be found.");
    public static string BrowserFailed => T("브라우저를 열지 못했습니다.", "Couldn't open the browser.");
}
