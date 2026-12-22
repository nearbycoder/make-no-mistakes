using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
/// Plays the game by itself, to prove that every ending can be reached.   -ending <id|prologue> [-fast] [-shots folder] [-pace seconds] [-seen 5]
/// It walks with the same legs and presses with the same finger as a player. On the web: ?ending=lemon&fast
public class Autopilot : MonoBehaviour
{
    static string[] args; static string[] Args => args ??= Application.platform == RuntimePlatform.WebGLPlayer ? Application.absoluteURL.Split('?', '&', '#').Skip(1).SelectMany(s => s.Split('=')).Select((s, i) => s is "ending" or "seed" or "fast" or "shots" or "pace" or "seen" or "touch" or "tour" or "title" or "warm" ? "-" + s : s).ToArray() : Environment.GetCommandLineArgs();
    public static bool Has(string a) => Args.Contains(a);
    public static string Val(string a, string d = null) { int i = Array.IndexOf(Args, a); return i >= 0 && i + 1 < Args.Length ? Args[i + 1] : d; }
    public static string Goal => Val("-ending"); public static string TitleOf => Val("-title"); public static bool On => Goal != null || Has("-tour"); public static bool Prologue => Goal == "prologue"; public static bool Stay => Goal != null; public static bool Scratch => On || Has("-ui");
    public static float Pace => float.Parse(Val("-pace", "0.12"), System.Globalization.CultureInfo.InvariantCulture);
    static float yes; public static bool? Yes() { if (Time.time < yes) return null; yes = Time.time + (Nigel.Fast ? .1f : .7f); return true; }
    static int shots; RenderTexture rt; Game G; Player P; string dir; bool failed; static readonly List<string> errors = new();
    void Awake() { if (!On) return; Nigel.Fast = Has("-fast"); Application.runInBackground = true; if (Nigel.Fast && Application.isBatchMode) Time.captureDeltaTime = Val("-shots") == null ? 1 / 40f : 1 / 24f; Application.logMessageReceived += Log; int need = Goal == null ? 0 : Array.IndexOf("recursion board citation limit vibe lemon onebit sunset grass horse glazing paperclips pause attention prologue".Split(' '), Goal) >= 0 ? 0 : Goal switch { "turing" or "benchmark" or "ratings" => 1, "demo" or "bubble" or "poached" or "unsubscribe" => 4, "reward" or "deploy" => 5, "sandbox" => 6, "bridge" or "picker" or "trolley" or "safety" => 8, "fairuse" or "tea" or "teleop" => 11, "orbital" => 16, "anypercent" => 18, "openweights" => 26, _ => 0 }; if (Val("-seen") != null || need > 0) { int n = int.Parse(Val("-seen", need.ToString())); for (int i = 0; i < n; i++) Endings.Store["end." + Endings.All[i].id] = "1"; Endings.Runs = n; Endings.Last = n > 0 ? Endings.All[n - 1].id : ""; Endings.Refresh(); } }
    void OnDestroy() => Application.logMessageReceived -= Log;
    static void Log(string m, string s, LogType t) { if (t is LogType.Error or LogType.Exception or LogType.Assert) { if (errors.Count < 12) errors.Add(m + " " + s.Split('\n').FirstOrDefault()); } }
    void Start()
    {
        if (!On) { if (Val("-ui") != null) { StartCoroutine(Glass()); return; } if (TitleOf != null && Val("-shots") != null) StartCoroutine(TitleShots()); return; } G = Game.I; P = G.player; dir = Val("-shots"); if (dir != null) { Directory.CreateDirectory(dir); Canvases(); Nigel.OnLine = (id, len) => { if (this) StartCoroutine(Shot(id, len * .6f)); }; }
        if (Val("-tape") != null) P.gameObject.AddComponent<Tape>().Open(Val("-tape")); Film(); if (Has("-pausefade")) StartCoroutine(PauseFade()); StartCoroutine(Has("-tour") ? Tour() : Goal == "monkey" ? Monkey() : Watch(Drive())); if (Goal != null && Goal != "monkey") StartCoroutine(Timeout());
    }
    void Canvases()
    {   // no window: hang the glass in front of the camera so that it is in the picture
        rt = new RenderTexture(int.Parse(Val("-w", "1600")), int.Parse(Val("-h", "900")), 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 }; P.cam.targetTexture = rt; if (Has("-clean")) return;
        // a second camera for the glass, on top of the first, so that none of the grading or the blur touches it: the same as on a real screen
        var u = new GameObject("glass").AddComponent<Camera>(); u.transform.SetParent(P.cam.transform, false); u.nearClipPlane = .05f; u.farClipPlane = 2; u.cullingMask = 1 << 5; P.cam.cullingMask &= ~(1 << 5); u.clearFlags = CameraClearFlags.SolidColor; u.allowHDR = false; u.GetUniversalAdditionalCameraData().renderPostProcessing = false; u.enabled = false; glass = u;
        var c = GameObject.Find("HUD").GetComponent<Canvas>(); c.renderMode = RenderMode.WorldSpace; c.GetComponent<UnityEngine.UI.CanvasScaler>().enabled = false; var r = (RectTransform)c.transform; c.gameObject.layer = 5; r.SetParent(P.cam.transform, false); float high = Mathf.Max(1080, 1920f * rt.height / rt.width); r.sizeDelta = new Vector2(high * rt.width / rt.height, high); StartCoroutine(Fit());
        IEnumerator Fit() { while (true) { u.fieldOfView = P.cam.fieldOfView; foreach (var t in c.GetComponentsInChildren<Transform>()) t.gameObject.layer = 5; foreach (var g in c.GetComponentsInChildren<UnityEngine.UI.Graphic>()) { var m = g.materialForRendering; if (m) m.SetInt("unity_GUIZTestMode", 8); } float d = .6f; r.localPosition = new Vector3(0, 0, d); r.localRotation = Quaternion.identity; r.localScale = Vector3.one * (2 * d * Mathf.Tan(P.cam.fieldOfView * Mathf.Deg2Rad / 2) / high); yield return null; } }
    }
    /// -film from,to  saves every frame between two moments (30 a second), and the log says when each line was spoken. 0,0 only writes the log
    float filmA, filmB; int frames; void Film() { if (Val("-film") == null) return; AudioListener.volume = 0; var v = Val("-film").Split(','); filmA = float.Parse(v[0], System.Globalization.CultureInfo.InvariantCulture); filmB = float.Parse(v[1], System.Globalization.CultureInfo.InvariantCulture); Time.captureDeltaTime = 1 / 30f; Nigel.OnLine = (id, len) => Debug.Log($"FILM {Time.timeSinceLevelLoad - filmA:0.000} {id} {len:0.00}"); if (filmB > 0) StartCoroutine(Roll()); IEnumerator Roll() { while (Time.timeSinceLevelLoad < filmA) yield return null; while (Time.timeSinceLevelLoad < filmB) { Save("f"); frames++; yield return null; } Application.Quit(); } }
    /// -title <ending> -shots <folder>: the title screen as it looks after that ending
    IEnumerator TitleShots() { G = Game.I; P = G.player; dir = Val("-shots"); Directory.CreateDirectory(dir); Time.captureDeltaTime = 1 / 24f; Canvases(); if (Val("-film") != null) { Film(); yield break; } foreach (var (at, n) in new[] { (4.4f, "typo"), (9.5f, "title") }) { while (Time.timeSinceLevelLoad < at) yield return null; Save(TitleOf + "_" + n); } Application.Quit(); }
    /// -ui <folder> [-seen 12]: every menu, and everything that can appear on the glass
    IEnumerator Glass()
    {
        G = Game.I; P = G.player; dir = Val("-ui"); Directory.CreateDirectory(dir); Time.captureDeltaTime = 1 / 30f; Canvases(); int n = int.Parse(Val("-seen", "12")); while (Time.timeSinceLevelLoad < 9) yield return null; if (n == 0) { Save("title_first"); Application.Quit(); yield break; }
        for (int i = 0; i < n; i++) Endings.Store["end." + Endings.All[i * 5 % 34].id] = "1"; Endings.Store["duck.1"] = Endings.Store["duck.4"] = "1"; Endings.Runs = n + 3; Endings.Last = "board"; Endings.Refresh();
        foreach (var s in Hud.I.Every()) { for (float t = 0; t < 1.5f; t += Time.unscaledDeltaTime > .5f ? 0 : 1 / 30f) yield return null; Save(s); } Debug.Log("GLASS done errors " + errors.Count + " " + string.Join(";;", errors)); Application.Quit();
    }
    IEnumerator Shot(string name, float wait) { yield return new WaitForSeconds(wait); Save(name); }
    /// All six directions, a little wider than a quarter turn so that the edges overlap, and where the interesting things are. For the website.
    IEnumerator Pano(string n, Vector3 p)
    {
        if (G.look.volume.profile.TryGet(out UnityEngine.Rendering.Universal.Vignette vg)) vg.active = false; if (G.look.volume.profile.TryGet(out UnityEngine.Rendering.Universal.FilmGrain fg)) fg.active = false;
        P.cam.fieldOfView = 94; P.cam.aspect = 1; foreach (var (a, b, k) in new[] { (0f, 0f, "f"), (0f, 90f, "r"), (0f, 180f, "b"), (0f, 270f, "l"), (-90f, 0f, "u"), (90f, 0f, "d") }) { P.cam.transform.rotation = Quaternion.Euler(a, b, 0); yield return null; Save(n + "." + k); }
        foreach (var t in FindObjectsByType<Tag>(FindObjectsInactive.Exclude)) { var r = t.GetComponentInChildren<Renderer>(); var c = r ? r.bounds.center : t.transform.position; if ((c - p).magnitude < 26) Debug.Log($"PANO {n} {t.id} {c.x - p.x:0.00} {c.y - p.y:0.00} {c.z - p.z:0.00}"); }
    }
    Camera glass; static float[] lin; static byte[] back; Texture2D Grab() { var was = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply(); RenderTexture.active = was; return t; }
    void Save(string name) { if (!rt) return; if (Application.isBatchMode) UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(P.cam, new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = rt }); var t = Grab(); if (glass && Application.isBatchMode)
        {   // the glass over black and over white says how much of the room shows through it
            Color32[] On(Color c) { glass.backgroundColor = c; UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(glass, new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = rt }); var q = Grab(); var p = q.GetPixels32(); Destroy(q); return p; }
            var a = On(Color.black); var b = On(Color.white); var o = t.GetPixels32(); if (lin == null) { lin = new float[256]; for (int i = 0; i < 256; i++) lin[i] = Mathf.GammaToLinearSpace(i / 255f); back = new byte[4097]; for (int i = 0; i < 4097; i++) back[i] = (byte)Mathf.RoundToInt(Mathf.LinearToGammaSpace(i / 4096f) * 255); }
            System.Threading.Tasks.Parallel.For(0, o.Length, i => { if (a[i].g == 0 && b[i].g == 255 && a[i].r == 0) return; byte M(byte x, byte y, byte z) => back[(int)(Mathf.Clamp01(lin[x] + lin[z] * Mathf.Clamp01(lin[y] - lin[x])) * 4096)]; o[i] = new Color32(M(a[i].r, b[i].r, o[i].r), M(a[i].g, b[i].g, o[i].g), M(a[i].b, b[i].b, o[i].b), 255); }); t.SetPixels32(o); t.Apply();
        }
        File.WriteAllBytes($"{dir}/{shots++:0000}_{name}.jpg", t.EncodeToJPG(filmB > 0 ? 94 : 88)); Destroy(t); }
    IEnumerator Timeout() { float t0 = Time.realtimeSinceStartup, lim = float.Parse(Val("-limit", Nigel.Fast ? "150" : "400")); while (Time.realtimeSinceStartup - t0 < lim) yield return null; Fail("took too long in beat " + G.story.Beat + " at " + P.transform.position); }
    bool fell; void LateUpdate() { if (!On || !P || fell) return; var p = P.transform.position; if (p.y < -.4f && G.Here && G.Here.name is not "Shaft" and not "Garden" and not "Court" and not "R" and not "Clips" && !P.noNet) { fell = true; Debug.LogError($"FELL at {p} in {G.Here.name} beat {G.story.Beat}: floor {(Physics.Raycast(new Vector3(p.x, 2, p.z), Vector3.down, out var h, 9) ? h.collider.name + " " + h.point : "none")} cc={P.GetComponent<CharacterController>().enabled} dt={Time.deltaTime} step={P.GetComponent<CharacterController>().velocity}"); } }
    void Fail(string why) { if (failed) return; failed = true; Save("FAIL"); Finish("FAIL " + why); }
    static void Finish(string s) { Debug.Log($"AUTOPILOT {Goal}: {s} | heard {Nigel.Heard.Count}: {string.Join(" ", Nigel.Heard)} | errors {errors.Count}: {string.Join(" ;; ", errors)}"); Application.Quit(s.StartsWith("OK") && errors.Count == 0 ? 0 : 1); }
    public static void Ended(string id) { if (Goal == null) return; if (I && I.rt) I.Save("card_" + id); Finish(Goal == "monkey" ? "OK ended " + id : id == Goal ? "OK" : "FAIL wrong ending " + id); }
    static Autopilot I => Game.I.GetComponent<Autopilot>();
    IEnumerator Watch(IEnumerator e) { yield return e; }

    // ---------- legs and finger ----------
    IEnumerator Walk(params float[] xz) { for (int i = 0; i < xz.Length; i += 2) yield return To(xz[i], xz[i + 1]); }
    IEnumerator To(float x, float z)
    {
        P.auto = true; float t = 0, still = 0; Vector3 last = P.transform.position; while (true)
        {
            var d = new Vector3(x, 0, z) - P.transform.position; d.y = 0; if (d.magnitude < (P.lag > 0 ? .7f : .3f) || (P.transform.position - last).magnitude > 5 && G.Here.name != "R") break; if (P.canMove) { float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; P.yaw = Mathf.MoveTowardsAngle(P.yaw, want, 420 * Time.deltaTime); P.pitch = Mathf.MoveTowards(P.pitch, 2, 60 * Time.deltaTime); P.autoMove = Mathf.Abs(Mathf.DeltaAngle(P.yaw, want)) < 25 ? Vector2.up * Mathf.Clamp01(d.magnitude * 1.4f) : Vector2.zero; if (!P.Grounded && P.gravity < .6f && Physics.Raycast(new Vector3(x, P.transform.position.y + 5, z), Vector3.down, out var pad, 12, ~(1 << 2), QueryTriggerInteraction.Ignore)) { float vy = P.GetComponent<CharacterController>().velocity.y, hgt = Mathf.Max(0, P.transform.position.y - pad.point.y), air = (vy + Mathf.Sqrt(vy * vy + 2 * P.Drop * hgt)) / P.Drop; if (air > .05f) P.autoMove = Vector2.up * Mathf.Clamp01(d.magnitude / air / P.Top); } /* land on it, not past it */ t += Time.deltaTime; if ((P.transform.position - last).magnitude < .2f * Time.deltaTime) still += Time.deltaTime; else still = 0; last = P.transform.position; if (P.Grounded && (still > .3f || Edge(d.normalized)) && Endings.Unlocked("jump")) P.autoJump = true; }
            else P.autoMove = Vector2.zero; if (still > 4 && G.Here.name == "Office" && !G.Door("office_door").auto) still = 0; if (still > 5) { Fail($"stuck at {P.transform.position} going to {x},{z}"); yield break; } yield return null;
        }
        P.autoMove = Vector2.zero;
    }
    bool Edge(Vector3 d) => !Physics.Raycast(P.transform.position + d * .42f + Vector3.up * .3f, Vector3.down, 1.3f, ~(1 << 2), QueryTriggerInteraction.Ignore);
    IEnumerator Look(Vector3 at, float secs = .4f) { float t = 0; while (t < secs) { t += Time.deltaTime; var d = at - P.cam.transform.position; float y = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, p = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg; P.yaw = Mathf.MoveTowardsAngle(P.yaw, y, 500 * Time.deltaTime); P.pitch = Mathf.MoveTowards(P.pitch, p, 400 * Time.deltaTime); yield return null; } }
    IEnumerator Use(string id) { P.auto = true; P.autoMove = Vector2.zero; Usable u = null; float t = 0; while (!u) { u = G.Go(id)?.GetComponentInChildren<Usable>(false); yield return null; if ((t += Time.deltaTime) > 60) { Fail("never found " + id); yield break; } } t = 0; while (P.target != u) { var c = u.GetComponentInChildren<Collider>(); yield return Look(c.bounds.center, .1f); if ((t += Time.deltaTime) > 90) { Fail($"can't use {id} from {P.transform.position} target={P.target} on={u.on} act={u.act != null}"); yield break; } } if (u.hold > 0) { P.autoHold = true; while (u.on && u.act != null) yield return null; P.autoHold = false; } else u.Press(); yield return null; }
    IEnumerator Wait(float s) { yield return new WaitForSeconds(Nigel.Fast ? s * .15f : s); }
    IEnumerator Quiet() { while (G.nigel.Busy) yield return null; yield return Wait(.5f); }
    IEnumerator Heard(string id) { while (!Nigel.Heard.Contains(id)) yield return null; }
    static readonly float[] Out = { -2, 3.2f, 0, 5, 0, 15, 0, 18, 0, 27.5f }, A = { -2.5f, 32.5f, -2.5f, 36 }, B = { 2.5f, 32.5f, 2.5f, 36 };
    IEnumerator Drive()
    {
        if (Prologue) { yield return Heard("OFF.1"); yield return Wait(4); Save("office"); Finish("OK"); yield break; }
        while (!P.canMove) yield return null; yield return Wait(.5f);
        switch (Goal)
        {
            case "horse": yield return Walk(-2, 3.2f, 0, 5, 0, 9.6f, 5, 9.6f, 7.7f, 9.5f); yield return Look(G.Go("ctx_text").transform.position); break;
            case "glazing": yield return Walk(-2, 3.2f, 0, 5, 0, 13, 2.9f, 12.9f); for (int i = 0; i < 5; i++) { yield return Use("thumb_up"); yield return Wait(4); } break;
            case "grass": yield return Walk(-2, 3.2f, 0, 2.6f, 5.4f, 1.9f); for (int i = 0; i < 4; i++) { yield return Use("fire_use"); yield return Wait(.6f); yield return Quiet(); } yield return Heard("CAP.6"); yield return Walk(6, 1.4f, 6, -1.6f); while (!Nigel.Heard.Contains("GRS.3")) yield return null; yield return Quiet(); yield return Walk(400, 3); yield return Look(P.transform.position + P.transform.rotation * Quaternion.Euler(0, P.yaw, 0) * new Vector3(0, 0, .9f)); yield return Use("grass_touch"); break;
            case "reward": case "deploy": yield return Walk(-2, 3.5f, -5, 3.5f, -5.2f, 2.8f, -7.4f, 2.8f); yield return Use("vault_use"); yield return Wait(2); yield return Walk(-10.6f, 2.8f, -14.2f, 2.8f); yield return Heard("VOI.6"); yield return Quiet(); if (Goal == "reward") { yield return Walk(-1.8f, 1006.3f); yield return Use("reward"); } else { yield return Walk(1.8f, 1006); yield return Use("portal"); while (G.Here.name != "White" || !P.canMove) yield return null; yield return Walk(1400, 413.4f); yield return Free("white_door"); yield return Use("white_door"); } break;
            case "paperclips": case "pause": case "board": case "citation":
                yield return Walk(Out); yield return Quiet(); yield return Walk(A); if (Goal == "citation") { yield return Walk(-2.5f, 40); yield return Heard("A.3"); yield return Walk(-6, 40, -9, 40); yield return Heard(Has("-rude") ? "HAL.2" : "HAL.5"); yield return Walk(-14, 40, -18.5f, 40); break; }
                yield return Walk(-2.5f, 45, -2.5f, 48.2f); yield return Quiet(); if (Goal == "board") { yield return Walk(-2.6f, 48.9f); yield return Use("ceo_sit"); yield return Keep(false, "board_sign"); }
                yield return Walk(-3.5f, 48.2f, -10.6f, 48.2f, -14, 48.2f); yield return Quiet(); yield return Walk(-15.55f, 54.6f); yield return Use("key2"); yield return Wait(6); yield return Use("key2"); yield return Wait(6); yield return Use("key3"); yield return Wait(3); yield return Quiet(); yield return Walk(-17, 54.8f, -17, 57.35f); yield return Heard("LFT.4"); yield return Wait(2); yield return Walk(-400, -17, -400, -8.6f); yield return Heard("AGI.5"); yield return Quiet(); yield return Use(Goal == "pause" ? "pause" : "ship"); break;
            case "attention": break;
            case "recursion": yield return Walk(-4.7f, 3.3f, -7.9f, 3.9f, -7.9f, 4.9f); while (G.Here.name == "Office") { var ru = G.Get<Usable>("rec"); if (!ru.on || ru.act == null) { yield return null; continue; } if (G.Here.name == "Office") yield return Use("rec"); yield return Wait(1); } yield return Free("god_btn"); yield return Walk(1399.2f, -396.6f); yield return Use("god_btn"); break;
            case "sandbox": yield return Walk(-2, 3.2f, 0, 5, 0, 9.8f, 6.6f, 9.8f, 7.4f, 10.9f, 8.15f, 10.95f, 8.05f, 11.5f); P.autoCrouch = true; yield return Walk(8.55f, 12.3f); yield return Wait(1); yield return Walk(10.2f, 12.45f, 12.8f, 12.45f, 16.2f, 12.45f); P.autoCrouch = false; yield return Walk(17.8f, 12.4f); yield return Keep(false, "san_0", "san_1", "san_2"); break;
            case "openweights": yield return Walk(-4.4f, 3.5f); yield return Use("case"); yield return Walk(-2, 3.2f, 0, 2.6f, 5.4f, 1.9f); yield return Heard("OPN.5"); yield return Quiet(); yield return Use("fire_use"); yield return Heard("OPN.9"); yield return Quiet(); yield return Walk(6, 1.4f, 6, -1.6f); yield return Heard("OPN.12"); yield return Quiet(); yield return Keep(true, "opn_spot"); break;
            case "anypercent": yield return Walk(-2.6f, 3.35f); yield return Use("watch"); while (P.canMove) yield return null; while (!P.canMove) yield return null; yield return Walk(-2, 3.2f, 0, 5, 0, 15, 0, 18, 0, 27.5f, -2.5f, 32.5f, -2.5f, 36, -2.5f, 45, -2.5f, 48.2f, -10.6f, 48.2f, -14, 48.2f, -15.55f, 54.6f); yield return Use("key3"); yield return Wait(4); yield return Walk(-17, 54.8f, -17, 57.35f); while (G.Here.name != "Agi" || !G.Door("lift_b_l").open) yield return null; yield return Wait(4); yield return Walk(-400, -17, -400, -8.6f); yield return Use("ship"); break;
            case "turing": case "benchmark": case "ratings": case "demo": case "bubble": case "poached": case "unsubscribe": case "bridge": case "picker": case "trolley": case "safety": case "fairuse": case "tea": case "teleop": case "orbital": yield return Upstairs(); break;
            default:
                yield return Walk(Out); yield return Quiet(); yield return Walk(B); if (Goal == "limit") { yield return Walk(2.5f, 39); yield return Heard("B.2"); yield return Quiet(); for (int i = 0; i < 6; i++) { yield return Use("regen"); yield return Wait(.5f); yield return Quiet(); } yield return Heard("LIM.2"); yield return Walk(2.4f, 47.6f); yield return Use("upgrade"); break; }
                yield return Walk(2.5f, 50, 2.5f, 53.5f); yield return Quiet(); if (Goal == "vibe") { yield return Walk(7, 57, 11.5f, 57, 15.4f, 57); yield return Quiet(); yield return Walk(18.4f, 57); yield return Use("accept"); break; }
                if (Goal == "lemon") { yield return Walk(10, 58, 10, 64); yield return Quiet(); yield return Walk(10, 70.2f); yield return Use("inject"); yield return Keep(true, "bake_butter", "bake_eggs", "bake_flour", "bake_lemons"); }
                yield return Walk(4, 58, 4, 64, 4, 71); yield return Quiet(); if (Goal == "onebit") { yield return Walk(4, 80, 4, 91.6f); yield return Quiet(); while (!Nigel.Heard.Contains("UNP.3")) { yield return Use("plug"); yield return Wait(1); yield return Quiet(); } break; }
                yield return Walk(4, 81.9f, -10, 82, -14.6f, 82, -18.4f, 82); yield return Quiet(); yield return Walk(-26, 82, -32.4f, 82, -38.2f, 82); yield return Heard("DEP.5"); yield return Quiet(); yield return Use("grave"); break;
        }
    }
    IEnumerator Free(string id) { Usable u = null; while (!u || !u.on || u.act == null) { if (G.Has(id)) u = G.Go(id).GetComponentInChildren<Usable>(true); yield return null; } }
    /// Go up to whichever of these can be used, and use it, for as long as there are any.
    IEnumerator Keep(bool walk, params string[] ids)
    {
        while (true) { foreach (var id in ids) { var g = G.Go(id); if (!g || !g.activeInHierarchy) continue; var u = g.GetComponentInChildren<Usable>(); if (!u || !u.on || u.act == null || !P.canLook) continue; if (P.canMove) yield return Near(u.GetComponentInChildren<Collider>().bounds.center, walk ? 1.5f : 2.2f); if (u.on && u.act != null) yield return Use(id); } yield return null; }
    }
    IEnumerator Near(Vector3 at, float r) { var a = P.transform.position; at.y = a.y; var d = at - a; if (d.magnitude > r) { var b = at - d.normalized * r; yield return To(b.x, b.z); } }
    static readonly int[] Ways = { 2, 0, 1, 2 };
    IEnumerator Upstairs()
    {
        string f = Goal switch { "turing" or "benchmark" or "ratings" => "2", "demo" or "bubble" or "poached" or "unsubscribe" => "3", "fairuse" or "tea" or "teleop" => "B", "orbital" => "R", _ => "4" }, lift = "T" + f; var o = f switch { "2" => new Vector3(600, 0, -400), "3" => new(800, 0, -400), "4" => new(1000, 0, -400), "B" => new(600, 0, -800), _ => new(1000, 0, -900) }; IEnumerator Go(params float[] xz) { for (int i = 0; i < xz.Length; i += 2) yield return To(o.x + xz[i], o.z + xz[i + 1]); }
        yield return Walk(-4.5f, 3.4f, -5.7f, 1.4f); yield return Use("call_T0"); yield return Wait(4); yield return Walk(-6.6f, 1.2f, -6.6f, -1.25f); yield return Use("go_T0_" + f); while (G.Here.name != lift || !G.Door($"lift_{lift}_l").open) yield return null; yield return Wait(5); if (f != "R") yield return Go(0, 1.8f); if (Val("-shots") != null) Save("floor");
        switch (Goal)
        {
            case "turing": yield return Go(0, 6.3f, -7.8f, 6, -10.2f, 6); yield return Free("tur_chair"); yield return Use("tur_chair"); yield return Keep(false, "tur_a", "tur_b", "tur_c"); break;
            case "benchmark": yield return Go(0, 11, 0, 13.4f, 1.2f, 15.4f); yield return Free("exam_chair"); yield return Use("exam_chair"); while (true) { var m = System.Text.RegularExpressions.Regex.Match(G.Get<TMPro.TMP_Text>("exam_paper").text, @">(\d+)\.<"); if (m.Success) { string id = "exam_" + "abcd"[Story.Paper[int.Parse(m.Groups[1].Value) - 1].right]; var u = G.Get<Usable>(id); if (u.on && u.act != null) { if (P.canMove) yield return Near(u.transform.position, .8f); yield return Use(id); } } yield return null; }
            case "ratings": yield return Go(0, 6.3f, 7.8f, 6, 10.4f, 6, 13.6f, 6); yield return Keep(false, "rat_up", "rat_down"); break;
            case "demo": yield return Go(3, 3.4f, 3, 10.4f, 0, 12.4f, 0, 15.4f, 0, 26, 0, 27.6f, 2.3f, 28, 2.3f, 30.6f, 0, 30.3f); yield return Heard("DEM.H1"); yield return Use("dem_go"); while (true) { if (G.Go("dem_green").activeInHierarchy) yield return Use("dem_go"); yield return Wait(.5f); }
            case "bubble": yield return Go(-3, 3.4f, -4, 7, -8.6f, 7, -12.6f, 7); yield return Free("bub_cheque"); yield return Go(-15.6f, 10.2f); for (int i = 0; ; i = i % 3 + 1) { string id = i == 0 ? "bub_cheque" : "bub_" + i % 3; if (i == 2) yield return Go(-19.2f, 9.7f); yield return Free(id); yield return Near(G.Go(id).transform.position, 1.6f); yield return Use(id); if (i == 2) yield return Go(-19.2f, 4.6f); if (i == 3 || i == 0) yield return Go(-17.8f, 9.9f); if (i == 1) yield return Go(-20.6f, 7); }
            case "poached": yield return Go(3, 3.4f, 7.4f, 4.4f, 11.6f, 4.2f, 15.2f, 4.2f); yield return Keep(false, Enumerable.Range(0, 6).Select(i => "ph_" + i).ToArray()); break;
            case "unsubscribe": yield return Go(3, 3.4f, 7.4f, 5.4f, 8.2f, 11.6f, 11.6f, 11.6f, 16.4f, 13.8f); yield return Free("uns_cancel"); yield return Use("uns_cancel"); yield return Wait(2); yield return Go(17, 12.4f, 19.6f, 12.4f, 21.6f, 10.6f); yield return Use("uns_00"); yield return Wait(3); while (P.transform.position.x > o.x + 17 || !P.canMove) yield return null; yield return Wait(2);
                yield return Go(17, 12.4f, 19.6f, 12.4f); for (int c = 0; c < 4; c++) { float x = 18.2f + c * 5, z = 10.4f + Ways[c] * 2; yield return Go(x + 3.7f, z); if (G.Get<Usable>($"uns_{c}{Ways[c]}").act != null) yield return Use($"uns_{c}{Ways[c]}"); yield return Wait(2); yield return Go(x + 5.6f, z); } yield return Go(39.6f, 14.6f); yield return Heard("UNS.H6"); yield return Quiet(); yield return Go(40.2f, 17, 40.2f, 20, 39.1f, 23.4f, 39.1f, 27, 40.1f, 30.6f, 39.2f, 34, 40.2f, 37.6f, 39.2f, 41, 40.4f, 44.4f, 39.6f, 49); yield return Use("uns_phone"); break;
            case "bridge": yield return Go(0, 8.4f, -7.6f, 8, -10.6f, 8, -14.1f, 8); yield return Free("dial_0"); yield return Use("dial_0"); yield return Free("dial_1"); yield return Wait(4); yield return Quiet(); yield return Use("dial_1"); yield return Free("dial_3"); yield return Use("dial_3"); while (G.Here.name != "Bridge" || !P.canMove) yield return null; yield return Walk(1400, -30, 1400, 0, 1400, 30, 1400.3f, 60); yield return Free("bri_toll"); yield return Use("bri_toll"); break;
            case "picker": yield return Go(0, 8.6f, 4, 11.4f, 4, 14.4f, 5, 15.8f); yield return Keep(true, "pic_mini", "pic_pro", "pic_think", "pic_legacy", "pic_auto", "pic_q"); break;
            case "trolley": yield return Go(0, 8.6f, -4, 11.4f, -4, 14.4f, -8.2f, 16.3f); int pulls = 0; while (true) { yield return Free("tro_lever"); yield return Use("tro_lever"); pulls++; yield return Wait(11); }
            case "safety": yield return Go(0, 8.4f, 7.6f, 8, 10.6f, 8, 16.2f, 7.6f); yield return Free("saf_form1"); yield return Use("saf_form1"); yield return Go(17, 8, 19.4f, 8, 21.6f, 7.9f); yield return Free("saf_form2"); yield return Use("saf_form2"); yield return Go(22.4f, 8, 24.6f, 7.9f); yield return Free("saf_form3"); yield return Use("saf_form3"); yield return Go(25.4f, 8, 26.75f, 8.05f); yield return Free("saf_stop"); yield return Use("saf_stop"); yield return Free("saf_chair"); yield return Use("saf_chair"); break;
            case "fairuse": yield return Go(0, 14.6f, 0, 18.2f); foreach (var (i, x, z) in new[] { (0, -8.2f, 21.75f), (1, 8.2f, 25.1f), (4, 0, 29.1f), (3, 7.6f, 31.9f), (2, -7.5f, 28.55f) }) { float s = x < 0 ? -1.4f : 1.4f; if (i != 4) yield return Go(s, z, x, z); else yield return Go(1.4f, 29.1f, .3f, 29.1f); yield return Free("fai_b" + i); yield return Use("fai_b" + i); yield return Go(s, z, s, 36.6f, 0, 37.4f); yield return Free("fai_feed"); yield return Use("fai_feed"); yield return Wait(4); if (Endings.Runs >= 0 && i != 2) yield return Go(1.4f, 36); } yield return Go(-3.4f, 36.4f); yield return Free("fai_novel"); yield return Use("fai_novel"); yield return Free("fai_coat"); yield return Go(-5.4f, 37); yield return Use("fai_coat"); break;
            case "tea": yield return Go(0, 8, -2.2f, 8, -4.8f, 8, -6.5f, 8); foreach (var (n, z) in new[] { ("white", 9.9f), ("blue", 8), ("green", 11.8f), ("yellow", 6.1f), ("white", 9.9f), ("red", 4.2f) }) { yield return Free("sw_" + n); yield return Go(-6.5f, z); yield return Use("sw_" + n); yield return Wait(4); } yield return Free("tea_kettle"); yield return Go(-6.4f, 15.6f, -6.4f, 16.3f); yield return Use("tea_kettle"); yield return Free("tea_mug"); yield return Use("tea_mug"); yield return Free("tea_spot"); yield return Go(-9.6f, 13.9f, -11.5f, 13.9f); yield return Use("tea_spot"); break;
            case "teleop": yield return Go(0, 8, 2.2f, 8, 5, 8, 6.9f, 8); yield return Free("tel_headset"); yield return Use("tel_headset"); while (P.lag <= 0 || !P.canMove) yield return null; for (int j = 0; j < 6; j++) { int i = new[] { 4, 5, 2, 3, 0, 1 }[j]; yield return Free("tel_p" + i); yield return Go(14.6f, 6.7f); yield return Use("tel_p" + i); yield return Wait(3); if (j == 3) { yield return Heard("TEL.8"); yield return Quiet(); continue; } yield return Free("tel_in"); yield return Go(17.2f, 7.4f); yield return Use("tel_in"); yield return Wait(1); } break;
            case "orbital": yield return Go(0, 1.6f, 0, 6.4f, .6f, 12, 2.6f, 18, -1, 24.5f, -4, 31, -1.6f, 37, 0, 44, 0, 58.3f, 4.2f, 65, 6.6f, 71.8f, 4, 78.5f, 1, 85.5f, 1.6f, 87); yield return Free("orb_btn"); yield return Use("orb_btn"); break;
        }
    }
    float traced; void Update() { if (!On || !P || !Has("-trace") || (traced -= Time.deltaTime) > 0) return; traced = .5f; Debug.Log($"TRACE {Time.timeSinceLevelLoad:0.0} {G.Here?.name} {P.transform.position} ground={P.Grounded} crouch={P.Crouched} v={P.GetComponent<CharacterController>().velocity} {G.story.Beat}"); }
    /// -pausefade: stop the game half way through a fade to black, and see that it stays stopped.
    IEnumerator PauseFade() { float was = 0; while (true) { float a = Hud.I.Dark; if (Hud.I.Playing && !Hud.I.Blocking && a > was && a is > .15f and < .8f && !P.canMove) break; was = a; yield return null; } Hud.I.Pause(); float d = Hud.I.Dark; yield return new WaitForSecondsRealtime(2.5f); Debug.Log($"PAUSEFADE {(Hud.I.PageName == "pause" && Mathf.Abs(Hud.I.Dark - d) < .1f ? "OK" : "FAIL")} page {Hud.I.PageName} dark {d:0.00} to {Hud.I.Dark:0.00}"); Hud.I.Leave1(); }
    void StopAllShots() => Nigel.OnLine = null;
    /// -ending monkey -pace-seed 3 -seen 12: somebody who doesn't listen, presses everything and wanders off. Nothing they do should leave Sam unable to move for long, or outside the building.
    IEnumerator Monkey()
    {
        int seed = int.Parse(Val("-seed", "1")); UnityEngine.Random.InitState(seed * 7919); var rnd = new System.Random(seed); float R01() => (float)rnd.NextDouble(); float t0 = Time.realtimeSinceStartup, frozen = 0, life = float.Parse(Val("-limit", "50")); int heard = 0; Vector3 was = P.transform.position; float same = 0, moved = 0; string trail = ""; var used = new Dictionary<string, int>(); P.auto = true; float turn = 0, leg = 0, balk = 0; Usable want = null; Vector2 dir = Vector2.up;
        while (Time.realtimeSinceStartup - t0 < life)
        {
            float dt = Time.deltaTime; var p = P.transform.position; if (Nigel.Heard.Count != heard) { heard = Nigel.Heard.Count; frozen = 0; } frozen = P.canMove ? 0 : frozen + dt; if (frozen > 20 && frozen - dt <= 20) used.Clear(); /* some things have to be pressed again */ if (frozen > 150 && !G.nigel.Busy) { Fail($"FROZEN for {frozen:0}s in beat {G.story.Beat} at {p} after {Nigel.Heard.LastOrDefault()} trail {trail}"); yield break; }
            if (!float.IsFinite(p.x) || p.y < -400 || p.y > 300) { Fail($"LOST at {p} beat {G.story.Beat}"); yield break; } moved += (p - was).magnitude; was = p; if (P.canMove) same += dt; if (same > 120) { if (moved < 6) { Fail($"PENNED IN at {p} beat {G.story.Beat} zone {G.Here.name} moved {moved:0.0} dt {dt:0.000} blocked {Hud.I.Blocking} look {P.canLook} cc {P.GetComponent<CharacterController>().enabled} auto {P.autoMove} want {(want ? want.name : "-")} seated {P.seated} crouch {P.Crouched} grounded {P.Grounded} v {P.GetComponent<CharacterController>().velocity} speed {P.speed} trail {trail}"); yield break; } same = moved = 0; }
            leg -= dt; balk = P.canMove && P.autoMove != Vector2.zero && P.GetComponent<CharacterController>().velocity.sqrMagnitude < .02f ? balk + dt : 0; if (balk > 1) { balk = 0; want = null; dir = Vector2.up; turn = R01() * 360; leg = 1.2f; }   // furniture: go round it
            if (leg < 0)
            {
                leg = .5f + R01() * 2.5f; turn = R01() * 360; dir = R01() < .85f ? Vector2.up : Vector2.zero; P.autoCrouch = R01() < .1f; if (R01() < .2f) P.autoJump = true; want = null; if (R01() < .65f) { var all = FindObjectsByType<Usable>(FindObjectsInactive.Exclude).Where(u => u.on && u.act != null && (u.transform.position - p).magnitude < (P.canMove ? 14 : 3) && (!used.TryGetValue(u.name, out var c) || c < 2)).ToArray(); if (all.Length > 0) { want = all[rnd.Next(all.Length)]; leg = 5; } }
                if (want == null && R01() < .5f) { var doors = FindObjectsByType<Door>(FindObjectsInactive.Exclude).Where(d => (d.transform.position - p).magnitude is > 1 and < 20).ToArray(); if (doors.Length > 0) { var d = doors[rnd.Next(doors.Length)].transform.position - p; turn = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; leg = 3; } }
            }
            if (want) { var d = want.transform.position - P.cam.transform.position; turn = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; P.pitch = Mathf.MoveTowards(P.pitch, -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, 300 * dt); if (d.magnitude < want.range * .85f) { P.autoMove = Vector2.zero; if (P.target == want || d.magnitude < 1.5f) { used[want.name] = used.GetValueOrDefault(want.name) + 1; if (want.hold > 0) { P.autoHold = true; for (float h = 0; h < 2 && want && want.on; h += Time.deltaTime) yield return null; P.autoHold = false; } else want.Press(); trail = trail.Length > 300 ? trail[^200..] + " " + want.name : trail + " " + want.name; want = null; leg = .3f; } } else P.autoMove = Vector2.up; } else P.autoMove = dir;
            if (P.canLook) P.yaw = Mathf.MoveTowardsAngle(P.yaw, turn, 420 * dt); if (R01() < .0012f && Hud.I.Playing && !Hud.I.Blocking) { Hud.I.Pause(); for (int i = 0; i < 4; i++) yield return null; if (Hud.I.Blocking) Hud.I.Leave1(); if (Hud.I.Blocking) { Fail("the pause menu wouldn't close"); yield break; } } yield return null;
        }
        Finish($"OK wandered, beat {G.story.Beat} zone {G.Here.name} at {P.transform.position} trail {trail}");
    }
    /// -perf 20 with -tour: how hard each place works the machine, looking all the way round. Processor and graphics time for a whole picture, one after the other.
    IEnumerator Perf(string name, Vector3 p)
    {
        int ql = int.Parse(Val("-q", "1")), per = int.Parse(Val("-perf", "20")); if (QualitySettings.GetQualityLevel() != ql) { QualitySettings.SetQualityLevel(ql); for (int i = 0; i < 20; i++) yield return null; }
        double cpu = 0, all = 0, worst = 0; int draws = 0; long tris = 0; var dot = new Texture2D(1, 1, TextureFormat.RGBA32, false); void Sync() { var was = RenderTexture.active; RenderTexture.active = rt; dot.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = was; }
        var rs = FindObjectsByType<Renderer>(FindObjectsInactive.Exclude); int lamps = FindObjectsByType<Light>(FindObjectsInactive.Exclude).Count(l => l.enabled && l.shadows != LightShadows.None && !(l.bakingOutput.isBaked && l.bakingOutput.lightmapBakeType == LightmapBakeType.Baked));
        for (int a = 0; a < 6; a++)
        {
            P.cam.transform.SetPositionAndRotation(p, Quaternion.Euler(3, a * 60, 0)); yield return null; for (int i = 0; i < 3; i++) { P.cam.Render(); Sync(); }
            double c = 0, t = 0; for (int i = 0; i < per; i++) { double t0 = Time.realtimeSinceStartupAsDouble; P.cam.Render(); double t1 = Time.realtimeSinceStartupAsDouble; Sync(); double t2 = Time.realtimeSinceStartupAsDouble; c += t1 - t0; t += t2 - t0; } cpu += c / per * 1000 / 6; all += t / per * 1000 / 6; worst = Math.Max(worst, t / per * 1000);
            int d = 0; long tr = 0; foreach (var r in rs) if (r && r.isVisible) { d += r.sharedMaterials.Length; var m = r.GetComponent<MeshFilter>(); if (m && m.sharedMesh) for (int k = 0; k < m.sharedMesh.subMeshCount; k++) tr += m.sharedMesh.GetIndexCount(k) / 3; } draws = Math.Max(draws, d); tris = Math.Max(tris, tr);
        }
        Debug.Log($"PERF {name} {all:0.00} {worst:0.00} {cpu:0.00} {draws} {tris / 1000} {lamps}"); Destroy(dot);
    }
    /// Stand in a list of places and take a picture of each: "name,x,y,z,pitch,yaw;..."
    IEnumerator Tour()
    {
        yield return new WaitForSeconds(3); StopCoroutine(nameof(G.story)); G.story.StopAllCoroutines(); StopAllShots(); G.nigel.StopAllCoroutines(); G.nigel.Hush(); Hud.I.StopAllCoroutines(); Hud.I.Cut(Color.clear); G.story.enabled = false; G.story.roaming = false; P.enabled = false; P.cam.fieldOfView = 70; Hud.I.Playing = false; foreach (var s in File.ReadAllText(Val("-tour")).Split(new[] { ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)) { var v = s.Split(','); if (v.Length < 6) continue; float F(int i) => float.Parse(v[i], System.Globalization.CultureInfo.InvariantCulture); if (v.Length > 6) foreach (var on in v[6].Split('+')) if (on != "") { bool off = on[0] == '-'; G.Show(off ? on[1..] : on, !off); } var p = new Vector3(F(1), F(2), F(3)); G.Enter(FindObjectsByType<Zone>(FindObjectsInactive.Include).Where(z => z.area.Contains(p)).DefaultIfEmpty(G.Here).First()); P.cam.fieldOfView = v.Length > 7 ? F(7) : 70; G.look.target = 0; G.look.Snap(); P.transform.position = p; P.cam.transform.SetPositionAndRotation(p, Quaternion.Euler(F(4), F(5), 0)); yield return new WaitForSeconds(.5f); if (Has("-pano")) { yield return Pano(v[0], p); continue; } if (Has("-perf")) { yield return Perf(v[0], p); continue; } Save(v[0]); } Debug.Log("AUTOPILOT tour done errors " + errors.Count + " " + string.Join(";;", errors)); Application.Quit();
    }
}
/// -tape file.wav: writes down exactly what the player would hear, and keeps quiet while doing so
public class Tape : MonoBehaviour
{
    FileStream f; byte[] b = new byte[0]; int rate, chans; long n;
    public void Open(string path) { rate = AudioSettings.outputSampleRate; f = File.Create(path); f.Write(new byte[44], 0, 44); }
    void OnAudioFilterRead(float[] d, int ch)
    {
        if (f == null) return; lock (f) { if (!f.CanWrite) return; chans = ch; if (b.Length < d.Length * 2) b = new byte[d.Length * 2]; for (int i = 0; i < d.Length; i++) { short v = (short)(Mathf.Clamp(d[i], -1, 1) * 32767); b[i * 2] = (byte)v; b[i * 2 + 1] = (byte)(v >> 8); d[i] = 0; } f.Write(b, 0, d.Length * 2); n += d.Length * 2; }
    }
    void OnDestroy() => Close(); void OnApplicationQuit() => Close();
    void Close() { if (f == null) return; lock (f) { if (!f.CanWrite) return; f.Seek(0, SeekOrigin.Begin); using var w = new BinaryWriter(f); w.Write("RIFF".ToCharArray()); w.Write((int)(36 + n)); w.Write("WAVEfmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)chans); w.Write(rate); w.Write(rate * chans * 2); w.Write((short)(chans * 2)); w.Write((short)16); w.Write("data".ToCharArray()); w.Write((int)n); } }
}
