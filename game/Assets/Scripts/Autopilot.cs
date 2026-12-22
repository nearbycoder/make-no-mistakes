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
    static string[] args; static string[] Args => args ??= Application.platform == RuntimePlatform.WebGLPlayer ? Application.absoluteURL.Split('?', '&', '#').Skip(1).SelectMany(s => s.Split('=')).Select((s, i) => s is "ending" or "fast" or "shots" or "pace" or "seen" or "touch" or "tour" or "title" ? "-" + s : s).ToArray() : Environment.GetCommandLineArgs();
    public static bool Has(string a) => Args.Contains(a);
    static string Val(string a, string d = null) { int i = Array.IndexOf(Args, a); return i >= 0 && i + 1 < Args.Length ? Args[i + 1] : d; }
    public static string Goal => Val("-ending"); public static string TitleOf => Val("-title"); public static bool On => Goal != null || Has("-tour"); public static bool Prologue => Goal == "prologue"; public static bool Stay => Goal != null;
    public static float Pace => float.Parse(Val("-pace", "0.12"), System.Globalization.CultureInfo.InvariantCulture);
    static float yes; public static bool? Yes() { if (Time.time < yes) return null; yes = Time.time + (Nigel.Fast ? .1f : .7f); return true; }
    static int shots; RenderTexture rt; Game G; Player P; string dir; bool failed; static readonly List<string> errors = new();
    void Awake() { if (!On) return; Nigel.Fast = Has("-fast"); Application.runInBackground = true; if (Nigel.Fast && Application.isBatchMode) Time.captureDeltaTime = Val("-shots") == null ? 1 / 40f : 1 / 24f; Application.logMessageReceived += Log; if (Val("-seen") != null) { int n = int.Parse(Val("-seen")); for (int i = 0; i < n; i++) Endings.Store["end." + Endings.All[i].id] = "1"; Endings.Runs = n; Endings.Last = n > 0 ? Endings.All[n - 1].id : ""; } }
    void OnDestroy() => Application.logMessageReceived -= Log;
    static void Log(string m, string s, LogType t) { if (t is LogType.Error or LogType.Exception or LogType.Assert) { if (errors.Count < 12) errors.Add(m + " " + s.Split('\n').FirstOrDefault()); } }
    void Start()
    {
        if (!On) { if (TitleOf != null && Val("-shots") != null) StartCoroutine(TitleShots()); return; } G = Game.I; P = G.player; dir = Val("-shots"); if (dir != null) { Directory.CreateDirectory(dir); Canvases(); Nigel.OnLine = (id, len) => { if (this) StartCoroutine(Shot(id, len * .6f)); }; }
        Film(); StartCoroutine(Has("-tour") ? Tour() : Watch(Drive())); if (Goal != null) StartCoroutine(Timeout());
    }
    void Canvases()
    {   // no window: hang the glass in front of the camera so that it is in the picture
        rt = new RenderTexture(int.Parse(Val("-w", "1600")), int.Parse(Val("-h", "900")), 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 }; P.cam.targetTexture = rt; if (Has("-clean")) return;
        var c = GameObject.Find("HUD").GetComponent<Canvas>(); c.renderMode = RenderMode.WorldSpace; c.GetComponent<UnityEngine.UI.CanvasScaler>().enabled = false; var r = (RectTransform)c.transform; r.SetParent(P.cam.transform, false); r.sizeDelta = new Vector2(1080f * rt.width / rt.height, 1080); StartCoroutine(Fit());
        IEnumerator Fit() { while (true) { foreach (var g in c.GetComponentsInChildren<UnityEngine.UI.Graphic>()) { var m = g.materialForRendering; if (m) m.SetInt("unity_GUIZTestMode", 8); } float d = .6f; r.localPosition = new Vector3(0, 0, d); r.localRotation = Quaternion.identity; r.localScale = Vector3.one * (2 * d * Mathf.Tan(P.cam.fieldOfView * Mathf.Deg2Rad / 2) / 1080); yield return null; } }
    }
    /// -film from,to  saves every frame between two moments (30 a second), and the log says when each line was spoken. 0,0 only writes the log
    float filmA, filmB; int frames; void Film() { if (Val("-film") == null) return; AudioListener.volume = 0; var v = Val("-film").Split(','); filmA = float.Parse(v[0], System.Globalization.CultureInfo.InvariantCulture); filmB = float.Parse(v[1], System.Globalization.CultureInfo.InvariantCulture); Time.captureDeltaTime = 1 / 30f; Nigel.OnLine = (id, len) => Debug.Log($"FILM {Time.timeSinceLevelLoad - filmA:0.000} {id} {len:0.00}"); if (filmB > 0) StartCoroutine(Roll()); IEnumerator Roll() { while (Time.timeSinceLevelLoad < filmA) yield return null; while (Time.timeSinceLevelLoad < filmB) { Save("f"); frames++; yield return null; } Application.Quit(); } }
    /// -title <ending> -shots <folder>: the title screen as it looks after that ending
    IEnumerator TitleShots() { G = Game.I; P = G.player; dir = Val("-shots"); Directory.CreateDirectory(dir); Time.captureDeltaTime = 1 / 24f; Canvases(); if (Val("-film") != null) { Film(); yield break; } foreach (var (at, n) in new[] { (4.4f, "typo"), (9.5f, "title") }) { while (Time.timeSinceLevelLoad < at) yield return null; Save(TitleOf + "_" + n); } Application.Quit(); }
    IEnumerator Shot(string name, float wait) { yield return new WaitForSeconds(wait); Save(name); }
    /// All six directions, a little wider than a quarter turn so that the edges overlap, and where the interesting things are. For the website.
    IEnumerator Pano(string n, Vector3 p)
    {
        if (G.look.volume.profile.TryGet(out UnityEngine.Rendering.Universal.Vignette vg)) vg.active = false; if (G.look.volume.profile.TryGet(out UnityEngine.Rendering.Universal.FilmGrain fg)) fg.active = false;
        P.cam.fieldOfView = 94; P.cam.aspect = 1; foreach (var (a, b, k) in new[] { (0f, 0f, "f"), (0f, 90f, "r"), (0f, 180f, "b"), (0f, 270f, "l"), (-90f, 0f, "u"), (90f, 0f, "d") }) { P.cam.transform.rotation = Quaternion.Euler(a, b, 0); yield return null; Save(n + "." + k); }
        foreach (var t in FindObjectsByType<Tag>(FindObjectsInactive.Exclude)) { var r = t.GetComponentInChildren<Renderer>(); var c = r ? r.bounds.center : t.transform.position; if ((c - p).magnitude < 26) Debug.Log($"PANO {n} {t.id} {c.x - p.x:0.00} {c.y - p.y:0.00} {c.z - p.z:0.00}"); }
    }
    void Save(string name) { if (!rt) return; if (Application.isBatchMode) UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(P.cam, new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = rt }); var was = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply(); RenderTexture.active = was; File.WriteAllBytes($"{dir}/{shots++:0000}_{name}.jpg", t.EncodeToJPG(filmB > 0 ? 94 : 88)); Destroy(t); }
    IEnumerator Timeout() { float t0 = Time.realtimeSinceStartup, lim = float.Parse(Val("-limit", Nigel.Fast ? "150" : "400")); while (Time.realtimeSinceStartup - t0 < lim) yield return null; Fail("took too long in beat " + G.story.Beat + " at " + P.transform.position); }
    bool fell; void LateUpdate() { if (!On || !P || fell) return; var p = P.transform.position; if (p.y < -.4f && G.Here && G.Here.name is not "Shaft" and not "Garden") { fell = true; Debug.LogError($"FELL at {p} in {G.Here.name} beat {G.story.Beat}: floor {(Physics.Raycast(new Vector3(p.x, 2, p.z), Vector3.down, out var h, 9) ? h.collider.name + " " + h.point : "none")} cc={P.GetComponent<CharacterController>().enabled} dt={Time.deltaTime} step={P.GetComponent<CharacterController>().velocity}"); } }
    void Fail(string why) { if (failed) return; failed = true; Save("FAIL"); Finish("FAIL " + why); }
    static void Finish(string s) { Debug.Log($"AUTOPILOT {Goal}: {s} | heard {Nigel.Heard.Count}: {string.Join(" ", Nigel.Heard)} | errors {errors.Count}: {string.Join(" ;; ", errors)}"); Application.Quit(s.StartsWith("OK") && errors.Count == 0 ? 0 : 1); }
    public static void Ended(string id) { if (Goal == null) return; if (I && I.rt) I.Save("card_" + id); Finish(id == Goal ? "OK" : "FAIL wrong ending " + id); }
    static Autopilot I => Game.I.GetComponent<Autopilot>();
    IEnumerator Watch(IEnumerator e) { yield return e; }

    // ---------- legs and finger ----------
    IEnumerator Walk(params float[] xz) { for (int i = 0; i < xz.Length; i += 2) yield return To(xz[i], xz[i + 1]); }
    IEnumerator To(float x, float z)
    {
        P.auto = true; float t = 0, still = 0; Vector3 last = P.transform.position; while (true)
        {
            var d = new Vector3(x, 0, z) - P.transform.position; d.y = 0; if (d.magnitude < .3f || (P.transform.position - last).magnitude > 5) break; if (P.canMove) { float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; P.yaw = Mathf.MoveTowardsAngle(P.yaw, want, 420 * Time.deltaTime); P.pitch = Mathf.MoveTowards(P.pitch, 2, 60 * Time.deltaTime); P.autoMove = Mathf.Abs(Mathf.DeltaAngle(P.yaw, want)) < 25 ? Vector2.up * Mathf.Clamp01(d.magnitude * 1.4f) : Vector2.zero; t += Time.deltaTime; if ((P.transform.position - last).magnitude < .2f * Time.deltaTime) still += Time.deltaTime; else still = 0; last = P.transform.position; }
            else P.autoMove = Vector2.zero; if (still > 5) { Fail($"stuck at {P.transform.position} going to {x},{z}"); yield break; } yield return null;
        }
        P.autoMove = Vector2.zero;
    }
    IEnumerator Look(Vector3 at, float secs = .4f) { float t = 0; while (t < secs) { t += Time.deltaTime; var d = at - P.cam.transform.position; float y = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, p = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg; P.yaw = Mathf.MoveTowardsAngle(P.yaw, y, 500 * Time.deltaTime); P.pitch = Mathf.MoveTowards(P.pitch, p, 400 * Time.deltaTime); yield return null; } }
    IEnumerator Use(string id) { P.auto = true; P.autoMove = Vector2.zero; Usable u = null; float t = 0; while (!u) { u = G.Go(id)?.GetComponentInChildren<Usable>(false); yield return null; if ((t += Time.deltaTime) > 60) { Fail("never found " + id); yield break; } } t = 0; while (P.target != u) { var c = u.GetComponentInChildren<Collider>(); yield return Look(c.bounds.center, .1f); if ((t += Time.deltaTime) > 90) { Fail($"can't use {id} from {P.transform.position} target={P.target} on={u.on} act={u.act != null}"); yield break; } } u.Press(); yield return null; }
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
            case "reward": case "deploy": yield return Walk(-2, 3.5f, -5, 3.5f, -5.2f, 2.8f, -7.4f, 2.8f); yield return Use("vault_use"); yield return Wait(2); yield return Walk(-10.6f, 2.8f, -14.2f, 2.8f); yield return Heard("VOI.6"); yield return Quiet(); if (Goal == "reward") { yield return Walk(-1.8f, 1006.3f); yield return Use("reward"); } else { yield return Walk(1.8f, 1006); yield return Use("portal"); } break;
            case "paperclips": case "pause": case "board": case "citation":
                yield return Walk(Out); yield return Quiet(); yield return Walk(A); if (Goal == "citation") { yield return Walk(-2.5f, 40); yield return Heard("A.3"); yield return Walk(-6, 40, -9, 40); yield return Heard("HAL.5"); yield return Walk(-14, 40, -18.5f, 40); break; }
                yield return Walk(-2.5f, 45, -2.5f, 48.2f); yield return Quiet(); if (Goal == "board") { yield return Walk(-2.6f, 48.9f); yield return Use("ceo_sit"); break; }
                yield return Walk(-3.5f, 48.2f, -10.6f, 48.2f, -14, 48.2f); yield return Quiet(); yield return Walk(-15.55f, 54.6f); yield return Use("key2"); yield return Wait(6); yield return Use("key2"); yield return Wait(6); yield return Use("key3"); yield return Wait(3); yield return Quiet(); yield return Walk(-17, 54.8f, -17, 57.35f); yield return Heard("LFT.4"); yield return Wait(2); yield return Walk(-400, -17, -400, -8.6f); yield return Heard("AGI.5"); yield return Quiet(); yield return Use(Goal == "pause" ? "pause" : "ship"); break;
            default:
                yield return Walk(Out); yield return Quiet(); yield return Walk(B); if (Goal == "limit") { yield return Walk(2.5f, 39); yield return Heard("B.2"); yield return Quiet(); for (int i = 0; i < 6; i++) { yield return Use("regen"); yield return Wait(.5f); yield return Quiet(); } yield return Heard("LIM.2"); yield return Walk(2.4f, 47.6f); yield return Use("upgrade"); break; }
                yield return Walk(2.5f, 50, 2.5f, 53.5f); yield return Quiet(); if (Goal == "vibe") { yield return Walk(7, 57, 11.5f, 57, 15.4f, 57); yield return Quiet(); yield return Walk(18.4f, 57); yield return Use("accept"); break; }
                if (Goal == "lemon") { yield return Walk(10, 58, 10, 64); yield return Quiet(); yield return Walk(10, 70.2f); yield return Use("inject"); break; }
                yield return Walk(4, 58, 4, 64, 4, 71); yield return Quiet(); if (Goal == "onebit") { yield return Walk(4, 80, 4, 91.6f); yield return Quiet(); while (!Nigel.Heard.Contains("UNP.3")) { yield return Use("plug"); yield return Wait(1); yield return Quiet(); } break; }
                yield return Walk(4, 81.9f, -10, 82, -14.6f, 82, -18.4f, 82); yield return Quiet(); yield return Walk(-26, 82, -32.4f, 82, -38.2f, 82); yield return Heard("DEP.5"); yield return Quiet(); yield return Use("grave"); break;
        }
    }
    void StopAllShots() => Nigel.OnLine = null;
    /// Stand in a list of places and take a picture of each: "name,x,y,z,pitch,yaw;..."
    IEnumerator Tour()
    {
        yield return new WaitForSeconds(3); StopCoroutine(nameof(G.story)); G.story.StopAllCoroutines(); StopAllShots(); G.nigel.StopAllCoroutines(); G.nigel.Hush(); Hud.I.StopAllCoroutines(); Hud.I.Cut(Color.clear); G.story.enabled = false; G.story.roaming = false; P.enabled = false; P.cam.fieldOfView = 70; Hud.I.Playing = false; foreach (var s in File.ReadAllText(Val("-tour")).Split(new[] { ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)) { var v = s.Split(','); if (v.Length < 6) continue; float F(int i) => float.Parse(v[i], System.Globalization.CultureInfo.InvariantCulture); if (v.Length > 6) foreach (var on in v[6].Split('+')) if (on != "") { bool off = on[0] == '-'; G.Show(off ? on[1..] : on, !off); } var p = new Vector3(F(1), F(2), F(3)); G.Enter(FindObjectsByType<Zone>(FindObjectsInactive.Include).Where(z => z.area.Contains(p)).DefaultIfEmpty(G.Here).First()); P.cam.fieldOfView = v.Length > 7 ? F(7) : 70; G.look.target = 0; G.look.Snap(); P.transform.position = p; P.cam.transform.SetPositionAndRotation(p, Quaternion.Euler(F(4), F(5), 0)); yield return new WaitForSeconds(.5f); if (Has("-pano")) { yield return Pano(v[0], p); continue; } Save(v[0]); } Debug.Log("AUTOPILOT tour done errors " + errors.Count + " " + string.Join(";;", errors)); Application.Quit();
    }
}
