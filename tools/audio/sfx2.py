"""Cay Ocagi ses tasarimi v2 - tamamen sentez (lisans riski yok).
Modal sentez (cam, kasik, porselen), parcacikli sivi (Minnaert kabarciklari), Karplus-Strong
(ud / kanun), Freeverb benzeri yankı. 44.1 kHz mono WAV."""
import os, math
import numpy as np
from scipy import signal
from scipy.io import wavfile

SR = 44100
OUT = os.path.join(os.path.dirname(__file__), "out2")
os.makedirs(OUT, exist_ok=True)
R = np.random.default_rng(7)


def n_(sec): return int(SR * sec)
def tt(sec): return np.arange(n_(sec)) / SR


def lp(x, f, o=2):
    b, a = signal.butter(o, min(f, SR / 2 - 100) / (SR / 2), "low"); return signal.lfilter(b, a, x)
def hp(x, f, o=2):
    b, a = signal.butter(o, f / (SR / 2), "high"); return signal.lfilter(b, a, x)
def bp(x, lo, hi, o=2):
    b, a = signal.butter(o, [lo / (SR / 2), min(hi, SR / 2 - 100) / (SR / 2)], "band"); return signal.lfilter(b, a, x)


def pad(x, sec):
    out = np.zeros(max(len(x), n_(sec))); out[:len(x)] = x; return out


def mix(dst, src, at):
    i = int(at * SR)
    if i >= len(dst): return dst
    m = min(len(src), len(dst) - i)
    dst[i:i + m] += src[:m]
    return dst


def tailfade(y, frac=0.25):
    n = len(y); k = max(1, int(n * frac))
    y = y.copy(); y[-k:] *= 0.5 * (1 + np.cos(np.linspace(0, math.pi, k)))
    return y


def norm(x, peak):
    m = np.max(np.abs(x)) + 1e-9
    return x / m * peak


