"""Tiny hard-surface modelling library on top of bmesh. Parts pile up until export() joins them into one FBX.
Blender's -Y is the front of every prop, which becomes +Z in Unity. Units are metres."""
import bpy, bmesh, math, os
from mathutils import Vector, Matrix, Euler

OUT = os.path.abspath(os.path.join(os.path.dirname(__file__), "../../game/Assets/Models"))
_parts, MADE = [], {}
TAU = math.tau
# preview colours only; Unity owns the real materials
COL = dict(wall="d9cfb8", trim="8c8577", wood="b98350", wood_dark="5b3520", metal="aab0b5", metal_dark="3a3f46", white="ece8df",
           black="1d1f23", beige="cdbf9f", fabric="3f6f78", fabric2="d9793a", leather="4a2a1e", screen="9fe0d0", art="c9a86a", paper="f5f1e6",
           leaf="4f7f3c", soil="3b2a1d", ceramic="e4572e", brass="c79a45", red="c8382b", green="3f9a5b", yellow="e8b93a", led="6fd0ff",
           led2="ffb15c", stone="8d8f90", skin="e2ab84", hair="3b2a20", hoodie="46505f", denim="3c5478", hay="d8b25a", cake="c98a3d", icing="fdf8ec",
           lemon="f2cf3b", gold="e0ad3c", rubber="26282b", light="fff6df", bark="6b4a34", cloth="b9b2a5", glass="a9c8cf", grass="6d9b45", carpet="55707a", cloud="ffffff",
           felt="8b9384", felt_black="1b1c1e", felt_navy="33435a", felt_sage="7f9079", felt_ochre="b98a3c", felt_rust="a4553a", felt_grey="6f7376", boucle="cfc7b8", linen="d8d2c4", rug="5f6b5c",
           enamel_sage="7f9079", enamel_ochre="b98a3c", enamel_white="ece8df", lamp="ffd9a8", light_dim="ffe6c4", led_red="ff2a18", frost="dfe6e6", marble="d9d4ca")


def mat(n):
    m = bpy.data.materials.get(n)
    if not m:
        m = bpy.data.materials.new(n)
        h = COL.get(n, "ff00ff")
        c = [(int(h[i:i + 2], 16) / 255) ** 2.2 for i in (0, 2, 4)] + [1]
        m.diffuse_color = c
        m.use_nodes = True
        b = next(x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED")
        b.inputs["Base Color"].default_value = c
        b.inputs["Roughness"].default_value = .35 if n in ("metal", "brass", "gold", "black", "leather", "ceramic") else .7
        b.inputs["Metallic"].default_value = 1 if n in ("metal", "brass", "gold", "metal_dark") else 0
        if n in ("screen", "light", "led", "led2"):
            b.inputs["Emission Color"].default_value = c
            b.inputs["Emission Strength"].default_value = 1.5
    return m


def _add(bm, m, loc=(0, 0, 0), rot=(0, 0, 0), uv=True, smooth=True):
    bmesh.ops.transform(bm, matrix=Matrix.Translation(loc) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4(), verts=bm.verts)
    bm.normal_update()
    if uv:  # box projection in metres, so tiling textures keep their size on everything
        L = bm.loops.layers.uv.verify()
        for f in bm.faces:
            n = [abs(c) for c in f.normal]
            a, b = ((1, 2), (0, 2), (0, 1))[n.index(max(n))]
            for l in f.loops:
                l[L].uv = (l.vert.co[a], l.vert.co[b])
    me = bpy.data.meshes.new("p")
    bm.to_mesh(me); bm.free()
    me.materials.append(mat(m))
    me.shade_smooth() if smooth else me.shade_flat()
    if smooth: me.set_sharp_from_angle(angle=math.radians(38))
    o = bpy.data.objects.new("p", me)
    bpy.context.collection.objects.link(o)
    _parts.append(o)
    return o


def box(size, loc, m, bevel=.008, seg=2, rot=(0, 0, 0), base=False):
    """base=True: loc is the centre of the bottom face."""
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1)
    bmesh.ops.scale(bm, vec=size, verts=bm.verts)
    b = min(bevel, min(size) * .49)
    if b > 0:
        bmesh.ops.bevel(bm, geom=bm.edges[:], offset=b, segments=seg, profile=.5, affect="EDGES", clamp_overlap=True)
    if base: loc = (loc[0], loc[1], loc[2] + size[2] / 2)
    return _add(bm, m, loc, rot)


