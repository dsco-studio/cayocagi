"""Hesap B (v1.1, C6): koleksiyon "Sus" urunleri (masanin arka kosesinde durur) ve mevsimlik ortuler.
  python3 decor.py  -> out/decor_samovar.png, decor_teapot.png, decor_sugarbowl.png (PPU 200, taban ortada-altta)
                       out/thumb_d_none/samovar/teapot/sugarbowl.png, bg_spring.png, bg_winter.png, thumb_t_spring/winter.png
Hepsi torna (lathe) profiliyle koddan cizilir: her satirda yaricap -> silindir isigi + metal/porselen rengi.
"""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = os.path.join(os.path.dirname(__file__), "out")
SS = 3


def lathe(W, H, prof, mat, cx=None, y0=0, y1=None):
    """prof(t) -> yaricap (piksel, SS olcekli), t=0 alt .. 1 ust; mat(nx, t) -> rgb. RGBA dizi (H, W, 4)"""
    y1 = H if y1 is None else y1
    cx = W / 2 if cx is None else cx
    img = np.zeros((H, W, 4), np.float32)
    xs = np.arange(W, dtype=np.float32)
    for py in range(y0, y1):
        t = 1 - (py - y0) / max(1, (y1 - y0 - 1))
        r = prof(t)
        if r <= 0.5:
            continue
        nx = (xs - cx) / r
        cov = np.clip(r - np.abs(xs - cx) + 0.5, 0, 1)
        rgb = mat(np.clip(nx, -1, 1), t)
        img[py, :, :3] = img[py, :, :3] * (1 - cov[:, None]) + rgb * cov[:, None]
        img[py, :, 3] = np.maximum(img[py, :, 3], cov)
    return img


def metal(base, hi=(1.0, 0.95, 0.85), spec_x=-0.45):
    base = np.array(base, np.float32); hi = np.array(hi, np.float32)
    def f(nx, t):
        a = np.abs(nx)
        k = 0.50 + 0.55 * np.sqrt(np.clip(1 - a * a, 0, 1))
        c = base[None, :] * k[:, None]
        sp = np.exp(-((nx - spec_x) / 0.10) ** 2) * 0.95 + np.exp(-((nx - 0.62) / 0.06) ** 2) * 0.35
        return np.clip(c + (hi[None, :] - c) * np.clip(sp, 0, 1)[:, None], 0, 1)
    return f


def porcelain(band=None):
    white = np.array([0.97, 0.95, 0.92]); gold = np.array([0.86, 0.66, 0.28]); red = np.array([0.70, 0.10, 0.12])
    def f(nx, t):
        a = np.abs(nx)
        k = 0.72 + 0.30 * np.sqrt(np.clip(1 - a * a, 0, 1))
        c = white
        if band:
            for (t0, t1, col) in band(t):
                if t0 <= t <= t1:
                    c = {"gold": gold, "red": red}[col]
        rgb = c[None, :] * k[:, None]
        sp = np.exp(-((nx + 0.45) / 0.12) ** 2) * 0.6
        return np.clip(rgb + (1 - rgb) * sp[:, None], 0, 1)
    return f


def smoothstep(e0, e1, x):
    x = min(max((x - e0) / (e1 - e0), 0.0), 1.0)
    return x * x * (3 - 2 * x)


