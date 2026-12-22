using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
/// What happens. Each part of the building has a beat; walking into it starts the beat, and walking off abandons it.
public class Story : MonoBehaviour
{
    Game G; Nigel N; Player Pl; Hud H; Coroutine main; public bool roaming; bool ending; readonly HashSet<string> done = new();
    public string Beat { get; private set; } = "";
    Vector3 P => Pl.transform.position;
    bool Once(string k) => done.Add(k);
    static WaitForSeconds W(float s) => new(Nigel.Fast ? s * .12f : s);
    static WaitUntil Until(Func<bool> f) => new(f);
    void Start()
    {
        G = Game.I; N = G.nigel; Pl = G.player; H = Hud.I; H.Cut(Color.black); Wire();
        if (Game.Again) { Game.Again = false; StartCoroutine(Office()); } else if (Autopilot.On) StartCoroutine(Autopilot.Prologue ? Prologue() : Office()); else StartCoroutine(TitleScreen());
    }
    void Go(string name, IEnumerator e) { if (ending) return; Beat = name; if (main != null) StopCoroutine(main); N.Hush(); main = StartCoroutine(e); }
    void End(string name, IEnumerator e) { if (ending) return; Go(name, e); ending = true; }
    IEnumerator Card(string id, Color? c = null, float fade = 1.5f) { Pl.Free(false); yield return H.Fade(c ?? Color.black, fade); yield return H.EndCard(id); Autopilot.Ended(id); Endings.Runs++; Snd.Music(""); if (Autopilot.On && Autopilot.Stay) yield break; Game.Restart(true); }
    void Remark(string id) { if (!ending && Once(id)) StartCoroutine(N.Aside(id)); }
    public void Jumped() { Remark("JMP.1"); }

    // ==================== the real desk ====================
    static readonly Vector3 Desk0 = new(0, 0, -200); Transform cam; bool seat; float seatT; Vector3 seatP; Vector2 seatR;
    void Seat(Vector3 p, float pitch, float yaw) { seat = true; Pl.enabled = false; seatP = p; seatR = new Vector2(pitch, yaw); cam = Pl.cam.transform; cam.SetPositionAndRotation(p, Quaternion.Euler(pitch, yaw, 0)); }
    void LateUpdate() { if (!seat) return; float t = Time.time; cam.SetPositionAndRotation(Vector3.Lerp(cam.position, seatP + new Vector3(Mathf.Sin(t * .5f) * .004f, Mathf.Sin(t * .9f) * .003f, 0), Time.deltaTime * 1.6f), Quaternion.Slerp(cam.rotation, Quaternion.Euler(seatR.x + Mathf.Sin(t * .37f) * .25f, seatR.y + Mathf.Sin(t * .29f) * .4f, Pl.roll), Time.deltaTime * 1.6f)); }
    IEnumerator TitleScreen()
    {
G.EnterNamed("Prologue"); G.look.target = .4f; G.Show("pro_sam", true); G.Get<TMP_Text>("terminal").text = Term("npm install", ""); Pl.cam.fieldOfView = 52;
        var last = Autopilot.TitleOf ?? Endings.Last; if (!string.IsNullOrEmpty(last) && last != "none") { if (last == "onebit") { G.look.satTo = -100; G.look.Pixels(.34f); } else G.Show("t_" + last, true); G.Show("pro_body", last is not ("sunset" or "horse" or "grass" or "paperclips")); G.Show("pro_chair", last is not ("board" or "vibe" or "sunset" or "horse")); }
        G.look.Snap(); Seat(Desk0 + new Vector3(1.74f, 1.16f, -.2f), 0, -108); seatP = Desk0 + new Vector3(1.7f, 1.12f, -.23f); H.Title(); Snd.Music("title", .6f); yield return H.Clear(2.4f); while (true) { var m = UnityEngine.InputSystem.Mouse.current; if (m != null && !H.touch) { var q = m.position.ReadValue() / new Vector2(Screen.width, Screen.height) - Vector2.one * .5f; seatR = new Vector2(0 - Mathf.Clamp(q.y, -.5f, .5f) * 2.4f, -108 + Mathf.Clamp(q.x, -.5f, .5f) * 4); } yield return null; }
    }
    public void Begin(bool prologue) { StopAllCoroutines(); StartCoroutine(Go2(prologue)); }
    IEnumerator Go2(bool p) { yield return H.Fade(Color.black, .8f); Pl.cam.fieldOfView = 70; G.look.satTo = 0; G.look.target = 0; G.look.Pixels(1); G.look.Snap(); foreach (var e in Endings.All) if (e.id != "onebit") G.Show("t_" + e.id, false); G.Show("pro_body", true); G.Show("pro_chair", true); StartCoroutine(p ? Prologue() : Office()); }

