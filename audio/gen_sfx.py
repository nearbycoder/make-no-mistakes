#!/usr/bin/env python3
"""Every sound effect, synthesised from scratch with numpy. python3 audio/gen_sfx.py"""
from common import *
from scipy.signal import butter, sosfilt
SR, OUT = 44100, RES / "SFX"
rng = np.random.default_rng(7)
T = lambda d: np.arange(int(d * SR)) / SR
noise = lambda d: rng.standard_normal(int(d * SR))
def filt(y, lo=None, hi=None, o=2):
    if lo and hi: return sosfilt(butter(o, [lo, hi], "band", fs=SR, output="sos"), y)
    return sosfilt(butter(o, lo or hi, "high" if lo else "low", fs=SR, output="sos"), y)
env = lambda t, a, d: np.minimum(1, t / a) * np.exp(-t / d)
def sweep(f): return np.sin(2 * np.pi * np.cumsum(f) / SR)
def modes(d, fs, ds, amps=None):
    t = T(d); return sum((amps[i] if amps else 1 / (i + 1)) * np.sin(2 * np.pi * f * t + i) * np.exp(-t / q) for i, (f, q) in enumerate(zip(fs, ds)))
def put(n, y, at): i = int(at * SR); y = y[:max(0, len(n) - i)]; n[i:i + len(y)] += y; return n
def verb(y, d=.8, wet=.25, lo=5000):
    ir = filt(noise(d), None, lo) * np.exp(-T(d) / (d / 4)); ir /= np.sqrt((ir ** 2).sum())
    n = len(y) + len(ir); w = np.fft.irfft(np.fft.rfft(y, n) * np.fft.rfft(ir, n), n); return np.pad(y, (0, len(ir))) * (1 - wet) + w * wet
def looped(y, x=.7): n = int(x * SR); r = np.linspace(0, 1, n) ** .5; o = y[n:].copy(); o[-n:] = o[-n:] * r[::-1] + y[:n] * r; return o
S = {}
def sfx(peak=-3, stereo=False):
    def w(f): S[f.__name__] = (f, peak); return f
    return w
def step(lo, hi, d, thump=0, grit=0):
    y = filt(noise(.28), lo, hi) * env(T(.28), .004, d); y += thump * np.sin(2 * np.pi * 75 * T(.28)) * env(T(.28), .004, .04); return y + grit * filt(noise(.28), 2500) * env(T(.28), .02, .05) * (rng.random(len(y)) > .7)
# footsteps are recordings: steps.py
@sfx(-11)
def hover(): return filt(noise(.04), 2200, 7000) * env(T(.04), .0005, .0025) + .35 * np.sin(2 * np.pi * 2300 * T(.04)) * env(T(.04), .0005, .005)
@sfx(-7)
def unlock():
    y = np.zeros(int(1.8 * SR)); [put(y, modes(1.3, [f, 2 * f, 3.01 * f], [.6, .25, .12]) * v, a) for f, v, a in ((523, .7, 0), (784, .8, .09), (1046, 1, .19))]; return verb(put(y, .25 * filt(noise(.5), 3000, 9000) * np.sin(np.pi * T(.5) / .5) ** 2, .02), 1.1, .25)
@sfx(-6)
def click(): return filt(noise(.05), 1500, 7000) * env(T(.05), .0005, .004) + .5 * np.sin(2 * np.pi * 1900 * T(.05)) * env(T(.05), .0005, .006)
@sfx(-5)
def key(): return filt(noise(.09), 700, 5000) * env(T(.09), .0005, .009) + .5 * np.sin(2 * np.pi * 260 * T(.09)) * env(T(.09), .001, .014)
@sfx(-3)
def button():
    y = np.zeros(int(.4 * SR)); put(y, filt(noise(.08), 300, 3000) * env(T(.08), .001, .012) + np.sin(2 * np.pi * 110 * T(.08)) * env(T(.08), .001, .03), 0); return verb(put(y, .4 * filt(noise(.05), 900, 5000) * env(T(.05), .001, .006), .11), .3, .15)
