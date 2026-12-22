using System.Linq;
using TMPro;
using UnityEngine;
using static Kit;

/// The difference between a room and a box: ceilings, panelling, lamps, rugs and windows with something outside them.
public static partial class WorldBuilder
{
    // ---------- pieces ----------
    /// A window with London in it. yaw is the way the window faces into the room; the wall needs a 2.7 by 2.3 hole at the same sill.
    static void City(float x, float z, float yaw, float sill = .75f, bool blind = false, float light = 2.4f, float sun = 0)
    {
        var q = Quaternion.Euler(0, yaw, 0); var c = new Vector3(x, sill + 1.15f, z); var o = c - q * Vector3.forward * .06f; Prop("window_big", o.x, o.y, o.z, yaw); Prop("window_glass", o.x, o.y, o.z, yaw, 1, null, null, "-", null, null, false); if (blind) { var b = c + q * Vector3.forward * .08f; Prop("blind", b.x, sill + 2.31f, b.z, yaw, 1, null, null, "-"); }
        Area(c + q * Vector3.forward * .15f, new Vector3(0, yaw, 0), new Vector2(2.6f, 2.2f), Cool, light); if (sun > 0) { var from = c - q * Vector3.forward * 14 + Vector3.up * 9.5f - q * Vector3.right * 4; Spot(from, Quaternion.LookRotation(c - from).eulerAngles, 13, 45, new Color(1, .76f, .48f), sun, false); }
    }
    /// Panelling round the bottom of a room, with a rail on top. The gaps are the room's own doors.
    static void Dado(string mat, string cap, float h, float x0, float z0, float x1, float z1, params Hole[] holes)
    {
        foreach (var s in "NESW")
        {
            bool x = s is 'N' or 'S'; float a = x ? x0 : z0, b = x ? x1 : z1, w = s switch { 'N' => z1, 'S' => z0, 'E' => x1, _ => x0 }, inn = s is 'N' or 'E' ? -1 : 1; float p = a; foreach (var o in holes.Where(o => o.side == s && o.sill < h).OrderBy(o => o.at)) { Seg(p, o.at - o.w / 2 - .1f); p = o.at + o.w / 2 + .1f; } Seg(p, b);
            void Seg(float u, float v) { if (v - u < .1f) return; float m = (u + v) / 2, l = v - u, d = w + inn * .012f, e = w + inn * .024f; Cube(mat, x ? new Vector3(m, h / 2 + .05f, d) : new Vector3(d, h / 2 + .05f, m), x ? new Vector3(l, h - .1f, .024f) : new Vector3(.024f, h - .1f, l), null, .8f, false); Cube(cap, x ? new Vector3(m, h, e) : new Vector3(e, h, m), x ? new Vector3(l, .045f, .048f) : new Vector3(.048f, .045f, l), null, .3f, false); }
        }
    }
    /// Beams that make a grid of the ceiling.
    static void Coffer(string mat, float x0, float z0, float x1, float z1, float h, int nx, int nz, float w = .18f, float d = .2f)
    {
        for (int i = 0; i <= nx; i++) { float x = Mathf.Lerp(x0 + w / 2, x1 - w / 2, nx == 0 ? .5f : i / (float)nx); if (nx > 0) Cube(mat, new Vector3(x, h - d / 2, (z0 + z1) / 2), new Vector3(w, d, z1 - z0), null, .5f, false); }
        for (int i = 0; i <= nz; i++) { float z = Mathf.Lerp(z0 + w / 2, z1 - w / 2, nz == 0 ? .5f : i / (float)nz); if (nz > 0) Cube(mat, new Vector3((x0 + x1) / 2, h - d / 2 + .004f, z), new Vector3(x1 - x0, d - .008f, w), null, .5f, false); }
    }
    /// A dropped border with a light hidden on top of it.
    static void Cove(string mat, float x0, float z0, float x1, float z1, float h, Color c, float i, float w = .55f, float drop = .34f)
    {
        float y = h - drop, mx = (x0 + x1) / 2, mz = (z0 + z1) / 2, lx = x1 - x0, lz = z1 - z0; const float t = .12f;
        foreach (var s in new[] { -1, 1 })
        {
            float zz = s < 0 ? z0 + w / 2 : z1 - w / 2, xx = s < 0 ? x0 + w / 2 : x1 - w / 2; Cube(mat, new Vector3(mx, y, zz), new Vector3(lx, t, w), null, .6f, false); Cube(mat, new Vector3(xx, y, mz), new Vector3(w, t, lz - w * 2), null, .6f, false);
            float ze = s < 0 ? z0 + w - .05f : z1 - w + .05f, xe = s < 0 ? x0 + w - .05f : x1 - w + .05f; Cube("light_dim", new Vector3(mx, y + t / 2 + .008f, ze), new Vector3(lx - w * 2, .016f, .03f), null, -1, false); Cube("light_dim", new Vector3(xe, y + t / 2 + .008f, mz), new Vector3(.03f, .016f, lz - w * 2), null, -1, false);
            Area(new Vector3(mx, y + .1f, ze), new Vector3(-90, 0, 0), new Vector2(lx - w * 2, .1f), c, i); Area(new Vector3(xe, y + .1f, mz), new Vector3(-90, 90, 0), new Vector2(lz - w * 2, .1f), c, i);
        }
    }
    static float Cell(float v) => (Mathf.Round(v / .6f - .5f) + .5f) * .6f;   // the middle of a ceiling tile
    /// The nearest ceiling tile that hasn't got a light in it.
    static Vector2 Spare(float x, float z)
    {
        var lit = Cur.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("light_panel")).Select(t => Cur.InverseTransformPoint(t.position)).ToArray(); var all = from a in Enumerable.Range(-3, 7) from b in Enumerable.Range(-3, 7) select new Vector2(Cell(x) + a * .6f, Cell(z) + b * .6f);
        return all.Where(p => !lit.Any(l => Mathf.Abs(l.x - p.x) < 1 && Mathf.Abs(l.z - p.y) < 1)).OrderBy(p => (p - new Vector2(x, z)).sqrMagnitude).DefaultIfEmpty(new Vector2(Cell(x), Cell(z))).First();
    }
    static void Tiles(float h, params float[] xz) { for (int i = 0; i < xz.Length; i += 2) { var p = Spare(xz[i], xz[i + 1]); Prop("diffuser", p.x, h, p.y, 0, 1, null, null, "-"); if (i % 4 == 0) { p = Spare(p.x + 1.2f, p.y); Prop("smoke_alarm", p.x, h, p.y, 0, 1, null, null, "-"); } } }
    static void Downs(float h, float i, Color c, params float[] xz) { for (int k = 0; k < xz.Length; k += 2) { Prop("downlight", xz[k], h, xz[k + 1], 0, 1.2f, null, null, "-"); Spot(new Vector3(xz[k], h - .03f, xz[k + 1]), new Vector3(90, 0, 0), 74, 9, c, i, false); } }
    static void Sconces(float y, float i, params float[] xzy) { for (int k = 0; k < xzy.Length; k += 3) { var o = new Vector3(xzy[k], y, xzy[k + 1]); Prop("sconce", o.x, y, o.z, xzy[k + 2], 1, null, null, "-"); var f = Quaternion.Euler(0, xzy[k + 2], 0) * Vector3.forward * .09f; Spot(o + f + Vector3.up * .15f, new Vector3(-90, 0, 0), 100, 5, Amber, i, false); Spot(o + f - Vector3.up * .15f, new Vector3(90, 0, 0), 100, 5, Amber, i, false); } }
    static void Moulds(string trim, float y, float s, params float[] xzy) { for (int k = 0; k < xzy.Length; k += 3) Prop("moulding", xzy[k], y, xzy[k + 1], xzy[k + 2], s, null, null, "-", null, trim == null ? null : "trim=" + trim); }
    static void Slats(string m, params float[] xzy) { for (int k = 0; k < xzy.Length; k += 3) Prop(m, xzy[k], 0, xzy[k + 1], xzy[k + 2], 1, null, null, "-"); }
    static void Rug(string mat, float x, float z, float yaw, float s = 1) => Prop("rug_edge", x, .004f, z, yaw, s, null, null, "-", null, "rug=" + mat);
    static void Pend(float h, float i, float s, Color c, string col, params float[] xz) { for (int k = 0; k < xz.Length; k += 2) { Prop("pendant_small", xz[k], h, xz[k + 1], 0, s, null, null, "-", null, col == null ? null : "enamel_sage=" + col); Spot(new Vector3(xz[k], h - 1.22f * s, xz[k + 1]), new Vector3(90, 0, 0), 120, 7, c, i, false); } }
    static void Line(float x, float z, float h, float yaw, float i, Color c) { Prop("pendant_linear", x, h, z, yaw, 1, null, null, "-"); Area(new Vector3(x, h - .96f, z), new Vector3(90, yaw, 0), new Vector2(2.3f, .16f), c, i); Area(new Vector3(x, h - .84f, z), new Vector3(-90, yaw, 0), new Vector2(2.3f, .12f), c, i * .5f); }
    static void Green(float x, float z, float yaw, float s = 1) { Prop("planter", x, 0, z, yaw, s); for (int c = -1; c <= 1; c++) { var p = Quaternion.Euler(0, yaw, 0) * new Vector3(c * .5f * s, 0, 0); Prop("calathea_orbifolia_01", x + p.x, .4f * s, z + p.z, c * 77 + x * 40, .95f + .1f * (c & 1), null, null, "-"); } }

    // ---------- rooms ----------
    static void Dress() { DressGround(); DressSecond(); DressThird(); DressFourth(); DressBelow(); }
    static void DressGround()
    {
        Into("Cor1"); Dado("w_sage", "wood", .86f, -1.6f, 16.2f, 1.6f, 25.8f, new('S', 0), new('N', 0)); for (int i = 0; i < 4; i++) Prop("downlight", (i % 2 * 2 - 1) * 1.05f, 2.7f, 18.6f + i * 2, 0, 1.2f, null, null, "-"); Prop("switch", .8f, 1.2f, 16.21f, 0, 1, null, null, "-");
        Into("Choice"); Coffer("wood_dark", -5, 26, 5, 34, 3, 3, 2, .16f, .15f); Rug("felt_rust", 0, 29.6f, 0, 1.5f); Sconces(1.75f, 3, -4.25f, 33.97f, 180, 4.25f, 33.97f, 180, -4.97f, 29.2f, 90, 4.97f, 29.2f, -90); Moulds("wood_dark", 1.45f, 1, -4.985f, 27.6f, 90, 4.985f, 27.6f, -90, -2.6f, 26.015f, 0, 2.6f, 26.015f, 0); Moulds("wood_dark", 1.5f, 1.18f, -4.985f, 30.8f, 90, 4.985f, 30.8f, -90);
        Into("CorA"); Dado("w_green", "wood", .86f, -4, 34.2f, -1, 45.8f, new('S', -2.5f), new('N', -2.5f), new('W', 40, 1.7f)); Prop("switch", -1.02f, 1.2f, 45.3f, -90, 1, null, null, "-");
        Into("Gallery"); Cove("w_gallery", -16.5f, 35, -4.2f, 45, 4.2f, Warm, 9); foreach (var z in new[] { 38.2f, 42.4f }) { Cube("black", new Vector3(-10.4f, 4.0f, z), new Vector3(9.6f, .05f, .05f), null, -1, false); for (int i = 0; i < 6; i++) Prop("stage_light", -14.4f + i * 1.6f, 3.93f, z, z < 40 ? 180 : 0, .5f, null, null, "-", null, "light=light_dim"); } Rug("felt_navy", -10.4f, 41.2f, 0, 1.1f);
        // the boardroom: one long light, a wall of slats, and a view to make decisions in front of
        Into("Board"); Coffer("wood_dark", -12, 46, -1, 56, 3.4f, 4, 3, .16f, .14f); foreach (var x in new[] { -8.9f, -6.5f, -4.1f }) Line(x, 51, 3.4f, 0, 8, Warm); Slats("slats_dark", -11.985f, 49.35f, 90, -11.985f, 54.4f, 90, -11.985f, 55.45f, 90); Sconces(1.8f, 3, -1.03f, 48.6f, -90, -1.03f, 53.4f, -90); Rug("felt_navy", -6.5f, 51, 0, 2.2f);
        // the corner office
        Into("Exec"); Coffer("wood_dark", -22, 46, -12.2f, 56, 3.4f, 3, 3, .16f, .15f); Moulds("wood_dark", 1.5f, 1.2f, -12.215f, 51.5f, -90, -12.215f, 53.5f, -90); Sconces(1.85f, 3, -21.97f, 49.35f, 90, -21.97f, 52.7f, 90, -14.4f, 55.97f, 180, -19.6f, 55.97f, 180); Prop("arc_lamp", -19.55f, 0, 46.5f, 14, 1, null, null, "-"); Point(new Vector3(-18.6f, 1.55f, 47), 4, Amber, .6f, false);
        // reception: nobody has been behind it since the spring
        Into("Lobby"); Cove("w_blue", 1, 52, 13, 62, 3.4f, Warm, 8); Slats("slats_dark", 5.2f, 61.985f, 180, 6.4f, 61.985f, 180, 7.6f, 61.985f, 180, 8.8f, 61.985f, 180); Prop("reception", 7, 0, 58.9f, 180, 1, null, null, "m"); Pend(3.4f, 9, 1.05f, Warm, "black", 6.1f, 59.2f, 7, 59.1f, 7.9f, 59.2f); Prop("ceo_chair", 7.3f, 0, 60.2f, 165, .7f, null, null, "b", null, "gold=metal"); Prop("telephone", 6.5f, 1.076f, 59.25f, -10, .85f, null, null, "-"); Prop("telephone_handset", 6.45f, 1.136f, 59.25f, -10, .85f, null, null, "-"); Prop("nameplate", 7.4f, 1.078f, 59.05f, 180, .6f, "np_safety", null, "-"); Rug("felt_grey", 7.4f, 53.8f, 0, 1.3f); Green(11.9f, 54.3f, 90, .9f);
        Into("Vibe"); Dado("felt_grey", "black", 1, 13.2f, 53, 22, 61, new Hole('W', 57)); Tiles(3, 14.2f, 57, 17.6f, 57, 20.6f, 57);
        Into("Data"); for (int i = 0; i < 8; i++) { Prop("cable_tray", 3.9f, 8, 64.4f + i * 4, 90, 1.15f, null, null, "-"); Prop("sprinklers", -1.4f, 8, 64.4f + i * 4, 90, 1.2f, null, null, "-"); } foreach (var x in new[] { 2.55f, 5.35f }) Cube("yellow", new Vector3(x, .004f, 79), new Vector3(.08f, .006f, 32), null, .2f, false);
    }
    static void DressSecond()
    {
        Into("F2"); Dado("w_walnut", "wood_dark", 1.02f, -9, 0, 9, 12, new('S', 0, 1.5f), new('W', 6), new('N', 0), new('E', 6)); Tiles(3.2f, -7.2f, 6, 0, 1.4f, 7.2f, 6, 0, 10.6f, -3.6f, 6, 3.6f, 6); Slats("slats_dark", -7.2f, 11.985f, 180, -6, 11.985f, 180); Cube("black", new Vector3(-6.6f, 2.2f, 11.93f), new Vector3(2.2f, .7f, .08f), null, .2f, false); Label("NOW SERVING", .95f, Pale, -6.6f, 2.41f, 11.88f, 0, 2, .2f, null, null, "Archivo-Medium"); Label("0004", 3, new Color(1, .3f, .16f), -6.6f, 2.12f, 11.88f, 0, 2, .4f, null, null, "IBMPlexMono-Medium", 1.8f); Green(-2.95f, 4.15f, 90); Green(2.35f, 4.4f, 90); Pend(3.2f, 2, 1, Warm, "black", -7.2f, 10.2f, -6, 10.2f);
        { var f = new Mk(); f.Floor(-6.1f, 2.5f, -3.4f, 5.7f, .006f, true); f.Floor(2.7f, 2.5f, 5.4f, 5.7f, .006f, true); Obj("inlay", f.Done("inlay"), M("f_carpet"), Cur, .8f, false); }
        Into("F2A"); Dado("felt_grey", "black", 1, -15.1f, 1, -9.2f, 11, new Hole('E', 6), new Hole('W', 6, 30)); Tiles(3, -12, 6, -10.2f, 9.6f); Slats("slats", -10.4f, 1.015f, 0, -14.2f, 1.015f, 0, -10.4f, 10.985f, 180, -14.1f, 10.985f, 180); Rug("felt_navy", -11.6f, 6, 90, .9f);
        // the hall: beams, a panelled dado, and three hundred years of exam dust in the sun
        Into("F2B"); Coffer("wood_dark", -8, 12.2f, 8, 28, 5, 0, 5, .26f, .42f); Dado("wood_dark", "wood", 1.25f, -8, 12.2f, 8, 28, new Hole('S', 0)); foreach (var z in new[] { 20f, 24 }) { Cube("wood_dark", new Vector3(7.94f, 3.3f, z), new Vector3(.05f, 1.5f, 2.2f), null, .4f, false); Label(z < 22 ? "HONOURS\n<size=52%><font=\"Archivo-Medium\">GBT-2   Tried hard\nGBT-3   Tried harder\nGBT-4   Knew the bar exam\nGBT-5   Knew the questions" : "HEAD OF HOUSE\n<size=52%>Clipsworth\nEliza\nMr Bayes\nvacant", 1.5f, new Color(.95f, .78f, .42f), 7.9f, 3.3f, z, 90, 2, 1.3f, null, null, "YoungSerif-Regular"); }
        Into("F2C"); for (int i = 0; i < 3; i++) { Prop("cable_tray", 10.6f, 2.8f, 2.8f + i * 3.2f, 90, .8f, null, null, "-"); Prop("duct_round", 19.3f, 2.9f, 2.6f + i * 3.4f, -90, .85f, null, null, "-"); } foreach (var x in new[] { 15.2f, 17.4f }) Cube("yellow", new Vector3(x, .004f, 6), new Vector3(.09f, .006f, 8), null, .3f, false); Prop("lockers", 9.45f, 0, 10.2f, 90, .9f); Panel(17.8f, 6, 2.8f, 2.2f, Cool, 90);
    }
    static void DressThird()
    {
        Into("F3"); Cove("w_black", -10, 0, 10, 14, 5, Amber, 14, .8f, .5f); Coffer("gilt", -9.2f, .8f, 9.2f, 13.2f, 5, 4, 3, .07f, .05f); Slats("slats_dark", -1.35f, 13.985f, 180, -2.55f, 13.985f, 180, -3.75f, 13.985f, 180, 1.35f, 13.985f, 180, 2.55f, 13.985f, 180, 3.75f, 13.985f, 180); foreach (var (x, z) in new[] { (-5.2f, 2.6f), (5.2f, 2.6f), (-5.2f, 11.4f), (5.2f, 11.4f) }) Sconces(2.1f, 4, x, z + .31f, 0, x, z - .31f, 180); Dado("w_velvet", "gilt", 1.1f, -10, 0, 10, 14, new('S', 0, 1.5f), new('N', 0), new('W', 7), new('E', 4.2f), new('E', 11.6f)); Rug("felt_ochre", -7.9f, 1.9f, 0, 1.1f); Rug("felt_ochre", 7.4f, 1.9f, 0, 1.1f); Prop("low_table", 7.4f, .01f, 2.1f, 20);
        // the theatre: drapes down the sides, clouds overhead, and little lights so the shareholders don't fall
        Into("F3A"); foreach (var z in new[] { 16.4f, 19.2f, 22, 24.8f }) foreach (var s in new[] { -1, 1 }) { Prop("curtain", s * 7.86f, 0, z, -s * 90, 1.25f, null, null, "-"); Sconces(2.4f, 5, s * 7.97f, z + 1.4f, -s * 90); } foreach (var z in new[] { 17.4f, 20.6f, 23.8f }) foreach (var x in new[] { -4.4f, 0, 4.4f }) Prop("baffles", x, 7, z, 0, 1.3f, null, null, "-", null, "felt=" + (x == 0 ? "felt_rust" : "w_velvet")); for (int r = 0; r < 6; r++) foreach (var s in new[] { -1, 1 }) { Cube("light_dim", new Vector3(s * 1.2f, .16f, 17 + r * 1.35f), new Vector3(.02f, .05f, .14f), null, -1, false); Point(new Vector3(s * 1.05f, .2f, 17 + r * 1.35f), 1.4f, Amber, .12f, false); }
        Into("F3B"); { const float cx = -18.35f, cz = 7; for (int i = 0; i < 12; i++) { float a = 105 + i * 30; if (Mathf.Abs(Mathf.DeltaAngle(a, 90)) < 12) continue; var p = Ring(cx, cz, 7.86f, a); Cube("wood_dark", new Vector3(p.x, 2.5f, p.z), new Vector3(.5f, 5, .16f), null, .4f, false, a); Cube("gilt", new Vector3(p.x, .16f, p.z), new Vector3(.58f, .32f, .22f), null, .2f, false, a); Cube("gilt", new Vector3(p.x, 4.7f, p.z), new Vector3(.58f, .2f, .22f), null, .2f, false, a); var q = Ring(cx, cz, 7.77f, a); Sconces(2.5f, 5, q.x, q.z, a + 180); } var d = new Mk(); var mid = new Vector3(cx, .012f, cz); for (int i = 0; i < 48; i++) { Vector3 A = Ring(cx, cz, 3.4f, i * 7.5f, .012f), B = Ring(cx, cz, 3.4f, (i + 1) * 7.5f, .012f); Vector2 U(Vector3 v) => new(v.x, v.z); d.Quad(mid, B, A, mid, U(mid), U(B), U(A), U(mid)); } Obj("round_rug", d.Done("round_rug"), M("f_carpet_red"), Cur, .8f, false); }
        Into("F3C"); Dado("w_blue", "wood", .95f, 10.2f, .4f, 20, 8.2f, new Hole('W', 4.2f)); Slats("slats", 19.985f, 1.7f, -90, 19.985f, 6.75f, -90); Tiles(3, 13.8f, 4.2f, 16.8f, 4.2f, 19, 4.2f); Rug("felt_navy", 15, 4.2f, 0, 1.2f);
        Into("F3D"); Cove("w_gallery", 10.2f, 8.8f, 18, 16, 3.2f, Warm, 6, .45f, .28f); Rug("felt_ochre", 13.2f, 12.8f, 0, 1.2f);
        Into("F3M"); Dado("w_red", "gilt", 1, 18.2f, 9.4f, 23, 15.4f, new('W', 12.4f), new('E', 10.4f), new('E', 12.4f), new('E', 14.4f)); Dado("w_green", "wood", 1, 23.2f, 9.4f, 28, 15.4f, new('W', 14.4f), new('E', 10.4f), new('E', 12.4f), new('E', 14.4f)); Sconces(1.8f, 4, 20.6f, 9.42f, 0, 20.6f, 15.38f, 180, 25.6f, 15.38f, 180, 30.6f, 9.42f, 0, 30.6f, 15.38f, 180); Pend(2.9f, 6, .8f, Warm, "red", 34.6f, 11.4f, 34.6f, 13.4f);
        Into("F3N"); for (int i = 0; i < 9; i++) { Prop("cable_tray", 38.65f, 2.7f, 14 + i * 4, 90, 1, null, null, "-"); Prop("sprinklers", 40.7f, 2.7f, 14 + i * 4, 90, 1, null, null, "-"); }
    }
    static void DressFourth()
    {
        // the lab: benches behind glass, and lights that mean it
        Into("F4"); foreach (var s in new[] { -1, 1 }) { foreach (var z in new[] { 3.5f, 4.7f, 5.9f, 7.1f - .0f }) if (z < 7) Prop("glass_wall", s * 2.5f, 0, z, 90); Line(s * 4.6f, 5.2f, 3.2f, 0, 8, Neutral); foreach (var x in new[] { 3.9f, 5.2f }) Prop("stool", s * x, 0, 4.35f, x * 40); } Dado("w_panels", "metal", .9f, -9, 0, 9, 13, new('S', 0, 1.5f), new('N', -4), new('N', 4), new('W', 8), new('E', 8)); Tiles(3.2f, 0, 3.4f, 0, 9, -7, 9.6f, 7, 9.6f, -3.6f, 9.6f, 3.6f, 9.6f); Prop("shelf_unit", -8.72f, 0, 5.75f, 90, .95f); foreach (var x in new[] { -2.4f, 2.4f }) Prop("waste_station", x * .9f, 0, 12.72f, 180, .8f, null, null, "b", null, "enamel_sage=enamel_blue,enamel_ochre=yellow"); Green(6.4f, 9.6f, 0); Green(-6.2f, 9.4f, 0); { var f = new Mk(); f.Floor(-2.4f, .4f, 2.4f, 12.6f, .006f, true); Obj("inlay", f.Done("inlay"), M("f_carpet"), Cur, .8f, false); }
        Into("F4B"); Cube("yellow", new Vector3(-7.1f, .006f, 18.35f), new Vector3(13.4f, .01f, .32f), null, .4f, false); foreach (var x in new[] { -12.6f, -1.6f }) { Prop("painted_wooden_bench", x, 0, 16.6f, x < -5 ? 90 : -90); } foreach (var x in new[] { -11.2f, -3.2f }) { Cube("enamel_red", new Vector3(x, 2.6f, 13.27f), new Vector3(2.6f, .42f, .04f), null, .3f, false); Label("MORAL HIGH GROUND", 1.05f, Pale, x, 2.6f, 13.3f, 180, 2.5f, .3f); } for (int i = 0; i < 3; i++) Prop("duct_round", -11.6f + i * 4.4f, 4.6f, 14.4f, 0, 1.1f, null, null, "-");
        Into("F4C"); Cove("w_gallery", .3f, 13.2f, 13, 19.6f, 3.4f, Warm, 7, .5f, .3f); Rug("felt_grey", 8.9f, 14.5f, 0, 1); Slats("slats_dark", 12.985f, 15, -90, 12.985f, 16.2f, -90, 12.985f, 17.4f, -90);
        Into("F4D"); Dado("w_ochre", "wood", .9f, 9.2f, 3.4f, 18, 12.6f, new('W', 8), new('E', 8)); Dado("w_ochre", "wood", .9f, 18.2f, 5.4f, 23.2f, 10.6f, new('W', 8), new('E', 8)); Tiles(3, 13.8f, 8, 10.2f, 8, 16.8f, 8); Prop("shelf_unit", 9.5f, 0, 5.2f, 90, .9f);
    }
    static void DressBelow()
    {
        Into("B"); for (int i = 0; i < 4; i++) { Prop("sconce", (i % 2 * 2 - 1) * 2.98f, 1.95f, 3 + i * 3.4f, i % 2 == 0 ? 90 : -90, 1.2f, null, null, "-", null, "brass=metal_dark"); Point(new Vector3((i % 2 * 2 - 1) * 2.7f, 1.95f, 3 + i * 3.4f), 5, Amber, 1.6f, false); Prop("cable_tray", .2f, 2.8f, 2 + i * 4, 90, 1, null, null, "-"); }
        Into("BA"); Pend(4.6f, 26, 1.5f, Amber, "black", 0, 18.6f, 0, 22, 0, 25.4f, 0, 28.8f, 0, 32.2f, -8.6f, 22, 8.6f, 25.2f, -8.6f, 28.8f, 8.6f, 32); Rug("f_carpet_red", 0, 21, 90, 1.2f); Rug("f_carpet_red", 0, 32, 90, 1.2f);
        Into("BB"); for (int i = 0; i < 6; i++) Prop("cable_tray", -5.4f - i * 4, 8, 4.4f, 0, 1, null, null, "-"); Cube("yellow", new Vector3(-12.6f, .004f, 8), new Vector3(.12f, .006f, 14), null, .3f, false);
        Into("BC"); for (int i = 0; i < 4; i++) { Prop("cable_tray", 5 + i * 4, 3.6f, 7, 0, 1, null, null, "-"); Prop("duct_round", 5 + i * 4, 3.6f, 14.2f, 0, 1, null, null, "-"); }
        Into("Court"); Coffer("wood_dark", -7, 0, 7, 15, 5, 3, 3, .22f, .24f); Dado("wood_dark", "gilt", 1.15f, -7, 0, 7, 15); Sconces(2.4f, 6, -6.97f, 4.6f, 90, 6.97f, 4.6f, -90, -6.97f, 9.6f, 90, 6.97f, 9.6f, -90, -3.2f, 14.97f, 180, 3.2f, 14.97f, 180); Slats("slats_dark", -1.2f, 14.985f, 180, 0, 14.985f, 180, 1.2f, 14.985f, 180); Moulds("wood_dark", 2.1f, 1.1f, -6.985f, 2.4f, 90, 6.985f, 2.4f, -90, -6.985f, 12, 90, 6.985f, 12, -90);
        Into("Sand"); Dado("w_ochre", "wood", .7f, 15.2f, 8.4f, 24, 16.6f); Pend(3.6f, 8, 1.1f, Warm, "red", 17.6f, 12.4f, 21.8f, 12.4f);
    }
}
