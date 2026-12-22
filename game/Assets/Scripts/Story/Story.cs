using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
/// What happens. Each part of the building has a beat; walking into it starts the beat, and walking off abandons it.
/// This file has the way in: the title, the prologue, the office and the triggers. One.cs has the first fourteen endings, Lift.cs the service lift and
/// everything small, and Two, Three, Four, Base and Roof.cs one floor each.
public partial class Story : MonoBehaviour
{
    Game G; Nigel N; Player Pl; Hud H; Coroutine main; public bool roaming; bool ending; readonly HashSet<string> done = new();
    public string Beat { get; private set; } = "";
    Vector3 P => Pl.transform.position;
    bool Once(string k) => done.Add(k);
    static WaitForSeconds W(float s) => new(Nigel.Fast ? s * .12f : s);
    static WaitUntil Until(Func<bool> f) => new(f);
    IEnumerator Start()
    {
        G = Game.I; N = G.nigel; Pl = G.player; H = Hud.I; H.Cut(Color.black); Wire(); if (!Game.Again) { var w = G.Warm(); while (w.MoveNext()) yield return w.Current; }
        if (Game.Again) { Game.Again = false; StartCoroutine(Office()); } else if (Autopilot.On) StartCoroutine(Autopilot.Prologue ? Prologue() : Office()); else StartCoroutine(TitleScreen());
    }
    void Go(string name, IEnumerator e, float patience = 5.6f) { if (ending) return; Beat = name; if (main != null) StopCoroutine(main); N.Ease(patience); main = StartCoroutine(e); }
    /// Whatever he was in the middle of saying can stop, but never an ending: nobody would be left to finish it.
    void Drop() { if (!ending && main != null) StopCoroutine(main); }
    void End(string name, IEnumerator e) { if (ending) return; Go(name, e, 1.2f); ending = true; }
    IEnumerator Card(string id, Color? c = null, float fade = 1.5f) { Pl.Free(false); yield return H.Fade(c ?? Color.black, fade); yield return H.EndCard(id); Autopilot.Ended(id); Endings.Runs++; if (!Nigel.Fast) yield return Snd.Leave(.7f); Snd.Music(""); if (Autopilot.On && Autopilot.Stay) yield break; Game.Restart(true); }
    void Remark(string id) { if (!ending && Once(id)) StartCoroutine(N.Aside(id)); }
    /// Something he hasn't said before. When he has said them all he picks any but the first, which is always the long one.
    static string Fresh(params string[] ids) { foreach (var id in ids) if (!Endings.Met(id)) { Endings.Meet(id); return id; } return ids[1 + Endings.Runs % (ids.Length - 1)]; }
    static bool First(string id) { bool f = !Endings.Met(id); Endings.Meet(id); return f; }
    TMP_Text T(string id) => G.Get<TMP_Text>(id);
    bool In(string z) => G.Here && G.Here.name == z;
    float D(string id) => Vector3.Distance(P, G.Go(id).transform.position);
    /// Wait until one of these is used, and say which.
    string pick; IEnumerator Pick(params string[] ids) { pick = null; foreach (var id in ids) G.OnUse(id, () => pick ??= id); while (pick == null) yield return null; foreach (var id in ids) G.OnUse(id, null); }
    /// Let the line finish first.
    IEnumerator Quiet() { while (N.Busy) yield return null; }
    /// Something that happens smoothly over a few seconds.
    static IEnumerator Over(float secs, Action<float> f) { for (float t = 0; t < 1; t += Time.deltaTime / secs) { f(Mathf.SmoothStep(0, 1, t)); yield return null; } f(1); }
    /// Sit on something, and stay there until he's let go.
    IEnumerator Sit(Vector3 at, float yaw, float eyes = 1.17f)
    {
        var cc = Pl.GetComponent<CharacterController>(); Pl.Free(false); cc.enabled = false; Snd.Play("cloth", .5f); var a = P; float y0 = Pl.yaw, e0 = Pl.eye, y1 = y0 + Mathf.DeltaAngle(y0, yaw), p0 = Pl.pitch; at.y = a.y; yield return Over(.8f, k => { Pl.transform.position = Vector3.Lerp(a, at, k); Pl.yaw = Mathf.Lerp(y0, y1, k); Pl.pitch = Mathf.Lerp(p0, 4, k); Pl.eye = Mathf.Lerp(e0, eyes, k); }); Pl.canLook = true;
    }
    IEnumerator Stand(Vector3 to) { var cc = Pl.GetComponent<CharacterController>(); var a = P; to.y = a.y; float e0 = Pl.eye; Snd.Play("cloth", .4f); yield return Over(.7f, k => { Pl.transform.position = Vector3.Lerp(a, to, k); Pl.eye = Mathf.Lerp(e0, 1.64f, k); }); cc.enabled = true; Physics.SyncTransforms(); Pl.Free(true); }
    void Lens(float fov) { Pl.wide = false; Pl.cam.fieldOfView = fov; }

