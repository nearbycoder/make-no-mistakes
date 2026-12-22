using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// Photographs the baked scene from script/tour.txt without making a build:  script/unity.sh Photos.Run [-only gallery,choice]   -> .work/photos
public static class Photos
{
    public static void Run()
    {
        var a = System.Environment.GetCommandLineArgs().ToList(); int oi = a.IndexOf("-only"); var only = oi >= 0 ? a[oi + 1].Split(',') : null; ShaderUtil.allowAsyncCompilation = false; if (EditorSceneManager.GetActiveScene().name != "Game") EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        var g = Object.FindFirstObjectByType<Game>(); var cam = g.player.cam; var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; var dir = "../.work/photos"; Directory.CreateDirectory(dir); if (only == null) foreach (var f in Directory.GetFiles(dir)) File.Delete(f);
        var zones = Object.FindObjectsByType<Zone>(FindObjectsInactive.Include); var tags = Object.FindObjectsByType<Tag>(FindObjectsInactive.Include); g.look.volume.sharedProfile.TryGet(out ColorAdjustments ca); int n = 0;
        foreach (var l in File.ReadAllLines("../script/tour.txt"))
        {
            var v = l.Split(','); if (v.Length < 6 || only != null && !only.Contains(v[0])) continue; float F(int i) => float.Parse(v[i], CultureInfo.InvariantCulture); var p = new Vector3(F(1), F(2), F(3)); var z = zones.FirstOrDefault(k => k.area.Contains(p)) ?? zones[0]; if (v.Length > 6) foreach (var on in v[6].Split('+')) if (on != "") tags.First(t => t.id == on.TrimStart('-')).gameObject.SetActive(on[0] != '-');
            foreach (var o in zones) { o.gameObject.SetActive(o == z || z.near.Contains(o.name)); foreach (var q in o.own) q.SetActive(o == z); } RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = z.ambient; RenderSettings.fog = z.fogDensity > 0; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = z.fog; RenderSettings.fogDensity = z.fogDensity; RenderSettings.skybox = z.sky; cam.clearFlags = z.sky ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.backgroundColor = z.fog; g.sun.gameObject.SetActive(z.name == "Outside"); ca.postExposure.Override(z.exposure);
            cam.fieldOfView = v.Length > 7 ? F(7) : 70; cam.transform.SetPositionAndRotation(p, Quaternion.Euler(F(4), F(5), 0)); cam.Render(); cam.Render(); RenderTexture.active = rt; var t = new Texture2D(1280, 720, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); File.WriteAllBytes($"{dir}/{n++:00}_{v[0]}.jpg", t.EncodeToJPG(90)); RenderTexture.active = null;
        }
        ca.postExposure.Override(0); cam.targetTexture = null; cam.fieldOfView = 70; Debug.Log("SAM photos " + n); if (Application.isBatchMode) EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
    }
}
