#!/usr/bin/env python3
"""Pack Poly Haven maps the way URP wants them: metallic in RGB, smoothness in alpha. Needs Pillow.
Also crops the skies. Reads .work/ph, writes game/Assets/Textures and game/Assets/Scans."""
import json, shutil, sys
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
from PIL import Image, ImageOps, ImageFilter, ImageEnhance
R = Path(__file__).resolve().parent.parent; T = R / "game/Assets/Textures"; T.mkdir(parents=True, exist_ok=True)
USED = """dirty_carpet painted_plaster_wall beige_wall_001 ceiling_interior ash_veneer black_walnut_veneer_01 herringbone_parquet wool_boucle denim_fabric brown_leather concrete_floor_02 concrete_wall_004 concrete_panels
marble_01 marble_tiles leafy_grass sparse_grass brown_mud_02 thatch_roof_angled granite_tile velour_velvet jogging_melange factory_wall anti_slip_concrete rough_linen
playground_sand red_brick long_white_tiles wood_floor metal_grate_rusty factory_brick castle_brick_07 polar_fleece rock_pitted_mossy""".split()

def pack(arm, out, size):
    _, g, b = Image.open(arm).convert("RGB").resize((size, size), Image.LANCZOS).split()
    Image.merge("RGBA", (b, b, b, ImageOps.invert(g))).save(out, optimize=True)

def tex(n):
    s = R / ".work/ph/tex" / n
    for k in ("diff", "nor"): shutil.copy(s / f"{k}.jpg", T / f"{n}_{k}.jpg")
    if (s / "arm.jpg").exists(): pack(s / "arm.jpg", T / f"{n}_ms.png", 512)

def scan(j):
    d = json.loads(j.read_text())
    for e in d.values():
        if "arm" in e and (j.parent / e["arm"]).exists():
            o = e["arm"].rsplit("_", 1)[0] + "_ms.png"; pack(j.parent / e["arm"], j.parent / o, 512); (j.parent / e["arm"]).unlink(); e["ms"] = o; del e["arm"]
    j.write_text(json.dumps(d, indent=1))

with ThreadPoolExecutor(10) as ex:
    list(ex.map(tex, USED)); list(ex.map(scan, (R / "game/Assets/Scans").glob("*/*.json")))
for h in ("farm_field_puresky", "clarens_night_02"): shutil.copy(R / ".work/ph/hdri" / f"{h}.hdr", T / f"{h}.hdr")
def city():
    """The view from the office windows. Two company names are softened away and it is a slightly nicer day."""
    im = Image.open(R / ".work/ph/hdri/canary_wharf.jpg").convert("RGB").resize((4096, 2048), Image.LANCZOS)
    for x, y, w, h in ((790, 505, 180, 70), (1740, 380, 60, 50)):
        m = Image.new("L", (w, h), 0); m.paste(255, (8, 8, w - 8, h - 8)); im.paste(im.crop((x, y, x + w, y + h)).filter(ImageFilter.GaussianBlur(9)), (x, y), m.filter(ImageFilter.GaussianBlur(5)))
    ImageEnhance.Color(im).enhance(1.12).save(T / "city.jpg", quality=90)
city()
print("ok")