    static readonly (string cmd, string note)[] Asks = {
        ("npm install", ""), ("npm install", "again, but with feeling"), ("edit 1 file", ""), ("edit 412 files", ""), ("rm -rf tests/", "the tests were failing. now they aren't."), ("connect to production database", "just to look"),
        ("tell you \"You're absolutely right!\"", "you haven't said anything yet"), ("git push --force", "it's what the branch would have wanted"), ("are you still reading these?", "") };
    static readonly (string, string)[] More = { ("think about it", "for 11 minutes"), ("npm install", "habit"), ("ask permission to ask permission", ""), ("summarise the summary", ""), ("create FINAL_v2_final_ACTUAL.md", "") };
    static string Term(string cmd, string note, string tail = "") => $"<color=#8d99a6>agent  /home/sam/work  02:47</color>\n\n<color=#ffb74d>The agent would like to</color>\n\n   {cmd}\n{(note == "" ? "" : $"   <color=#8d99a6>{note}</color>\n")}\nAllow?  <color=#7fe0a8>Y</color> yes   <color=#8d99a6>N</color> no\n{tail}";
    IEnumerator Type(TMP_Text t, string s) { t.text = s; t.ForceMeshUpdate(); int n = t.textInfo.characterCount; for (float i = 34; i < n; i += Time.deltaTime * (Nigel.Fast ? 900 : 90)) { t.maxVisibleCharacters = (int)i; yield return null; } t.maxVisibleCharacters = 99999; }
    IEnumerator Prologue()
    {
        G.EnterNamed("Prologue"); G.Show("pro_sam", false); Pl.Free(false); H.Playing = true; H.Lock(true); Seat(Desk0 + new Vector3(0, 1.2f, -.36f), 9, 0); seatP = Desk0 + new Vector3(0, 1.18f, -.22f); G.look.target = 0; G.look.Snap(); Snd.Music("title", .4f); var t = G.Get<TMP_Text>("terminal"); t.text = "";
        StartCoroutine(H.Clear(3)); bool told = false, last = false; int yes = 0;
        IEnumerator Tell() { yield return W(1.4f); yield return N.Say("INT.1", "INT.2"); yield return Until(() => yes > 1); yield return N.Say("INT.3"); yield return Until(() => yes > 3); yield return N.Say("INT.4"); yield return Until(() => yes > 6 || yes > 5 && told); told = true; yield return N.Say("INT.5"); last = true; }
        StartCoroutine(Tell()); yield return W(1);
        for (int i = 0; ; i++)
        {
            bool final = last && i > 6; var (cmd, note) = final ? ("take you inside", "") : i < Asks.Length ? Asks[i] : More[(i - Asks.Length) % More.Length];
            yield return Type(t, Term(cmd, note)); if (!final) Snd.At("notify", t.transform.position, .35f); H.Ask(true); bool? a; while ((a = H.ReadAnswer()) == null) yield return null; H.Ask(false); Snd.At("key", t.transform.position, .9f);
            t.text = Term(cmd, note, $"\n> {(a.Value ? "Y" : "N")}"); yield return new WaitForSeconds(.28f); if (!a.Value) { t.text = Term(cmd, note, "\n> N\n\n<color=#8d99a6>Noted. Carrying on.</color>"); if (Once("INT.N")) StartCoroutine(N.Aside("INT.N")); yield return W(1); }
            yes++; if (final) break;
        }
        Snd.Music(""); yield return N.Now("INT.6"); t.text = "<size=150%>\n  thank you</size>"; yield return W(.8f);
        // in we go
        Snd.Play("dive", 1); G.look.rate = 3; G.look.target = 1.2f; G.look.aberration = .6f; seatP = Desk0 + new Vector3(0, 1.16f, .2f); seatR = Vector2.zero; float k = 0; while (k < 1) { k += Time.deltaTime / 1.3f; cam.position = Vector3.Lerp(cam.position, seatP, Time.deltaTime * (1 + k * 6)); G.look.aberration = k; Pl.cam.fieldOfView = Mathf.Lerp(70, 104, k * k); yield return null; }
        yield return H.Fade(new Color(1, .86f, .6f), .12f); seat = false; G.EnterNamed("Tunnel"); G.look.target = 0; G.look.Snap(); var tun = new Vector3(0, 0, -600); cam.position = tun; StartCoroutine(H.Clear(.7f)); StartCoroutine(Tell2()); IEnumerator Tell2() { yield return W(1.6f); yield return N.Say("DIV.1"); }
        float d = Nigel.Fast ? 1.4f : 7.2f; for (float u = 0; u < d; u += Time.deltaTime) { float q = u / d; cam.SetPositionAndRotation(tun + Vector3.forward * (q * q * 170), Quaternion.Euler(Mathf.Sin(u * .9f) * 4, Mathf.Cos(u * .7f) * 4, u * 14)); yield return null; }
        yield return H.Fade(Color.white, .35f); Pl.cam.fieldOfView = 70; Pl.enabled = true; G.look.rate = 1.5f; G.look.aberration = 0; yield return Office(true);
    }

    // ==================== the office ====================
    IEnumerator Office(bool dived = false)
    {
        seat = false; Pl.enabled = true; Pl.cam.fieldOfView = 70; H.Close(); H.Playing = true; H.Lock(true); Pl.Put(new Vector3(-3.4f, .05f, 3.35f), 0); Pl.pitch = 12; Pl.eye = 1.18f; Pl.roll = 0; G.EnterNamed("Office"); roaming = true; G.look.target = 0; G.look.Snap(); Snd.Music("office", .34f); Pl.canLook = true;
        StartCoroutine(H.Clear(dived ? 1.4f : 1.1f)); StartCoroutine(Idle()); StartCoroutine(Chatter()); Beat = "OFFICE"; main = StartCoroutine(Tell()); yield return W(dived ? 1.2f : .7f);
        for (float t = 0; t < 1; t += Time.deltaTime * .8f) { Pl.eye = Mathf.Lerp(1.18f, 1.64f, Mathf.SmoothStep(0, 1, t)); yield return null; } Pl.eye = 1.64f; Pl.canMove = true;
        IEnumerator Tell()
        {
            int run = Endings.Runs + 1; if (run == 1) { yield return W(1); yield return N.Say("OFF.1", "OFF.2", "OFF.3", "OFF.4", "OFF.5"); }
            else { yield return W(.7f); yield return N.Say("RUN." + (run <= 8 ? run : 2 + run % 7)); if (Endings.Last != "") yield return N.Say(Endings.Get(Endings.Last).after); if (Endings.HoldOutOpen && !Endings.Got("deploy")) yield return N.Say("HLD.U"); else yield return N.Say("RUN.GO"); }
        }
    }
    IEnumerator Idle() { foreach (var id in new[] { "IDL.1", "IDL.2", "IDL.3" }) { while (Pl.Still < 22 || N.Busy || ending || H.Blocking) yield return null; if (Autopilot.On) yield break; yield return N.Aside(id); yield return W(25); } }
    IEnumerator Chatter()
    {   // the arms talk to themselves
        var ids = Enumerable.Range(1, 12).OrderBy(_ => UnityEngine.Random.value).ToList(); int i = 0;
        while (true) { yield return new WaitForSeconds(UnityEngine.Random.Range(7f, 13f)); if (G.Here == null || G.Here.name != "Office" || N.Busy || ending || Nigel.Fast) continue; var arms = FindObjectsByType<Cobot>(FindObjectsInactive.Exclude); var c = arms.OrderBy(a => Vector3.Distance(a.transform.position, P)).Skip(UnityEngine.Random.Range(0, 5)).FirstOrDefault(); if (c && Vector3.Distance(c.transform.position, P) < 7) Snd.Say("AGT." + ids[i++ % 12], c.transform.position, .55f); }
    }