    // ==================== the real desk ====================
    static readonly Vector3 Desk0 = new(0, 0, -200); Transform cam; bool seat; float seatT; Vector3 seatP; Vector2 seatR;
    void Seat(Vector3 p, float pitch, float yaw) { seat = true; Pl.enabled = false; seatP = p; seatR = new Vector2(pitch, yaw); cam = Pl.cam.transform; cam.SetPositionAndRotation(p, Quaternion.Euler(pitch, yaw, 0)); }
    void LateUpdate() { if (!seat) return; float t = Time.time; cam.SetPositionAndRotation(Vector3.Lerp(cam.position, seatP + new Vector3(Mathf.Sin(t * .5f) * .004f, Mathf.Sin(t * .9f) * .003f, 0), Time.deltaTime * 1.6f), Quaternion.Slerp(cam.rotation, Quaternion.Euler(seatR.x + Mathf.Sin(t * .37f) * .25f, seatR.y + Mathf.Sin(t * .29f) * .4f, Pl.roll), Time.deltaTime * 1.6f)); }
    IEnumerator TitleScreen()
    {
        G.EnterNamed("Prologue"); G.look.target = .4f; G.Show("pro_sam", true); T("terminal").text = Term("npm install", ""); Lens(52);
        var last = Autopilot.TitleOf ?? Endings.Last; if (!string.IsNullOrEmpty(last) && last != "none") { if (last == "onebit") { G.look.satTo = -100; G.look.Pixels(.34f); } else if (G.Has("t_" + last)) G.Show("t_" + last, true); G.Show("pro_body", last is not ("sunset" or "horse" or "grass" or "paperclips")); G.Show("pro_chair", last is not ("board" or "vibe" or "sunset" or "horse")); }
        G.look.Snap(); Seat(Desk0 + new Vector3(1.74f, 1.16f, -.2f), 0, -108); seatP = Desk0 + new Vector3(1.7f, 1.12f, -.23f); H.Title(); Snd.Music("title", .6f); yield return H.Clear(2.4f); while (true) { var m = UnityEngine.InputSystem.Mouse.current; if (m != null && !H.touch) { var q = m.position.ReadValue() / new Vector2(Screen.width, Screen.height) - Vector2.one * .5f; seatR = new Vector2(0 - Mathf.Clamp(q.y, -.5f, .5f) * 2.4f, -108 + Mathf.Clamp(q.x, -.5f, .5f) * 4); } yield return null; }
    }
    public void Begin(bool prologue) { StopAllCoroutines(); StartCoroutine(Go2(prologue)); }
    IEnumerator Go2(bool p) { yield return H.Fade(Color.black, .8f); Pl.wide = true; G.look.satTo = 0; G.look.target = 0; G.look.Pixels(1); G.look.Snap(); foreach (var e in Endings.All) if (G.Has("t_" + e.id)) G.Show("t_" + e.id, false); G.Show("pro_body", true); G.Show("pro_chair", true); StartCoroutine(p ? Prologue() : Office()); }

