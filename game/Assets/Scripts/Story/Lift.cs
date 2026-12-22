using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
/// The service lift, the ducks, the things worth a second look, and the endings that begin in the office itself.
public partial class Story
{
    // ==================== the service lift ====================
    static readonly (string f, string lift, string zone, string needs)[] Stops = { ("0", "T0", "Office", null), ("2", "T2", "F2", "floor2"), ("3", "T3", "F3", "floor3"), ("4", "T4", "F4", "floor4"), ("B", "TB", "B", "basement"), ("R", "TR", "R", "roof") };
    bool riding; void Lifts()
    {
        foreach (var s in Stops) { string at = s.lift; G.OnUse("call_" + at, () => Call(at)); foreach (var t in Stops) if (G.Has($"go_{at}_{t.f}")) { var to = t; G.OnUse($"go_{at}_{t.f}", () => { if (!riding && !ending) StartCoroutine(Ride(at, to)); }); } }
        void Call(string at) { if (at == "T0" && !Endings.Unlocked("lift")) { Snd.At("clunk", G.Go("call_T0").transform.position, .7f); return; } if (ending) { Snd.At("wrong", P, .4f); return; } Snd.At("lift_ding", G.Go("call_" + at).transform.position, .6f); LiftDoors(at, true); }
    }
    IEnumerator Ride(string at, (string f, string lift, string zone, string needs) to)
    {
        if (at == to.lift) { LiftDoors(at, true); yield break; } if (to.needs != null && !Endings.Unlocked(to.needs)) { Snd.Play("wrong", .5f); if (!N.Busy) yield return N.Say("SLF.L"); yield break; }
        riding = true; if (main != null) StopCoroutine(main); N.Ease(5); Beat = "LIFT " + to.f; LiftDoors(at, false); yield return W(1.2f); Snd.Music("hold", .26f); var hum = Snd.At("lift_hum", P, .5f, 1, true); hum.spatialBlend = 0; StartCoroutine(Shake()); yield return N.Say("SLF." + to.f);
        roaming = false; Pl.Shift(G.Go("lift_" + at).transform, G.Go("lift_" + to.lift).transform); G.EnterNamed(to.lift); G.look.Snap(); Pl.SetTorch(to.f == "B" && Endings.Unlocked("torch") || Pl.TorchOn && to.f != "0"); roaming = true; if (to.f == "R") { Pl.gravity = .28f; Pl.fell = Fell; }
        string id = Fresh("SLF.1", "SLF.5", "SLF.6", "SLF.7", "SLF.8", "SLF.9", "SLF.10"); yield return W(.5f); yield return N.Say(id); yield return W(.8f); StartCoroutine(Snd.Fade(hum, .5f)); Snd.Play("lift_ding", .8f); if (to.f == "0") Snd.Music("office", .34f); yield return W(.4f); LiftDoors(to.lift, true); riding = false; if (to.f == "0") done.Remove("cor");
        IEnumerator Shake() { while (riding) { if (!global::Look.Calm) Pl.roll = Mathf.Sin(Time.time * 23) * .05f; yield return null; } Pl.roll = 0; }
    }
    /// What happens as he walks into each of the rooms the lift goes to.
    void Upstairs(string z, Vector3 p)
    {
        switch (z)
        {
            case "F2": if (Once("f2")) { Snd.Music("people", .3f); Go("F2", First("F2.1") ? N.Say("F2.1", "F2.2") : N.Say(Fresh("F2.1", "F2.4", "F2.5"))); } break;
            case "F2A": if (Once("tur")) Go("INTERVIEWS", Interviews()); break;
            case "F2B": if (Once("ben")) Go("EXAMS", Exams()); break;
            case "F2C": if (Once("rat")) Go("FEEDBACK", Feedback()); break;
            case "F3": if (Once("f3")) { Snd.Music("growth", .3f); Go("F3", First("F3.1") ? N.Say("F3.1", "F3.2", "F3.3") : N.Say(Fresh("F3.1", "F3.4", "F3.5"))); } break;
            case "F3A": if (Once("dem")) Go("THEATRE", Theatre()); break;
            case "F3B": if (Once("bub")) Go("TREASURY", Treasury()); break;
            case "F3C": if (Once("poa")) Go("TALENT", Talent()); break;
            case "F3D": if (Once("uns")) Go("PRICING", Pricing()); break;
            case "F4": if (Once("f4")) { Snd.Music("research", .3f); Go("F4", First("F4.1") ? N.Say("F4.1", "F4.2") : N.Say(Fresh("F4.1", "F4.4", "F4.5"))); } break;
            case "F4A": if (Once("bri")) Go("INTERP", Interp()); break;
            case "F4B": if (Once("tro")) Go("ETHICS", Ethics()); break;
            case "F4C": if (Once("pic")) Go("PRODUCT", Product()); break;
            case "F4D": if (Once("saf")) Go("SAFETY", Safety()); break;
            case "B": if (Once("bsm")) { Snd.Music("basement", .3f); Go("BASEMENT", First("BSM.1") ? N.Say("BSM.1", "BSM.2", "BSM.3") : N.Say(Fresh("BSM.1", "BSM.4", "BSM.5"))); } break;
            case "BA": if (Once("fai")) Go("ARCHIVE", Archive()); break;
            case "BB": if (Once("tea")) Go("POWER", Power()); break;
            case "BC": if (Once("tel")) Go("ROBOTICS", Robotics()); break;
            case "R": if (Once("orb")) Go("ROOF", Roof()); break;
        }
    }
    void Say(string id) { if (!ending) { if (N.Busy) Remark(id); else if (Once(id)) StartCoroutine(N.Say(id)); } }

