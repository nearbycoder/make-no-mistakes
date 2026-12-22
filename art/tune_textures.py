#!/usr/bin/env python3
"""Calm the scanned colours down so that Unity's tint decides them: less saturation, less blotch. Run after prep_textures.py.
Also draws the office's suspended ceiling, and records each texture's average for Setup.cs. Needs Pillow and numpy."""
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import numpy as np
from PIL import Image, ImageFilter
R = Path(__file__).resolve().parent.parent; T = R / "game/Assets/Textures"; S = R / ".work/ph/tex"
# name: (how much colour to keep, how much contrast to keep)
TUNE = dict(dirty_carpet=(.12, .8), painted_plaster_wall=(.1, .4), beige_wall_001=(.3, .5), factory_wall=(.12, .55), wool_boucle=(.1, .5), jogging_melange=(.1, .9), velour_velvet=(.2, .9), concrete_floor_02=(.4, .8), concrete_wall_004=(.4, .8),
            concrete_panels=(.4, .8), granite_tile=(.4, .7), marble_01=(.6, .8), marble_tiles=(.4, .5), rough_linen=(.2, .8), anti_slip_concrete=(.3, .7), denim_fabric=(.6, 1), brown_leather=(.7, .9), black_walnut_veneer_01=(.75, .85), herringbone_parquet=(.75, .8), playground_sand=(.7, .9), red_brick=(.7, .9), long_white_tiles=(.4, .9), wood_floor=(.7, .9), metal_grate_rusty=(.4, .9), factory_brick=(.5, .9), castle_brick_07=(.5, .9), polar_fleece=(.2, .9), rock_pitted_mossy=(.5, .9))
def tune(k):
    n, (sat, con) = k; a = (np.asarray(Image.open(S / n / "diff.jpg").convert("RGB"), np.float32) / 255) ** 2.2
    g = a @ np.float32([.2126, .7152, .0722]); a = g[..., None] + (a - g[..., None]) * sat; m = a.mean((0, 1)); a = np.clip((m + (a - m) * con) / g.mean() * .4, 0, 1)
    Image.fromarray((a ** (1 / 2.2) * 255 + .5).astype(np.uint8)).save(T / f"{n}_diff.jpg", quality=93)
def ceiling(n=1024):
    """1.2 m square: four mineral-fibre tiles in a white metal grid."""
    r = np.random.default_rng(3); f = Image.fromarray((r.random((n, n)) * 255).astype(np.uint8)); f1 = np.asarray(f.filter(ImageFilter.GaussianBlur(1.6)), np.float32); pits = f1 < np.percentile(f1, 7); h = np.full((n, n), .5, np.float32); h[pits] = .3
    c = np.full((n, n), .80, np.float32) + (np.asarray(f.filter(ImageFilter.GaussianBlur(40)).resize((n, n)), np.float32) - 127) / 900; c[pits] *= .72
    y, x = np.mgrid[:n, :n]; d = np.minimum(np.minimum(x % 512, 511 - x % 512), np.minimum(y % 512, 511 - y % 512)); t = d < 10; e = (d >= 10) & (d < 14); c[t] = .86; h[t] = .9; c[e] = .45; h[e] = .1
    Image.fromarray((np.repeat(c[..., None], 3, 2) * 255).clip(0, 255).astype(np.uint8)).save(T / "ceil_grid_diff.jpg", quality=93)
    gx, gy = np.gradient(np.asarray(Image.fromarray((h * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(.8)), np.float32) / 255)[::-1]; v = np.stack([-gx * 5, gy * 5, np.ones_like(gx)], -1); v /= np.linalg.norm(v, axis=-1, keepdims=True); Image.fromarray(((v * .5 + .5) * 255).astype(np.uint8)).save(T / "ceil_grid_nor.jpg", quality=95)
    Image.new("RGBA", (16, 16), (0, 0, 0, 40)).save(T / "ceil_grid_ms.png")
def carpet(n=2048, tiles=4):
    """2 m square: sixteen half-metre carpet tiles laid quarter-turned, looped pile, a fleck in the yarn."""
    r = np.random.default_rng(8); g = lambda s, seed: np.asarray(Image.fromarray((np.random.default_rng(seed).random((n // s, n // s)) * 255).astype(np.uint8)).resize((n, n), Image.BICUBIC), np.float32) / 255 - .5
    y, x = np.mgrid[:n, :n].astype(np.float32); p = 8.0; row = np.floor(y / p); lx = x + (row % 2) * p / 2 + g(4, 1) * 3; loop = np.sqrt(np.clip(np.sin(lx / p * np.pi) ** 2 * np.sin(y / p * np.pi) ** 2, 0, 1))
    yarn = np.repeat(np.repeat(r.random((n // 8, n // 16)), 8, 0), 16, 1).astype(np.float32); c = .52 + .30 * (loop - .5) + (yarn - .5) * .08 + g(64, 3) * .05; fl = np.where(yarn > .93, .085, 0) - np.where(yarn < .06, .07, 0); c += np.asarray(Image.fromarray((fl * 1000 + 127).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.6)), np.float32) / 1000 - .127; bands = np.repeat(np.repeat(r.random((n // 32, 1)), 32, 0), n, 1).astype(np.float32); c += (bands - .5) * .09
    q = n // tiles; h = loop.copy()
    for a in range(tiles):
        for b in range(tiles):
            s = np.s_[a * q:(a + 1) * q, b * q:(b + 1) * q]; k = (a + b) % 2
            if k: c[s] = c[s].T; h[s] = h[s].T
            c[s] += (-.022 if k else .022) + r.uniform(-.012, .012)
    d = np.minimum(np.minimum(x % q, q - 1 - x % q), np.minimum(y % q, q - 1 - y % q)); c[d < 1.5] *= .72; h[d < 1.5] *= .3
    Image.fromarray((np.repeat(c[..., None], 3, 2) * 255).clip(0, 255).astype(np.uint8)).save(T / "carpet_tile_diff.jpg", quality=92)
    gx, gy = np.gradient(np.asarray(Image.fromarray((h * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1)), np.float32) / 255)[::-1]; v = np.stack([-gx * 3, gy * 3, np.ones_like(gx)], -1); v /= np.linalg.norm(v, axis=-1, keepdims=True); Image.fromarray(((v * .5 + .5) * 255).astype(np.uint8)).save(T / "carpet_tile_nor.jpg", quality=92); Image.new("RGBA", (16, 16), (0, 0, 0, 26)).save(T / "carpet_tile_ms.png")
if __name__ == "__main__":
    with ThreadPoolExecutor(8) as ex: list(ex.map(tune, TUNE.items()))
    ceiling(); carpet(); out = []
    for f in sorted(T.glob("*_diff.jpg")): m = ((np.asarray(Image.open(f).convert("RGB").resize((128, 128)), np.float32) / 255) ** 2.2).mean((0, 1)); out.append(f.name[:-9] + " " + " ".join(f"{v:.4f}" for v in m))
    (R / "game/Assets/Editor/TextureMeans.txt").write_text("\n".join(out)); print("ok")