@sfx(-6)
def ding(): return verb(modes(1.6, [1318, 2637, 3960, 5280], [.7, .4, .2, .1]), 1, .25)
@sfx(-5)
def reward():
    y = np.zeros(int(1.0 * SR)); [put(y, modes(.8, [f, 2 * f, 3 * f], [.3, .15, .08]), i * .07) for i, f in enumerate((784, 988, 1175, 1568))]; return verb(y, .7, .2)
@sfx(-7)
def wrong(): t = T(.55); s = np.sign(np.sin(2 * np.pi * 146 * t)) + np.sign(np.sin(2 * np.pi * 155 * t)); return filt(s, None, 1500) * (np.minimum(1, t / .005)) * (((t < .2) | (t > .27)) & (t < .5))
@sfx(-6)
def right(): y = np.zeros(int(.9 * SR)); [put(y, modes(.6, [f, 2 * f], [.25, .1]), a) for f, a in ((880, 0), (1318, .12))]; return verb(y, .5, .2)
@sfx(-4)
def door_close(): y = np.zeros(int(.5 * SR)); put(y, filt(noise(.3), 60, 900) * env(T(.3), .002, .05) + np.sin(2 * np.pi * 68 * T(.3)) * env(T(.3), .002, .08), .04); return verb(put(y, .4 * filt(noise(.05), 900, 4000) * env(T(.05), .001, .008), .1), .5, .2)
@sfx(-2)
def vault(): y = np.zeros(int(2.6 * SR)); [put(y, modes(.7, [90, 212, 377, 590], [.3, .2, .1, .05]) + .4 * filt(noise(.7), 200, 2500) * env(T(.7), .002, .03), a) for a in (0, .35, .6)]; t = T(1.6); put(y, .4 * filt(noise(1.6), 60, 420) * np.sin(np.pi * t / 1.6), .9); return verb(y, 1.6, .3)
@sfx(-7)
def lift_ding(): return verb(np.concatenate([modes(.35, [1046, 2093, 3135], [.6, .3, .15]), modes(1.3, [784, 1568, 2350], [.7, .35, .2])]), 1, .25)
@sfx(-14)
def lift_hum(): t = T(5); return looped(filt(noise(5), 40, 260) * .6 + .5 * np.sin(2 * np.pi * 55 * t) + .2 * np.sin(2 * np.pi * 110.4 * t))
def _whoosh(d, top):
    y = noise(d); t = T(d); c = 150 + top * np.sin(np.pi * t / d) ** 2; o = np.zeros_like(y); s = s2 = 0.
    a = 1 - np.exp(-2 * np.pi * c / SR)
    for i in range(len(y)): s += a[i] * (y[i] - s); s2 += a[i] * (s - s2); o[i] = s2
    return filt(o, 90) * np.sin(np.pi * t / d) ** 1.5
