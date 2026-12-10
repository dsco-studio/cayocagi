"""Hesap B (madde 8): ikinci muzik parcasi "Rast" - tamamen sentez.
Sol (G) Rast havasi: sakin 72 bpm, ney benzeri ufleme (nefes gurultusu + yavas vibrato + kaydirma),
kanun/ud ile dem (G-D) ve hafif arpejler, yumusak bendir. Zil/telefon gibi tiz tekrarli ton YOK.
Rast perdeleri: si ~30 sent pes (segah), fa# ~15 sent pes (evic).
  python3 sfx3.py  ->  out2/mus_rast.wav  (dongu, ~53 sn)
"""
import math, os
import numpy as np
from sfx2 import SR, OUT, R, n_, tt, lp, hp, bp, mix, tailfade, norm, reverb, ks, note, pad_tone, transient, modal, glass_tink, porcelain, spoon_clink, write
from scipy.io import wavfile

# Rast perdeleri (G Rast): cent sapmalari
CENT = {"B": -30, "F#": -15}


def rnote(nm):
    f = note(nm)
    key = nm[:2] if nm[1] in "#b" else nm[0]
    return f * 2 ** (CENT.get(key, 0) / 1200)


def ney(f, dur, amp=1.0, slide_from=None):
    """ney: sinus temel + zayif harmonikler, nefes gurultusu, yumusak atak, gec baslayan vibrato,
    istege bagli asagidan/yukaridan kaydirma (cesni)."""
    t = tt(dur)
    N = len(t)
    fr = np.full(N, f)
    if slide_from:
        k = np.minimum(1, t / 0.09)
        fr = slide_from + (f - slide_from) * (1 - (1 - k) ** 2)
    vib = 1 + 0.0055 * np.sin(2 * math.pi * 5.2 * t) * np.clip((t - 0.35) / 0.5, 0, 1)
    ph = 2 * math.pi * np.cumsum(fr * vib) / SR
    tone = np.sin(ph) + 0.22 * np.sin(2 * ph + 0.3) + 0.10 * np.sin(3 * ph + 1.1) + 0.04 * np.sin(4 * ph)
    breath = bp(R.normal(0, 1, N), f * 0.8, min(f * 6, 9000)) * 0.16
    chiff = bp(R.normal(0, 1, N), 1500, 5000) * np.exp(-t / 0.05) * 0.25
    env = np.minimum(1, t / 0.12) ** 1.5 * np.minimum(1, (dur - t) / 0.25)
    swell = 0.85 + 0.15 * np.sin(math.pi * np.clip(t / dur, 0, 1))
    y = (tone * 0.9 + breath) * env * swell + chiff
    return lp(y, 4200, 2) * amp


def bendir(amp=1.0, slap=False):
    t = tt(0.45)
    f = 70 * np.exp(-t / 0.06) + 52
    y = np.sin(2 * math.pi * np.cumsum(f) / SR) * np.exp(-t / 0.18)
    y += lp(R.normal(0, 1, len(t)), 900) * np.exp(-t / 0.03) * 0.35
    if slap:
        y = y * 0.4 + bp(R.normal(0, 1, len(t)), 700, 3000) * np.exp(-t / 0.04) * 0.8
    return tailfade(y * amp, 0.3)


