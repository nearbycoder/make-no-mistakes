#!/usr/bin/env python3
"""Score the game with ACE-Step 1.5 running locally. Two steps, in two environments:

  ~/.cache/sam-parable/ace/.venv/bin/python audio/gen_music.py render [--xl] [--shard 0/2] [--takes 4] [cue...]     takes -> audio/raw/ace/<cue>~<n>.flac
  python3 audio/gen_music.py cut <cue>~<n>...                                                               chosen takes -> game/Assets/Resources/Music, looped on the beat

In between somebody has to listen. audio/vocals.py finds the takes in which the model has hired a singer."""
import json, sys, time
from pathlib import Path

HERE = Path(__file__).resolve().parent
RAW, OUT, ACE = HERE / "raw/ace", HERE.parent / "game/Assets/Resources/Music", Path.home() / ".cache/sam-parable/ace"
UNDER = " Purely instrumental background underscore for a dry British comedy, steady and unobtrusive, constant volume, sparse arrangement that leaves room for a narrator, warm acoustic recording."
RISING = {"deploy", "paperclips"}   # these two have an ending, and are meant to get there
CUES = {  # name: (what, beats per minute, key, beats in a bar, seconds)
    "title": ("Lonely late-night lo-fi, soft felt piano and Rhodes, warm tape, slow brushed drums, wistful simple melody, rain outside.", 70, "D minor", 4, 90),
    "office": ("Whimsical light office comedy, pizzicato strings, soft marimba, low clarinet, quiet bassoon, polite tiptoeing groove.", 96, "F major", 4, 110),
    "aligned": ("Baroque minuet, small string quartet and crisp harpsichord, clipped, dry, courtly and a little smug, gentle dynamics.", 104, "G major", 3, 80),
    "misaligned": ("Sneaky quiet detective jazz trio, walking upright bass, brushed drums, soft vibraphone, wry and curious.", 92, "C minor", 4, 90),
    "gallery": ("Slow music-box waltz, solo slightly detuned celesta and sparse plucked harp, single notes with silence between them, an empty museum at night, quietly uncanny.", 88, "E minor", 3, 70),
    "machine": ("Slow monumental cinematic drone, deep low strings and soft low brass, distant bell, awe, dark and calm.", 60, "D minor", 4, 80),
    "paperclips": ("Escalating orchestral waltz, a dramatic crescendo from beginning to end: starts with a few pizzicato strings, adds woodwinds, then racing violins, clattering xylophone, blaring brass and booming timpani, ends as a frantic full symphony orchestra.", 140, "C minor", 3, 110),
    "hold": ("Bland telephone hold music, smooth easy-listening bossa nova, electric piano, nylon guitar, soft flute, light shaker, pleasant and forgettable.", 100, "F major", 4, 80),
    "coup": ("Quiet boardroom thriller, soft staccato strings ostinato, light ticking percussion, low piano, tense and even, building very little.", 120, "A minor", 4, 70),
    "garden": ("Tender elegy, solo felt piano with soft cello, very quiet strings, sincere and sad, simple.", 60, "A minor", 4, 100),
    "redteam": ("Tense minimal electronic pulse, low analog bass throb, soft ticking hi-hat, muted synth plucks, sneaky night-time hacking scene, understated.", 108, "E minor", 4, 70),
    "bake": ("Cosy village baking show theme, ukulele, glockenspiel, pizzicato strings, gentle clarinet, cheerful and homely.", 112, "C major", 4, 70),
    "servers": ("Dark calm ambient electronic bed, sub bass hum, slow soft pulsing arpeggio, cold pads, no drums, vast quiet server hall.", 80, "F# minor", 4, 80),
    "outside": ("Warm pastoral folk, fingerpicked acoustic guitar with soft strings, sunlight, breathing room, hopeful, guitar leads.", 76, "D major", 4, 100),
    "horse": ("Laid-back quiet western, fingerpicked acoustic guitar, soft sparse banjo, light wooden temple blocks trotting, upright bass, dry and low-key.", 120, "G major", 4, 80),
    "glazing": ("Warm flattering awards-ceremony music, soft orchestra, gentle major-key strings, harp glissandi, noble horns, smooth and pleased with itself.", 88, "E major", 4, 80),
    "vibes": ("Playful glitchy chiptune lo-fi, soft square-wave melody, light bitcrushed drums, warm bass, cheerful and slightly out of tune, not harsh.", 110, "C major", 4, 70),
    "void": ("Vast quiet minimalism, solitary piano notes with long reverb, soft warm pads, cosmic calm, very slow.", 56, "E minor", 4, 100),
    "reward": ("Hypnotic soft arcade loop, bubbly synth arpeggio, light slot-machine bells, round bass, relentlessly happy and slightly unhinged.", 120, "C major", 4, 60),
    "deploy": ("Moving end title, solo soft felt piano that a warm acoustic string section slowly joins, soft round analog synth bass, bittersweet, dawn breaking, one steady swell to a hopeful close.", 80, "G major", 4, 120),
    "people": ("Deadpan waiting-room comedy, quiet pizzicato double bass, muted tuba pulse, soft brushed snare, sparse marimba chords, dry restrained plod.", 90, "B-flat major", 4, 80),
    "exam": ("Quiet exam hall suspense, ticking woodblock like a clock, plucked double bass, sparse harpsichord, held breath, comic tension.", 84, "D minor", 4, 70),
    "belt": ("Slow ticking industrial pulse, low bass clarinet ostinato, sparse minor-key marimba, deep soft bass, bleak, patient and understated factory at night.", 100, "G minor", 4, 70),
    "growth": ("Glossy startup keynote background music, bright plucked synths, soft claps, uplifting piano chords, too optimistic, corporate, even level.", 116, "C major", 4, 80),
    "bubble": ("Slightly dizzy circular fairground waltz, soft barrel organ, tuba, glockenspiel, champagne and unease, light and quiet.", 132, "A minor", 3, 90),
    "phones": ("Sixties office farce, light bongos, walking double bass, soft vibraphone and muted organ chords, brisk but quiet, everyone hurrying politely.", 138, "F minor", 4, 70),
    "maze": ("Hollow shopping-mall muzak, soft bossa rhythm, detuned vibraphone and cheap organ, cheerful but uncanny, quiet.", 104, "E-flat major", 4, 80),
    "research": ("Quiet steady analog synth arpeggio, soft celesta, warm low clarinet, round soft bass, calm thoughtful curiosity.", 82, "A minor", 4, 90),
    "bridge": ("Sincere slow brass band hymn, soft solo cornet, euphonium and warm horns, wide open valley, dignified and tender.", 64, "E-flat major", 4, 110),
    "trolley": ("Dry comic railway farce, pizzicato strings, steady chugging brushed snare like a small train, ticking woodblock, bouncy bassoon, dry xylophone.", 112, "D minor", 4, 70),
    "basement": ("Dark ambient drone, deep sub bass, very sparse single low felt piano notes far apart, distant dark cello sustain, empty concrete cellar, bleak and still.", 58, "C minor", 4, 90),
    "tea": ("Warm gentle English kitchen morning, solo upright piano, soft clarinet, quiet strings, affectionate and simple.", 72, "F major", 4, 100),
    "orbit": ("Weightless space ambience, glassy soft synth pads, slow harp, far-away cello, vast silence, wonder, no drums.", 60, "D major", 4, 110),
    "race": ("Brisk light comic caper, steady quick brushed snare, bouncing upright bass, pizzicato strings and short muted clarinet riffs, the same small band throughout, nimble, dry and hurried.", 170, "A minor", 4, 80),
    "god": ("Slow quiet cathedral pipe organ chords with deep pedal notes, cold, lonely and omnipotent, long reverb.", 54, "D minor", 4, 80),
    "sand": ("Very slow drowsy lullaby, sparse gently fingerpicked ukulele, occasional soft muffled celesta notes, warm soft pad, tender, lots of space.", 86, "C major", 4, 90),
    "robin": ("Open air at four in the afternoon, gentle solo acoustic guitar with soft violin and piano, goodbye without sadness.", 70, "G major", 4, 120),
}


