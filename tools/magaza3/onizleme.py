# -*- coding: utf-8 -*-
"""App Store tanitim videosu (886x1920, 30 kare, en cok 30 sn): oyunun kendi kaydi + altta iki satir yazi + oyunun sesleri ve muzigi.
Ham kayit: dedemindeposu-ios 'mag' dali video.js (sessiz_<dil>.mp4 + sesler_<dil>.txt: "<kare> <ses> <duzey> <perde>", "<kare> ~<dongu> <duzey> <perde>", "<kare> #<sahne>|sn").
python3 onizleme.py <hali|cay> <tr|en> <ham klasoru> <cikis.mp4> [kare_onizleme.jpg]"""
import sys, os, subprocess, numpy as np, cv2, math
from PIL import Image, ImageFilter
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import magaza3 as M
FPS = 30; SR = 48000; W, H = 886, 1920
R = dict(hali='/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/Resources/', cay='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/')
# parcalar: (sahne, sahne basindan sn, sure, yazi anahtari). Yazi bos = yazisiz.
K = dict(
 hali=dict(muzik='mus_game', parca=[('yika', 1.05, 4.55, 'a'), ('bitti', .30, 3.55, 'b'), ('bitti', 4.55, 1.15, 'c'), ('camur', .75, 3.05, 'd'), ('sakiz', .75, 2.6, 'e'), ('hazine', .85, 1.75, 'f'), ('hikaye', .75, 1.75, 'g'), ('avlu', .45, 1.85, 'h'), ('ana', .35, 2.1, '')],
  tr=dict(a=('Fırçala,', 'köpürt!'), b=('Durula,', 'desen ortaya çıksın!'), c=('Temiz halıyı', 'ipe as, kurusun!'), d=('Çamuru', 'hortumla ıslat'), e=('Her lekenin', 'kendi aleti var'), f=('Kirin altında', 'kayıp hazineler!'), g=('Her halının', 'bir hikâyesi var'), h=('Dükkânını ve', 'avlunu döşe')),
  en=dict(a=('Scrub it', 'into foam!'), b=('Rinse and reveal', 'the pattern!'), c=('Hang it up', 'to dry!'), d=('Soak the mud', 'with the hose'), e=('Every stain', 'needs its own tool'), f=('Lost treasures', 'under the dirt!'), g=('Every rug', 'has a story'), h=('Decorate your shop', 'and courtyard'))),
 cay=dict(muzik='mus_cayocagi', parca=[('bas', .30, 3.45, 'a'), ('bas', 3.75, 3.55, 'a2'), ('kazandin', 1.75, 1.75, 'b'), ('sira', 1.15, 3.35, 'c'), ('kapak', .55, 3.6, 'd'), ('yolculuk', .40, 1.8, 'e'), ('siparis', .25, 1.75, 'f'), ('ana', .45, 1.95, '')],
  tr=dict(a=('Çayları sırala,', 'renkleri birleştir!'), a2=('Müşterin çayını', 'keyifle içsin!'), b=('Az hamleyle bitir,', 'üç yıldızı kap!'), c=('Sıra Bende!', 'Müşteriler sırayla ister'), d=('Kapak, buğu,', 'kesme şeker'), e=("Rize'den İstanbul'a", 'çay yolculuğu'), f=('Haftanın Siparişi:', 'büyük ikramı kap!')),
  en=dict(a=('Sort the tea', 'color by color!'), a2=('Serve your guests', 'a perfect glass!'), b=('Fewer moves,', 'three stars!'), c=('My Turn!', 'Serve guests in order'), d=('Lids, steam,', 'sugar cubes'), e=('A tea journey', 'from Rize to Istanbul'), f=('Orders of the Week:', 'earn a big treat!'))))

def wav(y):
    r = subprocess.run(['ffmpeg', '-v', 'error', '-i', y, '-f', 'f32le', '-ac', '2', '-ar', str(SR), '-'], capture_output=True).stdout; return np.frombuffer(r, np.float32).reshape(-1, 2)
def bul(oyun, ad):
    for u in ('.ogg', '.wav', '.mp3'):
        if os.path.exists(R[oyun] + 'Audio/' + ad + u): return R[oyun] + 'Audio/' + ad + u
