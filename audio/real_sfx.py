"""The sound effects that are recordings rather than arithmetic -> game/Assets/Resources/SFX

Nearly all from BigSoundBank.com by Joseph Sardin, CC0 (https://bigsoundbank.com/licenses.html). The number is the number of the sound there.
Clothes and creaks are from RPG sounds by Kenney (www.kenney.nl), CC0.

    python audio/real_sfx.py [name...]
"""
import subprocess, sys, urllib.request
import numpy as np
from pathlib import Path
from scipy.signal import butter, sosfilt
from common import ROOT, write_ogg

SR, OUT, HOME = 48000, ROOT / "game/Assets/Resources/SFX", Path.home() / ".cache/sam-parable/bsb"
rng = np.random.default_rng(11)
CLICK, CLICK_AT = 27, (0, 1.2)      # the switch on a power strip
S = {}


def rd(n, a=0, d=None, stereo=False):
    HOME.mkdir(parents=True, exist_ok=True)
    f = HOME / f"{n:04d}.mp3"
    if not f.exists():
        q = urllib.request.Request(f"https://bigsoundbank.com/UPLOAD/mp3/{n:04d}.mp3", headers={"User-Agent": "asset-fetch/1.0"})
        f.write_bytes(urllib.request.urlopen(q).read())
    cut = ["-ss", str(a)] + (["-t", str(d)] if d else [])
    y = np.frombuffer(subprocess.run(["ffmpeg", "-v", "error", *cut, "-i", str(f), "-ac", "2" if stereo else "1", "-ar", str(SR), "-f", "f32le", "-"], capture_output=True, check=True).stdout, np.float32).astype(float)
    return y.reshape(-1, 2) if stereo else y


def low(y, f, o=2): return sosfilt(butter(o, f, "low", fs=SR, output="sos"), y, axis=0)
def high(y, f, o=2): return sosfilt(butter(o, f, "high", fs=SR, output="sos"), y, axis=0)
def speed(y, k): return np.interp(np.arange(0, len(y) - 1, k), np.arange(len(y)), y)      # k > 1: shorter and higher
def rms(y): return np.sqrt((y ** 2).mean())


def fade(y, a=.004, b=.05):
    y = y.copy(); a, b = max(1, int(a * SR)), min(len(y), int(b * SR)); w = np.ones(len(y)); w[:a] *= np.linspace(0, 1, a); w[-b:] *= np.linspace(1, 0, b) ** 1.5
    return y * (w[:, None] if y.ndim == 2 else w)


def loop(y, x=.8):
    """the end runs into the beginning"""
    n = int(x * SR); r = np.linspace(0, 1, n) ** .5; r = r[:, None] if y.ndim == 2 else r
    o = y[n:].copy(); o[-n:] = o[-n:] * r[::-1] + y[:n] * r
    return o


def hits(y, gap=.15, part=.2):
    """where things land"""
    n = SR // 200; e = np.array([np.abs(y[i:i + n]).max() for i in range(0, len(y) - n, n)]); o = []
    for i in range(1, len(e)):
        if e[i] > part * e.max() and e[i] > 2.5 * e[i - 1] and (not o or i * n - o[-1] > gap * SR): o.append(i * n)
    return o


def put(y, x, t, g=1.):
    i = int(t * SR); x = x[:max(0, len(y) - i)]; y[i:i + len(x)] += g * x
    return y


def room(y, s, wet, top=3500):
    n = int(s * SR); r = low(rng.standard_normal(n) * np.exp(-np.arange(n) / SR / (s / 6)), top); r /= np.sqrt((r ** 2).sum())
    return np.pad(y, (0, n - 1)) + wet * np.convolve(y, r)


def sfx(db):
    """db: how loud its loudest 50 ms are"""
    def w(f): S[f.__name__] = (f, db); return f
    return w


def first(y, part=.05, before=.004):
    i = np.argmax(np.abs(y) > part * np.abs(y).max()); return y[max(0, i - int(before * SR)):]


def nail():
    y = high(rd(461), 900); h = hits(y, .3, .12); return y, h


@sfx(-13)
def neigh(): return fade(room(low(first(rd(863))[:int(1.6 * SR)], 4200), .7, .15), .02, .5)
@sfx(-20)
def munch():
    """hay: the dry end of it"""
    y = high(rd(990, 6, 1.9), 900); t = np.arange(len(y)) / SR; c = np.abs(np.sin(np.pi * t / .48)) ** .7
    z = high(rd(1251, 9, 1.9), 1400); return fade(y / rms(y) * c + .5 * z[:len(y)] / rms(z) * c ** 2, .03, .35)
