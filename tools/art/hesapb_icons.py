"""Hesap B (v1 gelistirmeleri) icin yeni ikonlar. Hepsi beyaz siluet (128x128), oyunda koddan renklenir.
Calistir: python3 hesapb_icons.py  -> out/ic_*.png
  ic_daily      : takvim yapragi + ince belli bardak (Gunluk Cay)
  ic_tea        : buharli ince belli bardak (seri gostergesi)
  ic_collection : tabakta bardak + yildiz parilti (Koleksiyon)
"""
import math, os
from PIL import Image, ImageDraw, ImageFilter
from art import radius_at, SS, OUT

WHITE = (255, 255, 255, 255)
CLEAR = (0, 0, 0, 0)


def canvas():
    s = 128 * SS
    return Image.new("RGBA", (s, s), CLEAR)


def P(x, y):
    return (x * SS, y * SS)


def tulip(cx, bottom, h, half, steps=80):
    """ince belli Turk cay bardagi siluet cokgeni (piksel*SS koordinatinda)"""
    r_pts, l_pts = [], []
    for k in range(steps + 1):
        t = k / steps
        y = bottom - t * h
        r = radius_at(t) * half
        r_pts.append(((cx + r) * SS, y * SS))
        l_pts.append(((cx - r) * SS, y * SS))
    return r_pts + l_pts[::-1]


def wisp(d, x0, y0, h, amp, width, phase=0.0):
    pts = []
    for k in range(25):
        t = k / 24
        pts.append(P(x0 + math.sin(t * math.pi * 1.6 + phase) * amp, y0 - t * h))
    d.line(pts, fill=WHITE, width=int(width * SS), joint="curve")
    r = width * SS / 2
    for (x, y) in (pts[0], pts[-1]):
        d.ellipse([x - r, y - r, x + r, y + r], fill=WHITE)


def save(img, name):
    img.resize((128, 128), Image.LANCZOS).save(os.path.join(OUT, name))
    print("yazildi", name)


def make_daily():
    img = canvas(); d = ImageDraw.Draw(img)
    # takvim yapragi (cerceve)
    d.rounded_rectangle([P(10, 20), P(118, 120)], 16 * SS, outline=WHITE, width=9 * SS)
    d.rectangle([P(14, 24), P(114, 44)], fill=WHITE)          # ust serit
    d.rounded_rectangle([P(10, 20), P(118, 46)], 14 * SS, fill=WHITE)
    for x in (36, 92):                                        # halkalar
        d.rounded_rectangle([P(x - 6, 6), P(x + 6, 32)], 6 * SS, fill=WHITE)
        d.ellipse([P(x - 3, 27), P(x + 3, 33)], fill=CLEAR)
    # ortada kucuk cay bardagi
    d.polygon(tulip(64, 110, 52, 20), fill=WHITE)
    # bardagin ust ucte biri seffaf (ici dolu cay hissi icin ince bosluk cizgisi)
    d.line([P(47, 70), P(81, 70)], fill=CLEAR, width=3 * SS)
    save(img, "ic_daily.png")


def make_tea():
    img = canvas(); d = ImageDraw.Draw(img)
    d.polygon(tulip(64, 122, 74, 30), fill=WHITE)
    d.line([P(36, 62), P(92, 62)], fill=CLEAR, width=4 * SS)   # cay ust cizgisi
    wisp(d, 54, 40, 30, 5, 6, 0.0)
    wisp(d, 74, 38, 34, 5, 6, 2.0)
    save(img, "ic_tea.png")


def make_collection():
    img = canvas(); d = ImageDraw.Draw(img)
    # tabak (elips halka)
    d.ellipse([P(8, 96), P(120, 122)], fill=WHITE)
    d.ellipse([P(30, 102), P(98, 116)], fill=CLEAR)
    # bardak
    d.polygon(tulip(64, 112, 80, 28), fill=WHITE)
    d.line([P(38, 52), P(90, 52)], fill=CLEAR, width=4 * SS)
    # parilti (4 kollu yildiz)
    cx, cy, R, r = 106, 22, 16, 4
    pts = []
    for k in range(8):
        a = -math.pi / 2 + k * math.pi / 4
        rr = R if k % 2 == 0 else r
        pts.append(P(cx + rr * math.cos(a), cy + rr * math.sin(a)))
    d.polygon(pts, fill=WHITE)
    save(img, "ic_collection.png")




