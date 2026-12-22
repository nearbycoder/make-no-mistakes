"""Stitch the six pictures of each room (tour with -pano, viewpoints in script/panos.txt) into one image for the website:  pano.py <folder>"""
import sys, glob, os
from PIL import Image
D = sys.argv[1]; S = 1344; os.makedirs("site/rooms", exist_ok=True)
for r in [l.split(",")[0] for l in open("script/panos.txt") if l.strip()]:
    im = Image.new("RGB", (S * 3, S * 2))
    for i, k in enumerate("frblud"): im.paste(Image.open(glob.glob(f"{D}/*_{r}.{k}.jpg")[0]), (i % 3 * S, i // 3 * S))
    im.save(f"site/rooms/{r}.webp", quality=80, method=6); im.resize((S * 3 // 4, S * 2 // 4)).save(f"{D}/_{r}.png"); print(r, os.path.getsize(f"site/rooms/{r}.webp") // 1000, "KB")