@sfx(-31)
def nature():
    """a morning in the country, from across a field"""
    y = rd(1906, 6, 46, True); return loop(low(high(y, 220), 3000, 1), 3)
@sfx(-27)
def night():
    """a cricket, a little wind, and one owl who lives a long way off"""
    c = low(high(rd(1020, 3, 30), 900), 5200); n = len(c); o = np.stack([c, np.roll(c, int(.9 * SR)) * .8], 1) / rms(c); w = low(high(rng.standard_normal((n, 2)), 120), 420); g = np.interp(np.arange(n), np.linspace(0, n, 9), rng.uniform(.4, 1.2, 9)); o = .35 * o + w / rms(w) * g[:, None]
    u = low(rd(1764), 1500); u = room(fade(u, .02, .3) / np.abs(u).max(), 2.2, 1.4, 1400)[: 10 * SR]; k = int(11 * SR); o[k:k + len(u)] += u[:, None] * [1.6, 2.4]; return loop(o, 2)
@sfx(-26)
def crowd(): return loop(low(room_st(rd(3515, 24, 9, True)), 1500), 1)
def room_st(y): return np.stack([low(room(high(y[:, k], 140), .7, .5)[:len(y)], 3200) for k in (0, 1)], 1)
@sfx(-22)
def cheer(): return fade(first(rd(236)), .01, .5)
@sfx(-23)
def applause(): return fade(rd(3518, 2.2, 6.2, True), .25, 1.4)
def busiest(y, d):
    w = int(d * SR); return y[int(np.argmax([rms(y[i:i + w]) for i in range(0, len(y) - w, SR // 50)])) * (SR // 50):][:w]


def join(parts, x):
    """one after another, each running into the next"""
    o, k = parts[0], int(x * SR); r = np.linspace(0, 1, k) ** .5
    for p in parts[1:]: o = np.concatenate([o[:-k], o[-k:] * r[::-1] + p[:k] * r, p[k:]])
    return o


def kenney(n):
    """RPG sounds by Kenney (www.kenney.nl), CC0"""
    d = HOME.parent / "kenney"; f = d / f"{n}.ogg"
    if not f.exists():
        import io, zipfile
        d.mkdir(parents=True, exist_ok=True); q = urllib.request.Request("https://opengameart.org/sites/default/files/RPGsounds_Kenney.zip", headers={"User-Agent": "asset-fetch/1.0"}); z = zipfile.ZipFile(io.BytesIO(urllib.request.urlopen(q).read()))
        for m in z.namelist():
            if m.endswith(".ogg"): (d / m.split("/")[-1]).write_bytes(z.read(m))
    y = np.frombuffer(subprocess.run(["ffmpeg", "-v", "error", "-i", str(f), "-ac", "1", "-ar", str(SR), "-f", "f32le", "-"], capture_output=True, check=True).stdout, np.float32).astype(float); return y / np.abs(y).max()


def thump(a, b, tau):
    t = np.arange(int(.25 * SR)) / SR; return np.sin(2 * np.pi * (a * t - (a - b) * t * t * 2)) * np.exp(-t / tau)


def mix(d, *parts):
    """(sound, how fast, when, how loud)..."""
    o = np.zeros(int(d * SR))
    for x, k, t, g in parts: put(o, fade(speed(kenney(x) if isinstance(x, str) else x, k), .002, .03), t, g)
    return o


@sfx(-17)
def quack(): return fade(first(rd(879, 0, 1.2))[:int(.7 * SR)], .002, .15)
@sfx(-22)
def sandy(): return fade(low(speed(busiest(high(rd(510), 500), .8), .85), 5000), .08, .35)
@sfx(-19)
def shutter(): return fade(rd(1497)[-int(2.6 * SR):], .12, .25)
@sfx(-25)
def kettle():
    """an electric one, all the way: it hisses, it rumbles, it boils, it clicks, it thinks about what it has done"""
    end = 17.5; k = join([high(rd(1154, a, 5), 90) for a in (1.5, 5, 11, 17, 23)], 1.6)[:int(end * SR)]; t = np.arange(len(k)) / SR; o = np.zeros(int((end + 2.6) * SR)); put(o, k / rms(k) * np.interp(t, [0, 5, 9, end], [.14, .3, .8, 1]), 0, .7)
    b = join([high(rd(491, .1, 6.6), 150)] * 3, 1.2)[:int((end - 5) * SR)]; b = b / rms(b) * np.interp(np.arange(len(b)) / SR, [0, 4, len(b) / SR], [0, .9, 1]); put(o, low(b, 3200), 5, .6)
    t = np.arange(len(o)) / SR; o *= np.where(t < end, 1, np.exp(-(t - end) / .28)); x = high(rd(149, 2, 2.6), 200); put(o, low(x / rms(x), 2600) * np.exp(-np.linspace(0, 5, len(x))), end - .02, .4)
    c = high(first(rd(CLICK, *CLICK_AT)), 400)[:int(.12 * SR)]; put(o, fade(c / np.abs(c).max(), .001, .05), end - .03, 4); return fade(o, .8, .6)
@sfx(-23)
def cloth():
    return fade(low(mix(1.1, ("cloth1", .8, 0, 1), (thump(80, 45, .06), 1, .42, .8), ("cloth1", .68, .45, .35)), 5000), .003, .25)
@sfx(-25)
def crouch(): return fade(mix(.7, ("cloth1", .85, 0, 1)), .003, .1)
@sfx(-20)
def jump(): return fade(mix(.45, ("cloth1", 1.12, 0, 1), (thump(95, 60, .035), 1, 0, .5)), .006, .12)
@sfx(-20)
def strain():
    """something that won't come out: two creaks, low and dry, and then it settles back where it was"""
    return fade(mix(1.95, ("handleSmallLeather", .55, 0, .8), ("creak3", .7, .35, .9), ("handleSmallLeather2", .5, .7, .8), ("creak3", .62, 1.05, .8), (low(kenney("dropLeather"), 1200), 1, 1.5, .7), (thump(85, 50, .05), 1, 1.52, .7)), .005, .25)
@sfx(-20)
def bake_flour(): return fade(low(speed(busiest(high(rd(510), 500), .7), .9), 3600), .06, .35)
@sfx(-20)
def bake_eggs():
    """a carrot, standing in for a shell, and then what was in it"""
    c = first(high(rd(1598), 500)); w = low(kenney("dropLeather"), 700); return fade(mix(.8, (c / np.abs(c).max(), 1.25, 0, .8), (w / np.abs(w).max(), 1.1, .24, .9)), .002, .15)
@sfx(-20)
def bake_butter(): w = low(kenney("dropLeather"), 900); return fade(mix(.6, (w / np.abs(w).max(), .85, 0, 1), (thump(130, 80, .05), 1, .01, .6)), .003, .15)
@sfx(-20)
def bake_lemons(): c = high(rd(2068), 200); h = hits(c, .4, .3); x = [c[i - 200:i + int(.3 * SR)] / np.abs(c[i:i + 9000]).max() for i in h[:2]]; return fade(mix(1.0, *[(y, 1, .32 * k, .8) for k, y in enumerate(x)], (thump(150, 95, .04), 1, .66, .8), (thump(150, 95, .04), 1, .8, .5)), .002, .15)
@sfx(-24)
def door_open(): return fade(first(rd(2418), .1)[:int(1.25 * SR)], .004, .55)
@sfx(-24)
def drip():
    y = high(rd(1384), 300); h = hits(y, .25, .15); o = np.zeros(int(9 * SR)); t = .5
    while t < 8:
        i = h[rng.integers(len(h))]; put(o, room(fade(y[i - 200:i + int(.3 * SR)], .001, .12), 1.6, .8, 4500), t, rng.uniform(.35, 1)); t += rng.uniform(.45, 1.9)
    return loop(o + .012 * np.abs(o).max() * low(rng.standard_normal(len(o)), 400), 1)
@sfx(-25)
def fire(): y = rd(31, 9, 7); return loop(high(y, 70) + 1.4 * low(high(rng.standard_normal(len(y)), 60), 260) * rms(y) * (1 + .4 * np.sin(np.arange(len(y)) / SR * 2 * np.pi * .7)), .9)
@sfx(-20)
def gasp():
    """a public gallery: a breath in, and then sixteen people say so (local voices, Kokoro)"""
    import soundfile as sf
    o = np.zeros((int(1.9 * SR), 2)); V = sorted((HOME.parent / "oh").glob("*.wav"))
    for k in range(40):
        a, r = sf.read(V[k % len(V)]); a = first(np.interp(np.arange(0, len(a), r / SR), np.arange(len(a)), a)); a = speed(a, rng.uniform(.88, 1.16))[:int(rng.uniform(.35, .75) * SR)]; a = fade(a, .02, .2) / rms(a); far = rng.uniform(.3, 1); a = low(a, 1200 + 2600 * far); p = rng.uniform(.15, .85)
        for c in (0, 1): i = int((.12 + abs(rng.normal(0, .09))) * SR); x = a[:len(o) - i]; o[i:i + len(x), c] += x * far * (p if c else 1 - p)
    b = high(rd(1345), 300); w = int(.4 * SR)
    for k in range(14): j = int(rng.uniform(0, 20) * SR); x = speed(b[j:j + w], rng.uniform(.9, 1.3)); put(o[:, k % 2], fade(x, .08, .2) / rms(x), rng.uniform(0, .12), .22)
    return fade(np.stack([room(o[:, c], 1.1, .7)[:int(2.1 * SR)] for c in (0, 1)], 1), .02, .7)
@sfx(-21)
def pen(): return fade(high(rd(3238, .18, 1.25), 300), .01, .12)
@sfx(-17)
def plate(): y = high(rd(1190), 200); h = hits(y, .6, .25); i = h[1]; return fade(low(y[i - 200:i + int(.4 * SR)], 7000), .001, .2)
@sfx(-24)
def pour(): return fade(high(rd(3312, .15, 3.6), 150), .08, .5)
@sfx(-18)
def scan(): return fade(low(high(rd(1415, .3, 2.7), 120), 6000), .05, .4)
@sfx(-14)
def smash(): return fade(first(rd(1643)), .001, .4)
@sfx(-21)
def trolley(): return loop(low(high(rd(3525, 9.5, 6.4), 60), 5000), 1)
@sfx(-12)
def burst():
    """a cork the size of a shed"""
    o = np.zeros(int(3 * SR)); p = first(rd(648), .1); put(o, speed(p, .42) / np.abs(p).max(), 0, 1); put(o, p / np.abs(p).max(), 0, .8); t = np.arange(int(.5 * SR)) / SR; put(o, np.sin(2 * np.pi * (95 * t - 60 * t ** 2)) * np.exp(-t / .1), 0, .7)
    n = int(1.7 * SR); t = np.linspace(0, 1, n); z = high(low(rng.standard_normal(n), 2600), 500) * (1 - t) ** 1.6 * (.6 + .4 * np.sign(np.sin(2 * np.pi * np.cumsum(70 - 38 * t) / SR))); put(o, z / np.abs(z).max(), .16, .22); return fade(room(o, .8, .25)[:len(o)], .001, .5)
@sfx(-21)
def page(): return fade(first(rd(164), .1), .003, .08)
@sfx(-20)
def paper(): return fade(high(rd(1251, 7.1, .6), 200), .03, .2)


def clips():
    y, h = nail(); o = []
    for i in h:
        x = low(speed(y[i - 150:i + int(.42 * SR)], 1.7), 6500)[:int(.17 * SR)]; o.append(x * np.exp(-np.arange(len(x)) / SR / .035) / np.abs(x).max())
    return o


for k in range(3): S[f"clip{k}"] = (lambda k=k: clips()[k * 2], -19)
@sfx(-20)
def clip_rain():
    c = clips(); o = np.zeros(int(7 * SR)); t = 0
    while t < 6.9: x = c[rng.integers(len(c))]; g = rng.uniform(.08, .7) ** 1.6; put(o, low(fade(speed(x, rng.uniform(.8, 1.15))[:int(.07 * SR)], .0005, .055), rng.uniform(1800, 5000)), t, g); t += rng.exponential(.026)
    return loop(o, .9)


def main():
    for n, (f, db) in S.items():
        if sys.argv[1:] and n not in sys.argv[1:]: continue
        y = np.asarray(f()); m = y.mean(1) if y.ndim == 2 else y; k = int(.05 * SR); e = max(rms(m[i:i + k]) for i in range(0, max(1, len(m) - k), k // 2)); y = y * 10 ** (db / 20) / e; p = np.abs(y).max()
        if p > .97: y = np.tanh(y / p * 1.6) / np.tanh(1.6) * .97 if p < 1.8 else np.tanh(y * 1.1) * .97
        write_ogg(OUT / f"{n}.ogg", y.astype("float32"), SR); print(f"{n} {len(y) / SR:.2f}s peak {p:.2f}")


if __name__ == "__main__":
    main()