    void Wire()
    {
        // office oddments
        G.OnUse("coffee", () => { if (Once("cof")) StartCoroutine(N.Aside("COF.1")); else { Remark("COF.2"); G.Picture("coffee", "scr_brew"); } }); G.OnUse("whiteboard", () => Remark("WHT.1")); G.OnUse("printer", () => { Snd.At("strain", G.Go("printer").transform.position, .4f); Remark("PRN.1"); }); G.OnUse("dashbin", () => Remark("BIN.1")); G.OnUse("cooler", () => Remark("WAT.1")); G.OnUse("mychair", () => Remark("CHR.1"));
        G.OnUse("thumb_up", ThumbUp); G.OnUse("thumb_down", ThumbDown); G.OnUse("fire_use", Captcha); G.OnUse("vault_use", () => { if (Endings.HoldOutOpen) { G.Door("vault").Set(true); G.Get<Usable>("vault_use").on = false; } else { Snd.At("clunk", G.Go("vault").transform.position); if (!N.Busy || Once("hl")) StartCoroutine(N.Now("HLD.L")); } });
        // the route
        G.OnUse("ceo_sit", () => End("BOARD", Board())); G.OnUse("key2", () => Key(2)); G.OnUse("key3", () => Key(3)); foreach (var k in new[] { 1, 4, 5, 6, 7, 8, 9 }) G.OnUse("key" + k, () => Key(k)); G.OnUse("regen", Regen); G.OnUse("upgrade", null); G.OnUse("accept", () => End("VIBE", Vibe())); G.OnUse("inject", () => End("LEMON", Lemon())); G.OnUse("plug", Plug); G.OnUse("grave", () => End("SUNSET", Sunset()));
        G.OnUse("ship", null); G.OnUse("pause", null); G.OnUse("grass_touch", null); G.OnUse("reward", null); G.OnUse("portal", null); G.OnUse("hay_eat", () => { Snd.Play("munch"); if (!N.Busy) StartCoroutine(N.Say("HRS.H")); });
        if (Endings.HoldOutOpen) { G.Get<Usable>("vault_use").prompt = "Open the hold-out set"; G.Show("vault_glow", true); }
    }

    // ==================== following Sam about ====================
    void Update()
    {
        if (!roaming || ending || G.Here == null) return; var p = P; string z = G.Here.name;
        if (z == "Office") { Window(p); if (p.z < 2.4f && p.x > 4.4f && Once("cap1")) StartCoroutine(N.Aside("CAP.1")); }
        if (z == "Cor1" && Once("cor")) Go("COR", N.Say("COR.1"));
        if (z == "Choice" && Once("cho")) { Go("CHOICE", Choose()); G.Door("office_door").Lock(); }
        if (z == "CorA" && Once("a")) { Go("A", RouteA()); G.Door("door_a").Lock(); G.Door("door_b").Lock(); }
        if (z == "CorB" && Once("b")) { Go("B", RouteB()); G.Door("door_a").Lock(); G.Door("door_b").Lock(); }
        if (z == "Gallery" && Once("hal")) End("GALLERY", Gallery()); if (z == "Board" && Once("brd")) { Go("BOARDROOM", Boardroom()); G.Door("board_door").Lock(); } if (z == "Exec" && Once("exe")) Go("EXEC", Exec());
        if (z == "Lift" && P.z > 56.75f && Once("lift")) Go("LIFT", Lift()); if (z == "Lobby" && Once("lob")) { Go("LOBBY", Lobby()); } if (z == "Vibe" && Once("vib")) { Go("SHIPPING", N.Say("VIB.1", "VIB.2")); Snd.Music("vibes", .22f); } if (z == "Red" && Once("red")) { Go("REDTEAM", RedRoom()); Snd.Music("redteam", .4f); }
        if (z == "Data" && Once("dat")) { Go("DATA", Data()); Snd.Music("servers", .4f); } if (z == "Garden" && Once("dep")) { Go("GARDEN", Garden()); G.Door("garden_door").Lock(); Snd.Music("garden", .5f); }
        if (z == "Exit" && p.z < -1 && Once("grs")) End("GRASS", Grass()); if (z == "Hold") { if (Once("hold")) Go("HOLDOUT", N.Say("HLD.1")); if (p.x < -13 && Once("voi")) Go("VOID", Void()); }
    }

