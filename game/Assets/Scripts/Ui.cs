using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
/// The parts every screen is made from: shapes drawn in code, type, and controls that work the same with a mouse, keys, a gamepad or a thumb.
public static class Ui
{
    public static readonly Color Ink = new(.95f, .93f, .88f), Soft = new(.95f, .93f, .88f, .66f), Faint = new(.95f, .93f, .88f, .36f), Line = new(.95f, .93f, .88f, .14f), Amber = new(1, .71f, .3f), Night = new(.03f, .034f, .04f), Panel = new(.055f, .062f, .072f, .88f), Clear = new(0, 0, 0, 0);
    public const string Serif = "YoungSerif-Regular", Sans = "Archivo-Medium", Bold = "Archivo-ExtraBold", Mono = "IBMPlexMono-Regular", MonoB = "IBMPlexMono-Medium", Hand = "Caveat-Bold";
    static readonly Dictionary<string, TMP_FontAsset> F = new();
    public static TMP_FontAsset Font(string n) => F.TryGetValue(n, out var f) && f ? f : F[n] = Resources.Load<TMP_FontAsset>("Fonts/" + n);

    // ---------- shapes ----------
    static readonly Dictionary<string, Sprite> S = new();
    static Sprite Make(string k, int w, int h, int border, Func<float, float, float> a) { if (S.TryGetValue(k, out var s) && s) return s; var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = k }; var px = new Color32[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a(x + .5f, y + .5f)) * 255)); t.SetPixels32(px); t.Apply(); return S[k] = Sprite.Create(t, new Rect(0, 0, w, h), Vector2.one / 2, 100, 0, SpriteMeshType.FullRect, Vector4.one * border); }
    static float Rr(float x, float y, float c, float half, float r) { var q = new Vector2(Mathf.Abs(x - c) - half + r, Mathf.Abs(y - c) - half + r); return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0) - r; }
    /// A filled box with round corners, its outline, and the shadow under it.
    public static Sprite Round => Make("round", 64, 64, 28, (x, y) => .5f - Rr(x, y, 32, 31, 20)); public static Sprite Edge => Make("edge", 64, 64, 28, (x, y) => 1.5f - Mathf.Abs(Rr(x, y, 32, 30, 20) + .2f)); public static Sprite Shade => Make("shade", 96, 96, 44, (x, y) => Mathf.Pow(Mathf.Clamp01(1 - (Rr(x, y, 48, 24, 16) + 4) / 26), 2) * .8f);
    public static Sprite Tri => Make("tri", 64, 64, 0, (x, y) => { float d = (52 - y) * .56f - Mathf.Abs(x - 32); return Mathf.Min(d, y - 13) + .5f; });
    public static Sprite Disc => Make("disc", 128, 128, 0, (x, y) => 62.5f - new Vector2(x - 64, y - 64).magnitude); public static Sprite Ring => Make("ring", 128, 128, 0, (x, y) => 5 - Mathf.Abs(new Vector2(x - 64, y - 64).magnitude - 56)); public static Sprite Halo => Make("halo", 128, 128, 0, (x, y) => Mathf.Pow(Mathf.Clamp01(1 - new Vector2(x - 64, y - 64).magnitude / 63), 2));
    /// Dark on the left, nothing on the right; and dark at the bottom.
    public static Sprite Ramp => Make("ramp", 128, 1, 0, (x, _) => Mathf.SmoothStep(1, 0, (x - 30) / 97)); public static Sprite Rise => Make("rise", 1, 128, 0, (_, y) => Mathf.SmoothStep(1, 0, y / 127));
    public static Sprite Picture(string n) { if (S.TryGetValue("p_" + n, out var s) && s) return s; var t = Resources.Load<Texture2D>("UI/" + n); return t ? S["p_" + n] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one / 2, 100, 0, SpriteMeshType.FullRect) : null; }
    static readonly string[] Names = { "lift", "jump", "chart", "vault", "crouch", "flask", "torch", "stairs", "double", "planet", "watch", "sliders", "case", "ghost", "duck", "lock" };
    public static Sprite Icon(string n) { if (S.TryGetValue("i_" + n, out var s) && s) return s; var t = Resources.Load<Texture2D>("UI/icons"); int i = Array.IndexOf(Names, n), c = t.width / 4; return S["i_" + n] = Sprite.Create(t, new Rect(i % 4 * c, (3 - i / 4) * c, c, c), Vector2.one / 2, 100, 0, SpriteMeshType.FullRect); }

    // ---------- pieces ----------
    public static RectTransform Box(Transform p, string n, Vector2 min, Vector2 max, Vector2 pivot, Vector2 pos, Vector2 size) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(p, false); r.anchorMin = min; r.anchorMax = max; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size; return r; }
    public static RectTransform Fill(Transform p, string n) => Box(p, n, Vector2.zero, Vector2.one, Vector2.one / 2, Vector2.zero, Vector2.zero);
    static readonly Vector2 Tl = new(0, 1), Mid = new(.5f, .5f);
    /// Measured from the top left corner of the parent.
    public static RectTransform At(Transform p, string n, float x, float y, float w, float h) => Box(p, n, Tl, Tl, Tl, new Vector2(x, -y), new Vector2(w, h));
    public static Image Pic(RectTransform r, Color c, Sprite s = null, bool hit = false) { var i = r.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = hit; if (s) { i.sprite = s; if (s.border != Vector4.zero) i.type = Image.Type.Sliced; } return i; }
    public static TMP_Text Txt(RectTransform r, string s, string font, float size, Color c, TextAlignmentOptions a = TextAlignmentOptions.TopLeft, bool wrap = true) { var t = r.gameObject.AddComponent<TextMeshProUGUI>(); t.font = Font(font); t.text = s; t.fontSize = size; t.color = c; t.alignment = a; t.raycastTarget = false; t.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap; return t; }
    public static TMP_Text Fit(TMP_Text t, float min) { t.enableAutoSizing = true; t.fontSizeMax = t.fontSize; t.fontSizeMin = min; return t; }
    /// A card: shadow, body, hairline.
    public static RectTransform Card(RectTransform r, Color? c = null, float shadow = 1) { if (shadow > 0) { var s = Fill(r, "shadow"); s.offsetMin = Vector2.one * -26; s.offsetMax = Vector2.one * 26; Pic(s, new Color(0, 0, 0, .55f * shadow), Shade); } Pic(Fill(r, "body"), c ?? Panel, Round).pixelsPerUnitMultiplier = 1.5f; Pic(Fill(r, "edge"), Line, Edge).pixelsPerUnitMultiplier = 1.5f; return r; }
    public static void Shadow(TMP_Text t, float a = .85f) { var m = t.fontMaterial; m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, a)); m.SetFloat("_UnderlayOffsetX", 0); m.SetFloat("_UnderlayOffsetY", -.35f); m.SetFloat("_UnderlayDilate", .3f); m.SetFloat("_UnderlaySoftness", .5f); }
    /// A key, drawn as a key. Returns how wide it came out.
    public static float Key(Transform p, string k, float x, float y, float h = 38, bool amber = false) { int way = k switch { "Up" => 0, "Left" => 90, "Down" => 180, "Right" => 270, _ => -1 }; float w = k.Length == 1 || way >= 0 ? h : 20 + k.Length * h * .36f; var r = Box(p, "key " + k, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(x, y), new Vector2(w, h)); Pic(r, amber ? Amber : new Color(.95f, .93f, .88f, .16f), Round).pixelsPerUnitMultiplier = 2.6f; if (!amber) Pic(Fill(r, "edge"), new Color(.95f, .93f, .88f, .42f), Edge).pixelsPerUnitMultiplier = 2.6f; if (way >= 0) Pic(Box(r, "way", Mid, Mid, Mid, Vector2.zero, Vector2.one * h * .5f), Ink, Tri).rectTransform.localRotation = Quaternion.Euler(0, 0, way); else Txt(Fill(r, "t"), k, Bold, h * .5f, amber ? Night : Ink, TextAlignmentOptions.Center, false); return w; }
    public static float Out(float t) => 1 - Mathf.Pow(1 - Mathf.Clamp01(t), 3);
    public static string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGBA(c);
}
/// Anything that can be chosen. The mouse and the keys move the same highlight.
public class Item : Selectable, ISubmitHandler, IPointerClickHandler, IDragHandler
{
    public Action act; public Action<int> side; public Action<float> slide, paint; public Action seen; public RectTransform track; public string sound = "click"; float k = -1; bool lit;
    public static Item Put(RectTransform r, Action act, Action<float> paint) { var i = r.gameObject.AddComponent<Item>(); i.transition = Transition.None; r.gameObject.AddComponent<Hit>().raycastTarget = true; i.act = act; i.paint = paint; return i; }
    public override void OnPointerEnter(PointerEventData e) { base.OnPointerEnter(e); if (interactable) EventSystem.current.SetSelectedGameObject(gameObject); }
    public override void OnPointerDown(PointerEventData e) { base.OnPointerDown(e); Drag(e); } public void OnDrag(PointerEventData e) => Drag(e);
    void Drag(PointerEventData e) { if (slide == null || !track || !interactable) return; if (RectTransformUtility.ScreenPointToLocalPointInRectangle(track, e.position, e.pressEventCamera, out var p) && p.x > -40 && p.x < track.rect.width + 40) slide(Mathf.Clamp01(p.x / track.rect.width)); }
    public override void OnSelect(BaseEventData e) { base.OnSelect(e); lit = true; seen?.Invoke(); if (Hud.I.Settled) Snd.Ui("hover", .5f); }
    public override void OnDeselect(BaseEventData e) { base.OnDeselect(e); lit = false; }
    public override void OnMove(AxisEventData e) { if (navigation.mode == Navigation.Mode.None) { Hud.I.First(); return; } if (side != null && e.moveDir is MoveDirection.Left or MoveDirection.Right && side != null) { side(e.moveDir == MoveDirection.Right ? 1 : -1); Snd.Ui("hover", .8f); } else base.OnMove(e); }
    public void OnSubmit(BaseEventData e) => Go(); public void OnPointerClick(PointerEventData e) { if (e.button == PointerEventData.InputButton.Left && slide == null) Go(); }
    void Go() { if (!interactable) { Snd.Ui("wrong", .3f); return; } if (act == null) return; Snd.Ui(sound, .55f); act(); }
    void Update() { float to = lit ? 1 : 0; if (k == to) return; k = Mathf.MoveTowards(Mathf.Max(k, 0), to, Hud.Dt * 7); paint?.Invoke(Ui.Out(k)); }
    protected override void OnEnable() { base.OnEnable(); k = -1; }
}
/// An invisible thing to click on.
public class Hit : MaskableGraphic { protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear(); }
