"""Hesap B: Koleksiyon ("Cay Ocagim") gorselleri.
Calistir (art2.py ve bg3.py'den sonra):  python3 collection.py
  Bardak  : glass_gold.png, glass_etched.png, glass_frost.png  (glass.png ile AYNI profil/boyut 440x880, PPU 200)
  Tabak   : saucer_navy.png, saucer_iznik.png, saucer_silver.png (saucer.png ile ayni boyut 600x180)
  Onizleme: thumb_<id>.png (300x300) koleksiyon kartlari icin
Bardak varyantlari klasik glass.png'nin USTUNE sus katmani eklenerek yapilir; ic profil (glass_mask, COGlass.Prof) degismez.
"""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from art2 import radius_at, GW, GH, TOP, BOT, BASE, HALF, INSET, R
from preview2 import shade

OUT = os.path.join(os.path.dirname(__file__), "out")


def smooth(e0, e1, x):
    x = np.clip((x - e0) / (e1 - e0), 0, 1)
    return x * x * (3 - 2 * x)


# ------------------------------------------------------------------ bardak geometrisi
def glass_fields():
    yy, xx = np.mgrid[0:GH, 0:GW].astype(np.float32)
    cx = GW / 2
    ts = np.clip((BOT - yy[:, 0]) / (BOT - TOP), 0, 1)
    rad = np.array([radius_at(t) for t in ts], np.float32) * HALF
    r = rad[:, None]
    nx = (xx - cx) / np.maximum(r, 1)
    inside = (np.abs(xx - cx) <= r - 3 * R) & (yy >= TOP) & (yy <= BOT)
    theta = np.arcsin(np.clip(nx, -1, 1))            # silindir acisi
    t = ((BOT - yy) / (BOT - TOP))
    return yy, xx, nx, theta, t, inside


def metal(nx, base, hi):
    """metalik serit rengi: silindir isigi + sol parlama"""
    a = np.clip(np.abs(nx), 0, 1)
    k = 0.55 + 0.55 * np.sqrt(np.clip(1 - a * a, 0, 1))
    spec = np.exp(-((nx + 0.50) / 0.10) ** 2) * 0.9 + np.exp(-((nx - 0.62) / 0.07) ** 2) * 0.35
    c = np.array(base, np.float32)[None, None, :] * k[..., None]
    c = c + (np.array(hi, np.float32)[None, None, :] - c) * np.clip(spec, 0, 1)[..., None]
    return np.clip(c, 0, 1)


def overlay(rgb, a):
    return Image.fromarray((np.dstack([np.clip(rgb, 0, 1), np.clip(a, 0, 1)]) * 255).astype(np.uint8), "RGBA")


def glass_gold(base):
    yy, xx, nx, th, t, inside = glass_fields()
    gold, hi = (0.86, 0.64, 0.24), (1.0, 0.93, 0.70)
    rgb = metal(nx, gold, hi)
    a = np.zeros_like(t)
    edge = smooth(1.0, 0.92, np.abs(nx))              # kenarda hafif incelme
    # agiz bandi
    a += ((t > 0.935) & (t < 0.985)) * 0.95
    # agiz bandinin altinda kucuk kemerler (fistolar) + noktalar
    u = (th / (math.pi / 2) + 1) * 9                  # 18 kemer
    fu = u - np.floor(u)
    arc_y = 0.935 - 0.028 * np.sin(fu * math.pi)
    a += (np.abs(t - arc_y) < 0.0035) * 0.9 * (t < 0.936)
    dot = ((fu - 0.5) ** 2 * 900 + ((t - 0.886) * 520) ** 2) < 1.0
    a += dot * 0.95
    # bel cizgisi ve taban halkasi
    a += (np.abs(t - 0.50) < 0.004) * 0.85
    a += ((t > 0.045) & (t < 0.062)) * 0.9
    a = np.clip(a, 0, 1) * edge * inside
    out = base.copy(); out.alpha_composite(overlay(rgb, a)); return out


