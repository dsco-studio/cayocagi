# -*- coding: utf-8 -*-
"""Cay Ocagi v1.2 - "Caycı Usta" maskotu (ozgun karakter, tamamen koddan cizilir).
Biyikli, yelekli, guler yuzlu bir cayci; elinde iki ince belli bardakli tepsi.
5 ruh hali: smile, talk, wink, proud, think  ->  out/usta_<ruh>.png (512x512, seffaf).
Calistir: python3 usta.py [cikti_klasoru]
"""
import math, os, sys
from PIL import Image, ImageDraw, ImageFilter, ImageChops

S = 4                      # supersampling
W = 512
OUT = sys.argv[1] if len(sys.argv) > 1 else "out"

INK = (52, 30, 22, 255)            # cizgi
SKIN = (240, 186, 142, 255)
SKIN_SH = (218, 150, 110, 255)
SKIN_HI = (250, 206, 168, 255)
CHEEK = (232, 120, 100, 110)
HAIR = (66, 52, 46, 255)
HAIR_GREY = (150, 140, 134, 255)
STACHE = (58, 44, 38, 255)
STACHE_HI = (96, 78, 68, 255)
SHIRT = (247, 240, 226, 255)
SHIRT_SH = (220, 208, 188, 255)
VEST = (128, 36, 46, 255)
VEST_SH = (96, 24, 34, 255)
GOLD = (232, 182, 76, 255)
GOLD_SH = (184, 132, 44, 255)
TRAY = (214, 214, 222, 255)
TRAY_SH = (160, 160, 172, 255)
TEA = (176, 44, 26, 255)
TEA_HI = (214, 92, 52, 255)
GLASS = (236, 244, 250, 150)
MOUTH = (120, 30, 34, 255)
TONGUE = (222, 104, 100, 255)
WHITE = (255, 255, 255, 255)
LW = 6                              # cizgi kalinligi (512 olceginde)


def P(x, y):
    return (x * S, y * S)


def layer():
    return Image.new("RGBA", (W * S, W * S), (0, 0, 0, 0))


def bez(p0, p1, p2, p3, n=40):
    pts = []
    for k in range(n + 1):
        t = k / n
        a = (1 - t) ** 3; b = 3 * (1 - t) ** 2 * t; c = 3 * (1 - t) * t * t; d = t ** 3
        pts.append((a * p0[0] + b * p1[0] + c * p2[0] + d * p3[0], a * p0[1] + b * p1[1] + c * p2[1] + d * p3[1]))
    return pts


def poly(d, pts, fill, outline=INK, lw=LW):
    sp = [P(x, y) for x, y in pts]
    d.polygon(sp, fill=fill)
    if outline is not None:
        d.line(sp + [sp[0]], fill=outline, width=int(lw * S), joint="curve")
        r = lw * S / 2
        for x, y in sp[::6]:
            d.ellipse([x - r, y - r, x + r, y + r], fill=outline)


def ell(d, cx, cy, rx, ry, fill, outline=INK, lw=LW):
    box = [P(cx - rx, cy - ry), P(cx + rx, cy + ry)]
    d.ellipse(box, fill=fill, outline=outline, width=int(lw * S) if outline else 0)


def stroke(d, pts, col=INK, lw=LW):
    sp = [P(x, y) for x, y in pts]
    d.line(sp, fill=col, width=int(lw * S), joint="curve")
    r = lw * S / 2
    for x, y in (sp[0], sp[-1]):
        d.ellipse([x - r, y - r, x + r, y + r], fill=col)


def mask_of(img):
    return img.split()[3]


def clip_paste(base, shape_mask, art):
    """art katmanini yalnizca shape_mask icinde base'e bindir"""
    a = ImageChops.multiply(mask_of(art), shape_mask)
    art.putalpha(a)
    base.alpha_composite(art)


# ---------------------------------------------------------------- parcalar

