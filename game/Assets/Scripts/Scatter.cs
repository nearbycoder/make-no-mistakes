using System.Collections.Generic;
using UnityEngine;
/// Many copies of one thing, drawn on the graphics card: grass, and Sams.
public class Scatter : MonoBehaviour
{
    public Mesh mesh, farMesh; public Material[] mats; public int count = 500, seed = 1; public float radius = 20, hole, grid, farAt = 1e9f, cullAt = 1e9f; public Vector2 scale = Vector2.one; public Vector3 meshOffset; public float from = 6; public Rect skip; public float path; public Color tint = Color.white; public float edge; public bool up, flat;   // light every blade like the ground it stands on
   
    class Patch { public readonly List<Matrix4x4> all = new(); public readonly List<Vector3> at = new(); public Matrix4x4[] m; public Bounds b; }
    readonly Dictionary<Vector2Int, Patch> patches = new(); Patch[] list; readonly Matrix4x4[] few = new Matrix4x4[454]; readonly Plane[] planes = new Plane[6]; float Cell => grid > 0 ? grid * 6 : 4;
    public float lift;   // 0 to 1: how many have appeared, nearest first
    void Awake()
    {
        if (up) { mesh = Instantiate(mesh); var n0 = mesh.normals; for (int i = 0; i < n0.Length; i++) n0[i] = (Vector3.up * 1.6f + n0[i] * .5f).normalized; mesh.normals = n0; } if (Application.isMobilePlatform || Application.platform == RuntimePlatform.WebGLPlayer) { if (grid <= 0) { count /= 2; scale *= 1.25f; } cullAt = Mathf.Min(cullAt, grid > 0 ? cullAt : 16); }
        if (tint != Color.white) { mats = (Material[])mats.Clone(); for (int i = 0; i < mats.Length; i++) { mats[i] = new Material(mats[i]); mats[i].SetColor("_BaseColor", mats[i].GetColor("_BaseColor") * tint); } }
        var r = new System.Random(seed); float R(float a, float b) => a + (float)r.NextDouble() * (b - a);
        if (grid > 0) { int n = Mathf.RoundToInt(Mathf.Sqrt(count)); for (int z = 0; z < n; z++) for (int x = 0; x < n; x++) { var p = new Vector3((x - (n - 1) / 2f) * grid, 0, (z - (n - 1) / 2f) * grid); if (Mathf.Abs(p.x) < hole && Mathf.Abs(p.z) < hole) continue; Add(p, 0, 1); } }
        else for (int i = 0; i < count; i++) { float a = R(0, 6.283f), d = Mathf.Sqrt(R(hole * hole / radius / radius, 1)) * radius, thin = edge > 0 ? Mathf.Clamp01((radius - d) / edge) : 1; if (thin < 1 && R(0, 1) > thin + .06f) continue; Add(new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d), R(0, 360), R(scale.x, scale.y) * Mathf.Lerp(.55f, 1, thin)); }
        var mb = mesh.bounds; list = new Patch[patches.Count]; int l = 0;
        foreach (var c in patches.Values) { c.m = c.all.ToArray(); c.b = new Bounds(c.at[0], Vector3.zero); for (int i = 0; i < c.m.Length; i++) { var o = c.m[i].MultiplyPoint3x4(mb.center); c.b.Encapsulate(new Bounds(o, Vector3.one * (mb.extents.magnitude * 2 * c.m[i].lossyScale.y))); } c.all.Clear(); list[l++] = c; }
        if (up && !farMesh) { farMesh = Thin(mesh, 3, 1.7f); farAt = Mathf.Min(farAt, 7); }
        lift = 1;
    }
    void Add(Vector3 p, float y, float s) { p += transform.position; if (skip.width > 0 && skip.Contains(new Vector2(p.x, p.z))) return; if (path > 0 && Mathf.Abs(p.z - transform.position.z) < path) return; if (grid <= 0 && Physics.Raycast(p + Vector3.up * from, Vector3.down, out var h, 12, ~0, QueryTriggerInteraction.Ignore)) { if (!flat && (h.point.y > transform.position.y + 1.2f || h.normal.y < .8f || h.collider is BoxCollider && h.point.y > .05f)) return; p.y = h.point.y; } var key = new Vector2Int(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell)); if (!patches.TryGetValue(key, out var c)) patches[key] = c = new Patch(); c.at.Add(p); var q = Quaternion.Euler(0, y, 0); c.all.Add(Matrix4x4.TRS(p + q * meshOffset * s, q, Vector3.one * s)); }
    /// From a distance: one blade in three, and wider.
    static Mesh Thin(Mesh m, int keep, float wide)
    {
        var v = m.vertices; var t = m.triangles; var id = new int[v.Length]; var seen = new Dictionary<Vector3, int>(); for (int i = 0; i < v.Length; i++) id[i] = seen.TryGetValue(v[i], out int f) ? f : seen[v[i]] = i;
        int Root(int a) { while (id[a] != a) a = id[a] = id[id[a]]; return a; }
        for (int i = 0; i < t.Length; i += 3) { id[Root(t[i])] = Root(t[i + 1]); id[Root(t[i + 1])] = Root(t[i + 2]); }
        var mid = new Dictionary<int, (Vector3 sum, int n, int k)>(); for (int i = 0; i < v.Length; i++) { int r = Root(i); mid.TryGetValue(r, out var o); mid[r] = (o.sum + v[i], o.n + 1, o.n == 0 ? mid.Count : o.k); }
        var tris = new List<int>(); for (int i = 0; i < t.Length; i += 3) if (mid[Root(t[i])].k % keep == 0) { tris.Add(t[i]); tris.Add(t[i + 1]); tris.Add(t[i + 2]); }
        for (int i = 0; i < v.Length; i++) { var o = mid[Root(i)]; var c = o.sum / o.n; v[i] = new Vector3(c.x + (v[i].x - c.x) * wide, v[i].y, c.z + (v[i].z - c.z) * wide); }
        var q = Instantiate(m); q.vertices = v; q.triangles = tris.ToArray(); q.RecalculateBounds(); q.Optimize(); return q;
    }
    void Update()
    {
        var cam = Game.I.player.cam; GeometryUtility.CalculateFrustumPlanes(cam, planes); var c = cam.transform.position; float lim = lift < 1 ? Mathf.Min(cullAt, lift * radius) : cullAt;
        foreach (var p in list)
        {
            float d = Mathf.Sqrt(p.b.SqrDistance(c)); if (d > lim || !GeometryUtility.TestPlanesAABB(planes, p.b)) continue; var m = d < farAt || !farMesh ? mesh : farMesh;
            if (Vector3.Distance(p.b.center, c) + p.b.extents.magnitude <= lim) { for (int i = 0; i < p.m.Length; i += 454) Draw(m, p.m, Mathf.Min(454, p.m.Length - i), i); continue; }
            int n = 0; for (int i = 0; i < p.m.Length; i++) if ((p.at[i] - c).sqrMagnitude <= lim * lim) { few[n++] = p.m[i]; if (n == few.Length) { Draw(m, few, n); n = 0; } } if (n > 0) Draw(m, few, n);   // the edge of what can be seen
        }
    }
    void Draw(Mesh m, Matrix4x4[] t, int n, int from = 0) { for (int s = 0; s < m.subMeshCount; s++) Graphics.RenderMeshInstanced(new RenderParams(mats[Mathf.Min(s, mats.Length - 1)]) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off }, m, s, t, n, from); }
}
