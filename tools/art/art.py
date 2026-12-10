"""Cay Ocagi gorselleri. Hepsi 4x buyuk cizilip kucultulur (yumusak kenarlar)."""
import math, os, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

OUT = os.path.join(os.path.dirname(__file__), "out")
os.makedirs(OUT, exist_ok=True)
SS = 4  # supersampling
FONT_DIR = "/usr/share/fonts/truetype/google-fonts"


def save(img, name, size=None):
    if size:
        img = img.resize(size, Image.LANCZOS)
    img.save(os.path.join(OUT, name))
    print("yazildi", name, img.size)


# ---------------------------------------------------------------- bardak profili
# (yukseklik orani 0=alt 1=ust, yaricap orani) - ince belli Turk cay bardagi
PROFILE = [(0.00, 0.56), (0.05, 0.68), (0.14, 0.78), (0.24, 0.79), (0.36, 0.66), (0.50, 0.54),
           (0.60, 0.57), (0.74, 0.72), (0.88, 0.88), (1.00, 0.98)]


def radius_at(t):
    for (y0, r0), (y1, r1) in zip(PROFILE, PROFILE[1:]):
        if y0 <= t <= y1:
            u = (t - y0) / (y1 - y0)
            u = u * u * (3 - 2 * u)  # yumusak gecis
            return r0 + (r1 - r0) * u
    return PROFILE[-1][1]


GW, GH = 220, 440     # bardak sprite boyutu (piksel) -> Unity'de 100 PPU: 2.2 x 4.4 birim
PAD_T, PAD_B = 18, 14  # ustte agiz elipsi, altta taban icin bosluk


def glass_poly(w, h, inset=0.0, bottom_thick=0.0, steps=120):
    """Bardak dis (ya da ic) cizgisi, ss olcegi verilmis w,h icinde."""
    cx = w / 2
    top = PAD_T * SS
    bot = h - PAD_B * SS
    half = (w / 2) - 10 * SS
    pts_r, pts_l = [], []
    for k in range(steps + 1):
        t = k / steps
        y = bot - t * (bot - top)
        if y > bot - bottom_thick:
            continue
        r = radius_at(t) * half - inset
        pts_r.append((cx + r, y))
        pts_l.append((cx - r, y))
    return pts_r + pts_l[::-1]


def make_glass():
    w, h = GW * SS, GH * SS
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    # govde: cok hafif beyaz cam
    body = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(body)
    outer = glass_poly(w, h)
    d.polygon(outer, fill=(255, 255, 255, 30))
    # kalin cam taban
    base_top = h - PAD_B * SS - 34 * SS
    inner_for_base = glass_poly(w, h, inset=7 * SS)
    img = Image.alpha_composite(img, body)

    # kenar cizgileri (sol daha parlak: isik soldan)
    edge = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    de = ImageDraw.Draw(edge)
    de.line(outer + [outer[0]], fill=(255, 255, 255, 190), width=6 * SS, joint="curve")
    edge = edge.filter(ImageFilter.GaussianBlur(1.2 * SS))
    img = Image.alpha_composite(img, edge)

    # sol parlama seridi (kivrimli)
    hl = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    dh = ImageDraw.Draw(hl)
    cx = w / 2
    top = PAD_T * SS
    bot = h - PAD_B * SS
    half = (w / 2) - 10 * SS
    pts = []
    for k in range(10, 92):
        t = k / 100
        y = bot - t * (bot - top)
        r = radius_at(t) * half
        pts.append((cx - r * 0.72, y))
    dh.line(pts, fill=(255, 255, 255, 120), width=9 * SS, joint="curve")
    pts2 = []
    for k in range(60, 90):
        t = k / 100
        y = bot - t * (bot - top)
        r = radius_at(t) * half
        pts2.append((cx + r * 0.74, y))
    dh.line(pts2, fill=(255, 255, 255, 60), width=6 * SS, joint="curve")
    hl = hl.filter(ImageFilter.GaussianBlur(3 * SS))
    img = Image.alpha_composite(img, hl)

    # agiz elipsi
    rim = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    dr = ImageDraw.Draw(rim)
    rr = radius_at(1.0) * half
    dr.ellipse([cx - rr, top - 9 * SS, cx + rr, top + 9 * SS], outline=(255, 255, 255, 170), width=3 * SS)
    # taban elipsi + kalin cam
    rb = radius_at(0.0) * half
    dr.ellipse([cx - rb, bot - 8 * SS, cx + rb, bot + 8 * SS], fill=(255, 255, 255, 40), outline=(255, 255, 255, 120), width=3 * SS)
    rb2 = radius_at(0.07) * half
    dr.ellipse([cx - rb2 * 0.92, bot - 40 * SS, cx + rb2 * 0.92, bot - 22 * SS], outline=(255, 255, 255, 70), width=2 * SS)
    rim = rim.filter(ImageFilter.GaussianBlur(0.8 * SS))
    img = Image.alpha_composite(img, rim)
    save(img, "glass.png", (GW, GH))

    # ic maske (sivi burada gorunur): kalin taban ustu
    m = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    dm = ImageDraw.Draw(m)
    dm.polygon(glass_poly(w, h, inset=8 * SS, bottom_thick=30 * SS), fill=(255, 255, 255, 255))
    save(m, "glass_mask.png", (GW, GH))
    # sivi alaninin dikey sinirlari (Unity icin): alt ve ust piksel
    inner = glass_poly(GW, GH, inset=8, bottom_thick=30)
    ys = [p[1] for p in inner]
    print("sivi_alt_px", max(ys), "sivi_ust_px", min(ys))


