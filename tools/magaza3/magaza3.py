# -*- coding: utf-8 -*-
"""3.0 magaza kareleri: oyunun kendi 3B sahnesi tam ekran + ustte iki renkli baslik (telefon cercevesi yok).
Ham kareler: tools/magaza3/cek.js (sahne kurulur, zaman durur, her boy ve dilde cekilir). Baslik yeri, cekimde 'kenar' ile bos birakilir.
python3 magaza3.py <hali|cay> <ham klasoru> <cikti> [diller]   ->  ios69_<dil>_<n>.jpg, play_..., ipad_..., tab_... + play_<dil>_one_cikan_1024x500.jpg"""
import sys, os
from PIL import Image, ImageDraw, ImageFont, ImageFilter
K = os.path.dirname(os.path.abspath(__file__))
BOY = {"ios69": (1290, 2796), "play": (1080, 1920), "ipad": (2064, 2752), "tab": (1440, 2560)}
DIL = ["tr", "en", "de", "az", "es", "fr", "it", "pt"]
O = {
 "hali": dict(ustler=dict(ios69=.126, play=.120, ipad=.112, tab=.112), sahne_ust={k: dict(ios69=.114, play=.114, ipad=.107, tab=.107) for k in ("hazine", "hortum", "sakiz")},      # bu uc karede bolum levhasinin ustunde etiket var
   font="/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/Fonts/Nunito-Black.ttf", ust=.140, ink=(12, 40, 54),
   renk=[(255, 255, 255), (222, 246, 246), (166, 246, 228), (44, 190, 166)],
   sahne=["kopuk", "ev", "hazine", "hortum", "sakiz", "hikaye", "avlu", "dev"],
   yazi={
    "kopuk": dict(tr=("Halıları yıka,", "pırıl pırıl yap!"), en=("Wash the rugs,", "make them shine!"), de=("Wasch die Teppiche,", "bring sie zum Glänzen!"), az=("Xalçaları yu,", "parıl-parıl et!"), es=("¡Lava las alfombras", "y hazlas brillar!"), fr=("Lavez les tapis,", "faites-les briller !"), it=("Lava i tappeti,", "falli splendere!"), pt=("Lave os tapetes,", "faça-os brilhar!")),
    "ev": dict(tr=("Pamuk seni", "avluda bekliyor!"), en=("Pamuk is waiting", "in the courtyard!"), de=("Kater Pamuk", "wartet im Hof!"), az=("Pamuk səni", "həyətdə gözləyir!"), es=("Pamuk te espera", "en el patio"), fr=("Pamuk vous attend", "dans la cour !"), it=("Pamuk ti aspetta", "nel cortile!"), pt=("Pamuk espera você", "no pátio!")),
    "hazine": dict(tr=("Kirin altında", "kayıp hazineler!"), en=("Lost treasures", "under the dirt!"), de=("Verlorene Schätze", "unter dem Schmutz!"), az=("Kirin altında", "itmiş xəzinələr!"), es=("¡Tesoros perdidos", "bajo la suciedad!"), fr=("Des trésors perdus", "sous la saleté !"), it=("Tesori perduti", "sotto lo sporco!"), pt=("Tesouros perdidos", "sob a sujeira!")),
    "hortum": dict(tr=("Çamuru durula,", "deseni ortaya çıkar"), en=("Rinse off the mud,", "reveal the pattern"), de=("Spül den Schlamm weg,", "enthülle das Muster"), az=("Palçığı yaxala,", "naxışı üzə çıxar"), es=("Quita el barro", "y descubre el dibujo"), fr=("Rincez la boue,", "révélez le motif"), it=("Sciacqua il fango,", "scopri il disegno"), pt=("Enxágue a lama,", "revele o desenho")),
    "sakiz": dict(tr=("Her lekenin", "kendi aleti var"), en=("Every stain", "needs its own tool"), de=("Jeder Fleck braucht", "sein Werkzeug"), az=("Hər ləkənin", "öz aləti var"), es=("Cada mancha", "tiene su herramienta"), fr=("Chaque tache", "a son outil"), it=("Ogni macchia", "ha il suo attrezzo"), pt=("Cada mancha tem", "a sua ferramenta")),
    "hikaye": dict(tr=("Her halının", "bir hikâyesi var"), en=("Every rug", "has a story"), de=("Jeder Teppich", "hat eine Geschichte"), az=("Hər xalçanın", "bir hekayəsi var"), es=("Cada alfombra", "tiene su historia"), fr=("Chaque tapis", "a son histoire"), it=("Ogni tappeto", "ha una storia"), pt=("Cada tapete", "tem uma história")),
    "avlu": dict(tr=("Dükkânı ve avluyu", "gönlünce döşe"), en=("Decorate the shop", "and the courtyard"), de=("Richte Laden", "und Innenhof ein"), az=("Dükanı və həyəti", "istədiyin kimi bəzə"), es=("Decora la tienda", "y el patio"), fr=("Décorez la boutique", "et la cour"), it=("Decora il negozio", "e il cortile"), pt=("Decore a loja", "e o pátio")),
    "dev": dict(tr=("Haftanın Dev Halısı:", "her yıldız temizler!"), en=("Giant Rug of the Week:", "every star washes it!"), de=("Riesenteppich der Woche:", "jeder Stern wäscht!"), az=("Həftənin Nəhəng Xalçası:", "hər ulduz təmizləyir!"), es=("Alfombra gigante:", "¡cada estrella la lava!"), fr=("Tapis géant :", "chaque étoile le lave !"), it=("Tappeto gigante:", "ogni stella lo lava!"), pt=("Tapete gigante:", "cada estrela lava!")),
   }),
 "cay": dict(font=None, ust=.112, ustler=dict(ios69=.106, play=.114, ipad=.108, tab=.112), tek=dict(sira=dict(ios69=.082, play=.098, ipad=.078, tab=.096)), ink=(46, 20, 12),
   renk=[(255, 250, 238), (255, 232, 196), (255, 214, 112), (238, 156, 38)],
   sahne=["dok", "servis2", "sira", "ev", "kapak", "yolculuk", "siparis", "koleksiyon"],
   yazi={
    "dok": dict(tr=("Çayları sırala,", "ustalığını göster!"), en=("Sort the tea,", "show your skill!"), de=("Sortiere den Tee,", "zeig dein Können!"), az=("Çayları sırala,", "ustalığını göstər!"), es=("¡Ordena los tés", "y demuestra tu arte!"), fr=("Triez les thés,", "montrez votre talent !"), it=("Ordina i tè,", "mostra la tua arte!"), pt=("Organize os chás,", "mostre sua arte!")),
    "servis2": dict(tr=("Çay hazır,", "müşterin mutlu!"), en=("Tea is ready,", "your guest is happy!"), de=("Der Tee ist fertig,", "der Gast ist glücklich!"), az=("Çay hazırdır,", "müştərin xoşbəxtdir!"), es=("¡El té está listo", "y tu cliente, feliz!"), fr=("Le thé est prêt,", "le client est ravi !"), it=("Il tè è pronto,", "il cliente è felice!"), pt=("O chá está pronto,", "o cliente está feliz!")),
    "sira": dict(tr=("Müşteriler sırayla ister!",), en=("Serve guests in order!",), de=("Bediene der Reihe nach!",), az=("Müştərilər növbə ilə istəyir!",), es=("¡Sirve por orden!",), fr=("Servez dans l'ordre !",), it=("Servi in ordine!",), pt=("Sirva na ordem certa!",)),
    "ev": dict(tr=("Çay ocağına", "hoş geldin!"), en=("Welcome to", "the tea house!"), de=("Willkommen", "im Teehaus!"), az=("Çay ocağına", "xoş gəldin!"), es=("La casa de té", "te espera"), fr=("Bienvenue à", "la maison de thé !"), it=("La casa del tè", "ti aspetta!"), pt=("A casa de chá", "espera por você!")),
    "kapak": dict(tr=("Buğu, kapak, kesme şeker:", "hep yeni sürprizler"), en=("Steam, lids, sugar cubes:", "always a new surprise"), de=("Dampf, Deckel, Zucker:", "immer neue Überraschungen"), az=("Buğu, qapaq, qənd:", "hər dəfə yeni sürpriz"), es=("Vapor, tapas, azúcar:", "siempre una sorpresa"), fr=("Buée, couvercles, sucre :", "toujours une surprise"), it=("Vapore, coperchi, zucchero:", "sempre una sorpresa"), pt=("Vapor, tampas, açúcar:", "sempre uma surpresa")),
    "yolculuk": dict(tr=("Rize'den İstanbul'a", "çay yolculuğu"), en=("A tea journey", "from Rize to Istanbul"), de=("Eine Teereise von", "Rize nach Istanbul"), az=("Rizədən İstanbula", "çay səyahəti"), es=("Un viaje del té", "de Rize a Estambul"), fr=("Un voyage du thé", "de Rize à Istanbul"), it=("Un viaggio del tè", "da Rize a Istanbul"), pt=("Uma viagem do chá", "de Rize a Istambul")),
    "siparis": dict(tr=("Haftanın Siparişi:", "büyük ikramı kap!"), en=("Orders of the Week:", "earn a big treat!"), de=("Bestellung der Woche:", "hol dir die Belohnung!"), az=("Həftənin Sifarişi:", "böyük mükafatı qap!"), es=("Pedido de la semana:", "¡llévate el gran premio!"), fr=("Commande de la semaine :", "une belle récompense !"), it=("Ordine della settimana:", "vinci il gran premio!"), pt=("Pedido da semana:", "ganhe o grande prêmio!")),
    "koleksiyon": dict(tr=("Çay ocağını", "kendin süsle"), en=("Decorate your", "own tea house"), de=("Gestalte dein", "eigenes Teehaus"), az=("Çay ocağını", "özün bəzə"), es=("Decora tu propia", "casa de té"), fr=("Décorez votre", "maison de thé"), it=("Decora la tua", "casa del tè"), pt=("Decore a sua", "casa de chá")),
   }),
}
import glob
if not O["cay"]["font"]:
    F = "/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Fonts/"; L = sorted(glob.glob(F + "*.ttf")); O["cay"]["font"] = next((f for f in L if "ExtraBold" in f or "Black" in f), L[0])

