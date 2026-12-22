"""Contact sheet of the props, each scaled to fit its cell."""
import bpy, math
from mathutils import Vector
def render(made, path, cols=9, res=(1800, 0)):
    s = bpy.context.scene; n = len(made); rows = math.ceil(n / cols)
    for i, (k, (o, t)) in enumerate(made.items()):
        c = [Vector(v) for v in o.bound_box]; lo = Vector([min(v[a] for v in c) for a in range(3)]); hi = Vector([max(v[a] for v in c) for a in range(3)])
        q = 1.55 / max((hi - lo).length * .72, .001); o.scale = (q,) * 3; m = (lo + hi) / 2 * q; o.rotation_euler.z = math.radians(28)
        from mathutils import Matrix
        o.location = Vector(((i % cols) * 2, 0, -(i // cols) * 2)) - Matrix.Rotation(math.radians(28), 3, "Z") @ m
    cam = bpy.data.cameras.new("c"); co = bpy.data.objects.new("c", cam); s.collection.objects.link(co); s.camera = co; cam.type = "ORTHO"; cam.clip_end = 500
    e = math.radians(16); ctr = Vector((cols - 1, 0, -(rows - 1))); co.location = ctr + Vector((0, -40 * math.cos(e), 40 * math.sin(e))); co.rotation_euler = (math.pi / 2 - e, 0, 0)
    w, h = 2 * cols, 2 * rows; s.render.resolution_x = res[0]; s.render.resolution_y = int(res[0] * h / w); cam.ortho_scale = max(w, h)
    for rot, en in (((50, 0, 30), 3.2), ((60, 0, -60), 1.0)):
        l = bpy.data.lights.new("l", "SUN"); l.energy = en; l.angle = .2; lo = bpy.data.objects.new("l", l); lo.rotation_euler = [math.radians(a) for a in rot]; s.collection.objects.link(lo)
    w = bpy.data.worlds.new("w"); s.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.55, .6, .65, 1)
    s.render.engine = "BLENDER_EEVEE"; s.view_settings.view_transform = "Standard"; s.render.filepath = path; bpy.ops.render.render(write_still=True)
