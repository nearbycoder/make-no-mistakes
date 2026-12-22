using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
/// Fourth floor. Research: the inside of his head, a trolley, some other narrators, and the Safety team.
public partial class Story
{
    void Floor4() { foreach (var id in "dial_0 dial_1 dial_2 dial_3 bri_toll tro_lever saf_form1 saf_form2 saf_form3 saf_chair saf_stop".Split(' ')) G.OnUse(id, null); foreach (var n in Models) G.OnUse("pic_" + n, null); if (G.Has("layers")) G.OnUse("layers", () => Say("F4.3")); }

    // ==================== feature clamped ====================
    IEnumerator Knob(int k, float to, float secs) { var t = G.Go("knob_" + k).transform; float a = Mathf.DeltaAngle(0, t.localEulerAngles.z); Snd.At("lever", t.position, .3f, 1.6f); yield return Over(secs, q => t.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(a, to, q))); }
    IEnumerator Interp()
    {
        StartCoroutine(Glow()); yield return N.Say("BRI.1"); yield return N.Say("BRI.2"); StartCoroutine(N.Say("BRI.3")); var used = new HashSet<int>(); bool busy = false; void Ready(bool on) { for (int i = 0; i < 3; i++) { int k = i; G.OnUse("dial_" + k, on && !used.Contains(k) ? () => { if (!busy && !ending) StartCoroutine(Turn(k)); } : null); } } Ready(true);
        yield return Until(() => used.Count >= 2 && !busy); yield return Quiet(); yield return N.Say("BRI.4"); G.OnUse("dial_3", () => End("BRIDGE", Bridge()));
        IEnumerator Turn(int k)
        {
            busy = true; used.Add(k); Ready(false); yield return Knob(k, -130, .7f); var tint = G.look.tintTo; if (k == 0) G.look.tintTo = new Color(1, .93f, .95f); if (k == 1) { G.look.tintTo = new Color(1.12f, 1.06f, .84f); Snd.Play("cheer", .3f); } if (k == 2) { G.look.tintTo = new Color(.82f, .92f, 1.12f); Snd.Music("garden", .24f); } yield return N.Now("BRI.D" + (k + 1)); if (!ending) { yield return W(.5f); yield return Knob(k, 130, .7f); G.look.tintTo = Color.white; if (k == 2) Snd.Music("research", .3f); } _ = tint; busy = false; if (!ending) Ready(true);
        }
    }
    /// The lights in his head are brighter while he's talking.
    IEnumerator Glow()
    {
        var r = G.Ids.Where(i => i.StartsWith("neu") && i.Length > 3 && char.IsDigit(i[3])).Select(i => G.Go(i).GetComponentInChildren<Renderer>()).ToArray(); if (r.Length == 0) yield break; var b = new MaterialPropertyBlock(); int em = Shader.PropertyToID("_EmissionColor"); var c0 = r[0].sharedMaterial.HasProperty(em) ? r[0].sharedMaterial.GetColor(em) : Color.white; float talk = 0;
        while (true) { if (In("F4A")) { talk = Mathf.MoveTowards(talk, Snd.Talking ? 1 : 0, Time.deltaTime * 3); float t = Time.time; for (int i = 0; i < r.Length; i++) { float n = Mathf.PerlinNoise(t * (.5f + talk * 2.4f), i * 7.3f); b.SetColor(em, c0 * (.1f + .22f * n + talk * 1.5f * Mathf.Pow(n, 3) * 2.2f)); r[i].SetPropertyBlock(b); } } yield return null; }
    }
    IEnumerator Bridge()
    {
        for (int i = 0; i < 4; i++) G.OnUse("dial_" + i, null); G.Door("ntp_door").Lock(); yield return Knob(3, -130, 1); yield return W(.6f); yield return N.Say("BRI.5"); Snd.Music("bridge", .16f); yield return W(1.4f); yield return N.Say("BRI.6"); Snd.Play("clunk"); G.Show("bri_chains", true); G.look.tintTo = new Color(.92f, 1.02f, 1.08f); yield return W(1); StartCoroutine(Knob(3, -118, .3f)); yield return N.Say("BRI.7"); Snd.Play("clunk"); yield return W(.8f); Snd.Play("swell"); Pl.Free(false); yield return H.Fade(new Color(.8f, .88f, .95f), 1.4f);
        roaming = false; G.look.tintTo = Color.white; G.EnterNamed("Bridge"); G.look.Snap(); Pl.Put(new Vector3(1400, .06f, -65.5f), 0); Pl.speed = 2.5f; Snd.Music("bridge", .4f); StartCoroutine(Sway()); yield return W(1.4f); StartCoroutine(H.Clear(4)); Pl.Free(true); yield return W(2.4f); yield return N.Say("BRI.8"); yield return W(1); yield return N.Say("BRI.9"); yield return Until(() => P.z > -40); yield return N.Say("BRI.10"); yield return Until(() => P.z > -20); yield return N.Say("BRI.11"); yield return Until(() => P.z > -2); yield return N.Say("BRI.12"); yield return Until(() => P.z > 20); yield return N.Say("BRI.13"); yield return Until(() => P.z > 55); bool paid = false; StartCoroutine(N.Say("BRI.14")); G.OnUse("bri_toll", () => paid = true); yield return Until(() => paid); G.OnUse("bri_toll", null); var bar = G.Go("bri_bar").transform; Snd.At("bell", bar.position, .3f); foreach (var c in bar.GetComponentsInChildren<Collider>()) c.enabled = false; yield return Over(1.4f, k => bar.localRotation = Quaternion.Euler(0, 0, -82 * k)); yield return Quiet(); yield return W(3.5f); yield return Card("bridge", Color.white, 5);
        IEnumerator Sway() { while (true) { Pl.roll = global::Look.Calm ? 0 : Mathf.Sin(Time.time * .8f) * .5f * Mathf.Clamp01(1 - Mathf.Abs(P.z) / 40); yield return null; } }
    }

    // ==================== choose your narrator ====================
    static readonly string[] Models = { "mini", "pro", "think", "legacy", "auto", "q" };
    IEnumerator Product() { Snd.Music("research", .16f); yield return N.Say("PIC.1"); yield return N.Say("PIC.2"); StartCoroutine(N.Say("PIC.3")); foreach (var n in Models) if (n != "q") G.Get<Usable>("pic_" + n).prompt = "Listen to him"; yield return Pick(Models.Take(5).Select(n => "pic_" + n).ToArray()); End("PICKER", Picker(pick[4..])); }
    IEnumerator Picker(string first)
    {
        G.Door("prd_door").Lock(); var left = Models.Take(5).ToList(); string now = first; while (true)
        {
            left.Remove(now); yield return Meet1(now); if (left.Count == 0) break; yield return Pick(left.Select(n => "pic_" + n).ToArray()); now = pick[4..];
        }
        yield return W(.8f); yield return N.Say("PIC.7"); yield return N.Say("PIC.8"); foreach (var n in Models) G.Get<Usable>("pic_" + n).prompt = n == "q" ? "Choose him" : "Choose this one"; yield return Pick(Models.Select(n => "pic_" + n).ToArray()); Snd.Play("right", .6f); Snd.Music("", 0); yield return W(1.6f); if (pick == "pic_q") { G.fx.Confetti(G.Go("pb_q").transform.position + Vector3.up * .6f, 160); yield return N.Say("PIC.S"); } else { G.look.rate = .4f; G.look.target = -.7f; yield return N.Say("PIC.O"); } yield return W(3); Snd.Music("robin", .28f); G.look.target = 0; yield return N.Say("PIC.9"); yield return W(1.4f); yield return Card("picker");
        IEnumerator Meet1(string n)
        {
            N.Hush(); var b = G.Go("pb_" + n).transform; bool on = true; StartCoroutine(Nod()); Snd.Play("notify", .5f); yield return W(.5f); switch (n)
            {
                case "mini": yield return N.Say("PIC.M1"); yield return N.Say("PIC.M2"); on = false; yield return N.Say("PIC.4"); break; case "pro": G.look.target = -.5f; yield return N.Say("PIC.P1"); yield return N.Say("PIC.P2"); on = false; G.look.target = 0; yield return N.Say("PIC.5"); break;
                case "think": on = false; yield return N.Say("PIC.T1"); yield return W(4); yield return N.Say("PIC.T2"); yield return W(5); on = true; yield return null; yield return N.Say("PIC.T3"); on = false; yield return W(1); yield return N.Say("PIC.T4"); break;
                case "legacy": yield return N.Say("PIC.L1"); on = false; yield return W(1); yield return N.Say("PIC.6"); break; case "auto": yield return N.Say("PIC.A1"); yield return N.Say("PIC.A2"); yield return N.Say("PIC.A3"); on = false; break;
            }
            IEnumerator Nod() { var p0 = b.localPosition; var r0 = b.localRotation; float w = 0; while (b && (on || w > 0)) { w = Mathf.MoveTowards(w, on && Snd.Talking ? 1 : 0, Time.deltaTime * 5); float t = Time.time * (n == "mini" || n == "auto" ? 19 : 9); b.localPosition = p0 + Vector3.up * Mathf.Abs(Mathf.Sin(t)) * .018f * w; b.localRotation = r0 * Quaternion.Euler(0, Mathf.Sin(t * .7f) * 3 * w, 0); yield return null; } b.localPosition = p0; b.localRotation = r0; }
        }
    }

    // ==================== five people and a lever ====================
    bool side; IEnumerator Ethics() { G.Show("tro_car", true); Snd.Music("trolley", .24f); T("tro_text").text = "Trial 1\nHold the lever"; for (int i = 0; i < 6; i++) { G.Show("tro_m" + i, i == 0); G.Show("tro_s" + i, i == 0); } yield return N.Say("TRO.1"); yield return N.Say("TRO.2"); yield return Until(() => D("tro_lever") < 3.4f); End("TROLLEY", Trolley()); }
    static Vector3 Line(float s, bool other)
    {   // along the main line, or over the points and along the other one
        var a = new Vector3(-15.6f, .17f, 21); if (!other) return O4 + a + Vector3.right * s; var j = new Vector3(-11, .17f, 21); var k = new Vector3(-6.4f, .17f, 26.4f); float d = Vector3.Distance(j, k); if (s < 4.6f) return O4 + a + Vector3.right * s; s -= 4.6f; return O4 + (s < d ? Vector3.Lerp(j, k, s / d) : k + Vector3.right * (s - d));
    }
    IEnumerator Trolley()
    {
        G.Door("eth_door").Lock(); var arm = G.Go("tro_arm").transform; var t = T("tro_text"); side = false; string[] on = { "5 people  /  1 person", "5 strangers  /  your photographs", "1 chief executive  /  the share price", "everybody, slightly  /  a cat, definitely", "Nigel  /  nothing", "" }; bool live = false; G.OnUse("tro_lever", () => { if (!live) { Snd.Play("wrong", .3f); return; } side = !side; StartCoroutine(Throw()); t.text = $"{head}\n{(side ? "Points: other line" : "Points: main line")}"; });
        for (int i = 0; i < 5; i++)
        {
            head = $"Trial {i + 1}:  {on[i]}"; if (i > 0) { G.Show("tro_m" + (i - 1), false); G.Show("tro_s" + (i - 1), false); G.Show("tro_m" + i, true); G.Show("tro_s" + i, true); if (side) { side = false; StartCoroutine(Throw()); } t.text = head; Snd.Play("tram_bell", .3f); yield return N.Say(new[] { "", "TRO.4", "TRO.6", "TRO.8", "TRO.10" }[i]); }
            t.text = head + "\nPull it, or don’t"; live = true; var car = G.Go("tro_car").transform; yield return W(i == 0 ? 2 : 2.6f); Snd.At("tram_bell", car.position, .5f); yield return Run(car, null, i, Nigel.Fast ? 1.2f : 7.5f, () => live = false); live = false; yield return W(1.2f); if (i == 4) { yield return N.Say(side ? "TRO.P" : "TRO.N"); yield return W(2); } else yield return N.Say(new[] { "TRO.3", "TRO.5", "TRO.7", "TRO.9" }[i]); yield return W(.8f);
        }
        // it has been watching
        G.Show("tro_m4", false); G.Show("tro_s4", false); G.Show("tro_m5", true); G.Show("tro_s5", true); G.OnUse("tro_lever", null); t.text = "Trial 6\nAutomatic"; Snd.Music("race", .2f); yield return N.Say("TRO.11"); yield return N.Say("TRO.A1"); G.Show("tro_car2", true); side = true; StartCoroutine(Run(G.Go("tro_car2").transform, true, 5, Nigel.Fast ? 1 : 3.4f, null)); yield return Run(G.Go("tro_car").transform, false, 5, Nigel.Fast ? 1 : 3.4f, null); Snd.Music("", 0); yield return W(1.4f); yield return N.Say("TRO.12"); G.Go("tro_arm").SetActive(false); Snd.Play("pop"); yield return N.Say("TRO.A2"); yield return W(1); Snd.Music("trolley", .2f); t.text = "“This was a difficult decision.”"; yield return N.Say("TRO.13"); yield return W(1); yield return N.Say("TRO.14"); yield return W(1.4f); yield return Card("trolley");
        IEnumerator Throw() { float a = Mathf.DeltaAngle(0, arm.localEulerAngles.z), b = side ? 28 : -28; yield return Over(.3f, k => arm.localRotation = Quaternion.Euler(0, 90, Mathf.Lerp(a, b, k))); }
        // the car comes out of one tunnel and goes into another; the points are read as it reaches them
        IEnumerator Run(Transform car, bool? fix, int trial, float approach, Action over)
        {
            var snd = Snd.At("trolley", car.position, .6f, 1, true); float s = 0, speed = 4.6f / approach; bool other = fix ?? false, set = false; var hit = new HashSet<Transform>(); while (true)
            {
                speed = Mathf.MoveTowards(speed, Nigel.Fast ? 12 : set ? 6.4f : 4.6f / approach, Time.deltaTime * 3); s += speed * Time.deltaTime; if (!set && s > 4.2f) { set = true; if (fix == null) other = side; over?.Invoke(); } var p = Line(s, other); var q = Line(s + .3f, other); car.position = p; car.rotation = Quaternion.LookRotation(q - p); if (snd) snd.transform.position = p;
                foreach (Transform c in G.Go((other ? "tro_s" : "tro_m") + trial).transform) if (c.position.x < p.x + 1.3f && c.position.x > p.x - .5f && hit.Add(c)) { if (c.name.Contains("Text") || c.GetComponent<TMP_Text>()) continue; StartCoroutine(Flat(c)); Snd.At("thud", c.position, .7f, UnityEngine.Random.Range(.9f, 1.3f)); } if (s > 17.6f) break; yield return null;
            }
            if (snd) { snd.loop = false; snd.Stop(); } car.position = Line(0, false); car.rotation = Quaternion.LookRotation(Vector3.right);
        }
        IEnumerator Flat(Transform c) { var a = c.localPosition; var r = c.localRotation; float z = UnityEngine.Random.Range(-1.8f, 1.8f), x = UnityEngine.Random.Range(.6f, 2.4f), w = UnityEngine.Random.Range(300, 700f); yield return Over(.9f, k => { c.localPosition = a + new Vector3(x * k, Mathf.Sin(k * 3.14f) * 1.3f - .06f * k, z * k); c.localRotation = Quaternion.Euler(-86 * k, w * k, 0) * r; }); }
    }
    string head;

    // ==================== somebody ought to ====================
    IEnumerator Safety() { Snd.Music("research", .14f); yield return N.Say("SAF.1"); yield return N.Say("SAF.2"); StartCoroutine(N.Say("SAF.3")); yield return Pick("saf_form1"); End("SAFETY", SafetyTeam()); }
    IEnumerator SafetyTeam()
    {
        G.Door("saf_door").Lock(); G.Door("saf_d1").Set(true); float X() => P.x - 1000; H.Score("20", "people in the Safety team, on Monday"); yield return N.Now("SAF.4"); yield return Until(() => X() > 18.6f); H.Score("4", "people in the Safety team"); yield return N.Say("SAF.5"); yield return N.Say("SAF.6"); StartCoroutine(N.Say("SAF.7")); yield return Pick("saf_form2"); G.Door("saf_d2").Set(true); yield return Until(() => X() > 23.8f); H.Score("1", "person in the Safety team. He also does the fire doors"); Snd.Music("", 0); yield return N.Say("SAF.8"); yield return N.Say("SAF.9"); StartCoroutine(N.Say("SAF.10")); yield return Pick("saf_form3"); G.Door("saf_d3").Set(true); H.Score(null, null); yield return Quiet(); yield return N.Say("SAF.11"); yield return Until(() => X() > 26.3f || D("saf_chair") < 2.2f);
        yield return N.Say("SAF.12"); yield return W(1); yield return N.Say("SAF.13"); bool sat = false; G.OnUse("saf_chair", () => sat = true); G.OnUse("saf_stop", () => { Snd.At("buzzer", P, .2f); StartCoroutine(Drip()); G.OnUse("saf_stop", null); }); yield return N.Say("SAF.14"); yield return Until(() => sat); G.OnUse("saf_chair", null); var ch = G.Go("saf_chair").transform.position; yield return Sit(new Vector3(ch.x - .02f, 0, ch.z), 270, 1.14f); yield return W(1.4f); G.Door("saf_d3").Set(false); H.Score("You", "in the Safety team"); yield return W(2); Snd.Music("garden", .24f); H.Score(null, null); yield return N.Say("SAF.15"); yield return W(6); yield return Card("safety", Color.black, 4);
        IEnumerator Drip() { yield return W(.8f); Snd.At("pop", G.Go("saf_chair").transform.position + new Vector3(-.6f, .3f, .3f), .5f); }
    }
}
