"""Footsteps, from recordings of real feet (all CC0, see CREDITS.md) -> game/Assets/Resources/SFX/step_<surface><0-5>.ogg

    python audio/steps.py
"""
import subprocess, urllib.request
import numpy as np
from scipy.signal import butter, sosfilt, sosfiltfilt
from common import ROOT, write_ogg
from pathlib import Path
import real_sfx as real

SR, OUT, HOME = 48000, ROOT / "game/Assets/Resources/SFX", Path.home() / ".cache/sam-parable/steps"
FROM = "https://opengameart.org/sites/default/files/"
rng = np.random.default_rng(4)


def fetch(name):
    HOME.mkdir(parents=True, exist_ok=True)
    f = HOME / name
    if not f.exists():
        q = urllib.request.Request(FROM + name, headers={"User-Agent": "asset-fetch/1.0"})
        f.write_bytes(urllib.request.urlopen(q).read())
    d = HOME / f.stem
    if not d.exists():
        d.mkdir()
        subprocess.run(["bsdtar", "-xf", str(f), "-C", str(d)], check=True)
    return d


def rd(f):
    y = np.frombuffer(subprocess.run(["ffmpeg", "-v", "error", "-i", str(f), "-ac", "1", "-ar", str(SR), "-f", "f32le", "-"], capture_output=True, check=True).stdout, np.float32).astype(float)
    on = np.argmax(np.abs(y) > .06 * np.abs(y).max())
    y = y[max(0, on - int(.004 * SR)):]
    return y / np.sqrt(np.sort(y ** 2)[-int(.03 * SR):].mean())


def low(y, f, o=2): return sosfilt(butter(o, f, "low", fs=SR, output="sos"), y)
def high(y, f, o=2): return sosfilt(butter(o, f, "high", fs=SR, output="sos"), y)
def slow(y, k): return np.interp(np.arange(0, len(y), k), np.arange(len(y)), y)      # k < 1: longer and deeper


def mix(*parts, n=.5):
    y = np.zeros(int(n * SR))
    for gain, late, x in parts:
        i = int(late * SR); x = x[:len(y) - i]; y[i:i + len(x)] += gain * x
    return y


def thump(f=70, s=.045):
    t = np.arange(int(.2 * SR)) / SR
    return np.sin(2 * np.pi * f * t * (1 - .8 * t)) * np.exp(-t / s) * np.minimum(1, t / .006) * 1.4


def room(y, size, wet):
    """a little of the room it happens in"""
    n = int(size * SR); r = rng.standard_normal(n) * np.exp(-np.arange(n) / SR / (size / 5)); r = high(low(r, 3200), 250); r /= np.sqrt((r ** 2).sum())
    return np.pad(y, (0, n - 1)) + wet * np.convolve(y, r)


def finish(y, db):
    """as loud as it should be: the loudest 50 ms, in dB; then a soft end"""
    y = high(y, 100); n = int(.05 * SR); e = np.sqrt(np.convolve(y ** 2, np.ones(n) / n, "same").max()); y = y * 10 ** (db / 20) / e
    k = np.where(np.abs(y) > 10 ** (-62 / 20))[0]; y = y[:k[-1] + 1]; m = min(len(y), int(.06 * SR)); y[-m:] *= np.linspace(1, 0, m) ** 2
    a = int(.002 * SR); y[:a] *= np.linspace(0, 1, a)
    return y.astype("float32")


def main():
    f, m = fetch("Fantozzi-footsteps.7z"), fetch("metal_steps_48k24b.7z")
    stone, sand = ([rd(next(f.rglob(f"flac/Fantozzi-{k}{s}{i}.flac"))) for i in (1, 2, 3) for s in "LR"] for k in ("Stone", "Sand"))
    iron = [rd(next(m.rglob(f"metal_steps_{i:02d}.wav"))) for i in (2, 5, 9, 12, 15, 21)]
    y = real.high(real.rd(1318), 60)
    h = [k for k in real.hits(y, .28, .45)][4:]; shoe = [y[k - 200:k + int(.3 * SR)] for k in h[::max(1, len(h) // 6)][:6]]; shoe = [real.fade(x, .002, .12) / np.sqrt(np.sort(x ** 2)[-int(.03 * SR):].mean()) for x in shoe]
    for i in range(6):
        s, g, x, j = stone[i], sand[i], iron[i], rng.uniform(-1, 1)
        S = {
            # a shoe, through a carpet: the thud and a whisper of the pile
            "carpet": (mix((1, 0, low(low(s, 520), 900)), (.45, .002, thump(74 + 5 * j)), (.16, .03, low(high(slow(g, .9), 500), 1900))), -30),
            # leather on concrete; it shouldn't cut through what he is saying
            "hard": (room(mix((1, 0, low(low(shoe[i], 1500), 2600)), (.12, 0, low(s, 2200)), (.3, .002, thump(86 + 6 * j, .035)), n=.34), .4, .2), -35),
            "metal": (room(mix((.75, 0, low(s, 2600)), (.42, .004, low(x, 2400)), (.4, .002, thump(105 + 8 * j, .05))), .45, .22), -30),
            "grass": (mix((.8, 0, low(high(slow(g, .82), 250), 2100)), (.5, .004, thump(62 + 4 * j)), (.25, .05, low(slow(sand[(i + 3) % 6], .7), 1700))), -31),
            "sand": (mix((1, 0, low(slow(g, .68), 2600)), (.5, .01, thump(55 + 4 * j, .06)), (.3, .09, low(slow(sand[(i + 2) % 6], .6), 2000))), -31),
            # the coconuts are traditional
            "hoof": (room(mix((.8, 0, low(slow(s, 1.1), 1900)), (.5, .001, low(slow(x, 1.25), 1500)), (.6, .002, thump(92 + 8 * j, .04)), n=.24), .3, .15), -28),
        }
        for k, (y, db) in S.items():
            write_ogg(OUT / f"step_{k}{i}.ogg", finish(y, db), SR)
    print("36 steps")


if __name__ == "__main__":
    main()