S["whoosh"] = (lambda: _whoosh(1.1, 3500), -5); S["cloth"] = (lambda: _whoosh(1.8, 1400) * (1 + .5 * np.sin(2 * np.pi * 9 * T(1.8))), -5)
@sfx(-2)
def dive(): t = T(4.2); r = t / 4.2; y = sweep(60 + 900 * r ** 3) * .4 + sweep(90 + 1350 * r ** 3) * .25 + filt(noise(4.2), 300, 6000) * r ** 2 * .7; y *= np.minimum(1, t / .4) * np.minimum(1, (4.2 - t) / .08); return verb(y * (.7 + .3 * np.sign(np.sin(2 * np.pi * (6 + 22 * r) * t))), 1.5, .3)
@sfx(-3)
def boom(): t = T(2.2); return verb(sweep(34 + 60 * np.exp(-t * 9)) * np.exp(-t / .5) + .4 * filt(noise(2.2), None, 500) * np.exp(-t / .18), 2, .3)
@sfx(-3)
def power_down(): t = T(3.2); f = 220 * np.exp(-t * 1.1) + 20; return verb((sweep(f) + .5 * sweep(2 * f) + .3 * sweep(3.01 * f)) * np.minimum(1, t / .02) * (1 - t / 3.2) ** .7, 1.2, .25)
@sfx(-4)
def clunk(): return verb(modes(.6, [58, 121, 310, 640], [.18, .1, .05, .03]) + .5 * filt(noise(.6), 200, 2200) * env(T(.6), .001, .02), 1.3, .35)
@sfx(-4)
def spark(): y = np.zeros(int(.9 * SR)); [put(y, filt(noise(.05), 1800, 12000) * env(T(.05), .0003, .008) * rng.uniform(.3, 1), a) for a in np.sort(rng.random(22) ** 2 * .7)]; return y + .3 * np.sign(np.sin(2 * np.pi * 100 * T(.9))) * np.exp(-T(.9) / .15) * (rng.random(len(y)) > .5)
for i, f in enumerate((3900, 4400, 5100)): S[f"clip{i}"] = (lambda f=f: modes(.5, [f, f * 1.47, f * 2.09, f * 2.9], [.09, .07, .04, .03]), -9)
@sfx(-5)
def pop(): t = T(.25); return sweep(900 * np.exp(-t * 25) + 180) * env(t, .001, .03) + .5 * filt(noise(.25), 800, 6000) * env(t, .001, .03)
@sfx(-14)
def servers(): t = T(8); return looped(filt(noise(8), 150, 1500) * .5 + sum(np.sin(2 * np.pi * f * t + f) * a for f, a in ((60, .5), (119.7, .35), (239, .12), (357, .09), (1180, .02))), 1)
@sfx(-22)
def room(): t = T(8); return looped(filt(noise(8), 60, 480) + .15 * np.sin(2 * np.pi * 100 * t) + .05 * np.sin(2 * np.pi * 200 * t), 1)
@sfx(-9)
def wind(): y = filt(noise(8), 180, 700); g = np.interp(np.arange(len(y)), np.linspace(0, len(y), 17), np.r_[rng.uniform(.3, 1, 16), .5]); return looped(y * g, 1)
@sfx(-6)
def glitch(): y = np.zeros(int(.7 * SR)); [put(y, np.sign(np.sin(2 * np.pi * rng.choice((110, 220, 440, 880, 1760, 3000)) * T(d))) * rng.uniform(.2, .6), a) for a, d in zip(np.sort(rng.random(14) * .6), rng.uniform(.01, .07, 14))]; return y
@sfx(-6)
def notify(): y = np.zeros(int(.7 * SR)); [put(y, modes(.5, [f, 2 * f], [.12, .05]), a) for f, a in ((660, 0), (990, .09))]; return y
@sfx(-6)
def swell(): t = T(3); return verb(sum(np.sin(2 * np.pi * f * t * (1 + .001 * i)) for i, f in enumerate((130.8, 196, 261.6, 329.6, 392, 523))) * np.sin(np.pi * t / 3) ** 2, 2, .4)
S["whoosh"] = (lambda: _whoosh(1.1, 3500), -5)
# ---- version 2: the other floors
@sfx(-6)
def land(): return put(np.zeros(int(.4 * SR)), step(90, 900, .05, 1.4), 0) + put(np.zeros(int(.4 * SR)), .3 * step(400, 2400, .03), .03)
@sfx(-6)
def torch(): return filt(noise(.07), 1200, 6000) * env(T(.07), .0004, .005) + .6 * np.sin(2 * np.pi * 900 * T(.07)) * env(T(.07), .0005, .008)
@sfx(-5)
def ring():
    y = np.zeros(int(3 * SR)); t = T(.42); b = (np.sin(2 * np.pi * 1180 * t) + .8 * np.sin(2 * np.pi * 1475 * t) + .4 * np.sin(2 * np.pi * 2650 * t)) * (.55 + .45 * np.sign(np.sin(2 * np.pi * 22 * t))) * np.minimum(1, t / .01) * np.minimum(1, (.42 - t) / .05); put(y, b, 0); put(y, b, .6); return y
