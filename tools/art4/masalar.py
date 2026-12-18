"""Koleksiyon masa arka planlari (yapay zeka, 1536x2720) -> Resources/Art/bg_*.png 1080x1920, bg_garden ile ayni islem:
ortasi yumusatilir ve hafif karartilir ki bardaklar one ciksin. Ayrica koleksiyon onizlemesi thumb_t_*.png (eski boyut).
python3 masalar.py <kaynak_klasor> <Resources/Art>"""
import sys, os
import numpy as np, cv2
from PIL import Image, ImageFilter
S, D = sys.argv[1], sys.argv[2]
THUMB = {"bg_walnut": "thumb_t_walnut", "bg_mosaic": "thumb_t_mosaic", "bg_kilim": "thumb_t_kilim", "bg_spring": "thumb_t_spring", "bg_winter": "thumb_t_winter"}
m = np.zeros((1920, 1080), np.float32); m[int(1920 * 0.18):int(1920 * 0.80)] = 1
m = cv2.GaussianBlur(m, (0, 0), 120)
for name, th in THUMB.items():
    src = Image.open(os.path.join(S, name + ".png")).convert("RGB")
    w, h = src.size; tw = int(h * 1080 / 1920)
    src = src.crop(((w - tw) // 2, 0, (w - tw) // 2 + tw, h)).resize((1080, 1920), Image.LANCZOS)
    blur = src.filter(ImageFilter.GaussianBlur(9))
    b = np.array(src).astype(np.float32); bl = np.array(blur).astype(np.float32)
    mix = b * (1 - m[..., None] * 0.85) + bl * (m[..., None] * 0.85)
    mix *= (1 - 0.16 * m[..., None])
    Image.fromarray(mix.clip(0, 255).astype(np.uint8)).save(os.path.join(D, name + ".png"))
    tp = os.path.join(D, th + ".png")
    if os.path.exists(tp):
        tw_, th_ = Image.open(tp).size
        t = src.copy(); r = max(tw_ / t.width, th_ / t.height)
        t = t.resize((int(t.width * r) + 1, int(t.height * r) + 1), Image.LANCZOS)
        t = t.crop(((t.width - tw_) // 2, (t.height - th_) // 2, (t.width - tw_) // 2 + tw_, (t.height - th_) // 2 + th_))
        t.save(tp)
    print(name, "tamam")
