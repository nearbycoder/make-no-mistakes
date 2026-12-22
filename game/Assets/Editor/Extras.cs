using System.Linq;
using UnityEngine;
using static Kit;

/// Things that belong to a story rather than to a room: a baking table, three questions on a stand, the room nobody painted, and everything worth a second look.
public static partial class WorldBuilder
{
    static Transform Into(string zone) { var z = Zones.First(q => q.name == zone); Z = z; return Cur = z.transform; }
    static void Extras()
    {
        TagIt(GameObject.Find("Office_walls"), "off_walls"); TagIt(GameObject.Find("Office_floor"), "off_floor");
        // the chief executive has papers to sign
        Into("Board"); Prop("papers", -4.05f, .78f, 51.05f, -80, 1.15f, null, null, "-"); Prop("clipboard", -4.12f, .78f, 50.72f, -96, 1, null, null, "-"); Hot("board_sign", "Sign", new Vector3(-4.08f, .86f, 50.95f), new Vector3(.55f, .3f, .8f), 2.6f, "paper");
        // three questions for the oracle
        Into("Agi"); Prop("lectern", -404.2f, 0, -8.9f, 162, 1, null, null, "m"); { var q = At("agi_qs", new Vector3(-404.2f, 0, -8.9f), new Vector3(0, 162, 0)).transform; foreach (var (i, s, p) in new[] { (1, "Are you\nconscious?", "Ask: are you conscious?"), (2, "What’s for\ndinner?", "Ask: what should I have for dinner?"), (3, "Cure\neverything?", "Ask: can you cure everything?") }) { float x = .22f - (i - 1) * .22f; Button("agi_q" + i, p, new Vector3(x, 1.1f, .06f), "w_blue", .42f, new Vector3(14, 0, 0), q, 2.6f); Label(s, .42f, Pale, x, 1.155f, -.13f, 180, .22f, .12f, null, q, "Archivo-Medium").transform.localRotation = Quaternion.Euler(76, 180, 0); } } Spot(new Vector3(-404.2f, 4.2f, -10.2f), new Vector3(74, 20, 0), 42, 7, Warm, 60, true, false);
        Baking(); White();
        // a man comes out of an office with a metal case
        Into("Outside"); var tree = Cur.GetComponentsInChildren<Transform>().First(t => t.name == "island_tree_01" && (new Vector2(t.position.x, t.position.z) - new Vector2(407, 12)).magnitude < 1).position; var at = tree + new Vector3(-1.5f, 0, -1.9f); var cs = At("opn_case", at, new Vector3(0, 214, 0)); Ground(cs); Prop("flight_case", 0, 0, 0, 0, 1, null, null, "-", cs.transform, null, false); off.Add(cs); at = cs.transform.position; var rb = At("opn_robin", at + new Vector3(-.1f, .47f, .05f), new Vector3(0, 210, 0)); Prop("robin", 0, 0, 0, 0, 1.15f, null, null, "-", rb.transform, null, false); off.Add(rb); Hot("opn_spot", "Put him down", at + Vector3.up * .3f, new Vector3(1.7f, .9f, 1.7f), 3.4f, "");
        // chairs somebody has to sit in
        Into("F2A"); Hot("tur_chair", "Take a seat", new Vector3(-11, .62f, 6), new Vector3(.62f, .9f, .62f), 2.8f, ""); Into("F2B"); Hot("exam_chair", "Sit the exam", new Vector3(0, .62f, 15.88f), new Vector3(.62f, .9f, .62f), 2.8f, "");
        Looks();
    }
    static void Baking()
    {
        Into("Red"); var b = Group("bake_set", false); Prop("dining_table", 11.7f, 0, 69.6f, 90, .92f, null, null, "b", b, null, false); const float y = .775f; Prop("wooden_bowl_01", 11.62f, y, 69.6f, 0, 1.7f, null, "bake_bowl", "-", b, null, false); var mx = Group("bake_mix", false, b); var mb = Prop("cake", 11.62f, y + .035f, 69.6f, 0, .5f, null, null, "-", mx, null, false); mb.transform.localScale = new Vector3(.62f, .35f, .62f);
        GameObject It(string id, string p, float x, float z) { var g = At("bake_" + id, new Vector3(x, y, z), default, b); Use(g, p, 2.8f, new Vector3(.34f, .34f, .32f), new Vector3(0, .1f, 0), "pop"); return g; }
        var bu = It("butter", "Add the butter", 11.7f, 68.95f).transform; Cube("paper", new Vector3(0, .008f, 0), new Vector3(.21f, .01f, .15f), bu, -1, false); Cube("icing", new Vector3(0, .046f, 0), new Vector3(.13f, .065f, .075f), bu, -1, false).GetComponent<MeshRenderer>().sharedMaterial = M("beige");
        var eg = It("eggs", "Add the eggs", 11.38f, 69.1f).transform; Cube("cardboard", new Vector3(0, .02f, 0), new Vector3(.21f, .04f, .14f), eg, -1, false); for (int i = 0; i < 4; i++) { var s = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.DestroyImmediate(s.GetComponent<Collider>()); s.transform.SetParent(eg, false); s.transform.localPosition = new Vector3(-.05f + i % 2 * .1f, .058f, -.033f + i / 2 * .066f); s.transform.localScale = new Vector3(.045f, .058f, .045f); s.GetComponent<MeshRenderer>().sharedMaterial = M("skin"); }
        var fl = It("flour", "Add the flour", 11.72f, 70.25f).transform; Cube("paper", new Vector3(0, .12f, 0), new Vector3(.17f, .24f, .11f), fl, -1, false); Cube("paper", new Vector3(0, .25f, 0), new Vector3(.17f, .03f, .06f), fl, -1, false); Label("SELF\nRAISING", .42f, new Color(.55f, .12f, .1f), -.057f - .03f, .13f, 0, 90, .16f, .14f, null, fl);
        var le = It("lemons", "Add the lemons", 11.36f, 70.1f).transform; foreach (var (x, z, r) in new[] { (-.05f, -.04f, 20f), (.05f, .0f, 100), (-.02f, .07f, 210) }) Prop("lemon", x, 0, z, r, 1.05f, null, null, "-", le, null, false, new Vector3(80, r, 0));
        Prop("tea_set_01", 11.95f, y, 70.0f, -70, .6f, null, null, "-", b, null, false); Spot(new Vector3(11.3f, 2.85f, 69.5f), new Vector3(82, 90, 0), 74, 5, Amber, 60, true, true, b);
    }
    /// White floor, white sky, and one door.
    static void White()
    {
        NewZone("White", new Bounds(Vector3.zero, new Vector3(300, 60, 300)), "", new Color(.86f, .86f, .86f), "hard", "wind", new Vector3(1400, 0, 400)); Z.fog = new Color(.93f, .93f, .93f); Z.fogDensity = .045f; Z.exposure = .1f; var f = new Mk(); f.Floor(-120, -120, 120, 120, 0, true); Obj("white_floor", f.Done("white_floor"), M("white"), Cur, -1);
        Prop("doorframe", 0, 0, 15, 0, 1, null, null, "-"); var d = Prop("door", -.535f, 0, 15, 0, 1, null, "white_door", "b", null, "wood=enamel_sage", false).AddComponent<Door>(); d.angle = -100; Use(d.gameObject, "Open it", 2.8f, new Vector3(1.1f, 2.1f, .3f), new Vector3(.535f, 1.05f, 0), "");
        var su = new GameObject("white_sun").AddComponent<Light>(); su.transform.SetParent(Cur, false); su.type = LightType.Directional; su.transform.localRotation = Quaternion.Euler(52, 24, 0); su.color = Color.white; su.intensity = .5f; su.shadows = LightShadows.Soft; su.lightmapBakeType = LightmapBakeType.Realtime; Z.own = new[] { su.gameObject };
        foreach (var c in Cur.GetComponentsInChildren<Renderer>()) { c.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; if (c is MeshRenderer m) GI(m, -1); }
    }
    static int looks;
    static void Looks()
    {
        looks = 0; void L(string zone, string id, float x, float y, float z, float sx, float sy, float sz, float reach = 2.9f) { if (Cur == null || Cur.name != zone) Into(zone); string t = "look_" + id + (Zones.SelectMany(q => q.GetComponentsInChildren<Tag>(true)).Any(q => q.id == "look_" + id) ? "-" + ++looks : ""); Hot(t, "Look", new Vector3(x, y, z), new Vector3(sx, sy, sz), reach, ""); }
        L("Office", "CAM", -8.75f, 2.72f, .35f, .4f, .4f, .4f, 4); L("Office", "PLANT", -8.4f, .8f, 12, .7f, 1.5f, .7f); L("Office", "CLOCK", 5.6f, 1.75f, 15.9f, .42f, .42f, .2f, 3.4f); L("Office", "FLOOR", -7.7f, .4f, 6, .5f, .75f, .5f); L("Office", "BOX", 7.9f, .4f, 7, .6f, .8f, .6f); L("Office", "CABINET", 8.55f, .62f, 12.45f, .5f, 1, 1); L("Office", "FIRE", 7.3f, .35f, .3f, .35f, .7f, .35f); L("Office", "ARM", 3.96f, 1, 8.03f, .3f, .55f, .3f); L("Office", "POSTER", -7.6f, 1.65f, 15.9f, .7f, .95f, .15f); L("Office", "SOFA", -1.6f, .5f, .62f, 2, .8f, .8f); L("Cor1", "POSTER", -1.5f, 1.6f, 19.7f, .15f, .95f, .7f); L("Cor1", "CAM", 1.35f, 2.35f, 25.35f, .4f, .4f, .4f, 4);
        L("Choice", "CAT", 0, 1.22f, 33.5f, .4f, .42f, .4f); L("Choice", "FOUNDER", -4.88f, 1.65f, 30.8f, .15f, 1.2f, .9f); L("Board", "TABLE", -7.7f, .85f, 51, 1.4f, .3f, .5f); L("Exec", "DESK", -19.55f, .95f, 51.35f, .5f, .4f, .9f); L("Exec", "BRASS", -19.4f, .92f, 50.52f, .28f, .3f, .28f); L("Gallery", "BUST", -7.4f, 1.4f, 37.6f, .5f, .75f, .5f); L("Gallery", "LAW", -8.3f, 1.4f, 44.55f, 2, 2, .3f); L("Lobby", "POSTER", 1.12f, 1.7f, 57, .15f, 1.2f, .9f); L("Lobby", "FLOOR", 5.1f, .4f, 60.6f, .5f, .75f, .5f);
        L("Data", "RACK", 1.55f, 1.2f, 66, .5f, 1.8f, .8f); L("Data", "AIR", 6.4f, .6f, 71.5f, .6f, 1, .9f); foreach (var (n, x, z) in new[] { (1, -20.5f, 84.55f), (2, -23.8f, 79.45f), (3, -26f, 84.65f), (4, -26.6f, 79.55f), (5, -29.5f, 79.35f), (6, -32.4f, 79.45f), (7, -35.4f, 79.55f) }) L("Garden", "T" + n, x, .55f, z, .85f, 1.1f, .4f, 3.6f);
        L("F2", "OLDCLOCK", 6.6f, 1.05f, 11.6f, .55f, 2, .45f); L("F2", "WAIT", -4.6f, .5f, 3.4f, 2.1f, .8f, .5f); L("F2B", "CHALK", 6.8f, 1.2f, 25.5f, 1.1f, 1.7f, .6f); L("F2C", "CART", 11.4f, .7f, 2, 1, 1.3f, .7f); L("F3", "FOUNTAIN", 0, .55f, 6, 1.6f, .9f, .7f); L("F3A", "LENS", -3.1f, 1.5f, 26, .4f, .5f, .5f); { var p = Ring(-18.35f, 7, 6.4f, 240); L("F3B", "CHEST", p.x, .4f, p.z, 1, .85f, .9f); } L("F3C", "CAKE", 18.3f, .85f, 2, .4f, .3f, .4f); L("F3D", "TILL", 14, 1.2f, 10, .5f, .5f, .5f); L("F3M", "OWL", 25.4f, 1.3f, 10.1f, .45f, .65f, .45f);
        L("F4", "CHESS", 4.4f, .95f, 4.9f, .55f, .3f, .55f); L("F4", "MICRO", -4.9f, 1.05f, 5, .4f, .5f, .4f); L("F4", "SUM", -7.5f, 1.2f, 11.5f, .8f, 1.6f, .6f); L("F4", "NAP", -6.6f, .5f, .7f, 2, .8f, .8f); L("F4D", "BUDGET", 13.1f, .76f, 4.6f, .22f, .22f, .22f); L("F4D", "MICRO", 24.4f, .7f, 9.2f, .4f, .4f, .4f);
        L("B", "PLANB", -2.6f, .3f, 12.4f, .6f, .65f, .8f); L("BA", "LIBRARY", -8.8f, .55f, 38.8f, .9f, 1, .9f); L("BA", "COAT", -6.4f, .95f, 38.4f, .95f, 1.8f, .95f); L("BB", "GEN", -4.4f, .5f, 1.2f, 1, 1, .8f); L("BB", "REACTOR", -17.75f, 1.2f, 8, .4f, 1.4f, 2, 3.6f); L("BC", "WAVE", 19.3f, 1.08f, 9.8f, .4f, .4f, .6f); L("BC", "ROBOTS", 6.95f, .95f, 2.15f, 4.4f, 1.8f, .5f); L("BC", "LENS", 11.6f, 1.55f, 9.4f, .5f, .5f, .5f); L("R", "SOLAR", 2.6f, .95f, 18, 1.8f, .4f, 1.4f, 3.4f); L("Sand", "GNOME", 23.2f, .4f, 9.4f, .4f, .8f, .4f); L("Sand", "GLASS", 19.6f, 1.75f, 8.5f, 3.6f, 1.1f, .12f, 3.6f);
    }
}
