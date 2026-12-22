using System.Collections.Generic;
using UnityEngine;
/// Sound effects, room tone and music.
public class Snd : MonoBehaviour
{
    static Snd I; static readonly Dictionary<string, AudioClip> C = new();
    readonly List<AudioSource> pool = new(); AudioSource a, b, bedA, bedB; string song, bed; float songVol = .5f, duck = 1;
    public static bool Talking;
    void Awake() { I = this; a = New(true); b = New(true); bedA = New(true); bedB = New(true); for (int i = 0; i < 14; i++) pool.Add(New(false)); }
    AudioSource New(bool loop) { var g = new GameObject("snd"); g.transform.SetParent(transform); var s = g.AddComponent<AudioSource>(); s.loop = loop; s.playOnAwake = false; s.volume = loop ? 0 : 1; s.rolloffMode = AudioRolloffMode.Linear; s.maxDistance = 22; s.minDistance = 1.5f; s.dopplerLevel = 0; return s; }
    static AudioClip Clip(string n) { if (!C.TryGetValue(n, out var c)) C[n] = c = Resources.Load<AudioClip>(n); if (!c) Debug.LogWarning("no sound " + n); return c; }
    AudioSource Free() { foreach (var s in pool) if (!s.isPlaying) return s; return pool[0]; }
    public static AudioSource At(string n, Vector3 p, float v = 1, float pitch = 1) { if (!I) return null; var s = I.Free(); s.transform.position = p; s.spatialBlend = .85f; s.pitch = pitch; s.volume = v; s.loop = false; s.clip = Clip("SFX/" + n); s.Play(); return s; }
    public static AudioSource Play(string n, float v = 1, float pitch = 1) { var s = At(n, Vector3.zero, v, pitch); if (s) s.spatialBlend = 0; return s; }
    public static AudioSource Say(string n, Vector3 p, float v) { var s = At("click", p, v); s.clip = Clip("VO/" + n); s.Play(); return s; }
    public static void Loop(string n, float v = 1) { if (!I || I.bed == n) return; I.bed = n; (I.bedA, I.bedB) = (I.bedB, I.bedA); if (n == "") { I.bedA.clip = null; return; } I.bedA.clip = Clip("SFX/" + n); I.bedA.Play(); }
    public static void Music(string n, float v = .5f, bool loop = true) { if (!I) return; I.songVol = v; if (I.song == n) return; I.song = n; (I.a, I.b) = (I.b, I.a); if (n == "") { I.a.clip = null; return; } I.a.clip = Clip("Music/" + n); I.a.loop = loop; I.a.volume = 0; I.a.Play(); }
    void Update()
    {
        float d = Time.unscaledDeltaTime; duck = Mathf.MoveTowards(duck, Talking ? .5f : 1, d * 1.6f);
        a.volume = Mathf.MoveTowards(a.volume, a.clip ? songVol * duck : 0, d * .55f); b.volume = Mathf.MoveTowards(b.volume, 0, d * .5f); if (b.volume == 0 && b.isPlaying) b.Stop();
        bedA.volume = Mathf.MoveTowards(bedA.volume, bedA.clip ? .8f : 0, d); bedB.volume = Mathf.MoveTowards(bedB.volume, 0, d); if (bedB.volume == 0 && bedB.isPlaying) bedB.Stop();
    }
}