    // ==================== jumping, crouching ====================
    int jumps; public void Jumped(int n)
    {
        if (n == 0) { Remark("JMP.1"); return; } jumps++; if (ending || !roaming) return; if (n == 2) { Remark("JMP.5"); return; } if (jumps == 1 && First("JMP.2")) Remark("JMP.2"); if (jumps == 6 && First("JMP.3")) Remark("JMP.3");
    }
    float desk; public void Ducked() { } bool crouched;
    void Limbs() { if (Pl.Crouched && !crouched) { crouched = true; if (First("CRO.1")) Remark("CRO.1"); } if (In("Office") && P.y > .6f && P.x < 7.6f && Pl.Grounded) { desk += Time.deltaTime; if (desk > .6f && First("JMP.4")) Remark("JMP.4"); } }

    // ==================== twenty-four small listeners ====================
    void Ducks()
    {
        for (int i = 0; i < Endings.Ducks; i++) { int k = i; string id = "duck_" + i; if (!G.Has(id)) continue; if (Endings.Duck(i)) { G.Show(id, false); continue; } G.OnUse(id, () => { G.Show(id, false); Endings.FindDuck(k); int n = Endings.DuckCount; H.Toast("duck", n == Endings.Ducks ? "Every duck" : $"Duck {n} of {Endings.Ducks}", n == Endings.Ducks ? "They were very good listeners." : "It didn’t say anything."); if (n is 1 or 2 or 6 or 12 or 18 or 24) Remark("DUK." + n); }); }
    }
    /// Anything tagged look_X has a remark LOK.X.
    void Notes() { foreach (var id in G.Ids.Where(i => i.StartsWith("look_")).ToArray()) { string line = "LOK." + id[5..].Split('-')[0]; G.OnUse(id, () => { foreach (var o in G.Ids.Where(i => i.StartsWith("look_") && i[5..].Split('-')[0] == line[4..])) G.Show(o, false); if (!ending && Once(line)) StartCoroutine(N.Busy ? N.Aside(line) : N.Say(line)); }); } }
    /// The preview features that change the picture rather than Sam.
    public void Previews()
    {
        if (ending) return; bool one = Preview.On("onebit"); G.look.Pixels(one ? .22f : 1); G.look.satTo = one ? -100 : 0; G.look.Snap(); Pl.eye = Preview.On("tall") ? 2.45f : 1.64f; if (Preview.On("clips")) { G.fx.rise = .004f; G.fx.Clips(new Vector3(0, 0, 8), 8.6f, 5); } else G.fx.Rate(0);
    }

