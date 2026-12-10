# Cay Ocagi - Google Play magaza gorselleri
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import os

A = "/sessions/rcw-016uhwe4vkrvg1zc4j66yydd/mnt/Cay Ocagi/CayOcagi/Assets/CayOcagi/Resources/Art/"
F = "/sessions/rcw-016uhwe4vkrvg1zc4j66yydd/mnt/Cay Ocagi/CayOcagi/Assets/CayOcagi/Resources/Fonts/"
S = "/sessions/rcw-016uhwe4vkrvg1zc4j66yydd/mnt/Cay Ocagi/CayOcagi/Screenshots/"
OUT = "/sessions/rcw-016uhwe4vkrvg1zc4j66yydd/mnt/Cay Ocagi/magaza/app_store/"
os.makedirs(OUT, exist_ok=True)

BOLD = F + "Poppins-Bold.ttf"
MED = F + "Poppins-Medium.ttf"
CREAM = (247, 238, 220)
GOLD = (236, 196, 110)
GREEN = (23, 48, 42)

SHOTS = ["cay_20261208_003507.png",  # ana sayfa
         "cay_20261208_003528.png",  # bolum 110 + ipucu
         "cay_20261208_003541.png",  # bolum 16 bugu
         "cay_20261208_003550.png",  # bolum 31 demleme
         "cay_20261208_003617.png",  # kazanma
         "cay_20261208_003645.png",  # koleksiyon
         "cay_20261208_003712.png"]  # gunun cayi

CAP = {
 "tr": [("Bardakları sırala!", "Rahatlatan çay bulmacası"),
        ("Takıldın mı? İpucu var", "Doğru hamleyi gösterir"),
        ("Buğulu bardaklar", "Üstünü boşalt, altındaki çayı keşfet"),
        ("Demle, tavşan kanı olsun", "Demli çay + sıcak su = tavşan kanı"),
        ("Yıldızları topla", "150 bölüm + bitmeyen Usta modu"),
        ("Çay Ocağını süsle", "Altın yaldızlı bardaklar, çini tabaklar"),
        ("Her gün yeni bir çay", "Günün Çayı ve seri ödülleri")],
 "en": [("Sort the tea glasses!", "A cozy, relaxing tea puzzle"),
        ("Stuck? Get a hint", "Shows you the right move"),
        ("Steamy glasses", "Empty the top to reveal the tea below"),
        ("Brew the perfect tea", "Strong tea + hot water = red tea"),
        ("Collect the stars", "150 levels + endless Master mode"),
        ("Decorate your tea stall", "Gilded glasses, tiled saucers"),
        ("A new tea every day", "Tea of the Day and streak rewards")],
 "de": [("Sortiere die Teegläser!", "Ein gemütliches Tee-Rätsel"),
        ("Festgefahren? Tipp!", "Zeigt dir den richtigen Zug"),
        ("Beschlagene Gläser", "Oben leeren, Tee darunter entdecken"),
        ("Brüh den perfekten Tee", "Starker Tee + heißes Wasser = roter Tee"),
        ("Sammle Sterne", "150 Levels + endloser Meister-Modus"),
        ("Gestalte deine Teestube", "Vergoldete Gläser, Fliesen-Untertassen"),
        ("Jeden Tag ein neuer Tee", "Tee des Tages mit Serienbelohnungen")],
 "az": [("Stəkanları sırala!", "Sakitləşdirən çay tapmacası"),
        ("İlişdin? İpucu var", "Düzgün gedişi göstərir"),
        ("Buğlu stəkanlar", "Üstünü boşalt, altdakı çayı kəşf et"),
        ("Dəmlə, qırmızı çay olsun", "Dəmli çay + qaynar su = qırmızı çay"),
        ("Ulduzları topla", "150 mərhələ + bitməyən Usta rejimi"),
        ("Çay Ocağını bəzə", "Qızılı stəkanlar, çini nəlbəkilər"),
        ("Hər gün yeni çay", "Günün Çayı və seriya mükafatları")],
}
SUB = {"tr": "BARDAK SIRALAMA", "en": "TEA SORT PUZZLE", "de": "TEE-SORTIERSPIEL", "az": "STƏKAN SIRALAMA"}


