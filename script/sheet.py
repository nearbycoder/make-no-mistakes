"""Contact sheet: python3 script/sheet.py out.jpg cols width files..."""
import sys, os
from PIL import Image, ImageDraw
out, cols, w, fs = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), sys.argv[4:]
ims = [Image.open(f).convert("RGB") for f in fs]; h = max(i.height * w // i.width for i in ims)
S = Image.new("RGB", (cols * w, -(-len(ims) // cols) * h))
for k, (f, i) in enumerate(zip(fs, ims)):
    i = i.resize((w, i.height * w // i.width)); ImageDraw.Draw(i).text((6, 4), os.path.basename(f)[:-4], fill=(255, 90, 40)); S.paste(i, (k % cols * w, k // cols * h))
S.save(out, quality=88)
