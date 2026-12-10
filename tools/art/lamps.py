"""Hesap B (madde 7, bahce canliligi): on ip lambalarini ayri katman yapar.
  python3 lamps.py  -> out/fx_lamp.png (tek lamba isigi, r=24 referans), out/fx_leaf1.png, fx_leaf2.png
                       ve C# icin lamba listesi (COGarden.Lamps) ekrana yazar.
Arka planlar on ip OLMADAN uretilir:  python3 bg3.py nolamps
"""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from bg3 import make_bg

OUT = os.path.join(os.path.dirname(__file__), "out")
RREF = 24.0


def lamp_sprite():
    N = 384
    yy, xx = np.mgrid[0:N, 0:N].astype(np.float32)
    d2 = (xx - N / 2 + 0.5) ** 2 + (yy - N / 2 + 0.5) ** 2
    I = np.exp(-d2 / (2 * RREF ** 2)) + 0.25 * np.exp(-d2 / (2 * (3 * RREF) ** 2))
    a = np.clip(I * 0.70, 0, 1)
    edge = np.clip((N / 2 - np.sqrt(d2)) / 24, 0, 1)        # kenarda yumusak sifir
    a *= edge
    core = np.exp(-d2 / (2 * (RREF * 0.45) ** 2))
    rgb = np.stack([np.ones_like(a), 0.80 + 0.07 * core, 0.50 + 0.14 * core], -1)
    Image.fromarray((np.dstack([rgb, a]) * 255).astype(np.uint8), "RGBA").save(os.path.join(OUT, "fx_lamp.png"))


def leaf(name, base, vein, seed):
    S = 4; W, H = 96 * S, 64 * S
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pts = []
    for k in range(41):
        t = k / 40
        x = (8 + t * 80) * S
        w = math.sin(math.pi * t) ** 0.8 * 22 * S * (1 - 0.25 * t)
        pts.append((x, H / 2 - w))
    for k in range(40, -1, -1):
        t = k / 40
        x = (8 + t * 80) * S
        w = math.sin(math.pi * t) ** 0.8 * 20 * S * (1 - 0.25 * t)
        pts.append((x, H / 2 + w))
    d.polygon(pts, fill=base + (235,))
    d.line([(4 * S, H / 2 + 2 * S), (88 * S, H / 2)], fill=vein + (220,), width=int(2.2 * S))
    for k in range(5):
        x0 = (20 + k * 13) * S
        d.line([(x0, H / 2), (x0 + 10 * S, H / 2 - 14 * S)], fill=vein + (150,), width=int(1.4 * S))
        d.line([(x0, H / 2), (x0 + 10 * S, H / 2 + 13 * S)], fill=vein + (150,), width=int(1.4 * S))
    im = im.filter(ImageFilter.GaussianBlur(0.6 * S)).resize((W // S, H // S), Image.LANCZOS)
    im.save(os.path.join(OUT, name))


if __name__ == "__main__":
    lamp_sprite()
    leaf("fx_leaf1.png", (126, 150, 62), (88, 108, 40), 1)      # taze yesil
    leaf("fx_leaf2.png", (196, 150, 64), (150, 104, 40), 2)     # sararmis
    _, lamps = make_bg("oak", (1,))
    print("// x, y (piksel, 1080x1920 arka plan), r, parlaklik")
    for rope, x, y, r, b in lamps:
        if rope == 0:
            print("            new Vector4(%.1ff, %.1ff, %.2ff, %.2ff)," % (x, y, r, b))
