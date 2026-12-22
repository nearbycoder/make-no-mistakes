"""Cut the trailer and the website's looping title from filmed pieces of the game (script/film.sh; the pieces are listed in CUT).   Usage: trailer.py"""
import subprocess, os, re, glob
from PIL import Image, ImageDraw, ImageFont
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); os.chdir(R); FPS = 30; V, S, M = ("game/Assets/Resources/" + x for x in ("VO/", "SFX/", "Music/")); I = "site/img/"
# piece, from, to (seconds inside the piece), extra sounds (file, when inside the piece, volume)
# or: piece, line, seconds before it, how long, extra sounds (from the start of the cut). Runs differ by a second or two, so these find their own place.
CUT = [("a", 0, 10.85, []), ("b", .3, 14.1, [(S + "key.ogg", 1.6, .5), (S + "dive.ogg", 7.4, .7)]), ("c", 0, 6.65, []), ("d", "OFF.4", .2, 9.1, []), ("e", "VIB.9", .22, 4.0, [(S + "glitch.ogg", .05, .35)]), ("p", "DEM.4", .3, 7.3, [(S + "applause.ogg", .1, .3)]), ("f", "SHP.8", .22, 4.2, [(S + "clip_rain.ogg", 0, .5)]),
       ("n", "ORB.6", .25, 3.1, []), ("g", "BOA.6", .2, 3.8, [(S + "notify.ogg", .1, .4), (S + "notify.ogg", 1.6, .4)]), ("j", "HAL.2", .25, 5.2, []), ("m", "BRI.9", .4, 3.6, []), ("o", "TEA.12", .3, 5.7, []), ("h", "HRS.1", .25, 7.2, []), ("k", 0, 11.5, [])]
def place(c):
    if not isinstance(c[1], str): return c
    w = float(re.search(rf"^FILM (\S+) {re.escape(c[1])} ", open(f".work/film/{c[0]}/log").read(), re.M)[1]); a = w - c[2]; assert a >= 0, c; return c[0], a, a + c[3], [(f, a + t, v) for f, t, v in c[4]]
CUT = [place(c) for c in CUT]
MUSIC = [("title", "a", "b", .5, 7.6), ("office", "c", "d", .42, None), ("coup", "e", "h", .42, None), ("title", "k", "k", .75, None)]   # track, first piece, last piece, volume, stop this far into the last piece
text = {l.split("|")[0].strip(): l.split("|", 3)[3].split("||")[0].strip() for l in open("script/lines.txt") if l.count("|") >= 3}
at, t, sounds, caps, frames = {}, 0, [], [], []
for n, a, b, fx in CUT:
    at[n] = (t, t + b - a); fs = sorted(glob.glob(f".work/film/{n}/*_f.jpg")); frames += fs[round(a * FPS):round(b * FPS)]
    for m in re.finditer(r"^FILM (\S+) (\S+) (\S+)", open(f".work/film/{n}/log").read(), re.M):
        w, L = float(m[1]), float(m[3])
        if a - .1 <= w and w + L <= b + .4: sounds.append((f"{V}{m[2]}.ogg", t + w - a, 1)); caps.append((t + w - a, t + w - a + L, text.get(m[2], "")))
    sounds += [(f, t + w - a, v) for f, w, v in fx]; t = len(frames) / FPS
