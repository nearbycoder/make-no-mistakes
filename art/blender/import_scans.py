"""Turn Poly Haven scans (CC0) into game-ready FBX + textures.
Run: blender -b -P art/blender/import_scans.py -- <shard>/<shards> [name ...]"""
import bpy, bmesh, json, math, os, random, shutil, sys
from mathutils import Matrix, Vector
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + "/../..")
SRC, OUT = ROOT + "/.work/ph/models", ROOT + "/game/Assets/Scans"
# name: (triangle budget, texture size, which nodes to keep: None = all joined, or indexes for one variant)
B = {n: (t, s, k) for n, t, s, k in (l.split() for l in """metal_office_desk 5000 1024 -|drawer_cabinet 4500 1024 -|potted_plant_01 9000 1024 -|potted_plant_02 9000 1024 -|potted_plant_04 6000 1024 -
pachira_aquatica_01 9000 1024 0|calathea_orbifolia_01 5000 1024 0|mid_century_lounge_chair 5000 1024 -|sofa_03 6000 1024 -|marble_bust_01 9000 1024 -|horse_statue_01 9000 1024 -|horse_head 6000 1024 -
island_tree_01 14000 1024 -|island_tree_02 14000 1024 -|tree_small_02 14000 1024 -|grass_medium_01 260 512 0|grass_medium_02 260 512 0|grass_bermuda_01 200 512 0|dandelion_01 900 512 0|celandine_01 700 512 0
periwinkle_plant 1500 512 0|shrub_01 5000 1024 -|shrub_03 2500 1024 0|rock_07 2500 1024 -|street_lamp_01 6000 1024 -|painted_wooden_bench 2000 1024 -|lemon 1200 512 -|rubber_duck_toy 2500 512 -
wall_clock 2500 512 -|desk_lamp_arm_01 4000 512 -|security_camera_01 3000 512 -|korean_fire_extinguisher_01 3500 512 -|cardboard_box_01 1500 512 -|stationery_supplies 3500 512 -|vintage_stapler 1800 512 -
office_notepads 900 512 -|binder_notebook 2500 512 -|metal_trash_can 3500 512 -|fancy_picture_frame_01 900 1024 -|modular_industrial_pipes_01 5000 512 -|modular_airduct_rectangular_01 6000 512 -
mounted_fluorescent_lights 4000 512 0|power_box_01 3500 512 -|Chandelier_03 9000 1024 -|book_encyclopedia_set_01 6000 512 -|wooden_bookshelf_worn 5000 1024 -|rusted_spade_01 2000 512 -|concrete_cat_statue 3500 512 -
WetFloorSign_01 700 512 -|gothic_statue 9000 1024 -|Camera_01 6000 512 -|tea_set_01 7000 512 -|ceramic_vase_01 2500 512 -|fire_alarm 1500 512 -|wooden_crate_01 2500 512 0
modern_coffee_table_01 2500 512 -|wooden_bucket_01 2500 512 -|modular_chainlink_fence 6000 512 -|planter_box_01 2500 512 -|bronze_whale_statue 3000 512 -|utility_box_01 3000 512 -
exterior_aircon_unit 5000 512 -|clipboard 1500 512 -|modern_ceiling_lamp_01 2500 512 -|round_spectacles 1500 512 -
SchoolChair_01 2500 512 -|SchoolDesk_01 3000 512 -|CashRegister_01 4000 512 -|Megaphone_01 2500 512 -|Television_01 3000 512 -|classic_laptop 3000 512 -|korean_public_payphone_01 5000 512 -|vintage_electric_kettle 4000 512 -|electric_stove 5000 512 -|dining_table 2500 512 -|vintage_microwave 3500 512 -|garden_gnome 3500 512 -|hanging_industrial_lamp 2500 512 -|industrial_storage_cart 4000 512 -|old_military_crate 2500 512 -|plastic_broom 1800 512 -|portable_generator 6000 512 -|retro_multimeter 2500 512 -|rollershutter_door 3000 512 -|round_wooden_table_01 2500 512 -|side_table_01 2500 512 -|standing_chalkboard_01 2500 512 -|treasure_chest 4000 512 -|vintage_suitcase 3000 512 -|vintage_radio_transceiver 5000 512 -|vintage_spacecraft_instrument 5000 512 -|vintage_grandfather_clock_01 5000 512 -|wooden_bowl_01 1200 512 -|strawberry_chocolate_cake 3000 512 -|plastic_monobloc_chair_01 2500 512 -|vintage_video_camera 5000 512 -|chess_set 7000 512 -|modern_arm_chair_01 4000 512 -|carved_wooden_plate 900 512 -|brass_pot_01 2000 512 -|hand_truck 3000 512 -|plastic_crate_01 2500 512 -|moon_rock_01 2500 512 -|vintage_oil_lamp 4000 512 -|wooden_picnic_table 2000 512 -|industrial_microscope 5000 512 -|trashbag 2000 512 -|pocket_watch 3000 512 -|vintage_telephone_wall_clock 4000 512 -|ArmChair_01 4500 512 -|throw_pillows_01 3000 512 -|wooden_barrels_01 4000 512 -""".replace("\n", "|").split("|")) for n, t, s, k in [(n, int(t), int(s), k)]}


