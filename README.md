# ClockSaverGreatJIN

**English** | [한국어](README.ko.md)

A Windows screen saver that shows the [clock.greatjin.net](https://clock.greatjin.net) clock full screen.
You can also point it at any other web page in the settings.
The interface switches between English and Korean automatically.
Built with WinForms + WebView2 as a single .NET 10 executable (no .NET install needed).

![The screensaver with the video background on](docs/images/screensaver-video.png)

## Download and install

1. Download `ClockSaverGreatJIN-<version>-win-x64.zip` from
   [Releases](https://github.com/nicejin74/scr-clock-greatjin/releases/latest) and unzip it.
2. Move `ClockSaverGreatJIN.scr` to a folder where it can stay (for example `%LOCALAPPDATA%\ClockSaver\`).
   Windows runs the screen saver from that spot, so avoid folders that get cleaned up, such as Downloads.
3. Right-click the file → **Install**. The Screen Saver Settings window opens with ClockSaverGreatJIN selected.
4. Use **Settings** to change the address or set up the clock on the site, then **Preview** to check it.

> **If you see "Windows protected your PC"**: the file isn't code-signed, so SmartScreen may stop it the first time.
> Click **More info → Run anyway**, or before unzipping, right-click the zip → **Properties** → check **Unblock**.

Requirements: Windows 10/11 x64 and the Microsoft Edge WebView2 Runtime (included with Windows 11 and up-to-date Windows 10).
You don't need to install .NET.

## Settings

![ClockSaverGreatJIN Settings window](docs/images/settings-en.png)

- **Web page address**: the page the screen saver shows. Saved in `%LOCALAPPDATA%\ClockSaver\settings.json`.
- **Set up on the site…**: opens the page in a normal browser window that shares the screen saver's WebView2 profile.
  Settings you change on the site (localStorage, cookies) carry over to the screen saver,
  and when you close the window, its last address (including the query string) goes into the address box.
  clock.greatjin.net keeps its settings in both the address query and localStorage, so either way works.
- **Use graphics hardware acceleration** (on by default): turn it off if your graphics driver is unstable
  (for example, the screen goes black or the driver stops responding while the screen saver runs).
  WebView2 then runs with `--disable-gpu` and draws everything, video included, on the CPU.
- **Play videos** (on by default): turn it off to show the clock without its video background
  (the screen saver opens clock.greatjin.net with `video=none`; your saved site settings stay as they are),
  and to stop any video or YouTube/Vimeo player on other pages. This takes the most load off the graphics card.

## Language

The interface is in Korean if either the Windows **display language** or the **regional format** is Korean,
and in English otherwise (so English Windows with the region set to Korea shows Korean).

- Settings window, browser window and error messages: all strings are in `Strings.cs`, in Korean and English.
- Default address: `https://clock.greatjin.net/ko/` in Korean, `https://clock.greatjin.net/` in English.
  An address you've already saved isn't changed.
- Date in the built-in offline clock: follows the language above.
- For testing, set the environment variable `CLOCKSAVER_LANG=ko` or `en` to force a language.

## Behavior

| Argument | What it does |
|---|---|
| `/s` | Shows the page full screen on every monitor |
| `/p <hwnd>` | Preview in the Screen Saver Settings window (a simple clock) |
| `/c`, no argument | Settings window |

- Moving the mouse more than 12 px, or any key, click or wheel input, ends the screen saver.
- If the page can't be reached, a built-in clock is shown instead; without the WebView2 Runtime, the window draws a clock itself.
- WebView2 data is stored in `%LOCALAPPDATA%\ClockSaver\WebView2`.

## Build

Requires the .NET 10 SDK.

```powershell
dotnet publish -c Release -o dist
Rename-Item dist\ClockSaverGreatJIN.exe ClockSaverGreatJIN.scr
```

From WSL, `./build.sh` builds with the Windows-side dotnet (→ `dist/ClockSaverGreatJIN.scr`).

## Release

Pushing a tag like `v1.2.3` makes GitHub Actions build and attach the zip to a GitHub Release.

```bash
git tag v1.2.3 && git push origin v1.2.3
```

## License

Press kit: [docs/PROMO.md](docs/PROMO.md)

Copyright (c) 2026 greatjin. All rights reserved. You may only download and use the officially released binaries. See [LICENSE](LICENSE).
