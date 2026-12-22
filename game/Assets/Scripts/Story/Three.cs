using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
/// Third floor. Growth: a theatre, a treasury, a talent department, and Pricing.
public partial class Story
{
    void Floor3()
    {
        foreach (var id in "dem_go bub_0 bub_1 bub_2 bub_cheque uns_cancel uns_phone".Split(' ')) G.OnUse(id, null); for (int i = 0; i < 6; i++) G.OnUse("ph_" + i, null); for (int c = 0; c < 4; c++) for (int i = 0; i < 3; i++) if (G.Has($"uns_{c}{i}")) G.OnUse($"uns_{c}{i}", null);
    }

    // ==================== it worked in rehearsal ====================
    void Lamp(bool green) { G.Show("dem_green", green); G.Show("dem_red", !green); }
    void Slide(int n) { G.Picture("dem_screen", "scr_slide" + n); }
    void Clap(float v = .6f) { Snd.At("applause", O3 + new Vector3(0, 2, 20), v); }
    IEnumerator Theatre() { Lamp(false); Snd.Music("", 0); Snd.At("crowd", O3 + new Vector3(0, 1, 20), .35f, 1, true); T("dem_cue").text = "Stand by"; yield return N.Say("DEM.1"); yield return N.Say("DEM.2"); yield return Until(() => P.y > .7f && D("dem_go") < 3.4f && P.z > -400 + 29); End("DEMO", Demo()); }
    IEnumerator Demo()
    {
        G.Door("thr_door").Lock(); var cue = T("dem_cue"); bool said = false, green = false; int early = 0; G.OnUse("dem_go", () => { if (green) { said = true; return; } Snd.Play("buzzer", .3f); early++; if (early == 1) { Snd.At("gasp", O3 + new Vector3(0, 2, 20), .7f); StartCoroutine(N.Now("DEM.E")); } });
        IEnumerator Cue(string words, float wait = 1.6f) { yield return Quiet(); cue.text = words; said = false; yield return W(wait + UnityEngine.Random.value * 1.2f); green = true; Lamp(true); Snd.Play("ding", .4f); yield return Until(() => said); green = false; Lamp(false); cue.text = "Wait"; }
        cue.text = "Wait for green"; yield return N.Say("DEM.3"); yield return W(.6f); Snd.Play("tannoy", .6f); yield return W(.8f); yield return N.Say("DEM.H1"); Clap(.8f); Snd.Play("cheer", .4f); Snd.Music("growth", .3f); yield return W(1.4f);
        yield return Cue("Good evening.\nToday, everything changes."); yield return N.Say("DEM.4"); Clap(); Slide(1); yield return W(1); yield return Cue("Our most capable\nmodel ever."); yield return N.Say("DEM.5"); Clap(.8f); yield return W(1); Slide(2); yield return Cue("“Book me a table for two,\nin Paris.”"); yield return N.Say("DEM.6"); Slide(5); yield return W(2.4f); yield return N.Say("DEM.A1"); Slide(3);
        // four hundred tables
        for (int i = 0; i < 16; i++) G.Show("dem_t" + i, false); G.Show("dem_tables", true); StartCoroutine(Tables()); yield return W(.8f); yield return N.Say("DEM.7"); Clap(.5f); yield return Cue("It can also see.\nHold something up.", 2.2f); yield return N.Say("DEM.8"); Snd.Play("scan", .5f); yield return W(2); Slide(4); yield return N.Say("DEM.A2"); yield return W(.8f); Snd.Play("gasp", .3f); G.Picture("dem_screen", "scr_wifi"); Snd.Loop("tense", .7f); yield return N.Say("DEM.9"); yield return W(1.4f); Snd.Loop("room");
        yield return Cue("Please play the video."); Slide(6); yield return N.Say("DEM.10"); Clap(.4f); yield return Cue("One more thing.", 2); Slide(7); yield return N.Say("DEM.11"); Snd.Play("swell", .8f); var cu = G.Go("dem_curtain").transform; var c0 = cu.localPosition; yield return Over(1.6f, k => { cu.localPosition = c0 + Vector3.down * (k * .02f); cu.localScale = new Vector3(1, Mathf.Lerp(1, .06f, k), 1); }); Snd.At("cloth", cu.position); var rob = G.Go("dem_robot").transform; yield return W(.7f); yield return N.Say("DEM.A3"); yield return N.Say("DEM.12"); Snd.At("gasp", O3 + new Vector3(0, 2, 20), 1); Snd.Music("race", .3f); StartCoroutine(Stroll(rob)); yield return W(.8f); yield return N.Say("DEM.13");
        Slide(8); yield return Cue("Rolling out today.\nTo some users. In some countries.\nOver the coming weeks.", .6f); yield return N.Say("DEM.14"); Snd.Music("", 0); G.look.rate = 9; G.look.target = -5; Snd.Play("clunk"); Snd.Play("applause", .9f); yield return W(2.6f); yield return N.Say("DEM.15"); yield return Card("demo");
        IEnumerator Tables() { for (int i = 0; i < 16; i++) { var g = G.Go("dem_t" + i).transform; g.gameObject.SetActive(true); float s = g.localScale.x; Snd.At("thud", g.position, .35f, UnityEngine.Random.Range(.9f, 1.3f)); StartCoroutine(Over(.25f, k => g.localScale = Vector3.one * s * Mathf.Max(.05f, k))); yield return W(UnityEngine.Random.Range(.15f, .7f)); } }
        IEnumerator Stroll(Transform r) { var a = r.position; var y0 = r.rotation; foreach (var to in new[] { new Vector3(4.6f, .9f, 29), new Vector3(3, .9f, 28), new Vector3(3, .9f, 27.6f) }) { var b = O3 + to; float d = Vector3.Distance(a, b); r.rotation = Quaternion.LookRotation(b - a); for (float k = 0; k < 1; k += Time.deltaTime * .9f / d) { r.position = Vector3.Lerp(a, b, k) + Vector3.up * Mathf.Abs(Mathf.Sin(k * d * 5)) * .025f; yield return null; } a = b; Snd.At("step_metal0", b); yield return W(.6f); } _ = y0; }
    }

