# -*- coding: utf-8 -*-
"""Yatay tanitim videosu (1920x1080, 30 kare): oyunun genis pencere kaydi ortada, solda iki satir yazi, sagda logo; sonda acilis sahnesi + logo.
Ham kayit: dedemindeposu-ios 'mag' dali, is adi <oyun>-yatay-<dil> (video.js 960x540x2). Kesim ve yazilar onizleme.py ile ayni.
python3 yatay.py <hali|cay> <tr|en> <ham klasoru> <cikis.mp4> [kare_onizleme.jpg]"""
import sys, os, subprocess, numpy as np, cv2, wave
from PIL import Image, ImageFilter, ImageFont
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import magaza3 as M, onizleme as O
W, H, FPS, SR = 1920, 1080, 30, 48000; O.W, O.H = W, H
SUT = 810                                   # oyun sutunu (3:4)
YAN = (W - SUT) // 2                        # iki yandaki bulanik alan
SON = 2.6                                   # kapanis karti (sn)
A = {'hali': '/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/', 'cay': '/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/'}
SAHNE = {'hali': A['hali'] + 'Marka/acilis_yatay.png', 'cay': A['cay'] + 'Marka/acilis_yatay.png'}
LOGO = {'hali': lambda d: A['hali'] + f'Resources/Art/logo_{d}.png', 'cay': lambda d: A['cay'] + 'Resources/Art/home_title.png'}
GOR = {'hali': .83, 'cay': .75}              # kapanista acilis resminin gorunen ust orani
SOZ = {'tr': ('Ücretsiz oyna,', 'hemen başla!'), 'en': ('Play free,', 'start now!')}

def kirp(i): return i.crop(i.split()[3].point(lambda v: 255 if v > 16 else 0).getbbox())
def golgeli(im, r, dy, k):
    p = r * 3; c = Image.new('RGBA', (im.width + 2 * p, im.height + 2 * p + dy), (0, 0, 0, 0)); a = Image.new('L', c.size, 0); a.paste(im.split()[3], (p, p + dy))
    g = Image.new('RGBA', c.size, (12, 6, 4, 0)); g.putalpha(a.filter(ImageFilter.GaussianBlur(r)).point(lambda v: int(v * k))); c.alpha_composite(g); c.alpha_composite(im, (p, p)); return cv2.cvtColor(np.array(c), cv2.COLOR_RGBA2BGRA)
def logo(oyun, dil, en, boy=9999):
    lo = kirp(Image.open(LOGO[oyun](dil)).convert('RGBA')); k = min(en / lo.width, boy / lo.height); lo = lo.resize((round(lo.width * k), round(lo.height * k)), Image.LANCZOS); return golgeli(lo, 14, 10, .55)

def bol(s):
    w = s.split(' '); return [[s]] + [[' '.join(w[:i]), ' '.join(w[i:])] for i in range(1, len(w))]
