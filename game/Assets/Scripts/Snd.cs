using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// Sound effects, room tone and music.
public class Snd : MonoBehaviour
{
    static Snd I; static readonly Dictionary<string, AudioClip> C = new();
    readonly List<AudioSource> pool = new(); readonly List<float> loud = new(), last = new(); readonly HashSet<AudioSource> voices = new(); AudioSource a, b, bedA, bedB, ui; string song, bed; float songVol = .5f, duck = 1, hush = 1, bedVol = 1; int asked;
    public static bool Talking; public static float VoiceV = 1, MusicV = 1, FxV = 1;
    void Awake() { I = this; Talking = false; a = New(true); b = New(true); bedA = New(true); bedB = New(true); ui = New(false); ui.ignoreListenerPause = true; for (int i = 0; i < 18; i++) { pool.Add(New(false)); pool[i].reverbZoneMix = 1; loud.Add(1); last.Add(-1); } echo = new GameObject("echo").AddComponent<AudioReverbZone>(); echo.minDistance = 1e5f; echo.maxDistance = 1e5f + 1; echo.enabled = false; }
    AudioReverbZone echo;
    /// How long a sound hangs about: the size of the room, and how much of it is carpet (Sabine, 1898). Nigel isn't in the room, so he gets none. Browsers get none either.
    public static void Room(Zone z)
    {
        if (!I) return; var e = I.echo; var s = z.area.size; bool open = z.step is "grass" or "sand" || z.bed is "nature" or "night" || s.x > 90 || s.y > 45; e.enabled = !open; if (open) return;
        float h = Mathf.Min(s.y, 12), vol = s.x * h * s.z, skin = 2 * (s.x * s.z + s.x * h + s.z * h), soft = z.step switch { "carpet" => .34f, "metal" => .13f, _ => .17f }, secs = Mathf.Clamp(.161f * vol / (skin * soft), .25f, 3.6f), big = Mathf.InverseLerp(.25f, 2.6f, secs);
        e.reverbPreset = AudioReverbPreset.User; e.decayTime = secs; e.decayHFRatio = z.step == "carpet" ? .5f : .72f; e.room = Mathf.RoundToInt(Mathf.Lerp(-1900, -900, big)); e.roomHF = z.step == "carpet" ? -1400 : -700; e.reflections = -900; e.reflectionsDelay = Mathf.Lerp(.006f, .03f, big); e.reverb = -200; e.reverbDelay = Mathf.Lerp(.01f, .04f, big); e.diffusion = 100; e.density = 100;
    }

