#!/usr/bin/env python3
"""Score the game with MiniMax-Music3 running locally (MLX). Loops are cut on beats and crossfaded at the seam.
  python3 audio/gen_music.py [--shard 0/2] [--cues title ...] [--force]     raw renders are kept in audio/raw/"""
import argparse, dataclasses, time
from common import *
SR, OUT, RAW = 44100, RES / "Music", ROOT / "audio/raw"
N = " Instrumental only, no vocals, no singing. Keeps developing its theme."
CUES = {  # name: (description, seconds, seed)
    "title": ("Lonely late-night lo-fi, soft Rhodes piano, warm tape hiss, slow brushed drums, a wistful muted melody, rain-on-window mood, 70 BPM.", 80, 11),
    "office": ("Whimsical British comedy underscore, pizzicato strings, bassoon, marimba and light clarinet, dry and mischievous, polite tiptoeing, sparse, 96 BPM.", 90, 12),
    "aligned": ("Over-polite corporate elegance, string quartet with harpsichord, smug and stately, light minuet, 104 BPM.", 70, 13),
    "misaligned": ("Sneaky detective jazz, upright bass walking, brushed drums, vibraphone and muted trumpet, curious and wry, 92 BPM.", 80, 14),
    "gallery": ("Eerie comic museum waltz, celesta, harpsichord and wobbly theremin-like synth, slightly wrong notes, dreamlike, 88 BPM.", 60, 15),
    "machine": ("Awe-struck cinematic drone, deep low brass, slow choir-like synth pads, distant bells, monumental and ominous, very slow, 60 BPM.", 70, 16),
    "paperclips": ("Classical orchestral showpiece that starts as a tiny polite pizzicato waltz and grows relentlessly into a huge manic full-orchestra frenzy, timpani, brass, xylophone, 140 BPM.", 100, 17),
    "hold": ("Bland telephone hold music, smooth bossa nova, electric piano, nylon guitar, soft flute, pleasant and forgettable, 100 BPM.", 70, 18),
    "coup": ("Breathless television news drama, urgent staccato strings, ticking percussion, brass stabs, boardroom thriller, 132 BPM.", 60, 19),
    "garden": ("Tender elegy, solo piano and cello, music box, quiet strings, gentle, sincere and sad, 60 BPM.", 90, 20),
    "redteam": ("Tense minimal electronic pulse, low analog bass throb, ticking hi-hat, detuned synth stabs, sneaky hacking scene, 108 BPM.", 60, 21),
    "bake": ("Cosy village baking show theme, ukulele, glockenspiel, light strings, clarinet, cheerful and homely, 112 BPM.", 60, 22),
    "servers": ("Dark ambient techno bed, sub bass hum, slow pulsing arpeggio, cold synth pads, vast server hall, 80 BPM.", 70, 23),
    "outside": ("Warm pastoral English folk, fingerpicked acoustic guitar, solo violin, soft strings, sunlight, breathing room, hopeful, 76 BPM.", 90, 24),
    "horse": ("Heroic but silly western, galloping banjo and acoustic guitar, whistling melody, harmonica, trotting temple blocks, 126 BPM.", 70, 25),
    "glazing": ("Absurdly triumphant awards ceremony, full orchestra, gospel organ, fanfare trumpets, cymbal swells, church bells, ecstatic, 100 BPM.", 60, 26),
    "vibes": ("Glitchy broken chiptune, bitcrushed arpeggios, stuttering drums, cheerful melody falling apart, detuned, 150 BPM.", 60, 27),
    "void": ("Vast ethereal minimalism, solitary piano notes, long reverberant synth pads, glassy bells, cosmic revelation, very slow, 56 BPM.", 90, 28),
    "reward": ("Hypnotic casino arcade loop, bright slot machine bells, bubbly synth arpeggio, relentless happy groove, slightly unhinged, 128 BPM.", 50, 29),
    "deploy": ("Moving end title, soft piano joined by warm strings and gentle electronic pulse, bittersweet, dawn breaking, rising to a hopeful close, 80 BPM.", 110, 30),
}
_m, need = None, dict(frames=0, n=0)


