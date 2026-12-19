"""2.0 arayuz takimi 3 (panel, seritler, harita dugumleri): pembe zeminden kes, kirp, olcekle.
python3 ui3.py <kaynak_klasor> <Resources/Art>"""
import sys, numpy as np
from PIL import Image
from scipy import ndimage
src, art = sys.argv[1], sys.argv[2]

def key(path):
    arr = np.asarray(Image.open(path).convert("RGB")).astype(np.float32)
    bg = np.median(arr[:40, :40].reshape(-1, 3), 0)
    r, g, b = arr[..., 0], arr[..., 1], arr[..., 2]
    # magenta: R ve B yuksek, G dusuk
    m = np.clip((np.minimum(r, b) - g) / max(1.0, min(bg[0], bg[2]) - bg[1]), 0, 1.2)
    al = np.clip(1 - (m - 0.18) / 0.62, 0, 1)
    k = (1 - al)[..., None]
    rgb = (arr - k * bg) / np.maximum(al[..., None], 1e-3)
    return np.dstack([np.clip(rgb, 0, 255), al * 255])

def parts(arr, minfrac=0.002):
    H, W = arr.shape[:2]
    lab, n = ndimage.label(ndimage.binary_closing(arr[..., 3] > 40, iterations=6))
    objs = ndimage.find_objects(lab)
    sizes = ndimage.sum(np.ones_like(lab), lab, range(1, n + 1))
    out = []
    for i, sl in enumerate(objs):
        if sizes[i] < H * W * minfrac: continue
        piece = arr[sl].copy(); piece[..., 3] *= (lab[sl] == i + 1)
        out.append((sl[0].start, sl[1].start, piece))
    return out

def save(piece, name, width=None, height=None, pad=4):
    im = Image.fromarray(piece.astype(np.uint8), "RGBA")
    if width: im = im.resize((width, round(im.height * width / im.width)), Image.LANCZOS)
    if height: im = im.resize((round(im.width * height / im.height), height), Image.LANCZOS)
    c = Image.new("RGBA", (im.width + 2 * pad, im.height + 2 * pad), (0, 0, 0, 0)); c.paste(im, (pad, pad))
    c.save(f"{art}/{name}.png"); print(name, c.size)

# 1) panel: tek parca, 9 dilim icin 440 genislik
p = parts(key(f"{src}/panel.png"))
p.sort(key=lambda t: -t[2].shape[0] * t[2].shape[1])
save(p[0][2], "ui_panel", width=440)
# 2) seritler: yukaridan asagi kirmizi, yesil, ayrac, levha
s = sorted(parts(key(f"{src}/serit.png")), key=lambda t: t[0])
for (y, x, pc), nm, w in zip(s, ["ui_ribbon_red", "ui_ribbon_green", "ui_divider", "ui_plaque"], [760, 760, 640, 560]):
    save(pc, nm, width=w)
# 3) dugumler: okuma sirasi (satir, sutun)
d = parts(key(f"{src}/dugum.png"))
H = 2480
d.sort(key=lambda t: (round(t[0] / (H / 2.5)), t[1]))
f = 240 / d[0][2].shape[1]          # hepsi ayni olcek: krem dugum 240 px
for (y, x, pc), nm in zip(d, ["node_cream", "node_green", "node_gold", "node_red", "node_vhard", "node_locked"]):
    save(pc, nm, width=round(pc.shape[1] * f))