    AudioSource New(bool loop) { var g = new GameObject("snd"); g.transform.SetParent(transform); var s = g.AddComponent<AudioSource>(); s.loop = loop; s.playOnAwake = false; s.volume = loop ? 0 : 1; s.rolloffMode = AudioRolloffMode.Linear; s.maxDistance = 22; s.minDistance = 1.5f; s.dopplerLevel = 0; s.reverbZoneMix = 0; return s; }
    static AudioClip Clip(string n) { if (!C.TryGetValue(n, out var c)) C[n] = c = Resources.Load<AudioClip>(n); if (!c) Debug.LogWarning("no sound " + n); return c; }
    AudioSource Free() { foreach (var s in pool) if (!s.isPlaying) return s; foreach (var s in pool) if (!s.loop) return s; return pool[0]; }
    public static AudioSource At(string n, Vector3 p, float v = 1, float pitch = 1, bool loop = false) { if (!I) return null; var s = I.Free(); s.transform.position = p; s.spatialBlend = .85f; s.pitch = pitch; s.volume = v * FxV; s.loop = loop; s.clip = Clip("SFX/" + n); if (Varies.Contains(n)) s.pitch *= Random.Range(.95f, 1.05f); I.voices.Remove(s); I.Heed(s); s.Play(); return s; }
    static readonly HashSet<string> Varies = new() { "cheer", "applause", "gasp", "pop", "door_open", "door_close", "pen", "paper", "page", "thud", "cloth", "plate", "sandy", "ding" };   // the same clap twice is a machine
    void Heed(AudioSource s) { int i = pool.IndexOf(s); if (i < 0) return; if (s.volume != last[i]) loud[i] = s.volume; last[i] = s.volume = loud[i] * (voices.Contains(s) ? 1 : hush); }
    public static AudioSource Play(string n, float v = 1, float pitch = 1) { var s = At(n, Vector3.zero, v, pitch); if (s) s.spatialBlend = 0; return s; }
    /// Menus make a noise even while the game is stopped.
    public static void Ui(string n, float v = 1) { if (I) I.ui.PlayOneShot(Clip("SFX/" + n), v * FxV); }
    public static void Say(string n, Vector3 p, float v) { if (I) I.StartCoroutine(Go()); IEnumerator Go() { AudioClip c; float t = 0; while (!Clips.Ready("VO/" + n, out c) && t < 5) { t += Time.deltaTime; yield return null; } if (!c) yield break; var s = I.Free(); s.transform.position = p; s.spatialBlend = .85f; s.pitch = 1; s.volume = v * VoiceV; s.loop = false; s.clip = c; I.voices.Add(s); I.Heed(s); s.Play(); } }
    public static void Loop(string n, float v = 1) { if (!I) return; I.bedVol = v * (Trim.TryGetValue(n, out var q) ? q : 1); if (I.bed == n) return; I.bed = n; (I.bedA, I.bedB) = (I.bedB, I.bedA); if (n == "") { I.bedA.clip = null; return; } I.bedA.clip = Clip("SFX/" + n); I.bedA.Play(); }
    /// Some rooms are louder than others, and none of them is as interesting as Nigel.
    static readonly Dictionary<string, float> Trim = new() { ["wind"] = .42f, ["reactor"] = .6f, ["servers"] = .62f, ["space"] = .62f, ["clip_rain"] = .75f, ["tense"] = .75f, ["nature"] = .85f };
    /// How loud a button is when it is pressed.
    public static float Level(string n) => n switch { "ding" => .4f, "wrong" => .55f, "button" => .8f, _ => 1 };
    /// Everything fades before the lights go out.
    public static IEnumerator Leave(float secs) { float v = AudioListener.volume; for (float t = 0; t < 1; t += Time.unscaledDeltaTime / secs) { AudioListener.volume = v * (1 - t); yield return null; } AudioListener.volume = 0; }
    public static string Song => I ? I.song : "";
    public static void Music(string n, float v = .5f, bool loop = true)
    {
        if (!I) return; I.songVol = v; if (I.song == n) return; I.song = n; (I.a, I.b) = (I.b, I.a); I.a.clip = null; int me = ++I.asked; if (n == "") return; if (Clips.Ready("Music/" + n, out var c)) Start(c); else I.StartCoroutine(Wait());
        void Start(AudioClip x) { if (me != I.asked) return; I.a.clip = x; I.a.loop = loop; I.a.volume = 0; if (x) I.a.Play(); } IEnumerator Wait() { AudioClip x; while (!Clips.Ready("Music/" + n, out x)) yield return null; Start(x); }
    }
    /// A sound that goes on until it is told to stop.
    public static IEnumerator Fade(AudioSource s, float secs) { if (!s) yield break; float v = s.volume; for (float t = 0; t < 1; t += Time.deltaTime / secs) { s.volume = v * (1 - t); yield return null; } s.Stop(); s.loop = false; }
    void Update()
    {
        float d = Time.unscaledDeltaTime; duck = Mathf.MoveTowards(duck, Talking ? .42f : 1, d * (Talking ? 2.2f : .7f)); hush = Mathf.MoveTowards(hush, Talking ? .5f : 1, d * (Talking ? 4 : 1.2f)); foreach (var s in pool) if (s.isPlaying) Heed(s);
        a.volume = Mathf.MoveTowards(a.volume, a.clip ? songVol * duck * MusicV : 0, d * (a.volume < songVol * .3f ? .22f : .55f)); b.volume = Mathf.MoveTowards(b.volume, 0, d * .13f); if (b.volume == 0 && b.isPlaying) b.Stop();
        bedA.volume = Mathf.MoveTowards(bedA.volume, bedA.clip ? .62f * bedVol * FxV * (.2f + .8f * hush) : 0, d * .5f); bedB.volume = Mathf.MoveTowards(bedB.volume, 0, d * .4f); if (bedB.volume == 0 && bedB.isPlaying) bedB.Stop();
    }
}