def tris(o): o.data.calc_loop_triangles(); return len(o.data.loop_triangles)


def thin(o, keep, grow):
    """Keep a random share of the loose pieces (leaves) and scale the survivors up, so a canopy stays full."""
    bm = bmesh.new(); bm.from_mesh(o.data); seen, kill, rnd = set(), [], random.Random(7); bm.verts.ensure_lookup_table()
    for v in bm.verts:
        if v.index in seen: continue
        st, isl = [v], []; seen.add(v.index)
        while st:
            a = st.pop(); isl.append(a)
            for e in a.link_edges:
                b = e.other_vert(a)
                if b.index not in seen: seen.add(b.index); st.append(b)
        if rnd.random() > keep: kill += isl
        else:
            c = sum((x.co for x in isl), Vector()) / len(isl)
            for x in isl: x.co = c + (x.co - c) * grow
    bmesh.ops.delete(bm, geom=kill, context="VERTS"); bm.to_mesh(o.data); bm.free()


def settle(n, obs):
    """Two scans come as a display, with their pieces hanging in the air. Put those on the table (and some pencils in the cup)."""
    if n not in ("stationery_supplies", "vintage_stapler"): return
    bpy.context.view_layer.update(); by = {o.name.split(n + "_")[1]: o for o in obs}; body = by["pencilcup" if n[0] == "s" else "base"]
    def low(o): return min((o.matrix_world @ v.co).z for v in o.data.vertices)
    def put(o, x, y, rot, lift=0):
        o.matrix_world = Matrix.Translation((x, y, 0)) @ rot @ Matrix.Translation(-sum((Vector(c) for c in o.bound_box), Vector()) / 8); bpy.context.view_layer.update()
        o.matrix_world = Matrix.Translation((0, 0, low(body) + lift - low(o))) @ o.matrix_world; bpy.context.view_layer.update()
    def turn(d, axis="Z"): return Matrix.Rotation(math.radians(d), 4, axis)
    if n[0] == "v": put(by["staples"], .03, -.05, turn(12)); put(by["staple_single"], -.02, -.055, turn(-30)); return
    cx, cy = body.matrix_world.translation.x, body.matrix_world.translation.y
    for k, (o, a) in enumerate((("pencil_new_a", 20), ("pencil_new_b", 140), ("pen_blue", 260))): put(by[o], cx + .008 * math.cos(math.radians(a)), cy + .008 * math.sin(math.radians(a)), turn(a) @ turn(-80, "Y"), .006)
    for o, y, a in (("pen_fancy", .012, 7), ("pen_red", -.012, -3), ("pencil_used", -.032, 4), ("pencil_old", .034, -6)): put(by[o], -.05, y, turn(a))
    put(by["eraser"], .03, -.05, turn(24))