def glass_etched(base):
    """kesme/kakma cam: govdenin alt kisminda dikey dilimler, ustte baklava kakma bandi"""
    yy, xx, nx, th, t, inside = glass_fields()
    rgb = np.ones(t.shape + (3,), np.float32) * np.array([0.97, 0.99, 1.0])
    vis = np.clip(np.cos(th), 0, 1) ** 0.8
    a = np.zeros_like(t)
    # alt govde: 14 dikey kesme (fasetler), ustu yuvarlak bitis
    n = 14
    ph = th * n / math.pi * 2
    fac = np.abs(np.sin(ph * math.pi / 2))
    flute_top = 0.40 + 0.03 * np.cos(ph * math.pi)
    region = (t > 0.07) & (t < flute_top)
    a += region * (0.10 + 0.30 * fac ** 6) * vis
    a += region * (np.abs(np.cos(ph * math.pi / 2)) < 0.06) * 0.30 * vis   # kesme kenari
    # ust bant: baklava kakma
    band = (t > 0.66) & (t < 0.82)
    u = (th / (math.pi / 2) + 1) * 8
    v = (t - 0.66) / 0.16
    du = np.abs((u % 1.0) - 0.5) * 2
    dv = np.abs(v - 0.5) * 2
    dia = du + dv
    a += band * ((np.abs(dia - 0.75) < 0.09) * 0.55 + (dia < 0.25) * 0.45) * vis
    a += ((np.abs(t - 0.655) < 0.003) | (np.abs(t - 0.825) < 0.003)) * 0.45 * vis
    a = np.clip(a, 0, 0.75) * inside
    out = base.copy(); out.alpha_composite(overlay(rgb, a)); return out


def glass_frost(base):
    """buzlu cam: sutlu, ince taneli yuzey; agiz kismi ve ince bir yaprak sirasi seffaf"""
    yy, xx, nx, th, t, inside = glass_fields()
    rng = np.random.default_rng(5)
    grain = rng.normal(0, 1, t.shape).astype(np.float32)
    from scipy.ndimage import gaussian_filter
    grain = gaussian_filter(grain, 1.6) * 2.5
    rgb = np.ones(t.shape + (3,), np.float32) * np.array([0.96, 0.98, 1.0])
    a = (0.15 + 0.015 * grain) * smooth(0.90, 0.84, t)  # agiz seffaf
    a *= 0.75 + 0.25 * np.clip(np.cos(th), 0, 1) ** 0.5               # kenarlarda biraz daha az
    # buzlu yuzeyde yumusak dikey parlama ve ince seffaf bel cizgisi
    a += 0.10 * np.exp(-((nx + 0.45) / 0.18) ** 2) * smooth(0.90, 0.84, t)
    a = np.clip(a, 0, 1) * inside
    out = base.copy(); out.alpha_composite(overlay(rgb, a)); return out


# ------------------------------------------------------------------ tabaklar
def saucer(rim, gold, side, porcelain=(0.975, 0.955, 0.925), motif=None, metal_plate=False):
    """art2.make_saucer ile ayni geometri, renk/desen parametreli."""
    W, H = 300 * R, 90 * R
    S = 3
    w, h = W * S, H * S
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    cx, cy = w / 2, h * 0.40
    rx, ry = w * 0.46, h * 0.33
    e = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
    phi = np.arctan2((yy - cy) / ry, (xx - cx) / rx)
    sidem = (np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy - h * 0.06) / ry) ** 2) <= 1) & (e > 1) & (yy > cy)
    col = np.zeros((h, w, 3), np.float32)
    a = np.zeros((h, w), np.float32)
    top = e <= 1
    rim = np.array(rim); gold = np.array(gold); porcelain = np.array(porcelain)
    if metal_plate:
        # fircalanmis gumus: aciya bagli yumusak parlama
        k = 0.80 + 0.16 * np.cos(2 * phi + 0.8) + 0.04 * np.cos(6 * phi)
        col[top] = (porcelain[None, :] * k[top][:, None])
    else:
        col[top] = porcelain
    band = top & (e > 0.80)
    col[band] = rim
    shade_band = 0.85 + 0.30 * (1 - (yy - (cy - ry)) / (2 * ry))
    col[band] *= np.clip(shade_band[band], 0.7, 1.15)[:, None]
    if motif is not None:
        motif(col, top, e, phi, yy, cy, ry)
    for e0, wdt in ((0.80, 0.018), (0.74, 0.010), (0.43, 0.012)):
        g = top & (np.abs(e - e0) < wdt)
        col[g] = gold * (0.9 + 0.25 * (1 - (yy[g] - (cy - ry)) / (2 * ry)))[:, None]
    well = top & (e < 0.43)
    col[well] *= (0.90 + 0.08 * (e[well] / 0.43))[:, None]
    plate = top & (e >= 0.43) & (e <= 0.74)
    col[plate] *= (1.0 - 0.07 * ((e[plate] - 0.43) / 0.31))[:, None]
    a[top] = 1
    col[sidem] = np.array(side)
    a[sidem] = 1
    spec = np.exp(-((e - 0.88) / 0.035) ** 2) * np.exp(-(((xx - (cx - rx * 0.45)) / (rx * 0.35)) ** 2)) * (yy < cy)
    col = col + spec[..., None] * 0.55
    spec2 = np.exp(-((e - 0.6) / 0.05) ** 2) * np.exp(-(((xx - (cx - rx * 0.35)) / (rx * 0.25)) ** 2)) * (yy < cy) * 0.25
    col = col + spec2[..., None]
    img = np.dstack([np.clip(col, 0, 1), a])
    out = Image.fromarray((img * 255).astype(np.uint8), "RGBA").resize((W, H), Image.LANCZOS)
    sh = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse([W * 0.06, H * 0.30, W * 0.94, H * 0.92], fill=(20, 8, 2, 120))
    sh = sh.filter(ImageFilter.GaussianBlur(7 * R))
    sh.alpha_composite(out)
    return sh