def fit_font(path, text, maxw, start):
    s = start
    while s > 20:
        f = ImageFont.truetype(path, s)
        if f.getlength(text) <= maxw:
            return f
        s -= 2
    return ImageFont.truetype(path, s)


def background(w, h):
    bg = Image.open(A + "bg_garden.png").convert("RGB")
    # ust kisim (yesil bahce + lambalar) kirpilip dolduruluyor, bulanik ve koyu
    sc = max(w / bg.width, h / bg.height)
    bg = bg.resize((int(bg.width * sc), int(bg.height * sc)), Image.LANCZOS)
    bg = bg.crop(((bg.width - w) // 2, 0, (bg.width - w) // 2 + w, h))
    bg = bg.filter(ImageFilter.GaussianBlur(10))
    dark = Image.new("RGB", (w, h), GREEN)
    return Image.blend(bg, dark, 0.45)


def rounded(im, r):
    m = Image.new("L", im.size, 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, im.width - 1, im.height - 1), r, fill=255)
    out = im.convert("RGBA")
    out.putalpha(m)
    return out


def shot(lang, i):
    W, H = 1206, 2622   # App Store 6.3" iPhone (Dynamic Island medium)
    can = background(W, H).convert("RGBA")
    d = ImageDraw.Draw(can)
    head, sub = CAP[lang][i]
    fh = fit_font(BOLD, head, 1096, 95)
    fs = fit_font(MED, sub, 1078, 49)
    d.text((W / 2, 183), head, font=fh, fill=CREAM, anchor="mm")
    d.text((W / 2, 291), sub, font=fs, fill=GOLD, anchor="mm")
    sc = Image.open(S + SHOTS[i]).convert("RGB")
    th = 2101
    tw = int(sc.width * th / sc.height)
    sc = sc.resize((tw, th), Image.LANCZOS)
    sc = rounded(sc, 55)
    x, y = (W - tw) // 2, 393
    sh = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(sh).rounded_rectangle((x - 8, y + 11, x + tw + 8, y + th + 26), 60, fill=(0, 0, 0, 137))
    sh = sh.filter(ImageFilter.GaussianBlur(22))
    can = Image.alpha_composite(can, sh)
    fr = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(fr).rounded_rectangle((x - 6, y - 6, x + tw + 5, y + th + 5), 58, outline=GOLD + (233,), width=6)
    can = Image.alpha_composite(can, fr)
    can.alpha_composite(sc, (x, y))
    can.convert("RGB").save(f"{OUT}ios63_{lang}_{i + 1}.png")


def feature(lang):
    W, H = 1024, 500
    can = background(W, H).convert("RGBA")
    # sag tarafa buyuk cay bardagi
    cup = Image.open(A + "hero_cup_gold.png").convert("RGBA")
    ch = 470
    cup = cup.resize((int(cup.width * ch / cup.height), ch), Image.LANCZOS)
    glow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse((600, 40, 1010, 470), fill=(255, 200, 120, 70))
    glow = glow.filter(ImageFilter.GaussianBlur(60))
    can = Image.alpha_composite(can, glow)
    can.alpha_composite(cup, (W - cup.width + 10, H - ch + 5))
    # sol: altin baslik + alt yazi
    t = Image.open(A + "home_title.png").convert("RGBA")
    tw = 540
    t = t.resize((tw, int(t.height * tw / t.width)), Image.LANCZOS)
    can.alpha_composite(t, (40, 120))
    d = ImageDraw.Draw(can)
    f = ImageFont.truetype(BOLD, 34)
    txt = SUB[lang]
    # harf araligi acik yazi
    x = 40 + tw / 2 - (f.getlength(txt) + 6 * (len(txt) - 1)) / 2
    for chh in txt:
        d.text((x, 274), chh, font=f, fill=CREAM)
        x += f.getlength(chh) + 6
    can.convert("RGB").save(f"{OUT}{lang}_one_cikan_1024x500.png")


for lang in ("tr", "en", "de"):
    for i in range(len(SHOTS)):
        shot(lang, i)
print("ok", sorted(os.listdir(OUT)))