def body(img):
    d = ImageDraw.Draw(img)
    # omuzlar / gomlek
    sh = [(58, 520), (70, 440), (110, 402), (180, 382), (256, 378), (332, 382), (402, 402), (442, 440), (454, 520)]
    poly(d, sh, SHIRT)
    # yelek (iki yaka, ortada V acikligi)
    left = [(64, 520), (76, 446), (114, 408), (184, 388), (222, 384), (246, 470), (250, 520)]
    right = [(448, 520), (436, 446), (398, 408), (328, 388), (290, 384), (266, 470), (262, 520)]
    poly(d, left, VEST)
    poly(d, right, VEST)
    # yelek golgesi (dis kenarlar)
    sl = layer(); ds = ImageDraw.Draw(sl)
    ds.polygon([P(60, 520), P(72, 446), P(112, 408), P(130, 404), P(104, 450), P(96, 520)], fill=VEST_SH)
    ds.polygon([P(452, 520), P(440, 446), P(400, 408), P(382, 404), P(408, 450), P(416, 520)], fill=VEST_SH)
    m = layer(); dm = ImageDraw.Draw(m)
    dm.polygon([P(x, y) for x, y in left], fill=WHITE); dm.polygon([P(x, y) for x, y in right], fill=WHITE)
    clip_paste(img, mask_of(m), sl)
    d = ImageDraw.Draw(img)
    # yaka cizgileri tekrar (golgenin ustunde)
    stroke(d, [(222, 384), (246, 470), (250, 520)])
    stroke(d, [(290, 384), (266, 470), (262, 520)])
    # gomlek yakasi
    poly(d, [(206, 372), (256, 404), (236, 430), (196, 392)], SHIRT)
    poly(d, [(306, 372), (256, 404), (276, 430), (316, 392)], SHIRT)
    # altin dugmeler
    for y in (452, 494):
        ell(d, 236, y, 9, 9, GOLD, INK, 4)
        ell(d, 233, y - 3, 3, 3, (255, 236, 180, 255), None)
    # gogus cebi ve altin zincir
    stroke(d, [(320, 450), (372, 446)], INK, 5)
    stroke(d, [(300, 470), (318, 486), (340, 490), (360, 482)], GOLD_SH, 5)


def neck(img):
    d = ImageDraw.Draw(img)
    poly(d, [(222, 318), (290, 318), (296, 388), (256, 402), (216, 388)], SKIN)
    sl = layer(); ds = ImageDraw.Draw(sl)
    ds.polygon([P(216, 318), P(296, 318), P(296, 352), P(256, 362), P(216, 352)], fill=SKIN_SH)
    m = layer(); dm = ImageDraw.Draw(m)
    dm.polygon([P(222, 318), P(290, 318), P(296, 388), P(256, 402), P(216, 388)], fill=WHITE)
    clip_paste(img, mask_of(m), sl)


def head(img):
    d = ImageDraw.Draw(img)
    # kulaklar
    for sx in (-1, 1):
        cx = 256 + sx * 106
        ell(d, cx, 250, 22, 30, SKIN)
        stroke(d, [(cx + sx * -2, 238), (cx + sx * 8, 248), (cx + sx * -2, 262)], SKIN_SH, 5)
    # yuz: hafif armut, cene genis
    face = []
    for k in range(120):
        a = k / 120 * 2 * math.pi
        rx = 104 + 6 * max(0.0, math.sin(a))           # alt yari biraz genis
        ry = 118
        face.append((256 + rx * math.cos(a), 236 + ry * math.sin(a) * (1.0 if math.sin(a) < 0 else 1.02)))
    fm = layer(); ImageDraw.Draw(fm).polygon([P(x, y) for x, y in face], fill=WHITE)
    fmask = mask_of(fm)
    sk = layer(); ImageDraw.Draw(sk).polygon([P(x, y) for x, y in face], fill=SKIN)
    img.alpha_composite(sk)
    # golge (sol-alt) ve isik (sag-ust)
    sh = layer(); ImageDraw.Draw(sh).ellipse([P(140, 110), P(372, 362)], fill=SKIN_SH)
    hole = layer(); ImageDraw.Draw(hole).ellipse([P(166, 96), P(390, 346)], fill=WHITE)
    sh.putalpha(ImageChops.subtract(mask_of(sh), mask_of(hole)))
    sh = sh.filter(ImageFilter.GaussianBlur(6 * S))
    clip_paste(img, fmask, sh)
    hi = layer(); ImageDraw.Draw(hi).ellipse([P(270, 140), P(334, 190)], fill=SKIN_HI)
    hi = hi.filter(ImageFilter.GaussianBlur(10 * S))
    clip_paste(img, fmask, hi)
    d = ImageDraw.Draw(img)
    sp = [P(x, y) for x, y in face]
    d.line(sp + [sp[0]], fill=INK, width=int(LW * S), joint="curve")
    return fmask


