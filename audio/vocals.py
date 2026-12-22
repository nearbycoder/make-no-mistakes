"""How much of a piece of music is a voice?  Runs in its own environment (pip install demucs soundfile).

    ~/.cache/sam-parable/demucs/bin/python audio/vocals.py out.json files...     per file: [share of the loudest 3 s that is voice, dB of voice against music there, seconds with a voice]
"""
import json, sys, subprocess
import numpy as np, torch
from demucs.apply import apply_model
from demucs.pretrained import get_model

m = get_model("htdemucs"); m.eval(); dev = "mps" if torch.backends.mps.is_available() else "cpu"; o = {}
for f in sys.argv[2:]:
    y = np.frombuffer(subprocess.run(["ffmpeg", "-v", "error", "-i", f, "-ac", "2", "-ar", str(m.samplerate), "-f", "f32le", "-"], capture_output=True, check=True).stdout, np.float32).reshape(-1, 2).T.copy()
    x = torch.from_numpy(y); g = x.std() + 1e-6
    with torch.no_grad(): s = apply_model(m, (x / g)[None], device=dev, overlap=.1)[0].cpu().numpy() * float(g)
    v = s[m.sources.index("vocals")].mean(0); a = y.mean(0); n = m.samplerate // 2; k = len(v) // n
    ev, ea = (np.sqrt((z[:k * n].reshape(k, n) ** 2).mean(1)) for z in (v, a)); top = np.percentile(ea, 90)
    r = 20 * np.log10((ev + 1e-7) / (ea + .1 * top + 1e-7)); w = np.convolve(r, np.ones(6) / 6, "valid"); on = float((r > -7).sum() / 2)
    o[f] = [round(float(10 ** (w.max() / 20)), 2), round(float(w.max()), 1), on]; print(f.split("/")[-1], o[f], flush=True)
json.dump(o, open(sys.argv[1], "w"))
