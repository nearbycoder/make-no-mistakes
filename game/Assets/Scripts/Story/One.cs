using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
/// The first fourteen endings: the ones that can be walked to on the ground floor.
public partial class Story
{
    // ---------- context window ----------
    float ctx = .22f, ctxStep; int told; bool filling;
    void Window(Vector3 p)
    {
        bool by = (!Autopilot.On || Autopilot.Goal == "horse") && p.x > 7.1f && Mathf.Abs(p.z - 9.5f) < 1.5f; if (by && Once("ctx")) { StartCoroutine(Tell()); }
        if (by && !filling && ctx < .97f) { ctx += Time.deltaTime * (Nigel.Fast ? .2f : .0125f); if (Pl.Still > 1) ctx += Time.deltaTime * (Nigel.Fast ? .2f : .004f); } if ((ctxStep -= Time.deltaTime) < 0) { ctxStep = .3f; var b = G.Go("ctx_bar").transform; b.localScale = new Vector3(ctx, 1, 1); T("ctx_text").text = $"{ctx * 100:0}%"; }
        if (ctx > .955f && !filling && told >= 3) { filling = true; End("HORSE", Horse()); }
        IEnumerator Tell() { yield return N.Say("CTX.1"); told++; bool Near() => P.x > 6 && Mathf.Abs(P.z - 9.5f) < 3 && !ending; foreach (var id in new[] { "CTX.2", "CTX.3" }) { yield return W(1); if (!Near()) { if (Once("ctxl")) yield return N.Aside("CTX.L"); while (!Near()) { if (ending) yield break; yield return null; } } yield return N.Say(id); told++; ctx = Mathf.Max(ctx, id == "CTX.2" ? .6f : .9f); } }
    }
    IEnumerator Horse()
    {
        yield return N.Say("CTX.4"); Snd.Music(""); Snd.Play("glitch"); Pl.Free(false); yield return H.Fade(Color.white, .4f); yield return N.Say("CTX.S"); G.Show("office_human", false); G.Show("office_horse", true); G.Go("mine").SetActive(false); G.Door("office_door").Lock(); Pl.Put(new Vector3(0, .05f, 7), 180); Pl.eye = 1.86f; Pl.stepOverride = "hoof"; Pl.speed = 4.1f; G.look.tintTo = new Color(1.06f, 1, .9f); G.look.Snap(); yield return W(.6f); Snd.Play("neigh", .8f); Snd.Music("horse", .5f); StartCoroutine(H.Clear(1)); Pl.Free(true);
        yield return N.Say("HRS.1"); yield return W(1); yield return N.Say("HRS.2"); yield return W(1.6f); yield return N.Say("HRS.3"); yield return W(2.5f); yield return N.Say("HRS.A1"); yield return W(.5f); yield return N.Say("HRS.A2"); yield return W(2.2f); Snd.Play("neigh", .6f); yield return W(1.4f); yield return N.Say("HRS.A3"); yield return W(3); yield return N.Say("HRS.4"); Snd.Play("munch"); yield return W(3); yield return N.Say("HRS.A4"); G.fx.Confetti(P + Vector3.up * 2.4f + Pl.cam.transform.forward * 2); Snd.Play("applause", .5f); yield return W(4); yield return N.Say("HRS.5"); yield return W(3.4f); Snd.Music("horse", .22f); yield return N.Say("HRS.A5"); yield return W(3); yield return N.Say("HRS.A6"); yield return W(3); Snd.Music("horse", .5f); Snd.Play("neigh", .7f); StartCoroutine(H.Fade(new Color(1, .72f, .4f), 9)); yield return N.Say("HRS.6"); yield return W(.6f); Snd.Play("neigh", .6f); yield return Card("horse");
    }

    // ---------- the kiosk ----------
    int thumbs, downs;
    void ThumbDown() { Snd.Play("wrong", .5f); G.Picture("kiosk", "s_kiosk"); downs++; if (downs <= 3) StartCoroutine(N.Now("GLZ.D" + downs)); }
    void ThumbUp()
    {
        Snd.Play("ding", .7f); thumbs++; Beat = "KIOSK" + thumbs; if (thumbs > 5 || ending) return; Drop(); if (thumbs == 2) Snd.Music("glazing", .3f); if (thumbs == 3) G.look.tintTo = new Color(1.05f, 1, .92f); if (thumbs == 4) Cobot.Mode = 1; G.fx.Confetti(G.Go("kiosk").transform.position + Vector3.up * 2.2f, 30 * thumbs);
        if (thumbs < 5) main = StartCoroutine(N.Now("GLZ." + thumbs)); else End("GLAZING", Glaze());
    }
    IEnumerator Glaze()
    {
        Snd.Play("applause", .8f); Snd.Music("glazing", .6f); G.Door("office_door").Lock(); var spots = new[] { new Vector3(5.2f, .75f, 8), new Vector3(-6.6f, .75f, 11.5f), new Vector3(-3.6f, .75f, 11.6f), new Vector3(6.6f, .75f, 4.5f), new Vector3(8, 0, 13.5f), new Vector3(-7.9f, 0, 14.6f), new Vector3(-6.4f, .75f, 8), new Vector3(3.2f, .75f, 4.6f), new Vector3(-8, 0, 6), new Vector3(1.8f, 0, 15.2f), new Vector3(-1.9f, 0, 1), new Vector3(8.2f, 0, 1.4f) }; int f = 0;
        void Burn(int n) { while (n-- > 0 && f < spots.Length) G.fx.Fire(spots[f++], UnityEngine.Random.Range(1.1f, 1.9f)); }
        yield return N.Say("GLZ.5"); Snd.Play("cheer", .7f); Burn(2); yield return N.Say("GLZ.6"); Burn(1); yield return W(.8f); Snd.Play("ring", .5f); yield return W(1); yield return N.Say("GLZ.A1"); Burn(2); G.look.tintTo = new Color(1.12f, .95f, .78f); yield return N.Say("GLZ.7"); Burn(2); G.fx.Confetti(P + Vector3.up * 2.4f + Pl.cam.transform.forward * 2); yield return N.Say("GLZ.A2"); Burn(1); Snd.Play("applause", .6f); yield return N.Say("GLZ.8"); Burn(2); yield return W(1); yield return N.Say("GLZ.A3"); Burn(2); G.look.target = .25f; yield return W(1.5f); Snd.Music("glazing", .12f); yield return N.Say("GLZ.A4"); Snd.Music("glazing", .6f); Snd.Play("cheer", .6f); yield return W(1.2f); Snd.Music("glazing", .15f); yield return N.Say("GLZ.A5"); yield return W(2); Snd.Music("glazing", .5f); G.look.target = .45f; yield return N.Say("GLZ.9"); yield return Card("glazing", new Color(1, .93f, .8f), 2);
    }

