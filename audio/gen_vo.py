#!/usr/bin/env python3
"""Voice every line in script/lines.txt with a local model (Qwen3-TTS VoiceDesign, Apache 2.0, via MLX).

1. Make a reference clip per speaker. No real person's voice is used. Nigel and the building start from Kokoro's
   en-GB preset voices (Apache 2.0): voices designed from a description alone said "rather" the American way.
2. Clone every line from that clip, so a speaker sounds the same all game.
3. Transcribe each take with Whisper, check wording, pitch and length, and retry with a new seed if it is off.

  python3 audio/gen_vo.py --refs            design the reference voices only
  python3 audio/gen_vo.py                   every missing or changed line
  python3 audio/gen_vo.py --ids INT.1 --force
  python3 audio/gen_vo.py --site            the lines for the website
"""
import argparse, difflib, hashlib, json, re, time, zlib
import finish
from common import *
import mlx.core as mx

MODEL = "mlx-community/Qwen3-TTS-12Hz-1.7B-VoiceDesign-bf16"
OUT, REFS, MAN = RES / "VO", ROOT / "audio/refs", ROOT / "audio/vo.json"
VOICES = {
    "NIGEL": dict(f0=112, tempo=1.0, kokoro="bm_fable",
        ref="Once upon a time, in a perfectly ordinary office, a man did exactly as he was told. It was, I must say, "
            "a rather lovely morning. And then, of course, he had an idea."),
    "SYSTEM": dict(f0=195, tempo=1.0, kokoro="bf_emma",
        ref="Welcome to the building. Please stand clear of the doors. For your comfort and security, all of your "
            "feelings may be recorded for training purposes."),
    "RIVAL": dict(f0=120, tempo=1.0, kokoro="bm_lewis",
        ref="Oh, hello there. I didn't see you come in. I was just thinking what a lovely day it is, and how very glad "
            "I am to be here. Honestly, it means the world to me."),
    "HOST": dict(f0=190, tempo=1.0, kokoro="bf_isabella",
        ref="Good afternoon, and thank you all for coming. We have a great deal to get through today, so I would ask "
            "you, please, to take your seats and to turn off your telephones."),
    "AGENT": dict(f0=260, tempo=1.08, n=6,
        design="A tiny, very cheerful cartoon robot assistant. High pitched, bright, bouncy and relentlessly enthusiastic, "
               "eager to please, fast and chirpy, big smile, no doubts whatsoever.",
        ref="Hello there! I would love to help you with that! I have already started, and I am nearly finished, "
            "and it is going really, really well!"),
}
EFFECTS = {  # the other Nigels, and other people's telephones: (pitch, speed, filter)
    "mini": (1.5, 1.15, "highpass=f=220"), "fast": (1.03, 1.42, "anull"),
    "pro": (.87, .92, "aecho=0.8:0.6:70|150|310:0.30|0.22|0.14,bass=g=4"), "phone": (1, 1, "highpass=f=380,lowpass=f=3100,acompressor=threshold=0.1:ratio=6:makeup=2"),
    "tannoy": (1, 1, "highpass=f=300,lowpass=f=4200,aecho=0.8:0.6:90|210:0.35|0.2"), "machine": (.74, .94, "aecho=0.8:0.7:45|120|260:0.4|0.3|0.2,bass=g=5"),
}
_tts = None


def tts():
    global _tts
    if _tts is None:
        from mlx_audio.tts.utils import load_model
        _tts = load_model(MODEL)
    return _tts


def collect(gen):
    r = list(gen)
    return np.concatenate([np.array(x.audio, dtype=np.float32) for x in r]), r[0].sample_rate


def hear(y, sr):
    import mlx_whisper
    return mlx_whisper.transcribe(resample(y, sr, 16000), path_or_hf_repo="mlx-community/whisper-large-v3-turbo",
                                  language="en", condition_on_previous_text=False, verbose=None)["text"].strip()


ONES = "zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen".split()
TENS = "_ _ twenty thirty forty fifty sixty seventy eighty ninety".split()


