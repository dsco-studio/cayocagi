"""Hesap B: bg2.py'nin parametreli hali. Ayni bahce (ayni rastgele sayi sirasi), farkli masa yuzeyleri.
  python3 bg3.py            -> out/bg_garden.png (bal rengi mese, bg2 ile birebir), bg_walnut.png, bg_mosaic.png, bg_kilim.png
make_bg(style, ropes) : ropes = cizilecek ip lamba siralari (0 = on/ust ip, 1 = arka ip).
Masa on kenari her zaman H*0.36'da (COBoard.FitCamera buna gore).
"""
import math, sys
import numpy as np
from PIL import Image

W, H = 1080, 1920
TT = int(H * 0.36)

# ip lambalarin konumu (bahce canliligi katmani da ayni formulu kullanir: lamps.py)
ROPES = ((150, 70), (300, 55))


def garden(rng, yy, xx, ropes=(0, 1)):
    img = np.zeros((H, W, 3), np.float32)
    y = yy / H
    top = np.array([14, 40, 38]); mid = np.array([34, 78, 66])
    img[:] = top + (mid - top) * np.clip(y / 0.36, 0, 1)[..., None] ** 1.3
    leaf = np.zeros((H // 8, W // 8), np.float32)
    for k in range(70):
        cx, cy = rng.uniform(0, W / 8), rng.uniform(0, TT / 8)
        r = rng.uniform(4, 14)
        leaf += rng.uniform(0.3, 1) * np.exp(-(((np.arange(W // 8)[None, :] - cx) ** 2 + (np.arange(H // 8)[:, None] - cy) ** 2) / (2 * r * r)))
    leaf = np.array(Image.fromarray(leaf).resize((W, H), Image.BICUBIC))
    img *= (1 - 0.22 * np.clip(leaf, 0, 1))[..., None]
    glow = np.zeros((H, W), np.float32)
    lamps = []
    for rope, (y0, amp) in enumerate(ROPES):
        for k in range(14):
            x = (k + 0.5) / 14 * W + rng.uniform(-20, 20)
            yv = y0 + amp * math.sin(x / W * math.pi) + rng.uniform(-8, 8)
            r = rng.uniform(16, 30) * (1.0 if rope == 0 else 0.8)
            b = rng.uniform(0.6, 1.0)
            lamps.append((rope, x, yv, r, b))
            if rope in ropes:
                glow += b * np.exp(-(((xx - x) ** 2 + (yy - yv) ** 2) / (2 * r * r)))
                glow += 0.25 * np.exp(-(((xx - x) ** 2 + (yy - yv) ** 2) / (2 * (r * 3) ** 2)))
    for k in range(30):
        x, yv = rng.uniform(0, W), rng.uniform(40, TT - 60); r = rng.uniform(40, 90)
        glow += rng.uniform(0.04, 0.12) * np.exp(-(((xx - x) ** 2 + (yy - yv) ** 2) / (2 * r * r)))
    img += glow[..., None] * np.array([255, 190, 105]) * 0.6
    return img, lamps


def wood(img, rng, yy, light, dark, edge, ring_k=1.0, contrast=0.10):
    plank = 170
    gn = rng.normal(0, 1, (H // 4 + 1, W // 90 + 2)).astype(np.float32)
    grain = np.array(Image.fromarray(gn).resize((W, H), Image.BICUBIC))
    fine = rng.normal(0, 1, (H, W // 3 + 1)).astype(np.float32)
    fine = np.array(Image.fromarray(fine).resize((W, H), Image.BILINEAR))
    for i, y0 in enumerate(range(TT, H, plank)):
        y1 = min(H, y0 + plank)
        base = np.array(light if i % 2 == 0 else dark)
        ph = rng.uniform(0, 6.28)
        rings = 0.5 + 0.5 * np.sin((yy[y0:y1] - y0) / plank * math.pi * rng.uniform(3, 6) * ring_k + grain[y0:y1] * 1.6 + ph)
        img[y0:y1] = base[None, None, :] * ((1 - contrast) + contrast * rings[..., None] + 0.035 * fine[y0:y1, :, None])
        img[y0:y0 + 2] *= 0.45; img[y0 + 2:y0 + 5] *= 1.10
    img[TT:TT + 12] = np.array(edge); img[TT + 12:TT + 20] *= 0.55


def mosaic(img, rng, yy, xx):
    """Tas mozaik masa: kare taslar, ortada tekrar eden yildiz/baklava deseni, koyu derz."""
    t = 60
    pal = {
        # sakin, toprak tonlari (renkli bardaklarla yarismasin)
        "c": (196, 178, 146), "s": (178, 154, 120), "r": (150, 96, 68), "q": (112, 132, 118), "b": (100, 106, 122), "g": (176, 142, 88),
    }
    cols = W // t + 2
    rows = (H - TT) // t + 2
    jitter = rng.normal(0, 1, (rows, cols, 3)) * 7
    for j in range(rows):
        for i in range(cols):
            # desen: 8x8'lik motif (kenarda bordur)
            a, b = (i - 1) % 10, j % 10
            da, db = abs(a - 4.5), abs(b - 4.5)
            if j in (0, 1):
                key = "r" if (i + j) % 2 == 0 else "g"
            elif da + db <= 1.5:
                key = "g"
            elif da + db <= 3.0:
                key = "b"
            elif da + db <= 4.0:
                key = "q"
            elif (a + b) % 3 == 0:
                key = "c"
            else:
                key = "s"
            c = np.array(pal[key], np.float32) + jitter[j, i]
            x0, y0 = i * t - t // 2, TT + j * t
            xa, xb = max(0, x0 + 3), min(W, x0 + t - 3)
            ya, yb = max(TT, y0 + 3), min(H, y0 + t - 3)
            if xa >= xb or ya >= yb:
                continue
            # hafif kabartma: ust-sol acik, alt-sag koyu
            uy = (yy[ya:yb, xa:xb] - y0) / t
            ux = (xx[ya:yb, xa:xb] - x0) / t
            sh = 1.05 - 0.12 * (ux + uy) / 2
            img[ya:yb, xa:xb] = c[None, None, :] * sh[..., None]
    # derz
    gx = ((xx + t // 2) % t)
    gy = ((yy - TT) % t)
    grout = ((gx < 3) | (gx > t - 3) | (gy < 3) | (gy > t - 3)) & (yy >= TT)
    img[grout] = np.array([112, 94, 74])
    img[TT:] *= 0.80
    # pirinc/ceviz cerceve on kenar
    img[TT:TT + 14] = np.array([150, 104, 52]); img[TT + 14:TT + 22] *= 0.5


def kilim(img, rng, yy, xx):
    """Kilim desenli masa ortusu: kirmizi zemin, sira sira baklava motifleri, dokuma dokusu."""
    # koyu, sakin tonlar (oyun alani okunakli kalsin)
    red = np.array([132, 36, 30], np.float32)
    navy = np.array([70, 34, 34], np.float32)
    cream = np.array([176, 128, 98], np.float32)
    mustard = np.array([168, 116, 54], np.float32)
    region = yy >= TT
    ry = yy - TT
    img[region] = red
    band_h = 230
    bi = (ry // band_h).astype(int)
    v = (ry % band_h) / band_h                      # 0..1 bant ici
    period = 230.0
    u = ((xx + (bi % 2) * period / 2) % period) / period
    # baklava: |u-.5|*2 + |v-.5|*2 <= 1
    dm = np.abs(u - 0.5) * 2 + np.abs(v - 0.5) * 2
    m1 = region & (dm <= 0.62)
    m2 = region & (dm <= 0.44)
    m3 = region & (dm <= 0.20)
    img[m1] = navy; img[m2] = cream; img[m3] = mustard
    # basamakli kenar (kilim tirtiklari)
    step = region & (np.abs(dm - 0.53) < 0.03)
    img[step] = cream
    # bantlar arasi ince serit
    stripe = region & ((ry % band_h) < 10)
    img[stripe] = mustard
    stripe2 = region & ((ry % band_h) >= 10) & ((ry % band_h) < 16)
    img[stripe2] = navy
    # dokuma: ince yatay/dikey iplik dokusu
    weave = 1 + 0.05 * np.sin(xx * 1.7) * np.sin(yy * 1.9) + rng.normal(0, 0.025, (H, W))
    img[region] *= weave[region][:, None]
    # on kenar: masaya sarkan ortu (koyu kivrim + saçak gölgesi)
    img[TT:] *= 0.88
    img[TT:TT + 16] = red * 1.1; img[TT + 16:TT + 26] *= 0.5


def light_and_vignette(img, yy, xx):
    light = np.exp(-(((xx - W * 0.5) / (W * 0.62)) ** 2 + ((yy - H * 0.60) / (H * 0.36)) ** 2))
    img[TT:] *= (0.58 + 0.62 * light[TT:, :, None])
    img[TT:TT + 260] *= (1 + 0.10 * np.exp(-((yy[TT:TT + 260] - TT) / 120) ** 2))[..., None]
    v = 1 - 0.35 * (((xx - W / 2) / (W * 0.78)) ** 2 + ((yy - H * 0.5) / (H * 0.72)) ** 2)
    img *= np.clip(v, 0.5, 1)[..., None]


def make_bg(style="oak", ropes=(0, 1)):
    rng = np.random.default_rng(11)
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    img, lamps = garden(rng, yy, xx, ropes)
    if style == "oak":
        wood(img, rng, yy, (176, 112, 64), (150, 92, 52), (196, 128, 76))
    elif style == "walnut":
        wood(img, rng, yy, (112, 64, 38), (96, 54, 32), (138, 84, 50), ring_k=1.6, contrast=0.16)
    elif style == "mosaic":
        mosaic(img, rng, yy, xx)
    elif style == "kilim":
        kilim(img, rng, yy, xx)
    light_and_vignette(img, yy, xx)
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)), lamps


NAMES = {"oak": "bg_garden.png", "walnut": "bg_walnut.png", "mosaic": "bg_mosaic.png", "kilim": "bg_kilim.png"}

if __name__ == "__main__":
    ropes = (0, 1)
    if len(sys.argv) > 1 and sys.argv[1] == "nolamps":   # bahce canliligi: on ip ayri katman
        ropes = (1,)
    for st, fn in NAMES.items():
        im, _ = make_bg(st, ropes)
        im.save("out/" + fn)
        print("yazildi", fn)
