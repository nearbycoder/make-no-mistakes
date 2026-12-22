"""Studio shots of a few scans with a clear background, for the posters and the website."""
import bpy, json, sys, os, math
from mathutils import Vector
R = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + "/../../game/Assets"); O = os.path.abspath(R + "/../../.work/cut"); os.makedirs(O, exist_ok=True)
for a in sys.argv[sys.argv.index("--") + 1:]:
    q = a.split(":"); n, yaw, d = q[0], q[1], q[2] if len(q) > 2 else q[0]
    bpy.ops.wm.read_factory_settings(use_empty=True); f = f"{R}/Scans/{d}/{n}.fbx"; bpy.ops.import_scene.fbx(filepath=f); o = bpy.context.selected_objects[0]; info = json.load(open(f"{R}/Scans/{d}/{d}.json"))
    for m in o.data.materials:
        e = info.get(m.name.split(".")[0], {}); m.use_nodes = True; t = m.node_tree; p = next(x for x in t.nodes if x.type == "BSDF_PRINCIPLED")
        for l in list(t.links): t.links.remove(l)
        out = next(x for x in t.nodes if x.type == "OUTPUT_MATERIAL"); t.links.new(p.outputs[0], out.inputs[0]); p.inputs["Roughness"].default_value = e.get("rough", .55); p.inputs["Alpha"].default_value = 1; p.inputs["Metallic"].default_value = 0
        def tex(k):
            x = t.nodes.new("ShaderNodeTexImage"); x.image = bpy.data.images.load(f"{R}/Scans/{d}/{e[k]}"); return x
        if "diff" in e: x = tex("diff"); t.links.new(x.outputs[0], p.inputs["Base Color"]); e["cut"] and t.links.new(x.outputs[1], p.inputs["Alpha"])
        if "nor" in e: x = tex("nor"); x.image.colorspace_settings.name = "Non-Color"; k = t.nodes.new("ShaderNodeNormalMap"); t.links.new(x.outputs[0], k.inputs[1]); t.links.new(k.outputs[0], p.inputs["Normal"])
        if "arm" in e: x = tex("arm"); x.image.colorspace_settings.name = "Non-Color"; k = t.nodes.new("ShaderNodeSeparateColor"); t.links.new(x.outputs[0], k.inputs[0]); t.links.new(k.outputs[1], p.inputs["Roughness"]); t.links.new(k.outputs[2], p.inputs["Metallic"])
    bpy.context.view_layer.update(); c = [o.matrix_world @ Vector(v) for v in o.bound_box]; mid = sum(c, Vector()) / 8; r = max((v - mid).length for v in c); s = bpy.context.scene
    cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); s.collection.objects.link(cam); s.camera = cam; cam.data.lens = 85; y = math.radians(float(yaw)); dr = Vector((math.sin(y), -math.cos(y), .22)).normalized(); cam.location = mid + dr * r * 5.2; cam.rotation_euler = (-dr).to_track_quat("-Z", "Y").to_euler(); cam.data.clip_start = r * .05
    for (x, yy, z), e, q in (((-1.2, -1, 1.4), 60, 1.4), ((1.6, -.4, .6), 22, 1), ((.6, 1.4, 1.5), 50, .8)):
        l = bpy.data.lights.new("l", "AREA"); l.energy = e * r * r * 4; l.size = r * q; lo = bpy.data.objects.new("l", l); lo.location = mid + Vector((x, yy, z)) * r * 2; lo.rotation_euler = (mid - lo.location).to_track_quat("-Z", "Y").to_euler(); s.collection.objects.link(lo)
    w = bpy.data.worlds.new("w"); s.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.25, .27, .3, 1)
    s.render.engine = "CYCLES"; s.cycles.samples = 32; s.cycles.use_denoising = True; s.cycles.device = "CPU"
    s.render.film_transparent = True; s.view_settings.view_transform = "AgX"; s.view_settings.look = "AgX - Medium High Contrast"; s.render.resolution_x = s.render.resolution_y = 900; s.render.filepath = f"{O}/{n}.png"; bpy.ops.render.render(write_still=True); print("CUT", n)
