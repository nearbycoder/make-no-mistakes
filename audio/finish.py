"""The last pass over a recording: turns down breath and hiss in the pauses, and gives the little robot a calmer tune. Used by gen_vo.py."""
import numpy as np
from scipy.signal import butter, sosfiltfilt


def pauses(y, sr):
    """Quieter between the words, never in them."""
    h = sr // 100; n = len(y) // h
    if n < 30: return y
    db = lambda z: 20 * np.log10(np.sqrt((z[:n * h].reshape(n, h) ** 2).mean(1)) + 1e-6)
    ref = np.percentile(db(y), 88); d = db(y) - ref; low = sosfiltfilt(butter(4, 900, "low", fs=sr, output="sos"), y); low_v = db(low) - np.percentile(db(low), 88) > -17   # voices are strong below 900 Hz; breaths aren't
    loud = np.where((d > -17) | low_v)[0]; keep = np.zeros(n, bool)
    if not len(loud): return y
    for k in range(-7, 8): keep[np.clip(loud + k, 0, n - 1)] = True                      # words, and a little either side
    for k in range(-13, -7): keep[np.clip(np.where(low_v)[0] + k, 0, n - 1)] = True      # an s or an f before a vowel
    keep[loud[-1]:] = True; g = np.ones(len(y), "float32"); j = 0
    while j < n:
        if keep[j]: j += 1; continue
        e = j
        while e < n and not keep[e]: e += 1
        if e - j >= 6 and j > 0:
            while j < e and (d[j:j + 3] > -23).all(): j += 1                             # let what ends the word finish first
        if e - j >= 6:
            lv = .3 if d[j:e].max() > -31 else .55; a, b = j * h, e * h; f = min(int(.03 * sr), (b - a) // 3)
            g[a:b] = lv; g[a:a + f] = np.linspace(1, lv, f); g[b - f:b] = np.linspace(lv, 1, f)
        j = max(e, j + 1)
    return y * g


def robot(y, sr):
    """A flatter tune (nobody shrieks), no gasps, less treble."""
    import pyworld as pw
    y = y.astype("float64"); f, t = pw.harvest(y, sr, f0_floor=120, f0_ceil=1800, frame_period=5); f = pw.stonemask(y, f, t, sr); v = f > 0
    if v.sum() < 4: return y.astype("float32")
    m = np.median(f[v]); z = pw.synthesize(np.where(v, np.clip(300 * (np.maximum(f, 1) / m) ** .4, 215, 385), 0), pw.cheaptrick(y, f, t, sr), pw.d4c(y, f, t, sr), sr, 5)[:len(y)]
    vs = np.where(v)[0]; g = np.ones(len(z)); r = int(.015 * sr)
    for a, b in zip(vs, vs[1:]):
        A, B = int((a * 5 + 85) * sr / 1000), int((b * 5 - 85) * sr / 1000)
        if B - A > r * 2: g[A:B] = .04; g[A:A + r] = np.linspace(1, .04, r); g[B - r:B] = np.linspace(.04, 1, r)
    s = int(max(0, vs[0] * 5 - 110) * sr / 1000); g[:s] = 0; z = z * g; z -= .45 * sosfiltfilt(butter(2, 2600, "high", fs=sr, output="sos"), z)
    w = int(.01 * sr); q = np.sqrt(np.convolve(z ** 2, np.ones(w) / w, "same")) + 1e-5; th = np.percentile(q[q > q.max() * .1], 55); z *= np.convolve(np.where(q > th, (th / q) ** .5, 1), np.ones(w * 2) / (w * 2), "same")
    k = int(.011 * sr); return (z + .12 * np.concatenate([np.zeros(k), z])[:len(z)])[max(0, s - 240):].astype("float32")