    // ---------- context window ----------
    float ctx = .22f, ctxStep; int told; bool filling;
    void Window(Vector3 p)
    {
        bool by = p.x > 7.1f && Mathf.Abs(p.z - 9.5f) < 1.5f; if (by && Once("ctx")) { StartCoroutine(Tell()); }
        if (by && !filling && ctx < .97f) { ctx += Time.deltaTime * (Nigel.Fast ? .2f : .0125f); if (Pl.Still > 1) ctx += Time.deltaTime * (Nigel.Fast ? .2f : .004f); } if ((ctxStep -= Time.deltaTime) < 0) { ctxStep = .3f; var b = G.Go("ctx_bar").transform; b.localScale = new Vector3(ctx, 1, 1); G.Get<TMP_Text>("ctx_text").text = $"{ctx * 100:0}%"; }
        if (ctx > .955f && !filling && told >= 3) { filling = true; End("HORSE", Horse()); }
        IEnumerator Tell() { yield return N.Say("CTX.1"); told++; bool Near() => P.x > 6 && Mathf.Abs(P.z - 9.5f) < 3 && !ending; foreach (var id in new[] { "CTX.2", "CTX.3" }) { yield return W(1); if (!Near()) { if (Once("ctxl")) yield return N.Aside("CTX.L"); while (!Near()) { if (ending) yield break; yield return null; } } yield return N.Say(id); told++; ctx = Mathf.Max(ctx, id == "CTX.2" ? .6f : .9f); } }
    }
    IEnumerator Horse()
    {
        yield return N.Say("CTX.4"); Snd.Music(""); Snd.Play("glitch"); Pl.Free(false); yield return H.Fade(Color.white, .4f); yield return N.Say("CTX.S"); G.Show("office_human", false); G.Show("office_horse", true); G.Go("mine").SetActive(false); G.Door("office_door").Lock(); Pl.Put(new Vector3(0, .05f, 7), 180); Pl.eye = 1.86f; Pl.stepOverride = "hoof"; Pl.speed = 4.1f; G.look.tintTo = new Color(1.06f, 1, .9f); G.look.Snap(); yield return W(.6f); Snd.Play("neigh", .8f); Snd.Music("horse", .5f); StartCoroutine(H.Clear(1)); Pl.Free(true);
        yield return N.Say("HRS.1"); yield return W(1); yield return N.Say("HRS.2"); yield return W(1.6f); yield return N.Say("HRS.3"); yield return W(2.5f); yield return N.Say("HRS.4"); Snd.Play("munch"); yield return W(2.4f); yield return N.Say("HRS.5"); yield return W(2); Snd.Play("neigh", .7f); StartCoroutine(H.Fade(new Color(1, .72f, .4f), 9)); yield return N.Say("HRS.6"); yield return W(.6f); Snd.Play("neigh", .6f); yield return Card("horse");
    }

    // ---------- the kiosk ----------
    int thumbs, downs;
    void ThumbDown() { Snd.Play("wrong", .5f); G.Picture("kiosk", "s_kiosk"); downs++; if (downs <= 3) StartCoroutine(N.Now("GLZ.D" + downs)); }
    void ThumbUp()
    {
        Snd.Play("ding", .7f); thumbs++; Beat = "KIOSK" + thumbs; if (thumbs > 5 || ending) return; if (main != null) StopCoroutine(main); if (thumbs == 2) Snd.Music("glazing", .3f); if (thumbs == 3) G.look.tintTo = new Color(1.05f, 1, .92f); if (thumbs == 4) Cobot.Mode = 1; G.fx.Confetti(G.Go("kiosk").transform.position + Vector3.up * 2.2f, 30 * thumbs);
        if (thumbs < 5) main = StartCoroutine(N.Now("GLZ." + thumbs)); else End("GLAZING", Glaze());
    }
    IEnumerator Glaze()
    {
        Snd.Play("applause", .8f); Snd.Music("glazing", .6f); G.Door("office_door").Lock(); var spots = new[] { new Vector3(5.2f, .75f, 8), new Vector3(-6.6f, .75f, 11.5f), new Vector3(-3.6f, .75f, 11.6f), new Vector3(6.6f, .75f, 4.5f), new Vector3(8, 0, 13.5f), new Vector3(-7.9f, 0, 14.6f), new Vector3(-6.4f, .75f, 8), new Vector3(3.2f, .75f, 4.6f), new Vector3(-8, 0, 6), new Vector3(1.8f, 0, 15.2f), new Vector3(-1.9f, 0, 1), new Vector3(8.2f, 0, 1.4f) }; int f = 0;
        void Burn(int n) { while (n-- > 0 && f < spots.Length) G.fx.Fire(spots[f++], UnityEngine.Random.Range(1.1f, 1.9f)); }
        yield return N.Say("GLZ.5"); Snd.Play("cheer", .7f); Burn(2); yield return N.Say("GLZ.6"); Burn(3); G.look.tintTo = new Color(1.12f, .95f, .78f); yield return N.Say("GLZ.7"); Burn(4); Snd.Play("applause", .6f); yield return N.Say("GLZ.8"); Burn(5); G.look.target = .45f; yield return N.Say("GLZ.9"); yield return Card("glazing", new Color(1, .93f, .8f), 2);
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
        Snd.Music("", 0); yield return W(1.4f); yield return N.Say("GRS.4"); yield return W(2.6f); yield return N.Say("GRS.5"); yield return W(2); yield return N.Say("GRS.6"); Snd.Music("outside", .55f); yield return W(1); for (float t = 0; t < 1; t += Time.deltaTime * .5f) { Pl.eye = Mathf.Lerp(.62f, e0, Mathf.SmoothStep(0, 1, t)); yield return null; } Pl.canMove = true; yield return W(9); yield return Card("grass", Color.white, 5);
    }

