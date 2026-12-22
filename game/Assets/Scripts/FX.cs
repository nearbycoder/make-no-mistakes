using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/// Paperclips, fire, sparks, and an agent's idea of a nicer office.
public class FX : MonoBehaviour
{
    // ---------- paperclips: they fall, they settle, the floor comes up ----------
    const int N = 48; float[,] h; readonly List<Matrix4x4[]> still = new(); int stillN; struct Fall { public Vector3 p, w; public Quaternion q; public float v; } readonly List<Fall> air = new(); readonly Matrix4x4[] buf = new Matrix4x4[454]; Vector3 mid; float rad, rate; Mesh pile; MeshRenderer pileR; Material clipMat; Mesh clip; public float Depth { get; private set; } bool clips; int cap;
    public void Clips(Vector3 centre, float radius, float perSecond)
    {
        rate = perSecond; if (clips) return; clips = true; mid = centre; rad = radius; h = new float[N + 1, N + 1]; cap = Application.isMobilePlatform ? 3500 : Application.platform == RuntimePlatform.WebGLPlayer ? 6000 : 14000;
        var g = Game.I.Go("clip_source"); clip = g.GetComponentInChildren<MeshFilter>(true).sharedMesh; clipMat = g.GetComponentInChildren<Renderer>(true).sharedMaterial;
        var o = new GameObject("pile", typeof(MeshFilter), typeof(MeshRenderer)); o.transform.position = centre; pile = new Mesh(); o.GetComponent<MeshFilter>().sharedMesh = pile; pileR = o.GetComponent<MeshRenderer>(); pileR.sharedMaterial = Game.I.keep.First(m => m.name == "clip_pile"); Rebuild();
    }
    public void Rate(float r) => rate = r;
    void Rebuild()
    {
        var v = new Vector3[(N + 1) * (N + 1)]; var u = new Vector2[v.Length]; var t = new List<int>(); float s = rad * 2 / N; for (int z = 0; z <= N; z++) for (int x = 0; x <= N; x++) { int i = z * (N + 1) + x; v[i] = new Vector3(x * s - rad, h[x, z] - .04f, z * s - rad); u[i] = new Vector2(x, z) * s; if (x < N && z < N && h[x, z] + h[x + 1, z] + h[x, z + 1] + h[x + 1, z + 1] > .06f) t.AddRange(new[] { i, i + N + 1, i + 1, i + 1, i + N + 1, i + N + 2 }); }
        pile.Clear(); pile.vertices = v; pile.uv = u; pile.triangles = t.ToArray(); pile.RecalculateNormals(); pile.RecalculateTangents(); pile.RecalculateBounds();
    }
    float owe, redo;
    void Clip()
    {
        float dt = Mathf.Min(Time.deltaTime, .05f); owe += rate * dt; float s = rad * 2 / N; int max = cap / 6;
        while (owe >= 1) { owe--; if (air.Count > max) { owe = 0; break; } float a = Random.value * 6.283f, d = Mathf.Sqrt(Random.value) * rad * .97f; air.Add(new Fall { p = mid + new Vector3(Mathf.Cos(a) * d, 17 + Random.value * 3, Mathf.Sin(a) * d), q = Random.rotation, w = Random.insideUnitSphere * 400, v = 2 + Random.value * 3 }); }
        for (int i = air.Count - 1; i >= 0; i--)
        {
            var f = air[i]; f.v += 9.8f * dt; f.p.y -= f.v * dt; f.q = Quaternion.Euler(f.w * dt) * f.q; var l = f.p - mid; int x = Mathf.Clamp(Mathf.RoundToInt((l.x + rad) / s), 0, N), z = Mathf.Clamp(Mathf.RoundToInt((l.z + rad) / s), 0, N);
            if (l.y <= h[x, z] + .03f)
            {   // land, and make the pile a little higher, sliding off anything too steep
                f.p.y = mid.y + h[x, z] + .02f; var flat = Quaternion.Euler(90 + Random.Range(-22, 22), Random.value * 360, Random.Range(-22, 22)); Settle(Matrix4x4.TRS(f.p, flat, Vector3.one * Random.Range(.3f, .5f)));
                for (int k = 0; k < 7; k++) { int bx = x, bz = z; for (int q = 0; q < 4; q++) { int nx = Mathf.Clamp(x + (q == 0 ? 1 : q == 1 ? -1 : 0), 0, N), nz = Mathf.Clamp(z + (q == 2 ? 1 : q == 3 ? -1 : 0), 0, N); if (h[nx, nz] < h[bx, bz] - s * .5f) { bx = nx; bz = nz; } } if (bx == x && bz == z) break; x = bx; z = bz; }
                h[x, z] += rise; air.RemoveAt(i); continue;
            }
            air[i] = f;
        }
        for (int i = 0; i < air.Count; i += 454) { int n = Mathf.Min(454, air.Count - i); for (int k = 0; k < n; k++) { var f = air[i + k]; buf[k] = Matrix4x4.TRS(f.p, f.q, Vector3.one * .42f); } Draw(buf, n); }
        for (int i = 0; i < still.Count; i++) Draw(still[i], i < still.Count - 1 || full ? 454 : stillN);
        if ((redo -= dt) < 0) { redo = .25f; Rebuild(); var p = Game.I.player.transform.position - mid; Depth = h[Mathf.Clamp(Mathf.RoundToInt((p.x + rad) / s), 0, N), Mathf.Clamp(Mathf.RoundToInt((p.z + rad) / s), 0, N)]; }
    }
    public float rise = .012f; bool full; int wrap;
    void Settle(Matrix4x4 m) { if (still.Count == 0 || stillN == 454) { if (still.Count * 454 >= cap) full = true; if (!full) { still.Add(new Matrix4x4[454]); stillN = 0; } } if (full) { wrap = (wrap + 1) % (still.Count * 454); still[wrap / 454][wrap % 454] = m; } else still[^1][stillN++] = m; }
    void Draw(Matrix4x4[] m, int n) { if (n > 0) Graphics.RenderMeshInstanced(new RenderParams(clipMat) { receiveShadows = true, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.BlendProbes, worldBounds = new Bounds(mid, Vector3.one * rad * 3) }, clip, 0, m, n); }

