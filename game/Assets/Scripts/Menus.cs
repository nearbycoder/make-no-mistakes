using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Ui;
/// The title, the pause menu, the settings, the evaluation report and the card at the end of a run.
public partial class Hud
{
    Action back, onTab, offTab; CanvasGroup pageG; float settle; public bool Settled => settle < Time.unscaledTime;
    static bool CanQuit => !Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer;
    static void Set(string k, float v) => PlayerPrefs.SetFloat(k, v); static void Set(string k, bool v) => PlayerPrefs.SetInt(k, v ? 1 : 0); static bool Is(string k, bool d) => PlayerPrefs.GetInt(k, d ? 1 : 0) > 0;
    static void LoadPrefs()
    {
        subsOn = Is("subs", true); subSize = PlayerPrefs.GetInt("subSize", 1); subDark = PlayerPrefs.GetFloat("subDark", .7f); Player.Sens = PlayerPrefs.GetFloat("sens", 1); Player.Invert = Is("inv", false); Player.Bob = Is("bob", true); Player.Fov = PlayerPrefs.GetFloat("fov", 70); Look.Calm = Is("calm", false); AudioListener.volume = PlayerPrefs.GetFloat("vol", 1); Snd.VoiceV = PlayerPrefs.GetFloat("volVoice", 1); Snd.MusicV = PlayerPrefs.GetFloat("volMusic", 1); Snd.FxV = PlayerPrefs.GetFloat("volFx", 1); Look.Bright = PlayerPrefs.GetFloat("bright", 0); Look.Smooth = Is("smooth", true); dotOn = Is("dot", true); Player.Hold0 = Is("holdRun", true);
        if (CanQuit) { QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("q", 1)); QualitySettings.vSyncCount = Is("vsync", true) ? 1 : 0; }
    }

    // ---------- pages ----------
    RectTransform Page(string n, float dark = .55f, Action leave = null, bool blur = true)
    {
        bool had = page != null && pageName != "title"; if (page) Destroy(page.gameObject); pageName = n; back = leave; onTab = offTab = null; hints = null; hintBar = null; resets.Clear(); again = null; rows = 0; Game.I.look.Blur(blur); page = Fill(root, n); pageG = page.gameObject.AddComponent<CanvasGroup>(); if (dark > 0) { var s = Fill(page, "shade"); Bleed(s); Pic(s, new Color(Night.r, Night.g, Night.b, dark), null, true); var v = Fill(page, "side"); Bleed(v); v.anchorMax = new Vector2(.62f, 1); Pic(v, new Color(.01f, .012f, .016f, .8f), Ramp); }
        var body = page; var g = pageG; settle = Time.unscaledTime + .3f; Ease(had ? .16f : .32f, k => { if (g) g.alpha = k; }); Lock(false); if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null); if (leave != null) BackButton(); return page;
    }
    public void Close() { if (page) Destroy(page.gameObject); page = null; pageName = null; back = null; hints = null; hintBar = null; Game.I.look.Blur(false); }
    /// A way out that is always on the screen, whatever is in your hand.
    void BackButton()
    {
        bool th = pad == Pad.Touch; var r = Box(page, "back", Vector2.one, Vector2.one, Vector2.one, new Vector2(th ? -40 : -134, th ? -36 : -112), new Vector2(200, th ? 100 : 62)); var bg = Pic(r, new Color(1, 1, 1, .09f), Round); bg.pixelsPerUnitMultiplier = 1.6f; Pic(Fill(r, "edge"), Line, Edge).pixelsPerUnitMultiplier = 1.6f; float x = 20; if (!th) x += Key(r, pad == Pad.Gamepad ? "B" : "Esc", x, 0, 36) + 14; var t = Txt(Fill(r, "t"), pageName == "pause" ? "Resume" : "Back", Bold, th ? 36 : 27, Ink, th ? TextAlignmentOptions.Center : TextAlignmentOptions.Left, false); if (!th) { float bw = t.preferredWidth; t.margin = new Vector4(x, 0, 0, 0); r.sizeDelta = new Vector2(x + bw + 24, 62); }
        var it = Item.Put(Fill(r, "hit"), () => back?.Invoke(), k => { bg.color = Color.Lerp(new Color(1, 1, 1, .09f), new Color(1, .71f, .3f, .3f), k); t.color = Color.Lerp(Ink, Amber, k); }); it.navigation = new Navigation { mode = Navigation.Mode.None };
    }
    public void Leave1() => back?.Invoke();
    /// Says what can be pressed and where, for tests that press it with a real mouse: name, middle (0 to 1 across and down), and what is wrong with it.
    public void Where()
    {
        Canvas.ForceUpdateCanvases(); var o = new System.Text.StringBuilder($"WHERE {pageName ?? "none"} {pad} lock={Cursor.lockState} t={Time.timeScale}"); var c = new Vector3[4]; var hits = new List<RaycastResult>(); if (page) foreach (var i in page.GetComponentsInChildren<Item>())
        {
            ((RectTransform)i.transform).GetWorldCorners(c); Vector2 a = c[0], b = c[2], m = (a + b) / 2; hits.Clear(); EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = m }, hits); var top = hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Item>() : null;
            o.Append($"|{(i.name == "hit" || i.name == "arrow" ? i.transform.parent.name + "." + i.name : i.name)};{m.x / Screen.width:0.0000};{1 - m.y / Screen.height:0.0000};{(a.x < -1 || a.y < -1 || b.x > Screen.width + 1 || b.y > Screen.height + 1 ? "OFF" : top == i || top && top.transform.IsChildOf(i.transform) ? "ok" : "COVERED")}");
        }
        if (page) foreach (var t in page.GetComponentsInChildren<TMP_Text>()) { if (t.text == "" || t.alpha == 0) continue; t.ForceMeshUpdate(); var tb = t.textBounds; if (tb.size.x > 9999) continue; Vector2 a = t.transform.TransformPoint(tb.min), b = t.transform.TransformPoint(tb.max); if (t.isTextOverflowing || a.x < -1 || a.y < -1 || b.x > Screen.width + 1 || b.y > Screen.height + 1) o.Append($"|TEXT {t.name} {(t.isTextOverflowing ? "overflow" : "off screen")} '{(t.text.Length > 40 ? t.text[..40] : t.text).Replace("\n", " ")}'"); }
        Debug.Log(o.ToString());
    }
    readonly List<Action> resets = new(); Action again;
    float Th(float mouse, float thumb) => touch ? thumb : mouse;   // fingers are bigger than arrows
    public void First() { if (!page) return; var b = page.GetComponentsInChildren<Item>().FirstOrDefault(i => i.interactable && i.navigation.mode != Navigation.Mode.None); if (b) EventSystem.current.SetSelectedGameObject(b.gameObject); }
    /// Slide something in from the left, a little after the thing before it.
    void Enter(RectTransform r, int i) { var g = r.gameObject.AddComponent<CanvasGroup>(); var p = r.anchoredPosition; Ease(.38f, k => { if (!r) return; g.alpha = k; r.anchoredPosition = p - new Vector2((1 - k) * 26, 0); }, .03f * i); }
    int rows; float y0;
    /// One line of a menu: a bar that grows, and words that move over to make room for it.
    Item Row(Transform p, string s, Action a, float x, float w = 620, float size = 42, float h = 68, string aside = null)
    {
        var r = At(p, s, x, y0, w, h); y0 += h; var bar = Pic(Box(r, "bar", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 0), new Vector2(6, 0)), Amber, Round); bar.pixelsPerUnitMultiplier = 8; var g = Pic(Fill(r, "glow"), Ui.Clear, Ramp); var t = Txt(Fill(r, "t"), s, Sans, size, Ink, TextAlignmentOptions.Left, false); var n = aside == null ? null : Txt(Box(r, "aside", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(t.preferredWidth + 56, -1), new Vector2(600, h)), aside, Sans, Mathf.Max(24, size * .66f), Ink, TextAlignmentOptions.Left, false); if (n) n.alpha = 0; Enter(r, rows++);
        Item it = null; it = Item.Put(r, a, k => { bar.rectTransform.sizeDelta = new Vector2(6, h * .56f * k); g.color = new Color(Amber.r, Amber.g, Amber.b, .1f * k); t.margin = new Vector4(24 * k, 0, 0, 0); t.color = it && !it.interactable ? Faint : Color.Lerp(Ink, Amber, k); if (n) n.alpha = k * .7f; }); return it;
    }
    void Head(string s, string over = null) { rows = 0; if (over != null) Txt(At(page, "over", 134, 92, 900, 36), over, Bold, 26, Amber); Txt(At(page, "head", 130, over != null ? 122 : 100, 1500, 130), s, Serif, 92, Ink); }
    /// What the keys do, along the bottom.
    RectTransform hintBar; (string key, string pad, string word)[] hints; void HintBar(params (string, string, string)[] h) { hints = h; hintBar = null; Hints(); }
    void Hints() { if (hintBar) Destroy(hintBar.gameObject); if (!page || hints == null || pad == Pad.Touch || pageName == "fake") return; hintBar = Box(page, "hints", Vector2.zero, Vector2.right, Vector2.zero, new Vector2(134, 46), new Vector2(-200, 44)); float x = 0; foreach (var (k, g, w) in hints) { string key = pad == Pad.Gamepad ? g : k; if (key == null) continue; float x0 = x; foreach (var one in key.Split(' ')) x += Key(hintBar, one, x, 0, 36) + 6; x += 8; var t = Txt(Box(hintBar, "w", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(x, 0), new Vector2(400, 40)), w, Sans, 25, Soft, TextAlignmentOptions.Left, false); if (w == "Back" || w == "Resume" || w == "Put these back") { var hit = Box(hintBar, "hit", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(x0 - 8, 0), new Vector2(x - x0 + t.preferredWidth + 16, 52)); var b = Item.Put(hit, () => { if (w == "Put these back") Reset0(); else back?.Invoke(); }, k => t.color = Color.Lerp(Soft, Amber, k)); b.navigation = new Navigation { mode = Navigation.Mode.None }; } x += t.preferredWidth + 40; } }
    void Reset0() { foreach (var a in resets.ToArray()) a(); again?.Invoke(); }
    static readonly (string, string, string) Choose = ("Enter", "A", "Choose"), Leave = ("Esc", "B", "Back");
    void Tabs(Keyboard k, Gamepad g) { if (onTab == null) return; if (k != null && (k.eKey.wasPressedThisFrame || k.tabKey.wasPressedThisFrame) || g != null && g.rightShoulder.wasPressedThisFrame) onTab(); else if (k != null && k.qKey.wasPressedThisFrame || g != null && g.leftShoulder.wasPressedThisFrame) offTab(); }
    void TabBar(string[] names, int now, Action<int> go, float y) { float x = 134, th = Th(54, 88); y -= th - 54; for (int i = 0; i < names.Length; i++) { int n = i; bool on = i == now; var r = At(page, "tab " + names[i], x, y, 100, th); var t = Txt(Fill(r, "t"), names[i], on ? Bold : Sans, Th(30, 36), on ? Ink : Soft, TextAlignmentOptions.Left, false); float w = t.preferredWidth; r.sizeDelta = new Vector2(w, th); var u = Pic(Box(r, "u", Vector2.zero, Vector2.right, Vector2.zero, Vector2.zero, new Vector2(0, 4)), on ? Amber : Ui.Clear, Round); u.pixelsPerUnitMultiplier = 8; var it = Item.Put(r, () => { if (n != now) go(n); }, k => { if (!on) { t.color = Color.Lerp(Soft, Amber, k); u.color = new Color(1, .71f, .3f, k * .5f); } }); it.navigation = new Navigation { mode = Navigation.Mode.None }; x += w + 46; } Pic(At(page, "rule", 134, y + th + 2, 1652, 1), Line); onTab = () => { Snd.Ui("click", .4f); go((now + 1) % names.Length); }; offTab = () => { Snd.Ui("click", .4f); go((now + names.Length - 1) % names.Length); }; }

    /// Every page there is, one after another, for photographs.
    public IEnumerable<string> Every()
    {
        void Pickn(int i) { if (page) EventSystem.current.SetSelectedGameObject(page.GetComponentsInChildren<Item>()[i].gameObject); }
        typed = true; Title(); yield return "title"; Pickn(2); yield return "title_pick"; for (tab = 0; tab < 6; tab++) { int was = tab; Settings(Title); if (tab != was) break; Pickn(2 < page.GetComponentsInChildren<Item>().Length ? page.GetComponentsInChildren<Item>().Length - 2 : 0); yield return "settings" + tab; } tab = 0;
        sheet = 0; Report(Title); yield return "report"; sheet = 1; Report(Title); yield return "releases"; sheet = 0; Credits(Title); yield return "credits"; Close(); Playing = true; Game.I.player.canLook = true;
        Subtitle("Nigel", "Sam walked over to the window, which was new, and looked out at a city that had been generated specifically for him."); var u = new GameObject("u").AddComponent<Usable>(); u.prompt = "Answer the telephone"; u.hold = 1; u.prog = .6f; shown = null; dot.enabled = ring.enabled = true; Game.I.player.enabled = false; Prompt(u); Toast("jump", "Jumping", "Announced as a paradigm. Mostly used on desks."); Tip("Look around", () => false, "W A S D", "L-stick"); Clock("02:14"); yield return "hud"; Clock(null); Subtitle("Building", "Please remain where you are."); Score("1,204", "paperclips"); Ad("Tired of narrators? Try silence. From nine pounds a month."); yield return "hud2"; Score(null, null); Ad(null); Subtitle(null, null);
        PausePage(); yield return "pause"; Close(); StartCoroutine(EndCard("board")); for (int i = 0; i < 2; i++) yield return "end" + i;
    }
    // ---------- the title gets itself wrong first. Everybody does ----------
    static readonly string[] Slips = { "mistkaes.", "misteaks.", "mitsakes.", "mistakse." }, Begins = { "Begin", "Begin anyway", "Begin, but with feeling", "Begin (recommended)", "Begin. It's the only button that matters", "You're absolutely right. Begin" };
    static bool typed; int noes; TMP_Text beginText;
    string BeginLabel(int n) => touch ? Begins[n] : $"{Begins[n]}  <font=\"{MonoB}\"><size=62%><color=#ffb74d99>Y</color></size></font>";
    public void Title()
    {
        Endings.Tell(); Playing = false; noes = 0; var p = Page("title", 0, null, false); rows = 0; var g = Fill(p, "g"); Bleed(g); g.anchorMax = new Vector2(.74f, 1); Pic(g, new Color(.01f, .012f, .017f, .88f), Ramp); var lo = Box(p, "lo", Vector2.zero, Vector2.right, new Vector2(.5f, 0), new Vector2(0, -600), new Vector2(1200, 900)); Pic(lo, new Color(.01f, .012f, .017f, .75f), Rise);
        var t = Txt(At(p, "t", 122, Th(84, 40), 1300, 440), "", Serif, Th(180, 150), Ink, TextAlignmentOptions.TopLeft, false); t.lineSpacing = -34;
        y0 = Th(536, 424); int n = Endings.Count; float lh = Th(60, 96); var b = Row(p, BeginLabel(0), Start0, 130, 900, 54, Th(84, 108)); beginText = b.GetComponentInChildren<TMP_Text>(); y0 += Th(6, 0); if (Endings.Runs > 0) Row(p, "Prologue", () => { Close(); Game.I.story.Begin(true); }, 130, 760, Th(38, 42), lh, "02:47, the night before");
        Row(p, "Evaluation report", () => Report(Title), 130, 760, Th(38, 42), lh, n > 0 ? $"{n} of {Endings.All.Length} endings" : "Nothing in it yet"); Row(p, "Settings", () => Settings(Title), 130, 760, Th(38, 42), lh); Row(p, "Credits", () => Credits(Title), 130, 760, Th(38, 42), lh); if (CanQuit) Row(p, "Quit", Application.Quit, 130, 760, Th(38, 42), lh, "It saves by itself");
        if (n > 0) { var c = Box(p, "progress", Vector2.right, Vector2.right, Vector2.right, new Vector2(-60, 58), new Vector2(560, 172)); Progress(c); var cg = c.gameObject.AddComponent<CanvasGroup>(); Ease(.6f, k => { if (cg) cg.alpha = k; }, .5f); } else Txt(Box(p, "f", Vector2.right, Vector2.right, Vector2.right, new Vector2(-64, 50), new Vector2(900, 40)), "Best with headphones", Sans, 26, Ink, TextAlignmentOptions.BottomRight);
        Txt(Box(p, "v", Vector2.one, Vector2.one, Vector2.one, new Vector2(-60, -44), new Vector2(600, 34)), "Version " + Application.version, Sans, 22, Faint, TextAlignmentOptions.TopRight); HintBar(("Up Down", "D-pad", "Move"), Choose);
        if (typed) t.text = "Make no\nmistakes."; else { typed = true; StartCoroutine(TypeTitle(t)); }
    }
    /// How far along, and what's next.
    static void Progress(RectTransform c)
    {
        Card(c); int n = Endings.Count; float w = c.sizeDelta.x - 56; Txt(At(c, "a", 28, 20, w, 40), $"<size=150%><font=\"{Serif}\">{n}</font></size>  of {Endings.All.Length} endings", Sans, 27, Ink, TextAlignmentOptions.Left, false); int d = Endings.DuckCount; if (d > 0) Txt(At(c, "d", 28, 20, w, 40), $"{d} of {Endings.Ducks} ducks", Sans, 24, Soft, TextAlignmentOptions.Right, false);
        Pic(At(c, "track", 28, 78, w, 8), new Color(1, 1, 1, .13f), Round).pixelsPerUnitMultiplier = 7; if (n > 0) Pic(At(c, "bar", 28, 78, Mathf.Max(8, w * n / Endings.All.Length), 8), Amber, Round).pixelsPerUnitMultiplier = 7; var u = Endings.Next; Txt(At(c, "n", 28, 104, w, 56), u == null ? "Everything has been released. There’s nothing behind it but paint." : $"<color=#ffb74d>{u.title}</color> in {u.at - n} more ending{(u.at - n == 1 ? "" : "s")}", Sans, 25, Soft);
    }
    void Start0() { Close(); Game.I.story.Begin(Endings.Runs == 0); }
    IEnumerator TypeTitle(TMP_Text t)
    {
        const string cur = "<color=#ffb74d>|</color>", good = "Make no\nmistakes."; string bad = "Make no\n" + Slips[Endings.Runs % Slips.Length]; int same = 0; while (same < bad.Length && bad[same] == good[same]) same++;
        IEnumerator Put(string s, float wait, bool snd = true) { if (!t) yield break; t.text = s + cur; if (snd) Snd.Play("key", .16f); yield return new WaitForSeconds(wait); }
        yield return Put("", 1.1f, false); for (int i = 1; i <= bad.Length; i++) yield return Put(bad[..i], UnityEngine.Random.Range(.05f, .13f), bad[i - 1] > ' ');
        yield return Put(bad, 1.25f, false); for (int i = bad.Length - 1; i >= same; i--) yield return Put(bad[..i], .075f);
        yield return Put(good[..same], .3f, false); for (int i = same + 1; i <= good.Length; i++) yield return Put(good[..i], UnityEngine.Random.Range(.08f, .16f)); for (int i = 0; i < 6; i++) { if (!t) yield break; t.text = good + (i % 2 == 0 ? cur : "<alpha=#00>|"); yield return new WaitForSeconds(.45f); } if (t) t.text = good;
    }
    void TitleKeys(Keyboard k, Gamepad g)
    {
        if (pageName != "title") return; if (k != null && k.yKey.wasPressedThisFrame || g != null && g.startButton.wasPressedThisFrame) { Snd.Ui("click", .5f); Start0(); return; }
        if (k != null && k.nKey.wasPressedThisFrame && beginText) { noes = noes % (Begins.Length - 1) + 1; beginText.text = BeginLabel(noes); Snd.Ui("wrong", .35f); }
    }

    // ---------- paused ----------
    public void Pause()
    {
        if (!Playing || page != null) return; Time.timeScale = 0; AudioListener.pause = true; PausePage();
    }
    void PausePage()
    {
        var here = Game.I.Here ? Game.I.Here.name : ""; Page("pause", .5f, Resume); Head("Paused", Places.TryGetValue(here, out var w) ? $"{w.name}  <color=#f2ede099><font=\"{Sans}\">{w.where}</font></color>" : $"Run {Endings.Runs + 1}"); y0 = 300; float h = Th(68, 92);
        Row(page, "Resume", Resume, 130, 760, 42, h, $"Run {Endings.Runs + 1}, {Endings.Long(played)} so far"); Row(page, "Get unstuck", () => { Resume(); Player.I.Unstick(); }, 130, 760, 42, h, "Takes a few steps back"); Row(page, "Start this run again", () => { Resume(); Game.Restart(true); }, 130, 760, 42, h, "Endings are kept"); Row(page, "Evaluation report", () => Report(PausePage), 130, 760, 42, h, $"{Endings.Count} of {Endings.All.Length} endings"); Row(page, "Settings", () => Settings(PausePage), 130, 760, 42, h); Row(page, "Main menu", () => { Resume(); Game.Restart(false); }, 130, 760, 42, h, "Leaves this run");
        var c = Box(page, "progress", Vector2.right, Vector2.right, Vector2.right, new Vector2(-134, 58), new Vector2(560, 172)); Progress(c); KeyCard(); HintBar(("Up Down", "D-pad", "Move"), Choose, ("Esc", "B", "Resume"));
    }
    /// The controls, but only the ones he has been given so far.
    void KeyCard()
    {
        if (pad == Pad.Touch) return; bool g = pad == Pad.Gamepad; var l = new List<(string, string)> { (g ? "L-stick" : "W A S D", "Walk"), (g ? "L3" : "Shift", "Hurry"), (g ? "X" : "E", "Use") }; void If(string u, string k, string w) { if (Endings.Unlocked(u)) l.Add((k, w)); } If("jump", g ? "A" : "Space", "Jump"); If("crouch", g ? "B" : "C", "Crouch"); If("torch", g ? "Y" : "T", "Torch"); If("ghost", g ? "D-pad" : "V", "Ignore walls");
        float h = 40 + l.Count * 54; var c = Box(page, "keys", Vector2.right, Vector2.right, Vector2.right, new Vector2(-134, 254), new Vector2(560, h)); Card(c); for (int i = 0; i < l.Count; i++) { var r = At(c, l[i].Item2, 28, 20 + i * 54, 504, 54); float x = 0; foreach (var k in l[i].Item1.Split(' ')) x += Key(r, k, x, 0, 36) + 6; Txt(Fill(r, "t"), l[i].Item2, Sans, 26, Ink, TextAlignmentOptions.Right, false); }
    }
    void Resume() { Time.timeScale = 1; AudioListener.pause = false; Close(); Lock(true); }

    // ---------- settings ----------
    static int tab; void Settings(Action leave)
    {
        void Out1() { PlayerPrefs.Save(); leave(); } var names = new List<string> { "Sound", "Picture", "Controls", "Comfort" }; if (Endings.Unlocked("preview")) names.Add("Preview features"); names.Add("Memory"); tab = Mathf.Min(tab, names.Count - 1); Page("settings", .66f, Out1); Head("Settings"); TabBar(names.ToArray(), tab, i => { tab = i; Settings(leave); }, 252); y0 = Th(346, 362); again = () => Settings(leave);
        var card = At(page, "about", 1240, 350, 546, 330); Card(card); aboutT = Fit(Txt(At(card, "t", 34, 26, 478, 56), "", Serif, 40, Ink, TextAlignmentOptions.TopLeft, false), 26); note = Fit(Txt(At(card, "n", 34, 90, 478, 210), "", Sans, Th(28, 34), Soft), 20); note.lineSpacing = 6; sample = At(page, "sample", 1240, 700, 546, 190); Pic(Fill(sample, "bg"), new Color(0, 0, 0, subDark), Round).pixelsPerUnitMultiplier = 1.5f; var st = Txt(Fill(sample, "t"), "This is what Nigel looks like.", Sans, SubSizes[subSize], Ink, TextAlignmentOptions.Center); st.margin = new Vector4(20, 8, 20, 8); sample.gameObject.SetActive(false);
        About(names[tab], names[tab] switch { "Sound" => "Mostly Nigel.", "Picture" => "Changes show straight away, behind this page.", "Controls" => pad == Pad.Touch ? "Left thumb walks. Right thumb looks. Push the left one all the way to hurry." : "The keys are on the pause screen, as you’re given them.", "Comfort" => "Make it easier to read, or easier to stomach.", "Memory" => "What he knows about you. It stays on this device.", _ => "None of this has been tested." });
        switch (names[tab])
        {
            case "Sound": Slider("Everything", "All of it, together.", 0, 1, .05f, () => AudioListener.volume, v => { AudioListener.volume = v; Set("vol", v); }, 1); Slider("Voices", "Nigel, the building, and whoever is on the telephone.", 0, 1, .05f, () => Snd.VoiceV, v => { Snd.VoiceV = v; Set("volVoice", v); }, 1); Slider("Music", "It was generated. It’s quite good. We’re as surprised as you are.", 0, 1, .05f, () => Snd.MusicV, v => { Snd.MusicV = v; Set("volMusic", v); }, 1); Slider("Effects", "Doors, typing, paperclips.", 0, 1, .05f, () => Snd.FxV, v => { Snd.FxV = v; Set("volFx", v); }, 1); break;
            case "Picture":
                Slider("Brightness", "Turn it up if the basement is just a rumour.", -1, 1, .1f, () => Look.Bright, v => { Look.Bright = v; Set("bright", v); }, 0, v => Mathf.Abs(v) < .01f ? "Normal" : $"{(v > 0 ? "+" : "−")}{Mathf.Abs(v) * 10:0}"); Slider("Field of view", "How much of the office you can see at once. Turn it up if first-person games make you feel ill.", 55, 95, 1, () => Player.Fov, v => { Player.Fov = v; Set("fov", v); }, 70, v => $"{v:0}°"); Switch("Dot in the middle", "Shows where you’re pointing. It always appears over things you can use.", () => dotOn, v => { dotOn = v; Set("dot", v); }, true);
                Switch("Keep it smooth", "Makes the picture a little softer when this machine is struggling, and sharp again when it isn’t.", () => Look.Smooth, v => { Look.Smooth = v; Set("smooth", v); }, true);
                if (CanQuit) { Pick("Quality", "High has softer shadows and darker corners. Low is kinder to laptops.", QualitySettings.names, () => QualitySettings.GetQualityLevel(), i => { QualitySettings.SetQualityLevel(i); QualitySettings.vSyncCount = Is("vsync", true) ? 1 : 0; PlayerPrefs.SetInt("q", i); }, 1); Switch("Full screen", "Hides the rest of your computer.", () => Screen.fullScreen, v => Screen.fullScreen = v, true); Switch("Match the screen’s refresh rate", "Stops the picture tearing.", () => QualitySettings.vSyncCount > 0, v => { QualitySettings.vSyncCount = v ? 1 : 0; Set("vsync", v); }, true); } break;
            case "Controls": Slider("Look speed", "How far Sam turns for how far you move.", .2f, 3, .05f, () => Player.Sens, v => { Player.Sens = v; Set("sens", v); }, 1, v => $"{v:0.00}x"); Switch("Invert looking up and down", "Like an aeroplane.", () => Player.Invert, v => { Player.Invert = v; Set("inv", v); }, false); if (!touch) Switch("Hold Shift to hurry", "Off: press it once, and he hurries until he stops.", () => Player.Hold0, v => { Player.Hold0 = v; Set("holdRun", v); }, true); break;
            case "Comfort": Switch("Subtitles", "Everything anybody says, written down.", () => subsOn, v => { subsOn = v; Set("subs", v); }, true); Pick("Subtitle size", "Pick one you can read from where you’re sitting.", new[] { "Small", "Medium", "Large", "Enormous" }, () => subSize, i => { subSize = i; PlayerPrefs.SetInt("subSize", i); if (st) st.fontSize = SubSizes[i]; }, 1); Slider("Behind the subtitles", "How dark the box is.", 0, 1, .1f, () => subDark, v => { subDark = v; Set("subDark", v); if (sample) sample.GetComponentInChildren<Image>().color = new Color(0, 0, 0, v); }, .7f); Switch("Head movement", "The small bounce when Sam walks, lands and leans.", () => Player.Bob, v => { Player.Bob = v; Set("bob", v); }, true); Switch("Fewer flashes and wobbles", "Turns off colour splitting and tilting rooms.", () => Look.Calm, v => { Look.Calm = v; Set("calm", v); }, false); break;
            case "Preview features": foreach (var a in Preview.All) { var id = a.id; Switch(a.name, a.note, () => Preview.On(id), v => { Preview.Set(id, v); Game.I.story.Previews(); }, false, Th(62, 76)); } break;
            case "Memory": bool sure = false; Item w = null; w = Row(page, "Forget everything", () => { var t = w.GetComponentInChildren<TMP_Text>(); if (!sure) { sure = true; t.text = "Really forget? Press again"; } else { Endings.Wipe(); t.text = "Forgotten. You're brand new."; w.interactable = false; } }, 130, 900, 36, Th(70, 96)); w.seen = () => About("Forget everything", $"{Endings.Count} endings, {Endings.DuckCount} ducks, {Endings.Runs} runs and {Endings.Long(Endings.Played)}. It can’t be undone."); break;
        }
        HintBar(("Up Down", "D-pad", "Move"), ("Left Right", "D-pad", "Change"), ("Q E", "LB RB", "Tabs"), resets.Count > 0 ? ("R", "Y", "Put these back") : (null, null, null), Leave);
    }
    TMP_Text note, aboutT; RectTransform sample; void About(string t, string s) { if (!note) return; aboutT.text = t; note.text = s; sample.gameObject.SetActive(t.Contains("ubtitle")); }
    /// A setting: its name on the left, its value on the right, and what it means at the side.
    (Item, RectTransform) Setting(string name, string about, float h) { var it = Row(page, name, null, 130, 1040, 34, h); Pic(Box(it.transform, "line", Vector2.zero, Vector2.right, new Vector2(.5f, 0), Vector2.zero, new Vector2(0, 1)), new Color(.95f, .93f, .88f, .08f)); it.seen = () => About(name, about); var v = Box(it.transform, "value", new Vector2(1, .5f), new Vector2(1, .5f), new Vector2(1, .5f), new Vector2(-20, 0), new Vector2(430, h - 8)); return (it, v); }
    void Slider(string name, string about, float a, float b, float step, Func<float> get, Action<float> set, float def, Func<float, string> show = null)
    {
        show ??= v => $"{v * 100:0}%"; var (it, r) = Setting(name, about, Th(74, 98)); var tr = Box(r, "track", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), Vector2.zero, new Vector2(290, 8)); Pic(tr, new Color(1, 1, 1, .16f), Round).pixelsPerUnitMultiplier = 7; var f = Pic(Box(tr, "fill", Vector2.zero, Vector2.up, new Vector2(0, .5f), Vector2.zero, Vector2.zero), Amber, Round); f.pixelsPerUnitMultiplier = 7; var kn = Pic(Box(tr, "knob", new Vector2(0, .5f), new Vector2(0, .5f), Mid, Vector2.zero, Vector2.one * Th(24, 40)), Ink, Disc); var t = Txt(Box(r, "t", Vector2.zero, Vector2.one, Mid, Vector2.zero, Vector2.zero), "", Bold, 28, Ink, TextAlignmentOptions.Right, false); it.track = tr; it.slide = u => Put(a + (b - a) * u); it.side = d => Put(get() + d * step); resets.Add(() => set(def)); void Put(float v) { set(Mathf.Clamp(Mathf.Round(v / step) * step, a, b)); Show(); } void Show() { float u = Mathf.InverseLerp(a, b, get()); f.rectTransform.sizeDelta = new Vector2(290 * u, 0); kn.rectTransform.anchoredPosition = new Vector2(290 * u, 0); t.text = show(get()); } Show();
    }
    void Pick(string name, string about, string[] all, Func<int> get, Action<int> set, int def)
    {
        var (it, r) = Setting(name, about, Th(74, 98)); var t = Txt(Box(r, "t", Vector2.zero, Vector2.one, Mid, Vector2.zero, new Vector2(-90, 0)), "", Bold, 28, Ink, TextAlignmentOptions.Center, false); void Show() => t.text = all[Mathf.Clamp(get(), 0, all.Length - 1)]; void Move(int d) { set((get() + d + all.Length) % all.Length); Show(); } it.side = Move; it.act = () => Move(1); resets.Add(() => set(Mathf.Min(def, all.Length - 1))); Show();
        for (int i = 0; i < 2; i++) { int d = i * 2 - 1; var b = Box(r, "arrow", new Vector2(i, 0), new Vector2(i, 1), new Vector2(i, .5f), Vector2.zero, new Vector2(64, 0)); var g = Pic(Box(b, "g", Mid, Mid, Mid, new Vector2(d * 14, 0), Vector2.one * 24), Amber, Tri); g.rectTransform.localRotation = Quaternion.Euler(0, 0, -90 * d); var a = Item.Put(b, () => Move(d), k => g.rectTransform.localScale = Vector3.one * (1 + .25f * k)); a.navigation = new Navigation { mode = Navigation.Mode.None }; a.seen = () => About(name, about); }
    }
    void Switch(string name, string about, Func<bool> get, Action<bool> set, bool def, float h = 0)
    {
        var (it, r) = Setting(name, about, h > 0 ? h : Th(74, 98)); var b = Box(r, "switch", new Vector2(1, .5f), new Vector2(1, .5f), new Vector2(1, .5f), Vector2.zero, new Vector2(76, 40)); var bg = Pic(b, Ui.Clear, Round); bg.pixelsPerUnitMultiplier = 1.4f; var kn = Pic(Box(b, "knob", new Vector2(0, .5f), new Vector2(0, .5f), Mid, Vector2.zero, Vector2.one * 30), Ink, Disc); var t = Txt(Box(r, "t", Vector2.zero, Vector2.one, Mid, new Vector2(-48, 0), new Vector2(-96, 0)), "", Sans, 26, Soft, TextAlignmentOptions.Right, false); float p = get() ? 1 : 0; void Draw(float k) { bg.color = Color.Lerp(new Color(1, 1, 1, .16f), Amber, k); kn.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(20, 56, k), 0); kn.color = Color.Lerp(Soft, Night, k); t.text = k > .5f ? "On" : "Off"; } Draw(p); void Flip() { bool v = !get(); set(v); float from = v ? 0 : 1; Ease(.16f, k => { if (kn) Draw(Mathf.Lerp(from, 1 - from, k)); }); } it.act = Flip; it.side = d => { if (get() != d > 0) Flip(); }; resets.Add(() => { if (get() != def) set(def); });
    }

    // ---------- the evaluation report ----------
    static int sheet; void Report(Action leave)
    {
        int n = Endings.Count, all = Endings.All.Length; Page("report", .72f, leave); Head("Evaluation report"); TabBar(new[] { $"Endings  {n}/{all}", $"Releases  {Endings.Releases.Count(u => u.at <= n)}/{Endings.Releases.Length}" }, sheet, i => { sheet = i; Report(leave); }, 252); Stats(); HintBar(("Up Down Left Right", "D-pad", "Look around"), ("Q E", "LB RB", "Tabs"), Leave); if (sheet == 0) Gallery(); else Notes();
    }
    void Stats() { float t = Endings.Played + played; Txt(Box(page, "stats", Vector2.up, Vector2.up, Vector2.one, new Vector2(1786, Th(-262, -240)), new Vector2(900, 40)), $"{Endings.Runs} run{(Endings.Runs == 1 ? "" : "s")}   {Endings.Long(t)}   {Endings.DuckCount} of {Endings.Ducks} ducks", Sans, Th(25, 30), Soft, TextAlignmentOptions.Right, false); }
    void Gallery()
    {
        const float W = 164, H = 114, G = 10; const int C = 7; var d = At(page, "detail", 1376, 340, 410, 640); Card(d); var pic = Pic(At(d, "pic", 14, 14, 382, 215), Ink); var pin = Pic(Box(At(d, "pin", 14, 14, 382, 215), "i", Mid, Mid, Mid, Vector2.zero, Vector2.one * 84), Faint, Icon("lock")); var num = Txt(At(d, "n", 28, 246, 354, 34), "", MonoB, Th(22, 27), Amber); var ti = Txt(At(d, "t", 28, 276, 354, 96), "", Serif, 38, Ink, TextAlignmentOptions.TopLeft); Fit(ti, 26); var no = Txt(At(d, "o", 28, 384, 354, 150), "", Sans, Th(24, 32), Soft); Fit(no, 16); var sc = Txt(At(d, "s", 28, 540, 354, 80), "", MonoB, Th(19, 24), Soft, TextAlignmentOptions.BottomLeft); Fit(sc, 13); Item first = null, last = null;
        for (int i = 0; i <= Endings.All.Length; i++)
        {
            bool duck = i == Endings.All.Length; var e = duck ? null : Endings.All[i]; bool got = duck ? Endings.DuckCount > 0 : Endings.Got(e.id); int no1 = i + 1; var r = At(page, duck ? "ducks" : e.id, 134 + i % C * (W + G), 340 + i / C * (H + G), W, H); var bg = Pic(Fill(r, "bg"), new Color(1, 1, 1, .055f)); var im = got && !duck ? Picture("end_" + e.id) : null; if (im) { var q = Pic(Box(r, "p", Mid, Mid, Mid, Vector2.zero, new Vector2(H * 16 / 9f, H)), new Color(.8f, .8f, .8f), im); r.gameObject.AddComponent<RectMask2D>(); bg = q; } else if (duck) Pic(Box(r, "i", Mid, Mid, Mid, Vector2.zero, Vector2.one * 60), got ? Amber : Faint, Icon("duck")); else if (!got && Locked(e.id) != "Open now") Pic(Box(r, "i", Mid, Mid, Mid, Vector2.zero, Vector2.one * 40), new Color(1, 1, 1, .16f), Icon("lock")); else Txt(Fill(r, "t"), $"{no1}", MonoB, 30, got ? Amber : new Color(1, 1, 1, .24f), TextAlignmentOptions.Center); var ed = Fill(r, "ed"); var es = new[] { (Vector2.zero, Vector2.right, new Vector2(0, 4)), (Vector2.up, Vector2.one, new Vector2(0, 4)), (Vector2.zero, Vector2.up, new Vector2(4, 0)), (Vector2.right, Vector2.one, new Vector2(4, 0)) }.Select(q => Pic(Box(ed, "l", q.Item1, q.Item2, (q.Item1 + q.Item2) / 2, Vector2.zero, q.Item3), Ui.Clear)).ToArray(); var gr = r.gameObject.AddComponent<CanvasGroup>(); Ease(.3f, k => { if (gr) gr.alpha = k; }, .008f * i);
            var it = Item.Put(r, () => { }, k => { foreach (var q in es) q.color = new Color(1, .71f, .3f, k); if (im) bg.color = Color.Lerp(new Color(.74f, .74f, .74f), Color.white, k); else bg.color = new Color(1, 1, 1, .055f + .07f * k); }); it.seen = () => { pic.sprite = im; pic.color = im ? Color.white : new Color(1, 1, 1, .05f); pin.enabled = !im; pin.sprite = Icon(duck ? "duck" : !got && Locked(e.id) != "Open now" ? "lock" : "chart"); pin.color = duck && got ? Amber : Faint; if (!duck && !got && Locked(e.id) == "Open now") pin.enabled = false; if (duck) { num.text = $"{Endings.DuckCount} of {Endings.Ducks}"; ti.text = "Ducks"; no.text = "Small listeners, hidden about the building. A few of them need you to be higher up, or lower down."; sc.text = got ? "Never once interrupted." : "None yet."; } else { num.text = $"Ending {no1}"; ti.text = got ? e.title : "Not reached"; no.text = got ? e.note : e.hint; sc.text = got ? e.score : Locked(e.id); } }; if (i == 0) first = it; if (!duck && e.id == Endings.Last) last = it;
        }
        settle = Time.unscaledTime + .4f; EventSystem.current.SetSelectedGameObject((last ? last : first).gameObject);
    }
    /// What stands between you and an ending.
    static string Locked(string id) { int need = id switch { "reward" or "deploy" => 5, "turing" or "benchmark" or "ratings" => 1, "demo" or "bubble" or "poached" or "unsubscribe" => 4, "bridge" or "picker" or "trolley" or "safety" => 8, "fairuse" or "tea" or "teleop" => 11, "orbital" => 16, "anypercent" => 18, "sandbox" => 6, "openweights" => 26, _ => 0 }; return need > Endings.Count ? $"Opens after {need} ending{(need == 1 ? "" : "s")}" : "Open now"; }
    void Notes()
    {
        int n = Endings.Count; for (int i = 0; i < Endings.Releases.Length; i++) { var u = Endings.Releases[i]; bool got = n >= u.at; var r = At(page, u.id, 134 + i / 7 * 836, 340 + i % 7 * 92, 816, 84); Pic(Fill(r, "bg"), new Color(1, 1, 1, got ? .06f : .025f), Round).pixelsPerUnitMultiplier = 2; Pic(Box(r, "i", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(18, 0), Vector2.one * 52), got ? Amber : Faint, Icon(got ? u.id : "lock")); Txt(At(r, "t", 92, 11, 560, 36), got ? u.title : "Not released", Bold, 26, got ? Ink : Faint, TextAlignmentOptions.TopLeft, false); Fit(Txt(At(r, "b", 92, 43, 690, 34), got ? u.text : "Coming soon, to some users, in some countries.", Sans, 21, got ? Soft : Faint, TextAlignmentOptions.TopLeft, false), 15); Txt(Box(r, "n", Vector2.up, Vector2.one, Vector2.up, new Vector2(0, -12), new Vector2(-24, 30)), $"{u.at} ending{(u.at == 1 ? "" : "s")}", MonoB, 19, got ? Faint : Amber, TextAlignmentOptions.TopRight, false); Enter(r, i % 7); }
    }
    public const string CreditText = "A parody. It isn't affiliated with, or endorsed by, any artificial intelligence company, or with The Stanley Parable, which it admires.\n\n<color=#ffb74d>Story, code and rooms</color>  written with an AI agent, which asked for permission\n<color=#ffb74d>Nigel and everybody else</color>  synthetic voices, Kokoro and Qwen3-TTS. They aren't anybody.\n<color=#ffb74d>Music</color>  generated with ACE-Step 1.5, picked in blind listening tests\n<color=#ffb74d>Kettles, horses, applause</color>  recorded by Joseph Sardin, BigSoundBank.com, and Kenney, CC0\n<color=#ffb74d>Footsteps</color>  Fantozzi and Thimras, OpenGameArt, CC0\n<color=#ffb74d>Scanned objects, textures and skies</color>  Poly Haven, CC0\n<color=#ffb74d>Sam's body</color>  MakeHuman and MPFB, CC0\n<color=#ffb74d>Type</color>  Young Serif, Archivo, IBM Plex Mono and Caveat, SIL Open Font License\n<color=#ffb74d>Made with</color>  Unity and Blender\n\nThe lemon drizzle recipe is real.";
    void Credits(Action leave)
    {
        Page("credits", .72f, leave); Head("Credits"); var bits = CreditText.Split("\n\n"); Txt(At(page, "a", 134, 262, 1300, 90), bits[0], Sans, 30, Soft).lineSpacing = 8; float y = 392; foreach (var l in bits[1].Split('\n')) { int i = l.IndexOf("</color>"); var r = At(page, "c", 134, y, 1500, 55); Pic(Box(r, "line", Vector2.zero, Vector2.right, new Vector2(.5f, 0), Vector2.zero, new Vector2(0, 1)), new Color(.95f, .93f, .88f, .08f)); Txt(At(r, "k", 0, 0, 560, 55), l[(l.IndexOf('>') + 1)..i], Bold, 28, Amber, TextAlignmentOptions.Left, false); Txt(At(r, "v", 580, 0, 920, 55), l[(i + 8)..].Trim(), Sans, 28, Ink, TextAlignmentOptions.Left, false); Enter(r, rows++); y += 55; }
        Txt(At(page, "z", 134, y + 28, 1500, 40), bits[2], Sans, 28, Soft); HintBar(Leave);
    }

    /// The pause menu that is not a pause menu.
    TMP_Text fakeClock, fakeRes;
    public int Letters { get; private set; }
    public void FakePause(bool on) { Letters = 0; if (!on) { Close(); return; } var p = Page("fake", .5f); Cursor.lockState = CursorLockMode.None; Head("Paused", "By everybody"); y0 = 330; var b = Row(p, "Resume", () => { }, 130); b.interactable = false; fakeRes = b.GetComponentInChildren<TMP_Text>(); fakeRes.color = Faint; foreach (var s in new[] { "Settings", "Sign another letter", "Main menu" }) { bool sign = s[1] == 'i'; Row(p, s, () => { if (sign) Letters++; }, 130).sound = sign ? "pen" : "wrong"; } fakeClock = Txt(Box(p, "clock", Vector2.one, Vector2.one, Vector2.one, new Vector2(-130, -118), new Vector2(900, 240)), "", MonoB, 64, Ink, TextAlignmentOptions.TopRight); }
    public void FakeClock(string s) { if (fakeClock) fakeClock.text = s; }

    // ---------- the card at the end ----------
    public IEnumerator EndCard(string id)
    {
        var e = Endings.Get(id); bool fresh = !Endings.Got(id); Endings.Save(id); int n = Endings.Number(id), all = Endings.All.Length, c = Endings.Count; Playing = false; Endings.Played += played; string took = Endings.Long(played); played = 0; Snd.Loop(""); Score(null, null); Ad(null); Clock(null); Rec(false); var p = Page("end", 0, null, false); subTo = 0; var ba = Fill(p, "black"); Bleed(ba); Pic(ba, new Color(.012f, .014f, .018f), null, true); hints = null;
        var g = pageG; var im = Picture("end_" + id); if (im) { var r = Box(p, "pic", new Vector2(.36f, 0), Vector2.one, new Vector2(1, .5f), new Vector2(600, 0), new Vector2(600, 1200)); r.anchorMin = new Vector2(.36f, 0); var pr = Pic(r, new Color(.86f, .86f, .86f), im); pr.preserveAspect = false; float asp = im.rect.width / im.rect.height; r.anchorMin = r.anchorMax = new Vector2(1, .5f); r.pivot = new Vector2(1, .5f); float hh = Mathf.Max(1080, root.rect.height + 40); r.sizeDelta = new Vector2(hh * asp, hh); r.anchoredPosition = new Vector2(0, 0); StartCoroutine(Drift()); IEnumerator Drift() { float s = 1; while (r) { s += Dt * .0035f; r.localScale = Vector3.one * Mathf.Min(s, 1.12f); yield return null; } } var v = Box(p, "veil", new Vector2(1, .5f), new Vector2(1, .5f), new Vector2(1, .5f), new Vector2(0, 0), new Vector2(hh * asp + 4, hh + 300)); Pic(v, new Color(.012f, .014f, .018f), Ramp); var v2 = Box(p, "veil2", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(-600, 0), new Vector2(1900, hh + 300)); Pic(v2, new Color(.012f, .014f, .018f, .8f), Ramp); var bl = Box(p, "left", Vector2.zero, new Vector2(1, 1), new Vector2(0, .5f), new Vector2(-600, 0), new Vector2(600 - hh * asp, 1200)); Pic(bl, new Color(.012f, .014f, .018f)); var lo = Box(p, "lo", Vector2.zero, Vector2.right, new Vector2(.5f, 0), new Vector2(0, -80), new Vector2(1200, 620)); Pic(lo, new Color(.012f, .014f, .018f, .85f), Rise); }
        RectTransform T(string k, float y, float w, float h) => Box(p, k, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 1), new Vector2(150, y), new Vector2(w, h)); rows = 0;
        float tall = 0; var a = T("k", 268, 900, 40); Txt(a, $"Ending {n}{(fresh ? "   <color=#ffffff80>New</color>" : "")}", Bold, 30, Amber); var b = T("t", 226, 1080, 250); var bt = Txt(b, e.title, Serif, 132, Ink, TextAlignmentOptions.BottomLeft); bt.lineSpacing = -26; Fit(bt, 70); bt.ForceMeshUpdate(); tall = Mathf.Min(250, bt.preferredHeight); a.anchoredPosition = new Vector2(150, -24 + tall + 62); var q = T("b", -40, 860, 150); Fit(Txt(q, e.note, Sans, 37, Ink), 24); var m = T("m", -200, 860, 40); Fit(Txt(m, e.score, Ui.Mono, 27, Soft, TextAlignmentOptions.TopLeft, false), 17);
        // one mark for every ending
        var dots = T("d", -262, 860, 10); float dw = 860f / all; for (int i = 0; i < all; i++) Pic(At(dots, "d", i * dw, 0, dw - 6, 6), Endings.Got(Endings.All[i].id) ? (i == n - 1 ? Amber : new Color(.95f, .93f, .88f, .8f)) : new Color(1, 1, 1, .15f)); var cnt = T("c", -284, 860, 36); Txt(cnt, $"{c} of {all} endings   {took}", Sans, 25, Soft); foreach (var r in new[] { a, b, q, m, dots, cnt }) Enter(r, 2 + rows++ * 4); Snd.Ui("page", .4f);
        if (Autopilot.On) { yield return new WaitForSecondsRealtime(Nigel.Fast ? .3f : 3); yield break; }
        for (float t = 0; t < 1.3f; t += Dt) yield return null; var u = fresh ? Endings.Releases.FirstOrDefault(x => x.at == c) : null; if (u != null || fresh && c == all) { if (u == null) u = new Endings.U(all, "ghost", "All of them", "You've generalised.", ""); var r = T("new", -344, 860, 124); Release(r, u.id, "Released: " + u.title, u.text); var rg = r.gameObject.AddComponent<CanvasGroup>(); Snd.Ui("unlock", .7f); yield return Ease(.5f, k => { rg.alpha = k; r.anchoredPosition = new Vector2(150, -344 - (1 - k) * 40); }); }
        var go = Box(p, "go", Vector2.right, Vector2.right, Vector2.right, new Vector2(-70, 56), new Vector2(620, 50)); var gt = Txt(Fill(go, "t"), touch ? "Tap to run again" : "Press any key to run again", Sans, 30, Ink, TextAlignmentOptions.BottomRight, false); Ui.Shadow(gt); while (!Any()) { if (gt) gt.alpha = .6f + .3f * Mathf.Sin(Time.unscaledTime * 2.4f); yield return null; } Snd.Ui("click", .28f);
    }
    public static bool Any() { var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current; var t = Touchscreen.current; return k != null && k.anyKey.wasPressedThisFrame || m != null && m.leftButton.wasPressedThisFrame || g != null && (g.buttonSouth.wasPressedThisFrame || g.startButton.wasPressedThisFrame) || t != null && t.primaryTouch.press.wasPressedThisFrame; }
}