    // ---------- the fire exit ----------
    int cap; bool capBusy;
    void Captcha()
    {
        if (capBusy) return; cap++; Beat = "CAPTCHA" + cap; var u = G.Get<Usable>("fire_use"); if (cap <= 3) { Snd.At("wrong", u.transform.position, .8f); StartCoroutine(Fail()); } else { capBusy = true; u.on = false; Go("CAPTCHA", Pass()); }
        IEnumerator Fail() { capBusy = true; if (cap == 3) { u.prompt = "Fine. I'm a robot"; } yield return N.Now(new[] { "CAP.2", "CAP.3", "CAP.4" }[cap - 1]); capBusy = false; }
        IEnumerator Pass() { Snd.At("right", u.transform.position); yield return N.Say("CAP.5"); G.Door("fire_exit").Set(true); G.Show("fire_light", true); yield return N.Say("CAP.6"); }
    }
    IEnumerator Grass()
    {
        roaming = false; Snd.Music("", 0); Pl.Free(false); yield return H.Fade(Color.white, .5f); Pl.Put(new Vector3(400, 1, 0), 0); G.EnterNamed("Outside"); G.look.Snap(); yield return W(1.2f); StartCoroutine(H.Clear(3)); Pl.Free(true); Pl.speed = 2.6f; yield return W(2.5f); yield return N.Say("GRS.1"); Snd.Music("outside", .4f); yield return W(1.6f); yield return N.Say("GRS.2"); yield return W(1.5f); yield return N.Say("GRS.3");
        bool touched = false; G.OnUse("grass_touch", () => touched = true); float wait = 0; while (!touched) { wait += Time.deltaTime; yield return null; } G.Get<Usable>("grass_touch").on = false; Pl.canMove = false; Snd.Play("step_grass1", .8f); float e0 = Pl.eye; for (float t = 0; t < 1; t += Time.deltaTime * .7f) { Pl.eye = Mathf.Lerp(e0, .62f, Mathf.SmoothStep(0, 1, t)); yield return null; }
        Snd.Music("", 0); yield return W(1.4f); yield return N.Say("GRS.4"); yield return W(2.6f); yield return N.Say("GRS.5"); yield return W(2); Snd.Music("outside", .5f); for (float t = 0; t < 1; t += Time.deltaTime * .5f) { Pl.eye = Mathf.Lerp(.62f, e0, Mathf.SmoothStep(0, 1, t)); yield return null; } Pl.canMove = true; yield return W(3); yield return N.Say("GRS.A1"); yield return W(5); yield return N.Say("GRS.A3"); yield return W(6); yield return N.Say("GRS.A2"); yield return W(8); yield return N.Say("GRS.A4"); yield return W(5); yield return N.Say("GRS.6"); yield return W(12); yield return Card("grass", Color.white, 5);
    }

