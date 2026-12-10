"""Cay Ocagi v1.2 ikonlari (beyaz siluet 128x128, oyunda koddan renklenir).
  ic_share  : kutudan yukari ok (paylas)
  ic_book   : acik defter + kucuk cay yapragi (Cay Defteri)
  ic_stats  : yukselen cubuk grafik (istatistikler)
  ic_motion : hareket izleri olan daire (hareketi azalt)
Calistir: python3 v12_icons.py [cikti_klasoru]
"""
import os, sys, math
from PIL import Image, ImageDraw

SS = 8
OUT = sys.argv[1] if len(sys.argv) > 1 else "out"
W = (255, 255, 255, 255); C = (0, 0, 0, 0)

def canvas():
    return Image.new("RGBA", (128 * SS, 128 * SS), C)

def P(x, y): return (x * SS, y * SS)

def cap(d, pts, w):
    d.line([P(*p) for p in pts], fill=W, width=int(w * SS), joint="curve")
    r = w * SS / 2
    for x, y in (pts[0], pts[-1]):
        d.ellipse([x * SS - r, y * SS - r, x * SS + r, y * SS + r], fill=W)

def save(img, name):
    os.makedirs(OUT, exist_ok=True)
    img.resize((128, 128), Image.LANCZOS).save(os.path.join(OUT, name))
    print("yazildi", name)

def share():
    img = canvas(); d = ImageDraw.Draw(img)
    # acik ustlu kutu
    cap(d, [(40, 54), (26, 54), (26, 116), (102, 116), (102, 54), (88, 54)], 10)
    # ok
    cap(d, [(64, 82), (64, 12)], 10)
    cap(d, [(42, 34), (64, 12), (86, 34)], 10)
    save(img, "ic_share.png")

def book():
    img = canvas(); d = ImageDraw.Draw(img)
    # iki sayfa (hafif kavisli), ortada sirt
    for sx in (-1, 1):
        pts = []
        for k in range(21):
            t = k / 20
            x = 64 + sx * (6 + t * 52)
            y = 30 - 8 * math.sin(t * math.pi) + 4 * t
            pts.append((x, y))
        bottom = [(64 + sx * (6 + (1 - k / 20) * 52), 104 - 6 * math.sin((1 - k / 20) * math.pi) + 4 * (1 - k / 20)) for k in range(21)]
        d.polygon([P(*p) for p in pts + bottom], fill=W)
    d.rectangle([P(61, 26), P(67, 108)], fill=C)
    # sayfa satirlari (bosluk)
    for i, y in enumerate((48, 62, 76)):
        d.line([P(20, y + 2), P(52, y - 2)], fill=C, width=4 * SS)
    # sag sayfada cay yapragi kesigi
    leaf = []
    for k in range(41):
        t = k / 40 * math.pi * 2
        leaf.append((88 + 14 * math.cos(t) * 0.55, 64 + 20 * math.sin(t)))
    lp = [(x - 88, y - 64) for x, y in leaf]
    a = math.radians(35)
    lp = [(88 + x * math.cos(a) - y * math.sin(a), 66 + x * math.sin(a) + y * math.cos(a)) for x, y in lp]
    d.polygon([P(*p) for p in lp], fill=C)
    d.line([P(80, 78), P(96, 54)], fill=W, width=3 * SS)
    save(img, "ic_book.png")

def stats():
    img = canvas(); d = ImageDraw.Draw(img)
    for i, h in enumerate((36, 58, 82)):
        x = 22 + i * 32
        d.rounded_rectangle([P(x, 112 - h), P(x + 22, 112)], 6 * SS, fill=W)
    cap(d, [(20, 52), (52, 34), (76, 42), (108, 16)], 7)
    cap(d, [(92, 14), (108, 16), (106, 32)], 7)
    save(img, "ic_stats.png")

def motion():
    img = canvas(); d = ImageDraw.Draw(img)
    d.ellipse([P(58, 34), P(118, 94)], fill=W)
    for i, (y, l) in enumerate(((46, 30), (64, 40), (82, 30))):
        cap(d, [(50 - l, y), (46, y)], 8)
    save(img, "ic_motion.png")

if __name__ == "__main__":
    share(); book(); stats(); motion()