def cyl(r, h, loc, m, r2=None, seg=24, bevel=.004, rot=(0, 0, 0), base=False):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r if r2 is None else r2, depth=h)
    if bevel:
        e = [e for e in bm.edges if e.is_manifold and any(len(f.verts) > 4 for f in e.link_faces)]
        bmesh.ops.bevel(bm, geom=e, offset=bevel, segments=2, profile=.5, affect="EDGES", clamp_overlap=True)
    if base: loc = (loc[0], loc[1], loc[2] + h / 2)
    return _add(bm, m, loc, rot)


def ball(r, loc, m, scale=(1, 1, 1), seg=20, rot=(0, 0, 0), noise=0, seed=0):
    bm = bmesh.new()
    if noise:
        from mathutils import noise as N
        bmesh.ops.create_icosphere(bm, subdivisions=3, radius=r)
        for v in bm.verts:
            v.co += v.co.normalized() * N.noise(v.co * (1.7 / r) + Vector((seed * 7.3, seed, 0))) * noise
    else:
        bmesh.ops.create_uvsphere(bm, u_segments=seg, v_segments=seg // 2 + 2, radius=r)
    bmesh.ops.scale(bm, vec=scale, verts=bm.verts)
    return _add(bm, m, loc, rot)


def lathe(profile, m, loc=(0, 0, 0), seg=28, rot=(0, 0, 0), scale=(1, 1, 1)):
    """profile: [(radius, z)...] spun round Z."""
    bm = bmesh.new()
    rings = [[bm.verts.new((r * math.cos(TAU * i / seg) * scale[0], r * math.sin(TAU * i / seg) * scale[1], z * scale[2])) for i in range(seg)] for r, z in profile]
    for a, b in zip(rings, rings[1:]):
        for i in range(seg):
            bm.faces.new((a[i], a[(i + 1) % seg], b[(i + 1) % seg], b[i]))
    for ring, flip in ((rings[0], True), (rings[-1], False)):
        bm.faces.new(ring[::-1] if flip else ring)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return _add(bm, m, loc, rot)


def tube(pts, r, m, loc=(0, 0, 0), rot=(0, 0, 0), seg=10, smooth=6, radii=None, closed=False):
    """A round tube through points (Catmull-Rom smoothed); radii gives a thickness per point."""
    P = [Vector(p) for p in pts]
    R = radii or [r] * len(P)
    pts2, rad2 = [], []
    n = len(P)
    if smooth and n > 2:
        for i in range(n if closed else n - 1):
            g = (lambda k: P[k % n]) if closed else (lambda k: P[max(0, min(n - 1, k))])
            p0, p1, p2, p3 = g(i - 1), g(i), g(i + 1), g(i + 2)
            for s in range(smooth):
                t = s / smooth
                pts2.append(.5 * ((2 * p1) + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3))
                rad2.append(R[i] + (R[(i + 1) % n] - R[i]) * t)
        if not closed: pts2.append(P[-1]); rad2.append(R[-1])
    else: pts2, rad2 = P, R
    bm = bmesh.new()
    rings, N = [], len(pts2)
    up = Vector((0, 0, 1))
    side = None
    for i, p in enumerate(pts2):
        d = (pts2[(i + 1) % N] - pts2[i - 1]) if closed or 0 < i < N - 1 else (pts2[1] - pts2[0] if i == 0 else pts2[-1] - pts2[-2])
        d.normalize()
        side = d.cross(up if abs(d.z) < .95 else Vector((1, 0, 0))).normalized() if side is None else (side - d * side.dot(d)).normalized()
        u = side.cross(d)
        rings.append([bm.verts.new(p + (side * math.cos(TAU * k / seg) + u * math.sin(TAU * k / seg)) * rad2[i]) for k in range(seg)])
    for i in range(N if closed else N - 1):
        a, b = rings[i], rings[(i + 1) % N]
        for k in range(seg):
            bm.faces.new((a[k], a[(k + 1) % seg], b[(k + 1) % seg], b[k]))
    if not closed:
        bm.faces.new(rings[0][::-1]); bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return _add(bm, m, loc, rot)


def panel(w, h, loc, m="screen", rot=(0, 0, 0), curve=0):
    """A flat picture facing -Y with clean 0..1 UVs (screens, posters)."""
    bm = bmesh.new()
    L = bm.loops.layers.uv.verify()
    n = 8 if curve else 1
    for i in range(n):
        a, b = i / n, (i + 1) / n
        f = bm.faces.new([bm.verts.new(((u - .5) * w, curve * (1 - (2 * u - 1) ** 2), (v - .5) * h)) for u, v in ((a, 0), (b, 0), (b, 1), (a, 1))])
        for l, uv in zip(f.loops, ((a, 0), (b, 0), (b, 1), (a, 1))): l[L].uv = uv
    return _add(bm, m, loc, rot, uv=False)


def prism(outline, depth, m, loc=(0, 0, 0), rot=(0, 0, 0), bevel=.004, seg=2):
    """Extrude an XZ outline along Y, centred on y=0."""
    bm = bmesh.new()
    f = bm.faces.new([bm.verts.new((x, -depth / 2, z)) for x, z in outline])
    r = bmesh.ops.extrude_face_region(bm, geom=[f])
    bmesh.ops.translate(bm, vec=(0, depth, 0), verts=[v for v in r["geom"] if isinstance(v, bmesh.types.BMVert)])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if bevel: bmesh.ops.bevel(bm, geom=[e for e in bm.edges if any(len(x.verts) > 4 or len(outline) < 5 for x in e.link_faces)], offset=bevel, segments=seg, profile=.5, affect="EDGES", clamp_overlap=True)
    return _add(bm, m, loc, rot)


def text(s, size, depth, m, loc=(0, 0, 0), rot=(90, 0, 0), font=None):
    c = bpy.data.curves.new("t", "FONT")
    c.body, c.size, c.extrude, c.align_x, c.align_y, c.resolution_u = s, size, depth, "CENTER", "CENTER", 3
    if font: c.font = bpy.data.fonts.load(font, check_existing=True)
    o = bpy.data.objects.new("t", c)
    bpy.context.collection.objects.link(o)
    me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(o)
    bm = bmesh.new(); bm.from_mesh(me)
    return _add(bm, m, loc, rot)


def rounded(w, h, r, n=6):
    """Outline of a rounded rectangle, for prism()."""
    p = []
    for cx, cz, a in ((w / 2 - r, h / 2 - r, 0), (-w / 2 + r, h / 2 - r, 90), (-w / 2 + r, -h / 2 + r, 180), (w / 2 - r, -h / 2 + r, 270)):
        p += [(cx + r * math.cos(math.radians(a + 90 * i / n)), cz + r * math.sin(math.radians(a + 90 * i / n))) for i in range(n + 1)]
    return p


def export(name, decimate=None):
    global _parts
    # one mesh, one submesh per material
    bpy.ops.object.select_all(action="DESELECT")
    for o in _parts: o.select_set(True)
    bpy.context.view_layer.objects.active = _parts[0]
    if len(_parts) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active
    o.name = o.data.name = name
    if decimate:
        md = o.modifiers.new("d", "DECIMATE"); md.ratio = decimate
        bpy.ops.object.modifier_apply(modifier="d")
    os.makedirs(OUT, exist_ok=True)
    bpy.ops.export_scene.fbx(filepath=f"{OUT}/{name}.fbx", use_selection=True, axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                             mesh_smooth_type="OFF", add_leaf_bones=False, bake_anim=False, object_types={"MESH"}, use_mesh_modifiers=True)
    o.data.calc_loop_triangles()
    MADE[name] = (o, len(o.data.loop_triangles))
    _parts = []
    return o


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
