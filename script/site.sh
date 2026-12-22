#!/bin/bash
# Put the pictures, sounds, posters and download buttons into the website:  script/site.sh <version>    writes build/pages (with the game in play/)
set -euo pipefail; cd "$(dirname "$0")/.."; V="${1:?version}"; mkdir -p site/fonts site/audio site/img
F=game/Assets/Fonts; for p in "YoungSerif-Regular youngserif" "Archivo-Medium archivo-500" "Archivo-ExtraBold archivo-800" "IBMPlexMono-Regular plexmono"; do set -- $p; [ -f site/fonts/$2.woff2 ] || uvx --quiet --with brotli --from fonttools pyftsubset "$F/$1.ttf" --unicodes="U+0020-007E,U+00A0-00FF,U+2013,U+2014,U+2018,U+2019,U+201C,U+201D,U+2026" --layout-features='*' --flavor=woff2 --output-file=site/fonts/$2.woff2; done
# every line that the page can say, and the words for them
for l in $(grep -oE '"[A-Z][A-Z0-9]+\.[A-Z0-9]+"' site/site.js | tr -d '"' | sort -u) INT.6; do o=game/Assets/Resources/VO/$l.ogg; [ -f "$o" ] || o=audio/raw/site/$l.ogg; [ site/audio/$l.mp3 -nt "$o" ] || ffmpeg -v error -y -i "$o" -ac 1 -b:a 56k site/audio/$l.mp3; done
python3 - <<'P'
import glob, json, os, re
L = {l.split("|")[0].strip(): l.split("|", 3)[3].split("||")[0].strip() for f in ("script/lines.txt", "script/site_lines.txt") for l in open(f) if l.count("|") >= 3 and l[0] != "#"}
ids = sorted(os.path.basename(f)[:-4] for f in glob.glob("site/audio/*.mp3"))
E = [[json.loads(f'"{x}"') for x in m] for m in re.findall(r'new\("(\w+)", "([^"]+)", "([^"]+)", "[^"]*", "([^"]+)"', open("game/Assets/Scripts/Endings.cs").read())]; assert len(E) == 34, len(E)
U = [[int(n), json.loads(f'"{t}"')] for n, t in re.findall(r'new\((\d+), "\w+", "([^"]+)"', open("game/Assets/Scripts/Endings.cs").read())]; assert len(U) == 14, len(U)
open("site/lines.js", "w").write("// made by script/site.sh\nwindow.LINES = " + json.dumps({i: L[i] for i in ids}, indent=0, ensure_ascii=False) + "\nwindow.ENDINGS = " + json.dumps(E, ensure_ascii=False) + "\nwindow.UNLOCKS = " + json.dumps(U, ensure_ascii=False) + "\n")
P
for p in misanthropic deepsneak chart envydia yai days beta loop macrosoft lesson mistrial thanks deepmined models teamwrok safety; do [ site/img/p_$p.webp -nt game/Assets/Art/p_$p.png ] || cwebp -quiet -q 84 -resize 640 0 game/Assets/Art/p_$p.png -o site/img/p_$p.webp; done
for s in 64 180 512; do sips -z $s $s game/Assets/Icon/icon.png --out site/img/icon-$s.png >/dev/null; done
rm -rf build/pages; mkdir -p build/pages; cp -R site/ build/pages/; [ ! -d build/web ] || cp -R build/web build/pages/play; sed -i "" 's#<meta name="theme-color"#<link rel="icon" href="../img/icon-64.png">&#' build/pages/play/index.html; touch build/pages/.nojekyll
V=$V python3 - <<'P'
import os, subprocess, glob
V = os.environ["V"]; R = f"https://github.com/nearbycoder/make-no-mistakes/releases/download/v{V}/make-no-mistakes-{V}-"; f = "build/pages/index.html"; s = open(f).read()
alt = dict(misanthropic="Misanthropic. We are deeply worried about what we are building. Here it is.", deepsneak="DeepSneak. The same thing. $6.", chart="Our best model ever, in chart form. The bar for 52% is taller than the bar for 69%.", envydia="Invidious. In a gold rush, sell the shovels. Then fund the gold. Then fund people to buy shovels.", yai="Y-AI. Maximally truth-adjacent.", days="This workplace has gone 0 days without launching a new model.", beta="Beta. Personal superintelligence, in a pair of sunglasses.", loop="There is a human in the loop. More or less.", macrosoft="Macrosoft. Co-Passenger is now in your spreadsheet. And your notepad. And your keyboard. Hello.", lesson="The bitter lesson: more.", mistrial="Mistrial. Oui.", thanks="Every time you say thank you, a lake gets a bit smaller.", deepmined="Goggle DeepMined. We invented all of this in 2017. We put it in a drawer.", models="Which model should I use? A table of ten models with nearly the same name.", teamwrok="Team wrok.", safety="Safety is our number one priority. Of seven.")
s = s.replace("<!--posters-->", "".join(f'<button class="hang"><img src="img/p_{k}.webp" width="640" height="894" loading="lazy" alt="{v}"></button>' for k, v in alt.items()))
def mb(n): p = f"dist/make-no-mistakes-{V}-{n}"; return f"{os.path.getsize(p) / 1e6:.0f} MB" if os.path.exists(p) else "?"
rows = [("windows", "Windows", "windows.zip", "Windows 10 or 11, 64-bit. Extract the zip and start the game. If Windows says it protected your PC, choose More info, then Run anyway."), ("mac", "Mac", "mac.zip", "macOS 12 or newer, Apple silicon or Intel. It isn't notarised: the first time, allow it in System Settings, under Privacy & Security."), ("linux", "Linux", "linux.tar.gz", "64-bit x86. Unpack it and run MakeNoMistakes.x86_64."), ("android", "Android", "android.apk", "Android 8 or newer. Allow your browser to install apps, then open the file."), ("ios", "iPhone and iPad", "ios-unsigned.ipa", "iOS 15 or newer. The file is unsigned, so install it with AltStore or Sideloadly. The browser version is easier.")]
s = s.replace("<!--downloads-->", "\n    ".join(f'<li data-os="{o}"><b>{n}</b><span>{d}</span><a href="{R}{x}">{mb(x)} <span hidden>for {n}</span></a></li>'.replace(f">{mb(x)} <span hidden>", f' aria-label="Download for {n}, {mb(x)}">Download, {mb(x)}<span hidden>') for o, n, x, d in rows))
web = sum(os.path.getsize(p) for p in glob.glob("build/web/Build/web.*") + glob.glob("build/web/StreamingAssets/**/*.mp3", recursive=True)) / 1e6; s = s.replace("<!--web-->", f"{web:.0f}"); open(f, "w").write(s)
P
find build/pages -size +95M | sed 's/^/TOO BIG FOR GITHUB: /'; du -sh build/pages
