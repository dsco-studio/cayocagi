"""Koleksiyon onizlemeleri (thumb_g_*, thumb_s_*, thumb_d_*; 300x300, yuvarlak koseli): zemin = kahvehane
arka planindan bulanik kesit, ustunde yeni yapay zeka bardak/tabak/sus. python3 kucuk_resimler.py <Resources/Art>"""
import sys, os
import numpy as np
from PIL import Image, ImageFilter
D = sys.argv[1]; S = 300
def P(n): return os.path.join(D, n + ".png")
mask = Image.open(P("thumb_d_none")).split()[3]                  # eski yuvarlak kose maskesi
bg = Image.open(P("bg_garden")).convert("RGB")
bg = bg.crop((140, 700, 940, 1500)).resize((S, S), Image.LANCZOS).filter(ImageFilter.GaussianBlur(3))
bg = Image.fromarray((np.asarray(bg) * 0.82).astype(np.uint8)).convert("RGBA")
def tile(): t = bg.copy(); t.putalpha(mask); return t
def cup(glass_var, saucer):
    t = tile()
    s = Image.open(P(saucer)).convert("RGBA").resize((250, 75), Image.LANCZOS)
    g = Image.open(P("win_cup" + glass_var)).convert("RGBA"); g = g.crop(g.getbbox())
    gh = 225; g = g.resize((int(g.width * gh / g.height), gh), Image.LANCZOS)
    t.alpha_composite(s, (25, 208)); t.alpha_composite(g, ((S - g.width) // 2, 18))
    return t
for var, n in (("", "classic"), ("_gold", "gold"), ("_etched", "etched"), ("_frost", "frost")):
    cup(var, "saucer").save(P("thumb_g_" + n))
for sc, n in (("saucer", "red"), ("saucer_navy", "navy"), ("saucer_iznik", "iznik"), ("saucer_silver", "silver")):
    cup("", sc).save(P("thumb_s_" + n))
for n in ("samovar", "teapot", "sugarbowl"):
    t = tile(); d = Image.open(P("decor_" + n)).convert("RGBA"); d = d.crop(d.getbbox())
    r = min(230 / d.width, 230 / d.height); d = d.resize((int(d.width * r), int(d.height * r)), Image.LANCZOS)
    t.alpha_composite(d, ((S - d.width) // 2, S - d.height - 30)); t.save(P("thumb_d_" + n))
tile().save(P("thumb_d_none"))
print("onizlemeler tamam")
