using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// Pieces that WorldBuilder puts together: rooms with holes in the walls, props, lights, doors.
public static class Kit
{
    public static Transform Cur; public static Zone Z; public static readonly List<Zone> Zones = new(); static List<Mesh> meshes = new(); public static System.Random Rng = new(4);
    public static float R(float a, float b) => a + (float)Rng.NextDouble() * (b - a);
    public static Material M(string n) { var m = AssetDatabase.LoadAssetAtPath<Material>($"Assets/Materials/{n}.mat") ?? AssetDatabase.LoadAssetAtPath<Material>($"Assets/Materials/Scans/{n}.mat"); if (!m) Debug.LogError("no material " + n); return m; }
    public static void Keep(Mesh m) => meshes.Add(m);
    public static void Begin() { meshes = new(); Zones.Clear(); Rng = new(4); }
    public static Transform NewZone(string n, Bounds area, string near, Color ambient, string step = "carpet", string bed = "room", Vector3 at = default)
    {
        var g = new GameObject(n); Cur = g.transform; Cur.position = at; Z = g.AddComponent<Zone>(); Z.area = new Bounds(area.center + at, area.size); Z.near = near.Split(' ', System.StringSplitOptions.RemoveEmptyEntries); Z.ambient = ambient; Z.step = step; Z.bed = bed; Zones.Add(Z); return Cur;
    }
    public static Bounds Box(float x0, float z0, float x1, float z1, float y0 = -2, float y1 = 9) { var b = new Bounds(); b.SetMinMax(new Vector3(x0, y0, z0), new Vector3(x1, y1, z1)); return b; }
    public static Transform Group(string id, bool on = true, Transform p = null) { var g = new GameObject(id); g.transform.SetParent(p ? p : Cur, false); g.AddComponent<Tag>().id = id; if (!on) off.Add(g); return g.transform; }
    public static readonly List<GameObject> off = new();   // switched off after the light bake
    public static GameObject T(string id) => Object.FindObjectsByType<Tag>(FindObjectsInactive.Include).First(t => t.id == id).gameObject;
    public static GameObject TagIt(GameObject g, string id) { (g.GetComponent<Tag>() ? g.GetComponent<Tag>() : g.AddComponent<Tag>()).id = id; return g; }