W = ".work/film/cut"; subprocess.run(["rm", "-rf", W]); os.makedirs(W)
for i, f in enumerate(frames): os.link(f, f"{W}/{i:05d}.jpg")
card = Image.new("RGBA", (1920, 1080)); d = ImageDraw.Draw(card); F = lambda n, s: ImageFont.truetype(f"game/Assets/Fonts/{n}.ttf", s)
d.text((130, 944), "nearbycoder.github.io/make-no-mistakes", (255, 183, 77), F("Archivo-ExtraBold", 40)); d.text((130, 902), "Free, in your browser or on almost anything with a screen", (237, 232, 219), F("Archivo-Medium", 32)); card.save(W + "/card.png")
inp, fil = [], []
for i, (f, w, v) in enumerate(sounds): inp += ["-i", f]; fil.append(f"[{i}:a]aresample=48000,aformat=channel_layouts=stereo,volume={v},adelay={int(max(0, w) * 1000)}:all=1[s{i}]")
k = len(sounds); mus = []
for j, (f, a, b, v, stop) in enumerate(MUSIC):
    x, y = at[a][0], (at[b][0] + stop if stop else at[b][1]); inp += ["-stream_loop", "-1", "-i", f"{M}{f}.ogg"]; fil.append(f"[{k + j}:a]aresample=48000,aformat=channel_layouts=stereo,atrim=0:{y - x:.3f},afade=t=in:d=0.25,afade=t=out:st={y - x - 1 if a == 'k' else y - x - .3:.3f}:d={1 if a == 'k' else .3},volume={v},adelay={int(x * 1000)}:all=1[m{j}]")
fil.append("".join(f"[s{i}]" for i in range(k)) + f"amix=inputs={k}:normalize=0:duration=longest,asplit[vo][key]"); fil.append("".join(f"[m{j}]" for j in range(len(MUSIC))) + f"amix=inputs={len(MUSIC)}:normalize=0:duration=longest[mu]")
fil.append(f"[mu][key]sidechaincompress=threshold=.03:ratio=5:attack=40:release=500[duck];[duck][vo]amix=inputs=2:normalize=0:duration=longest,loudnorm=I=-16:TP=-1.5:LRA=11,apad,atrim=0:{t:.3f}[out]")
subprocess.run(["ffmpeg", "-v", "error", "-y", *inp, "-filter_complex", ";".join(fil), "-map", "[out]", "-ar", "48000", W + "/mix.wav"], check=True)
c = at["k"][0] + 7
subprocess.run(["ffmpeg", "-v", "error", "-y", "-framerate", str(FPS), "-i", W + "/%05d.jpg", "-loop", "1", "-framerate", str(FPS), "-i", W + "/card.png", "-i", W + "/mix.wav", "-filter_complex", f"[1]format=rgba,fade=t=in:st={c:.2f}:d=0.6:alpha=1[c];[0][c]overlay=shortest=1,fade=t=out:st={t - .7:.2f}:d=0.7,scale=out_color_matrix=bt709:out_range=tv,format=yuv420p[v]", "-map", "[v]", "-map", "2:a", "-c:v", "libx264", "-preset", "slow", "-crf", "23", "-maxrate", "5M", "-bufsize", "10M", "-colorspace", "bt709", "-color_primaries", "bt709", "-color_trc", "bt709", "-c:a", "aac", "-b:a", "160k", "-movflags", "+faststart", I + "trailer.mp4"], check=True)
T = lambda s: f"{int(s // 60):02d}:{s % 60:06.3f}"
open(I + "trailer.vtt", "w").write("WEBVTT\n\n" + "\n\n".join(f"{T(a)} --> {T(b)}\n{x}" for a, b, x in sorted(caps)) + "\n")
# the loop behind the title: fades into its own beginning
subprocess.run(["ffmpeg", "-v", "error", "-y", "-framerate", str(FPS), "-pattern_type", "glob", "-i", ".work/film/l/*_f.jpg", "-filter_complex", "[0]split[a][b];[a]trim=1:12,setpts=PTS-STARTPTS[x];[b]trim=0:1,setpts=PTS-STARTPTS[y];[x][y]xfade=transition=fade:duration=1:offset=10,scale=1600:-2:out_color_matrix=bt709:out_range=tv,format=yuv420p", "-an", "-c:v", "libx264", "-preset", "slow", "-crf", "24", "-movflags", "+faststart", I + "hero.mp4"], check=True)
print(f"{t:.1f} s, {len(caps)} lines"); [print(f"{a:6.2f} {b:6.2f} {x}") for a, b, x in sorted(caps)]
