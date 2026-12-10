"""Hesap B (v1.1, B4): ana sayfa cayi ve kazanma rozeti katmanli. Bardak ve tabak oyunda secili koleksiyon
gorsellerinden (glass_*.png / saucer_*.png) cizilir; burada yalnizca sivi (ve rozet buhari) uretilir.
  python3 hero_layers.py -> out/hero_liquid.png, out/win_liquid.png, out/win_steam.png
ve C# (COHeroCup) icin dikdortgen oranlarini yazar (x0, y0, x1, y1; sol-ust 0..1)."""
import math, numpy as np
from PIL import Image, ImageDraw, ImageFilter
from art2 import radius_at, GW, GH, TOP, BOT, BASE, HALF, INSET
from preview2 import shade
OUT = "out"
W = 2048


def liquid():
    liq = np.zeros((GH, GW, 4), np.float32); cx = GW / 2; xs = np.arange(GW, dtype=np.float32)
    top_y = BOT - 0.86 * (BOT - TOP); bot_y = BOT - BASE
    for py in range(int(top_y), int(bot_y)):
        t = (BOT - py) / (BOT - TOP); rr = radius_at(t) * HALF - INSET
        nx = (xs - cx) / rr; m = np.clip(rr - np.abs(xs - cx) + .5, 0, 1)
        k = (py - top_y) / (bot_y - top_y)
        c = np.array([232, 92, 40]) * (1 - k) + np.array([150, 26, 14]) * k
        liq[py, :, :3] = (c / 255)[None, :] * shade(nx)[:, None] * 1.05; liq[py, :, 3] = m
    L = Image.fromarray((np.clip(liq, 0, 1) * 255).astype(np.uint8), "RGBA")
    d = ImageDraw.Draw(L); t = (BOT - top_y) / (BOT - TOP); rr = radius_at(t) * HALF - INSET
    d.ellipse([cx - rr, top_y - 11, cx + rr, top_y + 11], fill=(246, 150, 90, 255))
    return L


glass = Image.open(f"{OUT}/glass.png"); sau = Image.open(f"{OUT}/saucer.png")
sc = W * 0.62 / GH
gw, gh = int(GW * sc), int(GH * sc)
gx, gy = (W - gw) // 2, int(W * 0.83) - gh
sw, sh = int(W * 0.86), int(W * 0.86 * sau.height / sau.width)
sx, sy = (W - sw) // 2, int(W * 0.83) - int(sh * 0.48)
L = liquid().resize((gw, gh), Image.LANCZOS)

# ---- ana sayfa: kompozitin sinir kutusuna gore kirp
full = Image.new("RGBA", (W, W), (0, 0, 0, 0))
full.alpha_composite(sau.resize((sw, sh), Image.LANCZOS), (sx, sy))
full.alpha_composite(L, (gx, gy))
full.alpha_composite(glass.resize((gw, gh), Image.LANCZOS), (gx, gy))
bx0, by0, bx1, by1 = full.getbbox()
bw, bh = bx1 - bx0, by1 - by0
liqonly = Image.new("RGBA", (W, W), (0, 0, 0, 0)); liqonly.alpha_composite(L, (gx, gy))
liqonly.crop((bx0, by0, bx1, by1)).resize((bw // 2, bh // 2), Image.LANCZOS).save(f"{OUT}/hero_liquid.png")
def fr(x, y, w, h, ox, oy, BW, BH):
    return ((x - ox) / BW, (y - oy) / BH, (x + w - ox) / BW, (y + h - oy) / BH)
print("hero boyut", bw // 2, bh // 2)
print("hero bardak", ["%.4f" % v for v in fr(gx, gy, gw, gh, bx0, by0, bw, bh)])
print("hero tabak ", ["%.4f" % v for v in fr(sx, sy, sw, sh, bx0, by0, bw, bh)])

# ---- kazanma rozeti: tum tuval (512)
liqonly.resize((512, 512), Image.LANCZOS).save(f"{OUT}/win_liquid.png")
st = Image.new("RGBA", (W, W), (0, 0, 0, 0)); ds = ImageDraw.Draw(st)
for k, off in enumerate((-0.07, 0.03, 0.11)):
    pts = []
    for j in range(60):
        u = j / 59; y = gy - W * 0.02 - u * W * 0.16
        x = W * 0.5 + off * W + math.sin(u * math.pi * 2.2 + k) * W * 0.025
        pts.append((x, y))
    ds.line(pts, fill=(255, 255, 255, int(150 - 30 * k)), width=int(W * 0.018), joint="curve")
st = st.filter(ImageFilter.GaussianBlur(W * 0.008))
a = np.array(st); fade = np.clip((np.arange(W) - (gy - W * 0.19)) / (W * 0.12), 0, 1)[:, None]; a[..., 3] = (a[..., 3] * fade).astype(np.uint8)
Image.fromarray(a).resize((512, 512), Image.LANCZOS).save(f"{OUT}/win_steam.png")
print("win bardak", ["%.4f" % v for v in fr(gx, gy, gw, gh, 0, 0, W, W)])
print("win tabak ", ["%.4f" % v for v in fr(sx, sy, sw, sh, 0, 0, W, W)])

# ---- v1.1 duzeltme: Unity'de (dogrusal renk uzayi) yari saydam cam, sivinin ustunde fazla parlak gorunuyordu.
# Bu yuzden sivi + bardak her bardak cesidi icin onceden birlestirilir; tabak ayri katman kalir.
for gname in ("glass", "glass_gold", "glass_etched", "glass_frost"):
    g = Image.open(f"{OUT}/{gname}.png").resize((gw, gh), Image.LANCZOS)
    cup = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    cup.alpha_composite(L, (gx, gy)); cup.alpha_composite(g, (gx, gy))
    suffix = gname.replace("glass", "") or ""
    cup.crop((bx0, by0, bx1, by1)).resize((bw // 2, bh // 2), Image.LANCZOS).save(f"{OUT}/hero_cup{suffix}.png")
    w2 = cup.copy(); w2.alpha_composite(Image.fromarray(a))
    w2.resize((512, 512), Image.LANCZOS).save(f"{OUT}/win_cup{suffix}.png")
print("hero_cup*, win_cup* yazildi")