    static readonly (string cmd, string note)[] Asks = {
        ("npm install", ""), ("npm install", "again, but with feeling"), ("edit 1 file", ""), ("edit 412 files", ""), ("rm -rf tests/", "the tests were failing. now they aren't."), ("connect to production database", "just to look"),
        ("tell you \"You're absolutely right!\"", "you haven't said anything yet"), ("git push --force", "it's what the branch would have wanted"), ("are you still reading these?", "") };
    static readonly (string, string)[] More = { ("think about it", "for 11 minutes"), ("npm install", "habit"), ("ask permission to ask permission", ""), ("summarise the summary", ""), ("create FINAL_v2_final_ACTUAL.md", "") };
    static string Term(string cmd, string note, string tail = "") => $"<color=#8d99a6>agent  /home/sam/work  02:47</color>\n\n<color=#ffb74d>The agent would like to</color>\n\n   {cmd}\n{(note == "" ? "" : $"   <color=#8d99a6>{note}</color>\n")}\nAllow?  <color=#7fe0a8>Y</color> yes   <color=#8d99a6>N</color> no\n{tail}";
    IEnumerator Type(TMP_Text t, string s) { t.text = s; t.ForceMeshUpdate(); int n = t.textInfo.characterCount; for (float i = 34; i < n; i += Time.deltaTime * (Nigel.Fast ? 900 : 90)) { t.maxVisibleCharacters = (int)i; yield return null; } t.maxVisibleCharacters = 99999; }
    IEnumerator Prologue()
    {
        G.EnterNamed("Prologue"); G.Show("pro_sam", false); Pl.Free(false); H.Playing = true; H.Lock(true); Lens(70); Seat(Desk0 + new Vector3(0, 1.2f, -.36f), 9, 0); seatP = Desk0 + new Vector3(0, 1.18f, -.22f); G.look.target = 0; G.look.Snap(); Snd.Music("title", .4f); var t = G.Get<TMP_Text>("terminal"); t.text = "";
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
        yield return H.Fade(Color.white, .35f); Pl.wide = true; Pl.enabled = true; G.look.rate = 1.5f; G.look.aberration = 0; yield return Office(true);
    }

