"""Cay Ocagi v2 gorselleri: fiziksel isiklandirmaya yakin ince belli cay bardagi, porselen tabak.
2x cozunurluk (PPU 200): bardak 440x880, tabak 600x180. Unity birimleri v1 ile ayni kalir."""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = os.path.join(os.path.dirname(__file__), "out")
R = 2                      # cozunurluk carpani (v1'e gore)
GW, GH = 220 * R, 440 * R
PAD_T, PAD_B = 18 * R, 14 * R
HALF = (GW / 2) - 10 * R   # en genis yaricap (piksel)
INSET = 8 * R              # cam et kalinligi
BASE = 30 * R              # kalin taban

from scipy.interpolate import CubicSpline
# klasik ince belli cay bardagi: yuvarlak gobek, tek bel, yumusak acilan agiz (tek egri, kirilma yok)
_PT = [0.00, 0.06, 0.22, 0.50, 0.78, 1.00]
_PR = [0.62, 0.71, 0.765, 0.555, 0.80, 0.97]
_SPL = CubicSpline(_PT, _PR, bc_type=((1, 1.6), (1, 0.55)))


def radius_at(t):
    t = min(max(t, 0.0), 1.0)
    return float(_SPL(t))


TOP, BOT = PAD_T, GH - PAD_B


def t_of_y(y):
    return (BOT - y) / (BOT - TOP)


def smooth(e0, e1, x):
    x = np.clip((x - e0) / (e1 - e0), 0, 1)
    return x * x * (3 - 2 * x)


def blur(a, s):
    im = Image.fromarray(np.clip(a * 255, 0, 255).astype(np.uint8))
    return np.asarray(im.filter(ImageFilter.GaussianBlur(s)), dtype=np.float32) / 255


def make_glass():
    """Puruzsuz cam: 3x ust ornekleme, tek parca yumusak kontur, kesintisiz parlamalar."""
    SSG = 3
    H, W = GH * SSG, GW * SSG
    top, bot = TOP * SSG, BOT * SSG
    half, inset, base = HALF * SSG, INSET * SSG, BASE * SSG
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    cx = W / 2
    ts = np.clip((bot - yy[:, 0]) / (bot - top), 0, 1)
    rad = np.array([radius_at(t) for t in ts], dtype=np.float32) * half
    r = rad[:, None]
    dx = np.abs(xx - cx)
    nx = (xx - cx) / np.maximum(r, 1)
    a = np.clip(np.abs(nx), 0, 1)
    rows = (yy >= top) & (yy <= bot)
    edge_d = r - dx                                    # ic tarafa pozitif (piksel)
    cover = np.clip(edge_d / (1.2 * SSG) + 0.5, 0, 1) * rows
    # dikey yumusak bitis (agiz ve taban cevresinde keskin kosele yok)
    vfade = smooth(top - 2 * SSG, top + 6 * SSG, yy) * (1 - smooth(bot - 2 * SSG, bot + 4 * SSG, yy))

    # cam govde: cok hafif dolgu + fresnel kenar
    alpha = 0.04 + 0.42 * smooth(0.70, 1.0, a) ** 1.8
    # dis kenar: tek, yumusak, sabit kalinlikta parlak cam cizgisi
    rim = np.exp(-((edge_d - 2.6 * R * SSG) / (1.9 * R * SSG)) ** 2)
    alpha = alpha + 0.50 * rim
    # cam et kalinliginin bittigi ic yuzey: cok hafif
    alpha += 0.10 * np.exp(-((edge_d - inset) / (1.6 * R * SSG)) ** 2)

    # parlamalar: profil boyunca kesintisiz, ust/altta yumusakca sonen seritler
    hv = smooth(top + 30 * R * SSG, top + 90 * R * SSG, yy) * (1 - smooth(bot - 110 * R * SSG, bot - 50 * R * SSG, yy))
    main = np.exp(-((nx + 0.60) / 0.085) ** 2) * 0.80 + np.exp(-((nx + 0.52) / 0.24) ** 2) * 0.16
    side = np.exp(-((nx - 0.70) / 0.05) ** 2) * 0.38
    hl = (main + side) * hv
    alpha += hl

    # kalin taban: kati cam, yumusak gecis
    in_base = smooth(bot - base - 3 * SSG, bot - base + 3 * SSG, yy)
    alpha = np.maximum(alpha, (0.10 + 0.20 * np.clip((yy - (bot - base)) / base, 0, 1)) * in_base)

    alpha = np.clip(alpha * cover * vfade, 0, 1)
    col = np.ones((H, W, 3), np.float32) * np.array([0.95, 0.98, 1.0], np.float32)
    img = np.dstack([col, alpha])
    out = Image.fromarray((img * 255).astype(np.uint8), "RGBA")

    # elipsler (3x boyutta ciz, sonra kucult -> puruzsuz)
    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(ov)
    rr = radius_at(1.0) * half
    ey = 9 * R * SSG
    d.arc([cx - rr, top - ey, cx + rr, top + ey], 180, 360, fill=(255, 255, 255, 110), width=int(1.8 * R * SSG))
    d.arc([cx - rr, top - ey, cx + rr, top + ey], 0, 180, fill=(255, 255, 255, 215), width=int(2.8 * R * SSG))
    rb = radius_at(0.0) * half
    d.ellipse([cx - rb, bot - 7 * R * SSG, cx + rb, bot + 7 * R * SSG], outline=(255, 255, 255, 140), width=int(2.0 * R * SSG))
    rb2 = radius_at(BASE / (BOT - TOP)) * HALF * SSG - inset
    d.ellipse([cx - rb2, bot - base - 5 * R * SSG, cx + rb2, bot - base + 5 * R * SSG], outline=(255, 255, 255, 80), width=int(1.4 * R * SSG))
    ov = ov.filter(ImageFilter.GaussianBlur(0.9 * SSG))
    out = Image.alpha_composite(out, ov).resize((GW, GH), Image.LANCZOS)
    out.save(os.path.join(OUT, "glass.png"))

    # sivi maskesi
    m = Image.new("L", (W, H), 0)
    dm = ImageDraw.Draw(m)
    pts_r, pts_l = [], []
    for k in range(481):
        t = k / 480
        y = bot - t * (bot - top)
        if y > bot - base:
            continue
        rr_ = radius_at(t) * half - inset
        pts_r.append((cx + rr_, y)); pts_l.append((cx - rr_, y))
    dm.polygon(pts_r + pts_l[::-1], fill=255)
    m = m.resize((GW, GH), Image.LANCZOS)
    mm = Image.new("RGBA", (GW, GH), (255, 255, 255, 0)); mm.putalpha(m)
    mm.save(os.path.join(OUT, "glass_mask.png"))
    print("glass", out.size)


