using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// Photographs the baked scene from script/tour.txt without making a build:  script/unity.sh Photos.Run [-only gallery,choice] [-tour other.txt]   -> .work/photos
public static class Photos
{
    public static void Run()
    {
        var a = System.Environment.GetCommandLineArgs().ToList(); int oi = a.IndexOf("-only"); var only = oi >= 0 ? a[oi + 1].Split(',') : null; ShaderUtil.allowAsyncCompilation = false; if (EditorSceneManager.GetActiveScene().name != "Game") EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        var g = Object.FindFirstObjectByType<Game>(); var cam = g.player.cam; var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; var dir = "../.work/photos"; Directory.CreateDirectory(dir); if (only == null) foreach (var f in Directory.GetFiles(dir)) File.Delete(f);
        var zones = Object.FindObjectsByType<Zone>(FindObjectsInactive.Include); var tags = Object.FindObjectsByType<Tag>(FindObjectsInactive.Include); g.look.volume.sharedProfile.TryGet(out ColorAdjustments ca); int n = 0;
        foreach (var l in File.ReadAllLines(a.IndexOf("-tour") is var ti and >= 0 ? a[ti + 1] : "../script/tour.txt"))
        {
            var v = l.Split(','); if (v.Length < 6 || only != null && !only.Contains(v[0])) continue; float F(int i) => float.Parse(v[i], CultureInfo.InvariantCulture); var p = new Vector3(F(1), F(2), F(3)); var z = zones.FirstOrDefault(k => k.area.Contains(p)) ?? zones[0]; if (v.Length > 6) foreach (var on in v[6].Split('+')) if (on != "") tags.First(t => t.id == on.TrimStart('-')).gameObject.SetActive(on[0] != '-');
            foreach (var o in zones) { o.gameObject.SetActive(o == z || z.near.Contains(o.name)); foreach (var q in o.own) q.SetActive(o == z); } RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = z.ambient; RenderSettings.fog = z.fogDensity > 0; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = z.fog; RenderSettings.fogDensity = z.fogDensity; RenderSettings.skybox = z.sky; cam.clearFlags = z.sky ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.backgroundColor = z.fog; g.sun.gameObject.SetActive(z.name == "Outside" || z.sun); ca.postExposure.Override(z.exposure);
            cam.fieldOfView = v.Length > 7 ? F(7) : 70; cam.transform.SetPositionAndRotation(p, Quaternion.Euler(F(4), F(5), 0)); cam.Render(); cam.Render(); RenderTexture.active = rt; var t = new Texture2D(1280, 720, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); File.WriteAllBytes($"{dir}/{n++:00}_{v[0]}.jpg", t.EncodeToJPG(90)); RenderTexture.active = null;
        }
        ca.postExposure.Override(0); cam.targetTexture = null; cam.fieldOfView = 70; Debug.Log("SAM photos " + n); if (Application.isBatchMode) EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
    }

