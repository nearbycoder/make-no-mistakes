#!/bin/bash
# Build one platform in its own copy of the project, so that several can be built at once.
#   script/build.sh Web|Mac|Windows|Linux|Android|IOS       the result goes to build/<platform>
# Android is signed with a key kept outside the repository (KEYS, default ~/.config/make-no-mistakes). Keep a copy of that folder: phones only accept updates signed with the same key.
# The iPhone app is left unsigned on purpose: whoever installs it signs it, with AltStore, Sideloadly or Xcode.
set -euo pipefail; cd "$(dirname "$0")/.."; R=$PWD; P="${1:?which platform?}"; W="$R/.work/ws/$P"; mkdir -p "$R/.work/ws" build
[ -d "$W" ] || cp -cR game "$W" 2>/dev/null || cp -R game "$W"
rsync -a --delete --exclude Library --exclude Temp --exclude Logs --exclude obj --exclude UserSettings --exclude csc.rsp --exclude csc.rsp.meta game/ "$W/"; rm -f "$W/Temp/UnityLockfile"
if [ $P = Web ]; then   # voices and music travel as separate mp3 files, fetched just before they are needed (Clips.cs), so that the game starts sooner and stays under GitHub's 100 MB a file
  M="$R/.work/mp3"; for K in VO Music; do
    mkdir -p "$M/$K" "$W/Assets/StreamingAssets/$K"; [ $K = VO ] && Q="-ac 1 -b:a 56k" || Q="-b:a 128k"
    find "$W/Assets/Resources/$K" -name '*.ogg' | while read -r F; do N=$(basename "$F" .ogg); [ "$M/$K/$N.mp3" -nt "game/Assets/Resources/$K/$N.ogg" ] || printf '%s\0%s\0' "$F" "$M/$K/$N.mp3"; done | xargs -0 -n 2 -P 8 sh -c "ffmpeg -v error -y -i \"\$0\" $Q -map_metadata -1 -f mp3 \"\$1.part\" && mv \"\$1.part\" \"\$1\""
    find "$W/Assets/Resources/$K" -name '*.ogg' | while read -r F; do cp "$M/$K/$(basename "$F" .ogg).mp3" "$W/Assets/StreamingAssets/$K/"; done; rm -rf "$W/Assets/Resources/$K" "$W/Assets/Resources/$K.meta"
  done; du -sh "$W/Assets/StreamingAssets"
fi
printf -- '-pathmap:"%s"=/sam\n' "$W" > "$W/Assets/csc.rsp"   # no folder names of this computer in the game
case $P in Web) T=WebGL O=web;; Mac) T=StandaloneOSX O="mac/Make No Mistakes.app";; Windows) T=StandaloneWindows64 O="windows/Make No Mistakes.exe";; Linux) T=StandaloneLinux64 O=linux/MakeNoMistakes.x86_64;; Android) T=Android O=android/sam.apk;; IOS) T=iOS O=ios;; *) echo "unknown: $P"; exit 2;; esac
rm -rf "build/${O%%/*}"; WS="$W" script/unity.sh "Build.$P" -buildTarget $T -out "$R/build/$O"

if [ $P = Web ]; then   # the same again with textures that phones can read; only the data file is kept
  WS="$W" script/unity.sh Build.Web -buildTarget WebGL -out "$R/.work/web-phone/web" -phone 1; cmp build/web/Build/web.framework.js.unityweb .work/web-phone/web/Build/web.framework.js.unityweb || true
  mv .work/web-phone/web/Build/web.data.unityweb build/web/Build/phone.data.unityweb; rm -rf .work/web-phone; ls -la build/web/Build
fi
if [ $P = Android ]; then
  VER=$(awk '/m_EditorVersion:/{print $2}' game/ProjectSettings/ProjectVersion.txt); D="/Applications/Unity/Hub/Editor/$VER/PlaybackEngines/AndroidPlayer"; export JAVA_HOME="${JAVA_HOME:-$D/OpenJDK}"; BT=$(ls -d "$D"/SDK/build-tools/* | sort -V | tail -1); K="${KEYS:-$HOME/.config/make-no-mistakes}"
  (umask 077; mkdir -p "$K"; [ -f "$K/pass" ] || openssl rand -hex 24 > "$K/pass"; [ -f "$K/release.keystore" ] || { "$D/OpenJDK/bin/keytool" -genkeypair -keystore "$K/release.keystore" -storetype PKCS12 -alias sam -keyalg RSA -keysize 4096 -validity 10950 -dname "CN=Make No Mistakes" -storepass:file "$K/pass" -keypass:file "$K/pass"; echo "new key in $K: keep a copy"; })
  "$BT/zipalign" -f -P 16 4 build/android/sam.apk build/android/aligned.apk; "$BT/apksigner" sign --ks "$K/release.keystore" --ks-key-alias sam --ks-pass "file:$K/pass" --out build/android/signed.apk build/android/aligned.apk; mv build/android/signed.apk build/android/sam.apk; rm -f build/android/aligned.apk build/android/*.idsig
  "$BT/apksigner" verify --print-certs build/android/sam.apk | head -1; "$BT/aapt2" dump badging build/android/sam.apk | grep -E "^package|dkVersion|native-code|uses-permission|application-label:"
fi
if [ $P = IOS ]; then
  L="$R/.work/xcode.log"; DD="$R/.work/xcode"; xcodebuild -project build/ios/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release -destination 'generic/platform=iOS' -derivedDataPath "$DD" ARCHS=arm64 ONLY_ACTIVE_ARCH=NO CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY= DEVELOPMENT_TEAM= COMPILER_INDEX_STORE_ENABLE=NO build > "$L" 2>&1 < /dev/null || { grep -E "error:|\*\* BUILD" "$L" | sort -u | head; exit 1; }
  A=$(ls -d "$DD"/Build/Products/Release-iphoneos/*.app | head -1); find "$A" -type f -perm -u+x | while read -r F; do file -b "$F" | grep -q Mach-O && xcrun strip -Sx "$F" 2>/dev/null || true; done
  B="$R/.work/ipa"; rm -rf "$B"; mkdir -p "$B/Payload"; cp -R "$A" "$B/Payload/"; rm -rf "$B"/Payload/*.app/_CodeSignature; (cd "$B" && zip -qry -X sam.ipa Payload); mkdir -p build/ipa; mv "$B/sam.ipa" build/ipa/; ls -la build/ipa
fi