def navy_motif(col, top, e, phi, yy, cy, ry):
    # altin nokta halkasi
    n = 28
    fu = (phi / (2 * math.pi) * n) % 1.0
    dots = top & (np.abs(e - 0.60) < 0.022) & (np.abs(fu - 0.5) < 0.16)
    col[dots] = np.array([0.88, 0.70, 0.32])


def flat_decal(draw_fn, rx, ry, D=1200):
    """ustten gorunuste (daire) cizilen deseni tabagin elips perspektifine sikistirir"""
    im = Image.new("RGBA", (D, D), (0, 0, 0, 0))
    draw_fn(ImageDraw.Draw(im), D)
    im = im.filter(ImageFilter.GaussianBlur(1.2))
    return np.asarray(im.resize((int(2 * rx), int(2 * ry)), Image.LANCZOS), np.float32) / 255


def iznik_draw(d, D):
    c = D / 2
    cob, tur, red, grn = (34, 70, 158, 255), (58, 160, 168, 255), (204, 58, 46, 255), (60, 140, 90, 255)
    R0 = D / 2 * 0.595                          # motif halkasi (tabak bandinin ortasi)
    n = 8
    for k in range(n):
        ang = k / n * 2 * math.pi
        x, y = c + R0 * math.cos(ang), c + R0 * math.sin(ang)
        # rozet: 6 kobalt yaprak + turkuaz gobek
        for p in range(6):
            pa = p / 6 * 2 * math.pi
            px, py = x + 30 * math.cos(pa), y + 30 * math.sin(pa)
            d.ellipse([px - 20, py - 20, px + 20, py + 20], fill=cob)
        d.ellipse([x - 20, y - 20, x + 20, y + 20], fill=tur)
        d.ellipse([x - 8, y - 8, x + 8, y + 8], fill=red)
        # aralarda kirmizi lale tomurcugu ve yesil yapraklar
        a2 = ang + math.pi / n
        x2, y2 = c + R0 * math.cos(a2), c + R0 * math.sin(a2)
        d.ellipse([x2 - 16, y2 - 16, x2 + 16, y2 + 16], fill=red)
        for s_ in (-1, 1):
            la = a2 + s_ * 0.14
            lx, ly = c + R0 * math.cos(la), c + R0 * math.sin(la)
            d.ellipse([lx - 13, ly - 9, lx + 13, ly + 9], fill=grn)
    # turkuaz ince halka ic ve dis
    for rr, w in ((D / 2 * 0.50, 6), (D / 2 * 0.69, 6)):
        d.ellipse([c - rr, c - rr, c + rr, c + rr], outline=tur, width=w)


def iznik_motif(col, top, e, phi, yy, cy, ry):
    h, w = col.shape[:2]
    rx = w * 0.46
    dec = flat_decal(iznik_draw, rx, ry)
    y0, x0 = int(cy - ry), int(w / 2 - rx)
    hh, ww = dec.shape[:2]
    sub = col[y0:y0 + hh, x0:x0 + ww]
    a = dec[..., 3:4] * top[y0:y0 + hh, x0:x0 + ww, None]
    sub[:] = sub * (1 - a) + dec[..., :3] * a