# ------------------------------------------------------------------ kapakli bardak (madde 6)
def make_lid():
    """lid.png 440x160 (PPU 200, pivot y=0.25 = bardak agzi elipsinin merkezi): pirinc kapak, alcak kubbe.
    lid_knob.png 96x96: beyaz cam boncuk (oyunda anahtar renge boyanir)."""
    import numpy as np
    S = 3
    W, H = 440 * S, 160 * S
    cx, cy = W / 2, 120 * S               # agiz elipsi merkezi
    rx, ry = 204 * S, 20 * S              # bardak agzindan biraz genis
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    img = np.zeros((H, W, 4), np.float32)
    brass = np.array([0.80, 0.60, 0.27])
    # kenar (yan yuz): agiz elipsi ile 12px asagisi arasi
    side = (((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2 > 1) & (((xx - cx) / rx) ** 2 + ((yy - cy - 12 * S) / ry) ** 2 <= 1) & (yy > cy)
    nx = (xx - cx) / rx
    sideshade = 0.55 + 0.35 * np.clip(1 - np.abs(nx), 0, 1) ** 0.5 + 0.35 * np.exp(-((nx + 0.5) / 0.12) ** 2)
    img[side, :3] = brass * sideshade[side][:, None]
    img[side, 3] = 1
    # ust yuzey: alcak kubbe (elips + yukari dogru tepe)
    dome_h = 46 * S
    e = ((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2
    # kubbe profili: her x icin tepe yuksekligi
    top_y = cy - ry * np.sqrt(np.clip(1 - nx ** 2, 0, 1)) - dome_h * np.clip(1 - nx ** 2, 0, 1) ** 1.6
    bot_y = cy + ry * np.sqrt(np.clip(1 - nx ** 2, 0, 1))
    top = (yy >= top_y) & (yy <= bot_y) & (np.abs(nx) <= 1)
    v = (yy - top_y) / np.maximum(bot_y - top_y, 1)          # 0 tepe .. 1 on kenar
    shade = 0.70 + 0.30 * (1 - v) + 0.10 * np.clip(1 - np.abs(nx), 0, 1)
    spec = np.exp(-((nx + 0.42) / 0.10) ** 2) * np.exp(-((v - 0.35) / 0.25) ** 2) * 0.9
    spec2 = np.exp(-((nx - 0.55) / 0.06) ** 2) * 0.25
    c = brass[None, None, :] * shade[..., None]
    c = c + (np.array([1.0, 0.95, 0.80]) - c) * np.clip(spec + spec2, 0, 1)[..., None]
    # dovme pirinc dokusu (ince noktalar)
    rng = np.random.default_rng(3)
    dots = rng.random((H // (6 * S) + 1, W // (6 * S) + 1)) < 0.5
    dmap = np.kron(dots, np.ones((6 * S, 6 * S)))[:H, :W]
    c *= (1 - 0.018 * dmap)[..., None]
    img[top, :3] = c[top]
    img[top, 3] = 1
    # kenar halkasi (koyu ince cizgi) ve tepe yuvasi
    ring = top & (np.abs(e - 1) < 0.06) & (yy > cy - 2 * S)
    img[ring, :3] *= 0.6
    out = Image.fromarray((np.clip(img, 0, 1) * 255).astype(np.uint8), "RGBA")
    d = ImageDraw.Draw(out)
    kx, ky = cx, cy - ry - dome_h + 4 * S
    d.ellipse([kx - 30 * S, ky - 9 * S, kx + 30 * S, ky + 9 * S], fill=(120, 84, 34, 255))
    out = out.filter(ImageFilter.GaussianBlur(0.6 * S)).resize((440, 160), Image.LANCZOS)
    out.save(os.path.join(OUT, "lid.png"))
    # boncuk
    N = 96 * S
    yy, xx = np.mgrid[0:N, 0:N].astype(np.float32)
    r = np.sqrt((xx - N / 2) ** 2 + (yy - N / 2) ** 2) / (N / 2 - 3 * S)
    a = np.clip((1 - r) * 40, 0, 1)
    lx, ly = (xx - N * 0.38) / (N * 0.18), (yy - N * 0.34) / (N * 0.14)
    hi = np.exp(-(lx ** 2 + ly ** 2)) * 0.9
    base = 0.62 + 0.38 * np.sqrt(np.clip(1 - r ** 2, 0, 1))
    rim = np.clip((r - 0.84) / 0.16, 0, 1)
    v = base * (1 - 0.45 * rim)
    rgb = np.clip(v[..., None] + hi[..., None] * (1 - v[..., None]), 0, 1) * np.ones(3)
    kn = Image.fromarray((np.dstack([rgb, a]) * 255).astype(np.uint8), "RGBA").resize((96, 96), Image.LANCZOS)
    kn.save(os.path.join(OUT, "lid_knob.png"))
    print("yazildi lid.png, lid_knob.png")


def make_lid_icon():
    img = canvas(); d = ImageDraw.Draw(img)
    d.chord([P(10, 50), P(118, 110)], 180, 360, fill=WHITE)          # kubbe
    d.rounded_rectangle([P(6, 76), P(122, 90)], 6 * SS, fill=WHITE)  # kenar
    d.ellipse([P(50, 22), P(78, 50)], fill=WHITE)                    # boncuk
    save(img, "ic_lid.png")


# ------------------------------------------------------------------ v1.1: harita ve rozet ikonlari
def make_map():
    """bolum haritasi: kivrimli yol uzerinde uc durak + bayrak"""
    img = canvas(); d = ImageDraw.Draw(img)
    pts = [P(18, 108), P(40, 84), P(70, 92), P(92, 66), P(76, 44), P(98, 26)]
    d.line(pts, fill=WHITE, width=8 * SS, joint="curve")
    for x, y in ((18, 108), (70, 92), (76, 44)):
        d.ellipse([P(x - 12, y - 12), P(x + 12, y + 12)], fill=WHITE)
        d.ellipse([P(x - 5, y - 5), P(x + 5, y + 5)], fill=CLEAR)
    d.line([P(98, 34), P(98, 4)], fill=WHITE, width=6 * SS)
    d.polygon([P(98, 4), P(122, 12), P(98, 20)], fill=WHITE)
    save(img, "ic_map.png")


def make_trophy():
    img = canvas(); d = ImageDraw.Draw(img)
    d.chord([P(30, 0), P(98, 76)], 0, 180, fill=WHITE)          # kupa govdesi
    d.rectangle([P(30, 14), P(98, 38)], fill=WHITE)
    for sx in (-1, 1):                                          # kulplar
        cx = 64 + sx * 36
        d.arc([P(cx - 16, 18), P(cx + 16, 52)], 90 if sx > 0 else 270, 270 if sx > 0 else 90, fill=WHITE, width=7 * SS)
    d.rectangle([P(58, 74), P(70, 96)], fill=WHITE)             # sap
    d.rounded_rectangle([P(36, 96), P(92, 116)], 6 * SS, fill=WHITE)
    d.polygon([P(64, 22), P(69, 33), P(81, 34), P(72, 42), P(75, 54), P(64, 47), P(53, 54), P(56, 42), P(47, 34), P(59, 33)], fill=CLEAR)
    save(img, "ic_trophy.png")


if __name__ == "__main__":
    make_map()
    make_trophy()
    make_daily()
    make_tea()
    make_collection()
    make_lid()
    make_lid_icon()