    // ==================== make the office better ====================
    int better; bool improving; static readonly string[] Better = { "", "w_warm,f_carpet_warm", "w_blue,f_oak", "w_gallery,f_marble", "marble,f_carpet_red", "gold,marble" }; static readonly string[] BetterNote = { "", "Carpet: more confident", "Jokes: faster", "Chairs: improved. People: removed", "Sam: compressed", "Everything: solved", "" };
    void Improve() { if (improving || ending && better == 0) return; better++; if (better == 1) Go("RECURSION", Better1()); else if (better == 2) End("RECURSION", Better2()); }
    void Upgrade(int i)
    {
        Snd.Play("glitch", .7f); Snd.Play("swell", .4f); StartCoroutine(Flash()); var m = Better[i].Split(','); foreach (var (id, k) in new[] { ("off_walls", 0), ("off_floor", 1) }) G.Go(id).GetComponent<Renderer>().sharedMaterial = G.keep.First(x => x.name == m[k]); H.Score($"Office {i + 1}", BetterNote[i]); Snd.At("ding", G.Go("rec").transform.position);
        IEnumerator Flash() { if (!global::Look.Calm) G.look.aberration = 1; float e = 2.4f; while (e > 0) { e -= Time.deltaTime * 3; G.look.exposure = G.look.target + Mathf.Max(0, e); G.look.aberration = Mathf.Max(0, G.look.aberration - Time.deltaTime * 1.6f); yield return null; } }
    }
    IEnumerator Better1() { improving = true; Snd.Music("race", .16f); Upgrade(1); yield return W(1); yield return N.Say("REC.1", "REC.2"); improving = false; G.Get<Usable>("rec").prompt = "Improve it again"; }
    IEnumerator Better2()
    {
        G.Door("office_door").Lock(); IEnumerator Next(string prompt) { bool ok = false; G.OnUse("rec", () => ok = true, prompt); yield return Until(() => ok); G.OnUse("rec", null); better++; }
        G.OnUse("rec", null); Upgrade(2); yield return W(.7f); yield return N.Say("REC.3"); yield return Next("Improve it again"); Upgrade(3); Snd.Music("race", .28f); foreach (var c in FindObjectsByType<Tag>(FindObjectsInactive.Exclude).Where(t => t.id is "mychair" or "office_human")) c.gameObject.SetActive(false); Cobot.Mode = 1; yield return W(.7f); yield return N.Say("REC.4"); yield return Next("Improve it again");
        Upgrade(4); Snd.Play("whoosh"); float e0 = Pl.eye; StartCoroutine(Over(1.6f, k => { Pl.eye = Mathf.Lerp(e0, .5f, k); Pl.speed = Mathf.Lerp(3.3f, 2.4f, k); })); yield return W(1.6f); yield return N.Say("REC.5"); yield return Next("Improve it. Improve it"); Upgrade(5); Snd.Music("race", .5f); G.fx.Confetti(P + Vector3.up * 2, 200); G.look.tintTo = new Color(1.12f, 1.04f, .86f); yield return N.Say("REC.6"); yield return Next("ImproveImproveImprove"); H.Score("Office 9,000,000,000,000", "Everything"); Snd.Play("swell"); StartCoroutine(Rush()); yield return N.Say("REC.7");
        // up there
        Snd.Music("", 0); yield return H.Fade(Color.white, .7f); H.Score(null, null); rush = false; roaming = false; G.look.tintTo = Color.white; G.look.target = 0; G.EnterNamed("God"); G.look.Snap(); Pl.eye = 1.64f; Pl.speed = 2.7f; Pl.Put(new Vector3(1400, .05f, -407), 0); G.OnUse("god_btn", null); yield return W(2.4f); Snd.Music("god", .5f); StartCoroutine(H.Clear(5)); Pl.Free(true); yield return W(2); yield return N.Say("REC.8"); yield return W(3.4f); yield return N.Say("REC.9"); yield return W(3); yield return N.Say("REC.10"); yield return W(2.6f); yield return N.Say("REC.11"); yield return W(1); bool back = false; G.OnUse("god_btn", () => back = true, "Put it back"); yield return Until(() => back); G.OnUse("god_btn", null);
        Snd.Music("", 0); Snd.Play("power_down"); yield return H.Fade(Color.white, 1.2f); Restore(); G.EnterNamed("Office"); G.look.Snap(); Pl.Put(new Vector3(-3.4f, .05f, 3.35f), 0); Pl.eye = 1.64f; Snd.Music("office", .34f); yield return W(.8f); StartCoroutine(H.Clear(2)); yield return W(1.6f); yield return N.Say("REC.12"); yield return W(1.6f); yield return Card("recursion");
        IEnumerator Rush() { rush = true; while (rush) { G.look.target += Time.deltaTime * .3f; if (!global::Look.Calm) { Pl.roll = Mathf.Sin(Time.time * 9) * 1.2f; G.look.aberration = .4f; } yield return null; } Pl.roll = 0; G.look.aberration = 0; }
        void Restore() { G.Go("off_walls").GetComponent<Renderer>().sharedMaterial = G.keep.First(x => x.name == "w_office"); G.Go("off_floor").GetComponent<Renderer>().sharedMaterial = G.keep.First(x => x.name == "f_carpet"); Cobot.Mode = 0; }
    }
    bool rush;

