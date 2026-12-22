"""Sam: a realistic person from MPFB (MakeHuman, CC0 output), dressed, posed, and baked to static meshes.
Needs the MPFB extension plus the CC0 'makehuman system assets' pack in a Blender profile: see art/README.md.
Run: BLENDER_USER_RESOURCES=.work/bl blender -b -P art/blender/human.py -- [--try]"""
import bpy, sys, os, math, glob, json
from mathutils import Matrix, Vector, Euler, Quaternion
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import addon_utils
M = "bl_ext.blender_org.mpfb"
ROOT = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + "/../.."); DATA = ROOT + "/.work/bl/extensions/.user/blender_org/mpfb/data"
OUT = ROOT + "/game/Assets/Scans/sam"


def start():
    bpy.ops.wm.read_factory_settings(use_empty=True); addon_utils.enable(M, default_set=True)
    from importlib import import_module as I
    return I(M + ".services.humanservice").HumanService, I(M + ".services.targetservice").TargetService


def person(suit, hair="short02", skin="young_caucasian_male", age=.52, weight=.5):
    H, T = start(); d = T.get_default_macro_info_dict()
    d.update(gender=1.0, age=age, muscle=.45, weight=weight, height=.55, proportions=.6)
    b = H.create_human(macro_detail_dict=d); r = H.add_builtin_rig(b, "game_engine")
    H.set_character_skin(f"{DATA}/skins/{skin}/{skin}.mhmat", b, skin_type="GAMEENGINE")
    for kind, n in (("Clothes", f"clothes/{suit}"), ("Clothes", "clothes/shoes03"), ("Hair", f"hair/{hair}"), ("Eyes", "eyes/high-poly"), ("Eyebrows", "eyebrows/eyebrow001")):
        f = glob.glob(f"{DATA}/{n}/*.mhclo")
        if f: H.add_mhclo_asset(f[0], b, asset_type=kind, subdiv_levels=0, material_type="GAMEENGINE")
        else: print("MISSING", n)
    return b, r


def pose(r, P):
    """P: bone -> rotation in degrees about the character's own axes (X: his left, Y: back, Z: up)."""
    bpy.context.view_layer.objects.active = r
    for n, e in P.items():
        for side in ("_l", "_r") if n + "_l" in r.pose.bones else ("",):
            pb = r.pose.bones[n + side]; x, y, z, tw = (*e, 0)[:4]
            if side == "_r": y, z, tw = -y, -z, -tw
            q = Euler([math.radians(a) for a in (x, y, z)]).to_matrix(); m = pb.bone.matrix_local.to_3x3()
            bpy.context.view_layer.update()
            pb.rotation_mode = "QUATERNION"; pb.rotation_quaternion = (m.inverted() @ q @ m).to_quaternion() @ Quaternion((0, 1, 0), math.radians(tw))
    bpy.context.view_layer.update()


SIT = dict(spine_01=(-4, 0, 0), spine_02=(8, 0, 0), spine_03=(10, 0, 0), neck_01=(6, 0, 0), head=(4, 0, 0), thigh=(-84, 0, 6), calf=(84, 0, 0), foot=(0, 0, 0), upperarm=(-24, 38, 0), lowerarm=(-58, 0, -48, 55), hand=(6, 0, 0, 25), index_01=(0, 0, 0))
STAND = dict(upperarm=(4, 47, 0), lowerarm=(-4, 0, 0, 10), spine_02=(2, 0, 0))


def shoot(path, dist=3.4, z=1.0, yaw=25, lens=60, res=(420, 620)):
    s = bpy.context.scene; c = bpy.data.objects.get("cam") or bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    if c.name not in s.collection.objects: s.collection.objects.link(c)
    s.camera = c; c.data.lens = lens; a = math.radians(yaw); c.location = (math.sin(a) * dist, -math.cos(a) * dist, z + .15); c.rotation_euler = (Vector((0, 0, z)) - c.location).to_track_quat("-Z", "Y").to_euler()
    if "sun" not in bpy.data.objects:
        for n, rot, e in (("sun", (50, 0, 35), 3), ("sun2", (65, 0, -70), 1)):
            l = bpy.data.lights.new(n, "SUN"); l.energy = e; o = bpy.data.objects.new(n, l); o.rotation_euler = [math.radians(v) for v in rot]; s.collection.objects.link(o)
        w = bpy.data.worlds.new("w"); s.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.5, .55, .6, 1)
    s.render.engine = "BLENDER_EEVEE"; s.view_settings.view_transform = "AgX"; s.render.resolution_x, s.render.resolution_y = res; s.render.filepath = path; bpy.ops.render.render(write_still=True)