    /// Every model seen from the front and from its left, to check that the front is where the layout expects it (+z):  script/unity.sh Photos.Models   -> .work/models
    public static void Models()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); ShaderUtil.allowAsyncCompilation = false; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.white * .55f; Kit.Begin(); Kit.Cur = null; const int W = 260, N = 6; var names = Directory.GetFiles("Assets/Models", "*.fbx").Concat(Directory.GetFiles("Assets/Scans", "*.fbx", SearchOption.AllDirectories)).Select(Path.GetFileNameWithoutExtension).Distinct().Where(n => !n.Contains("tree") && !n.StartsWith("field") && !n.StartsWith("sam_dot")).ToArray();
        var sun = new GameObject("sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(35, 215, 0); sun.intensity = 1.3f; var cam = new GameObject("cam").AddComponent<Camera>(); cam.fieldOfView = 24; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.32f, .4f, .5f); cam.nearClipPlane = .01f; cam.farClipPlane = 500; var rt = new RenderTexture(W, W, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; var dir = "../.work/models"; Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir)) File.Delete(f); int page = 0;
        foreach (var set in names.Select((n, i) => (n, i)).GroupBy(p => p.i / 24))
        {
            var t = new Texture2D(W * N, W * 8, TextureFormat.RGB24, false); int c = 0; foreach (var (n, _) in set)
            {
                var g = Kit.Prop(n, 0, 0, 0, 0, 1, "s_kiosk", null, "-", null, null, false); var rs = g.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) { Object.DestroyImmediate(g); continue; } var b = rs.Select(r => r.bounds).Aggregate((a, d) => { a.Encapsulate(d); return a; }); int col = c % 3 * 2, row = 7 - c / 3; c++;
                for (int v = 0; v < 2; v++) { var d = Quaternion.Euler(-16, v * 90, 0) * Vector3.forward; cam.transform.position = b.center + d * b.extents.magnitude * 4.9f; cam.transform.LookAt(b.center); cam.Render(); RenderTexture.active = rt; t.ReadPixels(new Rect(0, 0, W, W), (col + v) * W, row * W); RenderTexture.active = null; }
                Object.DestroyImmediate(g); Debug.Log($"MODEL {page} {c} {n}");
            }
            t.Apply(); File.WriteAllBytes($"{dir}/{page++}.jpg", t.EncodeToJPG(88));
        }
        AssetDatabase.DeleteAsset("Assets/Materials/Art/screen_s_kiosk.mat"); Debug.Log("SAM models " + names.Length);
    }

    /// Every kind of prop where it stands, seen from its front:  script/unity.sh Photos.Props   -> .work/props   (big ones are skipped, repeats in the same room too)
    public static void Props()
    {
        ShaderUtil.allowAsyncCompilation = false; EditorSceneManager.OpenScene("Assets/Scenes/Game.unity"); var g = Object.FindFirstObjectByType<Game>(); var cam = g.player.cam; const int W = 400, H = 300, N = 5; var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; cam.fieldOfView = 50; cam.nearClipPlane = .02f; g.look.volume.sharedProfile.TryGet(out ColorAdjustments ca); var dir = "../.work/props"; Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir)) File.Delete(f);
        var skip = "frame sign light_panel doorframe door plinth fence rail pipe window grass_medium_01 rock_07 shrub_03 field button_cap push_cap push_plate keypad_key lift_door lift vault_frame dandelion_01 celandine_01 periwinkle_plant lemon tree_small_02 island_tree_01 island_tree_02 paperclip_low agi agi_sheet cobot_upper cobot_fore cobot_hand".Split(' '); var zones = Object.FindObjectsByType<Zone>(FindObjectsInactive.Include); var seen = new System.Collections.Generic.HashSet<string>(); var tiles = new System.Collections.Generic.List<Texture2D>();
        foreach (var z in zones.OrderBy(z => z.name)) { foreach (var o in zones) { o.gameObject.SetActive(o == z || z.near.Contains(o.name)); foreach (var q in o.own) if (q) q.SetActive(o == z); } RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = z.ambient; RenderSettings.fog = false; RenderSettings.skybox = z.sky; cam.clearFlags = z.sky ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; g.sun.gameObject.SetActive(z.name == "Outside" || z.sun); ca.postExposure.Override(z.exposure + .5f);
            foreach (var t in z.GetComponentsInChildren<Transform>(true).Where(t => t.childCount > 0 && t.GetChild(0).name == t.name && t.GetComponentInChildren<MeshRenderer>(true)))
            {
                if (skip.Contains(t.name) || !seen.Add(z.name + t.name + Mathf.Round(t.eulerAngles.y / 45) + (t.name is "monitor" or "desk" or "keyboard" or "mug" or "mouse" or "partition" or "rack" or "cobot_base" ? "" : Mathf.Round(t.position.x) + "," + Mathf.Round(t.position.z)))) continue; var up = new System.Collections.Generic.List<GameObject>(); for (var a = t; a; a = a.parent) if (!a.gameObject.activeSelf) { a.gameObject.SetActive(true); up.Add(a.gameObject); }
                var b = t.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, d) => { a.Encapsulate(d); return a; }); float r0 = Mathf.Clamp(b.extents.magnitude, .22f, 3); var d0 = t.rotation * Quaternion.Euler(-20, 25, 0) * Vector3.forward; d0.y = Mathf.Max(d0.y, .2f); cam.transform.position = b.center + d0.normalized * r0 * 3; cam.transform.LookAt(b.center); cam.Render(); cam.Render(); RenderTexture.active = rt; var x = new Texture2D(W, H, TextureFormat.RGB24, false); x.ReadPixels(new Rect(0, 0, W, H), 0, 0); tiles.Add(x); RenderTexture.active = null; foreach (var u in up) u.SetActive(false); Debug.Log($"PROP {(tiles.Count - 1) / 40} {(tiles.Count - 1) % 40 / N + 1}.{(tiles.Count - 1) % N + 1} {z.name}/{t.name} {t.position:0.0} yaw {t.eulerAngles.y:0}");
            } }
        for (int p = 0; p * 40 < tiles.Count; p++) { var t = new Texture2D(W * N, H * 8, TextureFormat.RGB24, false); for (int i = 0; i < 40 && p * 40 + i < tiles.Count; i++) t.SetPixels32(i % N * W, (7 - i / N) * H, W, H, tiles[p * 40 + i].GetPixels32()); File.WriteAllBytes($"{dir}/{p}.jpg", t.EncodeToJPG(86)); }
        ca.postExposure.Override(0); cam.targetTexture = null; Debug.Log("SAM props " + tiles.Count); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
    }
}