def finish(img, name, W, H):
    im = Image.fromarray((np.clip(img, 0, 1) * 255).astype(np.uint8), "RGBA")
    # yumusak zemin golgesi
    sh = Image.new("RGBA", im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse([W * 0.12, H - 26 * SS, W * 0.88, H - 2 * SS], fill=(20, 8, 2, 120))
    sh = sh.filter(ImageFilter.GaussianBlur(6 * SS))
    sh.alpha_composite(im)
    out = sh.resize((W // SS, H // SS), Image.LANCZOS)
    out.save(os.path.join(OUT, name))
    return out


def handle(d, pts, w, col_dark, col_hi):
    d.line(pts, fill=col_dark, width=w, joint="curve")
    d.line([(x - w * 0.15, y - w * 0.15) for x, y in pts], fill=col_hi, width=max(1, w // 3), joint="curve")


def samovar():
    W, H = 300 * SS, 440 * SS
    copper = metal((0.78, 0.42, 0.22), (1.0, 0.86, 0.66))
    brass = metal((0.82, 0.62, 0.28))
    def prof(t):          # semaver govdesi (alt ayak -> govde -> omuz -> boyun)
        if t < 0.06: return (52 + 30 * t / 0.06) * SS
        if t < 0.12: return (82 - 34 * smoothstep(0.06, 0.12, t)) * SS
        if t < 0.18: return (48 + 30 * smoothstep(0.12, 0.18, t)) * SS
        if t < 0.62: return (78 + 34 * math.sin(math.pi * (t - 0.18) / 0.44)) * SS
        if t < 0.70: return (78 - 30 * smoothstep(0.62, 0.70, t)) * SS
        return (48 - 10 * smoothstep(0.70, 0.74, t)) * SS if t < 0.74 else 0
    body = lathe(W, H, prof, lambda nx, t: (brass if (t < 0.18 or 0.60 < t < 0.64 or 0.70 < t) else copper)(nx, t),
                 y0=int(H * 0.095), y1=H)
    # ustte porselen demlik
    def tprof(t):
        if t < 0.1: return (30 + 6 * t / 0.1) * SS
        if t < 0.75: return (36 + 16 * math.sin(math.pi * (t - 0.1) / 0.65 * 0.95)) * SS
        if t < 0.85: return (36 - 18 * smoothstep(0.75, 0.85, t)) * SS
        return (8 * (1 - smoothstep(0.85, 1.0, t)) + 4) * SS
    pot = lathe(W, H, tprof, porcelain(lambda t: [(0.12, 0.16, "gold"), (0.62, 0.70, "red"), (0.70, 0.73, "gold")]),
                y0=int(H * 0.08), y1=int(H * 0.33))
    img = body.copy()
    a = pot[..., 3:4]
    img[..., :3] = img[..., :3] * (1 - a) + pot[..., :3] * a
    img[..., 3] = np.maximum(img[..., 3], pot[..., 3])
    im = Image.fromarray((np.clip(img, 0, 1) * 255).astype(np.uint8), "RGBA")
    d = ImageDraw.Draw(im)
    cx = W / 2
    # yan kulplar (pirinc halkalar)
    for s in (-1, 1):
        x0 = cx + s * 108 * SS
        handle(d, [(cx + s * 100 * SS, H * 0.58), (x0 + s * 18 * SS, H * 0.56), (x0 + s * 22 * SS, H * 0.64), (cx + s * 104 * SS, H * 0.66)],
               9 * SS, (150, 100, 40, 255), (240, 200, 120, 255))
    # musluk (onde, sagda)
    d.polygon([(cx + 40 * SS, H * 0.76), (cx + 96 * SS, H * 0.79), (cx + 98 * SS, H * 0.82), (cx + 40 * SS, H * 0.81)], fill=(176, 124, 52, 255))
    d.ellipse([cx + 90 * SS, H * 0.785, cx + 108 * SS, H * 0.835], fill=(196, 146, 64, 255))
    d.line([(cx + 48 * SS, H * 0.77), (cx + 92 * SS, H * 0.795)], fill=(240, 205, 130, 255), width=2 * SS)
    # demligin emzigi ve kulpu
    d.polygon([(cx + 46 * SS, H * 0.24), (cx + 82 * SS, H * 0.17), (cx + 86 * SS, H * 0.18), (cx + 50 * SS, H * 0.28)], fill=(238, 232, 222, 255))
    handle(d, [(cx - 44 * SS, H * 0.17), (cx - 70 * SS, H * 0.19), (cx - 70 * SS, H * 0.26), (cx - 46 * SS, H * 0.28)], 7 * SS, (200, 190, 176, 255), (255, 255, 255, 255))
    # kapak topuzu
    d.ellipse([cx - 9 * SS, H * 0.065, cx + 9 * SS, H * 0.095], fill=(214, 168, 72, 255))
    im = im.filter(ImageFilter.GaussianBlur(0.5 * SS))
    return finish(np.asarray(im, np.float32) / 255, "decor_samovar.png", W, H)


def teapot():
    W, H = 300 * SS, 400 * SS
    steel = metal((0.74, 0.76, 0.80), (1.0, 1.0, 1.0))
    def kprof(t):         # alt caydanlik
        if t < 0.05: return (70 + 10 * t / 0.05) * SS
        if t < 0.8: return (80 + 18 * math.sin(math.pi * (t - 0.05) / 0.75 * 0.85)) * SS
        return (84 - 40 * smoothstep(0.8, 1.0, t)) * SS
    def pprof(t):         # ust demlik
        if t < 0.06: return (40 + 4 * t / 0.06) * SS
        if t < 0.78: return (44 + 14 * math.sin(math.pi * (t - 0.06) / 0.72 * 0.9)) * SS
        if t < 0.9: return (44 - 24 * smoothstep(0.78, 0.9, t)) * SS
        return (10 - 4 * smoothstep(0.9, 1.0, t)) * SS
    low = lathe(W, H, kprof, steel, y0=int(H * 0.48), y1=H)
    up = lathe(W, H, pprof, steel, y0=int(H * 0.16), y1=int(H * 0.52))
    img = low.copy()
    a = up[..., 3:4]
    img[..., :3] = img[..., :3] * (1 - a) + up[..., :3] * a
    img[..., 3] = np.maximum(img[..., 3], up[..., 3])
    im = Image.fromarray((np.clip(img, 0, 1) * 255).astype(np.uint8), "RGBA")
    d = ImageDraw.Draw(im)
    cx = W / 2
    # emzikler
    d.polygon([(cx + 78 * SS, H * 0.74), (cx + 128 * SS, H * 0.58), (cx + 136 * SS, H * 0.59), (cx + 86 * SS, H * 0.82)], fill=(190, 194, 202, 255))
    d.polygon([(cx + 46 * SS, H * 0.38), (cx + 92 * SS, H * 0.26), (cx + 98 * SS, H * 0.27), (cx + 52 * SS, H * 0.44)], fill=(196, 200, 208, 255))
    # kulplar (siyah bakalit)
    handle(d, [(cx - 70 * SS, H * 0.58), (cx - 112 * SS, H * 0.60), (cx - 112 * SS, H * 0.76), (cx - 80 * SS, H * 0.80)], 10 * SS, (40, 30, 26, 255), (120, 110, 100, 255))
    handle(d, [(cx - 40 * SS, H * 0.24), (cx - 74 * SS, H * 0.27), (cx - 72 * SS, H * 0.40), (cx - 46 * SS, H * 0.43)], 8 * SS, (40, 30, 26, 255), (120, 110, 100, 255))
    d.ellipse([cx - 10 * SS, H * 0.13, cx + 10 * SS, H * 0.165], fill=(40, 30, 26, 255))
    im = im.filter(ImageFilter.GaussianBlur(0.5 * SS))
    return finish(np.asarray(im, np.float32) / 255, "decor_teapot.png", W, H)


def sugarbowl():
    W, H = 260 * SS, 240 * SS
    def prof(t):
        if t < 0.08: return (42 + 4 * t / 0.08) * SS
        if t < 0.12: return (38) * SS
        if t < 0.60: return (46 + 34 * math.sin(math.pi * (t - 0.12) / 0.48 * 0.75)) * SS
        if t < 0.66: return (82) * SS
        if t < 0.90: return (78 - 58 * smoothstep(0.66, 0.9, t) ** 1.5) * SS
        return (14 * (1 - smoothstep(0.9, 1.0, t)) + 6) * SS
    img = lathe(W, H, prof, porcelain(lambda t: [(0.0, 0.08, "gold"), (0.34, 0.46, "red"), (0.60, 0.66, "gold"), (0.88, 1.0, "gold")]),
                y0=int(H * 0.05), y1=H)
    return finish(img, "decor_sugarbowl.png", W, H)


# ------------------------------------------------------------------ mevsimlik ortuler (bg3 stilleri)
def spring(img, rng, yy, xx, TT, H, W):
    """bahar: krem keten ortu, serpme kucuk cicekler, kenarda dantel"""
    region = yy >= TT
    base = np.array([214, 200, 172], np.float32)
    img[region] = base
    weave = 1 + 0.03 * np.sin(xx * 2.1) * np.sin(yy * 2.3) + rng.normal(0, 0.02, (H, W))
    img[region] *= weave[region][:, None]
    flow = Image.new("RGBA", (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(flow)
    cols = [(196, 128, 128), (210, 170, 100), (140, 150, 180)]
    for k in range(90):
        x, y = rng.uniform(0, W), rng.uniform(TT + 30, H)
        c = cols[k % 3]; r = rng.uniform(7, 11)
        for p in range(5):
            a = p / 5 * 2 * math.pi + k
            px, py = x + math.cos(a) * r, y + math.sin(a) * r
            d.ellipse([px - r * 0.6, py - r * 0.6, px + r * 0.6, py + r * 0.6], fill=c + (130,))
        d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(240, 220, 150, 230))
        lx, ly = x + rng.uniform(-18, 18), y + rng.uniform(10, 18)
        d.ellipse([lx - 9, ly - 4, lx + 9, ly + 4], fill=(110, 140, 80, 170))
    f = np.asarray(flow, np.float32); a = f[..., 3:4] / 255
    img[:] = img * (1 - a) + f[..., :3] * a
    # dantel kenar
    for x in range(0, W, 28):
        for yo in (8, 22):
            img[max(TT, TT + yo - 3):TT + yo + 3, x:x + 14] = np.array([236, 228, 210])
    img[TT:TT + 4] = np.array([236, 228, 210]); img[TT + 30:TT + 36] *= 0.6


def winter(img, rng, yy, xx, TT, H, W):
    """kis: koyu yesil-bordo ekose (yun dokusu)"""
    region = yy >= TT
    green = np.array([44, 74, 56], np.float32)
    img[region] = green
    p = 150
    u = (xx % p) / p; v = ((yy - TT) % p) / p
    band_v = (np.abs(u - 0.5) < 0.18)
    band_h = (np.abs(v - 0.5) < 0.18)
    red = np.array([120, 30, 34], np.float32)
    m = region & (band_v | band_h)
    img[m] = img[m] * 0.4 + red * 0.6
    both = region & band_v & band_h
    img[both] = red * 0.85
    thin = region & ((np.abs(u - 0.5) < 0.012) | (np.abs(v - 0.5) < 0.012))
    img[thin] = np.array([196, 160, 80])
    wool = 1 + 0.06 * np.sin((xx + yy) * 1.3) + rng.normal(0, 0.03, (H, W))
    img[region] *= wool[region][:, None]
    img[TT:TT + 16] = red; img[TT + 16:TT + 26] *= 0.5


if __name__ == "__main__":
    import bg3
    from collection import thumb
    sam, tea, sug = samovar(), teapot(), sugarbowl()
    print("susler yazildi")
    # mevsimlik masalar: bg3.make_bg ile ayni bahce, farkli yuzey
    for name, fn in (("spring", spring), ("winter", winter)):
        rng = np.random.default_rng(11)
        H, W, TT = bg3.H, bg3.W, bg3.TT
        yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
        img, _ = bg3.garden(rng, yy, xx, (1,))
        fn(img, rng, yy, xx, TT, H, W)
        bg3.light_and_vignette(img, yy, xx)
        Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).save(os.path.join(OUT, "bg_%s.png" % name))
        print("yazildi bg_%s.png" % name)
    base = Image.open(os.path.join(OUT, "glass.png")).convert("RGBA")
    sau = Image.open(os.path.join(OUT, "saucer.png")).convert("RGBA")
    for k in ("spring", "winter"):
        thumb(base, sau, Image.open(os.path.join(OUT, "bg_%s.png" % k))).save(os.path.join(OUT, "thumb_t_%s.png" % k))
    # sus onizlemeleri: masa kesiti uzerinde sus
    oak = Image.open(os.path.join(OUT, "bg_garden.png")).convert("RGBA").crop((240, 1000, 840, 1600)).resize((600, 600))
    for k, im in (("none", None), ("samovar", sam), ("teapot", tea), ("sugarbowl", sug)):
        t = oak.copy()
        if im is not None:
            s = 500 / max(im.width, im.height) * (0.9 if k != "sugarbowl" else 0.75)
            r = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
            t.alpha_composite(r, ((600 - r.width) // 2, 560 - r.height))
        t = t.resize((300, 300), Image.LANCZOS)
        m = Image.new("L", (1200, 1200), 0); ImageDraw.Draw(m).rounded_rectangle([0, 0, 1199, 1199], 176, fill=255)
        t.putalpha(m.resize((300, 300), Image.LANCZOS))
        t.save(os.path.join(OUT, "thumb_d_%s.png" % k))
    print("onizlemeler yazildi")