def make_saucer():
    """Porselen cay tabagi: kirmizi kenar, altin yaldiz, ortada bardak cukuru. 600x180."""
    W, H = 300 * R, 90 * R
    S = 3
    w, h = W * S, H * S
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    cx, cy = w / 2, h * 0.40
    rx, ry = w * 0.46, h * 0.33
    e = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)      # 1 = dis kenar
    # dis kalinlik: alt kenarda tabagin yan yuzu gorunur
    side = (np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy - h * 0.06) / ry) ** 2) <= 1) & (e > 1) & (yy > cy)
    col = np.zeros((h, w, 3), np.float32)
    a = np.zeros((h, w), np.float32)
    porcelain = np.array([0.975, 0.955, 0.925])
    red = np.array([0.70, 0.10, 0.12])
    gold = np.array([0.86, 0.66, 0.28])
    top = e <= 1
    col[top] = porcelain
    # kirmizi kenar bandi
    band = top & (e > 0.80)
    col[band] = red
    # kenar bandinda isik: ustten acik, altta koyu
    shade_band = 0.85 + 0.30 * (1 - (yy - (cy - ry)) / (2 * ry))
    col[band] *= np.clip(shade_band[band], 0.7, 1.15)[:, None]
    # altin yaldiz cizgileri
    for e0, wdt in ((0.80, 0.018), (0.74, 0.010), (0.43, 0.012)):
        g = top & (np.abs(e - e0) < wdt)
        col[g] = gold * (0.9 + 0.25 * (1 - (yy[g] - (cy - ry)) / (2 * ry)))[:, None]
    # ic cukur (bardak oturur): hafif golgeli
    well = top & (e < 0.43)
    col[well] *= (0.90 + 0.08 * (e[well] / 0.43))[:, None]
    # porselen ust yuzey: kenara dogru hafif egim golgesi
    plate = top & (e >= 0.43) & (e <= 0.74)
    col[plate] *= (1.0 - 0.07 * ((e[plate] - 0.43) / 0.31))[:, None]
    a[top] = 1
    # yan yuz
    col[side] = red * 0.62
    a[side] = 1
    # parlama: sol ust kenarda yay
    spec = np.exp(-((e - 0.88) / 0.035) ** 2) * np.exp(-(((xx - (cx - rx * 0.45)) / (rx * 0.35)) ** 2)) * (yy < cy)
    col = col + spec[..., None] * 0.55
    spec2 = np.exp(-((e - 0.6) / 0.05) ** 2) * np.exp(-(((xx - (cx - rx * 0.35)) / (rx * 0.25)) ** 2)) * (yy < cy) * 0.25
    col = col + spec2[..., None]
    img = np.dstack([np.clip(col, 0, 1), a])
    out = Image.fromarray((img * 255).astype(np.uint8), "RGBA").resize((W, H), Image.LANCZOS)
    # golge (altta, yumusak)
    sh = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse([W * 0.06, H * 0.30, W * 0.94, H * 0.92], fill=(20, 8, 2, 120))
    sh = sh.filter(ImageFilter.GaussianBlur(7 * R))
    sh.alpha_composite(out)
    sh.save(os.path.join(OUT, "saucer.png"))
    print("saucer", sh.size)


if __name__ == "__main__":
    make_glass()
    make_saucer()
