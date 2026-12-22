using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
/// Your narrator. Speaks one line at a time and shows the words.
public class Nigel : MonoBehaviour
{
    [Serializable] public class Line { public string id, who, text; }
    [Serializable] class Book { public Line[] lines; }
    public static readonly Dictionary<string, Line> Lines = new();
    public static bool Fast;                     // automated tests skip the acting
    public static readonly List<string> Heard = new();
    public static Action<string, float> OnLine;
    AudioSource v, other; int serial; float soon; string saying; float said, whole; static List<string> order;
    static string Next(string id, int n) { order ??= new List<string>(Lines.Keys); int i = order.IndexOf(id) + n; return i < order.Count && order[i].Split('.')[0] == id.Split('.')[0] ? order[i] : null; }
    public bool Busy { get; private set; }
    void Awake()
    {
        v = gameObject.AddComponent<AudioSource>(); other = gameObject.AddComponent<AudioSource>(); foreach (var a in new[] { v, other }) { a.playOnAwake = false; a.priority = 0; a.spatialBlend = 0; a.reverbZoneMix = 0; }
        if (Lines.Count == 0) foreach (var l in JsonUtility.FromJson<Book>(Resources.Load<TextAsset>("lines").text).lines) Lines[l.id] = l;
    }
    /// Say lines in order, waiting for whatever is being said first.
    public IEnumerator Say(params string[] ids) { foreach (var id in ids) Clips.Want("VO/" + id); foreach (var id in ids) { while (Busy) yield return null; yield return Own(id); } }
    /// He finishes his own lines: whoever asked for one may have been stopped by then, because the story has moved on.
    IEnumerator Own(string id) { bool done = false; StartCoroutine(Go()); IEnumerator Go() { yield return Speak(id); done = true; } while (!done) yield return null; }
    /// Interrupt whatever is being said.
    public IEnumerator Now(params string[] ids) { Ease(.9f); return Say(ids); }
    /// The story has moved on. If he's nearly at the end of the line he may finish it; otherwise he stops at the end of a word.
    public void Ease(float patience) { if (saying == null || Fast || whole - said > patience) Hush(); }
    /// A remark. It gives up if the story is still talking after a while.
    public IEnumerator Aside(string id) { Clips.Want("VO/" + id); float t = 7; while (Busy && (t -= Time.deltaTime) > 0) yield return null; if (!Busy) yield return Own(id); }
    /// Stop talking: at the end of a word if there's one coming, and with a breath before whoever is next.
    public void Hush()
    {
        serial++; if (saying != null && said < whole - .05f) { if (Autopilot.On && !Fast) Debug.Log($"CUT {saying} {said:0.00}/{whole:0.00}"); soon = .22f; if (v.isPlaying) { if (fading) v.Stop(); else { (v, other) = (other, v); StartCoroutine(Fade(other)); } } } saying = null; Busy = false; Snd.Talking = false; Hud.I.Subtitle(null, null);
    }
    bool fading; static readonly float[] ear = new float[512];
    IEnumerator Fade(AudioSource a)
    {
        fading = true; var c = a.clip; float from = a.volume; for (float t = 0; t < .45f && a.isPlaying; t += Time.unscaledDeltaTime) { a.GetOutputData(ear, 0); float e = 0; foreach (float x in ear) e += x * x; if (e / ear.Length < .0002f * from * from) break; yield return null; }
        for (float t = 0; t < .09f && a.isPlaying; t += Time.unscaledDeltaTime) { a.volume = from * (1 - t / .09f); yield return null; } a.Stop(); fading = false;
    }
    /// Whose voice it is, as the subtitles put it.
    static string Name(Line l)
    {
        string a = l.id.Split('.')[0], b = l.id[(l.id.IndexOf('.') + 1)..]; switch (l.who)
        {
            case "SYSTEM": return "Building"; case "AGENT": return "Agent"; case "RIVAL": return a == "TUR" ? "Candidate B" : "Caller";
            case "HOST": return a switch { "TUR" => "Panel", "BEN" => "Invigilator", "RAT" => "Supervisor", "DEM" => "Announcer", "POA" => "Caller", "UNS" => "Pricing", "FAI" => b == "H2" ? "Court" : "Announcement", "HAL" => "Judge", _ => "The machine" };
        }
        if (a == "PIC") return b switch { "M1" or "M2" or "A1" or "A3" => "Nigel Mini", "P1" or "P2" or "A2" => "Nigel Pro", "T3" => "Nigel Thinking", "L1" => "Nigel Legacy", _ => null }; return null;
    }
    IEnumerator Speak(string id)
    {
        int me = ++serial; Busy = true; Heard.Add(id);
        if (!Lines.TryGetValue(id, out var l)) { Debug.LogError("no line " + id); Busy = false; yield break; }
        for (; (soon > 0 || fading) && !Fast; soon -= fading ? 0 : Time.deltaTime) { yield return null; if (me != serial) yield break; } soon = 0; AudioClip c; float w = 0; while (!Clips.Ready("VO/" + id, out c) && w < 5) { w += Time.deltaTime; yield return null; if (me != serial) yield break; }
        for (int i = 1; i < 4; i++) if (Next(id, i) is { } n) Clips.Want("VO/" + n);   // the next few, most likely
        bool mini = Preview.On("mini") && l.who == "NIGEL"; v.pitch = mini ? 1.32f : 1; float len = Fast ? Autopilot.Pace : (c ? c.length : 1 + l.text.Length * .06f) / v.pitch; v.clip = c; v.volume = Snd.VoiceV; if (!Fast && c) v.Play(); Snd.Talking = true; OnLine?.Invoke(id, len); string who = Name(l);
        // show the subtitle a sentence or two at a time, paced by length
        var bits = new List<string>(); foreach (Match m in Regex.Matches(l.text, @"[^.!?]+[.!?,]*\s*")) { var s = m.Value; if (bits.Count > 0 && bits[^1].Length + s.Length < 84) bits[^1] += s; else bits.Add(s); }
        saying = id; whole = len; float total = l.text.Length, t = 0; said = 0; int shown = -1;
        while (t < len && me == serial)
        {
            float at = 0; int k = 0; for (; k < bits.Count - 1; k++) { at += bits[k].Length / total * len; if (t < at) break; }
            if (k != shown) { shown = k; Hud.I.Subtitle(who, bits[k].Trim()); }
            t += Time.deltaTime; said = t; yield return null;
        }
        if (me != serial) yield break; saying = null;
        Hud.I.Subtitle(null, null); Snd.Talking = false; float gap = Fast ? .02f : .34f; while (gap > 0 && me == serial) { gap -= Time.deltaTime; yield return null; }
        if (me == serial) Busy = false;
    }
}
