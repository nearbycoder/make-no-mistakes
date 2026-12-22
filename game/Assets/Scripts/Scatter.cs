using System.Collections.Generic;
using UnityEngine;
/// Many copies of one thing, drawn on the graphics card: grass, and Sams.
public class Scatter : MonoBehaviour
{
    public Mesh mesh, farMesh; public Material[] mats; public int count = 500, seed = 1; public float radius = 20, hole, grid, farAt = 1e9f, cullAt = 1e9f; public Vector2 scale = Vector2.one; public Vector3 meshOffset; public float from = 6; public Rect skip; public float path; public bool up;   // light every blade like the ground it stands on
   
    readonly List<Matrix4x4> all = new(); readonly List<Vector3> at = new(); readonly Matrix4x4[] near = new Matrix4x4[454], far = new Matrix4x4[454]; readonly Plane[] planes = new Plane[6];
    public float lift;   // 0 to 1: how many have appeared, nearest first
    void Awake()
    {
        if (up) { mesh = Instantiate(mesh); var n0 = mesh.normals; for (int i = 0; i < n0.Length; i++) n0[i] = (Vector3.up * 1.6f + n0[i] * .5f).normalized; mesh.normals = n0; } if (Application.isMobilePlatform || Application.platform == RuntimePlatform.WebGLPlayer) { if (grid <= 0) { count /= 2; scale *= 1.25f; } cullAt = Mathf.Min(cullAt, grid > 0 ? cullAt : 16); }
        var r = new System.Random(seed); float R(float a, float b) => a + (float)r.NextDouble() * (b - a);
        if (grid > 0) { int n = Mathf.RoundToInt(Mathf.Sqrt(count)); for (int z = 0; z < n; z++) for (int x = 0; x < n; x++) { var p = new Vector3((x - (n - 1) / 2f) * grid, 0, (z - (n - 1) / 2f) * grid); if (Mathf.Abs(p.x) < hole && Mathf.Abs(p.z) < hole) continue; Add(p, 0, 1); } }
        else for (int i = 0; i < count; i++) { float a = R(0, 6.283f), d = Mathf.Sqrt(R(hole * hole / radius / radius, 1)) * radius; Add(new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d), R(0, 360), R(scale.x, scale.y)); }
        lift = 1;
    }
    void Add(Vector3 p, float y, float s) { p += transform.position; if (skip.width > 0 && skip.Contains(new Vector2(p.x, p.z))) return; if (path > 0 && Mathf.Abs(p.z - transform.position.z) < path) return; if (grid <= 0 && Physics.Raycast(p + Vector3.up * from, Vector3.down, out var h, 12, ~0, QueryTriggerInteraction.Ignore)) { if (h.point.y > transform.position.y + 1.2f || h.normal.y < .8f || h.collider is BoxCollider && h.point.y > .05f) return; p.y = h.point.y; } at.Add(p); var q = Quaternion.Euler(0, y, 0); all.Add(Matrix4x4.TRS(p + q * meshOffset * s, q, Vector3.one * s)); }
    void Update()
    {
        var cam = Game.I.player.cam; GeometryUtility.CalculateFrustumPlanes(cam, planes); int a = 0, b = 0; var c = cam.transform.position; float lim = lift < 1 ? Mathf.Min(cullAt, lift * radius) : cullAt;
        var b0 = mesh.bounds; float rad = b0.extents.magnitude * 1.2f;
        for (int i = 0; i < all.Count; i++)
        {
            float d = Vector3.Distance(at[i], c); if (d > lim) continue; var m = at[i] + Vector3.up * b0.center.y; bool vis = true; for (int k = 0; k < 4 && vis; k++) vis = planes[k].GetDistanceToPoint(m) > -rad; if (!vis) continue;
            if (d < farAt || !farMesh) { near[a++] = all[i]; if (a == near.Length) { Draw(mesh, near, a); a = 0; } } else { far[b++] = all[i]; if (b == far.Length) { Draw(farMesh, far, b); b = 0; } }
        }
        if (a > 0) Draw(mesh, near, a); if (b > 0) Draw(farMesh, far, b);
    }
    void Draw(Mesh m, Matrix4x4[] t, int n) { for (int s = 0; s < m.subMeshCount; s++) Graphics.RenderMeshInstanced(new RenderParams(mats[Mathf.Min(s, mats.Length - 1)]) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off }, m, s, t, n); }
}