    // ==================== the same cheque ====================
    IEnumerator Treasury() { var t = T("bub_text"); Snd.Music("bubble", .3f); t.text = "Value of the industry\n<size=170%>$0bn</size>"; yield return N.Say("BUB.1"); yield return N.Say("BUB.2"); yield return N.Say("BUB.3"); yield return Pick("bub_cheque"); End("BUBBLE", Bubble()); }
    IEnumerator Bubble()
    {
        G.Door("tre_door").Lock(); var c = G.Go("bub_cheque").transform; var t = T("bub_text"); var b = G.Go("bub_balloon").transform; float s0 = b.localScale.x, size = 1; var b0 = b.localPosition; Snd.Play("paper"); Pl.Hold(c, new Vector3(.2f, -.24f, .55f), new Vector3(-58, 190, 0), .72f); bool blown = false; StartCoroutine(Bob());
        string[] names = { "Invidious", "OpenIsh", "Oracool" }; string[] says = { "BUB.4", "BUB.5", "BUB.6", "BUB.7", "BUB.8", "BUB.9", "BUB.10", "BUB.11" };
        for (int i = 1; i <= 9; i++)
        {
            int to = i % 3; yield return Pick("bub_" + to); Snd.Play("paper", .8f); Snd.Play("ding", .6f); if (i == 9) break; t.text = $"Value of the industry\n<size=170%>${i * 100}bn</size>\n<size=70%>{names[to]} is up {4 + i * 3}%</size>"; Snd.At("balloon", b.position, .8f); float from = size, up = 1 + i * .42f; StartCoroutine(Over(1.5f, k => size = Mathf.Lerp(from, up, k))); if (i % 3 == 0) { Snd.Play("applause", .4f); G.fx.Confetti(b.position + Vector3.up * .6f, 60); } if (i == 6) Snd.Music("bubble", .16f); yield return N.Say(says[i - 1]); if (i >= 7) { Pl.speed = i == 7 ? 2.3f : 1.7f; Snd.Loop("tense", .7f); }
        }
        yield return W(1.1f); blown = true; b.gameObject.SetActive(false); Pl.Hold(null, default, default); c.gameObject.SetActive(false); Snd.Music("", 0); Snd.Loop(""); Snd.Play("burst"); G.fx.Confetti(b.position + Vector3.up * 1.4f, 400); G.look.aberration = global::Look.Calm ? 0 : .6f; G.look.exposure = 1.6f; G.look.rate = 1.2f; G.look.target = -.9f; t.text = "Value of the industry\n<size=170%>$0bn</size>"; Pl.speed = 3.3f; yield return W(.7f); G.look.aberration = 0; Snd.Play("power_down", .6f); yield return W(2.6f); yield return N.Say("BUB.12"); yield return W(4); yield return N.Say("BUB.13"); yield return W(3); Snd.Music("garden", .24f); yield return N.Say("BUB.14"); yield return W(1.2f); yield return N.Say("BUB.15"); yield return W(2.4f); yield return Card("bubble");
        IEnumerator Bob() { float w = 0; while (!blown) { w += Time.deltaTime; float q = 1 + Mathf.Sin(w * 2.1f) * .012f * size; b.localScale = new Vector3(q, 2 - q, q) * s0 * size; b.localPosition = b0 + new Vector3(Mathf.Sin(w * .6f) * .05f, Mathf.Sin(w * .9f) * .04f - (size - 1) * .1f, 0); yield return null; } }
    }

