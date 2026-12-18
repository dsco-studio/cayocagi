"""Cay Ocagi 2.0 bardak: ayni profil (art2.radius_at -> COGlass.Prof tablosu degismez), Unity dogrusal renk
uzayinda sutlu gorunmeyecek sekilde: govde ici neredeyse saydam, net kontur (koyu dis + parlak ic cizgi),
keskin parlama seritleri, yaldizli agiz, kalin cam taban. Cikti: glass.png 440x880 (PPU 200), glass_mask ayni.
python3 bardak3.py [cikti_klasoru]"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "art"))
import art2 as A

OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "out")
os.makedirs(OUT, exist_ok=True)
R = A.R; GW, GH = A.GW, A.GH

def smooth(e0, e1, x):
    x = np.clip((x - e0) / (e1 - e0), 0, 1); return x * x * (3 - 2 * x)

def make_glass():
    S = 3
    H, W = GH * S, GW * S
    top, bot = A.TOP * S, A.BOT * S
    half, inset, base = A.HALF * S, A.INSET * S, A.BASE * S
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    cx = W / 2
    ts = np.clip((bot - yy[:, 0]) / (bot - top), 0, 1)
    r = (np.array([A.radius_at(t) for t in ts], np.float32) * half)[:, None]
    dx = np.abs(xx - cx); nx = (xx - cx) / np.maximum(r, 1)
    rows = (yy >= top) & (yy <= bot)
    ed = r - dx                                  # kenara uzaklik (ice dogru +)
    cover = np.clip(ed / (0.9 * S) + 0.5, 0, 1) * rows
    vfade = smooth(top - 1 * S, top + 3 * S, yy) * (1 - smooth(bot - 1 * S, bot + 3 * S, yy))
    px = R * S                                   # 1 v1-pikseli

    # katmanlar: (renk, alfa) ust uste "over" ile
    col = np.zeros((H, W, 3), np.float32); al = np.zeros((H, W), np.float32)
    def over(c, a):
        nonlocal col, al
        a = np.clip(a, 0, 1)
        na = a + al * (1 - a)
        col = (np.asarray(c, np.float32) * a[..., None] + col * (al * (1 - a))[..., None]) / np.maximum(na, 1e-6)[..., None]
        al = na
    wall = np.exp(-((ed - inset * 0.5) / (inset * 0.55)) ** 2)            # cam et bolgesi
    over((0.20, 0.13, 0.08), 0.20 * wall)                                    # cam etinde hafif koyu (kirilma)
    over((0.10, 0.06, 0.03), 0.55 * np.exp(-((ed - 0.6 * px) / (0.9 * px)) ** 2))   # dis kontur: koyu ince
    over((1, 1, 1), 0.85 * np.exp(-((ed - 2.0 * px) / (0.9 * px)) ** 2))   # parlak dis cizgi
    over((1, 1, 1), 0.30 * np.exp(-((ed - inset) / (1.0 * px)) ** 2))      # ic yuzey cizgisi
    hv = smooth(top + 26 * px, top + 70 * px, yy) * (1 - smooth(bot - 95 * px, bot - 45 * px, yy))
    over((1, 1, 1), hv * (0.80 * np.exp(-((nx + 0.62) / 0.055) ** 2)))     # ana parlama (keskin)
    over((1, 1, 1), hv * (0.13 * np.exp(-((nx + 0.50) / 0.20) ** 2)))      # yumusak hale
    over((1, 1, 1), hv * (0.55 * np.exp(-((nx - 0.74) / 0.030) ** 2)))     # sag ince parlama
    over((1, 0.93, 0.80), hv * (0.10 * np.exp(-((nx - 0.45) / 0.16) ** 2)))  # sicak yansima
    # kalin taban
    zb = smooth(bot - base - 2 * S, bot - base + 2 * S, yy) * rows
    over((0.92, 0.96, 1.0), 0.20 * zb * (0.6 + 0.4 * np.clip((yy - (bot - base)) / base, 0, 1)))
    over((1, 1, 1), zb * 0.55 * np.exp(-((nx + 0.45) / 0.10) ** 2))
    al = al * cover * vfade
    img = Image.fromarray((np.dstack([np.clip(col, 0, 1), al]) * 255).astype(np.uint8), "RGBA")

    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(ov)
    rr = A.radius_at(1.0) * half; ey = 9 * px
    # yaldizli agiz: arka yay ince, on yay kalin altin + ustte parlak cizgi
    gold, goldd, goldl = (205, 160, 70, 255), (150, 105, 35, 255), (255, 232, 160, 255)
    d.arc([cx - rr, top - ey, cx + rr, top + ey], 180, 360, fill=(190, 150, 70, 170), width=int(2.2 * px))
    for k, c in ((4.6, goldd), (3.6, gold)):
        d.arc([cx - rr, top - ey + (k - 3.6) * px, cx + rr, top + ey + (k - 3.6) * px], 0, 180, fill=c, width=int(k * px))
    d.arc([cx - rr, top - ey - 0.8 * px, cx + rr, top + ey - 0.8 * px], 20, 160, fill=goldl, width=int(1.0 * px))
    # taban elipsleri
    rb = A.radius_at(0.0) * half
    d.ellipse([cx - rb, bot - 7 * px, cx + rb, bot + 7 * px], outline=(255, 255, 255, 200), width=int(1.6 * px))
    rb2 = A.radius_at(A.BASE / (A.BOT - A.TOP)) * half - inset
    d.ellipse([cx - rb2, bot - base - 5 * px, cx + rb2, bot - base + 5 * px], outline=(255, 255, 255, 120), width=int(1.2 * px))
    ov = ov.filter(ImageFilter.GaussianBlur(0.6 * S))
    img = Image.alpha_composite(img, ov)
    # yaldiz bandini agiz kenarinin hemen altina da surdur (ince belli bardaklarin agiz yaldizi)
    band = Image.new("RGBA", (W, H), (0, 0, 0, 0)); bd = ImageDraw.Draw(band)
    BH = int(9 * px)
    for i in range(BH):
        y = top + 1 * px + i
        t = (bot - y) / (bot - top); rx = A.radius_at(t) * half - 1.0 * px
        u = i / BH
        sh = 0.62 + 0.55 * np.exp(-((u - 0.35) / 0.18) ** 2) - 0.25 * (u > 0.86)
        c = tuple(int(min(255, v * sh)) for v in gold[:3]) + (245,)
        bd.arc([cx - rx, y - ey, cx + rx, y + ey], 0, 180, fill=c, width=2)
    band = band.filter(ImageFilter.GaussianBlur(0.5 * S))
    img = Image.alpha_composite(band, img)
    img = img.resize((GW, GH), Image.LANCZOS)
    img.save(os.path.join(OUT, "glass.png"))
    return img

if __name__ == "__main__":
    make_glass(); print("glass.png ->", OUT)
