"""Cay Ocagi 2.0 tabak: klasik kirmizi kenarli porselen cay tabagi, yaldiz cizgiler ve lale motifli altin
nokta dizisi, kenar egimi isigi, bardak oturma cukurunda temas golgesi. 600x180 (PPU 200, eskiyle ayni boyut)."""
import os, sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
OUT = sys.argv[1] if len(sys.argv) > 1 else "out"; os.makedirs(OUT, exist_ok=True)
R = 2; W, H = 300 * R, 90 * R; S = 3; w, h = W * S, H * S
yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
cx, cy = w / 2, h * 0.40; rx, ry = w * 0.46, h * 0.33
e = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
ang = np.arctan2((yy - cy) / ry, (xx - cx) / rx)
top = e <= 1
side = (np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy - h * 0.07) / ry) ** 2) <= 1) & ~top & (yy > cy)
lightv = 1 - (yy - (cy - ry)) / (2 * ry)                     # ust 1, alt 0
porc = np.array([0.985, 0.965, 0.935]); red = np.array([0.66, 0.07, 0.10]); redl = np.array([0.86, 0.20, 0.20])
gold = np.array([0.88, 0.68, 0.30]); goldl = np.array([1.0, 0.90, 0.62])
col = np.zeros((h, w, 3), np.float32); a = np.zeros((h, w), np.float32)
col[top] = porc
# porselen: kenara dogru yukselen egim -> ust kenar acik, alt kenar golge
plate = top & (e > 0.44) & (e <= 0.78)
col[plate] *= (0.93 + 0.10 * lightv[plate] - 0.06 * ((e[plate] - 0.44) / 0.34))[:, None]
# kirmizi kenar bandi (bombeli): ortada parlak
band = top & (e > 0.80)
tb = (e[band] - 0.80) / 0.20
bomb = np.exp(-((tb - 0.35) / 0.30) ** 2)
c = red * (0.80 + 0.30 * lightv[band])[:, None] + (redl - red) * (bomb * (0.35 + 0.5 * lightv[band]))[:, None]
col[band] = c
# yaldiz cizgiler
def ring(e0, wd, strength=1.0):
    g = top & (np.abs(e - e0) < wd)
    sh = (0.80 + 0.35 * lightv[g])
    col[g] = gold * sh[:, None] * strength + goldl * (1 - strength) * 0
ring(0.80, 0.016); ring(0.985, 0.010); ring(0.745, 0.008); ring(0.455, 0.010); ring(0.43, 0.005)
# lale motifi yerine altin nokta dizisi (kirmizi bant ortasinda)
N = 36
for k in range(N):
    t = k / N * 2 * math.pi
    px_, py_ = cx + math.cos(t) * rx * 0.895, cy + math.sin(t) * ry * 0.895
    d = np.sqrt(((xx - px_) / (rx * 0.016)) ** 2 + ((yy - py_) / (ry * 0.030)) ** 2)
    m = top & (d < 1)
    col[m] = gold * (0.85 + 0.3 * lightv[m])[:, None]
# ic cukur: hafif cukur golgesi + bardak temas golgesi (ortada koyu yumusak elips)
well = top & (e < 0.43)
col[well] *= (0.88 + 0.10 * (e[well] / 0.43))[:, None]
contact = np.exp(-(e / 0.30) ** 2 * 1.6) * 0.20
col[top] *= (1 - contact[top])[:, None]
a[top] = 1
# yan yuz: kirmizi, alta dogru koyu
col[side] = red * (0.55 - 0.15 * np.clip((yy[side] - cy) / ry, 0, 1))[:, None]
a[side] = 1
# parlamalar
spec = np.exp(-((e - 0.90) / 0.03) ** 2) * np.exp(-(((ang + 2.2) / 0.45) ** 2)) * 0.75
spec += np.exp(-((e - 0.62) / 0.05) ** 2) * np.exp(-(((ang + 2.0) / 0.35) ** 2)) * 0.30
col = col + spec[..., None] * top[..., None]
img = Image.fromarray((np.dstack([np.clip(col, 0, 1), a]) * 255).astype(np.uint8), "RGBA").resize((W, H), Image.LANCZOS)
sh = Image.new("RGBA", (W, H), (0, 0, 0, 0))
ImageDraw.Draw(sh).ellipse([W * 0.05, H * 0.30, W * 0.95, H * 0.95], fill=(20, 8, 2, 130))
sh = sh.filter(ImageFilter.GaussianBlur(7 * R)); sh.alpha_composite(img)
sh.save(os.path.join(OUT, "saucer.png")); print("saucer ->", OUT)