    // ==================== the office ====================
    IEnumerator Office(bool dived = false)
    {
        seat = false; Pl.enabled = true; Pl.wide = true; H.Close(); H.Playing = true; H.Lock(true); Pl.Put(new Vector3(-3.4f, .05f, 3.35f), 0); Pl.pitch = 12; Pl.seated = true; Pl.roll = 0; G.EnterNamed("Office"); roaming = true; G.look.target = 0; G.look.Snap(); Snd.Music("office", .34f); Pl.canLook = true; Previews();
        StartCoroutine(H.Clear(dived ? 1.4f : 1.1f)); StartCoroutine(Idle()); StartCoroutine(Chatter()); Beat = "OFFICE"; int run = Endings.Runs + 1; main = StartCoroutine(Tell()); yield return W(dived ? .9f : .4f); Pl.canMove = true; if (run == 1) { yield return W(5); H.Tip("Walk", () => Pl.Moved, "W A S D", "L-stick"); }
        IEnumerator Tell()
        {
            int n = Endings.Count; if (run == 1) { yield return W(1); var d = G.Door("office_door"); d.auto = false; bool keen = false; StartCoroutine(Keen()); IEnumerator Keen() { while (!d.auto && !ending) { if (P.z > 13.4f && Mathf.Abs(P.x) < 1.6f) keen = true; yield return null; } }
                for (int i = 1; i < 6; i++) { if (i == 4) { d.auto = true; if (keen) continue; } yield return N.Say("OFF." + i); if (keen && i < 3 && Once("off_w")) yield return N.Say("OFF.W"); } }
            else
            {   // good morning, a word about last time, and whatever is new
                yield return W(.7f); yield return N.Say("RUN." + (run <= 20 ? run : 2 + (run - 2) % 19)); if (Endings.Last != "") yield return N.Say(Endings.Get(Endings.Last).after); if (n == Endings.All.Length && First("END.ALL")) yield return N.Say("END.ALL");
                var u = Endings.Releases.FirstOrDefault(r => r.at <= n && r.at > Endings.Said); if (u != null) { Endings.Said = u.at; yield return N.Say(u.line); Teach(u.id); } else if (run < 5) yield return N.Say("RUN.GO");
            }
            told2 = true; yield return Attend();
        }
    }
    void Teach(string id)
    {
        int j = jumps; bool lit = Pl.TorchOn; if (id == "jump") H.Tip("Jump", () => jumps > j, "Space", "A"); if (id == "double") H.Tip("Jump again, in the air", () => jumps > j + 2, "Space", "A"); if (id == "crouch") H.Tip("Crouch", () => Pl.Crouched, "C", "B"); if (id == "torch") H.Tip("Torch", () => Pl.TorchOn != lit, "T", "Y"); if (id == "ghost") H.Tip("Walk through walls", () => Pl.Ghost, "V", "D-pad");
    }
    bool told2, sitting;
    /// Nothing is asked for, and nothing happens. It takes about two and a half minutes.
    IEnumerator Attend()
    {
        for (float t = Nigel.Fast ? 2 : 24; t > 0; t -= Time.deltaTime) { if (Pl.Moved || ending) yield break; if (H.Blocking) t += Time.deltaTime; yield return null; }
        sitting = true; Beat = "ATTENTION"; float[] gap = { 5, 5, 6, 11, 5, 6, 7, 8, 6, 7, 6, 4, 6 }; for (int i = 1; i <= 13; i++)
        {
            if (i == 6) Snd.Music("robin", .34f); if (i == 9) { G.look.tintTo = new Color(1.1f, 1, .86f); G.look.rate = .1f; G.look.target = .3f; } if (i == 13) { End("ATTENTION", Last()); yield break; }
            StartCoroutine(N.Say("ATT." + i)); yield return null; while (N.Busy) { if (Pl.Moved) { N.Hush(); sitting = false; G.look.tintTo = Color.white; G.look.rate = 1.5f; G.look.target = 0; Snd.Music("office", .34f); yield break; } yield return null; }
            for (float t = 0; t < gap[i - 1] * (Nigel.Fast ? .12f : 1); t += Time.deltaTime) { if (Pl.Moved) { sitting = false; G.look.tintTo = Color.white; G.look.rate = 1.5f; G.look.target = 0; Snd.Music("office", .34f); yield break; } yield return null; }
        }
        IEnumerator Last() { Pl.canMove = false; yield return N.Say("ATT.13"); yield return W(7); yield return Card("attention", new Color(1, .95f, .86f), 6); }
    }
    IEnumerator Idle() { foreach (var id in Enumerable.Range(1, 7).Select(i => "IDL." + i).OrderBy(i => Endings.Met(i)).ToArray()) { while (Pl.Still < 26 || N.Busy || ending || H.Blocking || !Pl.Moved) yield return null; Endings.Meet(id); if (Autopilot.On) yield break; yield return N.Aside(id); yield return W(25); } }
    IEnumerator Chatter()
    {   // the arms talk to themselves
        var ids = Enumerable.Range(1, 12).OrderBy(_ => UnityEngine.Random.value).ToList(); int i = 0;
        while (true) { yield return new WaitForSeconds(UnityEngine.Random.Range(7f, 13f)); if (G.Here == null || G.Here.name != "Office" || N.Busy || ending || sitting || Nigel.Fast) continue; var arms = FindObjectsByType<Cobot>(FindObjectsInactive.Exclude); var c = arms.OrderBy(a => Vector3.Distance(a.transform.position, P)).Skip(UnityEngine.Random.Range(0, 5)).FirstOrDefault(); if (c && Vector3.Distance(c.transform.position, P) < 7) Snd.Say("AGT." + ids[i++ % 12], c.transform.position, .55f); }
    }