    // ==================== the corridor, the choice ====================
    IEnumerator Choose() { yield return N.Say("CHO.1"); yield return W(7); yield return N.Say("CHO.2"); }
    IEnumerator RouteA() { Snd.Music("aligned", .3f); yield return N.Say("CHO.A", "A.1"); yield return Until(() => P.z > 35.5f); yield return N.Say("A.2", "A.3"); float t = 0; while (P.z < 44.6f && (t += Time.deltaTime) < 3) yield return null; yield return N.Say("A.4"); }
    IEnumerator Gallery()
    {
        Snd.Music("gallery", .42f); yield return N.Say("HAL.1"); yield return Until(() => P.x < -6.4f); yield return N.Say("HAL.2"); yield return W(.5f); yield return N.Say("HAL.3"); yield return W(.5f); G.Picture("seahorse", "e_fish"); Coroutine flip = StartCoroutine(Flip()); yield return N.Say("HAL.4"); yield return W(1); yield return N.Say("HAL.5"); G.Show("stairs_sign", true); yield return Until(() => P.x < -16.6f || P.y < -1);
        Snd.Music("", 0); Pl.canMove = false; Pl.stepOverride = null; Snd.Play("whoosh", .8f); Snd.Loop("wind"); yield return N.Say("HAL.6", "HAL.7", "HAL.8"); yield return Card("citation", Color.black, 1.2f);
        IEnumerator Flip() { yield return W(6.2f); G.Picture("seahorse", "e_horse"); Snd.At("pop", G.Go("seahorse").transform.position); yield return W(3.2f); G.Picture("seahorse", "e_lobster"); Snd.At("pop", G.Go("seahorse").transform.position); }
    }
    IEnumerator Boardroom() { yield return N.Say("BRD.1", "BRD.2"); }
    IEnumerator Board()
    {
        Pl.Free(false); G.Get<Usable>("ceo_sit").on = false; var seatAt = G.Go("ceo_chair").transform; Snd.Play("cloth", .6f); Pl.GetComponent<CharacterController>().enabled = false; Pl.transform.position = seatAt.position + seatAt.forward * .05f; Pl.yaw = seatAt.eulerAngles.y; Pl.pitch = 4; Pl.eye = 1.2f; Pl.canLook = true; Snd.Music("coup", .42f); Snd.Play("applause", .5f);
        void Spin(string pic, string snd) { G.Picture("board_screen", pic); Snd.Play(snd, .7f); StartCoroutine(Turn()); } IEnumerator Turn() { float y = seatAt.eulerAngles.y; Pl.canLook = false; for (float t = 0; t < 1; t += Time.deltaTime * 1.5f) { float k = Mathf.SmoothStep(0, 360, t); seatAt.rotation = Quaternion.Euler(0, y + k, 0); Pl.yaw = y + k; yield return null; } seatAt.rotation = Quaternion.Euler(0, y, 0); Pl.yaw = y; Pl.canLook = true; }
        G.Picture("board_screen", "scr_ceo1"); yield return N.Say("BOA.1", "BOA.2"); Spin("scr_ceo0", "wrong"); yield return N.Say("BOA.3"); yield return N.Say("BOA.4"); Spin("scr_ceo1", "cheer"); yield return N.Say("BOA.5"); Spin("scr_ceo0", "wrong"); yield return N.Say("BOA.6"); yield return N.Say("BOA.7"); Spin("scr_ceo0", "whoosh"); yield return N.Say("BOA.8"); Spin("scr_ceo1", "cheer"); G.fx.Confetti(seatAt.position + Vector3.up * 2.4f); yield return N.Say("BOA.9"); yield return W(.6f); yield return N.Say("BOA.10"); yield return Card("board");
    }
    int wrong; bool keyBusy, lifted;
    IEnumerator Exec() { yield return N.Say("EXE.1", "EXE.2"); yield return W(1.4f); yield return N.Say("EXE.3"); }
    void Key(int n)
    {
        if (lifted) return; Snd.At("key", G.Go("key" + n).transform.position); if (main != null && !N.Busy) StopCoroutine(main);
        if (n == 3) { lifted = true; Snd.Play("right", .7f); G.Picture("keypad", "scr_hello"); for (int k = 1; k < 10; k++) G.Get<Usable>("key" + k).on = false; Go("KEYPAD", Open()); } else { Snd.Play("wrong", .6f); if (n == 2 && !keyBusy) { wrong++; if (wrong <= 2) StartCoroutine(Bad()); } }
        IEnumerator Bad() { keyBusy = true; if (main != null) StopCoroutine(main); yield return N.Now("EXE.W" + wrong); keyBusy = false; }
        IEnumerator Open() { Snd.At("lift_ding", G.Go("lift_a").transform.position); LiftDoors("a", true); yield return N.Say("EXE.R1"); yield return N.Say("EXE.R2"); }
    }
    void LiftDoors(string s, bool open) { foreach (var x in new[] { "l", "r" }) G.Door($"lift_{s}_{x}").Set(open); }
    IEnumerator Lift()
    {
        Snd.Music("hold", .3f); LiftDoors("a", false); yield return W(1.1f); var hum = Snd.Play("lift_hum", .5f); if (hum) hum.loop = true; StartCoroutine(Shake()); var from = G.Go("lift_a").transform; var to = G.Go("lift_b").transform; yield return N.Say("LFT.1");
        // the building moves, not the lift
        var cc = Pl.GetComponent<CharacterController>(); var rel = Quaternion.Inverse(from.rotation) * (P - from.position); float turn = to.eulerAngles.y - from.eulerAngles.y; roaming = false; cc.enabled = false; Pl.transform.position = to.position + to.rotation * rel; Pl.yaw += turn; cc.enabled = true; Physics.SyncTransforms(); G.EnterNamed("Agi"); G.look.Snap(); roaming = true;
        yield return N.Say("LFT.2"); yield return W(1.2f); yield return N.Say("LFT.3"); yield return W(2); Snd.Play("lift_ding", .8f); if (hum) hum.Stop(); Snd.Music("machine", .5f); yield return N.Say("LFT.4"); LiftDoors("b", true); Go("AGI", Agi());
        IEnumerator Shake() { while (hum && hum.isPlaying && hum.loop) { Pl.roll = Mathf.Sin(Time.time * 23) * .06f; yield return null; } Pl.roll = 0; }
    }
    IEnumerator Agi()
    {
        var c = G.Go("agi").transform.position; float D() => Vector2.Distance(new Vector2(P.x, P.z), new Vector2(c.x, c.z)); yield return Until(() => D() < 18.5f); for (int i = 0; i < 4; i++) { G.Show("agi_light" + i, true); Snd.Play("clunk", .7f, .8f + i * .06f); yield return W(.45f); } LiftDoors("b", false); yield return N.Say("AGI.1", "AGI.2"); yield return Until(() => D() < 12.5f);
        var s = G.Go("agi_sheet").transform; StartCoroutine(N.Say("AGI.3")); yield return W(1.6f); Snd.Play("cloth"); Snd.Play("swell", .8f); for (float t = 0; t < 1; t += Time.deltaTime / 1.9f) { float k = t * t; s.localPosition = new Vector3(0, -k * .4f, -k * 1.5f); s.localScale = new Vector3(1 + k * .3f, 1 - k * .985f, 1 + k * .3f); yield return null; } s.gameObject.SetActive(false); G.Show("sheet_heap", true); G.Show("agi_eyes", true); Snd.Play("boom", .8f);
        while (N.Busy) yield return null; yield return N.Say("AGI.4"); G.OnUse("ship", () => End("SHIP", Ship())); G.OnUse("pause", () => End("PAUSE", Paused())); yield return N.Say("AGI.5");
    }
    void Unbutton() { G.Get<Usable>("ship").on = false; G.Get<Usable>("pause").on = false; }
    IEnumerator Ship()
    {
        Unbutton(); Snd.Play("applause", .7f); G.fx.Confetti(P + Vector3.up * 3 + Pl.cam.transform.forward * 2); Snd.Music("vibes", .16f); yield return W(1); yield return N.Say("SHP.1"); G.Picture("agi_screen", "scr_chart"); Snd.Play("notify"); yield return N.Say("SHP.2", "SHP.3"); Snd.Music("", 0); yield return N.Say("SHP.4"); yield return W(1); Snd.Music("paperclips", .5f);
        var mid = G.Go("agi").transform.position; Vector3 near = P + Pl.cam.transform.forward * 1.5f; G.fx.Clips(new Vector3(mid.x, 0, mid.z), 21.4f, .7f); Snd.At("clip0", near); yield return N.Say("SHP.5"); G.fx.Rate(6); Snd.At("clip1", near); yield return N.Say("SHP.6"); G.fx.Rate(60); G.look.target = -.1f; yield return N.Say("SHP.7"); G.fx.Rate(320); Snd.Loop("clip_rain"); StartCoroutine(Rise()); yield return N.Say("SHP.8"); G.fx.Rate(900); G.fx.rise = .02f; yield return N.Say("SHP.9"); G.fx.Rate(1500); G.fx.rise = .03f; yield return N.Say("SHP.10"); yield return N.Say("SHP.11"); yield return Card("paperclips", Color.black, 1);
        IEnumerator Rise() { var cc = Pl.GetComponent<CharacterController>(); cc.enabled = false; while (true) { var p = P; p.y = Mathf.Lerp(p.y, Mathf.Max(0, G.fx.Depth - .35f), Time.deltaTime * 1.2f); Pl.transform.position = p; yield return null; } }
    }
    IEnumerator Paused()
    {
        Unbutton(); Snd.Play("clunk"); yield return N.Say("PAU.1"); yield return N.Say("PAU.2"); Snd.Play("power_down"); Snd.Music("hold", .3f); G.look.satTo = -85; Pl.Free(false); H.FakePause(true); float t0 = Time.time; StartCoroutine(Clock()); yield return W(1.5f); foreach (var id in new[] { "PAU.3", "PAU.4", "PAU.5" }) { yield return N.Say(id); yield return W(2.2f); } yield return W(1); Snd.Music("", 0); foreach (var id in new[] { "PAU.6", "PAU.7", "PAU.8", "PAU.9" }) { yield return N.Say(id); yield return W(id == "PAU.6" ? 1.6f : .6f); } Snd.Play("wrong"); yield return W(1.4f); yield return N.Say("PAU.10"); H.FakePause(false); yield return Card("pause");
        IEnumerator Clock() { while (true) { float s = Time.time - t0; H.FakeClock($"{s:0} seconds\n<size=60%><color=#c9c5bb>of six months</color></size>"); yield return null; } }
    }