    // ==================== nine badges and a font ====================
    readonly Dictionary<int, AudioSource> rings = new(); void Ring(int k, bool on) { G.Show("pl_" + k, on); if (on) rings[k] = Snd.At("ring", G.Go("ph_" + k).transform.position, .55f, UnityEngine.Random.Range(.94f, 1.06f), true); else if (rings.Remove(k, out var s) && s) { s.loop = false; s.Stop(); } }
    /// Pick the handset up, listen, and put it back where it was.
    IEnumerator Listen(int k, IEnumerator talk) { Ring(k, false); var h = G.Go("hs_" + k).transform; var par = h.parent; var p0 = h.localPosition; var r0 = h.localRotation; var s0 = h.localScale; Snd.Play("receiver"); Pl.Hold(h, new Vector3(.24f, -.07f, .34f), new Vector3(20, -60, 80)); yield return W(.6f); yield return talk; Pl.Hold(null, default, default); h.SetParent(par, false); h.localPosition = p0; h.localRotation = r0; h.localScale = s0; Snd.At("receiver", h.position); }
    IEnumerator Talent() { Snd.Music("", 0); T("poa_text").text = "Employer: OpenIsh\nSince: Monday"; yield return N.Say("POA.1"); Ring(1, true); yield return W(2.4f); StartCoroutine(N.Say("POA.2")); yield return Pick("ph_1"); End("POACHED", Poached()); }
    IEnumerator Poached()
    {
        G.Door("tal_door").Lock(); var t = T("poa_text"); int[] phone = { 1, 5, 0, 4, 2, 3, 1 }; string[] firm = { "Ideas Machines", "Beta", "Ideas Machines", "Beta", "Reflexion", "OpenIsh, again", "Goggle, legally" }, pay = { "$1,000,000", "$100,000,000", "$200,000,000", "$300,000,000, and soup", "$500,000,000", "$500,000,001", "$1,000,000,000" }, after = { "POA.3", "POA.4", null, "POA.5", "POA.6", "POA.7", null };
        for (int i = 0; i < 7; i++)
        {
            int k = phone[i]; if (i > 0) { yield return W(1.6f); Ring(k, true); yield return Pick("ph_" + k); } yield return Listen(k, N.Now("POA.C" + (i + 1))); H.Score(pay[i], "a year"); t.text = $"Employer: {firm[i]}\nSince: just now"; Snd.Play("reward", .5f, 1 + i * .05f); if (i == 0) Snd.Music("phones", .26f); if (i == 3) { G.Picture("poa_screen", "scr_soup"); G.Show("poa_soup", true); Snd.At("bell", O3 + new Vector3(11, 1, 4.2f), .5f); } if (after[i] != null) { yield return W(.5f); yield return N.Say(after[i]); } if (i == 3) yield return W(1);
        }
        yield return W(1.2f); for (int k = 0; k < 6; k++) { Ring(k, true); yield return W(.25f); } Snd.Music("", 0); yield return N.Say("POA.8"); yield return Pick(Enumerable.Range(0, 6).Select(k => "ph_" + k).ToArray()); for (int k = 0; k < 6; k++) Ring(k, false); Snd.Play("receiver"); H.Score("$1,000,000,000", "a year"); yield return W(1.6f); yield return N.Say("POA.9"); H.Score(null, null); yield return W(1.6f); G.look.rate = .5f; G.look.target = -1.6f; Snd.Music("garden", .24f); yield return W(2); StartCoroutine(Late()); yield return N.Say("POA.10"); yield return W(2); yield return Card("poached", Color.black, 3);
        IEnumerator Late() { yield return W(4.2f); Ring(3, true); yield return W(3); Ring(3, false); }
    }

