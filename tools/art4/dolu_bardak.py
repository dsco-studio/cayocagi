"""Kazanma/ana sayfa 'dolu cay bardagi' gorselleri (win_cup*, hero_cup*): yeni yapay zeka bardagi + demli cay + buhar.
Eski tuval ve icerik kutusu korunur. python3 dolu_bardak.py <Resources/Art>"""
import sys, os
import numpy as np
from PIL import Image
D = sys.argv[1]
mask = np.asarray(Image.open(os.path.join(D, "glass_mask.png")).convert("RGBA"))[..., 3] / 255.0
h, w = mask.shape
ys = np.where(mask.max(1) > 0.5)[0]; top, bot = ys.min(), ys.max()
lvl = top + (bot - top) * 0.10                                  # agza yakin dolu
yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
cx = w / 2
# demli cay: altta koyu, ustte kizil-amber; silindir golgesi + sol parlama
t = np.clip((yy - lvl) / (bot - lvl), 0, 1)
c_top, c_bot = np.array([0.72, 0.22, 0.06]), np.array([0.36, 0.07, 0.02])
col = c_top * (1 - t[..., None]) + c_bot * t[..., None]
rows_w = np.maximum(mask.sum(1, keepdims=True) / 2, 1)
nx = (xx - cx) / rows_w
col *= (0.75 + 0.30 * np.sqrt(np.clip(1 - nx ** 2, 0, 1)))[..., None]
col += (0.35 * np.exp(-((nx + 0.45) / 0.10) ** 2))[..., None] * np.array([1, 0.75, 0.5])
al = mask * (yy >= lvl)
# yuzey: ince parlak elips
surf = np.exp(-((yy - lvl) / 3.0) ** 2) * mask
col = col * (1 - surf[..., None] * 0.6) + surf[..., None] * np.array([0.95, 0.65, 0.35]) * 0.6
liq = Image.fromarray((np.dstack([np.clip(col, 0, 1), al]) * 255).astype(np.uint8), "RGBA")
steam = Image.open(os.path.join(D, "fx_wisp.png")).convert("RGBA"); steam = steam.crop(steam.getbbox())
for var in ["", "_gold", "_etched", "_frost"]:
    g = Image.open(os.path.join(D, "glass" + var + ".png")).convert("RGBA")
    full = Image.new("RGBA", (w, h), (0, 0, 0, 0)); full.alpha_composite(liq); full.alpha_composite(g)
    for base in ["win_cup", "hero_cup"]:
        op = os.path.join(D, base + var + ".png")
        if not os.path.exists(op): continue
        old = Image.open(op); OW, OH = old.size; bb = old.getbbox()
        bw, bh = bb[2] - bb[0], bb[3] - bb[1]
        sh = int(bh * 0.20)                                       # ustte buhar payi
        gh = bh - sh; gw = int(w * gh / h)
        gl = full.resize((gw, gh), Image.LANCZOS)
        can = Image.new("RGBA", (OW, OH), (0, 0, 0, 0))
        gx = bb[0] + (bw - gw) // 2
        can.alpha_composite(gl, (gx, bb[1] + sh))
        st = steam.resize((max(1, int(steam.width * sh * 1.3 / steam.height)), int(sh * 1.3)), Image.LANCZOS)
        a = np.asarray(st).copy(); a[..., 3] = (a[..., 3] * 0.75).astype(np.uint8); st = Image.fromarray(a)
        can.alpha_composite(st, (bb[0] + (bw - st.width) // 2, bb[1]))
        can.save(op); print(base + var, (OW, OH))
