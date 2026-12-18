# Çay Ocağı 2.0: yapay zekâ görsellerini oyunun Resources/Art adlarına ve boyutlarına yerleştirir.
# Kaynak: /home/claude/cay_art (ElevenLabs Seedream 5.5, 18.12.2026). Çalıştır: python3 tools/art2/yerlestir.py
import os, numpy as np, cv2
from PIL import Image, ImageFilter
S = '/home/claude/cay_art'
D = '/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art'

def fit(src, size, bottom=False, pad=0.04):
    im = Image.open(src).convert('RGBA'); bb = im.getchannel('A').point(lambda v: 255 if v > 8 else 0).getbbox(); im = im.crop(bb)
    W, H = size; iw, ih = int(W * (1 - 2 * pad)), int(H * (1 - 2 * pad))
    s = min(iw / im.width, ih / im.height); im = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.LANCZOS)
    out = Image.new('RGBA', size, (0, 0, 0, 0))
    x = (W - im.width) // 2; y = (H - im.height) if bottom else (H - im.height) // 2
    out.alpha_composite(im, (x, y)); return out

# ikonlar (renkli; kodda COArt.ColorIcons ile renklendirmesiz çizilir)
ikon = {'undo': 'stil/ikon/01', 'strainer': 'stil/ikon/02', 'addglass': 'stil/ikon/03', 'hint': 'stil/ikon/04', 'settings': 'stil/ikon/05',
        'sugar': 'stil/ikon/06', 'star': 'stil/ikon/07', 'lock': 'stil/ikon/08', 'map': 'stil/ikon/09', 'gift': 'stil/ikon/10', 'shop': 'stil/ikon/11',
        'video': 'stil/ikon/12', 'music': 'stil/ikon/13', 'sound_on': 'stil/ikon/14', 'home': 'stil/ikon/15', 'moves': 'stil/ikon/16',
        'close': 'ikon2/01', 'check': 'ikon2/02', 'restart': 'ikon2/03', 'share': 'ikon2/04', 'stats': 'ikon2/05', 'book': 'ikon2/06',
        'collection': 'ikon2/07', 'daily': 'ikon2/08', 'globe': 'ikon2/09', 'vibrate': 'ikon2/10', 'eye': 'ikon2/11', 'help': 'ikon2/12',
        'trophy': 'ikon2/13', 'purse': 'ikon2/14', 'cloth': 'ikon2/15', 'pin': 'ikon2/16',
        'samovar': 'esya/05', 'teapot': 'esya/06', 'lantern': 'esya/08', 'key': 'esya/12', 'ice': 'esya/10', 'sparkle2': 'esya/14'}
old_size = {'sugar': 192, 'close': 128}        # SpriteRenderer ile çizilenler eski piksel boyutunu korur
for k, v in ikon.items():
    n = old_size.get(k, 256)
    fit(f'{S}/{v}.png', (n, n)).save(f'{D}/ic_{k}.png')
# ses kapalı: hoparlör + kırmızı çapraz çizgi
so = Image.open(f'{D}/ic_sound_on.png').convert('RGBA'); a = np.array(so)
ov = np.zeros_like(a); cv2.line(ov, (40, 40), (216, 216), (150, 20, 20, 255), 34, cv2.LINE_AA); cv2.line(ov, (40, 40), (216, 216), (215, 50, 40, 255), 22, cv2.LINE_AA)
so.alpha_composite(Image.fromarray(ov)); so.save(f'{D}/ic_sound_off.png')

# Çaycı Usta (512 kare tuval, alta yaslı) + yeni "cheer" pozu
for k, v in {'smile': 1, 'proud': 2, 'think': 3, 'wink': 4, 'talk': 5, 'cheer': 6}.items():
    fit(f'{S}/stil/usta/{v:02d}.png', (768, 768), bottom=True, pad=0.02).save(f'{D}/usta_{k}.png')

# süsler (eski tuval boyutları, alta yaslı)
for k, (v, sz) in {'samovar': ('esya/05', (300, 440)), 'teapot': ('esya/06', (300, 400)), 'sugarbowl': ('esya/07', (260, 240))}.items():
    fit(f'{S}/{v}.png', sz, bottom=True, pad=0.03).save(f'{D}/decor_{k}.png')

# oyun arka planı (varsayılan masa): ortası yumuşatılıp hafif karartılır ki bardaklar öne çıksın
bg = Image.open(f'{S}/stil/arka.png').convert('RGB').resize((1080, 1920), Image.LANCZOS)
blur = bg.filter(ImageFilter.GaussianBlur(9))
m = np.zeros((1920, 1080), np.float32)
y0, y1 = int(1920 * 0.18), int(1920 * 0.80); m[y0:y1] = 1
m = cv2.GaussianBlur(m, (0, 0), 120)
b = np.array(bg).astype(np.float32); bl = np.array(blur).astype(np.float32)
mix = b * (1 - m[..., None] * 0.85) + bl * (m[..., None] * 0.85)
mix *= (1 - 0.16 * m[..., None])                  # ortada %16 karartma
Image.fromarray(mix.clip(0, 255).astype(np.uint8)).save(f'{D}/bg_garden.png')

# harita durakları (Resources/Art/map_1..8, 1080x1920)
for i, f in enumerate(sorted(os.listdir(f'{S}/harita')), 1):
    Image.open(f'{S}/harita/{f}').convert('RGB').resize((1080, 1920), Image.LANCZOS).save(f'{D}/map_{i}.png')

# uygulama ikonu
Image.open(f'{S}/uygulama_ikonu.png').convert('RGB').resize((1024, 1024), Image.LANCZOS).save(f'{D}/app_icon_1024.png')
print('tamam')