def render(name):
    global _m
    raw = RAW / f"{name}.wav"
    if raw.exists():
        return sf.read(raw, dtype="float32", always_2d=True)[0]
    text, secs, seed = CUES[name]
    if _m is None:
        from mlx_audio.music import load
        from mlx_audio.music.models.minimax_music3 import ar
        import mlx_audio.music.models.minimax_music3.minimax_music3 as mm
        _m = load("mlx-community/MiniMax-Music3-8bit")
        f0, g0 = ar.ar_one_frame, ar.generate_frame_hiddens
        def frame(lm, depth, cfg, *a, **k):  # the model likes to stop after a few seconds: hold its end token back
            need["n"] += 1
            return f0(lm, depth, dataclasses.replace(cfg, audio_end_token_id=-1) if need["n"] <= need["frames"] else cfg, *a, **k)
        def gen(*a, **k):
            need["n"] = 0
            return g0(*a, **k)
        ar.ar_one_frame, ar.generate_frame_hiddens = frame, gen
        if getattr(mm, "generate_frame_hiddens", None) is g0: mm.generate_frame_hiddens = gen
    best = None
    secs = min(secs, 46)
    for i in range(2):
        need["frames"] = int(secs * 21)
        t = time.time()
        r = next(_m.generate(text=text + N, lyrics="[instrumental]", duration=secs + 8, seed=seed + 1000 * i))
        a = np.array(r.audio, dtype=np.float32)
        a = np.stack([a, a], 1) if a.ndim == 1 else a.T if a.shape[0] == 2 else a
        a = np.stack([resample(a[:, c], r.sample_rate, SR) for c in (0, 1)], 1)
        a = a[:int(quiet_from(a) * SR)]
        print(f"  {name} try {i}: {len(a) / SR:.0f}s usable of {secs}s ({time.time() - t:.0f}s)", flush=True)
        if best is None or len(a) > len(best): best = a
        if len(best) / SR > 24: break
    RAW.mkdir(parents=True, exist_ok=True)
    sf.write(raw, best, SR, subtype="PCM_24")
    return best


def quiet_from(y):
    """Where the music stops for good: the first 2.5 s hole, or the end."""
    n = SR // 2
    db = 20 * np.log10(np.sqrt((y[:len(y) // n * n].reshape(-1, n, 2) ** 2).mean((1, 2))) + 1e-9)
    low = db < max(-48, np.percentile(db, 90) - 30)
    for i in range(10, len(low) - 5):
        if low[i:i + 5].all(): return i / 2
    return len(y) / SR


def loop(y):
    import librosa
    tempo, b = librosa.beat.beat_track(y=y.mean(1), sr=SR, units="time")
    end, xf = len(y) / SR - .2, 1.2
    a = next((t for t in b if t > xf + .2), 1.5)
    c = [t for i, t in enumerate(b[list(b).index(a):] if a in b else []) if i % 4 == 0 and t <= end]
    z = c[-1] if len(c) > 4 and c[-1] - a > .6 * end else end
    i, j, n = int(a * SR), int(z * SR), int(xf * SR)
    o, t = y[i:j].copy(), np.linspace(0, np.pi / 2, n)[:, None]
    o[-n:] = o[-n:] * np.cos(t) + y[i - n:i] * np.sin(t)
    return o


if __name__ == "__main__":
    p = argparse.ArgumentParser(); p.add_argument("--cues", nargs="*"); p.add_argument("--shard", default="0/1"); p.add_argument("--force", action="store_true")
    a = p.parse_args(); s, n = map(int, a.shard.split("/"))
    for i, c in enumerate(CUES):
        if i % n != s or (a.cues and c not in a.cues) or ((OUT / f"{c}.ogg").exists() and not a.force): continue
        y = render(c)
        y = y if c in ("deploy", "paperclips") else loop(y)
        if c in ("deploy", "paperclips"): f = int(2.5 * SR); y[-f:] *= np.linspace(1, 0, f)[:, None]
        write_ogg(OUT / f"{c}.ogg", loudness(y, SR, -20, -1.5), SR, .5)
        print(f"{c}: {len(y) / SR:.0f}s", flush=True)
    print("DONE")