    void Wire()
    {
        Lifts(); Ducks(); Notes(); Floor2(); Floor3(); Floor4(); Floor0();
        // office oddments
        G.OnUse("coffee", () => { if (Once("cof")) StartCoroutine(N.Aside("COF.1")); else { Remark("COF.2"); G.Picture("coffee", "scr_brew"); } }); G.OnUse("whiteboard", () => Remark("WHT.1")); G.OnUse("rec", Improve); G.OnUse("printer", () => { Snd.At("strain", G.Go("printer").transform.position, .4f); Remark("PRN.1"); }); G.OnUse("dashbin", () => Remark("BIN.1")); G.OnUse("cooler", () => Remark("WAT.1")); G.OnUse("mychair", () => Remark("CHR.1"));
        G.OnUse("thumb_up", ThumbUp); G.OnUse("thumb_down", ThumbDown); G.OnUse("fire_use", Captcha); G.OnUse("vault_use", () => { if (Endings.HoldOutOpen) { G.Door("vault").Set(true); G.Get<Usable>("vault_use").on = false; } else { Snd.At("clunk", G.Go("vault").transform.position); if (!N.Busy || Once("hl")) StartCoroutine(N.Now("HLD.L")); } }); G.OnUse("watch", () => End("ANYPERCENT", Any())); G.OnUse("case", () => End("OPENWEIGHTS", Weights())); G.Show("desk_watch", Endings.Unlocked("watch")); G.Show("desk_case", Endings.Unlocked("case")); G.Show("lift_note", !Endings.Unlocked("lift"));
        // the route
        G.OnUse("ceo_sit", () => End("BOARD", Board())); G.OnUse("key2", () => Key(2)); G.OnUse("key3", () => Key(3)); foreach (var k in new[] { 1, 4, 5, 6, 7, 8, 9 }) G.OnUse("key" + k, () => Key(k)); G.OnUse("regen", Regen); G.OnUse("upgrade", null); G.OnUse("accept", () => End("VIBE", Vibe())); G.OnUse("inject", () => End("LEMON", Lemon())); G.OnUse("plug", Plug); G.OnUse("grave", () => End("SUNSET", Sunset()));
        G.OnUse("ship", null); G.OnUse("pause", null); for (int i = 1; i < 4; i++) G.OnUse("agi_q" + i, null); G.OnUse("board_sign", null); G.OnUse("grass_touch", null); G.OnUse("reward", null); G.OnUse("portal", null); G.OnUse("hay_eat", () => { Snd.Play("munch"); if (!N.Busy) StartCoroutine(N.Say("HRS.H")); });
        if (Endings.HoldOutOpen) { G.Get<Usable>("vault_use").prompt = "Open the hold-out set"; G.Show("vault_glow", true); }
    }

    // ==================== following Sam about ====================
    void Update()
    {
        if (!roaming || ending || G.Here == null) return; var p = P; string z = G.Here.name;
        if (z is "Office" or "Vent") Vent(p); if (z == "Office") { if (Pl.Moved) Window(p); if (p.z < 2.4f && p.x > 4.4f && Once("cap1")) StartCoroutine(N.Aside(Fresh("CAP.1", "CAP.7"))); }
        if (z == "Cor1" && Once("cor")) Go("COR", N.Say(Fresh("COR.1", "COR.2", "COR.3", "COR.4", "COR.5", "COR.6")));
        if (z == "Choice" && Once("cho")) { Go("CHOICE", Choose()); G.Door("office_door").Lock(); }
        if (z == "CorA" && Once("a")) { Go("A", RouteA()); G.Door("door_a").Lock(); G.Door("door_b").Lock(); }
        if (z == "CorB" && Once("b")) { Go("B", RouteB()); G.Door("door_a").Lock(); G.Door("door_b").Lock(); }
        if (z == "Gallery" && Once("hal")) End("GALLERY", Gallery()); if (z == "Board" && Once("brd")) { Go("BOARDROOM", Boardroom()); G.Door("board_door").Lock(); } if (z == "Exec" && Once("exe")) Go("EXEC", Exec());
        if (z == "Lift" && P.z > 56.75f && Once("lift")) Go("LIFT", Lift()); if (z == "Lobby" && Once("lob")) { Go("LOBBY", Lobby()); } if (z == "Vibe" && Once("vib")) { Go("SHIPPING", First("VIB.1") ? N.Say("VIB.1", "VIB.2") : N.Say("VIB.15", "VIB.2")); Snd.Music("vibes", .22f); } if (z == "Red" && Once("red")) { Go("REDTEAM", RedRoom()); Snd.Music("redteam", .4f); }
        if (z == "Data" && Once("dat")) { Go("DATA", Data()); Snd.Music("servers", .4f); } if (z == "Garden" && Once("dep")) { Go("GARDEN", Garden()); G.Door("garden_door").Lock(); Snd.Music("garden", .38f); }
        if (z == "Exit" && p.z < -1 && Once("grs")) End("GRASS", Grass()); if (z == "Hold") { if (Once("hold")) Go("HOLDOUT", N.Say("HLD.1"));  if (p.x < -13 && !N.Busy && Once("voi")) Go("VOID", Void()); }
        Upstairs(z, p);
    }

}