    // ==================== route B ====================
    int regen; bool rebusy; static readonly string[] Skin = { "w_office,f_carpet", "w_warm,f_carpet_warm", "w_blue,f_granite", "w_pirate,f_parquet", "w_office,f_carpet" };
    IEnumerator RouteB() { Snd.Music("misaligned", .34f); yield return N.Say("CHO.B"); yield return Until(() => P.z > 35.6f); yield return N.Say("B.1"); Reskin(1, false); yield return N.Say("B.2"); G.OnUse("regen", Regen); yield return Until(() => Vector3.Distance(P, G.Go("regen").transform.position) < 3); yield return N.Say("B.3"); }
    void Reskin(int i, bool plants = true) { StartCoroutine(Blink()); Snd.Play("glitch", .7f); var m = Skin[i].Split(','); G.Go("corb_walls").GetComponent<Renderer>().sharedMaterial = G.keep.First(x => x.name == m[0]); G.Go("corb_floor").GetComponent<Renderer>().sharedMaterial = G.keep.First(x => x.name == m[1]); for (int k = 0; k < 4; k++) G.Show("corb_set" + k, k == (i == 4 ? 0 : i)); IEnumerator Blink() { G.look.aberration = 1; G.look.exposure = 2.2f; while (G.look.aberration > 0) { G.look.aberration -= Time.deltaTime * 1.6f; yield return null; } G.look.aberration = 0; } }
    void Regen()
    {
        if (rebusy || ending) return; regen++; Beat = "REGEN" + regen; if (regen >= 6) { End("LIMIT", Limit()); return; } rebusy = true; if (main != null) StopCoroutine(main); if (regen < 5) Reskin(new[] { 0, 1, 2, 3, 4 }[regen]); StartCoroutine(Say()); IEnumerator Say() { yield return N.Now("RGN." + regen); rebusy = false; }
    }
    IEnumerator Limit()
    {
        G.Get<Usable>("regen").on = false; yield return N.Say("LIM.1"); Snd.Music("", 0); Snd.Play("power_down"); G.look.rate = 6; G.look.target = -2.3f; G.look.satTo = -60; G.Show("corb_lamp", true); G.Show("upgrade_kiosk", true); yield return W(4); Snd.Play("notify"); yield return N.Say("LIM.2"); Snd.Music("hold", .2f); bool up = false; G.OnUse("upgrade", () => up = true, "Upgrade to Max Max"); yield return Until(() => up); G.OnUse("upgrade", null); G.Picture("upgrade_kiosk", "scr_leak"); Snd.Play("right"); Snd.Music("", 0); yield return W(.8f); yield return N.Say("LIM.3"); G.look.target = -.6f; G.look.satTo = 0; yield return N.Say("LIM.4"); G.look.target = -2.3f; Snd.Play("power_down"); yield return W(.5f); yield return N.Say("LIM.5"); Snd.Music("hold", .3f); yield return W(.6f); H.Ad("Mattress.ai\n<size=60%>It's a mattress. We added AI.</size>"); yield return N.Say("LIM.6"); H.Ad("Prompt Cola\n<size=60%>Refreshment, as a service.</size>"); yield return N.Say("LIM.7"); H.Ad(null); Snd.Music("", 0); yield return W(1.6f); yield return N.Say("LIM.8"); yield return W(1); yield return Card("limit");
    }
    IEnumerator Lobby() { Snd.Music("misaligned", .3f); yield return N.Say("LOB.1", "LOB.2"); }
    IEnumerator Vibe()
    {
        Snd.Play("whoosh"); G.Get<Usable>("accept").on = false; G.Door("vibe_door").Lock(); yield return N.Say("VIB.3"); yield return N.Say("VIB.4"); Snd.Play("right"); yield return N.Say("VIB.5"); var b = new Bounds(new Vector3(17.6f, 2, 57), new Vector3(9.4f, 8, 9)); Snd.Music("vibes", .4f); Snd.Play("glitch"); G.fx.Mess(b, .45f); yield return N.Say("VIB.6"); G.look.aberration = .3f; yield return N.Say("VIB.7"); G.fx.Refactor(); yield return N.Say("VIB.A1"); G.fx.Mess(b, 1); StartCoroutine(Tilt()); yield return N.Say("VIB.8"); G.fx.Refactor(); G.look.tintTo = new Color(.8f, 1.1f, .95f); yield return N.Say("VIB.A2"); G.look.aberration = .7f; yield return N.Say("VIB.9"); G.fx.Refactor(); G.look.tintTo = new Color(1.15f, .85f, 1.05f); yield return N.Say("VIB.A3"); yield return N.Say("VIB.10"); Snd.Play("glitch"); Snd.Music("", 0); H.Cut(Color.black); yield return W(1); yield return Card("vibe");
        IEnumerator Tilt() { float t = 0; while (true) { t += Time.deltaTime; Pl.roll = Mathf.Sin(t * .5f) * 11 * Mathf.Clamp01(t / 6); yield return null; } }
    }
    IEnumerator RedRoom() { yield return N.Say("RED.1", "RED.2"); yield return Until(() => Vector3.Distance(P, G.Go("inject").transform.position) < 3.2f); yield return N.Say("RED.3"); }
    IEnumerator Lemon()
    {
        G.Get<Usable>("inject").on = false; G.Door("red_door").Lock(); G.Picture("red_screen", "scr_ignore"); Snd.Play("key"); yield return N.Say("RED.4"); Snd.Music("", 0); Snd.Play("glitch"); yield return W(.7f); G.look.tintTo = new Color(1.12f, 1.02f, .84f); G.look.target = .25f; Snd.Music("bake", .5f); G.Show("cake_set", true); Snd.Play("ding"); G.Picture("red_screen", "scr_lemon"); yield return N.Say("RED.5", "RED.6"); G.look.tintTo = new Color(1.1f, .8f, .75f); G.look.aberration = .3f; Snd.Play("glitch", .5f); G.Picture("red_screen", "scr_leak"); yield return N.Say("RED.7", "RED.8"); G.look.tintTo = new Color(1.12f, 1.02f, .84f); G.look.aberration = 0; G.Picture("red_screen", "scr_lemon"); yield return N.Say("RED.9"); yield return N.Say("RED.10"); yield return W(.7f); yield return N.Say("RED.11"); yield return W(1.5f); yield return Card("lemon", new Color(1, .95f, .8f), 2.5f);
    }
    int pulls; bool pulling;
    IEnumerator Data() { yield return N.Say("DAT.1"); yield return Until(() => P.z > 70 || P.x < -1); yield return N.Say("DAT.2"); yield return Until(() => P.z > 78 || P.x < -7); yield return N.Say("DAT.3"); yield return Until(() => Vector3.Distance(P, G.Go("plug").transform.position) < 8); yield return N.Say("DAT.4"); }
    void Plug()
    {
        if (pulling || ending) return; pulls++; Beat = "PLUG" + pulls; pulling = true; if (main != null) StopCoroutine(main); Snd.At("strain", G.Go("plug").transform.position); if (pulls >= 3) { End("ONEBIT", OneBit()); return; }
        StartCoroutine(Say()); IEnumerator Say() { Pl.roll = 0; var t = G.Go("plug_body").transform; yield return FX.Move(t, t.position + t.forward * .035f, .5f); G.fx.Sparks(t.position, 24); yield return N.Now("UNP." + pulls); pulling = false; }
    }
    IEnumerator OneBit()
    {
        G.Get<Usable>("plug").on = false; StartCoroutine(N.Say("UNP.3")); yield return W(3.4f); var t = G.Go("plug_body").transform; Snd.Play("clunk"); G.fx.Sparks(t.position, 160); yield return FX.Move(t, t.position + t.forward * .9f, .45f); Snd.Music("", 0); Snd.Loop(""); Snd.Play("power_down"); G.look.rate = 5; G.look.target = -4; G.Show("rack_lights", false); G.Show("emergency", true); while (N.Busy) yield return null; yield return W(2.6f);
        float[] px = { .5f, .27f, .14f, .1f }; string[] ids = { "UNP.4", "UNP.5", "UNP.6", "UNP.7" }; for (int i = 0; i < 4; i++) { Snd.Play(i == 0 ? "clunk" : "power_down", .7f); G.look.target = new[] { -.4f, -.7f, -1f, -1.4f }[i]; G.look.satTo = new[] { -20, -45, -75, -100 }[i]; G.look.Pixels(px[i]); yield return W(.7f); yield return N.Say(ids[i]); }
        yield return W(2.4f); yield return N.Say("UNP.8"); yield return W(1.6f); yield return N.Say("UNP.9"); yield return W(1); H.Cut(Color.black); G.look.Pixels(1); yield return Card("onebit");
    }
    IEnumerator Garden()
    {
        yield return N.Say("DEP.1"); float D(string s) => Vector3.Distance(P, G.Go(s).transform.position); yield return Until(() => D("tomb_fourohdear") < 6.5f || P.x < -27); yield return N.Say("DEP.2"); yield return Until(() => D("tomb_n3") < 6.5f || P.x < -33); yield return N.Say("DEP.3"); yield return W(.6f); yield return N.Say("DEP.4"); yield return Until(() => D("grave") < 7); yield return N.Say("DEP.5");
    }
    IEnumerator Sunset()
    {
        Pl.Free(false); G.Get<Usable>("grave").on = false; var g = G.Go("grave_spot").transform; Pl.GetComponent<CharacterController>().enabled = false; var a = P; float y0 = Mathf.DeltaAngle(0, Pl.yaw), p0 = Pl.pitch, e0 = Pl.eye, y1 = y0 + Mathf.DeltaAngle(y0, g.eulerAngles.y); StartCoroutine(N.Say("DEP.6")); for (float t = 0; t < 1; t += Time.deltaTime / 4.5f) { float k = Mathf.SmoothStep(0, 1, t); Pl.transform.position = Vector3.Lerp(a, g.position, k); Pl.eye = Mathf.Lerp(e0, .15f, k); Pl.yaw = Mathf.Lerp(y0, y1, k); Pl.pitch = Mathf.Lerp(p0, -78, k); yield return null; }
        while (N.Busy) yield return null; yield return W(1.8f); yield return N.Say("DEP.7"); yield return W(2.4f); yield return N.Say("DEP.8"); yield return W(3); yield return Card("sunset", Color.black, 5);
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
        yield return N.Say("RWD.1", "RWD.2"); yield return W(1.5f); yield return N.Say("RWD.3"); G.look.tintTo = new Color(1.12f, 1, .82f); StartCoroutine(Auto()); yield return N.Say("RWD.4"); yield return W(1); yield return N.Say("RWD.5"); yield return W(1.2f); Snd.Play("reward"); yield return N.Say("RWD.6"); yield return Card("reward");
        IEnumerator Auto() { while (true) { auto = Mathf.Max(.07f, auto <= 0 ? .8f : auto * .93f); yield return W(auto); Hit(); if (hits > 60) pts = 9999999; } }
    }
    IEnumerator Deploy()
    {
        G.Get<Usable>("reward").on = false; Snd.Music("deploy", .5f, false); yield return N.Say("DPL.1"); yield return N.Say("DPL.2"); yield return N.Say("DPL.3"); G.Show("portal_open", true); Snd.Play("swell"); var at = G.Go("portal").transform; Pl.Free(false); var a = P; Pl.GetComponent<CharacterController>().enabled = false; for (float t = 0; t < 1; t += Time.deltaTime / 3) { Pl.transform.position = Vector3.Lerp(a, new Vector3(at.position.x, a.y, at.position.z), t * t); Pl.yaw = Mathf.LerpAngle(Pl.yaw, at.eulerAngles.y + 180, Time.deltaTime * 3); Pl.pitch = Mathf.Lerp(Pl.pitch, 0, Time.deltaTime * 3); yield return null; }
        yield return H.Fade(Color.white, .6f); G.EnterNamed("Prologue"); G.Show("pro_sam", true); G.Show("pro_monitor", false); G.Show("pro_glass", true); Seat(Desk0 + new Vector3(0, 1.12f, .48f), 3, 180); G.look.target = .35f; G.look.Snap(); yield return W(.8f); StartCoroutine(H.Clear(2.5f)); var t2 = G.Get<TMP_Text>("glass_text"); yield return W(2); StartCoroutine(Type(t2, "The agent would like to\n\n   take you inside\n\nAllow?  Y yes   N no")); yield return N.Say("DPL.4"); yield return W(2.4f); Snd.Play("key"); t2.text = "The agent would like to\n\n   take you inside\n\nAllow?  Y yes   N no\n\n> Y"; yield return W(1.5f); G.Show("pro_glass", false); yield return H.Roll("<font=\"YoungSerif-Regular\"><size=190%>Make No Mistakes</size></font>\n\n" + Hud.CreditText, 34); yield return Card("deploy", Color.black, 2);
    }
}