def hair(img, fmask):
    # sac: tepede dolgun, alinda yumusak sac cizgisi, sakaklarda kir
    shape = (bez((146, 262), (130, 150), (196, 94), (256, 96))
             + bez((256, 96), (316, 94), (382, 150), (366, 262))
             + bez((366, 262), (360, 236), (354, 214), (338, 196))
             + bez((338, 196), (312, 170), (286, 162), (256, 168))
             + bez((256, 168), (226, 162), (200, 170), (174, 196))
             + bez((174, 196), (158, 214), (152, 236), (146, 262)))
    hm = layer(); ImageDraw.Draw(hm).polygon([P(x, y) for x, y in shape], fill=WHITE)
    hmask = mask_of(hm)
    base = layer(); ImageDraw.Draw(base).polygon([P(x, y) for x, y in shape], fill=HAIR)
    img.alpha_composite(base)
    # kir sakaklar (alt yanlar)
    gr = layer(); dg = ImageDraw.Draw(gr)
    dg.ellipse([P(126, 196), P(184, 290)], fill=HAIR_GREY)
    dg.ellipse([P(328, 196), P(386, 290)], fill=HAIR_GREY)
    gr = gr.filter(ImageFilter.GaussianBlur(5 * S))
    clip_paste(img, hmask, gr)
    # parlama
    sh = layer(); ds = ImageDraw.Draw(sh)
    ds.line([P(x, y) for x, y in bez((210, 122), (236, 110), (270, 108), (298, 118))], fill=(120, 102, 94, 255), width=int(7 * S))
    sh = sh.filter(ImageFilter.GaussianBlur(2 * S))
    clip_paste(img, hmask, sh)
    d = ImageDraw.Draw(img)
    sp = [P(x, y) for x, y in shape]
    d.line(sp + [sp[0]], fill=INK, width=int(LW * S), joint="curve")
    # birkac tel
    stroke(d, bez((214, 176), (226, 158), (240, 150), (252, 148)), (40, 30, 26, 255), 3)
    stroke(d, bez((300, 176), (288, 158), (274, 150), (262, 148)), (40, 30, 26, 255), 3)


def brows(img, mood):
    d = ImageDraw.Draw(img)
    for sx in (-1, 1):
        cx = 256 + sx * 44
        lift = 0
        tilt = 0
        if mood == "think" and sx == 1: lift = -10; tilt = 6
        if mood == "proud": lift = -4
        if mood == "talk": lift = -6
        if mood == "wink" and sx == -1: lift = 4
        pts = bez((cx - sx * 26, 196 + lift + tilt * sx * -0.0), (cx - sx * 10, 182 + lift), (cx + sx * 10, 182 + lift - tilt), (cx + sx * 28, 194 + lift - tilt))
        # kalin kas: ust ve alt kenari dolu
        top = pts
        bot = [(x, y + 9) for x, y in reversed(pts)]
        poly(d, top + bot, HAIR, INK, 3)


