using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
/// The basement: the archive, the power station and the robot that isn't. And the roof.
public partial class Story
{
    void Floor0() { foreach (var id in "fai_b0 fai_b1 fai_b2 fai_b3 fai_b4 fai_feed fai_novel fai_coat tea_kettle tea_mug tea_spot tel_headset tel_in orb_btn".Split(' ')) G.OnUse(id, null); foreach (var s in Order.Append("x")) if (s != "x") G.OnUse("sw_" + s, null); for (int i = 0; i < 6; i++) G.OnUse("tel_p" + i, null); }

    // ==================== five books, any five ====================
    IEnumerator Archive() { Snd.Music("basement", .24f); T("fai_text").text = "Hungry"; yield return N.Say("FAI.1"); yield return N.Say("FAI.2"); yield return Pick(Enumerable.Range(0, 5).Select(i => "fai_b" + i).ToArray()); End("FAIRUSE", FairUse(pick[^1] - '0')); }
    IEnumerator FairUse(int first)
    {
        G.Door("arc_door").Lock(); G.Show("look_COAT", false); var t = T("fai_text"); var left = Enumerable.Range(0, 5).ToList(); string[] says = { "FAI.3", "FAI.4", "FAI.5", "FAI.6", null }; int fed = 0, now = first; IEnumerator Eat(Transform b)
        {
            Pl.Hold(null, default, default); var a = b.position; var mouth = OB + new Vector3(0, 1.32f, 39.4f); yield return Over(.6f, k => { b.position = Vector3.Lerp(a, mouth, k) + Vector3.up * Mathf.Sin(k * 3.14f) * .2f; }); Snd.At("scan", mouth); Flashy(mouth); yield return W(1.7f); Snd.At("munch", mouth, .6f); b.gameObject.SetActive(false); }
        while (true)
        {
            left.Remove(now); var b = G.Go("fai_b" + now).transform; Snd.Play("paper"); Pl.Hold(b, new Vector3(.22f, -.26f, .5f), new Vector3(-40, 200, 0)); if (says[now] != null) StartCoroutine(N.Now(says[now])); yield return Pick("fai_feed"); yield return Eat(b); fed++; t.text = $"{fed} of 5\n"; if (fed == 5) break; yield return Quiet(); if (fed == 3) { Snd.Play("tannoy", .6f); yield return W(.8f); yield return N.Say("FAI.H1"); Snd.At("thud", OB + new Vector3(0, 1, 16.4f), .8f); Snd.Music("exam", .22f); } if (fed == 4) yield return N.Say("FAI.7"); yield return Pick(left.Select(i => "fai_b" + i).ToArray()); now = pick[^1] - '0';
        }
        yield return Quiet(); Snd.Music("", 0); G.Show("fai_novel_light", true); t.text = "One more"; yield return N.Say("FAI.8"); yield return Pick("fai_novel"); var nv = G.Go("fai_novel").transform; Snd.Play("paper"); Pl.Hold(nv, new Vector3(.18f, -.24f, .46f), new Vector3(-46, 190, 0)); yield return W(.8f); yield return N.Say("FAI.9"); yield return W(1); Snd.Loop("tense", .6f); StartCoroutine(N.Say("FAI.10")); yield return Pick("fai_feed", "fai_coat"); bool kept = pick == "fai_coat"; Snd.Loop(""); if (!kept) { yield return Eat(nv); t.text = "Thank you"; yield return W(1); yield return N.Now("FAI.G"); } else { Pl.Hold(null, default, default); var a = nv.position; var c = G.Go("fai_coat").transform.position + Vector3.up * 1.15f; yield return Over(.8f, k => nv.position = Vector3.Lerp(a, c, k)); Snd.Play("cloth"); nv.gameObject.SetActive(false); t.text = "Hungry"; yield return W(1); yield return N.Now("FAI.K"); }
        yield return W(1.4f); Snd.At("thud", OB + new Vector3(0, 1, 16.4f), 1); yield return W(.6f); yield return N.Say("FAI.H2"); yield return W(1.4f); Snd.Music("bake", .2f); yield return N.Say("FAI.11"); yield return W(1.6f); yield return Card("fairuse");
        void Flashy(Vector3 p) { var l = new GameObject("flash").AddComponent<Light>(); l.transform.position = p + new Vector3(0, .5f, -.4f); l.color = new Color(1, .25f, .15f); l.range = 8; StartCoroutine(Fl()); IEnumerator Fl() { for (float k = 0; k < 1.7f; k += Time.deltaTime) { l.intensity = 14 * Mathf.Abs(Mathf.Sin(k * 7)); yield return null; } Destroy(l.gameObject); } }
    }