    // ---------- meshes ----------
    public class Mk
    {
        public List<Vector3> v = new(), n = new(); public List<Vector2> u = new(); public List<int> t = new();
        /// a, b, c, d go anticlockwise seen from the front
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud) { int i = v.Count; v.AddRange(new[] { a, b, c, d }); u.AddRange(new[] { ua, ub, uc, ud }); var nn = Vector3.Cross(d - a, b - a).normalized; for (int k = 0; k < 4; k++) n.Add(nn); t.AddRange(new[] { i, i + 3, i + 2, i, i + 2, i + 1 }); }
        public void Wall(Vector3 a, Vector3 b, float y0, float y1, float u0) { float l = Vector3.Distance(a, b); if (l < .001f || y1 - y0 < .001f) return; Vector3 A = a + Vector3.up * y0, B = b + Vector3.up * y0, C = b + Vector3.up * y1, D = a + Vector3.up * y1; Quad(A, B, C, D, new(u0, y0), new(u0 + l, y0), new(u0 + l, y1), new(u0, y1)); }
        public void Floor(float x0, float z0, float x1, float z1, float y, bool up) { Vector3 a = new(x0, y, z0), b = new(x1, y, z0), c = new(x1, y, z1), d = new(x0, y, z1); Vector2 U(Vector3 p) => new(p.x, p.z); if (up) Quad(a, b, c, d, U(a), U(b), U(c), U(d)); else Quad(d, c, b, a, U(d), U(c), U(b), U(a)); }
        public Mesh Done(string name, bool uv2 = true) { var m = new Mesh { name = name }; if (v.Count > 65000) m.indexFormat = IndexFormat.UInt32; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); if (uv2) Unwrapping.GenerateSecondaryUVSet(m); meshes.Add(m); return m; }
    }
    /// Shade it as one curved surface, except where two faces meet at more than this angle
    public static Mesh Soft(Mesh m, float deg)
    {
        var v = m.vertices; var n = m.normals; var at = new Dictionary<Vector3Int, List<int>>(); for (int i = 0; i < v.Length; i++) { var k = Vector3Int.RoundToInt(v[i] * 50); if (!at.TryGetValue(k, out var l)) at[k] = l = new(); l.Add(i); }
        var o = new Vector3[n.Length]; float c = Mathf.Cos(deg * Mathf.Deg2Rad); foreach (var l in at.Values) foreach (int i in l) { var s = Vector3.zero; foreach (int j in l) if (Vector3.Dot(n[i], n[j]) > c) s += n[j]; o[i] = s.normalized; } m.normals = o; m.RecalculateTangents(); return m;
    }
    public static GameObject Obj(string name, Mesh m, Material mat, Transform p, float lm = 1, bool solid = true, bool twoSided = true)
    {
        var g = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(p ? p : Cur, false); g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = mat; if (twoSided) r.shadowCastingMode = ShadowCastingMode.TwoSided; if (solid) g.AddComponent<MeshCollider>().sharedMesh = m; GI(r, lm); return g;
    }
    public static void GI(MeshRenderer r, float lm) { GameObjectUtility.SetStaticEditorFlags(r.gameObject, lm >= 0 ? StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic : 0); r.receiveGI = lm > 0 ? ReceiveGI.Lightmaps : ReceiveGI.LightProbes; if (lm > 0) r.scaleInLightmap = lm; }
    public static void SaveMeshes() { Directory.CreateDirectory("Assets/Level"); const string p = "Assets/Level/meshes.asset"; AssetDatabase.DeleteAsset(p); Mesh first = null; foreach (var m in meshes) if (!first) { first = m; AssetDatabase.CreateAsset(m, p); } else AssetDatabase.AddObjectToAsset(m, p); }

    /// A room: interior rectangle, height, and holes. Hole: side N/S/E/W, centre along the wall, width, height, sill
    public record Hole(char side, float at, float w = 1.1f, float h = 2.2f, float sill = 0, bool ghost = false);
    public static void Room(string n, float x0, float z0, float x1, float z1, float h, string wall, string floor, string ceil, float lm, params Hole[] holes)
    {
        var w = new Mk(); var sk = new Mk(); var c = new Mk(); var root = Cur; bool ghosts = holes.Any(o => o.ghost);
        void Side(char s, Vector3 a, Vector3 b, System.Func<float, float> along, int dir)
        {   // walk from a to b with the room on the left; along() turns a world coordinate into a distance from a
            var L = Vector3.Distance(a, b); var d = (b - a) / L; var hs = holes.Where(o => o.side == s).Select(o => (o, m: along(o.at))).OrderBy(o => o.m).ToList();
            void Build(Mk k, bool phys) { float x = 0; foreach (var (o, m) in hs) { if (o.ghost && !phys) continue; float p = m - o.w / 2, q = m + o.w / 2; k.Wall(a + d * x, a + d * p, 0, h, x); k.Wall(a + d * p, a + d * q, o.sill + o.h, h, p); if (o.sill > 0) k.Wall(a + d * p, a + d * q, 0, o.sill, p); x = q; } k.Wall(a + d * x, b, 0, h, x); }
            Build(w, false); if (ghosts) Build(c, true); float y = 0; var inw = Vector3.Cross(Vector3.up, d) * .012f; foreach (var (o, m) in hs.Where(o => o.o.sill == 0 && !o.o.ghost)) { Skirt(y, m - o.w / 2 - .09f); y = m + o.w / 2 + .09f; } Skirt(y, L);
            void Skirt(float p, float q) { if (q <= p) return; Vector3 A = a + d * p + inw, B = a + d * q + inw; sk.Wall(A, B, 0, .1f, p); Vector3 t = Vector3.up * .1f; sk.Quad(A + t, B + t, B + t - inw, A + t - inw, Vector2.zero, Vector2.one, Vector2.one, Vector2.zero); }
        }
        // seen from inside, anticlockwise from above keeps the front of each wall facing in
        Side('N', new(x0, 0, z1), new(x1, 0, z1), v => v - x0, 1); Side('E', new(x1, 0, z1), new(x1, 0, z0), v => z1 - v, -1); Side('S', new(x1, 0, z0), new(x0, 0, z0), v => x1 - v, -1); Side('W', new(x0, 0, z0), new(x0, 0, z1), v => v - z0, 1);
        var wg = Obj(n + "_walls", w.Done(n + "_walls"), M(wall), root, lm, !ghosts); if (ghosts) { var g = new GameObject(n + "_solid"); g.transform.SetParent(root, false); g.AddComponent<MeshCollider>().sharedMesh = c.Done(n + "_solid", false); }
        if (floor != null) { var f = new Mk(); f.Floor(x0, z0, x1, z1, 0, true); Obj(n + "_floor", f.Done(n + "_floor"), M(floor), root, lm, false); var sl = new GameObject(n + "_slab").AddComponent<BoxCollider>(); sl.transform.SetParent(root, false); sl.transform.localPosition = new Vector3((x0 + x1) / 2, -.5f, (z0 + z1) / 2); sl.size = new Vector3(x1 - x0 + .22f, 1, z1 - z0 + .22f); }
        if (ceil != null) { var f = new Mk(); f.Floor(x0, z0, x1, z1, h, false); Obj(n + "_ceiling", f.Done(n + "_ceiling"), M(ceil), root, lm * .7f); }
        if (sk.v.Count > 0 && !wall.StartsWith("w_concrete") && !wall.StartsWith("w_factory") && !wall.StartsWith("w_panels")) Obj(n + "_skirt", sk.Done(n + "_skirt"), M("skirt"), root, lm * .5f, false);
        var rp = new GameObject(n + "_reflections").AddComponent<ReflectionProbe>(); rp.transform.SetParent(root, false); rp.transform.localPosition = new Vector3((x0 + x1) / 2, Mathf.Min(1.7f, h / 2), (z0 + z1) / 2); rp.mode = ReflectionProbeMode.Baked; rp.boxProjection = true; rp.resolution = 256; rp.hdr = true; rp.size = new Vector3(x1 - x0 + .2f, h + .2f, z1 - z0 + .2f); rp.center = new Vector3(0, h / 2 - rp.transform.localPosition.y, 0); rp.nearClipPlane = .1f; rp.clearFlags = ReflectionProbeClearFlags.SolidColor; rp.backgroundColor = Color.black;
        Probes(n, x0, z0, x1, z1, h);
    }
    /// A round room: the wall has a gap of w by dh facing the angle ga (0 = +z, 90 = +x). Returns nothing; the floor is solid
    public static void Round(string n, float cx, float cz, float r, float h, float ga, string wall, string floor, string ceil, float lm, float w = 1.1f, float dh = 2.2f, int N = 40)
    {
        var k = new Mk(); var f = new Mk(); var c = new Mk(); Vector3 P(int i) { float a = (ga + (i + .5f) * 360f / N) * Mathf.Deg2Rad; return new Vector3(cx + Mathf.Sin(a) * r, 0, cz + Mathf.Cos(a) * r); } Vector2 U(Vector3 p) => new(p.x, p.z); float seg = Vector3.Distance(P(0), P(1)); var mid = new Vector3(cx, 0, cz);
        for (int i = 0; i < N; i++) { Vector3 a = P(i - 1), b = P(i); if (i == 0) { var m = (a + b) / 2; var d = (b - a).normalized; k.Wall(a, m - d * w / 2, 0, h, 0); k.Wall(m - d * w / 2, m + d * w / 2, dh, h, 1); k.Wall(m + d * w / 2, b, 0, h, 2); } else k.Wall(a, b, 0, h, i * seg); f.Quad(mid, b, a, mid, U(mid), U(b), U(a), U(mid)); Vector3 up = Vector3.up * h; c.Quad(mid + up, a + up, b + up, mid + up, U(mid), U(a), U(b), U(mid)); }
        Obj(n + "_walls", k.Done(n + "_walls"), M(wall), Cur, lm); Obj(n + "_floor", f.Done(n + "_floor"), M(floor), Cur, lm, false); if (ceil != null) Obj(n + "_ceiling", c.Done(n + "_ceiling"), M(ceil), Cur, lm * .6f); var sl = new GameObject(n + "_slab").AddComponent<BoxCollider>(); sl.transform.SetParent(Cur, false); sl.transform.localPosition = new Vector3(cx, -.5f, cz); sl.size = new Vector3(r * 2 + .4f, 1, r * 2 + .4f);
        var rp = new GameObject(n + "_reflections").AddComponent<ReflectionProbe>(); rp.transform.SetParent(Cur, false); rp.transform.localPosition = new Vector3(cx, 1.7f, cz); rp.mode = ReflectionProbeMode.Baked; rp.boxProjection = true; rp.resolution = 256; rp.hdr = true; rp.size = new Vector3(r * 2, h, r * 2); rp.center = new Vector3(0, h / 2 - 1.7f, 0); rp.nearClipPlane = .1f; rp.clearFlags = ReflectionProbeClearFlags.SolidColor; rp.backgroundColor = Color.black; Probes(n, cx - r * .72f, cz - r * .72f, cx + r * .72f, cz + r * .72f, h);
    }
    static readonly List<(string n, float x0, float z0, float x1, float z1, float h, Transform z)> probeJobs = new();
    static void Probes(string n, float x0, float z0, float x1, float z1, float h) => probeJobs.Add((n, x0, z0, x1, z1, h, Cur));
    static readonly List<(string n, float x, float z, float r, Transform t)> roundJobs = new(); public static void RoundProbes(string n, float x, float z, float r) => roundJobs.Add((n, x, z, r, Cur));
    public static void BuildProbes()
    {
        Physics.SyncTransforms(); int total = 0; foreach (var (n, x0, z0, x1, z1, h, z) in probeJobs)
        {
            var pts = new List<Vector3>(); int nx = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 1.3f)), nz = Mathf.Max(2, Mathf.RoundToInt((z1 - z0) / 1.3f)); var ys = new List<float> { .12f, .95f, 1.7f }; for (float y = 2.6f; y < h - .2f; y += 2.4f) ys.Add(y);
            foreach (var y in ys) for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++) { var p = new Vector3(Mathf.Lerp(x0 + .25f, x1 - .25f, i / (nx - 1f)), y, Mathf.Lerp(z0 + .25f, z1 - .25f, k / (nz - 1f))); if (!Physics.CheckSphere(z.TransformPoint(p), .09f, ~0, QueryTriggerInteraction.Ignore)) pts.Add(p); }
            var g = new GameObject(n + "_probes").AddComponent<LightProbeGroup>(); g.transform.SetParent(z, false); g.probePositions = pts.ToArray(); total += pts.Count;
        }
        foreach (var (n, x, z, r, t) in roundJobs)
        {
            var pts = new List<Vector3>(); foreach (var y in new[] { .12f, .95f, 1.8f, 4, 8, 14 }) for (float a = -r; a <= r; a += 2.2f) for (float b = -r; b <= r; b += 2.2f) if (a * a + b * b < (r - 1) * (r - 1) && !Physics.CheckSphere(t.TransformPoint(new Vector3(x + a, y, z + b)), .09f, ~0, QueryTriggerInteraction.Ignore)) pts.Add(new Vector3(x + a, y, z + b));
            var g = new GameObject(n + "_probes").AddComponent<LightProbeGroup>(); g.transform.SetParent(t, false); g.probePositions = pts.ToArray(); total += pts.Count;
        }
        probeJobs.Clear(); roundJobs.Clear(); Debug.Log("SAM light probes " + total);
    }

    // ---------- props ----------
    static readonly HashSet<string> Mapped = new() { "desk", "cabinet", "counter", "partition", "board_table", "exec_desk", "bookshelf", "lift", "doorframe", "window", "whiteboard", "plinth", "console", "vault_frame", "frame", "sign", "big_screen", "fence", "rack", "lift_frame", "door_portal", "conveyor", "trolley", "track", "control_desk", "sink_unit", "bench_judge", "lectern", "book_scanner", "space_module", "bridge_tower", "bridge_deck", "toll_booth", "ticket_machine", "fountain", "window_big", "rug_edge", "column", "phone_booth", "lockers", "shelf_unit", "baffles", "sofa", "glass_wall", "fridge", "lab_bench", "reception" };
    /// Models face +z. These scans do not, so they are turned first. script/unity.sh Photos.Models shows them all from the front
    static readonly Dictionary<string, float> Turn = new() { ["desk_lamp_arm_01"] = 180, ["horse_statue_01"] = -90 };
    static readonly Dictionary<string, GameObject> Src = new();
    /// col: b box, m mesh, - none.   art fills the picture or the screen.   swap changes a material: "fabric=leather,wood=w_walnut"
    public static GameObject Prop(string name, float x, float y, float z, float yaw = 0, float s = 1, string art = null, string id = null, string col = "b", Transform p = null, string swap = null, bool still = true, Vector3? tilt = null)
    {
        if (!Src.TryGetValue(name, out var src) || !src) { src = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Models/{name}.fbx") ?? AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Scans/{name}/{name}.fbx") ?? AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Scans/sam/{name}.fbx"); if (!src) { Debug.LogError("no model " + name); return new GameObject(name); } Src[name] = src; }
        bool scan = AssetDatabase.GetAssetPath(src).Contains("Scans"); var root = new GameObject(name); var g = Object.Instantiate(src, root.transform); g.name = name; g.transform.localPosition = Vector3.zero; if (Turn.TryGetValue(name, out var turn)) g.transform.Rotate(0, turn, 0, Space.World); var sw = swap?.Split(',').Select(k => k.Split('=')).ToDictionary(k => k[0], k => k[1]);
        foreach (var r in g.GetComponentsInChildren<MeshRenderer>())
        {
            r.sharedMaterials = r.sharedMaterials.Select(m => { var k = m ? m.name.Replace(" (Instance)", "") : "white"; if (sw != null && sw.TryGetValue(k, out var to)) k = to; if (art != null && k is "art" or "screen" && art != null) return Setup.ArtMat(art, k == "screen" || art.StartsWith("scr_") || art == "s_exit"); return M(k); }).ToArray();
            GI(r, !still ? -1 : Mapped.Contains(name) ? .6f : 0); r.lightProbeUsage = LightProbeUsage.BlendProbes; r.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
            if (col == "b") r.gameObject.AddComponent<BoxCollider>(); else if (col == "m") r.gameObject.AddComponent<MeshCollider>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh;
        }
        if (scan && !name.StartsWith("sam_")) { var b = g.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; }); g.transform.localPosition -= new Vector3(b.center.x, b.min.y, b.center.z); }
        root.transform.SetParent(p ? p : Cur, false); root.transform.localPosition = new Vector3(x, y, z); root.transform.localRotation = Quaternion.Euler(tilt ?? new Vector3(0, yaw, 0)); if (tilt != null) root.transform.localRotation = Quaternion.Euler(tilt.Value.x, yaw, tilt.Value.z); root.transform.localScale = Vector3.one * s; if (id != null) TagIt(root, id); return root;
    }
    public static Usable Use(GameObject g, string prompt, float range = 2.3f, Vector3? size = null, Vector3? centre = null, string sound = "button")
    {
        var u = g.AddComponent<Usable>(); u.prompt = prompt; u.range = range; u.sound = sound; if (size != null) { var b = g.AddComponent<BoxCollider>(); b.size = size.Value; b.center = centre ?? Vector3.zero; b.isTrigger = true; } return u;
    }
    public static GameObject Cube(string mat, Vector3 at, Vector3 size, Transform p = null, float lm = .5f, bool solid = true, float yaw = 0)
    {   // a box with its texture in metres
        var k = new Mk(); var h = size / 2; void F(Vector3 n, Vector3 r, Vector3 up, float w, float hh) { Vector3 c = Vector3.Scale(n, h), a = c - r * w / 2 - up * hh / 2, b = c + r * w / 2 - up * hh / 2, cc = c + r * w / 2 + up * hh / 2, d = c - r * w / 2 + up * hh / 2; k.Quad(a, b, cc, d, new(0, 0), new(w, 0), new(w, hh), new(0, hh)); }
        F(Vector3.back, Vector3.right, Vector3.up, size.x, size.y); F(Vector3.forward, Vector3.left, Vector3.up, size.x, size.y); F(Vector3.left, Vector3.back, Vector3.up, size.z, size.y); F(Vector3.right, Vector3.forward, Vector3.up, size.z, size.y); F(Vector3.up, Vector3.right, Vector3.forward, size.x, size.z); F(Vector3.down, Vector3.right, Vector3.back, size.x, size.z);
        var g = Obj("box", k.Done("box"), M(mat), p, lm, false, false); if (solid) g.AddComponent<BoxCollider>(); g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(0, yaw, 0); return g;
    }
    /// Words in the world. Readable when you look along its forward.
    public static TMP_Text Text(string s, string font, float size, Color c, Vector3 at, float yaw, Vector2 box, Transform p = null, string id = null, TextAlignmentOptions al = TextAlignmentOptions.TopLeft, float glow = 1)
    {
        var g = new GameObject("text", typeof(TextMeshPro)); g.transform.SetParent(p ? p : Cur, false); g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(0, yaw, 0); var t = g.GetComponent<TextMeshPro>(); t.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"Assets/Resources/Fonts/{font}.asset"); t.text = s; t.fontSize = size; t.color = c * glow; t.rectTransform.sizeDelta = box; t.alignment = al; t.textWrappingMode = TextWrappingModes.Normal; if (id != null) TagIt(g, id); return t;
    }
    // ---------- lights ----------
    const float LightGain = 7;   // every baked light goes through this
    public static Color Warm = new(1, .9f, .77f), Neutral = new(1, .96f, .9f), Cool = new(.8f, .9f, 1), Amber = new(1, .72f, .42f);
    public static Light Area(Vector3 at, Vector3 rot, Vector2 size, Color c, float i, Transform p = null) { var l = new GameObject("area").AddComponent<Light>(); l.transform.SetParent(p ? p : Cur, false); l.transform.localPosition = at; l.transform.localRotation = Quaternion.Euler(rot); l.type = LightType.Rectangle; l.areaSize = size; l.color = c; l.intensity = i * LightGain; l.lightmapBakeType = LightmapBakeType.Baked; l.range = 30; l.shadows = LightShadows.Soft; return l; }
    public static void Panel(float x, float z, float h, float i = 5, Color? c = null, float yaw = 0) { bool q = yaw == 90; if (yaw % 90 == 0) { x = Mathf.Round(x / .6f - (q ? .5f : 0)) * .6f + (q ? .3f : 0); z = Mathf.Round(z / .6f - (q ? 0 : .5f)) * .6f + (q ? 0 : .3f); } /* sit in the ceiling grid */ Prop("light_panel", x, h, z, yaw, 1, null, null, "-"); Area(new Vector3(x, h - .03f, z), new Vector3(90, yaw, 0), new Vector2(1.16f, .56f), c ?? Neutral, i); }
    public static Light Spot(Vector3 at, Vector3 rot, float angle, float range, Color c, float i, bool live = true, bool shadow = true, Transform p = null) { var l = new GameObject("spot").AddComponent<Light>(); l.transform.SetParent(p ? p : Cur, false); l.transform.localPosition = at; l.transform.localRotation = Quaternion.Euler(rot); l.type = LightType.Spot; l.spotAngle = angle; l.innerSpotAngle = angle * .5f; l.range = range; l.color = c; l.intensity = live ? i : i * LightGain; l.lightmapBakeType = live ? LightmapBakeType.Realtime : LightmapBakeType.Baked; l.shadows = shadow ? LightShadows.Soft : LightShadows.None; return l; }
    public static Light Point(Vector3 at, float range, Color c, float i, bool live = true, Transform p = null) { var l = Spot(at, Vector3.zero, 60, range, c, i, live, !live, p); l.type = LightType.Point; return l; }
    // ---------- doors ----------
    /// axis z: you walk through it along z. swing +1 opens away from someone heading in the positive direction
    public static Door Doorway(string id, float x, float z, bool alongZ, int swing, bool auto, string model = "door", string swap = null, string sound = "door_open", Transform p = null)
    {
        float yaw = alongZ ? 0 : 90; Prop("doorframe", x, 0, z, yaw, 1, null, null, "-", p); var hinge = alongZ ? new Vector3(x - .535f, 0, z) : new Vector3(x, 0, z + .535f); var g = Prop(model, hinge.x, .0f, hinge.z, yaw, 1, null, id, "b", p, swap, false); var d = g.AddComponent<Door>(); d.angle = alongZ ? -100 * swing : -100 * swing; d.auto = auto; d.openSound = sound;
        var f = new Mk(); if (alongZ) f.Floor(x - .56f, z - .11f, x + .56f, z + .11f, .002f, true); else f.Floor(x - .11f, z - .56f, x + .11f, z + .56f, .002f, true); Obj("sill", f.Done("sill"), M("metal_dark"), p ? p : Cur, .3f); return d;
    }
}
