# ClockSaverGreatJIN

[English](README.md) | **한국어**

[clock.greatjin.net](https://clock.greatjin.net) 시계를 전체 화면으로 띄우는 Windows 화면보호기.
설정에서 다른 웹페이지 주소로 바꿀 수도 있다.
한국어/영어 자동 전환.
WinForms + WebView2, .NET 10 단일 실행 파일(.NET 설치 없이 동작).

![동영상 배경을 켠 화면보호기](docs/images/screensaver-video.png)

## 다운로드와 설치

1. [Releases](https://github.com/nicejin74/scr-clock-greatjin/releases/latest)에서
   `ClockSaverGreatJIN-<버전>-win-x64.zip`을 받아 압축을 푼다.
2. `ClockSaverGreatJIN.scr`을 계속 둘 폴더로 옮긴다 (예: `%LOCALAPPDATA%\ClockSaver\`).
   화면보호기는 이 파일을 그 자리에서 실행하므로, 다운로드 폴더처럼 정리될 수 있는 곳은 피한다.
3. 파일 우클릭 → **설치(Install)**. 화면보호기 설정 창이 열리며 ClockSaverGreatJIN이 선택된다.
4. **설정** 버튼으로 주소를 바꾸거나 사이트에서 시계를 설정하고, **미리 보기**로 확인.

> **"Windows의 PC 보호" 경고가 뜨면**: 코드 서명이 없는 파일이라 처음 실행할 때 SmartScreen이 막을 수 있다.
> **추가 정보 → 실행**을 누르거나, 압축을 풀기 전에 zip 파일 우클릭 → **속성 → 차단 해제**를 체크한다.

요구 사항: Windows 10/11 x64, Microsoft Edge WebView2 런타임(Windows 11과 최신 Windows 10에는 기본 포함).
.NET은 설치하지 않아도 된다.

## 설정

![ClockSaverGreatJIN 설정 창](docs/images/settings-ko.png)

- **웹페이지 주소**: 화면보호기에 띄울 주소. `%LOCALAPPDATA%\ClockSaver\settings.json`에 저장.
- **사이트에서 설정하기…**: 화면보호기와 같은 WebView2 프로필로 페이지를 일반 브라우저 창에서 연다.
  사이트 안에서 바꾼 설정(localStorage, 쿠키)이 화면보호기에도 그대로 적용되고,
  창을 닫으면 마지막 주소(쿼리 포함)가 주소 칸에 들어온다.
  clock.greatjin.net은 설정을 주소 쿼리와 localStorage 양쪽에 저장하므로 어느 쪽이든 반영된다.
- **그래픽카드 가속 사용** (기본 켬): 그래픽 드라이버가 불안정하면 끈다
  (예: 화면보호기 도중 화면이 꺼지거나 드라이버가 응답을 멈추는 경우).
  끄면 WebView2를 `--disable-gpu`로 띄워 동영상까지 모두 CPU로 그린다.
- **동영상 재생** (기본 켬): 끄면 시계를 동영상 배경 없이 보여 준다
  (clock.greatjin.net을 `video=none`으로 열고, 사이트에 저장한 설정은 그대로 둔다).
  다른 페이지의 동영상이나 유튜브·비메오 플레이어도 막는다. 그래픽카드 부담이 가장 크게 줄어든다.

## 언어

Windows **표시 언어**나 **지역 형식** 중 하나라도 한국어면 한국어, 그 밖에는 영어로 나온다.
(영어 Windows에 지역만 한국으로 둔 경우도 한국어)

- 설정 창·브라우저 창·오류 문구: `Strings.cs`에 한국어/영어로 모여 있다.
- 기본 주소: 한국어면 `https://clock.greatjin.net/ko/`, 영어면 `https://clock.greatjin.net/`.
  이미 저장한 주소는 바뀌지 않는다.
- 오프라인 내장 시계의 날짜 표기: 위에서 정한 언어를 따른다.
- 테스트용으로 환경 변수 `CLOCKSAVER_LANG=ko` 또는 `en`을 주면 언어를 강제할 수 있다.

## 동작

| 인자 | 동작 |
|---|---|
| `/s` | 모든 모니터에 전체 화면으로 표시 |
| `/p <hwnd>` | 설정 창 미리보기 (간단한 시계) |
| `/c`, 인자 없음 | 설정 창 |

- 마우스를 12px 넘게 움직이거나, 키·클릭·휠 입력이 있으면 종료.
- 페이지에 접속할 수 없으면 내장 시계로 대체, WebView2 런타임이 없으면 창이 직접 시계를 그림.
- WebView2 데이터는 `%LOCALAPPDATA%\ClockSaver\WebView2`에 저장.

## 빌드

.NET 10 SDK가 필요하다.

```powershell
dotnet publish -c Release -o dist
Rename-Item dist\ClockSaverGreatJIN.exe ClockSaverGreatJIN.scr
```

WSL에서는 Windows 쪽 dotnet으로 빌드하는 `./build.sh`를 쓴다 (→ `dist/ClockSaverGreatJIN.scr`).

## 릴리스

`v1.2.3` 형식의 태그를 푸시하면 GitHub Actions가 빌드해서 Release에 zip을 올린다.

```bash
git tag v1.2.3 && git push origin v1.2.3
```

## 라이선스

홍보자료: [docs/PROMO.ko.md](docs/PROMO.ko.md)

Copyright (c) 2026 greatjin. All rights reserved. 공식 배포 바이너리를 내려받아 쓰는 것만 허용된다. 자세한 내용은 [LICENSE](LICENSE).
