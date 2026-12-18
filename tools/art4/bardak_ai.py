"""Yapay zeka bardak sayfasini (siyah zemin, 4 bardak) oyunun bardak profiline oturtur.
Siyah zeminden saydamlik: alfa = parlaklik, renk = rgb/alfa (altin yaldiz rengini korur).
Her satir COGlass profiline (art2.radius_at) yatayda esitlenir -> glass_mask ve Prof tablosu degismez.
python3 bardak_ai.py <bardaklar.png> <cikti_klasoru>"""
import sys, os
import numpy as np, cv2
from PIL import Image
from scipy.ndimage import median_filter, uniform_filter1d
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "art"))
import art2 as A
src, out = sys.argv[1], sys.argv[2]; os.makedirs(out, exist_ok=True)
im = np.asarray(Image.open(src).convert("RGB")).astype(np.float32) / 255
lum = im.max(2)
cols = (lum > 0.12).mean(0)
xs = np.where(cols > 0.01)[0]
segs = []; s = p = xs[0]
for x in xs[1:]:
    if x - p > 20: segs.append((s, p)); s = x
    p = x
segs.append((s, p))
NAMES = ["glass", "glass_gold", "glass_etched", "glass_frost"]
GW, GH = A.GW, A.GH
for (x0, x1), name in zip(segs, NAMES):
    pad = 30
    g = im[:, max(0, x0 - pad):x1 + pad]
    L = g.max(2)
    # siyah zemin gurultusu temizle, saydamlik
    a = np.clip((L - 0.09) / 0.78, 0, 1) ** 1.45      # sonuk yansimalar daha saydam, parlamalar kalir
    col = np.clip(g / np.maximum(a[..., None], 1e-3), 0, 1)
    col = np.where(a[..., None] > 0.02, col, 0)
    # silueti bul: her satirda kenar (a > esik)
    mask = a > 0.10
    rows = np.where(mask.any(1))[0]; top, bot = rows.min(), rows.max()
    h, w = a.shape; cx = (np.where(mask.any(0))[0].min() + np.where(mask.any(0))[0].max()) / 2
    rad = np.zeros(h)
    for y in range(top, bot + 1):
        xx = np.where(mask[y])[0]
        if len(xx): rad[y] = max(cx - xx.min(), xx.max() - cx)
    rad[top:bot + 1] = uniform_filter1d(median_filter(rad[top:bot + 1], 25), 15)
    # hedef: bardak tuvali, profil
    S = 2                                           # ust ornekleme
    TW, TH = GW * S, GH * S
    tt, tb = A.TOP * S, A.BOT * S; half = A.HALF * S; tcx = TW / 2
    mapx = np.zeros((TH, TW), np.float32); mapy = np.zeros((TH, TW), np.float32)
    for yt in range(TH):
        t = (tb - yt) / (tb - tt)
        ys = bot - t * (bot - top)
        ysi = int(np.clip(round(ys), top, bot))
        rt = A.radius_at(min(max(t, 0), 1)) * half
        rs = rad[ysi] if rad[ysi] > 5 else 1
        mapy[yt, :] = ys
        mapx[yt, :] = cx + (np.arange(TW) - tcx) * (rs / max(rt, 1))
    rgba = np.dstack([col, a]).astype(np.float32)
    # premultiplied ile ornekle (kenarda renk kanamasi olmasin)
    pm = rgba.copy(); pm[..., :3] *= pm[..., 3:4]
    w2 = cv2.remap(pm, mapx, mapy, cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    w2 = np.clip(w2, 0, 1)
    al = w2[..., 3:4]; c = np.where(al > 1e-3, w2[..., :3] / np.maximum(al, 1e-3), 0)
    res = np.dstack([np.clip(c, 0, 1), al[..., 0]])
    img = Image.fromarray((res * 255).astype(np.uint8), "RGBA").resize((GW, GH), Image.LANCZOS)
    img.save(os.path.join(out, name + ".png"))
    print(name, "kaynak", (x0, x1), "yukseklik", bot - top, "->", img.size)