def write(name, x, peak=0.8):
    x = np.asarray(x, np.float64)
    x = x - np.mean(x)
    x = norm(x, peak)
    # yumusak baslangic/bitis (tiklama olmasin)
    f = min(len(x) // 10, n_(0.004))
    if f > 0:
        x[:f] *= np.linspace(0, 1, f)
    g = min(len(x) // 4, n_(0.02))
    x[-g:] *= np.linspace(1, 0, g)
    wavfile.write(os.path.join(OUT, name), SR, (x * 32767).astype(np.int16))
    print("yazildi", name, round(len(x) / SR, 2), "sn")


# ------------------------------------------------------------------ yankı (Freeverb benzeri)
def reverb(x, room=0.82, damp=0.35, wet=0.25, pre=0.012):
    combs = [1116, 1188, 1277, 1356, 1422, 1491, 1557, 1617]
    alls = [556, 441, 341, 225]
    xin = np.concatenate([np.zeros(n_(pre)), x, np.zeros(n_(2.2))])
    out = np.zeros_like(xin)
    for d in combs:
        d = int(d * SR / 44100)
        # sonumlu tarak: y[n] = x[n] + room*lp(y[n-d])  ~ lfilter ile yaklasik
        a = np.zeros(d + 1); a[0] = 1; a[-1] = -room
        y = signal.lfilter([1.0], a, xin)
        out += lp(y, 7000 * (1 - damp) + 1500, 1)
    out /= len(combs)
    for d in alls:
        d = int(d * SR / 44100)
        b = np.zeros(d + 1); b[0] = -0.5; b[-1] = 1
        a = np.zeros(d + 1); a[0] = 1; a[-1] = -0.5
        out = signal.lfilter(b, a, out)
    dry = np.concatenate([x, np.zeros(len(out) - len(x))])
    y = dry * (1 - wet * 0.5) + out * wet * 3.0
    # sondaki sessizligi kirp
    thr = np.max(np.abs(y)) * 0.0015
    nz = np.nonzero(np.abs(y) > thr)[0]
    return y[:nz[-1] + 1] if len(nz) else y


# ------------------------------------------------------------------ modal sentez
def modal(f0, ratios, amps, decays, dur, detune=0.0):
    t = tt(dur)
    y = np.zeros_like(t)
    for r, a, d in zip(ratios, amps, decays):
        f = f0 * r * (1 + R.uniform(-detune, detune))
        ph = R.uniform(0, 2 * math.pi)
        y += a * np.sin(2 * math.pi * f * t + ph) * np.exp(-t / d)
    return tailfade(y, 0.3)


def transient(dur=0.004, lo=2000, hi=12000, amp=1.0):
    x = R.normal(0, 1, n_(dur)) * np.exp(-np.arange(n_(dur)) / (SR * dur * 0.25))
    return tailfade(bp(x, lo, hi) * amp, 0.4)


GLASS = ([1.0, 2.32, 4.25, 6.63, 9.38], [1.0, 0.55, 0.32, 0.18, 0.08], [0.55, 0.32, 0.18, 0.10, 0.06])
SPOON = ([1.0, 2.76, 5.40, 8.93], [1.0, 0.6, 0.35, 0.2], [0.18, 0.10, 0.06, 0.04])
PORC = ([1.0, 1.59, 2.14, 2.83, 3.71], [1.0, 0.7, 0.45, 0.3, 0.15], [0.22, 0.16, 0.11, 0.08, 0.05])


def glass_tink(f0=2650, dur=0.9, vel=1.0):
    y = modal(f0, *GLASS, dur, detune=0.004) * vel
    y = mix(y, transient(0.003, 3000, 14000, 0.6 * vel), 0)
    return y


def spoon_clink(f0=3900, vel=1.0):
    y = modal(f0, *SPOON, 0.45, detune=0.01)
    y = mix(y, transient(0.002, 4000, 16000, 0.8), 0)
    return lp(y, 9000, 2) * vel


def porcelain(f0=1450, dur=0.5, vel=1.0):
    y = modal(f0, *PORC, dur, detune=0.006)
    thump = np.sin(2 * math.pi * 140 * tt(0.08)) * np.exp(-tt(0.08) / 0.018)
    y = mix(y * 0.55, thump * 0.9, 0)
    y = mix(y, transient(0.004, 1500, 9000, 0.5), 0)
    return y * vel


# ------------------------------------------------------------------ sivi
def bubble(f0, dur, rise=1.4, amp=1.0):
    """Minnaert kabarcigi: hizla sonen, perdesi yukselen sinus."""
    t = tt(dur)
    f = f0 * (1 + (rise - 1) * (t / dur))
    ph = 2 * math.pi * np.cumsum(f) / SR
    a = np.minimum(1, t / 0.0015) * np.exp(-t / (dur * 0.22))
    return tailfade(np.sin(ph) * a * amp, 0.2)


def pour(dur=0.9, fill_rise=True):
    N = n_(dur)
    t = np.arange(N) / SR
    # akinti govdesi: pembe-ish gurultu, hizli rastgele genlik
    w = R.normal(0, 1, N)
    pink = signal.lfilter([0.049922035, -0.095993537, 0.050612699, -0.004408786], [1, -2.494956002, 2.017265875, -0.522189400], w)
    am = lp(np.abs(R.normal(0, 1, N)), 30, 1)
    am = 0.55 + 0.9 * am / (am.max() + 1e-9)
    # bardak doldukca rezonans yukselir: alcak ve yuksek bant arasinda yumusak gecis
    k = np.linspace(0, 1, N) if fill_rise else np.full(N, 0.4)
    lo_b = bp(pink, 450, 1300)
    mid_b = bp(pink, 900, 2400)
    hi_b = bp(pink, 1600, 4200)
    body = lo_b * np.clip(1 - 2 * k, 0, 1) + mid_b * (1 - np.abs(2 * k - 1)) + hi_b * np.clip(2 * k - 1, 0, 1)
    body = body * am
    # kabarciklar
    bub = np.zeros(N)
    nb = int(dur * 70)
    for k in range(nb):
        at = R.uniform(0.0, dur * 0.95)
        fill = at / dur
        f0 = R.uniform(500, 1300) * (1 + 0.9 * fill)
        d = R.uniform(0.012, 0.035)
        bub = mix(bub, bubble(f0, d, R.uniform(1.2, 1.8), R.uniform(0.3, 1.0)), at)
    y = body * 0.6 + bub * 0.45
    env = np.minimum(1, t / 0.05) * np.minimum(1, (dur - t) / 0.12)
    y = hp(y * env, 180)
    return y


# ------------------------------------------------------------------ Karplus-Strong (ud / kanun)
def ks(freq, dur, bright=0.5, decay=0.996, body=True, amp=1.0):
    N = n_(dur)
    p = max(2, int(round(SR / freq)))
    buf = R.uniform(-1, 1, p)
    buf = lp(buf, 1500 + 9000 * bright, 1)
    y = np.zeros(N)
    # vektorize KS: periyot periyot doldur
    prev = buf.copy()
    i = 0
    while i < N:
        m = min(p, N - i)
        y[i:i + m] = prev[:m]
        nxt = decay * 0.5 * (prev + np.roll(prev, -1))
        prev = nxt
        i += p
    if body:
        # ud govdesi: alcak rezonanslar
        y = y + 0.35 * bp(y, 180, 420) + 0.2 * bp(y, 900, 1600)
    a = np.minimum(1, np.arange(N) / n_(0.003))
    return tailfade(y * a * amp, 0.2)


def note(nm):
    """'D4', 'Eb4', 'F#3' -> Hz"""
    names = {'C': 0, 'D': 2, 'E': 4, 'F': 5, 'G': 7, 'A': 9, 'B': 11}
    s = names[nm[0]]; i = 1
    if nm[1] == '#': s += 1; i = 2
    elif nm[1] == 'b': s -= 1; i = 2
    o = int(nm[i:])
    midi = 12 * (o + 1) + s
    return 440.0 * 2 ** ((midi - 69) / 12)


def pad_tone(freqs, dur, amp=1.0, cutoff=1200):
    t = tt(dur)
    y = np.zeros_like(t)
    for f in freqs:
        for dt in (-0.004, 0.0, 0.005):
            ph = R.uniform(0, 1)
            saw = 2 * ((t * f * (1 + dt) + ph) % 1) - 1
            y += saw
    y = lp(y, cutoff, 2)
    env = np.minimum(1, t / (dur * 0.35)) * np.minimum(1, (dur - t) / (dur * 0.35))
    return y * env * amp / (len(freqs) * 3)


def dum(amp=1.0):
    t = tt(0.35)
    f = 95 * np.exp(-t / 0.08) + 62
    y = np.sin(2 * math.pi * np.cumsum(f) / SR) * np.exp(-t / 0.13)
    y = mix(y, transient(0.006, 200, 2500, 0.25), 0)
    return tailfade(y * amp, 0.3)


def tek(amp=1.0):
    t = tt(0.12)
    y = bp(R.normal(0, 1, len(t)), 2500, 9000) * np.exp(-t / 0.018)
    y += 0.4 * np.sin(2 * math.pi * 1250 * t) * np.exp(-t / 0.025)
    return y * amp


# ================================================================== efektler
def make_sfx():
    # secme: hafif cam tink
    write("sfx_select.wav", reverb(glass_tink(2900, 0.5, 0.6), 0.6, 0.5, 0.12), 0.5)
    # birakma: bardak tabaga oturur
    y = porcelain(1520, 0.45, 0.9)
    y = mix(pad(y, 0.5), glass_tink(2500, 0.35, 0.18), 0.004)
    write("sfx_drop.wav", reverb(y, 0.55, 0.5, 0.10), 0.55)
    # dokme
    write("sfx_pour.wav", reverb(pour(1.05), 0.5, 0.6, 0.08), 0.75)
    write("sfx_pour_short.wav", reverb(pour(0.6), 0.5, 0.6, 0.08), 0.75)
    # hata: yumusak tahta "tok" + alcak iki nota (sert degil)
    t = tt(0.32)
    tok = np.sin(2 * math.pi * 760 * t) * np.exp(-t / 0.02) + 0.6 * np.sin(2 * math.pi * 1210 * t) * np.exp(-t / 0.012)
    hm = np.zeros(n_(0.34))
    for i, f in enumerate((233.0, 196.0)):
        tt_ = tt(0.16)
        tone = (np.sin(2 * math.pi * f * tt_) + 0.3 * np.sin(4 * math.pi * f * tt_)) * np.sin(math.pi * tt_ / 0.16) ** 1.5
        hm = mix(hm, tone * 0.45, 0.02 + i * 0.12)
    y = mix(pad(tok * 0.8, 0.36), lp(hm, 1400), 0)
    write("sfx_error.wav", reverb(y, 0.5, 0.6, 0.10), 0.55)
    # tamamlandi: kasikla bardaga "cin cin cin" + cam cinlamasi
    y = np.zeros(n_(1.6))
    for i, (f, v) in enumerate(((3900, 0.9), (4150, 0.75), (3950, 1.0))):
        y = mix(y, spoon_clink(f, v), 0.0 + i * 0.085)
    y = mix(y, glass_tink(2650, 1.3, 0.55), 0.17)
    write("sfx_complete.wav", reverb(y, 0.75, 0.4, 0.22), 0.7)
    # dokunma (UI): yumusak porselen tik
    t = tt(0.09)
    y = np.sin(2 * math.pi * 1850 * t) * np.exp(-t / 0.012) * 0.7 + transient(0.002, 3000, 12000, 0.4)[:1].sum() * 0
    y = mix(y, transient(0.0025, 2500, 10000, 0.5), 0)
    write("sfx_tap.wav", reverb(y, 0.4, 0.6, 0.06), 0.45)
    # seker: kucuk kristal tikirtilar
    y = np.zeros(n_(0.3))
    for i in range(3):
        f = R.uniform(5200, 6800)
        c = modal(f, [1, 2.1, 3.3], [1, 0.4, 0.2], [0.03, 0.02, 0.012], 0.12)
        y = mix(y, c * (0.9 - i * 0.2), i * 0.035 + R.uniform(0, 0.01))
    write("sfx_coin.wav", reverb(y, 0.55, 0.4, 0.15), 0.45)
    # demleme: kaynayan kabarciklar + buhar + yukselen parilti
    N = n_(1.2)
    y = np.zeros(N)
    for k in range(110):
        at = R.uniform(0, 0.95)
        y = mix(y, bubble(R.uniform(350, 900) * (1 + at * 0.4), R.uniform(0.02, 0.05), 1.5, R.uniform(0.3, 1)), at)
    hiss = bp(R.normal(0, 1, N), 3000, 9000) * np.minimum(1, tt(1.2) / 0.3) * np.exp(-tt(1.2) / 0.6) * 0.25
    y = y * 0.5 + hiss
    for i, nm in enumerate(("D6", "F#6", "A6")):
        y = mix(y, glass_tink(note(nm), 0.8, 0.25), 0.35 + i * 0.09)
    write("sfx_mix.wav", reverb(y, 0.7, 0.4, 0.2), 0.7)
    # bugu dagilir: buhar hissi + yumusak cinlama
    N = n_(0.8)
    nz = R.normal(0, 1, N)
    k = np.linspace(0, 1, N)
    y = bp(nz, 700, 1600) * (1 - k) + bp(nz, 2500, 6000) * k
    y *= np.sin(math.pi * np.linspace(0, 1, N)) ** 1.5 * 0.6
    y = mix(y, glass_tink(note("A6"), 0.7, 0.3), 0.32)
    write("sfx_reveal.wav", reverb(y, 0.7, 0.4, 0.2), 0.6)
    # kazandin: kanun arpeji (Hicaz) + kasik + akor
    y = np.zeros(n_(3.2))
    seq = ["D5", "Eb5", "F#5", "G5", "A5", "D6"]
    for i, nm in enumerate(seq):
        y = mix(y, ks(note(nm), 1.6, 0.75, 0.9975, True, 0.8), 0.02 + i * 0.085)
    for nm in ("D4", "A4", "D5", "F#5"):
        y = mix(y, ks(note(nm), 2.6, 0.5, 0.998, True, 0.55), 0.6)
    y = mix(y, pad_tone([note("D3"), note("A3"), note("F#4")], 2.4, 0.9, 1500), 0.5)
    for i in range(3):
        y = mix(y, spoon_clink(4000 + i * 180, 0.45), 0.62 + i * 0.07)
    write("sfx_win.wav", reverb(y, 0.8, 0.4, 0.25), 0.8)


# ================================================================== muzik
def make_music():
    bpm = 84.0
    beat = 60.0 / bpm
    bars = 16                    # 16 olcu ~ 45.7 sn dongu
    L = bars * 4 * beat
    total = L * 2 + 3.0          # iki tur cal, ikinciyi al (yankı kuyrugu dongunun basina tasar)
    y_k = np.zeros(n_(total))    # kanun / ud
    y_p = np.zeros(n_(total))    # pad
    y_d = np.zeros(n_(total))    # def/darbuka
    # akor dongusu (Kurdi / Hicaz renkli, sakin): her olcu bir akor
    prog = [("D3", ["D4", "F4", "A4"]), ("D3", ["D4", "F4", "A4"]), ("Bb2", ["Bb3", "D4", "F4"]), ("C3", ["C4", "Eb4", "G4"]),
            ("G2", ["G3", "Bb3", "D4"]), ("Eb3", ["Eb4", "G4", "Bb4"]), ("A2", ["A3", "C#4", "E4"]), ("A2", ["A3", "C#4", "E4"])]
    melody = [
        # (olcu, vurus, nota, uzunluk vurus)
        (0, 0, "A4", 1), (0, 1, "Bb4", 0.5), (0, 1.5, "A4", 0.5), (0, 2, "G4", 1), (0, 3, "F4", 1),
        (1, 0, "E4", 0.5), (1, 0.5, "F4", 0.5), (1, 1, "G4", 1), (1, 2, "A4", 2),
        (2, 0, "D5", 1), (2, 1, "C5", 0.5), (2, 1.5, "Bb4", 0.5), (2, 2, "A4", 1), (2, 3, "Bb4", 1),
        (3, 0, "C5", 1.5), (3, 1.5, "Bb4", 0.5), (3, 2, "A4", 0.5), (3, 2.5, "G4", 0.5), (3, 3, "A4", 1),
        (4, 0, "Bb4", 1), (4, 1, "A4", 0.5), (4, 1.5, "G4", 0.5), (4, 2, "F4", 1), (4, 3, "G4", 1),
        (5, 0, "Eb4", 0.5), (5, 0.5, "F4", 0.5), (5, 1, "G4", 1), (5, 2, "Bb4", 1), (5, 3, "A4", 1),
        (6, 0, "A4", 0.5), (6, 0.5, "Bb4", 0.5), (6, 1, "C#5", 1), (6, 2, "Bb4", 0.5), (6, 2.5, "A4", 0.5), (6, 3, "G4", 1),
        (7, 0, "A4", 3),
    ]
    for cycle in range(2):
        base = cycle * L
        for half in range(2):            # 8 olcu x 2
            off = base + half * 8 * 4 * beat
            for b, (bass, ch) in enumerate(prog):
                bt = off + b * 4 * beat
                # pad
                y_p = mix(y_p, pad_tone([note(x) for x in ch] + [note(bass)], 4 * beat + 0.6, 0.55, 900), bt)
                # kanun arpeji: 8'lik notalar
                arp = [ch[0], ch[1], ch[2], ch[1], ch[0], ch[1], ch[2], ch[1]]
                for k, nm in enumerate(arp):
                    f = note(nm) * 2
                    v = 0.32 if k % 2 == 0 else 0.22
                    y_k = mix(y_k, ks(f, 0.9, 0.45, 0.9955, False, v), bt + k * beat * 0.5)
                # bas (ud alt teli)
                y_k = mix(y_k, ks(note(bass), 2.2, 0.3, 0.998, True, 0.55), bt)
                # darbuka: Maksum hafif  D T . T D . T .
                pat = [(0, "D"), (0.5, "T"), (1.5, "T"), (2, "D"), (3, "T"), (3.5, "t")]
                for p, k in pat:
                    if k == "D": y_d = mix(y_d, dum(0.8), bt + p * beat)
                    elif k == "T": y_d = mix(y_d, tek(0.28), bt + p * beat)
                    else: y_d = mix(y_d, tek(0.18), bt + p * beat)
            # ezgi (ud) ikinci yarida ve ilk yarida farkli oktav
            if half == 1 or cycle == 1:
                for (bar, bt_, nm, ln) in melody:
                    f = note(nm) * (1 if half == 0 else 1)
                    st = off + bar * 4 * beat + bt_ * beat
                    y_k = mix(y_k, ks(f, ln * beat + 0.8, 0.45, 0.9975, True, 0.75), st)
            else:
                for (bar, bt_, nm, ln) in melody[::2]:
                    st = off + bar * 4 * beat + bt_ * beat
                    y_k = mix(y_k, ks(note(nm) * 2, ln * beat + 0.6, 0.6, 0.997, False, 0.35), st)
    y = lp(y_k, 5200) * 0.75 + y_p * 0.55 + lp(y_d, 4500) * 0.5
    y = reverb(y, 0.84, 0.45, 0.22)
    y = lp(y, 6500, 4)                       # sicak, yumusak tini
    a, b = n_(L), n_(2 * L)
    loop = y[a:b]
    # sinirda kucuk capraz gecis
    xf = n_(0.05)
    loop[:xf] = loop[:xf] * np.linspace(0, 1, xf) + y[a - xf:a] * np.linspace(1, 0, xf)
    loop = norm(loop, 0.7)
    wavfile.write(os.path.join(OUT, "mus_cayocagi.wav"), SR, (loop * 32767).astype(np.int16))
    print("muzik", round(len(loop) / SR, 1), "sn")


if __name__ == "__main__":
    import sys
    if "sfx" in sys.argv or len(sys.argv) == 1: make_sfx()
    if "music" in sys.argv or len(sys.argv) == 1: make_music()


# ================================================================== ambiyans v2
def make_ambience(dur=30.0):
    """Aksam cay bahcesi: yaprak hisirtisi, uzak sohbet ugultusu, arada uzak bardak/kasik sesleri.
    Tonal (zil benzeri) ses yok."""
    N = n_(dur)
    t = np.arange(N) / SR
    w = R.normal(0, 1, N)
    # ruzgar + yapraklar: alcak ugultu ve yavas dalgalanan hisirti
    wind = lp(w, 350, 2) * (0.6 + 0.4 * np.sin(2 * math.pi * t / dur * 3 + 0.7))
    gust = lp(np.abs(R.normal(0, 1, N)), 0.6, 1)
    gust = gust / (gust.max() + 1e-9)
    leaves = bp(R.normal(0, 1, N), 2500, 7000) * (0.15 + 0.85 * gust ** 2)
    # uzak sohbet: hece ritminde dalgalanan, boguk bant
    murmur = np.zeros(N)
    for k in range(5):
        syl = lp(np.abs(R.normal(0, 1, N)), R.uniform(3, 5), 1)
        syl = syl / (syl.max() + 1e-9)
        voice = bp(R.normal(0, 1, N), R.uniform(250, 350), R.uniform(900, 1300))
        murmur += voice * syl ** 1.5
    murmur = lp(murmur, 1200, 2)
    # uzak bardak ve kasik sesleri (cok kisik, seyrek)
    clinks = np.zeros(N)
    for k in range(9):
        at = R.uniform(0.5, dur - 2.0)
        if R.uniform() < 0.5:
            c = spoon_clink(R.uniform(3600, 4300), 1.0)
        else:
            c = porcelain(R.uniform(1300, 1700), 0.4, 1.0)
        clinks = mix(clinks, lp(c, 5000) * R.uniform(0.04, 0.08), at)
    x = wind * 0.35 + leaves * 0.08 + murmur * 0.12 + clinks
    x = reverb(x, 0.8, 0.5, 0.3)[:N]
    # dongu: bas ve son capraz gecis
    xf = n_(2.0)
    head = x[:xf].copy()
    x = x[xf:]
    x[-xf:] = x[-xf:] * np.linspace(1, 0, xf) + head * np.linspace(0, 1, xf)
    x = norm(x, 0.5)
    wavfile.write(os.path.join(OUT, "amb_garden.wav"), SR, (x * 32767).astype(np.int16))
    print("ambiyans", round(len(x) / SR, 1), "sn")