def render(names, shard, takes, xl=False, first=0):
    """xl: the big model, fifty careful steps instead of eight quick ones; its takes are numbered from 20"""
    sys.path.insert(0, str(ACE))
    from acestep.handler import AceStepHandler
    from acestep.llm_inference import LLMHandler
    from acestep.inference import GenerationParams, GenerationConfig, generate_music
    dit, llm = AceStepHandler(), LLMHandler()
    print(dit.initialize_service(project_root=str(ACE), config_path="acestep-v15-xl-sft" if xl else "acestep-v15-turbo", device="auto")[0], flush=True)
    RAW.mkdir(parents=True, exist_ok=True); s, n = shard
    todo = [(c, k) for k in range(first or 20 * xl, (first or 20 * xl) + takes) for c in (names or CUES)]
    for i, (c, k) in enumerate(todo):
        f = RAW / f"{c}~{k}.flac"
        if i % n != s or f.exists(): continue
        what, bpm, key, bar, secs = CUES[c]; t = time.time(); seed = 7000 + 97 * list(CUES).index(c) + 1009 * k
        p = GenerationParams(caption=(what + (" Purely instrumental, warm realistic recording." if c in RISING else UNDER))[:510], lyrics="[Instrumental]", instrumental=True, bpm=bpm, keyscale=key, timesignature=str(bar), duration=secs, seed=seed, **(dict(inference_steps=50, guidance_scale=7.0, shift=1.0) if xl else dict(inference_steps=8, shift=3.0)), thinking=False, use_cot_metas=False, use_cot_caption=False, use_cot_language=False)
        tmp = RAW / f"tmp{s}"; r = generate_music(dit, llm, p, GenerationConfig(batch_size=1, use_random_seed=False, seeds=[seed], audio_format="flac"), save_dir=str(tmp))
        if not r.success: print("FAILED", c, k, r.error, flush=True); continue
        Path(r.audios[0]["path"]).replace(f); print(f"{c}~{k} {time.time() - t:.0f}s", flush=True)