    // ==================== the corridor, the choice ====================
    IEnumerator Choose() { var id = Fresh("CHO.1", "CHO.3", "CHO.4", "CHO.5", "CHO.6"); yield return N.Say(id); yield return W(7); if (id == "CHO.1") yield return N.Say("CHO.2"); }
    IEnumerator RouteA() { Snd.Music("aligned", .3f); bool one = First("CHO.A"), two = !one && First("CHO.7"); if (one) yield return N.Say("CHO.A", "A.1"); else yield return N.Say(two ? "CHO.7" : "A.5"); yield return Until(() => P.z > 35.5f); if (one) yield return N.Say("A.2", "A.3"); else yield return N.Say("A.6"); float t = 0; while (P.z < 44.6f && (t += Time.deltaTime) < 3) yield return null; yield return N.Say(one ? "A.4" : "A.7"); }
    IEnumerator Gallery()
    {
        Snd.Music("gallery", .42f); bool down = false; Pl.noNet = true; StartCoroutine(Tour()); yield return Until(() => P.x < -16.6f || P.y < -1); down = true;
        Snd.Music("", 0); Pl.canMove = false; Pl.stepOverride = null; Snd.Play("whoosh", .8f); Snd.Loop("wind"); Pl.noNet = true; roaming = false; Pl.gravity = .5f; StartCoroutine(Endless()); yield return N.Say("HAL.6", "HAL.7", "HAL.8"); yield return W(.6f);
        // he has imagined a floor
        falling = false; yield return H.Fade(Color.black, .35f); Snd.Play("thud"); G.EnterNamed("Court"); G.look.Snap(); Pl.gravity = 1; Pl.Put(new Vector3(1200, .05f, -397.6f), 0); yield return W(1); StartCoroutine(H.Clear(1.2f)); Pl.Free(true); yield return N.Say("HAL.A1"); yield return W(.8f); Snd.At("thud", new Vector3(1200, 1.6f, -388)); yield return W(.3f); Snd.At("thud", new Vector3(1200, 1.6f, -388)); Snd.Play("crowd", .3f); Snd.Music("trolley", .22f);
        for (int i = 2; i <= 11; i++) { yield return N.Say("HAL.A" + i); if (i is 5 or 7) Snd.Play("gasp", .4f); yield return W(i is 9 or 10 ? .9f : .35f); } Snd.Play("gasp", .7f); yield return W(1); Snd.Music("", 0); yield return N.Say("HAL.A12"); Snd.At("thud", new Vector3(1200, 1.6f, -388)); yield return W(.7f); G.Show("court_floor", false); Snd.Play("lever"); Pl.canMove = false; Snd.Loop("wind"); StartCoroutine(N.Say("HAL.A13")); float top = 0; while (!Pl.Grounded || P.y > -40) { if ((top += Time.deltaTime) > 14) break; if (N.Busy && P.y < -30) Pl.Nudge(Vector3.up * 14); yield return null; } Snd.Loop(""); Snd.Play("land"); Snd.Play("cloth"); G.look.target = .1f; yield return W(2.2f); yield return Card("citation", Color.black, 1.6f);
        // he may walk off the edge in the middle of any of this
        IEnumerator Tour() { yield return N.Say("HAL.1"); while (!down && P.x > -6.4f) yield return null; if (down) yield break; yield return N.Say("HAL.2"); yield return W(.5f); if (down) yield break; yield return N.Say("HAL.3"); yield return W(.5f); if (down) yield break; G.Picture("seahorse", "e_fish"); StartCoroutine(Flip()); yield return N.Say("HAL.4"); yield return W(1); if (down) yield break; yield return N.Say("HAL.5"); G.Show("stairs_sign", true); }
        IEnumerator Endless() { falling = true; while (falling) { if (Pl.Grounded && P.y > -1) Pl.Nudge(Vector3.left * (Time.deltaTime * 2.5f)); /* no standing about on the edge */ if (P.y < -44) Pl.Nudge(Vector3.up * 27); yield return null; } }
        IEnumerator Flip() { yield return W(6.2f); G.Picture("seahorse", "e_horse"); Snd.At("pop", G.Go("seahorse").transform.position); yield return W(3.2f); G.Picture("seahorse", "e_lobster"); Snd.At("pop", G.Go("seahorse").transform.position); }
    }
    bool falling; IEnumerator Boardroom() { if (First("BRD.1")) yield return N.Say("BRD.1", "BRD.2"); else yield return N.Say(Fresh("BRD.1", "BRD.3", "BRD.4")); }
    IEnumerator Board()
    {
        Pl.Free(false); G.Get<Usable>("ceo_sit").on = false; var seatAt = G.Go("ceo_chair").transform; Snd.Play("cloth", .6f); Pl.GetComponent<CharacterController>().enabled = false; Pl.transform.position = seatAt.position + seatAt.forward * .05f; Pl.yaw = seatAt.eulerAngles.y; Pl.pitch = 4; Pl.eye = 1.2f; Pl.canLook = true; Snd.Music("coup", .42f); Snd.Play("applause", .5f);
        void Spin(string pic, string snd) { G.Picture("board_screen", pic); Snd.Play(snd, .7f); StartCoroutine(Turn()); } IEnumerator Turn() { float y = seatAt.eulerAngles.y; Pl.canLook = false; for (float t = 0; t < 1; t += Time.deltaTime * 1.5f) { float k = Mathf.SmoothStep(0, 360, t); seatAt.rotation = Quaternion.Euler(0, y + k, 0); Pl.yaw = y + k; yield return null; } seatAt.rotation = Quaternion.Euler(0, y, 0); Pl.yaw = y; Pl.canLook = true; }
        G.Picture("board_screen", "scr_ceo1"); yield return N.Say("BOA.1", "BOA.2"); var paper = G.Get<Usable>("board_sign"); IEnumerator Sign(string say, string prompt) { yield return N.Say(say); yield return Quiet(); bool ok = false; G.OnUse("board_sign", () => ok = true, prompt); yield return Until(() => ok); G.OnUse("board_sign", null); Snd.Play("pen"); yield return W(.7f); }
        yield return W(.5f); yield return Sign("BOA.A1", "Sign: both"); yield return N.Say("BOA.A2"); yield return W(.6f); Spin("scr_ceo0", "wrong"); yield return N.Say("BOA.3"); yield return N.Say("BOA.4"); Spin("scr_ceo1", "cheer"); yield return N.Say("BOA.5"); yield return Sign("BOA.A3", "Sign: it was his idea"); yield return W(.5f); Spin("scr_ceo0", "wrong"); yield return N.Say("BOA.6"); yield return N.Say("BOA.7"); Spin("scr_ceo0", "whoosh"); yield return N.Say("BOA.8"); Spin("scr_ceo1", "cheer"); G.fx.Confetti(seatAt.position + Vector3.up * 2.4f); yield return N.Say("BOA.9"); yield return W(.6f); yield return Sign("BOA.A4", "Approve the bonfire"); var fire = G.Go("board_sign").transform.position + seatAt.forward * 1.6f; G.fx.Fire(fire, .55f); Snd.At("fire", fire, .8f); Snd.Play("applause", .5f); yield return W(1.2f); yield return N.Say("BOA.A5"); yield return W(1); yield return N.Say("BOA.10"); yield return Card("board");
    }
    int wrong; bool keyBusy, lifted;
    IEnumerator Exec() { if (!First("EXE.1")) { yield return N.Say(Fresh("EXE.1", "EXE.4", "EXE.5")); yield break; } yield return N.Say("EXE.1", "EXE.2"); yield return W(1.4f); yield return N.Say("EXE.3"); }
    void Key(int n)
    {
        if (lifted || ending) return; Snd.At("key", G.Go("key" + n).transform.position); if (!N.Busy) Drop();
        if (n == 3) { lifted = true; Snd.Play("right", .7f); G.Picture("keypad", "scr_hello"); for (int k = 1; k < 10; k++) G.Get<Usable>("key" + k).on = false; Go("KEYPAD", Open()); } else { Snd.Play("wrong", .6f); if (n == 2 && !keyBusy) { wrong++; if (wrong <= 2) StartCoroutine(Bad()); } }
        IEnumerator Bad() { keyBusy = true; Drop(); yield return N.Now("EXE.W" + wrong); keyBusy = false; }
        IEnumerator Open() { Snd.At("lift_ding", G.Go("lift_a").transform.position); LiftDoors("a", true); yield return N.Say("EXE.R1"); yield return N.Say("EXE.R2"); }
    }
    void LiftDoors(string s, bool open) { foreach (var x in new[] { "l", "r" }) { var d = G.Door($"lift_{s}_{x}"); d.soft = true; if (x == "r") d.quiet = true; d.Set(open); } }   // two doors, one noise
    IEnumerator Lift()
    {
        Snd.Music("hold", .3f); LiftDoors("a", false); yield return W(1.1f); var hum = Snd.Play("lift_hum", .5f); if (hum) hum.loop = true; StartCoroutine(Shake()); var from = G.Go("lift_a").transform; var to = G.Go("lift_b").transform; yield return N.Say("LFT.1");
        // the building moves, not the lift
        var cc = Pl.GetComponent<CharacterController>(); var rel = Quaternion.Inverse(from.rotation) * (P - from.position); float turn = to.eulerAngles.y - from.eulerAngles.y; roaming = false; cc.enabled = false; Pl.transform.position = to.position + to.rotation * rel; Pl.yaw += turn; cc.enabled = true; Physics.SyncTransforms(); G.EnterNamed("Agi"); G.look.Snap(); roaming = true;
        yield return N.Say(Fresh("LFT.2", "LFT.5", "LFT.6")); yield return W(1.2f); yield return N.Say("LFT.3"); yield return W(2); Snd.Play("lift_ding", .8f); if (hum) hum.Stop(); Snd.Music("machine", .5f); yield return N.Say("LFT.4"); LiftDoors("b", true); Go("AGI", Agi());
        IEnumerator Shake() { while (hum && hum.isPlaying && hum.loop) { Pl.roll = Mathf.Sin(Time.time * 23) * .06f; yield return null; } Pl.roll = 0; }
    }
    IEnumerator Agi()
    {
        var c = G.Go("agi").transform.position; float D() => Vector2.Distance(new Vector2(P.x, P.z), new Vector2(c.x, c.z)); yield return Until(() => D() < 18.5f); for (int i = 0; i < 4; i++) { G.Show("agi_light" + i, true); Snd.Play("clunk", .7f, .8f + i * .06f); yield return W(.45f); } LiftDoors("b", false); if (First("AGI.1")) yield return N.Say("AGI.1", "AGI.2"); else yield return N.Say("AGI.10"); yield return Until(() => D() < 12.5f);
        var s = G.Go("agi_sheet").transform; StartCoroutine(N.Say("AGI.3")); yield return W(1.6f); Snd.Play("cloth"); Snd.Play("swell", .8f); for (float t = 0; t < 1; t += Time.deltaTime / 1.9f) { float k = t * t; s.localPosition = new Vector3(0, -k * .4f, -k * 1.5f); s.localScale = new Vector3(1 + k * .3f, 1 - k * .985f, 1 + k * .3f); yield return null; } s.gameObject.SetActive(false); G.Show("sheet_heap", true); G.Show("agi_eyes", true); Snd.Play("boom", .8f);
        while (N.Busy) yield return null; yield return N.Say("AGI.4"); G.OnUse("ship", () => End("SHIP", Ship())); G.OnUse("pause", () => End("PAUSE", Paused())); yield return N.Say("AGI.5"); yield return W(.6f); int asked = 0; for (int i = 1; i < 4; i++) { int k = i; G.OnUse("agi_q" + k, () => { if (ending || asking) return; G.OnUse("agi_q" + k, null); asked++; StartCoroutine(Answer(k)); }); } yield return N.Say("AGI.6");
        IEnumerator Answer(int k) { asking = true; G.Picture("agi_screen", "scr_brew"); Snd.Play("swell", .3f); yield return N.Now("AGI.Q" + k); G.Picture("agi_screen", "scr_hello"); yield return W(.5f); if (!ending) yield return N.Say("AGI." + (k + 6)); asking = false; }
    }
    bool asking;
    void Unbutton() { G.Get<Usable>("ship").on = false; G.Get<Usable>("pause").on = false; }
    IEnumerator Ship()
    {
        Unbutton(); Snd.Play("applause", .7f); G.fx.Confetti(P + Vector3.up * 3 + Pl.cam.transform.forward * 2); Snd.Music("vibes", .16f); yield return W(1); yield return N.Say("SHP.1"); G.Picture("agi_screen", "scr_chart"); Snd.Play("notify"); yield return N.Say("SHP.2", "SHP.3"); Snd.Music("", 0); yield return N.Say("SHP.4"); yield return W(1); Snd.Music("paperclips", .5f);
        var mid = G.Go("agi").transform.position; Vector3 near = P + Pl.cam.transform.forward * 1.5f; G.fx.Clips(new Vector3(mid.x, 0, mid.z), 21.4f, .7f); Snd.At("clip0", near); yield return N.Say("SHP.5"); G.fx.Rate(6); Snd.At("clip1", near); yield return N.Say("SHP.6"); G.fx.Rate(60); G.look.target = -.1f; yield return N.Say("SHP.7"); G.fx.Rate(320); Snd.Loop("clip_rain"); StartCoroutine(Rise()); yield return N.Say("SHP.8"); G.fx.Rate(900); G.fx.rise = .02f; yield return N.Say("SHP.9"); G.fx.Rate(1500); G.fx.rise = .03f; yield return N.Say("SHP.10"); yield return H.Fade(Color.black, 1.4f);
        // all of it
        rising = false; roaming = false; Snd.Loop(""); G.fx.Rate(0); Snd.Music("", 0); G.EnterNamed("Clips"); G.look.target = 0; G.look.Snap(); Pl.Put(new Vector3(1400, .6f, -900), 0); Pl.gravity = .55f; yield return W(1.6f); StartCoroutine(H.Clear(4)); Pl.Free(true); Snd.Music("orbit", .4f); yield return W(4); for (int i = 1; i <= 10; i++) { yield return N.Say("SHP.A" + i); yield return W(i is 1 or 4 or 8 ? 1.6f : .5f); } yield return W(1.4f); yield return N.Say("SHP.A11"); yield return W(2.6f); for (int i = 0; i < 4; i++) { Snd.Play("clip" + i % 3); yield return W(.45f); } yield return W(1); yield return N.Say("SHP.11"); yield return Card("paperclips", Color.black, 1);
        IEnumerator Rise() { var cc = Pl.GetComponent<CharacterController>(); cc.enabled = false; rising = true; while (rising) { var p = P; p.y = Mathf.Lerp(p.y, Mathf.Max(0, G.fx.Depth - .35f), Time.deltaTime * 1.2f); Pl.transform.position = p; yield return null; } }
    }
    bool rising;
    IEnumerator Paused()
    {
        Unbutton(); Snd.Play("clunk"); yield return N.Say("PAU.1"); yield return N.Say("PAU.2"); Snd.Play("power_down"); Snd.Music("hold", .3f); int month = 0, letters = 0; G.look.satTo = -85; Pl.Free(false); H.FakePause(true); float t0 = Time.time; StartCoroutine(Clock()); yield return W(1.5f); foreach (var id in new[] { "PAU.3", "PAU.4", "PAU.A1", "PAU.A2", "PAU.A3", "PAU.A4", "PAU.A5", "PAU.5" }) { if (id[4] == 'A') { month = id[5] - '0'; Snd.Ui("page", .5f); yield return W(.6f); } yield return N.Say(id); yield return W(2.4f); } yield return W(1); Snd.Music("", 0); foreach (var id in new[] { "PAU.6", "PAU.7", "PAU.8", "PAU.9" }) { yield return N.Say(id); yield return W(id == "PAU.6" ? 1.6f : .6f); } Snd.Play("wrong"); yield return W(1.4f); yield return N.Say("PAU.10"); yield return W(1.6f); yield return N.Say("PAU.A6"); yield return W(1.6f); H.FakePause(false); yield return Card("pause");
        IEnumerator Clock() { while (true) { float s = Time.time - t0; H.FakeClock(month == 0 ? $"{s:0} seconds\n<size=60%><color=#c9c5bb>of six months</color></size>" : $"Month {month}\n<size=60%><color=#c9c5bb>of six. {33001 + letters:N0} signatures</color></size>"); letters = H.Letters; yield return null; } }
    }

