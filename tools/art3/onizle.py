"""Unity dogrusal renk uzayi karisimiyla bardak onizlemesi."""
import sys, numpy as np
from PIL import Image
G = sys.argv[1]; ART = "/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/"
def lin(c): c = c / 255.0; return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
def srgb(l): l = np.clip(l, 0, 1); return np.where(l <= 0.0031308, l * 12.92, 1.055 * l ** (1 / 2.4) - 0.055) * 255
bg = Image.open(sys.argv[3] if len(sys.argv) > 3 and sys.argv[3] else ART + "bg_garden.png").convert("RGB")
W, H = 1840, 1100
bg = bg.resize((W, int(bg.height * W / bg.width))).crop((0, 600, W, 600 + H))
canvas = lin(np.asarray(bg, np.float32))
def blend(img, x, y, tint=(1, 1, 1, 1)):
    a = np.asarray(img, np.float32); h, w = a.shape[:2]
    src = lin(a[..., :3]) * np.array(tint[:3]); al = a[..., 3:] / 255 * tint[3]
    reg = canvas[y:y + h, x:x + w]; canvas[y:y + h, x:x + w] = src * al + reg * (1 - al)
glass = Image.open(G + "/glass.png").convert("RGBA")
mask = np.asarray(Image.open(ART + "glass_mask.png").convert("RGBA"))[..., 3] / 255
sauc = Image.open(sys.argv[2] if len(sys.argv) > 2 and sys.argv[2] != "-" else ART + "saucer.png").convert("RGBA")
COL = {1: 0xF5C542, 2: 0xC8341C, 3: 0x4A2412, 6: 0x4FA86A, 9: 0x2F7BE6, 4: 0xF58FB0}
def band_profile(w):
    out = np.zeros(w)
    for x in range(w):
        nx = ((x + 0.5) / w - 0.5) * 2 * 1.0
        a = min(1, abs(nx)); body = 0.50 + 0.42 * (max(0, 1 - a * a) ** 0.5) ** 0.8
        body *= 1 - 0.38 * max(0, min(1, (a - 0.78) / 0.22)) ** 1.4
        body += 0.10 * np.exp(-((nx - 0.55) / 0.25) ** 2) + 0.14 * np.exp(-((nx + 0.40) / 0.10) ** 2)
        out[x] = min(1, body)
    return out
def liquid(layers):
    h, w = mask.shape; img = np.zeros((h, w, 4), np.float32)
    ys = np.where(mask.max(1) > 0.5)[0]; ytop, ybot = ys.min(), ys.max()
    unit = (ybot - ytop) * 0.9 / 4
    for row in range(h):
        k = int((ybot - row) // unit)
        if row > ybot or k >= len(layers) or k < 0: continue
        xs = np.where(mask[row] > 0.01)[0]
        if len(xs) == 0: continue
        prof = band_profile(xs[-1] - xs[0] + 1)
        c = np.array([(COL[layers[k]] >> s) & 255 for s in (16, 8, 0)], np.float32)
        img[row, xs[0]:xs[-1] + 1, :3] = c * prof[:, None]
        img[row, xs[0]:xs[-1] + 1, 3] = mask[row, xs[0]:xs[-1] + 1] * 255
    return Image.fromarray(img.clip(0, 255).astype(np.uint8), "RGBA")
for i, layers in enumerate([[2, 1, 3, 6], [9, 2], [], [4, 1, 1]]):
    x = 30 + i * 440; y = 60
    s = sauc.resize((460, int(sauc.height * 460 / sauc.width)))
    blend(s, x - 10, y + 790)
    blend(Image.open(ART + "glass_mask.png").convert("RGBA"), x, y, (1, .97, .9, float(sys.argv[4]) if len(sys.argv) > 4 else 0.24))
    blend(liquid(layers), x, y)
    blend(glass, x, y)
Image.fromarray(srgb(canvas).astype(np.uint8)).save(G + "/onizleme.jpg", quality=90)
print("ok")
