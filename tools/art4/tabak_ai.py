"""Yapay zeka tabak sayfasini (seffaf, 4 tabak) eski tabak tuvaline (600x180, PPU 200) oturtur:
ust yuzey elipsi eskisiyle ayni yerde (merkez y=0.40h, genislik 0.92w). Altina yumusak golge eklenir.
python3 tabak_ai.py <tabaklar.png> <cikti>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from scipy import ndimage
src, out = sys.argv[1], sys.argv[2]; os.makedirs(out, exist_ok=True)
im = Image.open(src).convert("RGBA"); a = np.asarray(im)[..., 3]
lab, n = ndimage.label(a > 20)
objs = sorted([s for s in ndimage.find_objects(lab) if (s[1].stop - s[1].start) > 300], key=lambda s: s[1].start)
NAMES = ["saucer", "saucer_iznik", "saucer_navy", "saucer_silver"]
W, H = 600, 180
for sl, name in zip(objs, NAMES):
    crop = im.crop((sl[1].start, sl[0].start, sl[1].stop, sl[0].stop))
    cw, ch = crop.size
    tw = int(W * 0.94)
    th = min(int(ch * tw / cw), int(H * 0.86))       # cok yuksekse hafif bas (daha alcak bakis)
    crop = crop.resize((tw, th), Image.LANCZOS)
    can = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    sh = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    y0 = int(H * 0.40 - th * 0.42)
    ImageDraw.Draw(sh).ellipse([W * 0.06, y0 + th * 0.30, W * 0.94, min(H - 2, y0 + th * 1.05)], fill=(20, 8, 2, 120))
    sh = sh.filter(ImageFilter.GaussianBlur(12))
    can.alpha_composite(sh); can.alpha_composite(crop, ((W - tw) // 2, max(0, y0)))
    can.save(os.path.join(out, name + ".png"))
    print(name, (cw, ch), "->", (tw, th), "y0", y0)