@sfx(-5)
def receiver(): y = np.zeros(int(.45 * SR)); put(y, filt(noise(.08), 400, 4000) * env(T(.08), .0008, .012), 0); return put(y, .7 * filt(noise(.08), 300, 3000) * env(T(.08), .0008, .016), .11)
@sfx(-14)
def belt(): t = T(6); y = filt(noise(6), 70, 420) * .6 + .3 * np.sign(np.sin(2 * np.pi * 47 * t)) * .3; [put(y, .8 * filt(noise(.05), 500, 2600) * env(T(.05), .001, .01), a) for a in np.arange(0, 5.9, .5)]; return looped(filt(y, 50, 3000))
@sfx(-6)
def balloon(): t = T(.7); return filt(np.sign(np.sin(2 * np.pi * np.cumsum(300 + 500 * t / .7 + 90 * np.sin(2 * np.pi * 34 * t)) / SR)) * .3 + noise(.7) * .5, 500, 3800) * np.sin(np.pi * t / .7) ** .7
@sfx(-5)
def tram_bell(): y = np.zeros(int(1.6 * SR)); [put(y, modes(1, [1760, 2790, 4200], [.35, .2, .1]), a) for a in (0, .22)]; return y
@sfx(-3)
def thud(): return verb(modes(.5, [70, 140, 260], [.12, .07, .04]) + .7 * filt(noise(.5), 150, 1800) * env(T(.5), .001, .03), .6, .2)
@sfx(-4)
def lever(): y = np.zeros(int(.9 * SR)); put(y, _whoosh(.3, 900), 0); return verb(put(y, modes(.5, [140, 330, 760, 1500], [.12, .08, .05, .03]) + .4 * filt(noise(.5), 500, 3500) * env(T(.5), .001, .015), .24), .6, .2)
@sfx(-7)
def buzzer(): t = T(.9); return filt(np.sign(np.sin(2 * np.pi * 98 * t)) + .5 * np.sign(np.sin(2 * np.pi * 196.6 * t)), None, 1800) * np.minimum(1, t / .01) * np.minimum(1, (.9 - t) / .02)
@sfx(-5)
def bell(): return verb(modes(2.4, [620, 1240, 1870, 2510, 3310], [1, .7, .4, .25, .15]), 1, .2)
@sfx(-16)
def tick(): y = np.zeros(int(2 * SR)); put(y, filt(noise(.03), 1500, 6000) * env(T(.03), .0004, .003), 0); return put(y, .7 * filt(noise(.03), 1100, 4500) * env(T(.03), .0004, .003), 1)
@sfx(-5)
def power_up(): t = T(4.5); f = 24 + 230 * (t / 4.5) ** 2; return verb((sweep(f) + .5 * sweep(2 * f) + .3 * sweep(3.01 * f)) * np.minimum(1, t / .3) * np.minimum(1, (4.5 - t) / .6), 1.2, .25)
@sfx(-12)
def reactor(): t = T(8); return looped(sum(np.sin(2 * np.pi * f * t) * a for f, a in ((50, 1), (100, .5), (150, .3), (75.3, .25))) * (.8 + .2 * np.sin(2 * np.pi * .5 * t)) + .5 * filt(noise(8), 40, 300), 1)
@sfx(-6)
def tannoy(): y = np.zeros(int(1.8 * SR)); [put(y, modes(1.1, [f, 2 * f, 3 * f], [.6, .3, .1]), a) for f, a in ((659, 0), (523, .35), (392, .7))]; return filt(verb(y, .8, .3), 350, 3200)
@sfx(-13)
def tense(): t = T(8); return looped(sum(np.sin(2 * np.pi * f * t) for f in (55, 58.3, 110.6)) * (.6 + .4 * np.sin(2 * np.pi * .25 * t)), 1)
@sfx(-15)
def space(): t = T(10); return looped(sum(np.sin(2 * np.pi * f * t + f) * a * (1 + .5 * np.sin(2 * np.pi * t / p)) for f, a, p in ((82.4, .5, 5), (123.5, .3, 10), (247, .06, 3.33), (41.2, .5, 2.5))) + .06 * filt(noise(10), 200, 700), 1)
import sys
import re; REAL = set(re.findall(r"^def (\w+)\(\)", (ROOT / "audio/real_sfx.py").read_text(), re.M)) | {"clip0", "clip1", "clip2"}   # recordings now: real_sfx.py
for n, (f, pk) in S.items():
    if n in REAL: continue
    if len(sys.argv) > 1 and n not in sys.argv[1:]: continue
    y = np.asarray(f(), dtype=np.float64); y = y / np.abs(y).max() * 10 ** (pk / 20)
    write_ogg(OUT / f"{n}.ogg", y, SR, .4)
print(len(S), "sounds")