def bake(name, budget):
    """Freeze pose and clothes into one mesh, copy textures, write the same json the scans use."""
    dg = bpy.context.evaluated_depsgraph_get(); parts = []
    for o in [o for o in bpy.context.scene.objects if o.type == "MESH"]:
        for m in o.modifiers:
            if m.type == "SUBSURF": m.show_viewport = False
        dg.update(); me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()), depsgraph=dg); me.transform(o.matrix_world)
        n = bpy.data.objects.new("b", me); bpy.context.scene.collection.objects.link(n); n["src"] = o.name; parts.append(n)
    tot = sum(len(p.data.polygons) for p in parts); os.makedirs(OUT, exist_ok=True); info = {}
    for i, o in enumerate(parts):
        k = budget / (tot * 2); hairy = "hair" in o["src"] or "brow" in o["src"] or "short" in o["src"]
        if k < 1 and not hairy and "eye" not in o["src"] and "high" not in o["src"]:
            bpy.context.view_layer.objects.active = o; m = o.modifiers.new("d", "DECIMATE"); m.ratio = max(k, .02); bpy.ops.object.modifier_apply(modifier="d")
        ms = [m for m in o.data.materials if m]
        if not ms: continue
        m = ms[0].copy(); key = f"scan_sam_{o['src'].split('.')[-1].lower()}"; e = dict(cut=False); ims = [x.image for x in m.node_tree.nodes if x.type == "TEX_IMAGE" and x.image]
        for im in ims:
            f = im.filepath.lower(); tag = "nor" if "norm" in f else "diff" if "diff" in f or len(ims) == 1 or not any(w in f for w in ("spec", "bump", "ao", "trans")) else None
            if not tag or tag in e: continue
            q = im.copy(); z = 1024 if "skin" in f or "suit" in f else 512
            if q.size[0] > z: q.scale(z, int(z * q.size[1] / q.size[0]))
            q.filepath_raw = f"{OUT}/{key}_{tag}.png"; q.file_format = "PNG"; q.save(); e[tag] = f"{key}_{tag}.png"
        e["cut"] = hairy; e["rough"], e["metal"] = (.35 if "eye" in key else .62 if "body" in key or "human" in key else .85), 0; info[key] = e
        o.data.materials.clear(); m.name = key; o.data.materials.append(m)
        for pl in o.data.polygons: pl.material_index = 0
    bpy.ops.object.select_all(action="DESELECT")
    for o in parts: o.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]; bpy.ops.object.join(); o = parts[0]; o.name = o.data.name = name
    zs = min(v.co.z for v in o.data.vertices); o.data.transform(Matrix.Translation((0, 0, -zs)) if name != "sam_sit" else Matrix.Translation((0, 0, -zs)))
    f = f"{OUT}/sam.json"; old = json.load(open(f)) if os.path.exists(f) else {}; json.dump(old | info, open(f, "w"), indent=1)
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=f"{OUT}/{name}.fbx", use_selection=True, axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF", bake_anim=False, object_types={"MESH"}, path_mode="STRIP")
    c = [Vector(v) for v in o.bound_box]; print("SAM", name, len(o.data.polygons), "polys", [round(min(v[a] for v in c), 2) for a in range(3)], [round(max(v[a] for v in c), 2) for a in range(3)], list(info))
    return o


if __name__ == "__main__":
    a = sys.argv[sys.argv.index("--") + 1:]
    if a[0] == "--try":
        for s in a[1:]:
            b, r = person(s); print("BONES", [x.name for x in r.pose.bones][:30], "H", b.dimensions[:]); pose(r, STAND); shoot(f"{ROOT}/.work/try_{s}.png")
            if s.endswith("1"): pose(r, SIT); shoot(f"{ROOT}/.work/try_{s}_sit.png", z=.8, yaw=60)
    if a[0] == "--make":
        b, r = person("male_casualsuit01"); pose(r, SIT if a[1] != "sam_stand" else STAND)
        o = bake(a[1], int(a[2]))
        if a[1] == "sam_low": bpy.data.libraries.write(f"{ROOT}/.work/sam_low.blend", {o}); os.remove(f"{OUT}/sam_low.fbx")
        [bpy.data.objects.remove(x) for x in list(bpy.context.scene.objects) if x != o]
        shoot(f"{ROOT}/.work/{a[1]}.png", z=.75 if a[1] != "sam_stand" else .9, yaw=55)
