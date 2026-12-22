"""Shared helpers for the audio generators. Everything runs locally on Apple silicon."""
from __future__ import annotations
import os, subprocess, sys, tempfile
from pathlib import Path

VENV = Path(os.environ.get("SAM_AUDIO_VENV", Path.home() / ".cache/sam-parable/audio")) / "bin/python"
try:
    import soundfile  # noqa: F401
except ImportError:
    if VENV.exists() and Path(sys.executable) != VENV:
        os.execv(str(VENV), [str(VENV), *sys.argv])
    sys.exit("Create a venv with: pip install mlx-audio misaki[en] mlx-whisper soundfile scipy librosa pyloudnorm, and set SAM_AUDIO_VENV")
os.environ.setdefault("HF_HUB_OFFLINE", "1")
os.environ.setdefault("TOKENIZERS_PARALLELISM", "false")
import warnings
warnings.filterwarnings("ignore")
import numpy as np
import soundfile as sf

ROOT = Path(__file__).resolve().parent.parent
RES = ROOT / "game/Assets/Resources"
FFMPEG = os.environ.get("FFMPEG", "ffmpeg")


def resample(y, a, b):
    if a == b:
        return y.astype(np.float32)
    from math import gcd
    from scipy.signal import resample_poly
    g = gcd(a, b)
    return resample_poly(y, b // g, a // g, axis=0).astype(np.float32)


def trim(y, sr, pad_ms=70, thresh=-42.0):
    w = max(1, sr // 100)
    n = len(y) // w
    if n < 2:
        return y
    r = np.sqrt((y[:n * w].reshape(n, w) ** 2).mean(1) + 1e-12)
    v = np.where(20 * np.log10(r / r.max()) > thresh)[0]
    pad = int(sr * pad_ms / 1000)
    y = y[max(0, v[0] * w - pad):min(len(y), (v[-1] + 1) * w + pad)].copy()
    f = min(int(sr * .008), len(y) // 4)
    y[:f] *= np.linspace(0, 1, f)
    y[-f:] *= np.linspace(1, 0, f)
    return y


def limit(y, db=-1.0):
    c = 10 ** (db / 20)
    k = c * .7
    a = np.abs(y)
    return np.where(a > k, np.sign(y) * (k + (c - k) * np.tanh((a - k) / (c - k))), y)


def loudness(y, sr, lufs=-17.0, peak=-1.0):
    import pyloudnorm as pyln
    y = y.astype(np.float64)
    d = len(y) / sr
    m = pyln.Meter(sr, block_size=.4 if d > .45 else max(d - .01, .05)).integrated_loudness(y)
    if not np.isfinite(m):
        m = 20 * np.log10(np.sqrt((y ** 2).mean()) + 1e-9)
    return limit(y * 10 ** ((lufs - m) / 20), peak).astype(np.float32)


def ffmpeg(y, sr, af):
    with tempfile.TemporaryDirectory() as t:
        sf.write(f"{t}/a.wav", y, sr, subtype="FLOAT")
        subprocess.run([FFMPEG, "-loglevel", "error", "-y", "-i", f"{t}/a.wav", "-af", af, "-ar", str(sr),
                        "-c:a", "pcm_f32le", f"{t}/b.wav"], check=True)
        return sf.read(f"{t}/b.wav", dtype="float32")[0]


def write_ogg(path: Path, y, sr, q=.35):
    path.parent.mkdir(parents=True, exist_ok=True)
    y = np.clip(np.nan_to_num(y.astype(np.float32)), -1, 1)
    tmp = path.with_suffix(".tmp")
    with sf.SoundFile(tmp, "w", sr, 1 if y.ndim == 1 else y.shape[1], format="OGG", subtype="VORBIS", compression_level=q) as f:
        for i in range(0, len(y), 4096):  # libsndfile's Vorbis writer crashes on one big write
            f.write(y[i:i + 4096])
    os.replace(tmp, path)


def lines(file="script/lines.txt"):
    """Parse script/lines.txt into dicts: id, who, fx, text (subtitle), say (voice model)."""
    out = []
    for raw in (ROOT / file).read_text().splitlines():
        if not raw.strip() or raw.startswith("#"):
            continue
        body, _, say = raw.partition("||")
        i, who, fx, text = [p.strip() for p in body.split("|", 3)]
        out.append(dict(id=i, who=who, fx=fx, text=text, say=say.strip() or text))
    assert len({l["id"] for l in out}) == len(out), "duplicate line id"
    return out
