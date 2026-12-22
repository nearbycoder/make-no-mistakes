"""The view from Sam's window at 2:47 in the morning: other people's lights, out of focus."""
import numpy as np, os
from PIL import Image, ImageFilter
r = np.random.default_rng(7); W, H = 1024, 712; a = np.zeros((H, W, 3), np.float32); y = np.linspace(0, 1, H)[:, None, None]
a += np.array([.012, .018, .04]) * (1 - y) + np.array([.05, .035, .04]) * y ** 2
def disc(x, yy, rad, c, k):
    if x < 12 or x > W - 12 or yy > H - 6: return
    x0, x1, y0, y1 = int(max(0, x - rad - 2)), int(min(W, x + rad + 2)), int(max(0, yy - rad - 2)), int(min(H, yy + rad + 2)); Y, X = np.mgrid[y0:y1, x0:x1]; d = np.hypot(X - x, Y - yy); m = np.clip(rad - d + .5, 0, 1) * (.72 + .28 * np.clip(d / rad, 0, 1) ** 4); a[y0:y1, x0:x1] += m[..., None] * np.array(c) * k
for bx in range(0, W, 46):   # towers, then windows somebody left on
    top = r.uniform(.42, .8) * H
    for wy in np.arange(top, H, 24):
        for wx in (bx + 8, bx + 24, bx + 38):
            if r.random() < .24: disc(wx + r.normal(0, 2), wy + r.normal(0, 2), r.uniform(6, 10), [(1, .62, .28), (1, .78, .5), (.62, .8, 1), (1, .5, .2)][r.integers(4)], r.uniform(.08, .42))
for _ in range(16): disc(r.uniform(0, W), r.uniform(.86, 1) * H, r.uniform(11, 17), [(1, .3, .16), (1, .8, .5), (1, .66, .3)][r.integers(3)], r.uniform(.2, .5))
im = Image.fromarray((np.clip(a, 0, 1) ** (1 / 2.2) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.6)); im.save(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../game/Assets/Art/scr_city.png"))
