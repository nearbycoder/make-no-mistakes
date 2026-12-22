import bpy, glob, json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import sheet
R = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + "/../../game/Assets/Scans"); bpy.ops.wm.read_factory_settings(use_empty=True); made = {}
only = [a for a in sys.argv[sys.argv.index("--") + 2:]]
for f in sorted(glob.glob(R + "/*/*.fbx")):
    n = os.path.basename(f)[:-4]
    if only and n not in only: continue
    bpy.ops.import_scene.fbx(filepath=f); o = bpy.context.selected_objects[0]; o.rotation_mode = "XYZ"; info = json.load(open(f[:-4] + ".json"))
    o.data.transform(o.matrix_world); o.matrix_world.identity()
    for m in o.data.materials:
        e = info.get(m.name.split(".")[0], {}); m.use_nodes = True; t = m.node_tree; p = next(x for x in t.nodes if x.type == "BSDF_PRINCIPLED")
        if "diff" in e:
            x = t.nodes.new("ShaderNodeTexImage"); x.image = bpy.data.images.load(f"{os.path.dirname(f)}/{e['diff']}"); t.links.new(x.outputs[0], p.inputs["Base Color"]); e["cut"] and t.links.new(x.outputs[1], p.inputs["Alpha"])
        elif "color" in e: p.inputs["Base Color"].default_value = e["color"]
        p.inputs["Roughness"].default_value = .6
    made[n] = (o, 0)
sheet.render(made, sys.argv[sys.argv.index("--") + 1]); print("ORDER", list(made))
