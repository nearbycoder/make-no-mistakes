using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
/// Finds everything, switches zones on and off, and starts either the title screen or another go.
public class Game : MonoBehaviour
{
    public static Game I; public static bool Again;     // true when coming back from an ending
    public Player player; public Look look; public Light sun; public Material[] keep; public Texture2D[] art;
    [HideInInspector] public Nigel nigel; [HideInInspector] public Story story; [HideInInspector] public FX fx;
    readonly Dictionary<string, Tag> tags = new(); Zone[] zones; public Zone Here { get; private set; }
    public Dictionary<string, Texture2D> Art = new();
    void Awake()
    {
        I = this; Application.targetFrameRate = Application.isMobilePlatform ? 60 : -1;
        foreach (var t in FindObjectsByType<Tag>(FindObjectsInactive.Include)) tags[t.id] = t;
        foreach (var a in art) if (a) Art[a.name] = a;
        zones = FindObjectsByType<Zone>(FindObjectsInactive.Include);
        gameObject.AddComponent<Snd>(); gameObject.AddComponent<Hud>(); nigel = gameObject.AddComponent<Nigel>(); fx = gameObject.AddComponent<FX>(); story = gameObject.AddComponent<Story>();
        gameObject.AddComponent<Autopilot>(); Cobot.Mode = 0; AudioListener.pause = false; Time.timeScale = 1;
    }
    public GameObject Go(string id) { if (tags.TryGetValue(id, out var t)) return t.gameObject; Debug.LogError("no tag " + id); return null; }
    public bool Has(string id) => tags.ContainsKey(id); public IEnumerable<string> Ids => tags.Keys;
    public T Get<T>(string id) where T : Component { var g = Go(id); return g ? g.GetComponentInChildren<T>(true) : null; }
    public Door Door(string id) => Get<Door>(id);
    public void OnUse(string id, System.Action a, string prompt = null) { var u = Get<Usable>(id); if (!u) return; u.act = a; u.on = a != null; if (prompt != null) u.prompt = prompt; }
    public void Show(string id, bool on) { var g = Go(id); if (g) g.SetActive(on); }
    public void Picture(string id, string tex) { var r = Go(id).GetComponentInChildren<Renderer>(true); foreach (var m in r.materials) if (m.name.StartsWith("art") || m.name.StartsWith("screen")) { m.SetTexture("_BaseMap", Art[tex]); if (m.HasProperty("_EmissionMap")) m.SetTexture("_EmissionMap", Art[tex]); } }
    /// Draws every room once where nobody can see it, so that the graphics card meets each material now and not in the middle of a joke.
    public bool Warming { get; private set; } static bool warm;
    public IEnumerator Warm()
    {
        if (warm || Autopilot.On && !Autopilot.Has("-warm")) { Page(1); yield break; }
        warm = Warming = true; var cam = player.cam; var rt = new RenderTexture(320, 180, 24, RenderTextureFormat.Default); var at = cam.transform.position; cam.targetTexture = rt; look.Blur(true); float t0 = Time.realtimeSinceStartup;
        for (int i = 0; i < zones.Length; i++)
        {
            Place(zones[i]); cam.transform.position = zones[i].area.center; cam.cullingMatrix = Matrix4x4.Ortho(-3000, 3000, -3000, 3000, -3000, 3000) * cam.worldToCameraMatrix; Page(i / (float)zones.Length); yield return null;
            if (Time.realtimeSinceStartup - t0 > 40) break;   // a very slow machine: it can meet the rest as it goes
        }
        yield return null; cam.ResetCullingMatrix(); cam.targetTexture = null; cam.transform.position = at; rt.Release(); Destroy(rt); look.Blur(false); Warming = false; Debug.Log($"warm {Time.realtimeSinceStartup - t0:0.0}s"); Page(1);
    }
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SamWarm(float p); static void Page(float p) => SamWarm(p);
#else
    static void Page(float p) { }
#endif
    public void Enter(Zone z) { Place(z); Snd.Loop(z.bed); Snd.Room(z); if (story && story.roaming) Hud.I.Arrive(z.name); }
    void Place(Zone z)
    {
        Here = z; foreach (var o in zones) { foreach (var g in o.own) if (g) g.SetActive(o == z); bool on = o == z || z.near.Contains(o.name); if (o.gameObject.activeSelf != on) o.gameObject.SetActive(on); }
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = z.ambient; RenderSettings.fog = z.fogDensity > 0; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = z.fog; RenderSettings.fogDensity = z.fogDensity;
        RenderSettings.skybox = z.sky; player.cam.clearFlags = z.sky ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; player.cam.backgroundColor = z.fog; look.zone = z.exposure; sun.gameObject.SetActive(z.name == "Outside" || z.sun);
    }
    public void EnterNamed(string n) => Enter(zones.First(z => z.name == n));
    public void Tick(Vector3 p) { if (Here && Here.area.Contains(p)) return; foreach (var z in zones) if (z.area.Contains(p)) { Enter(z); return; } }
    void Update() { if (story.roaming) Tick(player.transform.position + Vector3.up); }
    public static void Restart(bool again) { Again = again; SceneManager.LoadScene(0); }
}