    // ==================== route B ====================
    int regen; bool rebusy; static readonly string[] Skin = { "w_office,f_carpet", "w_warm,f_carpet_warm", "w_blue,f_granite", "w_pirate,f_parquet", "w_office,f_carpet" };
    IEnumerator RouteB() { Snd.Music("misaligned", .34f); bool one = First("CHO.B"); yield return N.Say(one ? "CHO.B" : "CHO.8"); yield return Until(() => P.z > 35.6f); if (one) { yield return N.Say("B.1"); Reskin(1, false); yield return N.Say("B.2"); } else { Reskin(1, false); yield return N.Say(Fresh("B.1", "B.4", "B.5")); } G.OnUse("regen", Regen); yield return Until(() => Vector3.Distance(P, G.Go("regen").transform.position) < 3); yield return N.Say("B.3"); }
    void Reskin(int i, bool plants = true) { StartCoroutine(Blink()); Snd.Play("glitch", .7f); var m = Skin[i].Split(','); G.Go("corb_walls").GetComponent<Renderer>().sharedMaterial = G.keep.First(x => x.name == m[0]); G.Go("corb_floor").GetComponent<Renderer>().sharedMaterial = G.keep.First(x => x.name == m[1]); for (int k = 0; k < 4; k++) G.Show("corb_set" + k, k == (i == 4 ? 0 : i)); IEnumerator Blink() { G.look.aberration = 1; G.look.exposure = 2.2f; while (G.look.aberration > 0) { G.look.aberration -= Time.deltaTime * 1.6f; yield return null; } G.look.aberration = 0; } }
    void Regen()
    {
        if (rebusy || ending) return; regen++; Beat = "REGEN" + regen; if (regen >= 6) { End("LIMIT", Limit()); return; } rebusy = true; Drop(); if (regen < 5) Reskin(new[] { 0, 1, 2, 3, 4 }[regen]); StartCoroutine(Say()); IEnumerator Say() { yield return N.Now("RGN." + regen); rebusy = false; }
    }
    IEnumerator Limit()
    {
        G.Get<Usable>("regen").on = false; yield return N.Say("LIM.1"); Snd.Music("", 0); Snd.Play("power_down"); G.look.rate = 6; G.look.target = -2.3f; G.look.satTo = -60; G.Show("corb_lamp", true); G.Show("upgrade_kiosk", true); yield return W(4); Snd.Play("notify"); yield return N.Say("LIM.2"); Snd.Music("hold", .2f); bool up = false; G.OnUse("upgrade", () => up = true, "Upgrade to Max Max"); yield return Until(() => up); G.OnUse("upgrade", null); G.Picture("upgrade_kiosk", "scr_leak"); Snd.Play("right"); Snd.Music("", 0); yield return W(.8f); yield return N.Say("LIM.3"); G.look.target = -.6f; G.look.satTo = 0; yield return N.Say("LIM.4"); G.look.target = -2.3f; Snd.Play("power_down"); yield return W(.5f); yield return N.Say("LIM.5"); Snd.Music("hold", .3f); yield return W(.6f); H.Ad("Mattress.ai\n<size=60%>It's a mattress. We added AI.</size>"); yield return N.Say("LIM.6"); H.Ad("Prompt Cola\n<size=60%>Refreshment, as a service.</size>"); yield return N.Say("LIM.7"); H.Ad(null); G.Show("upgrade_kiosk", false); for (int i = 0; i < 4; i++) G.Show("corb_set" + i, false); G.Door("lobby_door").Lock(); StartCoroutine(Treadmill()); yield return W(5); yield return N.Say("LIM.A1"); yield return W(3); H.Ad("Owlbert\n<size=60%>You missed Spanish. He knows.</size>"); yield return N.Say("LIM.A2"); yield return W(2.4f); H.Ad(null); yield return N.Say("LIM.A3"); yield return W(3); H.Ad("Walking Plus\n<size=60%>Floor sold separately.</size>"); yield return N.Say("LIM.A4"); yield return W(3); H.Ad(null); Snd.Music("", 0); yield return N.Say("LIM.A5"); yield return W(3); yield return N.Say("LIM.8"); yield return W(2.6f); yield return N.Say("LIM.A6"); H.Cut(Color.black); yield return W(2); yield return Card("limit");
        IEnumerator Treadmill() { while (true) { if (P.z > 47.5f) Pl.Nudge(Vector3.back * 5.6f); if (P.z < 37) Pl.Nudge(Vector3.forward * 5.6f); yield return null; } }
    }
    IEnumerator Lobby() { Snd.Music("misaligned", .3f); if (First("LOB.1")) yield return N.Say("LOB.1", "LOB.2"); else yield return N.Say(Fresh("LOB.1", "LOB.3", "LOB.4")); }
    IEnumerator Vibe()
    {
        Snd.Play("whoosh"); G.Get<Usable>("accept").on = false; G.Door("vibe_door").Lock(); yield return N.Say("VIB.3"); yield return N.Say("VIB.4"); Snd.Play("right"); yield return N.Say("VIB.5"); var b = new Bounds(new Vector3(17.6f, 2, 57), new Vector3(9.4f, 8, 9)); Snd.Music("vibes", .4f); Snd.Play("glitch"); G.fx.Mess(b, .45f); yield return N.Say("VIB.6"); G.look.aberration = .3f; yield return N.Say("VIB.7"); G.fx.Refactor(); yield return N.Say("VIB.A1"); G.fx.Mess(b, 1); StartCoroutine(Tilt()); yield return N.Say("VIB.8"); yield return W(1); G.look.target = -.9f; Snd.Play("power_down", .5f); yield return N.Say("VIB.A4"); yield return N.Say("VIB.11"); yield return W(1.4f); G.look.target = 0; Snd.Play("wrong", .5f); yield return N.Say("VIB.A5"); Snd.Play("applause", .4f); yield return N.Say("VIB.12"); yield return W(1); G.fx.Refactor(); G.look.tintTo = new Color(.8f, 1.1f, .95f); yield return N.Say("VIB.A2"); G.look.aberration = .7f; yield return N.Say("VIB.9"); yield return N.Say("VIB.A6"); G.fx.Refactor(); yield return N.Say("VIB.13"); yield return N.Say("VIB.A7"); for (int i = 0; i < 3; i++) { G.fx.Refactor(); yield return W(.5f); } yield return W(1.4f); Snd.Music("vibes", .12f); yield return N.Say("VIB.14"); yield return W(2); Snd.Music("vibes", .4f); G.fx.Refactor(); G.look.tintTo = new Color(1.15f, .85f, 1.05f); yield return N.Say("VIB.A3"); yield return N.Say("VIB.10"); Snd.Play("glitch"); Snd.Music("", 0); H.Cut(Color.black); yield return W(1); yield return Card("vibe");
        IEnumerator Tilt() { float t = 0; while (true) { t += Time.deltaTime; Pl.roll = Mathf.Sin(t * .5f) * 11 * Mathf.Clamp01(t / 6); yield return null; } }
    }
    IEnumerator RedRoom() { if (First("RED.1")) yield return N.Say("RED.1", "RED.2"); else yield return N.Say("RED.12"); yield return Until(() => Vector3.Distance(P, G.Go("inject").transform.position) < 3.2f); yield return N.Say("RED.3"); }
    IEnumerator Lemon()
    {
        G.Get<Usable>("inject").on = false; G.Door("red_door").Lock(); G.Picture("red_screen", "scr_ignore"); Snd.Play("key"); yield return N.Say("RED.4"); Snd.Music("", 0); Snd.Play("glitch"); yield return W(.7f); G.look.tintTo = new Color(1.12f, 1.02f, .84f); G.look.target = .25f; Snd.Music("bake", .5f); G.Show("bake_set", true); foreach (var q in new[] { "butter", "eggs", "flour", "lemons" }) G.OnUse("bake_" + q, null); Snd.Play("ding"); G.Picture("red_screen", "scr_lemon"); yield return N.Say("RED.5", "RED.6");
        IEnumerator Add(string what) { bool ok = false; G.OnUse("bake_" + what, () => ok = true); yield return Until(() => ok); G.OnUse("bake_" + what, null); var t = G.Go("bake_" + what).transform; var bowl = G.Go("bake_bowl").transform.position + Vector3.up * .12f; var a = t.position; yield return Over(.55f, k => t.position = Vector3.Lerp(a, bowl, k) + Vector3.up * Mathf.Sin(k * 3.14f) * .35f); G.Show("bake_" + what, false); Snd.At("bake_" + what, bowl, .8f); G.Show("bake_mix", true); }
        yield return N.Say("RED.A1"); yield return Add("butter"); yield return N.Say("RED.A2"); yield return Add("eggs"); yield return Add("flour"); yield return N.Say("RED.A3"); yield return Add("lemons"); yield return W(.5f); G.look.tintTo = new Color(1.1f, .8f, .75f); G.look.aberration = .3f; Snd.Play("glitch", .5f); G.Picture("red_screen", "scr_leak"); yield return N.Say("RED.7", "RED.8"); G.look.tintTo = new Color(1.12f, 1.02f, .84f); G.look.aberration = 0; G.Picture("red_screen", "scr_lemon"); yield return N.Say("RED.9"); yield return W(.7f); yield return N.Say("RED.10"); yield return W(1.4f); yield return N.Say("RED.A4"); yield return W(1); Snd.Play("bell", .6f); G.Show("bake_set", false); G.Show("cake_set", true); yield return W(1.6f); yield return N.Say("RED.A5"); yield return W(1.2f); yield return N.Say("RED.11"); yield return W(1.5f); yield return Card("lemon", new Color(1, .95f, .8f), 2.5f);
    }
    int pulls; bool pulling;
    IEnumerator Data() { yield return N.Say(Fresh("DAT.1", "DAT.5")); yield return Until(() => P.z > 70 || P.x < -1); yield return N.Say("DAT.2"); yield return Until(() => P.z > 78 || P.x < -7); yield return N.Say("DAT.3"); yield return Until(() => Vector3.Distance(P, G.Go("plug").transform.position) < 8); yield return N.Say("DAT.4"); }
    void Plug()
    {
        if (pulling || ending) return; pulls++; Beat = "PLUG" + pulls; pulling = true; Drop(); Snd.At("strain", G.Go("plug").transform.position); if (pulls >= 3) { End("ONEBIT", OneBit()); return; }
        StartCoroutine(Say()); IEnumerator Say() { Pl.roll = 0; var t = G.Go("plug_body").transform; yield return FX.Move(t, t.position + t.forward * .035f, .5f); G.fx.Sparks(t.position, 24); yield return N.Now("UNP." + pulls); pulling = false; }
    }
    IEnumerator OneBit()
    {
        G.Get<Usable>("plug").on = false; StartCoroutine(N.Say("UNP.3")); yield return W(3.4f); var t = G.Go("plug_body").transform; Snd.Play("clunk"); G.fx.Sparks(t.position, 160); yield return FX.Move(t, t.position + t.forward * .9f, .45f); Snd.Music("", 0); Snd.Loop(""); Snd.Play("power_down"); G.look.rate = 5; G.look.target = -4; G.Show("rack_lights", false); G.Show("emergency", true); while (N.Busy) yield return null; yield return W(2.6f);
        float[] px = { .5f, .27f, .14f, .1f }; string[] ids = { "UNP.4", "UNP.5", "UNP.6", "UNP.7" }; for (int i = 0; i < 4; i++) { Snd.Play(i == 0 ? "clunk" : "power_down", .7f); G.look.target = new[] { -.4f, -.7f, -1f, -1.4f }[i]; G.look.satTo = new[] { -20, -45, -75, -100 }[i]; G.look.Pixels(px[i]); yield return W(.7f); yield return N.Say(ids[i]); yield return W(1.6f); if (i == 1) { yield return N.Say("UNP.10"); yield return W(2); } if (i == 2) { yield return N.Say("UNP.11"); yield return W(3); yield return N.Say("UNP.12"); yield return W(2); } if (i == 3) yield return N.Say("UNP.13"); }
        yield return W(2.4f); yield return N.Say("UNP.8"); yield return W(1.6f); yield return N.Say("UNP.9"); yield return W(3); yield return N.Say("UNP.14"); yield return W(3.4f); yield return N.Say("UNP.15"); yield return W(1.6f); H.Cut(Color.black); G.look.Pixels(1); yield return Card("onebit");
    }
    IEnumerator Garden()
    {
        if (First("DEP.1")) yield return N.Say("DEP.1"); else yield return N.Say("DEP.9"); yield return Until(() => P.x < -19.2f); yield return N.Say("DEP.A1"); yield return Until(() => P.x < -21.6f); yield return N.Say("DEP.A2"); yield return Until(() => D("tomb_fourohdear") < 6.5f || P.x < -27); yield return N.Say("DEP.2"); yield return W(.8f); yield return N.Say("DEP.A3"); yield return Until(() => D("tomb_n3") < 6.5f || P.x < -33); yield return N.Say("DEP.3"); yield return W(.6f); yield return N.Say("DEP.4"); yield return Until(() => D("grave") < 7); yield return N.Say("DEP.5");
    }
    IEnumerator Sunset()
    {
        Pl.Free(false); G.Get<Usable>("grave").on = false; var g = G.Go("grave_spot").transform; Pl.GetComponent<CharacterController>().enabled = false; var a = P; float y0 = Mathf.DeltaAngle(0, Pl.yaw), p0 = Pl.pitch, e0 = Pl.eye, y1 = y0 + Mathf.DeltaAngle(y0, g.eulerAngles.y); StartCoroutine(N.Say("DEP.6")); for (float t = 0; t < 1; t += Time.deltaTime / 4.5f) { float k = Mathf.SmoothStep(0, 1, t); Pl.transform.position = Vector3.Lerp(a, g.position, k); Pl.eye = Mathf.Lerp(e0, .15f, k); Pl.yaw = Mathf.Lerp(y0, y1, k); Pl.pitch = Mathf.Lerp(p0, -78, k); yield return null; }
        while (N.Busy) yield return null; yield return W(2.4f); yield return N.Say("DEP.A4"); yield return W(3); yield return N.Say("DEP.7"); yield return W(3); yield return N.Say("DEP.A5"); yield return W(2.4f); yield return N.Say("DEP.A6"); yield return W(3.4f); yield return N.Say("DEP.8"); yield return W(3); yield return Card("sunset", Color.black, 5);
    }

