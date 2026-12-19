"""Harita dugumlerini ortalar: dairenin merkezi tuvalin tam ortasi, tuval kenari = 1.3 x cap, 312 px."""
import sys, numpy as np
from PIL import Image
for n in ["cream", "green", "gold", "red", "vhard", "locked"]:
    p = f"{sys.argv[1]}/node_{n}.png"
    im = Image.open(p).convert("RGBA"); a = np.asarray(im)[..., 3] > 128
    w = a.sum(1); r = int(np.argmax(w)); xs = np.where(a[r])[0]
    D = xs.max() - xs.min() + 1; cx = (xs.min() + xs.max()) / 2; cy = r
    side = int(round(D * 1.3))
    c = Image.new("RGBA", (side, side), (0, 0, 0, 0))
    c.paste(im, (int(round(side / 2 - cx)), int(round(side / 2 - cy))), im)
    c.resize((312, 312), Image.LANCZOS).save(p)
    print(n, D, cx, cy, side)
