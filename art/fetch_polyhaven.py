#!/usr/bin/env python3
"""Download the CC0 scanned models, textures and skies this game uses from polyhaven.com into .work/ph (not committed).
blender/import_scans.py then trims them and writes game-ready copies into the Unity project."""
import json, os, sys, urllib.request, concurrent.futures as cf
from pathlib import Path
D = Path(__file__).resolve().parent.parent / ".work/ph"
UA = {"User-Agent": "game-asset-fetcher/1.0"}
MODELS = """metal_office_desk drawer_cabinet potted_plant_01 potted_plant_02 potted_plant_04 pachira_aquatica_01 calathea_orbifolia_01 mid_century_lounge_chair sofa_03 marble_bust_01
horse_statue_01 horse_head island_tree_01 island_tree_02 tree_small_02 grass_medium_01 grass_medium_02 grass_bermuda_01 dandelion_01 celandine_01 periwinkle_plant shrub_01 shrub_03 rock_07 street_lamp_01
painted_wooden_bench lemon rubber_duck_toy wall_clock desk_lamp_arm_01 security_camera_01 korean_fire_extinguisher_01 cardboard_box_01 stationery_supplies vintage_stapler office_notepads
binder_notebook metal_trash_can fancy_picture_frame_01 modular_industrial_pipes_01 modular_airduct_rectangular_01 mounted_fluorescent_lights power_box_01 Chandelier_03 decorative_book_set_01 book_encyclopedia_set_01
wooden_bookshelf_worn rusted_spade_01 concrete_cat_statue WetFloorSign_01 gothic_statue projector_screen Camera_01 tea_set_01 ceramic_vase_01 fire_alarm wooden_crate_01 modern_coffee_table_01 wooden_bucket_01
modular_chainlink_fence planter_box_01 lateral_sea_marker bronze_whale_statue steel_frame_shelves_01 utility_box_01 flood_lights exterior_aircon_unit clipboard modern_ceiling_lamp_01 round_spectacles""".split()
TEX = """dirty_carpet beige_wall_001 painted_plaster_wall ceiling_interior ash_veneer black_walnut_veneer_01 herringbone_parquet wool_boucle rough_linen jogging_melange denim_fabric brown_leather concrete_floor_02
concrete_wall_004 concrete_panels marble_01 marble_tiles leafy_grass sparse_grass brown_mud_02 bark_brown_02 thatch_roof_angled floor_tiles_06 metal_plate granite_tile rock_tile_floor_02 blue_metal_plate anti_slip_concrete
velour_velvet cotton_jersey poly_wool_herringbone grey_tiles factory_wall rock_pitted_mossy""".split()
HDRI = ["farm_field_puresky", "citrus_orchard_road_puresky", "belfast_sunset_puresky", "clarens_night_02", "kloofendal_48d_partly_cloudy_puresky"]
get = lambda u: urllib.request.urlopen(urllib.request.Request(u, headers=UA), timeout=60).read()

def save(url, path):
    if not path.exists():
        path.parent.mkdir(parents=True, exist_ok=True); b = get(url); t = path.with_suffix(path.suffix + ".part"); t.write_bytes(b); t.rename(path)

def one(kind, n):
    try:
        f = json.loads(get(f"https://api.polyhaven.com/files/{n}")); out = D / kind / n
        if kind == "models":
            g = f["gltf"]["1k"]["gltf"]; save(g["url"], out / f"{n}.gltf")
            for p, i in g["include"].items():
                q = (out / p).resolve(); assert out.resolve() in q.parents; save(i["url"], q)
        elif kind == "tex":
            for m, s in (("Diffuse", "diff"), ("nor_gl", "nor"), ("arm", "arm")):
                if m in f: save(f[m]["1k"]["jpg"]["url"], out / f"{s}.jpg")
        else: save(f["hdri"]["2k"]["hdr"]["url"], out.with_suffix(".hdr"))
        return n, "ok"
    except Exception as e: return n, f"{type(e).__name__}: {e}"

jobs = [("models", n) for n in MODELS] + [("tex", n) for n in TEX] + [("hdri", n) for n in HDRI]
with cf.ThreadPoolExecutor(12) as ex:
    bad = [r for r in ex.map(lambda j: one(*j), jobs) if r[1] != "ok"]
print(len(jobs) - len(bad), "fetched; failed:", bad)
