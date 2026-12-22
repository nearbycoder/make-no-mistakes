#!/usr/bin/env python3
"""The view from the roof: stars, and the Earth at night with its lights on. Needs numpy and Pillow. Writes game/Assets/Textures/space.jpg"""
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter
W, H = 4096, 2048; r = np.random.default_rng(12)
lon = ((np.arange(W) + .5) / W - .5) * 2 * np.pi; lat = (.5 - (np.arange(H) + .5) / H) * np.pi
la, lo = np.meshgrid(lat, lon, indexing="ij"); d = np.stack([np.cos(la) * np.sin(lo), np.sin(la), np.cos(la) * np.cos(lo)], -1).astype(np.float32)
G = r.random((64, 64, 64)).astype(np.float32)
def noise(p):
    i = np.floor(p).astype(int); f = p - i; f = f * f * (3 - 2 * f); o = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1): o = o + G[(i[..., 0] + a) % 64, (i[..., 1] + b) % 64, (i[..., 2] + c) % 64] * (f[..., 0] if a else 1 - f[..., 0]) * (f[..., 1] if b else 1 - f[..., 1]) * (f[..., 2] if c else 1 - f[..., 2])
    return o
def fbm(p, n=6): return sum(noise(p * 2 ** k + 7 * k) / 2 ** (k + 1) for k in range(n)) / (1 - .5 ** n)
img = np.zeros((H, W, 3), np.float32)
# stars, denser along a band
band = np.exp(-((d @ np.float32([.35, .55, -.76])) / .22) ** 2); haze = fbm(d * 5 + 20, 5); img += (band * np.clip(haze - .38, 0, 1) * .09)[..., None] * np.float32([.8, .82, 1])
n = 26000; v = r.normal(size=(n, 3)); v /= np.linalg.norm(v, axis=1, keepdims=True); keep = r.random(n) < .25 + .75 * np.exp(-((v @ np.float32([.35, .55, -.76])) / .25) ** 2); v = v[keep]
x = ((np.arctan2(v[:, 0], v[:, 2]) / (2 * np.pi) + .5) * W).astype(int) % W; y = ((.5 - np.arcsin(v[:, 1]) / np.pi) * H).astype(int).clip(1, H - 2); m = r.random(len(v)) ** 7 * 1.6 + .06; tint = np.float32([[1, .85, .7], [1, 1, 1], [.75, .85, 1]])[r.integers(0, 3, len(v))]
for k in range(len(v)):
    img[y[k], x[k]] += m[k] * tint[k]
    if m[k] > .6: img[y[k], (x[k] + 1) % W] += m[k] * .5 * tint[k]; img[y[k] + 1, x[k]] += m[k] * .4 * tint[k]
# the Earth: below and ahead
c = np.float32([.12, -1, .42]); c /= np.linalg.norm(c); D = 1.33; b = d @ c * D; disc = b * b - D * D + 1; hit = (disc > 0) & (b > 0); t = np.where(hit, b - np.sqrt(np.maximum(disc, 0)), 0); p = d * t[..., None] - c * D
q = p @ np.linalg.qr(r.normal(size=(3, 3)))[0].astype(np.float32); land = fbm(q * 1.9 + 30, 7); L = np.clip((land - .515) * 40, 0, 1); sun = np.float32([.9, .12, .75]); sun /= np.linalg.norm(sun); day = np.clip((p @ sun) * 4 + .15, 0, 1)
cloud = np.clip((fbm(q * 4.4 + 90 + .5 * fbm(q * 3, 3)[..., None], 6) - .52) * 5, 0, 1); green = np.float32([.09, .13, .05]) + fbm(q * 9, 4)[..., None] * np.float32([.2, .13, .06]); sea = np.float32([.012, .04, .1]); g = green * L[..., None] + sea * (1 - L[..., None])
lit = (g * (1 - cloud[..., None]) + cloud[..., None] * .75) * day[..., None] * 1.1; city = np.clip(fbm(q * 9 + 5, 3) - .5, 0, 1) * 5 * np.clip((noise(q * 620) - .66) * 4 * np.clip(fbm(q * 60, 3) * 2 - .75, 0, 1), 0, 1) * L * (1 - day) * (1 - .7 * cloud); lit += city[..., None] * np.float32([1.5, .95, .45]); lit += (cloud * (1 - day) * .012)[..., None] * np.float32([.6, .8, 1])
mu = np.where(hit, -(p * d).sum(-1), 0); rim = (1 - mu).clip(0, 1) ** 3; lit += rim[..., None] * np.float32([.16, .36, .85]) * (.12 + .9 * day)[..., None]; h2 = hit[..., None]; img = np.where(h2, lit, img)
near = np.sqrt(np.maximum(D * D - np.where(b > 0, b, 0) ** 2, 0)); halo = np.where(~hit & (b > 0), np.exp(-(near - 1) / .012), 0); pp = d * b[..., None] - c * D; img += halo[..., None] * np.float32([.22, .48, 1]) * (.1 + np.clip((pp @ sun) * 3 + .3, 0, 1))[..., None]
out = np.clip(1 - np.exp(-img * 1.7), 0, 1) ** (1 / 2.2); Image.fromarray((out * 255).astype(np.uint8)).save(Path(__file__).resolve().parent.parent / "game/Assets/Textures/space.jpg", quality=92); print("ok")