def make_music2():
    bpm = 72.0
    beat = 60.0 / bpm
    bars = 16                                   # 16 olcu x 4 vurus ~ 53 sn
    L = bars * 4 * beat
    total = L * 2 + 3.0
    y_n = np.zeros(n_(total))                   # ney
    y_k = np.zeros(n_(total))                   # kanun / ud
    y_p = np.zeros(n_(total))                   # pad
    y_d = np.zeros(n_(total))                   # bendir
    # akorlar (Rast): G, C, D, G / Em, C, D, G
    prog = [("G2", ["G3", "B3", "D4"]), ("C3", ["C4", "E4", "G4"]), ("D3", ["D4", "F#4", "A4"]), ("G2", ["G3", "B3", "D4"]),
            ("E2", ["E3", "G3", "B3"]), ("C3", ["C4", "E4", "G4"]), ("D3", ["D4", "F#4", "A4"]), ("G2", ["G3", "D4", "G4"])]
    # ney ezgisi (olcu, vurus, nota, uzunluk, kaydirma-kaynagi)
    mel = [
        (0, 0, "D5", 2, "C5"), (0, 2, "C5", 1, None), (0, 3, "B4", 1, None),
        (1, 0, "C5", 1.5, None), (1, 1.5, "B4", 0.5, None), (1, 2, "A4", 2, None),
        (2, 0, "B4", 1, "A4"), (2, 1, "A4", 1, None), (2, 2, "G4", 1, None), (2, 3, "F#4", 1, None),
        (3, 0, "G4", 4, "A4"),
        (4, 0, "E5", 1.5, "D5"), (4, 1.5, "D5", 0.5, None), (4, 2, "C5", 1, None), (4, 3, "B4", 1, None),
        (5, 0, "C5", 1, None), (5, 1, "D5", 1, None), (5, 2, "E5", 2, None),
        (6, 0, "D5", 1, None), (6, 1, "C5", 0.5, None), (6, 1.5, "B4", 0.5, None), (6, 2, "A4", 2, "B4"),
        (7, 0, "G4", 4, None),
    ]
    for cycle in range(2):
        base = cycle * L
        for half in range(2):
            off = base + half * 8 * 4 * beat
            for b, (bass, ch) in enumerate(prog):
                bt = off + b * 4 * beat
                y_p = mix(y_p, pad_tone([rnote(x) for x in ch] + [rnote(bass)], 4 * beat + 0.8, 0.45, 750), bt)
                # kanun: yavas yukselen arpej (4'luk + 8'lik), ilk yarida seyrek
                arp = [(0, ch[0]), (1, ch[1]), (2, ch[2]), (2.5, ch[1]), (3, ch[0])] if half == 1 else [(0, ch[0]), (2, ch[2])]
                for p, nm in arp:
                    y_k = mix(y_k, ks(rnote(nm) * 2, 1.2, 0.35, 0.9958, False, 0.26), bt + p * beat)
                # ud dem: bas teli
                y_k = mix(y_k, ks(rnote(bass), 2.6, 0.25, 0.998, True, 0.5), bt)
                # bendir: Sofyan (D . T K) cok hafif
                y_d = mix(y_d, bendir(0.7), bt)
                y_d = mix(y_d, bendir(0.32, True), bt + 2 * beat)
                y_d = mix(y_d, bendir(0.22, True), bt + 3 * beat)
            # ney: ikinci yarida tam ezgi, ilk yarida uzun notalarla girizgah
            src = mel if half == 1 else [m for m in mel if m[3] >= 2]
            for (bar, b_, nm, ln, sl) in src:
                st = off + bar * 4 * beat + b_ * beat
                f = rnote(nm)
                y_n = mix(y_n, ney(f, ln * beat + 0.35, 0.55 if half == 1 else 0.4, rnote(sl) if sl else None), st)
    y = y_n * 0.62 + lp(y_k, 4800) * 0.7 + y_p * 0.5 + lp(y_d, 3000) * 0.55
    y = reverb(y, 0.86, 0.45, 0.26)
    y = lp(y, 6000, 4)
    a, b = n_(L), n_(2 * L)
    loop = y[a:b]
    xf = n_(0.05)
    loop[:xf] = loop[:xf] * np.linspace(0, 1, xf) + y[a - xf:a] * np.linspace(1, 0, xf)
    loop = norm(loop, 0.7)
    wavfile.write(os.path.join(OUT, "mus_rast.wav"), SR, (loop * 32767).astype(np.int16))
    print("muzik 2 (Rast)", round(len(loop) / SR, 1), "sn")


# ------------------------------------------------------------------ v1.1 efektleri
def make_sfx3():
    """sfx_star: sicak yukselen ud tinisi + yumusak cam parilti (zil gibi tekrar yok)
    sfx_buy : seker kupu porselen tabaga dusup sekip duruyor + kucuk kasik
    sfx_lid : pirinc kapak 'tink-klonk' + hafif hava (kalkis)"""
    # yildiz: tek nota (pitch oyunda yukseltiliyor), ud + yumusak cam
    y = ks(note("G4"), 1.2, 0.55, 0.997, True, 0.8)
    y = mix(y, ks(note("D5"), 1.0, 0.5, 0.997, False, 0.35), 0.02)
    y = mix(y, glass_tink(2350, 0.8, 0.22), 0.005)
    write("sfx_star.wav", reverb(y, 0.78, 0.45, 0.24), 0.65)
    # satin alma: seker tabaga duser (3 sekme) + kasik
    y = np.zeros(n_(1.0))
    for k, (at, v) in enumerate(((0.0, 1.0), (0.11, 0.55), (0.19, 0.3))):
        y = mix(y, porcelain(1650 + 90 * k, 0.4, v), at)
    y = mix(y, spoon_clink(3900, 0.45), 0.30)
    y = mix(y, ks(note("C5"), 0.9, 0.5, 0.997, True, 0.4), 0.30)
    write("sfx_buy.wav", reverb(y, 0.7, 0.4, 0.2), 0.7)
    # kapak: pirinc (metal modlari, alcak) + kalkista hava
    BRASS = ([1.0, 2.71, 5.15, 8.3], [1.0, 0.5, 0.3, 0.15], [0.35, 0.2, 0.12, 0.07])
    y = modal(820, *BRASS, 0.8, detune=0.01)
    y = mix(y, transient(0.004, 1500, 9000, 0.5), 0)
    air = bp(R.normal(0, 1, n_(0.35)), 600, 3000) * np.sin(np.linspace(0, math.pi, n_(0.35))) * 0.25
    y = mix(y * 0.8, air, 0.05)
    y = mix(y, modal(1150, *BRASS, 0.5, detune=0.01) * 0.35, 0.09)
    write("sfx_lid.wav", reverb(y, 0.7, 0.4, 0.2), 0.7)


if __name__ == "__main__":
    import sys
    if "sfx" in sys.argv:
        make_sfx3()
    else:
        make_music2()
