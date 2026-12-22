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
    AudioSource v; int serial;
    public bool Busy { get; private set; }
    void Awake()
    {
        v = gameObject.AddComponent<AudioSource>(); v.playOnAwake = false; v.priority = 0;
        if (Lines.Count == 0) foreach (var l in JsonUtility.FromJson<Book>(Resources.Load<TextAsset>("lines").text).lines) Lines[l.id] = l;
    }
    /// Say lines in order, waiting for whatever is being said first.
    public IEnumerator Say(params string[] ids) { foreach (var id in ids) { while (Busy) yield return null; yield return Speak(id); } }
    /// Interrupt whatever is being said.
    public IEnumerator Now(params string[] ids) { Hush(); return Say(ids); }
    /// A remark. It gives up if the story is still talking after a while.
    public IEnumerator Aside(string id) { float t = 7; while (Busy && (t -= Time.deltaTime) > 0) yield return null; if (!Busy) yield return Speak(id); }
    public void Hush() { serial++; v.Stop(); Busy = false; Snd.Talking = false; Hud.I.Subtitle(null, null); }
    IEnumerator Speak(string id)
    {
        int me = ++serial; Busy = true; Heard.Add(id);
        if (!Lines.TryGetValue(id, out var l)) { Debug.LogError("no line " + id); Busy = false; yield break; }
        var c = Resources.Load<AudioClip>("VO/" + id); if (!c) Debug.LogError("no voice " + id);
        float len = Fast ? Autopilot.Pace : c ? c.length : 2; v.clip = c; v.volume = 1; if (!Fast) v.Play(); Snd.Talking = true; OnLine?.Invoke(id, len);
        // show the subtitle a sentence or two at a time, paced by length
        var bits = new List<string>(); foreach (Match m in Regex.Matches(l.text, @"[^.!?]+[.!?,]*\s*")) { var s = m.Value; if (bits.Count > 0 && bits[^1].Length + s.Length < 84) bits[^1] += s; else bits.Add(s); }
        float total = l.text.Length, t = 0; int shown = -1;
        while (t < len && me == serial)
        {
            float at = 0; int k = 0; for (; k < bits.Count - 1; k++) { at += bits[k].Length / total * len; if (t < at) break; }
            if (k != shown) { shown = k; Hud.I.Subtitle(l.who, bits[k].Trim()); }
            t += Time.deltaTime; yield return null;
        }
        if (me != serial) yield break;
        Hud.I.Subtitle(null, null); Snd.Talking = false; float gap = Fast ? .02f : .32f; while (gap > 0 && me == serial) { gap -= Time.deltaTime; yield return null; }
        if (me == serial) Busy = false;
    }
}
