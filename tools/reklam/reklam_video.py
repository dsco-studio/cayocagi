"""Cay Ocagi reklam videosu (9:16 1080x1920 + 1:1 1080x1080).
python3 reklam_video.py <dil> <oynanabilir_kare_klasoru> <oyun_sessiz.mp4|-> <oyun_sesler.txt|-> <cikis_klasoru>
Bolumler: A) oynanabilir kayit + kanca yazilari  B) gercek oyun kesitleri + basliklar  C) bitis karti"""
import sys, os, subprocess, wave, math, glob
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter

lang, pdir, gvid, gses, odir = sys.argv[1:6]
os.makedirs(odir, exist_ok=True)
CAY = "/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources"
FONT = CAY + "/Fonts/Baloo2-ExtraBold.ttf"
W, H, FPS = 1080, 1920, 30
SR = 48000

TX = {
    "tr": dict(hook="Bunu çözebilir misin?", tap="Dokun, dök, sırala!", cozy="Rahatlatan çay bulmacası",
               demleme="Demlenen bardaklar", bugu="Buğulu bardaklar", seker="Kesme şekerler", yolculuk="Rize'den İstanbul'a",
               head="Yüzlerce bölüm seni bekliyor", cta="HEMEN İNDİR", store="App Store'da"),
    "en": dict(hook="Can you sort this?", tap="Tap. Pour. Sort.", cozy="The cozy tea puzzle",
               demleme="Brewing glasses", bugu="Steamy glasses", seker="Sugar cubes", yolculuk="From Rize to Istanbul",
               head="Hundreds of levels await", cta="PLAY NOW", store="On the App Store"),
}[lang]


def font(sz):
    return ImageFont.truetype(FONT, sz)