    // ---------- fire ----------
    readonly List<(Transform t, float size, Light l)> fires = new(); Mesh quad;
    static Mesh Quad() { var m = new Mesh { vertices = new[] { new Vector3(-.5f, 0), new Vector3(.5f, 0), new Vector3(-.5f, 1), new Vector3(.5f, 1) }, uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one }, triangles = new[] { 0, 2, 1, 1, 2, 3 } }; m.RecalculateNormals(); m.bounds = new Bounds(Vector3.up, Vector3.one * 5); return m; }
    public void Fire(Vector3 p, float size)
    {
        quad ??= Quad(); var g = new GameObject("fire"); g.transform.position = p; for (int i = 0; i < 4; i++) { var o = new GameObject("f", typeof(MeshFilter), typeof(MeshRenderer)); o.transform.SetParent(g.transform, false); o.transform.localPosition = new Vector3((i - 1.5f) * .24f * size, -.04f, (i % 2) * .16f * size); o.transform.localScale = new Vector3(.85f + .1f * (i % 2), i is 1 or 2 ? 1.5f : 1.05f, 1) * size; o.GetComponent<MeshFilter>().sharedMesh = quad; var r = o.GetComponent<MeshRenderer>(); r.sharedMaterial = Game.I.keep.First(m => m.name == "flame"); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        Light l = null; if (fires.Count % 2 == 0 && fires.Count < 10) { l = new GameObject("glow").AddComponent<Light>(); l.transform.SetParent(g.transform, false); l.transform.localPosition = Vector3.up * .7f * size; l.color = new Color(1, .5f, .18f); l.range = 7; l.intensity = 0; }
        fires.Add((g.transform, size, l)); g.transform.localScale = Vector3.zero; Snd.At("fire", p, .5f);
    }
    // ---------- sparks and confetti ----------
    ParticleSystem Burst(string mat, Vector3 p, int n, float speed, float grav, float life, Vector2 size, Gradient g, float stretch)
    {
        var s = new GameObject("burst").AddComponent<ParticleSystem>(); s.transform.position = p; s.Stop(); var m = s.main; m.duration = 1; m.loop = false; m.startSpeed = new ParticleSystem.MinMaxCurve(speed * .3f, speed); m.startLifetime = new ParticleSystem.MinMaxCurve(life * .4f, life); m.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y); m.gravityModifier = grav; m.startColor = new ParticleSystem.MinMaxGradient(g) { mode = ParticleSystemGradientMode.RandomColor }; m.maxParticles = 2000; m.startRotation3D = true; m.startRotationX = m.startRotationY = m.startRotationZ = new ParticleSystem.MinMaxCurve(0, 6.28f); m.stopAction = ParticleSystemStopAction.Destroy;
        var e = s.emission; e.rateOverTime = 0; e.SetBursts(new[] { new ParticleSystem.Burst(0, n) }); var sh = s.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = .1f; var c = s.collision; c.enabled = true; c.type = ParticleSystemCollisionType.World; c.quality = ParticleSystemCollisionQuality.Medium; c.bounce = .3f; c.lifetimeLoss = .2f;
        var r = s.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Game.I.keep.First(x => x.name == mat); if (stretch > 0) { r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = stretch; r.lengthScale = 1; } else { r.alignment = ParticleSystemRenderSpace.World; var rot = s.rotationOverLifetime; rot.enabled = true; rot.separateAxes = true; rot.x = rot.z = new ParticleSystem.MinMaxCurve(-5, 5); } s.Play(); return s;
    }
    static Gradient Grad(params Color[] c) => new() { colorKeys = c.Select((x, i) => new GradientColorKey(x, c.Length == 1 ? 0 : i / (c.Length - 1f))).ToArray() };
    public void Sparks(Vector3 p, int n = 60) { Burst("spark", p, n, 5, 1.2f, .9f, new Vector2(.006f, .014f), Grad(new Color(1, .75f, .35f) * 1, Color.white), .05f); Snd.At("spark", p, 1); }
    public void Confetti(Vector3 p, int n = 140) { var s = Burst("confetti", p, n, 7, .35f, 5, new Vector2(.03f, .06f), Grad(new Color(.9f, .3f, .2f), new Color(.95f, .7f, .2f), new Color(.2f, .6f, .6f), new Color(.92f, .9f, .85f)), 0); var l = s.limitVelocityOverLifetime; l.enabled = true; l.dampen = .08f; l.limit = 1.2f; }

    // ---------- "make the office better, make no mistakes" ----------
    class Loose { public Transform t; public Vector3 p, v, w, s; public Quaternion q; } readonly List<Loose> loose = new(); float mess; Vector3 pull;
    public void Mess(Bounds b, float amount) { mess = amount; if (loose.Count > 0) return; foreach (var r in FindObjectsByType<Tag>(FindObjectsInactive.Exclude)) if (r.id.StartsWith("loose") && b.Contains(r.transform.position)) loose.Add(new Loose { t = r.transform, p = r.transform.position, q = r.transform.rotation, s = r.transform.localScale, v = Random.insideUnitSphere, w = Random.onUnitSphere * Random.Range(15, 60) }); /* flying furniture mustn't shove Sam through a wall */ foreach (var l in loose) foreach (var c in l.t.GetComponentsInChildren<Collider>()) c.enabled = false; foreach (var l in loose) foreach (var r in l.t.GetComponentsInChildren<Renderer>()) { r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; } }
    /// The agent has another go: things swap materials and sizes.
    public void Refactor() { Snd.Play("glitch", .8f); var mats = loose.SelectMany(l => l.t.GetComponentsInChildren<Renderer>()).SelectMany(r => r.sharedMaterials).Distinct().ToArray(); if (mats.Length == 0) return; foreach (var l in loose) { if (Random.value < .55f) foreach (var r in l.t.GetComponentsInChildren<Renderer>()) r.sharedMaterials = r.sharedMaterials.Select(_ => mats[Random.Range(0, mats.Length)]).ToArray(); if (Random.value < .5f) l.s *= Random.value < .5f ? .4f : 1.8f; l.v = Random.insideUnitSphere; } }
    public int LooseCount => loose.Count;

    void Update()
    {
        if (clips) Clip(); float t = Time.time;
        for (int i = 0; i < fires.Count; i++) { var (f, s, l) = fires[i]; var c = Game.I.player.cam.transform.position - f.position; c.y = 0; f.rotation = Quaternion.LookRotation(-c); f.localScale = Vector3.MoveTowards(f.localScale, Vector3.one, Time.deltaTime * .7f); if (l) l.intensity = f.localScale.x * s * (5 + Mathf.PerlinNoise(t * 7, i) * 4); }
        if (loose.Count > 0) { float k = mess; for (int i = 0; i < loose.Count; i++) { var l = loose[i]; var goal = l.p + (l.v * 1.1f + Vector3.up * (.9f + .4f * Mathf.Sin(t * .7f + i * 1.7f))) * k; goal.y = Mathf.Clamp(goal.y, .02f, 2.6f); l.t.position = Vector3.Lerp(l.t.position, goal, 1 - Mathf.Exp(-1.4f * Time.deltaTime)); l.t.rotation = Quaternion.Slerp(l.t.rotation, Quaternion.Euler(l.w * (t * k)) * l.q, Time.deltaTime * 2); l.t.localScale = Vector3.Lerp(l.t.localScale, l.s, Time.deltaTime * 3); } }
    }
    public static IEnumerator Move(Transform t, Vector3 to, float secs) { var a = t.position; float k = 0; while (k < 1) { k += Time.deltaTime / secs; t.position = Vector3.Lerp(a, to, Mathf.SmoothStep(0, 1, k)); yield return null; } }
}