    // ==================== nine billion pounds, and milk ====================
    static readonly string[] Order = { "blue", "green", "yellow", "white", "red" };
    IEnumerator Switch(string s, bool on) { var a = G.Go("sw_" + s + "_arm").transform; yield return Over(.25f, k => a.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(on ? -28 : 28, on ? 28 : -28, k))); }
    IEnumerator Power() { Snd.Music("", 0); G.Picture("tea_screen", "scr_leak"); yield return N.Say("TEA.1"); yield return N.Say("TEA.2"); yield return Until(() => D("sw_blue") < 6.5f); End("TEA", Tea()); }
    IEnumerator Tea()
    {
        G.Door("pow_door").Lock(); string[] says = { "TEA.3", "TEA.4", "TEA.5", "TEA.6", "TEA.7" }; var thrown = new HashSet<string>(); Snd.Music("tea", .16f); for (int i = 0; i < 5; i++)
        {
            StartCoroutine(N.Say(says[i])); while (true) { yield return Pick(Order.Where(s => !thrown.Contains(s)).Select(s => "sw_" + s).ToArray()); string got = pick[3..]; yield return Switch(got, true); if (got == Order[i]) { thrown.Add(got); break; } Snd.Play("buzzer", .3f); if (Once("teaw")) StartCoroutine(N.Now("TEA.W")); yield return W(.7f); yield return Switch(got, false); }
            Snd.At(i == 1 ? "belt" : i == 3 ? "whoosh" : "clunk", OB + new Vector3(-14, 2, 8), .8f); G.fx.Sparks(G.Go("sw_" + pick[3..]).transform.position, 14); yield return Quiet();
        }
        Snd.Play("power_up"); yield return W(1.8f); G.Show("tea_core", true); Snd.Loop("reactor", 1); StartCoroutine(Shudder()); yield return W(1.6f); G.Show("tea_on", true); Snd.Play("clunk"); yield return N.Say("TEA.8"); G.Picture("tea_screen", "scr_purpose"); Snd.Play("notify"); yield return N.Say("TEA.H1"); yield return N.Say("TEA.9"); yield return W(2); Snd.Music("", 0); G.Show("tea_lamp", true); yield return N.Say("TEA.10"); yield return W(2); yield return N.Say("TEA.11"); yield return W(1.4f); StartCoroutine(N.Say("TEA.12")); yield return Pick("tea_kettle");
        // all five gigawatts of it
        Snd.At("clunk", G.Go("tea_kettle").transform.position); yield return Quiet(); G.Show("tea_on", false); G.Show("tea_core", false); Snd.Play("power_down"); Snd.Loop("", 0); G.Picture("tea_screen", "scr_brew"); yield return W(1.6f); var boil = Snd.At("kettle", G.Go("tea_kettle").transform.position, 1); yield return N.Say("TEA.13"); yield return W(3); yield return N.Say("TEA.14"); for (float t = 0; t < 18 && boil && boil.isPlaying && boil.clip && boil.clip.name == "kettle" && !Nigel.Fast; t += Time.deltaTime) yield return null; Snd.Music("tea", .4f); yield return W(.8f); StartCoroutine(N.Say("TEA.15")); yield return Pick("tea_mug"); Snd.At("pour", G.Go("tea_mug").transform.position); yield return W(3.2f); var m = G.Go("tea_mug").transform; Pl.Hold(m, new Vector3(.2f, -.24f, .46f), new Vector3(0, 150, 0)); G.Show("tea_table", true); yield return Pick("tea_spot"); Pl.Hold(null, default, default); var a = m.position; var to = G.Go("tea_cup").transform; var end = OB + new Vector3(-12, .8f, 15.6f); yield return Over(.7f, k => m.position = Vector3.Lerp(a, end, k)); m.gameObject.SetActive(false); to.gameObject.SetActive(true); Snd.At("plate", end, .5f); yield return W(3.4f); yield return N.Say("TEA.16"); yield return W(5); yield return Card("tea", Color.black, 5);
        IEnumerator Shudder() { for (float k = 1; k > 0; k -= Time.deltaTime / 3) { if (!global::Look.Calm) Pl.roll = Mathf.Sin(Time.time * 31) * .5f * k; yield return null; } Pl.roll = 0; }
    }

    // ==================== please don't leave the saucepans ====================
    IEnumerator Robotics() { Snd.Music("research", .2f); yield return N.Say("TEL.1"); StartCoroutine(N.Say("TEL.2")); yield return Pick("tel_headset"); End("TELEOP", Teleop()); }
    IEnumerator Teleop()
    {
        G.Door("rob_door").Lock(); Pl.Free(false); G.Show("tel_headset", false); yield return H.Fade(Color.black, .5f); G.Show("tel_robot", false); Pl.SetTorch(false); Pl.Put(OB + new Vector3(13.9f, .05f, 8), 90); Pl.stepOverride = "metal"; Pl.eye = 1.5f; Pl.speed = 2.6f; Pl.lag = .25f; G.look.tintTo = new Color(.86f, 1.02f, 1.08f); G.look.Snap(); H.Rec(true); Snd.Play("power_up", .4f, 1.5f); yield return W(.8f); StartCoroutine(H.Clear(.5f)); Pl.Free(true); yield return N.Say("TEL.3"); StartCoroutine(N.Say("TEL.4")); var left = Enumerable.Range(0, 6).ToList(); int inn = 0, n = 0; Snd.Music("vibes", .16f);
        while (left.Count > 0)
        {
            yield return Pick(left.Select(i => "tel_p" + i).ToArray()); int k = pick[^1] - '0'; left.Remove(k); n++; var p = G.Go("tel_p" + k).transform; if (n == 4) { var a = p.position; yield return Over(.2f, q => p.position = a + Vector3.up * .3f * q); yield return Over(.32f, q => p.position = a + new Vector3(-.5f * q, .3f - 1.05f * q * q, 0)); p.gameObject.SetActive(false); Snd.At("smash", a); yield return W(1); yield return N.Now("TEL.8"); continue; }
            Pl.Hold(p, new Vector3(.12f, -.24f, .5f), new Vector3(-24, 0, 0)); if (n == 6) StartCoroutine(N.Now("TEL.10")); yield return Pick("tel_in"); Pl.Hold(null, default, default); p.gameObject.SetActive(false); G.Show("tel_d" + inn++, true); Snd.Play("plate"); Snd.Play("applause", .16f); yield return Quiet(); string line = n switch { 1 => "TEL.5", 2 => "TEL.6", 3 => "TEL.7", 5 => "TEL.9", _ => null }; if (line != null) yield return N.Say(line);
        }
        yield return W(1); Snd.Play("applause", .7f); Snd.Play("bell", .6f); Snd.Music("", 0); yield return N.Say("TEL.11"); yield return W(1.6f); Snd.Play("wrong", .5f); yield return W(1.4f); yield return N.Say("TEL.12"); yield return W(1);
        // ten thousand kitchens
        Pl.canMove = false; Snd.Music("phones", .16f); StartCoroutine(Houses()); yield return N.Say("TEL.13"); yield return W(2); Snd.Loop(""); yield return Card("teleop", Color.black, 1.6f);
        IEnumerator Houses() { Color[] c = { new(1.1f, .92f, .8f), new(.8f, .95f, 1.15f), new(.95f, 1.1f, .88f), new(1.08f, .9f, 1.06f) }; Vector3[] at = { new(14.2f, .05f, 6.6f), new(16.4f, .05f, 9.4f), new(17.4f, .05f, 5.2f), new(15.4f, .05f, 7.4f) }; float[] y = { 70, 110, 60, 95 }; int i = 0; for (; ; i++) { H.Cut(Color.black); Snd.Play("click", .5f); Pl.Put(OB + at[i % 4], y[i % 4]); Pl.canMove = false; G.look.tintTo = c[i % 4]; G.look.Snap(); yield return new WaitForSeconds(.12f); H.Cut(Ui.Clear); yield return W(Mathf.Max(.7f, 3 - i * .25f)); } }
    }

    // ==================== off, and on again ====================
    void Fell() { if (Once("orbf")) StartCoroutine(N.Now("ORB.F")); }
    IEnumerator Roof()
    {
        Snd.Music("orbit", .4f); float Z() => P.z + 900; yield return N.Say("ORB.1"); yield return N.Say("ORB.2"); yield return N.Say("ORB.3"); yield return Until(() => Z() > 6.6f); yield return N.Say("ORB.4"); yield return Until(() => Z() > 21); yield return N.Say("ORB.5"); yield return Until(() => Z() > 34); yield return N.Say("ORB.6"); yield return Until(() => Z() > 56); yield return N.Say("ORB.7"); yield return Until(() => Z() > 84); End("ORBITAL", Orbital());
    }
    IEnumerator Orbital()
    {
        yield return N.Say("ORB.8"); var u = G.Get<Usable>("orb_btn"); u.hold = 11; bool did = false, on = false; Snd.Music("", 0); u.holding = k => { if (k > .02f && !on) { on = true; if (Once("orb9")) StartCoroutine(N.Now("ORB.9")); } if (k <= 0) on = false; }; G.OnUse("orb_btn", () => did = true); yield return Until(() => did); G.OnUse("orb_btn", null); G.Show("orb_red", false); Snd.Play("power_down"); yield return W(2.6f); Snd.Play("power_up"); yield return W(1.6f); G.Show("orb_blue", true); Snd.Play("lift_ding", .5f); yield return N.Say("ORB.10"); yield return W(2.6f); yield return N.Say("ORB.11"); yield return W(3);
        G.Show("orb_disc", true); var d = G.Go("orb_disc").transform; var a = d.localPosition; var sun = G.Go("orb_sun").GetComponent<Light>(); Snd.Music("orbit", .5f); StartCoroutine(Over(Nigel.Fast ? 2 : 24, k => { d.localPosition = a + Vector3.up * 105 * k; sun.intensity = Mathf.Lerp(.9f, 2.4f, k); sun.color = Color.Lerp(new Color(1, .8f, .55f), new Color(1, .95f, .86f), k); G.look.tintTo = Color.Lerp(Color.white, new Color(1.1f, 1.02f, .92f), k); })); yield return W(2); yield return N.Say("ORB.12"); yield return W(9); yield return Card("orbital", Color.white, 6);
    }
}