def silver_motif(col, top, e, phi, yy, cy, ry):
    for e0 in (0.52, 0.66):
        g = top & (np.abs(e - e0) < 0.006)
        col[g] *= 0.78
    n = 36
    fu = (phi / (2 * math.pi) * n) % 1.0
    bead = top & (np.abs(e - 0.59) < 0.018) & (np.abs(fu - 0.5) < 0.22)
    col[bead] *= 1.12


# ------------------------------------------------------------------ onizlemeler
def tea_liquid(fill=0.86):
    liq = np.zeros((GH, GW, 4), np.float32); cx = GW / 2; xs = np.arange(GW, dtype=np.float32)
    top_y = BOT - fill * (BOT - TOP); bot_y = BOT - BASE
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


def thumb(glass, sauc, table_bg=None, size=300):
    S = size * 2
    if table_bg is not None:
        # masa kesiti: bardaklarin durdugu orta bolge
        bg = table_bg.convert("RGBA").crop((240, 1000, 840, 1600)).resize((S, S), Image.LANCZOS)
        img = bg
    else:
        yy, xx = np.mgrid[0:S, 0:S].astype(np.float32)
        r = np.sqrt((xx - S * 0.5) ** 2 + (yy - S * 0.42) ** 2) / (S * 0.75)
        c0, c1 = np.array([44, 100, 84]), np.array([16, 44, 38])
        bgc = c0 + (c1 - c0) * np.clip(r, 0, 1)[..., None]
        img = Image.fromarray(np.dstack([bgc, np.full((S, S), 255)]).astype(np.uint8), "RGBA")
    gh = int(S * 0.80); gw = int(GW * gh / GH)
    gx, gy = (S - gw) // 2, int(S * 0.90) - gh
    sw = int(S * 0.86); s2 = sauc.resize((sw, int(sw * sauc.height / sauc.width)), Image.LANCZOS)
    img.alpha_composite(s2, ((S - sw) // 2, int(S * 0.90) - int(s2.height * 0.50)))
    img.alpha_composite(tea_liquid().resize((gw, gh), Image.LANCZOS), (gx, gy))
    img.alpha_composite(glass.resize((gw, gh), Image.LANCZOS), (gx, gy))
    img = img.resize((size, size), Image.LANCZOS)
    # yuvarlak kose maskesi
    m = Image.new("L", (size * 4, size * 4), 0)
    ImageDraw.Draw(m).rounded_rectangle([0, 0, size * 4 - 1, size * 4 - 1], 44 * 4, fill=255)
    img.putalpha(m.resize((size, size), Image.LANCZOS))
    return img


if __name__ == "__main__":
    base = Image.open(os.path.join(OUT, "glass.png")).convert("RGBA")
    classic_s = Image.open(os.path.join(OUT, "saucer.png")).convert("RGBA")
    glasses = {"classic": base, "gold": glass_gold(base), "etched": glass_etched(base), "frost": glass_frost(base)}
    for k, g in glasses.items():
        if k != "classic":
            g.save(os.path.join(OUT, "glass_%s.png" % k)); print("yazildi glass_%s.png" % k)
    saucers = {
        "red": classic_s,
        "navy": saucer((0.10, 0.17, 0.40), (0.88, 0.70, 0.32), (0.07, 0.11, 0.26), motif=navy_motif),
        "iznik": saucer((0.13, 0.27, 0.62), (0.80, 0.22, 0.18), (0.09, 0.18, 0.42), porcelain=(0.97, 0.965, 0.94), motif=iznik_motif),
        "silver": saucer((0.66, 0.68, 0.72), (0.90, 0.91, 0.94), (0.44, 0.45, 0.48), porcelain=(0.84, 0.85, 0.88), motif=silver_motif, metal_plate=True),
    }
    for k, s in saucers.items():
        if k != "red":
            s.save(os.path.join(OUT, "saucer_%s.png" % k)); print("yazildi saucer_%s.png" % k)
    for k, g in glasses.items():
        thumb(g, classic_s).save(os.path.join(OUT, "thumb_g_%s.png" % k))
    for k, s in saucers.items():
        thumb(base, s).save(os.path.join(OUT, "thumb_s_%s.png" % k))
    for k, fn in (("oak", "bg_garden.png"), ("walnut", "bg_walnut.png"), ("mosaic", "bg_mosaic.png"), ("kilim", "bg_kilim.png")):
        bg = Image.open(os.path.join(OUT, fn))
        thumb(base, classic_s, bg).save(os.path.join(OUT, "thumb_t_%s.png" % k))
    print("onizlemeler yazildi")
