"""Cay Ocagi ses efektleri - tamami sentezlenir (lisans derdi yok)."""
import os, math
import numpy as np
from scipy import signal
from scipy.io import wavfile

SR = 44100
OUT = os.path.join(os.path.dirname(__file__), "out")
os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(42)


def t(sec):
    return np.arange(int(SR * sec)) / SR


def env_exp(n, tau):
    return np.exp(-np.arange(n) / (SR * tau))


def fade(x, a=0.005, b=0.03):
    n = len(x)
    ia, ib = int(SR * a), int(SR * b)
    e = np.ones(n)
    if ia: e[:ia] = np.linspace(0, 1, ia)
    if ib: e[-ib:] = np.linspace(1, 0, ib)
    return x * e


def bandpass(x, lo, hi, order=2):
    b, a = signal.butter(order, [lo / (SR / 2), hi / (SR / 2)], btype="band")
    return signal.lfilter(b, a, x)


def lowpass(x, f, order=2):
    b, a = signal.butter(order, f / (SR / 2), btype="low")
    return signal.lfilter(b, a, x)


def highpass(x, f, order=2):
    b, a = signal.butter(order, f / (SR / 2), btype="high")
    return signal.lfilter(b, a, x)


def norm(x, peak=0.85):
    m = np.max(np.abs(x)) or 1
    return x / m * peak


def write(name, x, peak=0.85):
    x = norm(fade(x), peak)
    wavfile.write(os.path.join(OUT, name), SR, (x * 32767).astype(np.int16))
    print("yazildi", name, round(len(x) / SR, 2), "sn")


def bell(freqs, amps, taus, dur):
    tt = t(dur)
    out = np.zeros_like(tt)
    for f, a, tau in zip(freqs, amps, taus):
        out += a * np.sin(2 * math.pi * f * tt) * np.exp(-tt / tau)
    return out


def clink(base=2600, dur=0.7):
    """Ince belli bardaga kasik dokunusu: inharmonik cam kismi sesleri."""
    ratios = [1.0, 1.51, 2.27, 2.93, 3.81]
    amps = [1.0, 0.55, 0.35, 0.22, 0.12]
    taus = [0.32, 0.20, 0.12, 0.08, 0.05]
    x = bell([base * r for r in ratios], amps, taus, dur)
    # vurus anindaki kucuk tiklama
    click = highpass(rng.normal(0, 1, int(SR * 0.004)), 3000) * 0.4
    x[: len(click)] += click
    return x


def pour(dur=0.75):
    """Ince akinti: bant gecirgen gurultu + gurul gurul genlik modulasyonu + yukselen perde (bardak dolar)."""
    n = int(SR * dur)
    noise = rng.normal(0, 1, n)
    tt = np.arange(n) / SR
    # dolarken rezonans yukselir
    out = np.zeros(n)
    seg = 512
    for k in range(0, n, seg):
        c = 700 + 900 * (k / n)
        out[k:k + seg] = bandpass(noise[k:k + seg + 2048], c * 0.6, c * 1.6)[: len(out[k:k + seg])]
    gurgle = 0.6 + 0.4 * np.sin(2 * math.pi * (9 + 4 * np.sin(2 * math.pi * 1.3 * tt)) * tt)
    bubbles = np.zeros(n)
    for _ in range(int(dur * 22)):
        s = rng.integers(0, n - 2000)
        f = rng.uniform(500, 1400)
        L = int(SR * rng.uniform(0.012, 0.03))
        bt = np.arange(L) / SR
        bubbles[s:s + L] += np.sin(2 * math.pi * f * (1 + 2.5 * bt / bt[-1]) * bt) * np.exp(-bt / 0.01) * rng.uniform(0.2, 0.5)
    env = np.minimum(1, tt / 0.06) * np.minimum(1, (dur - tt) / 0.18)
    x = (out * 0.8 * gurgle + bubbles * 0.6) * env
    return lowpass(x, 5000)


def select_tick():
    """Bardagi kaldirma: kisa, tok bir 'tik' (cam tabaga degip kalkar)."""
    x = clink(3400, 0.18) * 0.5
    thud = np.sin(2 * math.pi * 180 * t(0.08)) * env_exp(int(SR * 0.08), 0.02)
    x[: len(thud)] += thud * 0.6
    return x


def error_tunk():
    tt = t(0.22)
    x = np.sin(2 * math.pi * (220 - 60 * tt / tt[-1]) * tt) * np.exp(-tt / 0.06)
    x += 0.3 * np.sin(2 * math.pi * 330 * tt) * np.exp(-tt / 0.04)
    return lowpass(x, 1800)


def complete_chime():
    """Bir bardak tamamlandi: iki notali sicak cam can."""
    a = clink(1568, 1.0)                       # G6 civari
    b = clink(2093, 1.1)                       # C7
    out = np.zeros(int(SR * 1.3))
    out[: len(a)] += a
    off = int(SR * 0.09)
    out[off: off + len(b)] += b * 0.9
    return out


