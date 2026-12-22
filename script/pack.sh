#!/bin/bash
# Turn the builds into the files people download:  script/pack.sh <version>     writes dist/
set -euo pipefail; cd "$(dirname "$0")/.."; R=$PWD; V="${1:?version}"; N="make-no-mistakes-$V"; S="$R/.work/stage"; rm -rf "$S" dist; mkdir -p "$S" dist
lic() { cp LICENSE "$1/LICENSE.txt"; cp CREDITS.md "$1/CREDITS.txt"; for f in game/Assets/Fonts/OFL-*.txt; do cat "$f"; printf '\n\n'; done > "$1/FONT-LICENSES.txt"; printf 'MAKE NO MISTAKES %s\n\n%s\n\nKeyboard and mouse: W A S D to walk, the mouse to look, E to use, Esc to pause. A gamepad works too.\nBest with headphones.\n\nFree and open source: https://github.com/nearbycoder/make-no-mistakes\n' "$V" "$2" > "$1/README.txt"; }
if [ -d build/mac ]; then D="$S/mac/Make No Mistakes"; mkdir -p "$D"; cp -R "build/mac/Make No Mistakes.app" "$D/"; xattr -cr "$D"; install_name_tool -id @rpath/lib_burst_generated.bundle "$D/Make No Mistakes.app/Contents/PlugIns/lib_burst_generated.bundle" 2>/dev/null   # it remembers the folder it was built in
  codesign --force --deep --sign "${SIGN:--}" "$D/Make No Mistakes.app"; codesign --verify --deep --strict "$D/Make No Mistakes.app"
  lic "$D" "Drag the app into Applications and open it. This free app isn't notarised by Apple, so the first time macOS
refuses: click Done, open System Settings > Privacy & Security, scroll down and click Open Anyway.
Or, in Terminal:  xattr -dr com.apple.quarantine \"/Applications/Make No Mistakes.app\""; (cd "$S/mac" && zip -qry -X "$R/dist/$N-mac.zip" .) & fi
if [ -d build/windows ]; then D="$S/windows/Make No Mistakes"; mkdir -p "$D"; rsync -a --exclude '*DoNotShip*' --exclude '*BackUpThisFolder*' build/windows/ "$D/"; lic "$D" "Extract the whole zip, then start Make No Mistakes.exe. Windows may say it protected your PC, because this free
game has no paid certificate: click More info, then Run anyway."; perl -pi -e 's/\n/\r\n/' "$D"/*.txt; (cd "$S/windows" && zip -qry -X "$R/dist/$N-windows.zip" .) & fi
if [ -d build/linux ]; then D="$S/linux/make-no-mistakes"; mkdir -p "$D"; rsync -a --exclude '*DoNotShip*' --exclude '*BackUpThisFolder*' build/linux/ "$D/"; chmod +x "$D/MakeNoMistakes.x86_64"; lic "$D" "Start ./MakeNoMistakes.x86_64"; (COPYFILE_DISABLE=1 tar -C "$S/linux" -czf "dist/$N-linux.tar.gz" make-no-mistakes) & fi
[ ! -f build/android/sam.apk ] || cp build/android/sam.apk "dist/$N-android.apk"; [ ! -f build/ipa/sam.ipa ] || cp build/ipa/sam.ipa "dist/$N-ios-unsigned.ipa"; wait
(cd dist && shasum -a 256 make-* > SHA256SUMS.txt); ls -la dist
# nothing may carry the name of a folder on this computer
for d in "$S"/* build/android build/ipa build/web; do [ -d "$d" ] && { c=$(grep -rlaF "$HOME/" "$d" 2>/dev/null | head -5 || true); [ -z "$c" ] || { echo "LOCAL PATHS in: $c"; }; }; done; true
