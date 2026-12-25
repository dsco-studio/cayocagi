# Google Play one cikan gorsel (1024x500): 3B cay ocagi (tools/art3/one_cikan.py cizer) + oyunun logosu + seritte alt baslik. python3 one_cikan.py <cikti> [diller]
import sys, os
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from magaza3 import satir
K = os.path.dirname(os.path.abspath(__file__)); ART = K + "/../../CayOcagi/Assets/CayOcagi/Resources/Art/"; FONT = K + "/../../CayOcagi/Assets/CayOcagi/Resources/Fonts/Baloo2-ExtraBold.ttf"
TAG = dict(tr="BARDAK SIRALAMA", en="TEA SORT PUZZLE", de="TEE SORTIEREN", az="STƏKAN SIRALAMA", es="PUZLE DE ORDENAR TÉ", fr="PUZZLE DE TRI DE THÉ", it="PUZZLE DI TÈ", pt="PUZZLE DE CHÁ")
def kirp(i): return i.crop(i.split()[3].point(lambda v: 255 if v > 16 else 0).getbbox())
def golge(can, im, x, y, r, dy, k):
    a = Image.new("L", can.size, 0); a.paste(im.split()[3], (x, y + dy)); s = Image.new("RGBA", can.size, (18, 6, 2, 0)); s.putalpha(a.filter(ImageFilter.GaussianBlur(r)).point(lambda v: int(v * k))); can.alpha_composite(s); can.alpha_composite(im, (x, y))
def ciz(dil, q=2):
    W, H = 1024 * q, 500 * q; can = Image.open(K + "/one_cikan_zemin.jpg").convert("RGBA").resize((W, H), Image.LANCZOS); cx = 214 * q
    lo = kirp(Image.open(ART + "home_title.png").convert("RGBA")); lw = 396 * q; lo = lo.resize((lw, round(lo.height * lw / lo.width)), Image.LANCZOS)
    se = kirp(Image.open(ART + "ui_ribbon_red.png").convert("RGBA")); sw = 372 * q; se = se.resize((sw, round(se.height * sw / se.width)), Image.LANCZOS)
    top = lo.height + se.height - 6 * q; y = (H - 96 * q - top) // 2 + 6 * q
    golge(can, se, cx - sw // 2, y + lo.height - 6 * q, 6 * q, 5 * q, .55); golge(can, lo, cx - lw // 2, y, 8 * q, 6 * q, .60)
    p = 34 * q
    while True:
        t, _ = satir(TAG[dil], p, FONT, (255, 250, 238), (255, 226, 176), (74, 16, 16), max(2, round(p * .07))); t = kirp(t)
        if t.width <= sw * .60: break
        p -= 1
    al = se.split()[3]; orta = se.width // 2; ys = [i for i in range(se.height) if al.getpixel((orta, i)) > 200]; cy = (ys[0] + ys[-1]) // 2
    can.alpha_composite(t, (cx - t.width // 2, y + lo.height - 6 * q + cy + 5 * q - t.height // 2)); return can.convert("RGB").resize((1024, 500), Image.LANCZOS)
if __name__ == "__main__":
    cik = sys.argv[1]; os.makedirs(cik, exist_ok=True)
    for d in (sys.argv[2].split(",") if len(sys.argv) > 2 else TAG): ciz(d).save(f"{cik}/play_{d}_one_cikan_1024x500.jpg", quality=95, subsampling=0)
