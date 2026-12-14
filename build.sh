#!/usr/bin/env bash
# WSL에서 Windows의 dotnet으로 빌드해 dist/ClockSaverGreatJIN.scr 를 만든다.
# (Windows dotnet은 \\wsl$ 경로에서 불안정해서 Windows 임시 폴더로 복사해 빌드)
set -euo pipefail
cd "$(dirname "$0")"

DN="/mnt/c/Program Files/dotnet/dotnet.exe"
WIN_TEMP=$(wslpath "$(cmd.exe /c 'echo %TEMP%' 2>/dev/null | tr -d '\r')")
B="$WIN_TEMP/ClockSaverBuild"

rm -rf "$B" && mkdir -p "$B"
cp *.cs *.csproj "$B"/
(cd "$B" && "$DN" publish -c Release -o dist -nologo)

mkdir -p dist
cp "$B/dist/ClockSaverGreatJIN.exe" dist/ClockSaverGreatJIN.scr
echo "완료: $(pwd)/dist/ClockSaverGreatJIN.scr"