def make_liquid_shade():
    """Sivinin ustune binen hacim golgesi: kenarlar koyu, orta hafif parlak. Bardak boyutunda."""
    w, h = GW, GH
    xs = np.linspace(-1, 1, w)
    dark = np.clip(np.abs(xs) ** 2.2, 0, 1) * 0.55
    arr = np.zeros((h, w, 4), np.uint8)
    arr[..., :3] = 0
    arr[..., 3] = (dark[None, :] * 255).astype(np.uint8)
    img = Image.fromarray(arr)
    # orta-sol parlak serit
    hl = np.exp(-((xs + 0.38) / 0.16) ** 2) * 0.28
    arr2 = np.zeros((h, w, 4), np.uint8)
    arr2[..., :3] = 255
    arr2[..., 3] = (hl[None, :] * 255).astype(np.uint8)
    img = Image.alpha_composite(img, Image.fromarray(arr2))
    save(img, "liquid_shade.png")


def make_saucer():
    w, h = 300 * SS, 90 * SS
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    # golge
    sh = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse([20 * SS, 30 * SS, w - 20 * SS, h - 4 * SS], fill=(0, 0, 0, 110))
    sh = sh.filter(ImageFilter.GaussianBlur(7 * SS))
    img = Image.alpha_composite(img, sh)
    d = ImageDraw.Draw(img)
    # dis tabak (kirmizi kenar), ic beyaz, ortada cukur
    d.ellipse([10 * SS, 8 * SS, w - 10 * SS, h - 18 * SS], fill=(176, 32, 38, 255))
    d.ellipse([18 * SS, 12 * SS, w - 18 * SS, h - 24 * SS], fill=(246, 239, 226, 255))
    d.ellipse([22 * SS, 14 * SS, w - 22 * SS, h - 27 * SS], outline=(212, 168, 74, 255), width=2 * SS)
    d.ellipse([78 * SS, 22 * SS, w - 78 * SS, h - 36 * SS], fill=(232, 222, 204, 255))
    d.ellipse([78 * SS, 22 * SS, w - 78 * SS, h - 36 * SS], outline=(212, 168, 74, 200), width=2 * SS)
    # kenar parlamasi
    hl = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ImageDraw.Draw(hl).arc([16 * SS, 10 * SS, w - 16 * SS, h - 22 * SS], 190, 300, fill=(255, 255, 255, 150), width=3 * SS)
    hl = hl.filter(ImageFilter.GaussianBlur(1 * SS))
    img = Image.alpha_composite(img, hl)
    save(img, "saucer.png", (300, 90))


