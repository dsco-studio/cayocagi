"""Izgara halindeki yapay zeka sayfalarini keser ve her parcayi ESKI gorselin tuvaline, eski icerik kutusuna
sigdirarak yazar (boyut ve yerlesim kodda ayni kalir).
  --sheet <png> --grid CxR --map "1:lid,2:lid_knob,..." [--kara]  (--kara: siyah zemin -> parlaklik saydamligi)
python3 yerlestir_ai.py --sheet parcalar.png --grid 4x4 --map ... --art <Resources/Art> --out <klasor>"""
import argparse, os
import numpy as np
from PIL import Image
from scipy import ndimage
ap = argparse.ArgumentParser()
ap.add_argument("--sheet"); ap.add_argument("--grid"); ap.add_argument("--map"); ap.add_argument("--art"); ap.add_argument("--out")
ap.add_argument("--kara", action="store_true"); ap.add_argument("--magenta", action="store_true"); ap.add_argument("--dolu", default=""); ap.add_argument("--esne", default="")
a = ap.parse_args(); os.makedirs(a.out, exist_ok=True)
im = Image.open(a.sheet).convert("RGBA"); arr = np.asarray(im).astype(np.float32)
if a.kara:                                  # siyah zemin: alfa = parlaklik, renk = rgb/alfa
    L = arr[..., :3].max(2) / 255
    al = np.clip((L - 0.06) / 0.70, 0, 1)
    rgb = np.clip(arr[..., :3] / 255 / np.maximum(al[..., None], 1e-3), 0, 1)
    arr = np.dstack([rgb * 255, al * 255])
if a.magenta:                               # pembe/magenta zemin: "pembelik" (R-G) ile alfa, kenarda zemin rengini cikar
    bg = np.median(arr[:40, :40, :3].reshape(-1, 3), 0)
    r, g = arr[..., 0], arr[..., 1]
    m = np.clip((r - g) / max(1.0, bg[0] - bg[1]), 0, 1.2)
    al = np.clip(1 - (m - 0.10) / 0.75, 0, 1)
    k = (1 - al)[..., None]
    rgb = (arr[..., :3] - k * bg) / np.maximum(al[..., None], 1e-3)
    arr = np.dstack([np.clip(rgb, 0, 255), al * 255])
C, R = map(int, a.grid.split("x")); H, W = arr.shape[:2]
dolu = set(a.dolu.split(",")) if a.dolu else set()
esne = set(a.esne.split(",")) if a.esne else set()
# butun sayfada nesneleri bul (kucuk parcalar en yakin buyuge katilir), okuma sirasina gore numarala
lab, n = ndimage.label(ndimage.binary_closing(arr[..., 3] > 25, iterations=4))
sizes = ndimage.sum(np.ones_like(lab), lab, range(1, n + 1))
big = [i + 1 for i, sz in enumerate(sizes) if sz > (H * W) * 0.0006]
cents = {i: ndimage.center_of_mass(lab == i) for i in big}
owner = np.zeros(n + 1, int)
for i in range(1, n + 1):
    if i in big: owner[i] = i; continue
    cy, cx = ndimage.center_of_mass(lab == i)
    owner[i] = min(big, key=lambda b: (cents[b][0] - cy) ** 2 + (cents[b][1] - cx) ** 2)
rowh = H / R
order = sorted(big, key=lambda b: (int(cents[b][0] // rowh), cents[b][1]))
print("nesne sayisi", len(order))
for item in a.map.split(","):
    idx, name = item.split(":")
    ids = [int(k) - 1 for k in idx.split("+")]                 # "5+6": birden cok nesneyi birlestir
    if max(ids) >= len(order): print("yok", name); continue
    mask = np.isin(owner[lab], [order[k] for k in ids]) & (lab > 0)
    ys, xs = np.where(mask)
    piece = arr[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy()
    pm = mask[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    piece[..., 3] *= ndimage.binary_dilation(pm, iterations=3)
    pim = Image.fromarray(piece.astype(np.uint8), "RGBA")
    old = os.path.join(a.art, name + ".png")
    if os.path.exists(old) and name not in dolu:
        o = Image.open(old).convert("RGBA"); OW, OH = o.size
        bb = o.getbbox() or (0, 0, OW, OH)
    else:
        OW = OH = 256; bb = (16, 16, 240, 240)
    bw, bh = bb[2] - bb[0], bb[3] - bb[1]
    if name in esne:                           # 9 dilim cerceveler: eski kutuyu tam doldur
        nw, nh = bw, bh
    else:
        s = min(bw / pim.width, bh / pim.height)
        nw, nh = max(1, int(pim.width * s)), max(1, int(pim.height * s))
    pim = pim.resize((nw, nh), Image.LANCZOS)
    can = Image.new("RGBA", (OW, OH), (0, 0, 0, 0))
    can.alpha_composite(pim, (bb[0] + (bw - nw) // 2, bb[1] + (bh - nh) // 2))
    can.save(os.path.join(a.out, name + ".png"))
    print(name, (OW, OH), "kutu", bb, "->", (nw, nh))