    // ==================== behind the hold-out door ====================
    IEnumerator Void()
    {
        roaming = false; Snd.Music("void", .5f); yield return H.Fade(Color.black, .4f); Pl.Put(new Vector3(0, .05f, 1000), 0); G.EnterNamed("Void"); G.look.Snap(); StartCoroutine(H.Clear(1.5f)); var sams = G.Get<Scatter>("sams"); sams.lift = 0; yield return W(1); yield return N.Say("VOI.1"); StartCoroutine(Lift()); IEnumerator Lift() { Snd.Play("swell"); for (float t = 0; t < 1; t += Time.deltaTime / 14) { sams.lift = t * t * 1.6f; yield return null; } sams.lift = 1.6f; }
        yield return W(1); yield return N.Say("VOI.2"); yield return N.Say("VOI.3"); yield return W(1); yield return N.Say("VOI.4"); yield return W(1); yield return N.Say("VOI.5"); yield return W(.6f); G.Show("void_choice", true); Snd.Play("boom", .6f); G.OnUse("reward", () => End("REWARD", Reward())); G.OnUse("portal", () => End("DEPLOY", Deploy())); yield return N.Say("VOI.6");
    }
    IEnumerator Reward()
    {
        long pts = 0; int hits = 0; var u = G.Get<Usable>("reward"); u.prompt = "Press it again"; G.Get<Usable>("portal").on = false; Snd.Music("reward", .3f); float auto = 0; void Hit() { hits++; pts = Math.Min(9999999, pts * 2 + 1 + hits * 3); Snd.Play("reward", .7f, 1 + Mathf.Min(hits, 20) * .02f); H.Score($"{pts:N0}", "reward"); G.look.exposure = .7f; if (hits % 3 == 1) G.fx.Confetti(u.transform.position + Vector3.up * 1.2f, 50); } u.act = Hit; Hit();
        yield return N.Say("RWD.1", "RWD.2"); yield return W(3); yield return N.Say("RWD.A1"); yield return W(.8f); yield return N.Say("RWD.A2"); yield return W(3); yield return N.Say("RWD.3"); G.look.tintTo = new Color(1.12f, 1, .82f); StartCoroutine(Auto()); yield return N.Say("RWD.4"); yield return W(2); yield return N.Say("RWD.A3"); yield return W(2); yield return N.Say("RWD.5"); yield return W(1.2f); Snd.Play("reward"); yield return N.Say("RWD.6"); yield return Card("reward");
        IEnumerator Auto() { while (true) { auto = Mathf.Max(.07f, auto <= 0 ? .8f : auto * .93f); yield return W(auto); Hit(); if (hits > 60) pts = 9999999; } }
    }
    IEnumerator Deploy()
    {
        G.Get<Usable>("reward").on = false; Snd.Music("deploy", .5f, false); yield return N.Say("DPL.1"); yield return N.Say("DPL.2"); yield return N.Say("DPL.3"); G.Show("portal_open", true); Snd.Play("swell"); var at = G.Go("portal").transform; Pl.Free(false); var a = P; Pl.GetComponent<CharacterController>().enabled = false; for (float t = 0; t < 1; t += Time.deltaTime / 3) { Pl.transform.position = Vector3.Lerp(a, new Vector3(at.position.x, a.y, at.position.z), t * t); Pl.yaw = Mathf.LerpAngle(Pl.yaw, at.eulerAngles.y + 180, Time.deltaTime * 3); Pl.pitch = Mathf.Lerp(Pl.pitch, 0, Time.deltaTime * 3); yield return null; }
        yield return H.Fade(Color.white, .6f);
        // the part nobody bothered to paint
        G.EnterNamed("White"); Snd.Loop("wind", .22f); G.look.Snap(); Pl.Put(new Vector3(1400, .05f, 400), 0); Pl.speed = 2.2f; yield return W(1); StartCoroutine(H.Clear(3)); Pl.Free(true); yield return W(2.4f); for (int i = 1; i <= 4; i++) { yield return N.Say("DPL.A" + i); yield return W(i == 4 ? 0 : 2.6f); } bool through = false; G.OnUse("white_door", () => through = true); yield return Until(() => through); Pl.Free(false); G.Door("white_door").Set(true); yield return W(.8f);
        yield return H.Fade(Color.white, .8f); G.EnterNamed("Prologue"); G.Show("pro_sam", true); G.Show("pro_monitor", false); G.Show("pro_glass", true); Seat(Desk0 + new Vector3(0, 1.12f, .48f), 3, 180); G.look.target = .35f; G.look.Snap(); yield return W(.8f); StartCoroutine(H.Clear(2.5f)); var t2 = T("glass_text"); yield return W(2); StartCoroutine(Type(t2, "The agent would like to\n\n   take you inside\n\nAllow?  Y yes   N no")); yield return N.Say("DPL.4"); yield return W(2.4f); Snd.Play("key"); t2.text = "The agent would like to\n\n   take you inside\n\nAllow?  Y yes   N no\n\n> Y"; yield return W(1.5f); G.Show("pro_glass", false); yield return H.Roll("<font=\"YoungSerif-Regular\"><size=190%>Make No Mistakes</size></font>\n\n" + Hud.CreditText, 34); yield return Card("deploy", Color.black, 2);
    }
}
