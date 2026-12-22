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
/// Every word and button on the glass. Built in code: there are no prefabs to lose.
public class Hud : MonoBehaviour
{
    public static Hud I; public TouchPad touch; public bool Blocking => page != null; public bool Playing;
    public static readonly Color Ink = new(.93f, .91f, .86f), Dim = new(.93f, .91f, .86f, .62f), Amber = new(1, .71f, .3f), Night = new(.035f, .04f, .045f);
    RectTransform root, page, subBox, adBox, scoreBox; TMP_Text sub, prompt, score, scoreNote, ad, yn; Image fade, dot; CanvasGroup subG; bool subsOn = true; string pageName; Vector2 lastSize; GameObject touchUI, useUI, ynUI, shade;
    static float Dt => Autopilot.Has("-film") ? Time.deltaTime : Time.unscaledDeltaTime;   // menus move while the game is paused; films keep film time
    static readonly Dictionary<string, TMP_FontAsset> F = new();
    public static TMP_FontAsset Font(string n) => F.TryGetValue(n, out var f) && f ? f : F[n] = Resources.Load<TMP_FontAsset>("Fonts/" + n);
    const string Serif = "YoungSerif-Regular", Sans = "Archivo-Medium", Bold = "Archivo-ExtraBold", Mono = "IBMPlexMono-Regular";

