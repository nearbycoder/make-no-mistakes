using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static Ui;
/// Everything on the glass while the game is being played. The menus are in Menus.cs. Built in code: there are no prefabs to lose.
public partial class Hud : MonoBehaviour
{
    public static Hud I; public TouchPad touch; public bool Blocking => page != null; public bool Playing;
    RectTransform root, front, page, subBox, adBox, scoreBox, promptBox, timeBox; TMP_Text sub, subWho, promptText, score, scoreNote, ad, time; Image fade, dot, ring, blink; CanvasGroup subG, promptG, timeG; string pageName; GameObject touchUI, useUI, jumpUI, crouchUI, torchUI, ynUI; float promptW;
    public static float Dt => Autopilot.Has("-film") || Autopilot.Has("-shots") || Autopilot.Has("-ui") ? Time.deltaTime : Mathf.Min(Time.unscaledDeltaTime, .05f);   // menus move while the game is paused; films keep film time
    static bool subsOn = true; static int subSize = 1; static float subDark = .7f; static readonly float[] SubSizes = { 30, 36, 44, 54 };
    /// Which kind of controls to draw hints for.
    enum Pad { Keys, Gamepad, Touch } Pad pad; bool hintsStale;
    void Awake()
    {
        foreach (var n in new[] { Serif, Sans, Bold, Ui.Mono, MonoB, Hand }) MaterialReferenceManager.AddFontAsset(Font(n));   // so that <font="..."> works in any text
        I = this; LoadPrefs(); var g = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; var s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; root = Fill(g.transform, "safe");
        if (!EventSystem.current) { var es = new GameObject("events", typeof(EventSystem), typeof(InputSystemUIInputModule)); es.GetComponent<EventSystem>().sendNavigationEvents = true; }
        fade = Pic(Fill(root, "fade"), Color.black); Bleed(fade.rectTransform); blink = Pic(Fill(root, "blink"), Ui.Clear); Bleed(blink.rectTransform);
        // the middle of the picture: a dot, and what E would do
        dot = Pic(Box(root, "dot", Mid, Mid, Mid, Vector2.zero, Vector2.one * 6), new Color(1, 1, 1, .6f), Disc); ring = Pic(Box(root, "ring", Mid, Mid, Mid, Vector2.zero, Vector2.one * 46), Amber, Ring); ring.type = Image.Type.Filled; ring.fillMethod = Image.FillMethod.Radial360; ring.fillOrigin = 2; ring.fillAmount = 0;
        promptBox = Box(root, "prompt", Mid, Mid, new Vector2(.5f, .5f), new Vector2(0, -74), new Vector2(300, 58)); promptG = promptBox.gameObject.AddComponent<CanvasGroup>(); promptG.alpha = 0; promptG.blocksRaycasts = false; { var sh = Fill(promptBox, "shadow"); sh.offsetMin = Vector2.one * -20; sh.offsetMax = Vector2.one * 20; Pic(sh, new Color(0, 0, 0, .4f), Shade); } Pic(Fill(promptBox, "bg"), new Color(.02f, .022f, .026f, .72f), Round).pixelsPerUnitMultiplier = 1.4f; promptKey = Fill(promptBox, "key"); promptText = Txt(Fill(promptBox, "t"), "", Bold, 27, Ink, TextAlignmentOptions.Left, false);
        // adverts, a score, a clock
        adBox = Box(root, "ad", Vector2.one, Vector2.one, Vector2.one, new Vector2(-48, -48), new Vector2(560, 214)); Card(adBox, new Color(.95f, .93f, .88f)); ad = Txt(Fill(adBox, "t"), "", Serif, 38, new Color(.1f, .1f, .1f), TextAlignmentOptions.Left); ad.margin = new Vector4(34, 20, 34, 50); Fit(ad, 26); Txt(Box(adBox, "ad", Vector2.zero, Vector2.right, new Vector2(.5f, 0), new Vector2(0, 16), new Vector2(-68, 26)), "Advertisement", Sans, 18, new Color(.1f, .1f, .1f, .55f), TextAlignmentOptions.BottomLeft, false); adBox.gameObject.SetActive(false);
        scoreBox = Box(root, "score", new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -56), new Vector2(1400, 180)); score = Txt(Fill(scoreBox, "n"), "", MonoB, 92, Amber, TextAlignmentOptions.Top, false); Ui.Shadow(score); scoreNote = Txt(Box(scoreBox, "l", Vector2.zero, Vector2.right, new Vector2(.5f, 0), new Vector2(0, 26), new Vector2(0, 40)), "", Sans, 28, Ink, TextAlignmentOptions.Top); Ui.Shadow(scoreNote); scoreBox.gameObject.SetActive(false);
        timeBox = Box(root, "time", new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -44), new Vector2(330, 84)); timeG = timeBox.gameObject.AddComponent<CanvasGroup>(); Card(timeBox); time = Txt(Fill(timeBox, "t"), "", MonoB, 50, Ink, TextAlignmentOptions.Center, false); timeBox.gameObject.SetActive(false);
        // the words
        subBox = Box(root, "subs", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 66), new Vector2(1180, 120)); subG = subBox.gameObject.AddComponent<CanvasGroup>(); subG.alpha = 0; subG.blocksRaycasts = false; subBack = Pic(Fill(subBox, "bg"), new Color(.015f, .017f, .02f, subDark), Round); subBack.pixelsPerUnitMultiplier = 1.5f; sub = Txt(Fill(subBox, "t"), "", Sans, 36, Ink, TextAlignmentOptions.Center); sub.margin = new Vector4(32, 12, 32, 14); sub.lineSpacing = -2; subWho = Txt(Box(subBox, "who", new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(.5f, 0), new Vector2(0, 6), new Vector2(600, 34)), "", Bold, 24, Amber, TextAlignmentOptions.Bottom, false); Ui.Shadow(subWho);
        BuildTouch(); front = Fill(root, "front"); frontG = front.gameObject.AddComponent<CanvasGroup>(); frontG.blocksRaycasts = false; been.Clear();
    }
    static readonly Vector2 Mid = new(.5f, .5f); RectTransform promptKey; Image subBack; CanvasGroup frontG; static bool dotOn = true; float played;
    static void Bleed(RectTransform r) { r.offsetMin = new Vector2(-600, -600); r.offsetMax = new Vector2(600, 600); }
    /// Do something over a short time, easing out. It keeps going while the game is paused.
    public Coroutine Ease(float secs, Action<float> f, float wait = 0) { return StartCoroutine(Go()); IEnumerator Go() { f(0); for (float w = 0; w < wait; w += Dt) yield return null; for (float t = 0; t < 1; t += Dt / secs) { f(Out(t)); yield return null; } f(1); } }

    // ---------- thumbs ----------
    void BuildTouch()
    {
        touch = null; if (!(Application.isMobilePlatform || Autopilot.Has("-touch"))) return;
        var t = Fill(root, "touch"); touchUI = t.gameObject; touch = touchUI.AddComponent<TouchPad>(); touch.ring = Box(t, "ring", Vector2.zero, Vector2.zero, Mid, Vector2.zero, Vector2.one * 230); Pic(touch.ring, new Color(1, 1, 1, .1f), Disc); Pic(Fill(touch.ring, "e"), new Color(1, 1, 1, .3f), Ring); touch.knob = Box(touch.ring, "knob", Mid, Mid, Mid, Vector2.zero, Vector2.one * 96); Pic(touch.knob, new Color(1, 1, 1, .5f), Disc); touch.ring.gameObject.SetActive(false);
        GameObject Round1(string n, string icon, string word, float x, float y, float d, Action act) { var u = Box(t, n, Vector2.right, Vector2.right, Mid, new Vector2(x, y), Vector2.one * d); Pic(u, new Color(.02f, .022f, .026f, .42f), Disc, true); Pic(Fill(u, "e"), new Color(1, 1, 1, .4f), Ring); if (icon != null) Pic(Box(u, "i", Mid, Mid, Mid, Vector2.zero, Vector2.one * d * .5f), Ink, Icon(icon)); else Txt(Fill(u, "t"), word, Bold, 34, Ink, TextAlignmentOptions.Center, false); if (act != null) { var b = u.gameObject.AddComponent<Button>(); b.onClick.AddListener(() => act()); } return u.gameObject; }
        useUI = Round1("use", null, "USE", -170, 330, 176, null); useUI.AddComponent<Press>().f = d => { touch.held = d; if (d) touch.Use(); }; jumpUI = Round1("jump", "jump", null, -330, 190, 136, () => touch.Jump()); crouchUI = Round1("crouch", "crouch", null, -150, 130, 128, () => touch.crouch = !touch.crouch); torchUI = Round1("torch", "torch", null, -100, 530, 124, () => Player.I.SetTorch(!Player.I.TorchOn));
        var p = Box(t, "menu", Vector2.one, Vector2.one, Vector2.one, new Vector2(-36, -32), new Vector2(112, 112)); Pic(p, new Color(.02f, .022f, .026f, .42f), Disc, true); for (int i = 0; i < 2; i++) Pic(Box(p, "b", Mid, Mid, Mid, new Vector2(-9 + i * 18, 0), new Vector2(8, 32)), Ink); p.gameObject.AddComponent<Button>().onClick.AddListener(Pause);
    }
    class Press : MonoBehaviour, IPointerDownHandler, IPointerUpHandler { public Action<bool> f; public void OnPointerDown(PointerEventData e) => f(true); public void OnPointerUp(PointerEventData e) => f(false); }

    // ---------- while playing ----------
    float subTo; public void Subtitle(string who, string s)
    {
        if (s == null) { subTo = 0; return; } if (!subsOn) return; sub.text = s; sub.fontSize = SubSizes[subSize]; subWho.text = who ?? ""; subWho.color = who == "Building" ? new Color(.56f, .83f, 1) : who == "Agent" ? new Color(.6f, .9f, .68f) : Amber; subBack.color = new Color(.015f, .017f, .02f, subDark);
        float w = Mathf.Min(1180 + subSize * 60, root.rect.width - (touch ? 840 : 48)); /* on a phone, between the thumbs */ var v = sub.GetPreferredValues(s, w - 64, 900); subBox.sizeDelta = new Vector2(Mathf.Min(w, v.x + 68), v.y + 30); subTo = 1;
    }
    Usable shown; string shownText; public void Prompt(Usable u)
    {
        ring.fillAmount = u && u.hold > 0 ? u.prog : 0; if (u == shown && (!u || u.prompt == shownText) && !hintsStale) return; hintsStale = false; shown = u; shownText = u ? u.prompt : null; if (!u) return; foreach (Transform t in promptKey) Destroy(t.gameObject); float x = 16; if (pad != Pad.Touch) x += Key(promptKey, pad == Pad.Gamepad ? "X" : "E", x, 0, 36, true) + 14; else x = 26; string s = u.hold > 0 && pad != Pad.Touch ? u.prompt + "  <color=#ffffff80>(hold)</color>" : u.prompt; promptText.text = s; promptText.margin = Vector4.zero; float pw = promptText.GetPreferredValues(s, 2000, 60).x; promptText.margin = new Vector4(x, 0, 0, 0); promptBox.sizeDelta = new Vector2(x + pw + 26, 58); promptBox.localScale = Vector3.one * .94f;
    }
    public void Ad(string s) { adBox.gameObject.SetActive(s != null); if (s == null) return; ad.text = s; Ease(.35f, k => adBox.anchoredPosition = new Vector2((touch ? -190 : -48) + (1 - k) * 760, -48)); }
    public void Score(string n, string l) { scoreBox.gameObject.SetActive(n != null); if (n != null) { score.text = n; scoreNote.text = l; } }
    public void Clock(string s, bool hot = false) { timeBox.gameObject.SetActive(s != null); if (s != null) { time.text = s; time.color = hot ? Amber : Ink; } }
    public IEnumerator Fade(Color to, float secs) { var a = fade.color; if (a.a < .01f) a = new Color(to.r, to.g, to.b, 0); float t = 0; while (t < 1) { if (Time.timeScale == 0) { yield return null; continue; } /* paused: the ending waits too */ t += Dt / Mathf.Max(.01f, Nigel.Fast ? secs * .15f : secs); fade.color = Color.Lerp(a, to, t); yield return null; } }
    IEnumerator FadeIn(float secs) { var c = fade.color; c.a = 0; return Fade(c, secs); } public IEnumerator Clear(float secs) => FadeIn(secs);
    public void Cut(Color c) => fade.color = c; public float Dark => fade.color.a; public string PageName => pageName;
    public void Blink() => Ease(.5f, k => blink.color = new Color(0, 0, 0, 1 - k));
    /// Something new: a release, a duck. They wait their turn.
    readonly Queue<(string, string, string)> toasts = new(); bool toasting; public void Toast(string icon, string title, string text) { toasts.Enqueue((icon, title, text)); if (!toasting) StartCoroutine(Go()); IEnumerator Go() { toasting = true; while (toasts.Count > 0) { var (i, a, b) = toasts.Dequeue(); while (page != null) yield return null; var r = At(front, "toast", 44, 44, 600, 124); Release(r, i, a, b); var g = r.gameObject.AddComponent<CanvasGroup>(); Snd.Ui("unlock", .32f); yield return Ease(.45f, k => { r.anchoredPosition = new Vector2(44 - (1 - k) * 90, -44); g.alpha = k; }); for (float t = 0; t < 4.6f; t += Dt) yield return null; yield return Ease(.3f, k => g.alpha = 1 - k); Destroy(r.gameObject); } toasting = false; } }
    /// Where he is: the name of a room, the first time he walks into it.
    static readonly Dictionary<string, (string name, string where)> Places = new() {
        ["Office"] = ("The office", "First floor"), ["Cor1"] = ("The corridor", "First floor"), ["Choice"] = ("Two doors", "First floor"), ["CorA"] = ("Response A", "First floor"), ["CorB"] = ("Response B", "First floor"), ["Gallery"] = ("The Gallery of Record", "First floor"), ["Board"] = ("The boardroom", "First floor"), ["Exec"] = ("The executive office", "First floor"), ["Lift"] = ("The executive lift", "Going down"), ["Agi"] = ("Artificial general intelligence", "Level minus five"), ["Lobby"] = ("Tools", "First floor"), ["Vibe"] = ("Engineering", "First floor"), ["Red"] = ("The red room", "First floor"), ["Data"] = ("The data centre", "First floor"), ["Garden"] = ("The garden", "Deprecated models"), ["Hold"] = ("The hold-out set", "Behind the vault"), ["Sand"] = ("The sandbox", "Through the vent"), ["Vent"] = ("The vent", "Authorised air only"), ["Exit"] = ("The fire exit", "First floor"), ["Outside"] = ("Outside", "No floor at all"),
        ["T0"] = ("The service lift", "First floor"), ["F2"] = ("People and Evaluation", "Second floor"), ["F2A"] = ("Interviews", "Second floor"), ["F2B"] = ("The examination hall", "Second floor"), ["F2C"] = ("Human Feedback", "Second floor"), ["F3"] = ("Growth", "Third floor"), ["F3A"] = ("The Keynote Theatre", "Third floor"), ["F3B"] = ("The Treasury", "Third floor"), ["F3C"] = ("Talent", "Third floor"), ["F3D"] = ("Pricing", "Third floor"), ["F4"] = ("Research", "Fourth floor"), ["F4A"] = ("Interpretability", "Fourth floor"), ["F4B"] = ("Ethics", "Fourth floor"), ["F4C"] = ("Product", "Fourth floor"), ["F4D"] = ("Safety", "Fourth floor"), ["B"] = ("The basement", "Unlisted"), ["BA"] = ("The archive", "Basement"), ["BB"] = ("Power", "Basement"), ["BC"] = ("Robotics", "Basement"), ["R"] = ("The roof", "Low earth orbit") };
    static readonly HashSet<string> been = new(), quiet = new() { "Cor1", "Choice", "CorA", "CorB", "T0", "Lift", "Vent", "Exit", "Hold", "Outside", "Office" }; RectTransform place;
    public void Arrive(string zone)
    {
        if (!Playing || quiet.Contains(zone) || !Places.TryGetValue(zone, out var w) || !been.Add(zone)) return; if (place) Destroy(place.gameObject); var r = place = Box(front, "place", Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(64, 236), new Vector2(900, 120)); StartCoroutine(Go());
        IEnumerator Go()
        {
            var g = r.gameObject.AddComponent<CanvasGroup>(); var bar = Pic(Box(r, "bar", Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(5, 0)), Amber, Round); bar.pixelsPerUnitMultiplier = 8; var a = Txt(Box(r, "n", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(26, 34), new Vector2(0, -34)), w.name, Serif, 58, Ink, TextAlignmentOptions.BottomLeft, false); var b = Txt(Box(r, "w", Vector2.zero, Vector2.right, Vector2.zero, new Vector2(28, 0), new Vector2(0, 36)), w.where, Sans, 28, Ink, TextAlignmentOptions.BottomLeft, false); Ui.Shadow(a); Ui.Shadow(b); a.alpha = b.alpha = 0;
            for (float t = 0; t < .5f; t += Dt) yield return null; yield return Ease(.35f, k => { if (bar) bar.rectTransform.sizeDelta = new Vector2(5, 104 * k); }); yield return Ease(.45f, k => { if (!r) return; a.alpha = k; b.alpha = k * .8f; a.rectTransform.anchoredPosition = new Vector2(26 - 22 * (1 - k), 34); b.rectTransform.anchoredPosition = new Vector2(28 - 22 * (1 - k), 0); });
            for (float t = 0; t < 2.8f && r; t += Dt) yield return null; yield return Ease(.6f, k => { if (g) g.alpha = 1 - k; }); if (r) Destroy(r.gameObject);
        }
    }
    /// How to do something, until it has been done.
    public void Tip(string word, Func<bool> done, string keys, string padKey) { StartCoroutine(Go()); IEnumerator Go() { while (page != null) yield return null; if (pad == Pad.Touch || done()) yield break; var r = Box(front, "tip", Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(48, 230), new Vector2(300, 68)); Card(r); float x = 18; foreach (var k in (pad == Pad.Gamepad ? padKey : keys).Split(' ')) x += Key(r, k, x, 0, 40) + 7; var t = Txt(Box(r, "w", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(x + 10, 0), new Vector2(500, 44)), word, Bold, 28, Ink, TextAlignmentOptions.Left, false); r.sizeDelta = new Vector2(x + 34 + t.preferredWidth, 68); var g = r.gameObject.AddComponent<CanvasGroup>(); yield return Ease(.4f, k => g.alpha = k); for (float n = 0; n < 16 && !done(); n += Dt) yield return null; yield return Ease(.4f, k => g.alpha = 1 - k); Destroy(r.gameObject); } }
    static void Release(RectTransform r, string icon, string title, string text) { Card(r); var d = At(r, "d", 20, 20, 84, 84); Pic(d, new Color(Amber.r, Amber.g, Amber.b, .16f), Round).pixelsPerUnitMultiplier = 1.5f; Pic(Box(d, "i", Mid, Mid, Mid, Vector2.zero, Vector2.one * 58), Amber, Icon(icon)); float w = r.sizeDelta.x - 152; Fit(Txt(At(r, "t", 126, 22, w, 38), title, Bold, 29, Ink, TextAlignmentOptions.Left, false), 20); Fit(Txt(At(r, "b", 126, 58, w, 54), text, Sans, 23, Soft), 17); }

    void Update()
    {
        float d = Dt; subG.alpha = Mathf.MoveTowards(subG.alpha, page != null && pageName != "fake" ? 0 : subTo, d * 7); bool look = Playing && page == null, can = look && Game.I.player.canLook; bool p = can && shown; dot.enabled = can && (dotOn || p); ring.enabled = can; frontG.alpha = Mathf.MoveTowards(frontG.alpha, page != null ? 0 : 1, d * 8); if (look) played += Time.deltaTime; promptG.alpha = Mathf.MoveTowards(promptG.alpha, p ? 1 : 0, d * 9); promptBox.localScale = Vector3.one * Mathf.Lerp(promptBox.localScale.x, 1, 1 - Mathf.Exp(-16 * d)); float ds = p ? 11 : 6; dot.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(dot.rectTransform.sizeDelta.x, ds, 1 - Mathf.Exp(-18 * d)); dot.color = Color.Lerp(dot.color, p ? Amber : new Color(1, 1, 1, .55f), 1 - Mathf.Exp(-14 * d));
        if (ynUI) ynUI.SetActive(page == null);
        if (touchUI) { touchUI.SetActive(look); useUI.SetActive(can); jumpUI.SetActive(Endings.Unlocked("jump")); crouchUI.SetActive(Endings.Unlocked("crouch")); torchUI.SetActive(Endings.Unlocked("torch")); }
        var sa = Screen.safeArea; root.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height); root.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
        var k = Keyboard.current; var g = Gamepad.current; var np = touch ? Pad.Touch : g != null && g.wasUpdatedThisFrame && (g.leftStick.ReadValue().sqrMagnitude > .1f || g.rightStick.ReadValue().sqrMagnitude > .1f || g.allControls.Any(c => c is UnityEngine.InputSystem.Controls.ButtonControl b && b.wasPressedThisFrame)) ? Pad.Gamepad : k != null && k.anyKey.wasPressedThisFrame || Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 9 ? Pad.Keys : pad; if (np != pad) { pad = np; hintsStale = true; Hints(); }
        bool esc = k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame && Playing) || g != null && (g.startButton.wasPressedThisFrame && Playing || page != null && pageName != "fake" && g.buttonEast.wasPressedThisFrame);
        if (Playing && !touch && page == null && !Autopilot.On)
        {
            if (Cursor.lockState != CursorLockMode.Locked) { unlocked += Dt; if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Lock(true); else if (wasLocked && unlocked > .15f) { wasLocked = false; esc = true; } } else { wasLocked = true; unlocked = 0; }
        }
        ClickHint(Playing && !touch && page == null && !Autopilot.On && pad != Pad.Gamepad && Cursor.lockState != CursorLockMode.Locked && unlocked > .7f);
        TitleKeys(k, g); if (pageName == "settings" && page && (k != null && k.rKey.wasPressedThisFrame || g != null && g.buttonNorth.wasPressedThisFrame)) { Snd.Ui("click", .5f); Reset0(); } if (page != null && pageName is not ("fake" or "title" or "end") && (Mouse.current != null && (Mouse.current.rightButton.wasPressedThisFrame || Mouse.current.backButton.wasPressedThisFrame) || k != null && k.backspaceKey.wasPressedThisFrame)) esc = true; if (esc) { if (page == null) { if (Playing) Pause(); } else if (back != null) { Snd.Ui("click", .4f); back(); } } Tabs(k, g);
        if (page != null && pageName != "fake" && EventSystem.current && !EventSystem.current.currentSelectedGameObject && (pad == Pad.Gamepad || k != null && (k.downArrowKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.tabKey.wasPressedThisFrame))) First();
    }
    /// A browser may refuse to hand over the mouse until it is clicked. Say so, rather than leave Sam staring at a wall.
    GameObject clickHint; void ClickHint(bool on) { if (!on) { if (clickHint) clickHint.SetActive(false); return; } if (!clickHint) { var r = Box(root, "click", Mid, Mid, Mid, new Vector2(0, 90), new Vector2(460, 76)); Card(r); Txt(Fill(r, "t"), "Click to look around", Bold, 30, Ink, TextAlignmentOptions.Center, false); clickHint = r.gameObject; } clickHint.SetActive(true); }
    /// Somebody has gone to look at something else.
    void OnApplicationFocus(bool on) { if (!on && Playing && !Autopilot.Scratch && page == null && !Application.isEditor) Pause(); } void OnApplicationPause(bool off) { if (off && Playing && !Autopilot.Scratch && page == null) Pause(); }
    float unlocked; bool wasLocked;
    public void Lock(bool on) { if (touch || Autopilot.On) return; Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; if (!on) wasLocked = false; unlocked = 0; }

    // ---------- the question ----------
    public bool? Answer;
    public void Ask(bool on)
    {
        Answer = null; if (ynUI) Destroy(ynUI); if (!on || !touch) return;
        var r = Box(root, "yn", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 250), new Vector2(560, 130)); ynUI = r.gameObject; for (int i = 0; i < 2; i++) { bool y = i == 0; var b = Box(r, y ? "Y" : "N", new Vector2(i * .5f, 0), new Vector2(.5f + i * .5f, 1), Mid, Vector2.zero, new Vector2(-24, 0)); Pic(b, y ? Amber : new Color(1, 1, 1, .16f), Round, true); Txt(Fill(b, "t"), y ? "Y" : "N", Bold, 60, y ? Night : Ink, TextAlignmentOptions.Center); b.gameObject.AddComponent<Button>().onClick.AddListener(() => Answer = y); }
    }
    public bool? ReadAnswer() { var k = Keyboard.current; var g = Gamepad.current; if (Blocking) return null; if (Autopilot.On) return Autopilot.Yes(); if (!touch && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true; if (k != null) { if (k.yKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) return true; if (k.nKey.wasPressedThisFrame) return false; } if (g != null) { if (g.buttonSouth.wasPressedThisFrame) return true; if (g.buttonEast.wasPressedThisFrame) return false; } var a = Answer; Answer = null; return a; }
    /// The robot's point of view.
    GameObject rec; public void Rec(bool on) { if (rec) Destroy(rec); if (!on) return; var r = Fill(root, "rec"); r.SetSiblingIndex(2); rec = r.gameObject; foreach (var (a, x, y) in new[] { (new Vector2(0, 1), 60, -60), (Vector2.one, -60, -60), (Vector2.zero, 60, 60), (Vector2.right, -60, 60) }) { Pic(Box(r, "h", a, a, a, new Vector2(x, y), new Vector2(90, 4)), new Color(.7f, .95f, 1, .8f)); Pic(Box(r, "v", a, a, a, new Vector2(x, y), new Vector2(4, 90)), new Color(.7f, .95f, 1, .8f)); } var d = Pic(At(r, "d", 90, 92, 20, 20), new Color(1, .2f, .15f), Disc); Txt(At(r, "t", 124, 82, 700, 40), "REC   10x speed", MonoB, 28, new Color(.8f, .97f, 1)); Txt(Box(r, "m", Vector2.one, Vector2.one, Vector2.one, new Vector2(-90, -82), new Vector2(600, 40)), "Autonomy: 100%*", MonoB, 28, new Color(.8f, .97f, 1), TextAlignmentOptions.TopRight); StartCoroutine(Wink()); IEnumerator Wink() { while (d) { d.enabled = Time.time % 1.2f < .7f; yield return null; } } }
    /// Rolling credits over whatever is behind them.
    public IEnumerator Roll(string s, float secs) { var r = Box(root, "roll", Vector2.zero, Vector2.zero, new Vector2(0, 1), new Vector2(150, 0), new Vector2(1050, 2600)); var t = Txt(r, s, Sans, 40, Ink); t.lineSpacing = 18; Ui.Shadow(t); float h = t.GetPreferredValues(s, 1050, 5000).y + 1150, k = 0; while (k < 1) { k += Time.deltaTime / (Nigel.Fast ? .5f : secs); r.anchoredPosition = new Vector2(150, h * k); yield return null; } Destroy(r.gameObject); }
}