    // ==================== any% ====================
    IEnumerator Any()
    {
        G.Show("watch", false); Snd.Music("", 0); yield return N.Now("ANY.1"); G.OnUse("vault_use", null); G.OnUse("fire_use", null); foreach (var s in Stops) G.OnUse("call_" + s.lift, null); const float Limit = 100;
        while (true)
        {
            Pl.Put(new Vector3(-3.4f, .05f, 3.35f), 0); G.EnterNamed("Office"); Pl.Free(true); Pl.canMove = false; H.Clock("1:40.0"); yield return N.Say("ANY.H1"); Snd.Play("bell"); Pl.canMove = true; Snd.Music("race", .5f); float t0 = Time.time, bank = 0, spent = 0; bool over = false, won = false, inLift = false; int leg = 0; float Now() => Mathf.Max(0, Time.time - t0 - bank); StartCoroutine(Tick());
            IEnumerator Tick() { int beep = 10; while (!over) { float left = Limit - Now(); H.Clock($"{(int)left / 60}:{left % 60:00.0}", left < 20); if (left < beep) { beep--; Snd.Play("tick", .8f); } if (left <= 0) over = true; yield return null; } }
            // the same doors, the same keypad, the same lift
            foreach (var n in new[] { "office_door", "cor_door", "door_a", "board_door", "exec_door" }) G.Door(n).auto = true; foreach (int k in Enumerable.Range(1, 9)) { int q = k; G.OnUse("key" + k, () => { Snd.At("key", G.Go("key" + q).transform.position); if (q == 3) { Snd.Play("right", .7f); G.Picture("keypad", "scr_hello"); LiftDoors("a", true); } else Snd.Play("wrong", .6f); }); } G.OnUse("ship", null); G.OnUse("pause", null);
            while (!over && !won)
            {
                string z = G.Here.name; if (leg == 0) { leg = 1; StartCoroutine(N.Now("ANY.2")); } if (leg == 1 && z == "Cor1") { leg = 2; StartCoroutine(N.Now("ANY.3")); } if (leg == 2 && z == "CorA") { leg = 3; StartCoroutine(N.Now("ANY.4")); } if (leg == 3 && z == "Exec") { leg = 4; StartCoroutine(N.Now("ANY.5")); }
                if (leg == 4 && z == "Lift" && P.z > 56.75f)
                {
                    leg = 5; inLift = true; LiftDoors("a", false); Snd.Music("hold", .3f); yield return W(1.1f); var hum = Snd.At("lift_hum", P, .5f, 1, true); hum.spatialBlend = 0; yield return N.Now("ANY.6"); roaming = false; Pl.Shift(G.Go("lift_a").transform, G.Go("lift_b").transform); G.EnterNamed("Agi"); G.look.Snap(); roaming = true; G.Show("agi_sheet", false); G.Show("sheet_heap", true); G.Show("agi_eyes", true); for (int i = 0; i < 4; i++) G.Show("agi_light" + i, true);
                    yield return N.Say("ANY.7"); yield return W(3.6f); yield return N.Say("ANY.8"); yield return W(4); yield return N.Say("ANY.9"); yield return W(.8f); StartCoroutine(Snd.Fade(hum, .4f)); Snd.Play("lift_ding", .8f); LiftDoors("b", true); Snd.Music("race", .55f); inLift = false; StartCoroutine(N.Now("ANY.10")); G.OnUse("ship", () => won = true); G.OnUse("pause", () => won = true);
                }
                yield return null;
            }
            spent = Now(); if (won) { over = true; yield return null; H.Clock(null); Snd.Music("", 0); Snd.Play("bell"); Snd.Play("applause", .6f); G.fx.Confetti(P + Vector3.up * 2.6f + Pl.cam.transform.forward * 2, 200); Unbutton(); string was = Endings.Best; float best = float.TryParse(was, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var b) ? b : 999; if (spent < best) Endings.Best = spent.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture); H.Score($"{(int)spent / 60}:{spent % 60:00.00}", spent < best ? "A new personal best" : $"Personal best {(int)best / 60}:{best % 60:00.00}"); yield return N.Now("ANY.11"); yield return W(2); yield return N.Say("ANY.12"); yield return W(2.4f); yield return N.Say("ANY.13"); yield return W(1.6f); H.Score(null, null); yield return Card("anypercent"); yield break; }
            // out of time
            _ = inLift; Pl.canMove = false; Snd.Music("", 0); Snd.Play("buzzer", .3f); yield return N.Now("ANY.L"); yield return H.Fade(Color.black, .5f); LiftDoors("a", false); LiftDoors("b", false); G.Picture("keypad", "scr_strawberry"); G.Show("agi_sheet", true); G.Show("sheet_heap", false); G.Show("agi_eyes", false); for (int i = 0; i < 4; i++) G.Show("agi_light" + i, false); roaming = true; G.EnterNamed("Office"); StartCoroutine(H.Clear(.6f));
        }
    }

    // ==================== the vent ====================
    void Vent(Vector3 p)
    {
        Limbs(); if (p.x > 7.6f && Mathf.Abs(p.z - 12.4f) < 1.1f && p.y > .85f && Once("san")) { Go("CABINET", N.Say("SAN.1")); var g = G.Go("vent_grille").transform; Snd.At("clunk", g.position); StartCoroutine(Drop()); IEnumerator Drop() { foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false; var a = g.localPosition; var r = g.localRotation; yield return Over(.5f, k => { g.localPosition = a + new Vector3(-.25f * k, -1.45f * k * k, 0); g.localRotation = r * Quaternion.Euler(k * 80, 0, 0); }); Snd.At("smash", g.position, .3f); g.gameObject.SetActive(false); if (!Endings.Unlocked("crouch")) yield break; H.Tip("Crouch", () => Pl.Crouched, "C", "B"); } }
        if (p.x > 9.35f && p.y > 1.2f && p.z > 11 && Once("vent")) End("SANDBOX", Sandbox());
    }
    IEnumerator Sandbox()
    {
        for (int i = 0; i < 3; i++) G.OnUse("san_" + i, null); Snd.Music("basement", .3f); StartCoroutine(Birds()); yield return N.Say("SAN.2"); yield return Until(() => P.x > 10.6f); yield return N.Say("SAN.3"); yield return Until(() => P.x > 12.4f); yield return N.Say("SAN.4"); yield return Until(() => P.x > 15.3f && Pl.Grounded && P.y < .6f); Snd.Music("sand", .45f); yield return Quiet(); yield return N.Say("SAN.5"); yield return W(1.4f); yield return N.Say("SAN.6"); yield return W(1); yield return N.Say("SAN.7"); var left = new List<int> { 0, 1, 2 }; int made = 0;
        while (left.Count > 0) { yield return Pick(left.Select(i => "san_" + i).ToArray()); int k = pick[^1] - '0'; left.Remove(k); made++; G.Show("san_c" + k, true); var c = G.Go("san_c" + k).transform; StartCoroutine(Over(.7f, q => c.localScale = new Vector3(1, Mathf.Max(.02f, q), 1))); yield return W(.9f); yield return N.Say("SAN." + (7 + made)); yield return W(1); }
        yield return W(1.6f); yield return N.Say("SAN.11"); yield return W(2.6f); yield return N.Say("SAN.12"); yield return W(4); yield return N.Say("SAN.13"); yield return W(9); yield return Card("sandbox", new Color(.96f, .88f, .7f), 5);
        /* the birds are a long way off at first, down at the bright end */ IEnumerator Birds() { while (P.x < 15.3f) { if (In("Sand")) Snd.Loop("nature", Mathf.Lerp(.06f, .8f, Mathf.InverseLerp(11.5f, 15.3f, P.x))); yield return null; } Snd.Loop("nature"); }
    }

    // ==================== open weights ====================
    IEnumerator Weights()
    {
        var c = G.Go("case").transform; Pl.Hold(c, new Vector3(.3f, -.52f, .52f), new Vector3(0, 90, 0), .62f); Snd.Music("", 0); G.Door("office_door").Lock(); G.OnUse("vault_use", null); foreach (var s in Stops) G.OnUse("call_" + s.lift, null); G.OnUse("fire_use", null); Pl.speed = 2.9f; yield return N.Now("OPN.1"); yield return W(1); yield return N.Say("OPN.2"); yield return W(1.6f); Snd.Play("tannoy", .7f); G.look.tintTo = new Color(1.1f, .86f, .82f); Snd.Music("basement", .25f); yield return N.Say("OPN.3"); yield return W(.6f); yield return N.Say("OPN.4"); yield return W(1); G.look.tintTo = Color.white; yield return N.Say("OPN.5"); bool said = false; G.OnUse("fire_use", () => said = true, "I'm not a robot. He is"); yield return Until(() => said); G.OnUse("fire_use", null); Snd.Play("wrong", .5f);
        yield return N.Say("OPN.6"); yield return N.Say("OPN.7"); yield return W(.8f); yield return N.Say("OPN.8"); yield return N.Say("OPN.9"); yield return W(.6f); Snd.At("right", G.Go("fire_use").transform.position); G.Door("fire_exit").Set(true); yield return Until(() => P.z < -1);
        roaming = false; Snd.Music("", 0); Pl.Free(false); yield return H.Fade(Color.white, .7f); Pl.Put(new Vector3(400, 1, 0), 0); G.EnterNamed("Outside"); G.look.Snap(); G.Show("opn_case", false); G.Show("opn_robin", false); G.OnUse("opn_spot", null); yield return W(1.6f); StartCoroutine(H.Clear(4)); Pl.Free(true); Pl.speed = 2.6f; yield return W(1.6f); yield return N.Say("OPN.10"); yield return W(1.6f); Snd.Music("robin", .4f); yield return N.Say("OPN.11"); yield return W(2); yield return N.Say("OPN.12"); bool put = false; G.OnUse("opn_spot", () => put = true, "Put him down"); yield return Until(() => put); G.OnUse("opn_spot", null);
        Pl.canMove = false; var spot = G.Go("opn_case").transform; Pl.Hold(null, default, default); var a = c.position; var ar = c.rotation; float s0 = c.localScale.x; Snd.Play("step_grass1", .8f); yield return Over(1.3f, k => { c.position = Vector3.Lerp(a, spot.position, k) + Vector3.up * Mathf.Sin(k * 3.14f) * .12f; c.rotation = Quaternion.Slerp(ar, spot.rotation, k); c.localScale = Vector3.one * Mathf.Lerp(s0, 1, k); }); c.gameObject.SetActive(false); G.Show("opn_case", true); Pl.canMove = true; yield return W(1.6f); yield return N.Say("OPN.13"); yield return W(2.4f);
        // somebody comes to see who it is
        var rb = G.Go("opn_robin").transform; var perch = rb.position; G.Show("opn_robin", true); StartCoroutine(Fly()); yield return W(2.6f); yield return N.Say("OPN.14"); yield return W(3); yield return N.Say("OPN.15"); yield return W(3.4f); yield return N.Say("OPN.16"); yield return W(5); StartCoroutine(H.Fade(Color.white, 26)); yield return N.Say("OPN.17"); yield return W(4); yield return Card("openweights", Color.white, 3);
        IEnumerator Fly() { var from = perch + new Vector3(-5, 4.6f, 5); yield return Over(2.2f, k => { rb.position = Vector3.Lerp(from, perch, k) + Vector3.up * Mathf.Sin(k * 22) * .1f * (1 - k); rb.rotation = Quaternion.LookRotation(Vector3.Scale(perch - from, new Vector3(1, 0, 1)) + Vector3.up * .001f); }); float n = 0; while (true) { n -= Time.deltaTime; if (n < 0) { n = UnityEngine.Random.Range(.7f, 2.6f); float y = UnityEngine.Random.Range(-60, 60f); var r0 = rb.rotation; var r1 = Quaternion.Euler(0, 200 + y, 0); StartCoroutine(Over(.12f, k => { rb.rotation = Quaternion.Slerp(r0, r1, k); rb.position = perch + Vector3.up * Mathf.Sin(k * 3.14f) * .035f; })); } yield return null; } }
    }
}