def make_background():
    W, H = 1080, 1920
    y = np.linspace(0, 1, H)[:, None]
    # ust: aksam cay bahcesi (koyu yesil-petrol), alt: ahsap masa
    top_c = np.array([24, 52, 48])
    mid_c = np.array([38, 70, 58])
    sky = top_c + (mid_c - top_c) * np.clip(y / 0.38, 0, 1)
    img = np.zeros((H, W, 3), dtype=np.float32)
    img[:] = sky[:, None, :]
    # bokeh isiklar (ip lambalar)
    rng = random.Random(7)
    glow = np.zeros((H, W), dtype=np.float32)
    yy, xx = np.mgrid[0:H, 0:W]
    for k in range(26):
        # sarkan ip uzerinde
        x = rng.uniform(-40, W + 40)
        base = 140 + 90 * math.sin(x / W * math.pi * 2.0) + rng.uniform(-30, 30)
        r = rng.uniform(14, 34)
        b = rng.uniform(0.45, 1.0)
        glow += b * np.exp(-(((xx - x) ** 2 + (yy - base) ** 2) / (2 * r * r)))
    for k in range(40):
        x, yv = rng.uniform(0, W), rng.uniform(60, 680)
        r = rng.uniform(30, 80)
        glow += rng.uniform(0.05, 0.16) * np.exp(-(((xx - x) ** 2 + (yy - yv) ** 2) / (2 * r * r)))
    warm = np.array([255, 196, 110], dtype=np.float32)
    img += glow[:, :, None] * warm * 0.55
    # masa: alt %58
    table_top = int(H * 0.36)
    plank_h = 150
    wood_a = np.array([120, 66, 38], dtype=np.float32)
    wood_b = np.array([96, 50, 28], dtype=np.float32)
    noise = np.random.default_rng(3).normal(0, 1, (H, W)).astype(np.float32)
    grain = np.zeros((H, W), dtype=np.float32)
    # lif: yatay uzamis gurultu
    small = np.random.default_rng(5).normal(0, 1, (H // 6 + 1, W // 60 + 1)).astype(np.float32)
    grain = np.array(Image.fromarray(small).resize((W, H), Image.BICUBIC))
    for i, y0 in enumerate(range(table_top, H, plank_h)):
        y1 = min(H, y0 + plank_h)
        base = wood_a if i % 2 == 0 else wood_b
        seg = base[None, None, :] * (1 + 0.06 * grain[y0:y1, :, None] + 0.015 * noise[y0:y1, :, None])
        img[y0:y1] = seg
        img[y0:y0 + 3] *= 0.55   # tahta araligi
        img[y0 + 3:y0 + 6] *= 1.12
    # masa kenari (on cizgi) ve isik
    img[table_top:table_top + 10] = np.array([150, 88, 52])
    img[table_top + 10:table_top + 16] *= 0.6
    light = np.exp(-(((xx - W * 0.5) / (W * 0.55)) ** 2 + ((yy - H * 0.55) / (H * 0.5)) ** 2))
    img[table_top:] *= (0.62 + 0.5 * light[table_top:, :, None])
    # vinyet
    v = 1 - 0.38 * (((xx - W / 2) / (W * 0.75)) ** 2 + ((yy - H / 2) / (H * 0.7)) ** 2)
    img *= np.clip(v, 0.45, 1)[:, :, None]
    out = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8))
    save(out, "bg_garden.png")


def rounded_rect(size, radius, fill=(255, 255, 255, 255), name=None):
    w, h = size
    img = Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))
    ImageDraw.Draw(img).rounded_rectangle([0, 0, w * SS - 1, h * SS - 1], radius * SS, fill=fill)
    img = img.resize((w, h), Image.LANCZOS)
    if name:
        save(img, name)
    return img


