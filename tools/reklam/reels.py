"""Cay Ocagi Reels / TikTok: gelistirici hikayesi (1080x1920, ~24 sn, yazi + muzik).
python3 reels.py <oynanabilir_kare_klasoru> <oyun_sessiz.mp4> <oyun_sesler.txt> <cikis.mp4>"""
import sys, os, math, subprocess, wave, glob
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont

pdir, gvid, gses, out = sys.argv[1:5]
CAY = "/home/claude/cayocagi/CayOcagi/Resources" if False else "/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources"
ART = CAY + "/Art/"
FONT = CAY + "/Fonts/Baloo2-ExtraBold.ttf"
W, H, FPS, SR = 1080, 1920, 30, 48000


def font(sz):
    return ImageFont.truetype(FONT, sz)


def caption(s, sz=78, fill=(255, 255, 255), maxw=900, bg=(20, 10, 4, 190)):
    """Reels tarzi yazi: koyu yari saydam kutu icinde kalin yazi"""
    f = font(sz)
    d0 = ImageDraw.Draw(Image.new("RGBA", (8, 8)))
    words, lines, cur = s.split(), [], ""
    for w_ in words:
        t = (cur + " " + w_).strip()
        if d0.textlength(t, font=f) > maxw and cur:
            lines.append(cur); cur = w_
        else:
            cur = t
    lines.append(cur)
    lh = int(sz * 1.18)
    tw = int(max(d0.textlength(l, font=f) for l in lines))
    pad = 34
    im = Image.new("RGBA", (tw + pad * 2, lh * len(lines) + pad * 2 - int(sz * 0.12)), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([0, 0, im.width - 1, im.height - 1], 34, fill=bg)
    for i, l in enumerate(lines):
        lw = d.textlength(l, font=f)
        d.text(((im.width - lw) / 2, pad - int(sz * 0.18) + i * lh), l, font=f, fill=fill)
    return cv2.cvtColor(np.array(im), cv2.COLOR_RGBA2BGRA)


def blend(fr, ov, cx, cy, scale=1.0, alpha=1.0):
    if alpha <= 0.01 or scale <= 0.01:
        return
    if abs(scale - 1) > 0.01:
        ov = cv2.resize(ov, None, fx=scale, fy=scale, interpolation=cv2.INTER_LINEAR)
    h, w = ov.shape[:2]
    x0, y0 = int(cx - w / 2), int(cy - h / 2)
    xa, ya, xb, yb = max(0, x0), max(0, y0), min(fr.shape[1], x0 + w), min(fr.shape[0], y0 + h)
    if xb <= xa or yb <= ya:
        return
    o = ov[ya - y0:yb - y0, xa - x0:xb - x0]
    a = (o[:, :, 3:4].astype(np.float32) / 255) * alpha
    reg = fr[ya:yb, xa:xb].astype(np.float32)
    fr[ya:yb, xa:xb] = (reg * (1 - a) + o[:, :, :3].astype(np.float32) * a).astype(np.uint8)


def pop(t, dur):
    if t < 0 or t > dur:
        return 0, 0
    if t < 0.22:
        k = t / 0.22
        return 0.7 + 0.36 * math.sin(k * math.pi / 2) - 0.06 * k, min(1, k * 2.5)
    return 1.0, min(1, (dur - t) / 0.18)


def cover(img, zoom=1.0, cx=0.5, cy=0.5):
    """resmi 1080x1920'ye kaplatarak kirp (zoom ile yakinlas)"""
    h, w = img.shape[:2]
    s = max(W / w, H / h) * zoom
    rw, rh = int(w * s), int(h * s)
    r = cv2.resize(img, (rw, rh), interpolation=cv2.INTER_AREA if s < 1 else cv2.INTER_LINEAR)
    x0 = int((rw - W) * cx); y0 = int((rh - H) * cy)
    x0 = max(0, min(rw - W, x0)); y0 = max(0, min(rh - H, y0))
    return r[y0:y0 + H, x0:x0 + W].copy()


def load_rgba(p, size=None):
    im = Image.open(p).convert("RGBA")
    if size:
        im = im.resize(size, Image.LANCZOS)
    return cv2.cvtColor(np.array(im), cv2.COLOR_RGBA2BGRA)


# ---------- kaynaklar ----------
pano_a = cv2.imread("/home/claude/cayocagi/magaza/v2/pano_a.png")
pano_b = cv2.imread("/home/claude/cayocagi/magaza/v2/pano_b.png")
usta_cheer = load_rgba(ART + "usta_cheer.png", (760, 760))
usta_proud = load_rgba(ART + "usta_proud.png", (700, 700))
logo = Image.open(ART + "home_title.png").convert("RGBA"); logo = logo.resize((860, int(860 * logo.height / logo.width)), Image.LANCZOS)
logo = cv2.cvtColor(np.array(logo), cv2.COLOR_RGBA2BGRA)
icon = Image.open(ART + "app_icon_1024.png").convert("RGBA").resize((330, 330), Image.LANCZOS)
m = Image.new("L", (330, 330), 0); ImageDraw.Draw(m).rounded_rectangle([0, 0, 329, 329], 74, fill=255); icon.putalpha(m)
icon = cv2.cvtColor(np.array(icon), cv2.COLOR_RGBA2BGRA)
glass = load_rgba(ART + "glass.png")
gmask = np.array(Image.open(ART + "glass_mask.png").split()[3])
pframes = sorted(glob.glob(pdir + "/*.jpg"))
pses = [l.split() for l in open(pdir + "/sesler.txt") if l.strip()]

cap = cv2.VideoCapture(gvid); gfr = []
while True:
    ok, f = cap.read()
    if not ok: break
    gfr.append(f)
marks, gs = {}, []
for l in open(gses):
    p = l.split()
    if len(p) == 2 and p[1].startswith("#"): marks[p[1][1:]] = int(p[0])
    elif len(p) >= 4: gs.append((int(p[0]), p[1], float(p[2]), float(p[3])))


def game916(f):
    h, w = f.shape[:2]
    sc = H / h
    fg = cv2.resize(f, (int(w * sc), H))
    bg = cv2.resize(cv2.GaussianBlur(cv2.resize(f, (w // 8, h // 8)), (0, 0), 5), (W, H))
    bg = (bg * 0.55).astype(np.uint8)
    x0 = (W - fg.shape[1]) // 2
    bg[:, x0:x0 + fg.shape[1]] = fg
    return bg


# ---------- sahne listesi: (sure_sn, cizici, yazi, yazi_y) ----------
events = []   # (kare, ses, vol, pitch)
scenes = []

# 1) kanca: Rize manzarasi + usta, yavas yakinlasma
def s_hook(i, n):
    t = i / n
    fr = cover(pano_a, 1.18 + 0.08 * t, 0.42, 0.5)
    s, a = pop(i / FPS - 0.35, 99)
    blend(fr, usta_cheer, W / 2 + 120, H - 470 + 10 * math.sin(i / 9), s, a)
    return fr
scenes.append((2.6, s_hook, "Türk çay ocağını mobil oyuna çevirdim", 560))

# 2) bardak: tek bardak, katman katman dolar
cols = [(28, 52, 200), (66, 197, 245), (230, 123, 47), (58, 214, 181)]   # BGR: tavsan kani, acik cay, mavi, ihlamur
gh, gw = glass.shape[:2]
GS = 1.55
gl = cv2.resize(glass, None, fx=GS, fy=GS)
mk = cv2.resize(gmask, (gl.shape[1], gl.shape[0]))
ytop, ybot = int(118 / 880 * gl.shape[0]), int(792 / 880 * gl.shape[0])
rows = (mk > 128).sum(1).astype(np.float64)
cum = np.cumsum(rows[::-1])  # alttan alan
full = rows[ytop:ybot].sum()
def level_row(v):  # v: 0..4 birim -> satir
    target = v / 4 * full
    k = np.searchsorted(cum, target)
    return gl.shape[0] - 1 - k
bgw = cv2.GaussianBlur(cv2.resize(cv2.imread(ART + "bg_garden.png"), (W, H)), (0, 0), 6)
bgw = (bgw * 0.7).astype(np.uint8)
def s_glass(i, n):
    fr = bgw.copy()
    t = i / FPS
    vol = min(4, max(0, (t - 0.45) * 2.0))
    liq = np.zeros((gl.shape[0], gl.shape[1], 4), np.uint8)
    prev = gl.shape[0]
    for L in range(4):
        v = min(vol, L + 1)
        if v <= L: break
        r = level_row(v)
        c = cols[L]
        liq[r:prev, :, :3] = c; liq[r:prev, :, 3] = 255
        # parlaklik bandi
        hl = np.linspace(0.75, 1.15, gl.shape[1])[None, :, None]
        liq[r:prev, :, :3] = np.clip(liq[r:prev, :, :3] * hl, 0, 255).astype(np.uint8)
        prev = r
    liq[:, :, 3] = (liq[:, :, 3].astype(np.uint16) * (mk > 128)).astype(np.uint8)
    cx, cy = W / 2, H / 2 + 120
    blend(fr, liq, cx, cy); blend(fr, gl, cx, cy)
    return fr
scenes.append((2.8, s_glass, "Önce ince belli bardağı tasarladık", 470))
for L in range(4):
    events.append(("rel", 2.6, 0.45 + L / 2.0, "sfx_pour_short", 0.45, 1.0 + 0.06 * L))

# 3) oynanis: oynanabilir kayittan, hafif yakin
p0 = int([p[0] for p in pses if p[1] == "sfx_select"][0])
PSTART, PLEN = max(0, p0 - 8), int(4.2 * FPS)
def s_play(i, n):
    f = cv2.imread(pframes[min(len(pframes) - 1, PSTART + i)])
    return cover(f, 1.12, 0.5, 0.62)
scenes.append((PLEN / FPS, s_play, "Çayları renklerine göre ayırıyorsun", 380))
for p in pses:
    k = int(p[0])
    if PSTART <= k < PSTART + PLEN:
        events.append(("abs_play", k - PSTART, p[1], float(p[2]), float(p[3])))

# 4-6) oyun kesitleri
for key, txt, dd in [("demleme", "Demlenen bardaklar", 1.4), ("bugu", "Buğulu camlar", 1.2), ("seker", "Kesme şekerler", 1.4)]:
    a = marks[key] + int(0.9 * FPS); L = int(dd * FPS)
    def s_g(i, n, a=a):
        return game916(gfr[min(len(gfr) - 1, a + i)])
    scenes.append((L / FPS, s_g, txt, 1430))
    for (gf, nm, v, pi) in gs:
        if a <= gf < a + L:
            events.append(("abs_game", key, gf - a, nm, v, pi))

# 7) yolculuk: Istanbul manzarasi kayarak
def s_ist(i, n):
    t = i / n
    return cover(pano_b, 1.05, 0.25 + 0.5 * t, 0.5)
scenes.append((2.7, s_ist, "Rize'den İstanbul'a bir çay yolculuğu", 560))

# 8) kapanis
def s_end(i, n):
    t = i / FPS
    fr = cover(pano_a, 1.0, 0.5, 0.5)
    fr = (cv2.GaussianBlur(fr, (0, 0), 12) * 0.5).astype(np.uint8)
    s, a = pop(t, 99); blend(fr, logo, W / 2, 400, s, a)
    s, a = pop(t - 0.15, 99); blend(fr, icon, W / 2, 770 + 6 * math.sin(t * 3), s, a)
    s, a = pop(t - 0.4, 99); blend(fr, usta_proud, W / 2, H - 290, s, a)
    return fr
END_TXT = [("Link profilde", 1040, 0.35, (255, 255, 255)), ("ya da App Store'da ara:", 1160, 0.6, (255, 255, 255)), ("Çay Ocağı: Bardak Sırala", 1280, 0.8, (255, 226, 138))]
scenes.append((4.0, s_end, None, 0))

# ---------- kareleri yaz ----------
sil = "/tmp/_reels_v.mp4"
ff = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "bgr24", "-s", f"{W}x{H}", "-r", str(FPS), "-i", "-",
                       "-c:v", "libx264", "-preset", "medium", "-crf", "18", "-pix_fmt", "yuv420p", sil], stdin=subprocess.PIPE)
fi = 0
starts = []
for si, (dur, fn, txt, ty) in enumerate(scenes):
    n = int(round(dur * FPS)); starts.append(fi)
    ov = caption(txt) if txt else None
    ends = [(caption(s, 70, c, bg=(20, 10, 4, 170)), y, d) for s, y, d, c in END_TXT] if txt is None else []
    for i in range(n):
        fr = fn(i, n)
        if si > 0 and i < 3:   # kisa beyaz gecis
            fr = cv2.addWeighted(fr, 1 - (3 - i) * 0.18, np.full_like(fr, 255), (3 - i) * 0.18, 0)
        if ov is not None:
            s, a = pop(i / FPS - 0.1, dur - 0.1)
            blend(fr, ov, W / 2, ty, s, a)
        for o2, y2, d2 in ends:
            s, a = pop(i / FPS - d2, 99); blend(fr, o2, W / 2, y2, s, a)
        ff.stdin.write(fr.tobytes()); fi += 1
ff.stdin.close(); ff.wait()
print("sure", round(fi / FPS, 2), "sn")

# ---------- ses ----------
def load(path):
    with wave.open(path) as w_:
        n, ch, sw_, sr = w_.getnframes(), w_.getnchannels(), w_.getsampwidth(), w_.getframerate(); raw = w_.readframes(n)
    if sw_ == 2: a = np.frombuffer(raw, np.int16).astype(np.float32) / 32768
    elif sw_ == 3:
        b = np.frombuffer(raw, np.uint8).reshape(-1, 3)
        a = ((b[:, 0].astype(np.int32) | (b[:, 1].astype(np.int32) << 8) | (b[:, 2].astype(np.int32) << 16)) << 8 >> 8).astype(np.float32) / 8388608
    else: a = np.frombuffer(raw, np.int32).astype(np.float32) / 2147483648
    a = a.reshape(-1, ch)
    if ch == 1: a = np.repeat(a, 2, 1)
    if sr != SR:
        idx = np.arange(0, len(a), sr / SR); a = np.stack([np.interp(idx, np.arange(len(a)), a[:, c]) for c in range(2)], 1)
    return a

def load_mp3(p):
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", p, "-ar", str(SR), "-ac", "2", "/tmp/_vo.wav"], check=True)
    return load("/tmp/_vo.wav")

N = int(fi / FPS * SR)
mix = np.zeros((N, 2), np.float32)
mus = load(CAY + "/Audio/mus_cayocagi.wav")
while len(mus) < N: mus = np.concatenate([mus, mus])
mus = mus[:N] * 0.3
fo = int(1.2 * SR); mus[-fo:] *= np.linspace(1, 0, fo)[:, None]
mix += mus
idx_game = {k: starts[3 + j] for j, k in enumerate(["demleme", "bugu", "seker"])}
abs_ev = []
for e in events:
    if e[0] == "rel": abs_ev.append((int(starts[1] * 1 + e[2] * FPS), e[3], e[4], e[5]))
    elif e[0] == "abs_play": abs_ev.append((starts[2] + e[1], e[2], e[3], e[4]))
    elif e[0] == "abs_game": abs_ev.append((idx_game[e[1]] + e[2], e[3], e[4], e[5]))
abs_ev.append((starts[-1] + 2, "sfx_star", 0.8, 1.0))
abs_ev.append((starts[-1] + int(0.5 * FPS), "sfx_coin", 0.6, 1.0))
VO = os.environ.get("VO")
if VO:
    vo = load_mp3(VO)
    for sc, dly, a0, a1 in [(0, 0.35, 0.0, 1.98), (1, 0.3, 2.2, 4.3), (2, 0.3, 4.4, 7.72), (3, 0.15, 7.92, 9.12), (4, 0.1, 9.22, 10.12),
                            (5, 0.1, 10.25, 11.12), (6, 0.3, 11.45, 13.75), (7, 0.3, 13.97, 15.75)]:
        seg = vo[int(a0 * SR):int(a1 * SR)].copy()
        fl = int(0.03 * SR); seg[:fl] *= np.linspace(0, 1, fl)[:, None]; seg[-fl:] *= np.linspace(1, 0, fl)[:, None]
        s0 = int((starts[sc] / FPS + dly) * SR); e0 = min(N, s0 + len(seg))
        mix[s0:e0] += seg[:e0 - s0] * 1.1
    VO2 = os.environ.get("VO2")
    if VO2:
        v2 = load_mp3(VO2); seg = v2[int(2.28 * SR):int(3.26 * SR)].copy()
        fl = int(0.03 * SR); seg[:fl] *= np.linspace(0, 1, fl)[:, None]; seg[-fl:] *= np.linspace(1, 0, fl)[:, None]
        s0 = int((starts[7] / FPS + 2.3) * SR); e0 = min(N, s0 + len(seg)); mix[s0:e0] += seg[:e0 - s0] * 1.1
cache = {}
for f_, nm, v, pi in abs_ev:
    pth = CAY + f"/Audio/{nm}.wav"
    if not os.path.exists(pth): continue
    if nm not in cache: cache[nm] = load(pth)
    c = cache[nm]
    if abs(pi - 1) > 0.01:
        ix = np.arange(0, len(c), pi); c = np.stack([np.interp(ix, np.arange(len(c)), c[:, k]) for k in range(2)], 1)
    s0 = int(f_ / FPS * SR); e0 = min(N, s0 + len(c))
    if s0 < N: mix[s0:e0] += c[:e0 - s0] * v * 0.85
pk = np.abs(mix).max()
if pk > 0.95: mix *= 0.95 / pk
with wave.open("/tmp/_reels_a.wav", "wb") as w_:
    w_.setnchannels(2); w_.setsampwidth(2); w_.setframerate(SR); w_.writeframes((mix * 32767).astype(np.int16).tobytes())
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", sil, "-i", "/tmp/_reels_a.wav", "-c:v", "copy", "-c:a", "aac", "-b:a", "192k",
                "-movflags", "+faststart", "-shortest", out], check=True)
print("bitti", out)