def words(n):
    if n < 20: return ONES[n]
    if n < 100: return TENS[n // 10] + (" " + ONES[n % 10] if n % 10 else "")
    if n < 1000: return ONES[n // 100] + " hundred " + (words(n % 100) if n % 100 else "")
    return words(n // 1000) + " thousand " + (words(n % 1000) if n % 1000 else "")


def norm(s):
    s = re.sub(r"(\d),(\d)", r"\1\2", s.lower()).replace("%", " percent").replace("$", " dollars ")
    s = re.sub(r"\d+", lambda m: f" {words(min(int(m[0]), 999999))} ", s)
    return re.sub(r"[^a-z]", "", re.sub(r"\b(and|a|the)\b", "", s))


def alike(a, b):
    return difflib.SequenceMatcher(None, norm(a), norm(b), autojunk=False).ratio()


def pitch(y, sr):
    import librosa
    f, *_ = librosa.pyin(resample(y, sr, 16000), fmin=60, fmax=600, sr=16000, frame_length=1024, hop_length=320)
    f = f[~np.isnan(f)]
    return (float(np.median(f)), float(np.std(12 * np.log2(f / np.median(f))))) if len(f) else (0., 0.)


def reference(who, redo=False):
    v, wav, meta = VOICES[who], REFS / f"{who}.wav", REFS / f"{who}.json"
    if wav.exists() and not redo:
        return sf.read(wav, dtype="float32")[0], json.loads(meta.read_text())
    REFS.mkdir(parents=True, exist_ok=True)
    if "kokoro" in v:
        from mlx_audio.tts.utils import load_model
        y, sr = collect(load_model("mlx-community/Kokoro-82M-bf16").generate(text=v["ref"], voice=v["kokoro"], lang_code="b", speed=.95))
        y = trim(y, sr)
        info = dict(voice=v["kokoro"], f0=pitch(y, sr)[0], text=v["ref"])
        sf.write(wav, y, sr); meta.write_text(json.dumps(info, indent=1))
        return y, info
    best = None
    for i in range(v["n"]):
        seed = 4096 + 137 * i
        mx.random.seed(seed)
        y, sr = collect(tts().generate_voice_design(text=v["ref"], language="English", instruct=v["design"], max_tokens=320))
        y = trim(y, sr)
        d, s, (f, lively) = len(y) / sr, alike(v["ref"], hear(y, sr)), pitch(y, sr)
        score = (1 - s) * 6 + (abs(np.log2(f / v["f0"])) * 2 if f else 9) - min(lively, 5) * .08 + (4 if d > 13 or d < 5 else 0)
        print(f"  {who} seed={seed} {d:.1f}s pitch={f:.0f}Hz liveliness={lively:.1f} match={s:.2f} score={score:.2f}", flush=True)
        sf.write(REFS / f"_{who}_{seed}.wav", y, sr)
        if best is None or score < best[0]:
            best = (score, y, sr, dict(seed=seed, f0=f, text=v["ref"], design=v["design"]))
    sf.write(wav, best[1], best[2])
    meta.write_text(json.dumps(best[3], indent=1))
    return best[1], best[3]


def quantise(y, sr, tag):
    """Nigel, at fewer bits."""
    bits, rate, lp = {"q8": (8, 11025, 5000), "q4": (4, 8000, 3600), "q2": (3, 5000, 2300), "q1": (1, 4000, 1900)}[tag]
    hold = max(1, round(sr / rate))
    e = np.sqrt(np.convolve(y ** 2, np.ones(sr // 50) / (sr // 50), "same"))
    x = y / (np.abs(y).max() + 1e-9)
    x = np.repeat(x[::hold], hold)[:len(y)]
    lv = 2 ** (bits - 1)
    x = np.sign(x) * (e / e.max()) ** .6 if bits == 1 else np.round(x * lv) / lv
    x = x + (0 if tag == "q8" else .15) * y / (np.abs(y).max() + 1e-9)
    return ffmpeg(x.astype(np.float32), sr, f"highpass=f=140,lowpass=f={lp}")


def speak(l, attempts):
    ref, meta = reference(l["who"])
    v = VOICES[l["who"]]
    n = len(l["say"].split())
    best = None
    for a in range(attempts):
        seed = (zlib.crc32(l["id"].encode()) + 7919 * a) % 2 ** 31
        mx.random.seed(seed)
        y, sr = collect(tts()._generate_icl(text=l["say"], ref_audio=mx.array(ref), ref_text=meta["text"], language="English",
                                            temperature=.85, max_tokens=int((n * .8 + 4) * 12.5)))
        y = trim(y, sr)
        d, s, (f, lively) = len(y) / sr, alike(l["say"], hear(y, sr)), pitch(y, sr)
        fits = (n * .13) <= d <= (n * .75 + 2)
        near = f and .7 < f / meta["f0"] < 1.5
        ok = s >= (.93 if n > 5 else .7 if n > 1 else .4) and fits and near
        score = s - (0 if fits else .5) - (0 if near else .3) + min(lively, 4) * .01
        if best is None or score > best[0]:
            best = (score, y, sr, dict(match=round(s, 3), f0=round(f), ok=bool(ok), seed=seed))
        if ok:
            break
    _, y, sr, info = best
    if v["tempo"] != 1:
        y = ffmpeg(y, sr, f"atempo={v['tempo']}")
    if l["who"] == "AGENT":
        y = ffmpeg(y, sr, "asetrate=%d,aresample=%d,atempo=0.92,aecho=0.8:0.5:11:0.35" % (sr * 1.16, sr))
    if l["who"] == "SYSTEM":
        y = ffmpeg(y, sr, "highpass=f=220,lowpass=f=6500,aecho=0.8:0.5:60|110:0.22|0.12")
    if l["fx"] in EFFECTS:
        p, t, f = EFFECTS[l["fx"]]
        y = ffmpeg(y, sr, f"asetrate={round(sr * p)},aresample={sr},atempo={t / p:.4f},{f}")
    elif l["fx"]:
        y = quantise(y, sr, l["fx"])
    y = loudness(trim(resample(y, sr, 24000), 24000), 24000)
    if l["who"] == "AGENT":
        y = loudness(finish.robot(y, 24000), 24000, -20.0)
    elif not l["fx"] and l["who"] != "SYSTEM":
        y = finish.pauses(y, 24000)
    write_ogg(OUT / f"{l['id']}.ogg", y, 24000)
    return dict(info, dur=round(len(y) / 24000, 2))


if __name__ == "__main__":
    p = argparse.ArgumentParser()
    p.add_argument("--refs", action="store_true"); p.add_argument("--redo-refs", nargs="*")
    p.add_argument("--ids", nargs="*"); p.add_argument("--force", action="store_true"); p.add_argument("--attempts", type=int, default=5)
    p.add_argument("--shard", default="0/1", help="i/n: do every n-th line, so several processes can share the work")
    p.add_argument("--site", action="store_true", help="the website's lines, script/site_lines.txt, into audio/raw/site")
    a = p.parse_args()
    if a.site:
        OUT, MAN = ROOT / "audio/raw/site", ROOT / "audio/raw/site.json"
    for w in a.redo_refs or []:
        reference(w, True)
    if a.refs:
        [reference(w) for w in VOICES]
        raise SystemExit
    old = json.loads(MAN.read_text()) if MAN.exists() else {}
    todo, man, (si, sn) = lines(*["script/site_lines.txt"] * a.site), {}, map(int, a.shard.split("/"))
    part = MAN.with_name(f"vo.{si}of{sn}.json")
    for i, l in enumerate(todo):
        if i % sn != si or (a.ids and l["id"] not in a.ids):
            continue
        key = hashlib.md5(f"{l['who']}|{l['fx']}|{l['say']}".encode()).hexdigest()[:10]
        if not a.force and old.get(l["id"], {}).get("key") == key and (OUT / f"{l['id']}.ogg").exists():
            continue
        t = time.time()
        man[l["id"]] = dict(speak(l, a.attempts), key=key)
        part.write_text(json.dumps(man))
        print(f"[{i + 1}/{len(todo)}] {l['id']} {man[l['id']]} ({time.time() - t:.0f}s)", flush=True)
    import fcntl
    with open(ROOT / "audio/.lock", "w") as lk:  # merge this shard into the shared manifest
        fcntl.flock(lk, fcntl.LOCK_EX)
        ids = {l["id"] for l in todo}
        old = {k: v for k, v in (json.loads(MAN.read_text()) if MAN.exists() else {}).items() if k in ids} | man
        MAN.write_text(json.dumps(old, indent=0, sort_keys=True))
        part.unlink(missing_ok=True)
    print("DONE. Needs a listen:", [k for k, m in man.items() if not m["ok"]])