def make_ui():
    rounded_rect((128, 128), 40, name="ui_round.png")        # 9-dilim: kenar 48
    rounded_rect((128, 128), 64, name="ui_pill.png")
    # yumusak golge
    s = Image.new("RGBA", (160, 160), (0, 0, 0, 0))
    ImageDraw.Draw(s).rounded_rectangle([24, 24, 136, 136], 36, fill=(0, 0, 0, 160))
    save(s.filter(ImageFilter.GaussianBlur(10)), "ui_shadow.png")
    # daire
    c = Image.new("RGBA", (256 * SS, 256 * SS), (0, 0, 0, 0))
    ImageDraw.Draw(c).ellipse([0, 0, 256 * SS - 1, 256 * SS - 1], fill=(255, 255, 255, 255))
    save(c, "ui_circle.png", (256, 256))
    # yumusak nokta (parcacik / buhar / isik)
    yy, xx = np.mgrid[0:128, 0:128]
    a = np.exp(-(((xx - 63.5) ** 2 + (yy - 63.5) ** 2) / (2 * 26 ** 2)))
    arr = np.zeros((128, 128, 4), np.uint8)
    arr[..., :3] = 255
    arr[..., 3] = (a * 255).astype(np.uint8)
    save(Image.fromarray(arr), "fx_soft.png")
    # beyaz piksel (sivi katmani)
    save(Image.new("RGBA", (8, 8), (255, 255, 255, 255)), "px.png")
    # dikey yumusak serit (dokulen cay akintisi)
    arr = np.zeros((64, 16, 4), np.uint8)
    xs = np.linspace(-1, 1, 16)
    prof = np.clip(1 - xs ** 2, 0, 1) ** 0.6
    arr[..., :3] = 255
    arr[..., 3] = (prof[None, :] * 255).astype(np.uint8)
    save(Image.fromarray(arr), "fx_stream.png")
    # yildiz (kivilcim)
    st = Image.new("RGBA", (128 * SS, 128 * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(st)
    cx = cy = 64 * SS
    pts = []
    for k in range(8):
        r = 62 * SS if k % 2 == 0 else 14 * SS
        ang = math.pi / 4 * k - math.pi / 2
        pts.append((cx + r * math.cos(ang), cy + r * math.sin(ang)))
    d.polygon(pts, fill=(255, 255, 255, 255))
    save(st, "fx_sparkle.png", (128, 128))
    # buhar bulutu (gizli katman ortusu)
    rng = np.random.default_rng(11)
    W, H = 256, 128
    arr = np.zeros((H, W), np.float32)
    yy, xx = np.mgrid[0:H, 0:W]
    for _ in range(18):
        x, y, r = rng.uniform(20, W - 20), rng.uniform(25, H - 25), rng.uniform(18, 40)
        arr += np.exp(-(((xx - x) ** 2 + (yy - y) ** 2) / (2 * r * r)))
    arr = np.clip(arr / arr.max() * 1.6, 0, 1)
    out = np.zeros((H, W, 4), np.uint8)
    out[..., :3] = 255
    out[..., 3] = (arr * 255).astype(np.uint8)
    save(Image.fromarray(out), "fx_steam.png")


def icon_canvas():
    s = 128 * SS
    return Image.new("RGBA", (s, s), (0, 0, 0, 0)), s


def finish_icon(img, name):
    save(img, name, (128, 128))


def make_icons():
    W8 = 13 * SS
    white = (255, 255, 255, 255)
    # geri al
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.arc([22 * SS, 28 * SS, 108 * SS, 112 * SS], 200, 470, fill=white, width=W8)
    d.polygon([(10 * SS, 46 * SS), (46 * SS, 18 * SS), (52 * SS, 62 * SS)], fill=white)
    finish_icon(img, "ic_undo.png")
    # yeniden basla
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.arc([20 * SS, 20 * SS, 108 * SS, 108 * SS], 40, 330, fill=white, width=W8)
    d.polygon([(118 * SS, 30 * SS), (112 * SS, 72 * SS), (80 * SS, 44 * SS)], fill=white)
    finish_icon(img, "ic_restart.png")
    # ayarlar (disli)
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    cx = cy = 64 * SS
    for k in range(8):
        a = k * math.pi / 4
        d.line([(cx + 30 * SS * math.cos(a), cy + 30 * SS * math.sin(a)),
                (cx + 54 * SS * math.cos(a), cy + 54 * SS * math.sin(a))], fill=white, width=20 * SS)
    d.ellipse([cx - 42 * SS, cy - 42 * SS, cx + 42 * SS, cy + 42 * SS], fill=white)
    d.ellipse([cx - 18 * SS, cy - 18 * SS, cx + 18 * SS, cy + 18 * SS], fill=(0, 0, 0, 0))
    finish_icon(img, "ic_settings.png")
    # ev
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.polygon([(64 * SS, 14 * SS), (118 * SS, 62 * SS), (10 * SS, 62 * SS)], fill=white)
    d.rounded_rectangle([26 * SS, 56 * SS, 102 * SS, 114 * SS], 8 * SS, fill=white)
    d.rounded_rectangle([52 * SS, 78 * SS, 76 * SS, 114 * SS], 4 * SS, fill=(0, 0, 0, 0))
    finish_icon(img, "ic_home.png")
    # yildiz
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    pts = []
    for k in range(10):
        r = 60 * SS if k % 2 == 0 else 25 * SS
        a = -math.pi / 2 + k * math.pi / 5
        pts.append((64 * SS + r * math.cos(a), 68 * SS + r * math.sin(a)))
    d.polygon(pts, fill=white)
    finish_icon(img, "ic_star.png")
    # kilit
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.arc([34 * SS, 14 * SS, 94 * SS, 80 * SS], 180, 360, fill=white, width=W8)
    d.line([(34 * SS + W8 / 2, 47 * SS), (34 * SS + W8 / 2, 60 * SS)], fill=white, width=W8)
    d.line([(94 * SS - W8 / 2, 47 * SS), (94 * SS - W8 / 2, 60 * SS)], fill=white, width=W8)
    d.rounded_rectangle([20 * SS, 56 * SS, 108 * SS, 118 * SS], 14 * SS, fill=white)
    finish_icon(img, "ic_lock.png")
    # kapat X
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.line([(28 * SS, 28 * SS), (100 * SS, 100 * SS)], fill=white, width=16 * SS)
    d.line([(100 * SS, 28 * SS), (28 * SS, 100 * SS)], fill=white, width=16 * SS)
    finish_icon(img, "ic_close.png")
    # ses acik / kapali
    for name, on in (("ic_sound_on.png", True), ("ic_sound_off.png", False)):
        img, s = icon_canvas(); d = ImageDraw.Draw(img)
        d.polygon([(14 * SS, 46 * SS), (40 * SS, 46 * SS), (70 * SS, 18 * SS), (70 * SS, 110 * SS), (40 * SS, 82 * SS), (14 * SS, 82 * SS)], fill=white)
        if on:
            d.arc([56 * SS, 34 * SS, 100 * SS, 94 * SS], 300, 60, fill=white, width=10 * SS)
            d.arc([62 * SS, 16 * SS, 122 * SS, 112 * SS], 305, 55, fill=white, width=10 * SS)
        else:
            d.line([(84 * SS, 44 * SS), (120 * SS, 84 * SS)], fill=white, width=12 * SS)
            d.line([(120 * SS, 44 * SS), (84 * SS, 84 * SS)], fill=white, width=12 * SS)
        finish_icon(img, name)
    # ekstra bardak (+)
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    gp = glass_poly(80 * SS, 128 * SS)
    gp = [(x + 6 * SS, y) for x, y in gp]
    d.line(gp + [gp[0]], fill=white, width=8 * SS, joint="curve")
    d.ellipse([78 * SS, 70 * SS, 126 * SS, 118 * SS], fill=white)
    d.line([(102 * SS, 80 * SS), (102 * SS, 108 * SS)], fill=(0, 0, 0, 0), width=8 * SS)
    d.line([(88 * SS, 94 * SS), (116 * SS, 94 * SS)], fill=(0, 0, 0, 0), width=8 * SS)
    finish_icon(img, "ic_addglass.png")
    # oynat (ucgen)
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.polygon([(36 * SS, 18 * SS), (110 * SS, 64 * SS), (36 * SS, 110 * SS)], fill=white)
    finish_icon(img, "ic_play.png")
    # video (odullu reklam)
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.rounded_rectangle([8 * SS, 30 * SS, 86 * SS, 98 * SS], 14 * SS, fill=white)
    d.polygon([(90 * SS, 56 * SS), (120 * SS, 36 * SS), (120 * SS, 92 * SS), (90 * SS, 72 * SS)], fill=white)
    finish_icon(img, "ic_video.png")
    # tik
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.line([(20 * SS, 66 * SS), (52 * SS, 98 * SS), (110 * SS, 32 * SS)], fill=white, width=18 * SS, joint="curve")
    finish_icon(img, "ic_check.png")
    # titresim
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.rounded_rectangle([40 * SS, 14 * SS, 88 * SS, 114 * SS], 10 * SS, outline=white, width=10 * SS)
    for x in (18, 104):
        d.line([(x * SS, 40 * SS), (x * SS, 88 * SS)], fill=white, width=8 * SS)
    finish_icon(img, "ic_vibrate.png")
    # dil (dunya)
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.ellipse([12 * SS, 12 * SS, 116 * SS, 116 * SS], outline=white, width=9 * SS)
    d.ellipse([40 * SS, 12 * SS, 88 * SS, 116 * SS], outline=white, width=7 * SS)
    d.line([(14 * SS, 64 * SS), (114 * SS, 64 * SS)], fill=white, width=7 * SS)
    finish_icon(img, "ic_globe.png")
    # coin (tavsan kani cay damlasi -> "lira")
    img, s = icon_canvas(); d = ImageDraw.Draw(img)
    d.ellipse([8 * SS, 8 * SS, 120 * SS, 120 * SS], fill=white)
    finish_icon(img, "ic_coin_base.png")


def make_icon_app():
    """Uygulama simgesi 1024: kirmizi zemin, tabakta tavsan kani cay."""
    S = 1024
    W = S * 2
    img = Image.new("RGBA", (W, W), (0, 0, 0, 255))
    # zemin: sicak kirmizi radyal
    yy, xx = np.mgrid[0:W, 0:W]
    r = np.sqrt((xx - W * 0.5) ** 2 + (yy - W * 0.42) ** 2) / (W * 0.75)
    c0, c1 = np.array([214, 64, 44]), np.array([120, 22, 26])
    bg = c0 + (c1 - c0) * np.clip(r, 0, 1)[..., None]
    img = Image.fromarray(np.clip(bg, 0, 255).astype(np.uint8)).convert("RGBA")
    # tabak
    sau = Image.open(os.path.join(OUT, "saucer.png")).resize((int(W * 0.82), int(W * 0.82 * 90 / 300)), Image.LANCZOS)
    img.alpha_composite(sau, (int(W * 0.09), int(W * 0.70)))
    # bardak: sivi + cam
    gw, gh = int(W * 0.50), int(W * 0.50 * GH / GW)
    gx, gy = (W - gw) // 2, int(W * 0.79) - gh
    mask = Image.open(os.path.join(OUT, "glass_mask.png")).resize((gw, gh), Image.LANCZOS)
    liquid = Image.new("RGBA", (gw, gh), (0, 0, 0, 0))
    dl = ImageDraw.Draw(liquid)
    lvl = int(gh * 0.20)
    for k in range(gh - lvl):
        t = k / (gh - lvl)
        col = (int(196 - 70 * t), int(52 - 22 * t), int(26 - 8 * t), 255)
        dl.line([(0, lvl + k), (gw, lvl + k)], fill=col)
    # yuzey parlakligi
    dl.ellipse([gw * 0.12, lvl - gh * 0.02, gw * 0.88, lvl + gh * 0.03], fill=(236, 118, 66, 255))
    liquid.putalpha(Image.fromarray(np.minimum(np.array(liquid.split()[3]), np.array(mask.split()[3]))))
    img.alpha_composite(liquid, (gx, gy))
    glass = Image.open(os.path.join(OUT, "glass.png")).resize((gw, gh), Image.LANCZOS)
    img.alpha_composite(glass, (gx, gy))
    # buhar
    st = Image.open(os.path.join(OUT, "fx_steam.png")).resize((int(gw * 0.9), int(gw * 0.45)), Image.LANCZOS)
    a = np.array(st); a[..., 3] = (a[..., 3] * 0.35).astype(np.uint8)
    img.alpha_composite(Image.fromarray(a), (gx + int(gw * 0.05), gy - int(gw * 0.30)))
    img = img.convert("RGB").resize((S, S), Image.LANCZOS)
    img.save(os.path.join(OUT, "app_icon_1024.png"))
    print("yazildi app_icon_1024.png")


if __name__ == "__main__":
    make_glass()
    make_liquid_shade()
    make_saucer()
    make_ui()
    make_icons()
    make_background()
    make_icon_app()
