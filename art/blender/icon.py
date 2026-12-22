"""The app icon: the key you press.   blender -b -P art/blender/icon.py -- out.png [size]"""
import bpy, bmesh, math, sys, os
args = sys.argv[sys.argv.index("--") + 1:]; out = os.path.abspath(args[0]); size = int(args[1]) if len(args) > 1 else 1024
bpy.ops.wm.read_factory_settings(use_empty=True); S = bpy.context.scene; C = bpy.context.collection
FONT = bpy.data.fonts.load(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../game/Assets/Fonts/Archivo-ExtraBold.ttf"))

def mat(n, col, rough=.5, glow=0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Roughness"].default_value = rough
    if glow: b.inputs["Emission Color"].default_value = (*col, 1); b.inputs["Emission Strength"].default_value = glow
    else:  # moulded plastic is never quite smooth
        nt = m.node_tree; t = nt.nodes.new("ShaderNodeTexNoise"); t.inputs["Scale"].default_value = 90; t.inputs["Detail"].default_value = 6; bp = nt.nodes.new("ShaderNodeBump"); bp.inputs["Strength"].default_value = .12; bp.inputs["Distance"].default_value = .01; nt.links.new(t.outputs["Fac"], bp.inputs["Height"]); nt.links.new(bp.outputs["Normal"], b.inputs["Normal"])
    return m
DARK, KEY, GLOW, DIM = mat("base", (.012, .012, .014), .6), mat("key", (.035, .036, .04), .42), mat("glow", (1, .36, .03), .4, 4.2), mat("dim", (.9, .85, .75), .6)

def cap(x, y, ch, lit=False, dz=0):
    bm = bmesh.new(); N = 24
    def ring(w, z, r):
        vs = []
        for cx, cy, a0 in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
            for i in range(N // 4 + 1): a = math.radians(a0 + i * 90 / (N // 4)); vs.append(bm.verts.new((cx * (w - r) + math.cos(a) * r, cy * (w - r) + math.sin(a) * r, z)))
        return vs
    rs = [ring(.92, 0, .12), ring(.9, .1, .13), ring(.72, .92, .2), ring(.68, .99, .2), ring(.62, 1.0, .19), ring(.4, .955, .16), ring(.16, .93, .1)]
    for a, b in zip(rs, rs[1:]):
        for i in range(len(a)): j = (i + 1) % len(a); bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(rs[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new("cap"); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new("cap", me); C.objects.link(o); o.location = (x, y, dz); me.materials.append(KEY)
    for p in me.polygons: p.use_smooth = True
    m = o.modifiers.new("s", "SUBSURF"); m.levels = m.render_levels = 2
    c = bpy.data.curves.new("t", "FONT"); c.body = ch; c.font = FONT; c.size = 1.24 if lit else .62; c.align_x = "CENTER"; c.align_y = "CENTER"; c.extrude = .012; t = bpy.data.objects.new("t", c); C.objects.link(t); t.location = (x, y + .0, dz + .952); c.materials.append(GLOW if lit else DIM)

for r, (row, off) in enumerate((("456789", -.5), ("ERTYUIO", 0), ("DFGHJKL", .48), ("CVBNM,.", 1.0))):
    for i, ch in enumerate(row):
        lit = ch == "Y"; x = (i - (2 if r == 0 else 3)) * 1.95 + off * 1.0; y = (1 - r) * 1.95; cap(x, y, ch, lit, -.12 if lit else 0)
bpy.ops.mesh.primitive_plane_add(size=60, location=(0, 0, -.02)); bpy.context.object.data.materials.append(DARK)

def area(loc, rot, sz, col, e): l = bpy.data.lights.new("a", "AREA"); l.size = sz; l.color = col; l.energy = e; o = bpy.data.objects.new("a", l); o.location = loc; o.rotation_euler = [math.radians(a) for a in rot]; C.objects.link(o)
area((-6, 5, 6), (50, 0, -130 + 180 + 0), 3, (.55, .72, 1), 420); area((5, 6, 5), (-55, 25, 0), 2.5, (1, .78, .5), 520); area((0, -7, 7), (45, 0, 0), 6, (1, .95, .88), 130)
p = bpy.data.lights.new("p", "POINT"); p.color = (1, .45, .08); p.energy = 48; p.shadow_soft_size = .3; o = bpy.data.objects.new("p", p); o.location = (0, 0, 1.75); C.objects.link(o)
w = bpy.data.worlds.new("w"); S.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.01, .012, .016, 1)
cam = bpy.data.cameras.new("c"); cam.lens = float(args[2]) if len(args) > 2 else 112; co = bpy.data.objects.new("c", cam); C.objects.link(co); S.camera = co
from mathutils import Vector
co.location = (0, -4.9, 8.0); tgt = Vector((0, .02, .75)); co.rotation_euler = (tgt - co.location).to_track_quat("-Z", "Y").to_euler(); cam.dof.use_dof = True; cam.dof.focus_distance = (tgt - co.location).length; cam.dof.aperture_fstop = .09
S.render.engine = "CYCLES"; S.cycles.samples = 160; S.cycles.use_denoising = True
try:
    pr = bpy.context.preferences.addons["cycles"].preferences; pr.compute_device_type = "METAL"; pr.get_devices(); [setattr(d, "use", True) for d in pr.devices]; S.cycles.device = "GPU"
except Exception as e: print("cpu", e)
S.render.resolution_x = S.render.resolution_y = size; S.view_settings.view_transform = "AgX"; S.view_settings.look = "AgX - Medium High Contrast"; S.view_settings.exposure = .5; S.render.filepath = out; S.render.image_settings.file_format = "PNG"; S.render.image_settings.color_mode = "RGB"; bpy.ops.render.render(write_still=True)