def text_img(s, sz, fill=(255, 255, 255), stroke=(62, 26, 8), sw=None, maxw=980):
    f = font(sz)
    sw = sw if sw is not None else max(4, sz // 9)
    words, lines, cur = s.split(), [], ""
    d0 = ImageDraw.Draw(Image.new("RGBA", (10, 10)))
    for w_ in words:
        t = (cur + " " + w_).strip()
        if d0.textlength(t, font=f) > maxw and cur:
            lines.append(cur); cur = w_
        else:
            cur = t
    lines.append(cur)
    lh = int(sz * 1.12)
    wmax = int(max(d0.textlength(l, font=f) for l in lines)) + sw * 2 + 24
    im = Image.new("RGBA", (wmax, lh * len(lines) + sw * 2 + int(sz * 0.35)), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for i, l in enumerate(lines):
        lw = d.textlength(l, font=f)
        x, y = (wmax - lw) / 2, sw + i * lh
        # golge
        d.text((x + 5, y + 8), l, font=f, fill=(0, 0, 0, 110), stroke_width=sw, stroke_fill=(0, 0, 0, 110))
        d.text((x, y), l, font=f, fill=fill, stroke_width=sw, stroke_fill=stroke)
    return im


def pill(im, pad=34, col=(40, 18, 6, 175)):
    w_, h_ = im.width + pad * 2, im.height + pad
    b = Image.new("RGBA", (w_, h_), (0, 0, 0, 0))
    ImageDraw.Draw(b).rounded_rectangle([0, 0, w_ - 1, h_ - 1], h_ // 2, fill=col)
    b.alpha_composite(im, (pad, pad // 2 + 4))
    return b


def to_bgra(im):
    a = np.array(im)
    return cv2.cvtColor(a, cv2.COLOR_RGBA2BGRA)


def blend(fr, ov, cx, cy, scale=1.0, alpha=1.0):
    """ov: BGRA numpy, merkez (cx, cy)"""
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
    """yazi animasyonu: olcek, saydamlik"""
    if t < 0 or t > dur:
        return 0, 0
    if t < 0.28:
        k = t / 0.28
        sc = 0.55 + 0.6 * k - 0.15 * k * k * 2.2 if k < 0.75 else 1.0 + 0.08 * (1 - (k - 0.75) / 0.25)
        sc = 0.55 + 0.53 * math.sin(k * math.pi / 2) if k < 1 else 1
        return min(1.1, sc + (0.06 * math.sin(k * math.pi))), min(1, k * 2)
    out = dur - t
    return 1.0, min(1, out / 0.2)


# ---------------- A: oynanabilir kayit ----------------
frames_a = sorted(glob.glob(pdir + "/*.jpg"))
ses_a = [l.split() for l in open(pdir + "/sesler.txt") if l.strip()]
# kazanma: son 'sfx_star' sesi; ondan 1.6 sn sonra kes
win_f = min([int(p[0]) for p in ses_a if p[1] == "sfx_star"] or [len(frames_a) - 50])
end_a = min(len(frames_a), win_f + int(1.6 * FPS))
frames_a = frames_a[:end_a]
first_tap = min(int(p[0]) for p in ses_a if p[1] == "sfx_select")

cap_a = [(0, first_tap + 8, TX["hook"], 132, (255, 226, 138)),
         (first_tap + 12, first_tap + 12 + int(4.2 * FPS), TX["tap"], 120, (255, 255, 255)),
         (first_tap + 16 + int(4.2 * FPS), win_f - 4, TX["cozy"], 112, (255, 226, 138))]
cap_imgs = {}

# ---------------- B: oyun kesitleri ----------------
segs_b = []
if gvid != "-" and os.path.exists(gvid):
    marks = {}
    gs = []
    for l in open(gses):
        p = l.split()
        if len(p) == 2 and p[1].startswith("#"):
            marks[p[1][1:]] = int(p[0])
        elif len(p) >= 4:
            gs.append((int(p[0]), p[1], float(p[2]), float(p[3])))
    plan = [("demleme", 0.9, 2.0), ("bugu", 0.7, 1.9), ("seker", 0.7, 1.9), ("yolculuk", 0.3, 1.9)]
    if not marks:   # eski kayit: sabit araliklar
        marks = {"demleme": 0, "bugu": 150, "seker": 260, "yolculuk": 520}
    for key, off, dur in plan:
        if key in marks:
            s = marks[key] + int(off * FPS)
            segs_b.append((key, s, s + int(dur * FPS)))
    cap = cv2.VideoCapture(gvid)
    gframes = []
    while True:
        ok, f = cap.read()
        if not ok:
            break
        gframes.append(f)
    print("oyun karesi", len(gframes), "isaretler", marks)
else:
    gs, gframes = [], []


def fit_916(f):
    """886x1920 -> 1080x1920, yanlar bulanik"""
    h, w = f.shape[:2]
    if (w, h) == (W, H):
        return f
    sc = H / h
    fg = cv2.resize(f, (int(w * sc), H), interpolation=cv2.INTER_AREA)
    small = cv2.resize(f, (W // 8, H // 8), interpolation=cv2.INTER_AREA)
    bg = cv2.resize(cv2.GaussianBlur(small, (0, 0), 6), (W, H))
    bg = (bg * 0.6).astype(np.uint8)
    x0 = (W - fg.shape[1]) // 2
    bg[:, x0:x0 + fg.shape[1]] = fg
    return bg


# ---------------- C: bitis karti ----------------
ART = CAY + "/Art/"
bgc = cv2.imread(ART + "bg_garden.png")
bgc = cv2.resize(bgc, (W, H))
bgc = cv2.GaussianBlur(bgc, (0, 0), 14)
bgc = (bgc * 0.55).astype(np.uint8)
logo = Image.open(ART + "home_title.png").convert("RGBA"); logo = logo.resize((760, int(760 * logo.height / logo.width)), Image.LANCZOS)
icon = Image.open(ART + "app_icon_1024.png").convert("RGBA").resize((400, 400), Image.LANCZOS)
m = Image.new("L", (400, 400), 0); ImageDraw.Draw(m).rounded_rectangle([0, 0, 399, 399], 88, fill=255); icon.putalpha(m)
ic2 = Image.new("RGBA", (440, 450), (0, 0, 0, 0)); sh = Image.new("RGBA", (400, 400), (0, 0, 0, 120)); sh.putalpha(m.point(lambda v: v * 0.45))
ic2.alpha_composite(sh.filter(ImageFilter.GaussianBlur(10)), (20, 34)); ic2.alpha_composite(icon, (20, 14))
usta = Image.open(ART + "usta_proud.png").convert("RGBA").resize((460, 460), Image.LANCZOS)


def button(label, w_=660, h_=160):
    im = Image.new("RGBA", (w_ + 20, h_ + 30), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([10, 22, 10 + w_, 22 + h_], h_ // 2, fill=(40, 110, 30, 255))
    g = Image.new("RGBA", (w_, h_)); gd = ImageDraw.Draw(g)
    for y in range(h_):
        k = y / h_; gd.line([(0, y), (w_, y)], fill=(int(126 - 60 * k), int(224 - 55 * k), int(94 - 43 * k), 255))
    mk = Image.new("L", (w_, h_), 0); ImageDraw.Draw(mk).rounded_rectangle([0, 0, w_ - 1, h_ - 1], h_ // 2, fill=255)
    im.paste(g, (10, 8), mk)
    t = text_img(label, 92, sw=8)
    im.alpha_composite(t, ((im.width - t.width) // 2, 8 + (h_ - t.height) // 2 + 6))
    return im


ov_logo, ov_icon, ov_usta = to_bgra(logo), to_bgra(ic2), to_bgra(usta)
ov_head = to_bgra(text_img(TX["head"], 88, fill=(255, 226, 138), maxw=960))
ov_btn = to_bgra(button(TX["cta"]))
ov_store = to_bgra(text_img(TX["store"], 60, sw=5))
END_N = int(3.8 * FPS)


def end_frame(i):
    t = i / FPS
    fr = bgc.copy()
    s, a = pop(t - 0.0, 99); blend(fr, ov_logo, W / 2, 470, s, a)
    s, a = pop(t - 0.15, 99); blend(fr, ov_icon, W / 2, 875 + 8 * math.sin(t * 3), s, a)
    s, a = pop(t - 0.35, 99); blend(fr, ov_head, W / 2, 1175, s, a)
    s, a = pop(t - 0.55, 99)
    pulse = 1 + 0.05 * math.sin(max(0, t - 0.8) * 6.5)
    blend(fr, ov_btn, W / 2 + 105, 1385, s * pulse, a)
    s, a = pop(t - 0.7, 99); blend(fr, ov_store, W / 2 + 105, 1540, s, a)
    s, a = pop(t - 0.45, 99); blend(fr, ov_usta, 150, 1440, s, a)
    return fr


# ---------------- ses ----------------
def load(path):
    with wave.open(path) as w_:
        n, ch, sw_, sr = w_.getnframes(), w_.getnchannels(), w_.getsampwidth(), w_.getframerate()
        raw = w_.readframes(n)
    if sw_ == 2:
        a = np.frombuffer(raw, np.int16).astype(np.float32) / 32768
    elif sw_ == 3:
        b = np.frombuffer(raw, np.uint8).reshape(-1, 3)
        a = ((b[:, 0].astype(np.int32) | (b[:, 1].astype(np.int32) << 8) | (b[:, 2].astype(np.int32) << 16)) << 8 >> 8).astype(np.float32) / 8388608
    else:
        a = np.frombuffer(raw, np.int32).astype(np.float32) / 2147483648
    a = a.reshape(-1, ch)
    if ch == 1:
        a = np.repeat(a, 2, 1)
    if sr != SR:
        idx = np.arange(0, len(a), sr / SR)
        a = np.stack([np.interp(idx, np.arange(len(a)), a[:, c]) for c in range(2)], 1)
    return a


# ---------------- kareleri yaz ----------------
nA = len(frames_a)
nB = sum(e - s for _, s, e in segs_b)
total = nA + nB + END_N
print("kareler A", nA, "B", nB, "C", END_N, "toplam sn", round(total / FPS, 2))

out916 = os.path.join(odir, f"cayocagi_reklam_{lang}_9x16.mp4")
sil = "/tmp/_rk_sessiz.mp4"
ff = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "bgr24", "-s", f"{W}x{H}", "-r", str(FPS), "-i", "-",
                       "-c:v", "libx264", "-preset", "medium", "-crf", "18", "-pix_fmt", "yuv420p", sil], stdin=subprocess.PIPE)
events = []      # (kare, ses, vol, pitch)
fi = 0
for i, p in enumerate(frames_a):
    fr = cv2.imread(p)
    if fr.shape[1] != W:
        fr = cv2.resize(fr, (W, H))
    for k, (a0, a1, s, sz, col) in enumerate(cap_a):
        if a0 <= i < a1:
            if k not in cap_imgs:
                cap_imgs[k] = to_bgra(text_img(s, sz, fill=col))
            sc, al = pop((i - a0) / FPS, (a1 - a0) / FPS)
            blend(fr, cap_imgs[k], W / 2, 420, sc, al)
    ff.stdin.write(fr.tobytes()); fi += 1
for p in ses_a:
    if int(p[0]) < nA:
        events.append((int(p[0]), p[1], float(p[2]), float(p[3])))

for key, s, e in segs_b:
    ov = to_bgra(pill(text_img(TX[key], 88, fill=(255, 226, 138))))
    start = fi
    for j in range(s, min(e, len(gframes))):
        fr = fit_916(gframes[j]).copy()
        if j - s < 4:            # kisa beyaz flas gecisi
            fr = cv2.addWeighted(fr, 1 - (4 - (j - s)) * 0.15, np.full_like(fr, 255), (4 - (j - s)) * 0.15, 0)
        sc, al = pop((j - s) / FPS, (e - s) / FPS)
        blend(fr, ov, W / 2, 1500, sc, al)
        ff.stdin.write(fr.tobytes()); fi += 1
    for (gf, nm, vol, pit) in gs:
        if s <= gf < e:
            events.append((start + gf - s, nm, vol, pit))

endstart = fi
for i in range(END_N):
    ff.stdin.write(end_frame(i).tobytes()); fi += 1
events.append((endstart + 1, "sfx_star", 0.8, 1.0))
events.append((endstart + int(0.6 * FPS), "sfx_coin", 0.6, 1.0))
ff.stdin.close(); ff.wait()

L = fi / FPS
N = int(L * SR)
mix = np.zeros((N, 2), np.float32)
mus = load(CAY + "/Audio/mus_cayocagi.wav")
while len(mus) < N:
    mus = np.concatenate([mus, mus])
mus = mus[:N] * 0.45
fo = int(1.0 * SR)
mus[-fo:] *= np.linspace(1, 0.15, fo)[:, None]
mix += mus
cache = {}
for fr_, nm, vol, pit in events:
    if nm not in cache:
        pth = CAY + f"/Audio/{nm}.wav"
        cache[nm] = load(pth) if os.path.exists(pth) else None
    c = cache[nm]
    if c is None:
        continue
    if abs(pit - 1) > 0.01:
        idx = np.arange(0, len(c), pit)
        c = np.stack([np.interp(idx, np.arange(len(c)), c[:, k]) for k in range(2)], 1)
    s0 = int(fr_ / FPS * SR)
    if s0 >= N:
        continue
    e0 = min(N, s0 + len(c))
    mix[s0:e0] += c[:e0 - s0] * vol * 0.9
peak = np.abs(mix).max()
if peak > 0.95:
    mix *= 0.95 / peak
with wave.open("/tmp/_rk_ses.wav", "wb") as w_:
    w_.setnchannels(2); w_.setsampwidth(2); w_.setframerate(SR); w_.writeframes((mix * 32767).astype(np.int16).tobytes())
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", sil, "-i", "/tmp/_rk_ses.wav", "-c:v", "copy", "-c:a", "aac", "-b:a", "192k",
                "-movflags", "+faststart", "-shortest", out916], check=True)
# 1:1 (akis reklamlari): ortada 9:16 icerik, yanlar bulanik
out11 = out916.replace("9x16", "1x1")
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", out916, "-filter_complex",
                "[0:v]split[a][b];[a]scale=1080:1080:force_original_aspect_ratio=increase,crop=1080:1080,boxblur=28:3,eq=brightness=-0.15[bg];"
                "[b]crop=1080:1350:0:285,scale=-2:1080[fg];[bg][fg]overlay=(W-w)/2:0,format=yuv420p",
                "-c:v", "libx264", "-preset", "medium", "-crf", "19", "-c:a", "copy", "-movflags", "+faststart", out11], check=True)
# 4:5 (Instagram/Facebook akisi)
out45 = out916.replace("9x16", "4x5")
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", out916, "-vf", "crop=1080:1350:0:285,format=yuv420p",
                "-c:v", "libx264", "-preset", "medium", "-crf", "19", "-c:a", "copy", "-movflags", "+faststart", out45], check=True)
print("bitti", out916, round(L, 2), "sn")