    // ==================== cancelled ====================
    static readonly int[] RightDoor = { 2, 0, 1, 2 };
    IEnumerator Pricing() { Snd.Music("maze", .16f); if (First("UNS.1")) yield return N.Say("UNS.1"); yield return N.Say("UNS.2"); G.OnUse("uns_cancel", () => End("UNSUBSCRIBE", Unsubscribe())); yield return N.Say("UNS.3"); }
    IEnumerator Unsubscribe()
    {
        G.OnUse("uns_cancel", null); G.Door("pri_door").Lock(); Snd.Play("right", .6f); G.Door("uns_d").Set(true); Snd.Music("maze", .34f); int room = 0; bool lost = false, back = false; StartCoroutine(N.Now("UNS.H1"));
        void Wrong(int c, int i) { if (c == 2 && i == 2) { Snd.Play("thud", .7f); if (Once("other")) StartCoroutine(N.Now("UNS.6")); return; } if (!back) StartCoroutine(Back()); }
        IEnumerator Back() { back = true; Snd.Play("cheer", .5f); G.fx.Confetti(P + Vector3.up * 2 + Pl.cam.transform.forward, 160); Pl.Free(false); yield return H.Fade(Color.white, .35f); Pl.Put(O3 + new Vector3(14.6f, .05f, 12.4f), 90); G.EnterNamed("F3D"); yield return W(.3f); StartCoroutine(H.Clear(.6f)); Pl.Free(true); back = false; if (!lost) { lost = true; yield return N.Now("UNS.H2"); } }
        for (int c = 0; c < 4; c++) for (int i = 0; i < 3; i++) { int cc = c, ii = i; bool ok = i == RightDoor[c]; G.OnUse($"uns_{c}{i}", () => { if (!ok) { Wrong(cc, ii); return; } G.OnUse($"uns_{cc}{ii}", null); G.Show($"uns_{cc}{ii}_t", false); Snd.Play("right", .4f); G.Door($"uns_{cc}{ii}_d").Set(true); }); }
        float X() => P.x - 800; yield return Until(() => X() > 18.4f); yield return Quiet(); yield return N.Say("UNS.4"); while (room < 4) { if (X() > 18.4f + (room + 1) * 5) { room++; if (room == 1) { yield return N.Say("UNS.H3"); yield return N.Say("UNS.5"); } if (room == 2) yield return N.Say("UNS.H4"); if (room == 3) { yield return N.Say("UNS.H5"); yield return N.Say("UNS.7"); } } yield return null; }
        // three minutes past three, on a Wednesday
        var clock = T("uns_clock"); yield return N.Say("UNS.H6"); var from = P; bool rang = false; G.OnUse("uns_phone", () => rang = true); StartCoroutine(N.Say("UNS.8")); Snd.Music("race", .5f); while (true)
        {
            float t0 = Time.time; int beep = 0; while (!rang && Time.time - t0 < 20) { float s = (Time.time - t0) * 3; clock.text = $"15:03:{(int)s:00}"; if ((int)(s / 3) > beep) { beep = (int)(s / 3); Snd.Play("tick", .8f); } yield return null; } if (rang) break;
            clock.text = "15:04:00"; Snd.Play("buzzer", .3f); Pl.Free(false); yield return H.Fade(Color.black, .5f); clock.text = "Wednesday"; Pl.Put(from, 0); yield return W(1.2f); StartCoroutine(H.Clear(.4f)); Pl.Free(true);
        }
        G.OnUse("uns_phone", null); Snd.Music("", 0); Pl.canMove = false; yield return W(1); yield return N.Now("UNS.H7"); yield return W(1.4f); yield return N.Say("UNS.9"); yield return W(1.6f); yield return N.Say("UNS.10"); yield return W(1.2f); yield return N.Say("UNS.H8"); yield return W(1.8f); yield return N.Say("UNS.11"); yield return W(1.4f); yield return Card("unsubscribe");
    }
}