def eyes(img, mood):
    d = ImageDraw.Draw(img)
    for sx in (-1, 1):
        cx, cy = 256 + sx * 42, 226
        closed = (mood == "proud") or (mood == "wink" and sx == 1)
        if closed:
            # mutlu kapali goz: yukari kavis
            stroke(d, bez((cx - 18, cy + 4), (cx - 8, cy - 12), (cx + 8, cy - 12), (cx + 18, cy + 4)), INK, 6)
            continue
        ry = 17 if mood != "think" else 15
        ell(d, cx, cy, 13, ry, INK, None)
        ox, oy = (4, -7) if mood != "think" else (6, -10)
        ell(d, cx + ox, cy + oy, 5, 5, WHITE, None)
        ell(d, cx - 4, cy + 7, 2.2, 2.2, (255, 255, 255, 200), None)


def cheeks(img):
    c = layer(); d = ImageDraw.Draw(c)
    d.ellipse([P(172, 262), P(222, 292)], fill=CHEEK)
    d.ellipse([P(290, 262), P(340, 292)], fill=CHEEK)
    c = c.filter(ImageFilter.GaussianBlur(5 * S))
    img.alpha_composite(c)


def nose(img):
    d = ImageDraw.Draw(img)
    ell(d, 256, 266, 22, 19, SKIN_SH, INK, 5)
    ell(d, 262, 259, 8, 6, SKIN_HI, None)


def mouth(img, mood):
    d = ImageDraw.Draw(img)
    cy = 318
    if mood == "talk":
        pts = bez((228, cy - 2), (236, cy + 34), (276, cy + 34), (284, cy - 2)) + [(256, cy - 6)]
        poly(d, pts, MOUTH, INK, 5)
        ell(d, 256, cy + 18, 15, 7, TONGUE, None)
    elif mood == "think":
        stroke(d, bez((244, cy + 8), (252, cy + 4), (262, cy + 6), (272, cy + 2)), INK, 5)
    elif mood == "proud":
        pts = bez((214, cy - 6), (226, cy + 40), (286, cy + 40), (298, cy - 6)) + [(256, cy - 2)]
        poly(d, pts, MOUTH, INK, 5)
        # ust dis sirasi
        poly(d, bez((222, cy - 2), (236, cy + 10), (276, cy + 10), (290, cy - 2)) + [(256, cy - 4)], WHITE, None)
        ell(d, 256, cy + 25, 18, 7, TONGUE, None)
    else:  # smile, wink
        stroke(d, bez((222, cy), (236, cy + 22), (276, cy + 22), (290, cy)), INK, 6)
        stroke(d, [(218, cy - 4), (224, cy + 2)], INK, 5)
        stroke(d, [(294, cy - 4), (288, cy + 2)], INK, 5)


def mustache(img, mood):
    d = ImageDraw.Draw(img)
    lift = -4 if mood in ("smile", "wink", "proud") else 0
    for sx in (-1, 1):
        # bir yarim: burnun altindan disa, ucu yukari kivrik
        def X(x): return 256 + sx * x
        pts = (bez((X(0), 286), (X(30), 278), (X(62), 284), (X(84), 300 + lift))
               + bez((X(84), 300 + lift), (X(100), 310 + lift), (X(112), 296 + lift), (X(106), 280 + lift))
               + bez((X(106), 280 + lift), (X(118), 300 + lift), (X(108), 322 + lift), (X(82), 320 + lift))
               + bez((X(82), 320 + lift), (X(56), 318), (X(24), 306), (X(0), 304)))
        poly(d, pts, STACHE, INK, 5)
        # parlama
        stroke(d, bez((X(14), 292), (X(36), 288), (X(58), 292), (X(76), 302 + lift)), STACHE_HI, 4)


def arm(img):
    d = ImageDraw.Draw(img)
    # kol (sivali gomlek kolu) omuzun arkasindan yukari; el tepsiyi tasir
    poly(d, [(398, 470), (450, 470), (456, 380), (436, 366), (414, 380)], SHIRT)
    poly(d, [(410, 384), (458, 382), (460, 400), (408, 402)], SHIRT_SH)   # sivanmis kol
    poly(d, [(418, 370), (452, 368), (454, 382), (416, 384)], SKIN)       # bilek
    ell(d, 434, 352, 24, 19, SKIN)                # el