def yanyazi(o, iki, enb, tavan=84):
    """iki parca (beyaz + renkli); her parca gerekirse iki satira bolunur, en buyuk punto secilir"""
    f = ImageFont.truetype(o['font'], 100); en = lambda x: f.getlength(x) * 1.06; best = None; dengesiz = lambda a: 0 if len(a) < 2 else 14 * abs(en(a[0]) - en(a[1])) / max(en(a[0]), en(a[1]))
    for a in bol(iki[0]):
        for b in bol(iki[1]):
            p = min(tavan, 100 * enb / max(map(en, a + b))); not_ = p - 5 * (len(a) + len(b) - 2) - dengesiz(a) - dengesiz(b)
            if best is None or not_ > best[0] + .01: best = (not_, p, a, b)
    _, punto, a, b = best; punto = int(punto); R = o['renk']
    while True:
        c = max(3, round(punto * .085)); A = [M.satir(x, punto, o['font'], *R[0:2], o['ink'], c)[0] for x in a] + [M.satir(x, punto, o['font'], *R[2:4], o['ink'], c)[0] for x in b]
        if max(x.width for x in A) <= enb + 24 or punto < 30: break
        punto -= 2
    adim = round(punto * 1.05); w = max(x.width for x in A) + 60; h = adim * (len(A) - 1) + A[-1].height + 60; im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    for i, x in enumerate(A): im.alpha_composite(x, ((w - x.width) // 2, 30 + i * adim))
    g = Image.new('RGBA', (w, h), (0, 0, 0, 0)); g.putalpha(im.split()[3].filter(ImageFilter.GaussianBlur(punto * .10)).point(lambda v: int(v * .60))); s = Image.new('RGBA', (w, h), (0, 0, 0, 0)); s.alpha_composite(g, (0, round(punto * .06))); s.alpha_composite(im); return cv2.cvtColor(np.array(s), cv2.COLOR_RGBA2BGRA)

def yap(oyun, dil, ham, cikis, onz=None):
    k = O.K[oyun]; o = M.O[oyun]; olay, dongu, sahne = O.oku(ham, dil); P = [(sahne[s] + round(b * FPS), round(u * FPS), y) for s, b, u, y in k['parca'] if s != 'ana']; oyunK = sum(n for _, n, _ in P); sonK = round(SON * FPS)
    ink = np.array(o['ink'][::-1], np.float32); x = np.arange(W); yan = np.clip(np.maximum((YAN + 60 - x) / 220., (x - (W - YAN - 60)) / 220.), 0, 1) ** 1.2 * .58; yan[(x >= YAN - 6) & (x < W - YAN + 6)] = 0      # yanlar koyulasir, oyun sutunu dokunulmaz
    yan8 = (yan * 256).astype(np.uint16)[None, :, None]; ink16 = ink.astype(np.uint16)[None, None]
    Y = {y: yanyazi(o, k[dil][y], YAN - 90) for _, _, y in P if y}; lo = logo(oyun, dil, YAN - 130)
    # kapanis: acilis sahnesi, ortada buyuk logo, altta soz
    sc = Image.open(SAHNE[oyun]).convert('RGB'); s_ = H / (GOR[oyun] * sc.height); sc = np.array(sc.resize((round(sc.width * s_), round(sc.height * s_)), Image.LANCZOS))[:, :, ::-1]; yn = max(0, (W - sc.shape[1] + 1) // 2 + 4); sc = cv2.copyMakeBorder(sc, 0, 0, yn, yn, cv2.BORDER_REFLECT_101) if yn > 4 else sc; sc = sc.astype(np.float32); kr = (np.clip((np.arange(sc.shape[0]) - H * .66) / (H * .34), 0, 1) * .62)[:, None, None]; sc = np.clip(sc * (1 - kr) + ink * kr, 0, 255).astype(np.uint8); buy = logo(oyun, dil, 820, 330); soz = O.yazi(o, SOZ[dil], 84, 1100)
    # ses: oyun bolumu + son kartta muzik surer
    ana = sahne.get('ana', P[-1][0] + P[-1][1]); s = O.ses(oyun, [(a, n) for a, n, _ in P] + [(ana + 12, sonK)], olay, dongu, k['muzik']); s = s / max(1, np.abs(s).max() / .98); au = f'/tmp/yty_{os.getpid()}.wav'
    with wave.open(au, 'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((s * 32767).astype(np.int16).tobytes())
    en = subprocess.Popen(['ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'bgr24', '-s', f'{W}x{H}', '-r', str(FPS), '-i', '-', '-i', au, '-af', 'loudnorm=I=-15:TP=-1.5:LRA=9', '-ar', '48000', '-c:v', 'libx264', '-preset', 'medium', '-crf', '17', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '192k', '-movflags', '+faststart', '-shortest', cikis], stdin=subprocess.PIPE)
    son = None; KN = []; K_ = 0
    for si, (a, n, y) in enumerate(P):
        rd = subprocess.Popen(['ffmpeg', '-v', 'error', '-ss', f'{a / FPS:.4f}', '-i', f'{ham}/sessiz_{dil}.mp4', '-frames:v', str(n), '-f', 'rawvideo', '-pix_fmt', 'bgr24', '-'], stdout=subprocess.PIPE); u = None
        ayni = si > 0 and P[si - 1][2] == y; sonra = si + 1 < len(P) and P[si + 1][2] == y
        for i in range(n):
            q = rd.stdout.read(W * H * 3)
            if len(q) == W * H * 3: u = np.frombuffer(q, np.uint8).reshape(H, W, 3)
            kare = ((u.astype(np.uint16) * (256 - yan8) + ink16 * yan8) >> 8).astype(np.uint8); t = i / FPS; kal = (n - i) / FPS
            g = O.pop(K_ / FPS, .4); al = min(1, K_ / FPS / .2); im = lo if g > .999 else cv2.resize(lo, None, fx=g, fy=g, interpolation=cv2.INTER_LINEAR); O.bindir(kare, im, W - YAN / 2, H * .5, al)
            if y:
                al = min(1, t / .12) if not ayni else 1; al = min(al, kal / .10) if not sonra else al; g = O.pop(t) if not ayni else 1; im = Y[y] if g > .999 else cv2.resize(Y[y], None, fx=g, fy=g, interpolation=cv2.INTER_LINEAR); O.bindir(kare, im, YAN / 2, H * .5, al)
            if si and i < 4: kare = cv2.addWeighted(kare, (i + 1) / 5, son, 1 - (i + 1) / 5, 0)
            en.stdin.write(kare.tobytes()); K_ += 1
            if i == n // 2: KN.append(cv2.resize(kare, (W // 3, H // 3), interpolation=cv2.INTER_AREA))
        son = kare; rd.stdout.close(); rd.wait()
    for i in range(sonK):
        t = i / FPS; z = 1 + .016 * t; M_ = np.float32([[z, 0, W / 2 - z * sc.shape[1] / 2], [0, z, 0]]); kare = cv2.warpAffine(sc, M_, (W, H), flags=cv2.INTER_LINEAR)
        g = O.pop(t, .32); im = cv2.resize(buy, None, fx=g, fy=g, interpolation=cv2.INTER_LINEAR) if g < .999 else buy; O.bindir(kare, im, W / 2, 205, min(1, t / .15))
        if t > .45: g = O.pop(t - .45); im = cv2.resize(soz, None, fx=g, fy=g, interpolation=cv2.INTER_LINEAR) if g < .999 else soz; O.bindir(kare, im, W / 2, H * .885, min(1, (t - .45) / .12))
        if i < 6: kare = cv2.addWeighted(kare, (i + 1) / 7, son, 1 - (i + 1) / 7, 0)
        kal = (sonK - i) / FPS
        if kal < .30: kare = cv2.convertScaleAbs(kare, alpha=max(0, kal / .30))
        en.stdin.write(kare.tobytes())
        if i == sonK // 2: KN.append(cv2.resize(kare, (W // 3, H // 3), interpolation=cv2.INTER_AREA))
    en.stdin.close(); en.wait(); os.remove(au); print(cikis, f'{(oyunK + sonK) / FPS:.1f} sn', os.path.getsize(cikis) // 1024, 'KB')
    if onz:
        while len(KN) % 3: KN.append(np.zeros_like(KN[0]))
        cv2.imwrite(onz, np.vstack([np.hstack(KN[j:j + 3]) for j in range(0, len(KN), 3)]), [1, 86])
if __name__ == '__main__': yap(*sys.argv[1:6])