def satir(s, punto, font, ust, alt, ink, cizgi):
    f = ImageFont.truetype(font, punto); l, t, r, b = f.getbbox(s, stroke_width=cizgi); a, d = f.getmetrics(); w, h = r - l + 24, a + d + 2 * cizgi + 24
    def maske(k): m = Image.new("L", (w, h), 0); ImageDraw.Draw(m).text((12 - l, 12 + cizgi), s, font=f, fill=255, stroke_width=k, stroke_fill=255); return m
    ic, dis = maske(0), maske(cizgi); yb = ic.getbbox(); g = Image.new("RGB", (1, h))
    for y in range(h): k = min(1, max(0, (y - yb[1]) / max(1, yb[3] - yb[1]))); k = k * k * (3 - 2 * k); g.putpixel((0, y), tuple(round(ust[i] + (alt[i] - ust[i]) * k) for i in range(3)))
    im = Image.new("RGBA", (w, h), ink + (0,)); im.putalpha(dis); d_ = g.resize((w, h)).convert("RGBA"); d_.putalpha(ic); im.alpha_composite(d_); return im, a

def baslik(can, iki, ust, o):
    """ustteki bos alana (ust orani) iki satir; ikisi ayni puntoda, alana ve genislige sigan en buyuk boy"""
    W, H = can.size; alan = H * ust; tek = len(iki) == 1; tavan = min(W * .112, alan * (.50 if tek else .345)); punto = int(tavan); R = o["renk"][2:] if tek else o["renk"]
    while True:
        c = max(3, round(punto * .085)); A = [satir(s, punto, o["font"], R[2 * i], R[2 * i + 1], o["ink"], c) for i, s in enumerate(iki)]
        if max(a[0].width for a in A) <= W * .93 or punto < 20: break
        punto -= 2
    adim = round(punto * 1.04); top = len(iki) * adim; y0 = alan * (.41 if tek else .54) - top / 2 + H * .004
    g = Image.new("L", (1, H), 0)
    for y in range(H): g.putpixel((0, y), round(150 * max(0, 1 - y / (alan * 1.35)) ** 1.15))
    kar = Image.new("RGBA", (W, H), o["ink"] + (255,)); kar.putalpha(g.resize((W, H))); can.alpha_composite(kar)
    kat = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    for i, (im, a) in enumerate(A): kat.alpha_composite(im, ((W - im.width) // 2, max(0, round(y0 + i * adim - punto * .12))))
    al = kat.split()[3]; go = Image.new("RGBA", (W, H), (0, 0, 0, 0)); go.putalpha(al.filter(ImageFilter.GaussianBlur(punto * .10)).point(lambda v: int(v * .55)))
    can.alpha_composite(go, (0, round(punto * .07))); can.alpha_composite(kat); return can

PANEL = dict(hali=("avlu", "dev", "hikaye"), cay=("yolculuk", "siparis", "koleksiyon"))
OLCEK = dict(ios69=.94, play=.865, ipad=.865, tab=.865)      # acik pencereli karelerde oyun biraz kucultulur ki pencere baslik alaninin altinda kalsin

def kucult(im, k, renk):
    """Pencere acikken arkasi zaten karartilmis: kare kucultulur, kenarlari ayni karenin bulanik ve koyu buyutulmusune erir."""
    W, H = im.size; r = im.convert("RGB"); w, h = round(W * k), round(H * k); z = r.resize((W // 12, H // 12), Image.BILINEAR).filter(ImageFilter.GaussianBlur(5)).resize((W, H), Image.BICUBIC)
    z = Image.blend(z, Image.new("RGB", (W, H), tuple(int(c * .55) for c in renk)), .62); f = r.resize((w, h), Image.LANCZOS); t = round(W * .030); m = Image.new("L", (w, h), 0); ImageDraw.Draw(m).rectangle([t, t, w - t, h], fill=255); m = m.filter(ImageFilter.GaussianBlur(t * .42)); z.paste(f, ((W - w) // 2, H - h), m); return z.convert("RGBA")

def kare(a):
    oyun, ham, cik, boy, dil, n = a; o = O[oyun]; sh = o["sahne"][n]; f = f"{ham}/{boy}_{dil}_{sh}.jpg"
    if not os.path.exists(f): return "YOK " + f
    im = Image.open(f).convert("RGBA"); W, H = BOY[boy]
    if im.size != (W, H): im = im.resize((W, H), Image.LANCZOS)
    if sh in PANEL[oyun] and OLCEK[boy] < 1: im = kucult(im, OLCEK[boy], o["ink"])
    baslik(im, o["yazi"][sh][dil], (o.get("tek", {}).get(sh) or o.get("sahne_ust", {}).get(sh) or o.get("ustler", {})).get(boy, o["ust"]), o).convert("RGB").save(f"{cik}/{boy}_{dil}_{n+1}.jpg", quality=92, subsampling=0); return None

if __name__ == "__main__":
    oyun, ham, cik = sys.argv[1:4]; diller = sys.argv[4].split(",") if len(sys.argv) > 4 else DIL; os.makedirs(cik, exist_ok=True)
    from concurrent.futures import ProcessPoolExecutor
    with ProcessPoolExecutor(2) as h: S = [x for x in h.map(kare, [(oyun, ham, cik, b, d, n) for b in BOY for d in diller for n in range(len(O[oyun]["sahne"]))]) if x]
    print("tamam", len(os.listdir(cik)), "eksik", len(S), S[:4])