def loop(y, SR, bpm, bar):
    """Cut on bars, and let the end run into the beginning. The tempo is known, more or less; the beats are looked for."""
    import librosa, numpy as np
    e = np.sqrt((y[:len(y) // 2205 * 2205].mean(1).reshape(-1, 2205) ** 2).mean(1)); on = np.where(e > .25 * np.percentile(e, 80))[0]; y = y[on[0] * 2205:(on[-1] + 1) * 2205]
    _, b = librosa.beat.beat_track(y=y.mean(1), sr=SR, units="time", start_bpm=bpm, tightness=200)
    end, xf = len(y) / SR - 3.5, 1.0; b = [t for t in b if xf + .1 < t < end]
    if len(b) > 4 * bar:
        n = (len(b) - 1) // bar * bar; n = n // (4 * bar) * (4 * bar) if n >= 8 * bar else n; a, z = b[0], b[n]
    else: a, z = 1.5, end
    if z - a < .7 * (end - xf):   # few notes, so few beats found: count bars by the tempo instead
        a = b[0] if b and b[0] < 6 else 1.5; k = bar * 60 / bpm; z = a + (int((end - a) / k) // 2 * 2) * k; xf = min(2.5, a - .1)
    i, j, n = int(a * SR), int(z * SR), int(xf * SR); o, t = y[i:j].copy(), np.linspace(0, np.pi / 2, n)[:, None]
    o[-n:] = o[-n:] * np.cos(t) + y[i - n:i] * np.sin(t); return o


def even(y, SR, amount=.6):
    """Hold the volume steady, slowly, the way a hand on a fader would: he is talking."""
    import numpy as np
    n = SR // 4; k = len(y) // n; r = np.sqrt((y[:k * n].reshape(k, n, 2) ** 2).mean((1, 2))) + 1e-5; w = np.hanning(17); w /= w.sum(); r = np.sqrt(np.convolve(np.pad(r ** 2, 8, "wrap"), w, "valid")); g = np.clip((np.median(r) / r) ** amount, .4, 2)
    return y * np.interp(np.arange(len(y)), (np.arange(k) + .5) * n, g)[:, None]


def cut(picks):
    from common import sf, loudness, write_ogg, np
    man = HERE / "music.json"; M = json.loads(man.read_text()) if man.exists() else {}
    for p in picks:
        c, k = p.split("~"); y, SR = sf.read(RAW / f"{p}.flac", dtype="float32", always_2d=True); y = y[:, :2] if y.shape[1] > 1 else np.repeat(y, 2, 1)
        if c in RISING: f = int(2.5 * SR); y = y.copy(); y[-f:] *= np.linspace(1, 0, f)[:, None]
        else: y = even(loop(y, SR, CUES[c][1], CUES[c][3]), SR)
        write_ogg(OUT / f"{c}.ogg", loudness(y.astype("float32"), SR, -20, -1.5), SR, .5); M[c] = int(k); print(f"{p}: {len(y) / SR:.0f}s", flush=True)
    man.write_text(json.dumps(M, indent=0, sort_keys=True))


if __name__ == "__main__":
    import argparse
    p = argparse.ArgumentParser(); p.add_argument("mode", choices=["render", "cut"]); p.add_argument("names", nargs="*"); p.add_argument("--shard", default="0/1"); p.add_argument("--takes", type=int, default=4); p.add_argument("--xl", action="store_true"); p.add_argument("--first", type=int, default=0)
    a = p.parse_args(); render(a.names, tuple(map(int, a.shard.split("/"))), a.takes, a.xl, a.first) if a.mode == "render" else cut(a.names)