def win_fanfare():
    """Bolum bitti: pentatonik yukselen cam arpej + parilti."""
    notes = [1046.5, 1318.5, 1568.0, 2093.0, 2637.0]   # C6 E6 G6 C7 E7
    out = np.zeros(int(SR * 2.2))
    for i, f in enumerate(notes):
        s = clink(f, 1.4) * (0.9 - 0.08 * i)
        o = int(SR * 0.085 * i)
        out[o:o + len(s)] += s
    shimmer = highpass(rng.normal(0, 1, len(out)), 6000) * np.exp(-np.arange(len(out)) / (SR * 0.5)) * 0.08
    return out + shimmer


def ui_tap():
    tt = t(0.07)
    x = np.sin(2 * math.pi * 1100 * tt) * np.exp(-tt / 0.012) + 0.3 * np.sin(2 * math.pi * 2200 * tt) * np.exp(-tt / 0.008)
    return x


def mix_fizz():
    """Demleme: sicak su demliye karisir - kisa koputk + fisir."""
    n = int(SR * 0.9)
    tt = np.arange(n) / SR
    fizz = highpass(rng.normal(0, 1, n), 2500) * np.exp(-tt / 0.35) * 0.35
    bub = np.zeros(n)
    for _ in range(40):
        s = rng.integers(0, int(n * 0.7))
        f = rng.uniform(800, 2400)
        L = int(SR * 0.02)
        bt = np.arange(L) / SR
        seg = np.sin(2 * math.pi * f * (1 + 1.8 * bt / bt[-1]) * bt) * np.exp(-bt / 0.006)
        bub[s:s + L] += seg[: len(bub[s:s + L])] * rng.uniform(0.2, 0.6)
    swell = bandpass(rng.normal(0, 1, n), 300, 900) * np.sin(math.pi * np.minimum(tt / 0.9, 1)) * 0.25
    return fizz + bub + swell


def steam_reveal():
    n = int(SR * 0.7)
    tt = np.arange(n) / SR
    x = bandpass(rng.normal(0, 1, n), 1500, 7000) * np.sin(math.pi * tt / tt[-1]) ** 2
    return x + 0.25 * clink(3000, 0.7)[:n]


def coin():
    a = bell([2637, 3951], [1, 0.6], [0.09, 0.07], 0.35)
    b = bell([3520, 5274], [1, 0.5], [0.12, 0.08], 0.45)
    out = np.zeros(int(SR * 0.55))
    out[: len(a)] += a
    o = int(SR * 0.07)
    out[o:o + len(b)] += b
    return out


def ambience(dur=24.0):
    """Aksam cay bahcesi: uzak circiir bocekleri + yumusak ruzgar + arada uzak bardak sesleri. Dongusel."""
    n = int(SR * dur)
    tt = np.arange(n) / SR
    wind = lowpass(rng.normal(0, 1, n), 400) * (0.5 + 0.5 * np.sin(2 * math.pi * tt / dur * 2)) * 0.6
    crick = np.zeros(n)
    for f, rate, ph in ((4300, 2.6, 0.0), (4700, 3.1, 1.3), (3900, 2.2, 2.1)):
        carrier = np.sin(2 * math.pi * f * tt)
        pulse = (np.sin(2 * math.pi * 30 * tt) > 0.2).astype(float)            # cir-cir titresimi
        gate = (np.sin(2 * math.pi * rate * tt / 6 + ph) > 0.55).astype(float)  # aralikli
        gate = lowpass(gate, 30)
        crick += carrier * pulse * gate * 0.05
    clinks = np.zeros(n)
    for k in range(7):
        s = int(rng.uniform(0.5, dur - 1.5) * SR)
        c = clink(rng.uniform(2200, 3200), 0.8) * rng.uniform(0.02, 0.05)
        clinks[s:s + len(c)] += c[: len(clinks[s:s + len(c)])]
    x = wind * 0.5 + crick + clinks
    # dongu icin yumusak gecis: bas ve sonu capraz karistir
    xf = int(SR * 1.5)
    head = x[:xf].copy()
    x = x[xf:]
    x[-xf:] = x[-xf:] * np.linspace(1, 0, xf) + head * np.linspace(0, 1, xf)
    return x


if __name__ == "__main__":
    write("sfx_pour.wav", pour(), 0.7)
    write("sfx_pour_short.wav", pour(0.45), 0.7)
    write("sfx_select.wav", select_tick(), 0.6)
    write("sfx_drop.wav", clink(2400, 0.4) * 0.8, 0.55)
    write("sfx_error.wav", error_tunk(), 0.6)
    write("sfx_complete.wav", complete_chime(), 0.75)
    write("sfx_win.wav", win_fanfare(), 0.8)
    write("sfx_tap.wav", ui_tap(), 0.5)
    write("sfx_mix.wav", mix_fizz(), 0.7)
    write("sfx_reveal.wav", steam_reveal(), 0.6)
    write("sfx_coin.wav", coin(), 0.6)
    write("amb_garden.wav", ambience(), 0.35)