def perde(x, p):
    if abs(p - 1) < .01: return x
    i = np.arange(0, len(x) - 1, p); return np.stack([np.interp(i, np.arange(len(x)), x[:, q]) for q in (0, 1)], 1).astype(np.float32)
def oku(ham, dil):
    olay, dongu, sahne = [], {}, {'bas': 0}
    for s in open(f'{ham}/sesler_{dil}.txt'):
        p = s.split()
        if not p: continue
        k = int(p[0])
        if p[1][0] == '#': sahne[p[1][1:].split('|')[0]] = k
        elif p[1][0] == '~': dongu.setdefault(p[1][1:], {})[k] = (float(p[2]), float(p[3]))
        else: olay.append((k, p[1], float(p[2]), float(p[3])))
    return olay, dongu, sahne
def ses(oyun, P, olay, dongu, muzik):
    """P: [(ham kare basi, kare sayisi)]"""
    N = int(sum(n for _, n in P) / FPS * SR); top = np.zeros((N, 2), np.float32); cep = {}; t = 0
    for a, n in P:
        for k, ad, v, p in olay:
            if not a <= k < a + n: continue
            if ad not in cep: y = bul(oyun, ad); cep[ad] = wav(y) if y else None
            if cep[ad] is None: print('ses yok', ad); continue
            x = perde(cep[ad], p); i = int((t + k - a) / FPS * SR); m = min(len(x), N - i); m > 0 and top.__setitem__(slice(i, i + m), top[i:i + m] + x[:m] * v)
        for ad, D in dongu.items():
            y = bul(oyun, ad)
            if ad not in cep: cep[ad] = wav(y) if y else None
            x = cep[ad]
            if x is None: continue
            g = np.array([D.get(a + j, (0, 1))[0] for j in range(n)] + [0]); 
            if g.max() <= 0: continue
            m = int(n / FPS * SR); z = np.interp(np.arange(m) / SR * FPS, np.arange(len(g)), g); f = int(.03 * SR); z[:f] *= np.linspace(0, 1, f); z[-f:] *= np.linspace(1, 0, f); i = int(t / FPS * SR); m = min(m, N - i); bas = int(a / FPS * SR) % len(x); y2 = np.take(x, np.arange(bas, bas + m), axis=0, mode='wrap'); top[i:i + m] += y2 * z[:m, None].astype(np.float32)
        t += n
    mz = wav(bul(oyun, muzik)); mz = np.tile(mz, (N // len(mz) + 1, 1))[:N].copy(); g = np.ones(N, np.float32); f = int(1.0 * SR); g[-f:] = np.linspace(1, 0, f) ** 1.5; f = int(.15 * SR); g[:f] = np.linspace(0, 1, f); e = np.ones(N, np.float32); f = int(.35 * SR); e[-f:] = np.linspace(1, 0, f)
    return top * e[:, None] + mz * (g * .50)[:, None]
def yazi(o, iki, punto=88, enb=800):
    R_ = o['renk']
    while True:
        c = max(3, round(punto * .085)); A = [M.satir(s, punto, o['font'], R_[2 * i], R_[2 * i + 1], o['ink'], c)[0] for i, s in enumerate(iki)]
        if max(a.width for a in A) <= enb or punto < 24: break
        punto -= 2
    adim = round(punto * 1.05); w = max(a.width for a in A) + 60; h = adim + A[1].height + 60; im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    for i, a in enumerate(A): im.alpha_composite(a, ((w - a.width) // 2, 30 + i * adim))
    g = Image.new('RGBA', (w, h), (0, 0, 0, 0)); g.putalpha(im.split()[3].filter(ImageFilter.GaussianBlur(punto * .10)).point(lambda v: int(v * .60))); s = Image.new('RGBA', (w, h), (0, 0, 0, 0)); s.alpha_composite(g, (0, round(punto * .06))); s.alpha_composite(im); return cv2.cvtColor(np.array(s), cv2.COLOR_RGBA2BGRA)
def bindir(kare, im, cx, cy, al):
    h, w = im.shape[:2]; x0, y0 = int(round(cx - w / 2)), int(round(cy - h / 2)); X0, Y0, X1, Y1 = max(0, x0), max(0, y0), min(W, x0 + w), min(H, y0 + h); p = im[Y0 - y0:Y1 - y0, X0 - x0:X1 - x0]; a = (p[..., 3:].astype(np.uint16) * int(al * 256)) >> 8; r = kare[Y0:Y1, X0:X1]; r[:] = ((p[..., :3].astype(np.uint16) * a + r.astype(np.uint16) * (255 - a) + 127) // 255).astype(np.uint8)
def pop(t, s=.26): x = min(1, t / s); return .72 + .28 * (1 + 2.0 * (x - 1) ** 3 + 1.0 * (x - 1) ** 2)
def yap(oyun, dil, ham, cikis, onz=None):
    k = K[oyun]; o = M.O[oyun]; olay, dongu, sahne = oku(ham, dil); P = [(sahne[s] + round(b * FPS), round(u * FPS), y) for s, b, u, y in k['parca']]; top = sum(n for _, n, _ in P); assert top / FPS <= 29.9, top / FPS
    yy = np.arange(H) / H; band = (np.clip((yy - .755) / .115, 0, 1) ** 1.2 * .80 * 255).astype(np.uint16)[:, None, None]; ink = np.array(o['ink'][::-1], np.uint16)[None, None]
    Y = {y: yazi(o, k[dil][y]) for _, _, y in P if y}; au = f'/tmp/onz_{os.getpid()}.wav'; import wave
    s = ses(oyun, [(a, n) for a, n, _ in P], olay, dongu, k['muzik']); s = s / max(1, np.abs(s).max() / .98)
    with wave.open(au, 'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((s * 32767).astype(np.int16).tobytes())
    en = subprocess.Popen(['ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'bgr24', '-s', f'{W}x{H}', '-r', str(FPS), '-i', '-', '-i', au, '-af', 'loudnorm=I=-15:TP=-1.5:LRA=9', '-ar', '48000', '-c:v', 'libx264', '-preset', 'medium', '-crf', '17', '-profile:v', 'high', '-level', '4.0', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '256k', '-ac', '2', '-movflags', '+faststart', '-shortest', cikis], stdin=subprocess.PIPE)
    son = None; KN = []
    for si, (a, n, y) in enumerate(P):
        rd = subprocess.Popen(['ffmpeg', '-v', 'error', '-ss', f'{a / FPS:.4f}', '-i', f'{ham}/sessiz_{dil}.mp4', '-frames:v', str(n), '-f', 'rawvideo', '-pix_fmt', 'bgr24', '-'], stdout=subprocess.PIPE); u = None
        ayni = si > 0 and P[si - 1][2] == y; sonra = si + 1 < len(P) and P[si + 1][2] == y
        for i in range(n):
            q = rd.stdout.read(W * H * 3)
            if len(q) == W * H * 3: u = np.frombuffer(q, np.uint8).reshape(H, W, 3)
            kare = u.copy(); t = i / FPS; kal = (n - i) / FPS
            if y:
                al = min(1, t / .12) if not ayni else 1; al = min(al, kal / .10) if not sonra else al; b0 = int(H * .755); kare[b0:] = ((kare[b0:].astype(np.uint16) * (255 - (band[b0:] * int(al * 256) >> 8)) + ink * (band[b0:] * int(al * 256) >> 8) + 127) // 255).astype(np.uint8)
                g = pop(t) if not ayni else 1; im = Y[y] if g > .999 else cv2.resize(Y[y], None, fx=g, fy=g, interpolation=cv2.INTER_LINEAR); bindir(kare, im, W / 2, H * .905, al)
            if si and i < 4: kare = cv2.addWeighted(kare, (i + 1) / 5, son, 1 - (i + 1) / 5, 0)
            en.stdin.write(kare.tobytes()); 
            if i == n // 2: KN.append(cv2.resize(kare, (W // 3, H // 3), interpolation=cv2.INTER_AREA))
        son = kare; rd.stdout.close(); rd.wait()
    en.stdin.close(); en.wait(); os.remove(au); print(cikis, f'{top / FPS:.1f} sn', os.path.getsize(cikis) // 1024, 'KB')
    if onz: cv2.imwrite(onz, np.hstack(KN), [1, 86])
if __name__ == '__main__': yap(*sys.argv[1:6])
