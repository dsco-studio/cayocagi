"""Unity'deki sivi cizimini taklit eden onizleme: katmanlar, yuzey elipsi, cam ve tabak."""
import math, sys
import numpy as np
from PIL import Image, ImageDraw
from art2 import radius_at, GW, GH, TOP, BOT, BASE, HALF, INSET, R

PAL = {
    1: (0xF2, 0xB8, 0x3A),  # acik cay (bal sarisi)
    2: (0xC8, 0x34, 0x1C),  # tavsan kani
    3: (0x6A, 0x22, 0x0E),  # demli
    4: (0xEC, 0x5B, 0x86),  # elma
    5: (0xC6, 0xD2, 0x4A),  # ihlamur
    6: (0x4F, 0xA8, 0x6A),  # adacayi
    7: (0xA3, 0x1D, 0x52),  # kusburnu
    8: (0xF4, 0xE7, 0xCF),  # sahlep
    9: (0x3E, 0x6E, 0xDB),  # mavi cicek
    10: (0x77, 0x42, 0xB8),  # bogurtlen
    11: (0xF5, 0x83, 0x1F),  # portakal
    12: (0xBF, 0xE6, 0xF5),  # su
}


def shade(nx):
    """Sivi govde isigi: silindir, arkadan gelen isik (kenar koyu), sol ustte yumusak parlama."""
    a = np.clip(np.abs(nx), 0, 1)
    body = 0.50 + 0.42 * np.sqrt(np.clip(1 - a ** 2, 0, 1)) ** 0.8
    body *= 1 - 0.38 * np.clip((a - 0.78) / 0.22, 0, 1) ** 1.4
    body += 0.10 * np.exp(-((nx - 0.55) / 0.25) ** 2)          # sagda arkadan gelen isik
    hl = np.exp(-((nx + 0.40) / 0.10) ** 2) * 0.14
    return np.clip(body + hl, 0, 1.0)


LIQ_BOT = BOT - BASE
FILL_TOP_T = 0.90
UNIT_PX = (LIQ_BOT - (BOT - FILL_TOP_T * (BOT - TOP))) / 4.0


def draw_liquid(units, W=GW, H=GH):
    img = np.zeros((H, W, 4), np.float32)
    cx = W / 2
    xs = np.arange(W, dtype=np.float32)
    y = LIQ_BOT
    n = len(units)
    for i, u in enumerate(units):
        c = np.array(PAL[u], np.float32) / 255
        y0, y1 = y - UNIT_PX, y
        for py in range(int(math.floor(y0)), int(math.ceil(y1))):
            if py < 0 or py >= H:
                continue
            t = (BOT - py) / (BOT - TOP)
            rr = radius_at(t) * HALF - INSET
            nx = (xs - cx) / rr
            m = np.clip(rr - np.abs(xs - cx) + 0.5, 0, 1)
            v = shade(nx)
            k = (py - y0) / UNIT_PX                      # 0 ust .. 1 alt
            v = v * (1.06 - 0.12 * k) if i < n - 1 or True else v
            v = np.minimum(v, 1.0)
            rgb = c[None, :] * v[:, None]
            # katman siniri: ince koyu cizgi
            if py - y0 < 1.6 * R and i > 0 or False:
                pass
            img[py, :, :3] = img[py, :, :3] * (1 - m[:, None]) + rgb * m[:, None]
            img[py, :, 3] = np.maximum(img[py, :, 3], m)
        y = y0
    # yuzey elipsi (en ustte)
    if n:
        c = np.array(PAL[units[-1]], np.float32) / 255
        t = (BOT - y) / (BOT - TOP)
        rr = radius_at(t) * HALF - INSET
        ey = 5.5 * R
        ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        d = ImageDraw.Draw(ov)
        top_c = tuple(int(255 * min(1, v)) for v in (c * 0.78 + 0.22 * 1.0)) + (255,)
        d.ellipse([cx - rr, y - ey, cx + rr, y + ey], fill=top_c)
        d.arc([cx - rr, y - ey, cx + rr, y + ey], 0, 180, fill=tuple(int(255 * v) for v in c * 0.85) + (255,), width=int(1.5 * R))
        o = np.asarray(ov, np.float32) / 255
        aa = o[..., 3:4]
        img[..., :3] = img[..., :3] * (1 - aa) + o[..., :3] * aa
        img[..., 3] = np.maximum(img[..., 3], o[..., 3])
    return Image.fromarray((np.clip(img, 0, 1) * 255).astype(np.uint8), "RGBA")


def board(glasses, scale=0.5, out="/tmp/preview2.png"):
    glass = Image.open("out/glass.png")
    saucer = Image.open("out/saucer.png")
    bg = Image.open("out/bg_garden.png").convert("RGBA").resize((1080 * R // 2 * 2, 1920 * R // 2 * 2))
    bg = bg.crop((0, 1100, bg.width, 1100 + 1100))
    n = len(glasses)
    sp = int(GW * 1.25)
    x0 = (bg.width - sp * (n - 1)) // 2
    for i, units in enumerate(glasses):
        cx = x0 + i * sp
        top = 200
        s = saucer.resize((int(saucer.width * 0.82), int(saucer.height * 0.82)), Image.LANCZOS)
        bg.alpha_composite(s, (cx - s.width // 2, top + GH - int(s.height * 0.45)))
        liq = draw_liquid(units)
        bg.alpha_composite(liq, (cx - GW // 2, top))
        bg.alpha_composite(glass, (cx - GW // 2, top))
    bg = bg.resize((int(bg.width * scale), int(bg.height * scale)), Image.LANCZOS)
    bg.save(out)
    print(out, bg.size)


if __name__ == "__main__":
    board([[3, 7, 7, 12], [1, 2, 4], [6, 5, 9, 10], [8, 11], []])