def tray(img):
    d = ImageDraw.Draw(img)
    stroke(d, bez((416, 346), (424, 338), (440, 338), (452, 344)), SKIN_SH, 4)
    # tepsi
    ell(d, 430, 322, 74, 15, TRAY_SH)
    ell(d, 430, 316, 74, 14, TRAY)
    stroke(d, bez((372, 314), (400, 306), (460, 306), (488, 314)), (240, 240, 246, 255), 3)
    # iki ince belli cay bardagi + kucuk tabaklar
    for gx in (402, 456):
        ell(d, gx, 312, 20, 5, (236, 236, 236, 255), INK, 3)
        # bardak siluet (ince bel)
        prof = [(0.0, 0.62), (0.2, 0.74), (0.45, 0.54), (0.7, 0.78), (1.0, 0.98)]
        h, half = 56, 15
        rpts, lpts = [], []
        for k in range(30):
            t = k / 29
            # dogrusal ara degerleme
            for i in range(len(prof) - 1):
                if prof[i][0] <= t <= prof[i + 1][0]:
                    u = (t - prof[i][0]) / (prof[i + 1][0] - prof[i][0])
                    r = prof[i][1] + (prof[i + 1][1] - prof[i][1]) * (0.5 - 0.5 * math.cos(u * math.pi))
                    break
            y = 310 - t * h
            rpts.append((gx + r * half, y)); lpts.append((gx - r * half, y))
        outline = rpts + lpts[::-1]
        # cay (ustten 8 px bosluk)
        tl = layer(); ImageDraw.Draw(tl).polygon([P(x, y) for x, y in outline], fill=TEA)
        cut = layer(); ImageDraw.Draw(cut).rectangle([P(gx - 30, 310 - h - 2), P(gx + 30, 310 - h + 9)], fill=WHITE)
        tl.putalpha(ImageChops.subtract(mask_of(tl), mask_of(cut)))
        img.alpha_composite(tl)
        hl = layer(); ImageDraw.Draw(hl).polygon([P(gx - 4, 300), P(gx + 2, 300), P(gx + 8, 262), P(gx + 3, 262)], fill=TEA_HI)
        img.alpha_composite(hl)
        d = ImageDraw.Draw(img)
        sp = [P(x, y) for x, y in outline]
        d.line(sp, fill=INK, width=int(4 * S), joint="curve")
        stroke(d, [(gx - 15, 310 - h), (gx + 15, 310 - h)], INK, 4)
        # parilti
        stroke(d, [(gx + 9, 272), (gx + 11, 260)], (255, 255, 255, 220), 3)
    # buhar
    for gx in (402, 456):
        s = layer(); ds = ImageDraw.Draw(s)
        pts = [P(gx + math.sin(t / 10 * 3.0) * 5, 250 - t * 3.2) for t in range(11)]
        ds.line(pts, fill=(255, 255, 255, 150), width=int(5 * S), joint="curve")
        s = s.filter(ImageFilter.GaussianBlur(2 * S))
        img.alpha_composite(s)


def think_bubble(img):
    d = ImageDraw.Draw(img)
    for (x, y, r) in ((118, 150, 9), (94, 120, 13), (70, 82, 20)):
        ell(d, x, y, r, r, WHITE, INK, 4)


def render(mood):
    img = layer()
    arm(img)
    body(img)
    neck(img)
    fmask = head(img)
    hair(img, fmask)
    cheeks(img)
    brows(img, mood)
    eyes(img, mood)
    nose(img)
    mouth(img, mood)
    mustache(img, mood)
    tray(img)
    if mood == "think":
        think_bubble(img)
    out = img.resize((W, W), Image.LANCZOS)
    os.makedirs(OUT, exist_ok=True)
    out.save(os.path.join(OUT, "usta_%s.png" % mood))
    return out


if __name__ == "__main__":
    for m in ("smile", "talk", "wink", "proud", "think"):
        render(m)
        print("yazildi usta_%s.png" % m)