def run(n):
    budget, size, keep = B[n]
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=f"{SRC}/{n}/{n}.gltf")
    obs = sorted([o for o in bpy.context.scene.objects if o.type == "MESH"], key=lambda o: o.name)
    if keep != "-":
        for o in obs[1:]: bpy.data.objects.remove(o)
        obs = obs[:1]
    settle(n, obs)
    leafy = {m for m in bpy.data.materials if (m.use_nodes and any(x.type == "BSDF_PRINCIPLED" and x.inputs["Alpha"].is_linked for x in m.node_tree.nodes)) or "lea" in m.name or "needle" in m.name}
    for o in obs:
        o.data = o.data.copy()
        if o.data.shape_keys: o.shape_key_clear()
        o.data.transform(o.matrix_world); o.parent = None; o.matrix_world = Matrix()
    bpy.ops.object.select_all(action="DESELECT")
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    if len(obs) > 1: bpy.ops.object.join()
    if len(obs[0].data.materials) > 1:
        bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.mesh.separate(type="MATERIAL"); bpy.ops.object.mode_set(mode="OBJECT")
    parts = [o for o in bpy.context.scene.objects if o.type == "MESH"]; total = sum(map(tris, parts))
    for o in parts:
        t, share = tris(o), max(80, budget * tris(o) / total)
        big = total > 150000
        if big: share = budget * (.7 if o.data.materials[0] in leafy else .3)
        if t <= share: continue
        if o.data.materials[0] in leafy and big:
            k = share * 1.0 / t
            if k < .25: thin(o, max(k * 3, .012), min(3.2, (1 / (k * 3)) ** .38)); t = tris(o)
        if t > share:
            bpy.context.view_layer.objects.active = o; m = o.modifiers.new("d", "DECIMATE"); m.ratio = share / t; bpy.ops.object.modifier_apply(modifier="d")
    bpy.ops.object.select_all(action="DESELECT")
    for o in parts: o.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    if len(parts) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; o.name = o.data.name = n
    c = [Vector(v) for v in o.bound_box]; lo, hi = [min(v[a] for v in c) for a in range(3)], [max(v[a] for v in c) for a in range(3)]
    plant = any(w in n for w in ("tree", "grass", "dandelion", "celandine", "shrub", "periwinkle", "plant", "pachira", "calathea"))
    o.data.transform(Matrix.Translation((-(lo[0] + hi[0]) / 2 if not plant else 0, -(lo[1] + hi[1]) / 2 if not plant else 0, -lo[2] if not ("tree" in n or "grass" in n) else 0)))
    d = f"{OUT}/{n}"; os.makedirs(d, exist_ok=True); info = {}
    for i, m in enumerate(o.data.materials):
        if not m: continue
        key = f"scan_{n}_{i}"; e = dict(cut=False)
        p = next((x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED"), None)
        def image(sock):
            st = [l.from_node for l in p.inputs[sock].links]
            while st:
                x = st.pop()
                if x.type == "TEX_IMAGE": return x.image
                st += [l.from_node for s in x.inputs for l in s.links]
        for sock, tag in (("Base Color", "diff"), ("Normal", "nor"), ("Roughness", "arm")):
            im = image(sock) if p else None
            if not im: continue
            q = im.copy(); q.scale(min(size, im.size[0]), min(size, im.size[1])) if im.size[0] > size else None
            alpha = tag == "diff" and p.inputs["Alpha"].is_linked; ext = "png" if alpha else "jpg"
            s = bpy.context.scene.render.image_settings; s.file_format = "PNG" if alpha else "JPEG"; s.color_mode = "RGBA" if alpha else "RGB"; s.quality = 90
            q.file_format = "PNG" if alpha else "JPEG"; q.filepath_raw = f"{d}/{key}_{tag}.{ext}"; q.save(); e[tag] = f"{key}_{tag}.{ext}"; e["cut"] |= alpha
        if p and "diff" not in e: e["color"] = list(p.inputs["Base Color"].default_value)
        if p and "arm" not in e: e["rough"], e["metal"] = p.inputs["Roughness"].default_value, p.inputs["Metallic"].default_value
        if p and p.inputs["Transmission Weight"].default_value > .3: e["glass"] = True
        info[key] = e
        m.name = key
    json.dump(info, open(f"{d}/{n}.json", "w"), indent=1)
    bpy.ops.export_scene.fbx(filepath=f"{d}/{n}.fbx", use_selection=True, axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF", add_leaf_bones=False, bake_anim=False, object_types={"MESH"}, path_mode="STRIP")
    print(f"SCAN {n:32s} {total:8d} -> {tris(o):6d} tris  {hi[0]-lo[0]:.2f} x {hi[1]-lo[1]:.2f} x {hi[2]-lo[2]:.2f} m  {len(info)} materials{' cutout' if any(x['cut'] for x in info.values()) else ''}", flush=True)
    if os.environ.get("KEEP"): bpy.ops.wm.save_as_mainfile(filepath=f"{ROOT}/.work/scan_{n}.blend")


a = sys.argv[sys.argv.index("--") + 1:]; i, k = map(int, a[0].split("/"))
for j, n in enumerate(a[1:] or sorted(B)):
    if j % k == i:
        try: run(n)
        except Exception as e: print("SCANFAIL", n, repr(e), flush=True)