    // ---------- building blocks ----------
    static RectTransform Box(Transform p, string n, Vector2 min, Vector2 max, Vector2 pivot, Vector2 pos, Vector2 size) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(p, false); r.anchorMin = min; r.anchorMax = max; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size; return r; }
    static RectTransform Fill(Transform p, string n) => Box(p, n, Vector2.zero, Vector2.one, Vector2.one / 2, Vector2.zero, Vector2.zero);
    static Image Pic(RectTransform r, Color c, bool hit = false) { var i = r.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = hit; return i; }
    static TMP_Text Txt(RectTransform r, string s, string font, float size, Color c, TextAlignmentOptions a = TextAlignmentOptions.TopLeft) { var t = r.gameObject.AddComponent<TextMeshProUGUI>(); t.font = Font(font); t.text = s; t.fontSize = size; t.color = c; t.alignment = a; t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.Normal; return t; }
    Button Btn(RectTransform r, Action act)
    {
        var b = r.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; var g = r.gameObject.AddComponent<Graphic0>(); g.raycastTarget = true; var h = r.gameObject.AddComponent<Hover>(); h.t = r.GetComponentInChildren<TMP_Text>(); h.b = b; b.onClick.AddListener(() => { Snd.Play("click", .5f); act(); }); return b;
    }
    /// An invisible thing to click on.
    class Graphic0 : MaskableGraphic { protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear(); }
    class Hover : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
    {
        public TMP_Text t; public Button b; bool on; float k; Vector4 m; Color c0; void Start() { if (t) { m = t.margin; c0 = t.color; } }
        public void OnPointerEnter(PointerEventData e) { if (b.interactable) EventSystem.current.SetSelectedGameObject(gameObject); }
        public void OnSelect(BaseEventData e) => on = true; public void OnDeselect(BaseEventData e) => on = false;
        void Update() { if (!t) return; k = Mathf.MoveTowards(k, on && b.interactable ? 1 : 0, Dt * 8); t.color = b.interactable ? Color.Lerp(c0, Amber, k) : new Color(1, 1, 1, .28f); t.margin = m + new Vector4(k * 14, 0, 0, 0); }
    }
    void Awake()
    {
        foreach (var n in new[] { Serif, Sans, Bold, Mono, "IBMPlexMono-Medium", "Caveat-Bold" }) MaterialReferenceManager.AddFontAsset(Font(n));   // so that <font="..."> works in any text
        I = this; subsOn = PlayerPrefs.GetInt("subs", 1) > 0; Player.Sens = PlayerPrefs.GetFloat("sens", 1); Player.Invert = PlayerPrefs.GetInt("inv", 0) > 0; AudioListener.volume = PlayerPrefs.GetFloat("vol", 1); if (!Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer) QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("q", 1));
        var g = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; var s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; root = Fill(g.transform, "safe");
        if (!EventSystem.current) new GameObject("events", typeof(EventSystem), typeof(InputSystemUIInputModule));
        fade = Pic(Fill(root, "fade"), Color.black); Bleed(fade.rectTransform);
        dot = Pic(Box(root, "dot", Vector2.one / 2, Vector2.one / 2, Vector2.one / 2, Vector2.zero, new Vector2(5, 5)), new Color(1, 1, 1, .55f));
        prompt = Txt(Box(root, "prompt", Vector2.one / 2, Vector2.one / 2, new Vector2(.5f, 1), new Vector2(0, -26), new Vector2(900, 60)), "", Bold, 30, Ink, TextAlignmentOptions.Top); Shadow(prompt);
        adBox = Box(root, "ad", new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-48, -48), new Vector2(520, 176)); Pic(adBox, new Color(.95f, .93f, .88f)); ad = Txt(Fill(adBox, "t"), "", Serif, 34, new Color(.1f, .1f, .1f), TextAlignmentOptions.Left); ad.margin = new Vector4(30, 18, 30, 18); adBox.gameObject.SetActive(false);
        scoreBox = Box(root, "score", new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -60), new Vector2(1200, 200)); score = Txt(Fill(scoreBox, "n"), "", Mono, 96, Amber, TextAlignmentOptions.Top); score.font = Font("IBMPlexMono-Medium"); scoreNote = Txt(Box(scoreBox, "l", new Vector2(0, 0), new Vector2(1, 0), new Vector2(.5f, 0), new Vector2(0, 20), new Vector2(0, 44)), "", Sans, 28, Dim, TextAlignmentOptions.Top); scoreBox.gameObject.SetActive(false);
        subBox = Box(root, "subs", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 74), new Vector2(1180, 120)); subG = subBox.gameObject.AddComponent<CanvasGroup>(); subG.alpha = 0; subG.blocksRaycasts = false; Pic(subBox, new Color(.02f, .02f, .025f, .66f)); sub = Txt(Fill(subBox, "t"), "", Sans, 36, Ink, TextAlignmentOptions.Center); sub.margin = new Vector4(34, 12, 34, 14); sub.lineSpacing = -4;
        BuildTouch();
    }
    static void Bleed(RectTransform r) { r.offsetMin = new Vector2(-600, -600); r.offsetMax = new Vector2(600, 600); }
    static void Shadow(TMP_Text t) { t.outlineWidth = 0; var m = t.fontMaterial; m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, .85f)); m.SetFloat("_UnderlayOffsetX", 0); m.SetFloat("_UnderlayOffsetY", -.35f); m.SetFloat("_UnderlayDilate", .3f); m.SetFloat("_UnderlaySoftness", .5f); }
    void BuildTouch()
    {
        touch = null; if (!(Application.isMobilePlatform || Autopilot.Has("-touch"))) return;
        var t = Fill(root, "touch"); touchUI = t.gameObject; touch = touchUI.AddComponent<TouchPad>();
        touch.ring = Box(t, "ring", Vector2.zero, Vector2.zero, Vector2.one / 2, Vector2.zero, new Vector2(230, 230)); Pic(touch.ring, new Color(1, 1, 1, .13f)).sprite = Disc(); touch.knob = Box(touch.ring, "knob", Vector2.one / 2, Vector2.one / 2, Vector2.one / 2, Vector2.zero, new Vector2(96, 96)); Pic(touch.knob, new Color(1, 1, 1, .45f)).sprite = Disc(); touch.ring.gameObject.SetActive(false);
        var u = Box(t, "use", new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-70, 230), new Vector2(170, 170)); useUI = u.gameObject; var ui = Pic(u, new Color(1, 1, 1, .16f), true); ui.sprite = Disc(); Txt(Fill(u, "t"), "USE", Bold, 36, Ink, TextAlignmentOptions.Center); var b = u.gameObject.AddComponent<Button>(); b.onClick.AddListener(() => touch.Use());
        var p = Box(t, "menu", new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -36), new Vector2(150, 72)); Pic(Fill(p, "bg"), new Color(.02f, .02f, .025f, .45f)); Txt(Fill(p, "t"), "MENU", Bold, 28, Ink, TextAlignmentOptions.Center); Btn(p, () => Pause());
    }
    static Sprite disc; static Sprite Disc() { if (disc) return disc; var t = new Texture2D(128, 128); for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++) t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(63 - new Vector2(x - 63.5f, y - 63.5f).magnitude))); t.Apply(); return disc = Sprite.Create(t, new Rect(0, 0, 128, 128), Vector2.one / 2); }

    // ---------- while playing ----------
    public void Subtitle(string who, string s)
    {
        if (s == null) { subTo = 0; return; }
        if (!subsOn) return; sub.text = who == "NIGEL" ? s : $"<color=#{(who == "SYSTEM" ? "8fd3ff" : "ffb74d")}>{(who == "SYSTEM" ? "Building" : "Agent")}:</color> {s}"; sub.rectTransform.sizeDelta = Vector2.zero; float w = Mathf.Min(1180, root.rect.width - 48); var v = sub.GetPreferredValues(sub.text, w - 68, 600); subBox.sizeDelta = new Vector2(Mathf.Min(w, v.x + 72), v.y + 30); subTo = 1;
    }
    float subTo;
    public void Prompt(string s) { bool on = !string.IsNullOrEmpty(s); prompt.text = on ? (touch || Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame ? s : $"<color=#ffb74d>E</color>  {s}") : ""; dot.rectTransform.sizeDelta = Vector2.one * (on ? 10 : 5); dot.color = on ? Amber : new Color(1, 1, 1, .5f); }
    public void Ad(string s) { adBox.gameObject.SetActive(s != null); if (s != null) ad.text = s; }
    public void Score(string n, string l) { scoreBox.gameObject.SetActive(n != null); if (n != null) { score.text = n; scoreNote.text = l; } }
    public IEnumerator Fade(Color to, float secs) { var a = fade.color; if (a.a < .01f) a = new Color(to.r, to.g, to.b, 0); float t = 0; while (t < 1) { t += Dt / Mathf.Max(.01f, Nigel.Fast ? secs * .15f : secs); fade.color = Color.Lerp(a, to, t); yield return null; } }
    public IEnumerator Clear(float secs) { var c = fade.color; c.a = 0; return Fade(c, secs); }
    public void Cut(Color c) => fade.color = c;
    void Update()
    {
        subG.alpha = Mathf.MoveTowards(subG.alpha, page != null && pageName != "fake" ? 0 : subTo, Dt * 7); bool look = Playing && page == null; dot.enabled = look && Game.I.player.canLook; prompt.enabled = look; if (touchUI) { touchUI.SetActive(look); useUI.SetActive(Game.I.player.canLook); }
        var sa = Screen.safeArea; root.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height); root.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
        var k = Keyboard.current; var g = Gamepad.current; bool esc = k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame) || g != null && g.startButton.wasPressedThisFrame;
        if (Playing && !touch && page == null && !Autopilot.On)
        {
            if (Cursor.lockState != CursorLockMode.Locked) { unlocked += Dt; if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Lock(true); else if (wasLocked && unlocked > .15f) { wasLocked = false; esc = true; } } else { wasLocked = true; unlocked = 0; }
        }
        TitleKeys(k, g);
        if (esc && Playing) { if (page == null) Pause(); else if (pageName == "pause") Resume(); }
        if (page != null && pageName != "fake" && EventSystem.current && !EventSystem.current.currentSelectedGameObject && (g != null || k != null && (k.downArrowKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.tabKey.wasPressedThisFrame))) { var b = page.GetComponentInChildren<Button>(); if (b) EventSystem.current.SetSelectedGameObject(b.gameObject); }
    }
    float unlocked; bool wasLocked;
    public void Lock(bool on) { if (touch || Autopilot.On) return; Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; if (!on) wasLocked = false; unlocked = 0; }

    // ---------- the question ----------
    public bool? Answer; 
    public void Ask(bool on)
    {
        Answer = null; if (ynUI) Destroy(ynUI); if (!on || !touch) return;
        var r = Box(root, "yn", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 250), new Vector2(560, 130)); ynUI = r.gameObject; for (int i = 0; i < 2; i++) { bool y = i == 0; var b = Box(r, y ? "Y" : "N", new Vector2(i * .5f, 0), new Vector2(.5f + i * .5f, 1), Vector2.one / 2, Vector2.zero, new Vector2(-24, 0)); Pic(b, y ? new Color(1, .71f, .3f, .92f) : new Color(1, 1, 1, .16f), true); Txt(Fill(b, "t"), y ? "Y" : "N", Bold, 60, y ? Night : Ink, TextAlignmentOptions.Center); b.gameObject.AddComponent<Button>().onClick.AddListener(() => Answer = y); }
    }
    public bool? ReadAnswer() { var k = Keyboard.current; var g = Gamepad.current; if (Blocking) return null; if (Autopilot.On) return Autopilot.Yes(); if (k != null) { if (k.yKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) return true; if (k.nKey.wasPressedThisFrame) return false; } if (g != null) { if (g.buttonSouth.wasPressedThisFrame) return true; if (g.buttonEast.wasPressedThisFrame) return false; } var a = Answer; Answer = null; return a; }

    // ---------- pages ----------
    RectTransform Page(string n, float dark = .8f) { if (page) Destroy(page.gameObject); pageName = n; page = Fill(root, n); if (dark > 0) { var s = Fill(page, "shade"); Bleed(s); Pic(s, new Color(Night.r, Night.g, Night.b, dark), true); } Lock(false); if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null); return page; }
    public void Close() { if (page) Destroy(page.gameObject); page = null; pageName = null; }
    float y0; Button Item(string s, Action a, float size = 44, float h = 72, float x = 130) { var r = Box(page, s, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, y0), new Vector2(900, h)); Txt(Fill(r, "t"), s, Sans, size, Ink, TextAlignmentOptions.Left); y0 -= h; return Btn(r, a); }
    void Head(string s, float size = 92) { Txt(Box(page, "head", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(130, -110), new Vector2(1500, 140)), s, Serif, size, Ink); }
    static bool CanQuit => !Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer;
    // The title gets itself wrong first. Everybody does.
    static readonly string[] Slips = { "mistkaes.", "misteaks.", "mitsakes.", "mistakse." }; static readonly string[] Begins = { "Begin", "Begin anyway", "Begin, but with feeling", "Begin (recommended)", "Begin. It's the only button that matters", "You're absolutely right. Begin" };
    static bool typed; int noes; TMP_Text beginText;
    static string BeginLabel(int n) => touchy ? Begins[n] : $"<font=\"IBMPlexMono-Medium\"><color=#ffb74d>Y</color></font>  {Begins[n]}"; static bool touchy;
    public void Title()
    {
        Endings.Tell(); Playing = false; touchy = touch; noes = 0; var p = Page("title", 0); var g = Fill(p, "g"); g.anchorMax = new Vector2(.7f, 1); g.offsetMin = new Vector2(-600, -600); g.offsetMax = new Vector2(0, 600); Pic(g, new Color(.012f, .014f, .02f, .82f)).sprite = Ramp();
        var t = Txt(Box(p, "t", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(120, -120), new Vector2(1300, 440)), "", Serif, 196, Ink); t.lineSpacing = -34; t.textWrappingMode = TextWrappingModes.NoWrap;
        y0 = -590; int n = Endings.Count; float lh = touch ? 76 : 60; var b = Item(BeginLabel(0), Start0, 54, 88); beginText = b.GetComponentInChildren<TMP_Text>(); y0 -= 10; if (Endings.Runs > 0) Item("Prologue", () => { Close(); Game.I.story.Begin(true); }, touch ? 42 : 38, lh);
        Item(n == 0 ? "Evaluation report" : $"Evaluation report  <color=#ffb74d>{n}/14</color>", () => Report(Title), touch ? 42 : 38, lh); Item("Settings", () => Settings(Title), touch ? 42 : 38, lh); Item("Credits", () => Credits(Title), touch ? 42 : 38, lh); if (CanQuit) Item("Quit", Application.Quit, touch ? 42 : 38, lh);
        Txt(Box(p, "f", new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-60, 44), new Vector2(900, 40)), "Best with headphones", Sans, 26, Dim, TextAlignmentOptions.BottomRight);
        if (typed) t.text = "Make no\nmistakes."; else { typed = true; StartCoroutine(TypeTitle(t)); }
    }
    void Start0() { Close(); Game.I.story.Begin(Endings.Runs == 0); }
    IEnumerator TypeTitle(TMP_Text t)
    {
        const string cur = "<color=#ffb74d>|</color>", good = "Make no\nmistakes."; string bad = "Make no\n" + Slips[Endings.Runs % Slips.Length]; int same = 0; while (same < bad.Length && bad[same] == good[same]) same++;
        IEnumerator Put(string s, float wait, bool snd = true) { if (!t) yield break; t.text = s + cur; if (snd) Snd.Play("key", .16f); yield return new WaitForSeconds(wait); }
        yield return Put("", 1.1f, false); for (int i = 1; i <= bad.Length; i++) yield return Put(bad[..i], UnityEngine.Random.Range(.05f, .13f), bad[i - 1] > ' ');
        yield return Put(bad, 1.25f, false); for (int i = bad.Length - 1; i >= same; i--) yield return Put(bad[..i], .075f);
        yield return Put(good[..same], .3f, false); for (int i = same + 1; i <= good.Length; i++) yield return Put(good[..i], UnityEngine.Random.Range(.08f, .16f)); for (int i = 0; i < 6; i++) { if (!t) yield break; t.text = good + (i % 2 == 0 ? cur : $"<alpha=#00>|"); yield return new WaitForSeconds(.45f); } if (t) t.text = good;
    }
    void TitleKeys(Keyboard k, Gamepad g)
    {
        if (pageName != "title") return; if (k != null && k.yKey.wasPressedThisFrame || g != null && g.startButton.wasPressedThisFrame) { Snd.Play("click", .5f); Start0(); return; }
        if (k != null && k.nKey.wasPressedThisFrame && beginText) { noes = noes % (Begins.Length - 1) + 1; beginText.text = BeginLabel(noes); Snd.Play("wrong", .35f); }
    }
    static Sprite ramp; static Sprite Ramp() { if (ramp) return ramp; var t = new Texture2D(64, 1) { wrapMode = TextureWrapMode.Clamp }; for (int x = 0; x < 64; x++) t.SetPixel(x, 0, new Color(1, 1, 1, Mathf.SmoothStep(1, 0, (x - 22) / 41f))); t.Apply(); return ramp = Sprite.Create(t, new Rect(0, 0, 64, 1), Vector2.one / 2); }
    public void Pause()
    {
        if (!Playing || page != null) return; Time.timeScale = 0; AudioListener.pause = true; Page("pause", .84f); Head("Paused"); y0 = -330; Item("Resume", Resume); Item("Start this run again", () => { Resume(); Game.Restart(true); }); Item($"Evaluation report  <color=#ffb74d>{Endings.Count}/14</color>", () => Report(Back)); Item("Settings", () => Settings(Back)); Item("Main menu", () => { Resume(); Game.Restart(false); });
        void Back() { page = null; Pause(); }
    }
    void Resume() { Time.timeScale = 1; AudioListener.pause = false; Close(); Lock(true); }
    void Row(string label, Func<string> val, Action next) { TMP_Text t = null; var b = Item(label, () => { next(); t.text = val(); PlayerPrefs.Save(); }, 40, 74); var r = (RectTransform)b.transform; r.sizeDelta = new Vector2(1100, 74); t = Txt(Box(r, "v", new Vector2(0, 0), new Vector2(1, 1), new Vector2(1, .5f), Vector2.zero, Vector2.zero), val(), Bold, 38, Amber, TextAlignmentOptions.Right); }
    void Settings(Action back)
    {
        Page("settings", .88f); Head("Settings"); y0 = -320;
        Row("Volume", () => $"{AudioListener.volume * 100:0}%", () => { AudioListener.volume = AudioListener.volume < .05f ? 1 : Mathf.Max(0, Mathf.Round(AudioListener.volume * 5 - 1) / 5); PlayerPrefs.SetFloat("vol", AudioListener.volume); });
        Row("Subtitles", () => subsOn ? "On" : "Off", () => { subsOn = !subsOn; PlayerPrefs.SetInt("subs", subsOn ? 1 : 0); });
        Row("Look speed", () => $"{Player.Sens:0.00}x", () => { Player.Sens = Player.Sens >= 2 ? .25f : Player.Sens + .25f; PlayerPrefs.SetFloat("sens", Player.Sens); });
        Row("Invert vertical look", () => Player.Invert ? "On" : "Off", () => { Player.Invert = !Player.Invert; PlayerPrefs.SetInt("inv", Player.Invert ? 1 : 0); });
        if (CanQuit) { Row("Graphics", () => QualitySettings.names[QualitySettings.GetQualityLevel()], () => { QualitySettings.SetQualityLevel(1 - QualitySettings.GetQualityLevel()); PlayerPrefs.SetInt("q", QualitySettings.GetQualityLevel()); }); Row("Full screen", () => Screen.fullScreen ? "On" : "Off", () => Screen.fullScreen = !Screen.fullScreen); }
        bool sure = false; Button w = null; w = Item("Forget every ending", () => { if (!sure) { sure = true; w.GetComponentInChildren<TMP_Text>().text = "Forget every ending? Press again to confirm"; } else { Endings.Wipe(); w.GetComponentInChildren<TMP_Text>().text = "Forgotten. You're brand new."; w.interactable = false; } }, 40, 74);
        y0 -= 24; Item("Back", () => back());
    }
    void Report(Action back)
    {
        var p = Page("report", .92f); Head("Evaluation report", 80); Txt(Box(p, "s", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(134, -226), new Vector2(1400, 50)), $"{Endings.Count} of 14 endings reached.  {(Endings.HoldOutOpen ? "The hold-out door is open." : $"The hold-out door opens at {Endings.Need}.")}", Sans, 32, Dim);
        for (int i = 0; i < 14; i++) { var e = Endings.All[i]; bool got = Endings.Got(e.id); var r = Box(p, e.id, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(130 + i % 2 * 840, -320 - i / 2 * 86), new Vector2(800, 80)); Txt(Box(r, "n", new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, .5f), Vector2.zero, new Vector2(70, 0)), $"{i + 1}", "IBMPlexMono-Medium", 32, got ? Amber : new Color(1, 1, 1, .4f), TextAlignmentOptions.TopLeft); Txt(Box(r, "t", new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, .5f), new Vector2(70, 0), new Vector2(-70, 0)), got ? $"{e.title}\n<size=25><color=#c9c5bbb0>{e.score}</color></size>" : $"<color=#ffffff70>Not reached</color>\n<size=25><color=#c9c5bbb0>{e.hint}</color></size>", Sans, 34, Ink); }
        y0 = -944; Item("Back", () => back());
    }
    public const string CreditText = "A parody. It isn't affiliated with, or endorsed by, any artificial intelligence company, or with The Stanley Parable, which it admires.\n\n<color=#ffb74d>Story, code and rooms</color>  written with an AI agent, which asked for permission\n<color=#ffb74d>Nigel, the building and the workforce</color>  synthetic voices made with Kokoro and Qwen3-TTS. They aren't anybody.\n<color=#ffb74d>Music</color>  generated with MiniMax-Music3\n<color=#ffb74d>Scanned objects, textures and skies</color>  Poly Haven, CC0\n<color=#ffb74d>Sam's body</color>  MakeHuman and MPFB, CC0\n<color=#ffb74d>Type</color>  Young Serif, Archivo, IBM Plex Mono and Caveat, SIL Open Font License\n<color=#ffb74d>Made with</color>  Unity and Blender\n\nThe lemon drizzle recipe is real.";
    void Credits(Action back) { var p = Page("credits", .92f); Head("Credits"); Txt(Box(p, "c", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(134, -300), new Vector2(1500, 560)), CreditText, Sans, 34, Ink).lineSpacing = 14; y0 = -920; Item("Back", () => back()); }

    /// The pause menu that is not a pause menu.
    TMP_Text fakeClock, fakeRes;
    public void FakePause(bool on) { if (!on) { Close(); return; } var p = Page("fake", .6f); Cursor.lockState = CursorLockMode.None; Head("Paused"); y0 = -330; var b = Item("Resume", () => { }); b.interactable = false; fakeRes = b.GetComponentInChildren<TMP_Text>(); foreach (var s in new[] { "Settings", "Sign another letter", "Quit" }) Item(s, () => Snd.Play("wrong", .5f)); fakeClock = Txt(Box(p, "clock", new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-130, -130), new Vector2(900, 240)), "", "IBMPlexMono-Medium", 64, Ink, TextAlignmentOptions.TopRight); }
    public void FakeClock(string s) { if (fakeClock) fakeClock.text = s; }

    public IEnumerator EndCard(string id)
    {
        var e = Endings.Get(id); bool fresh = !Endings.Got(id); Endings.Save(id); int n = Array.IndexOf(Endings.All, e) + 1; Playing = false; Snd.Loop(""); Score(null, null); Ad(null); var p = Page("end", 1); subTo = 0;
        var g = p.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; float wide = 1560;
        Txt(Box(p, "k", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 0), new Vector2(180, 196), new Vector2(wide, 50)), $"Ending {n} of 14", Sans, 36, Amber);
        Txt(Box(p, "t", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 0), new Vector2(172, 40), new Vector2(wide, 160)), e.title, Serif, 128, Ink, TextAlignmentOptions.BottomLeft).textWrappingMode = TextWrappingModes.NoWrap;
        Txt(Box(p, "b", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 1), new Vector2(180, 6), new Vector2(wide, 130)), e.note, Sans, 40, Ink); Txt(Box(p, "m", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 1), new Vector2(180, -136), new Vector2(wide, 50)), e.score, Mono, 32, Dim);
        for (int i = 0; i < 14; i++) Pic(Box(p, "d", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 1), new Vector2(180 + i * 40, -230), new Vector2(28, 6)), Endings.Got(Endings.All[i].id) ? (i == n - 1 ? Amber : Ink) : new Color(1, 1, 1, .18f));
        var tail = Txt(Box(p, "h", new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, 1), new Vector2(180, -262), new Vector2(wide, 90)), fresh && Endings.Count == Endings.Need ? "Something in the office has unlocked." : Endings.Count == 14 ? "That's all of them. You've generalised." : "", Sans, 32, Amber);
        Snd.Play("page", .7f); float t = 0; while (t < 1) { t += Dt * 1.2f; g.alpha = t; yield return null; }
        if (Autopilot.On) { yield return new WaitForSecondsRealtime(Nigel.Fast ? .3f : 3); yield break; }
        yield return new WaitForSecondsRealtime(1.6f); var go = Txt(Box(p, "go", new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-90, 70), new Vector2(900, 50)), touch ? "Tap to run again" : "Press any key to run again", Sans, 32, Dim, TextAlignmentOptions.BottomRight);
        while (!Any()) yield return null;
    }
    public static bool Any() { var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current; var t = Touchscreen.current; return k != null && k.anyKey.wasPressedThisFrame || m != null && m.leftButton.wasPressedThisFrame || g != null && (g.buttonSouth.wasPressedThisFrame || g.startButton.wasPressedThisFrame) || t != null && t.primaryTouch.press.wasPressedThisFrame; }
    /// Rolling credits over whatever is behind them.
    public IEnumerator Roll(string s, float secs) { var r = Box(root, "roll", new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 1), new Vector2(150, 0), new Vector2(1050, 2600)); var t = Txt(r, s, Sans, 40, Ink); t.lineSpacing = 18; Shadow(t); float h = t.GetPreferredValues(s, 1050, 5000).y + 1150, k = 0; while (k < 1) { k += Time.deltaTime / (Nigel.Fast ? .5f : secs); r.anchoredPosition = new Vector2(150, h * k); yield return null; } Destroy(r.gameObject); }
}
