"""ElevenLabs ham ses -> Unity Resources/Audio (eski adlar). python3 isle.py"""
import subprocess, numpy as np, wave
SR = 44100
OLD = "/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Audio/"
# elle secimler (yoksa: daha yogun = dusuk tepe/rms orani)
PICK = {"sfx_error": "tc4iOsHvrANw6EdYMEdL", "sfx_lid": "OZgoXfBU6r5f2OhefH17"}
def load(p, ch=1):
    raw = subprocess.run(['ffmpeg','-v','error','-i',p,'-ac',str(ch),'-ar',str(SR),'-f','f32le','-'], capture_output=True).stdout
    a = np.frombuffer(raw, np.float32).copy()
    return a.reshape(-1, ch) if ch > 1 else a
def stats(a):
    m = a if a.ndim == 1 else a.mean(1)
    return np.abs(m).max(), np.sqrt((m**2).mean())
def save(p, a):
    a = np.clip(a, -1, 1); ch = 1 if a.ndim == 1 else a.shape[1]
    with wave.open(p, 'wb') as w:
        w.setnchannels(ch); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes((a * 32767).astype('<i2').tobytes())
def softclip(a, lim=0.89):
    return np.where(np.abs(a) <= lim, a, np.sign(a) * (lim + (1 - lim) * np.tanh((np.abs(a) - lim) / (1 - lim))))
for line in open('esle.txt'):
    name, *ids = line.split()
    oldp, oldr = stats(load(OLD + name + '.wav'))
    if name.startswith('mus_'):
        a = load(f'ham/{ids[0]}.bin', 2)
        # ses yok sonu kirp, 2 sn capraz gecisle dongu
        env = np.abs(a).max(1); end = len(a) - np.argmax(env[::-1] > 0.003)
        a = a[:end]; x = 2 * SR
        t = np.linspace(0, 1, x)[:, None]
        head = a[:x] * np.sqrt(t) + a[-x:] * np.sqrt(1 - t)
        a = np.concatenate([head, a[x:-x]])
        p, r = stats(a); a = softclip(a * (oldr / r), 0.85); a = a * min(1.0, 0.92 / np.abs(a).max())
        save(f'son/{name}.wav', a.astype(np.float32))
        print(name, f"{len(a)/SR:.1f}s", "rms", round(float(stats(a)[1]), 3), "tepe", round(float(np.abs(a).max()), 2))
        continue
    best = None
    for i in ids:
        a = load(f'ham/{i}.bin'); p, r = stats(a)
        sc = p / max(r, 1e-6)
        if best is None or (PICK.get(name) == i) or (name not in PICK and sc < best[0]):
            best = (sc, i, a)
    _, i, a = best
    env = np.abs(a); pk = env.max()
    on = max(0, np.argmax(env > pk * 0.03) - int(0.004 * SR))
    end = len(a) - np.argmax(env[::-1] > pk * 0.004)
    a = a[on:end].copy()
    f = min(len(a) // 4, int(0.04 * SR)); a[-f:] *= np.linspace(1, 0, f) ** 2
    p, r = stats(a); g = min(oldr / r, 0.89 / p)
    a = a * g
    save(f'son/{name}.wav', a.astype(np.float32))
    print(f"{name:15s} {i} {len(a)/SR:.2f}s tepe {np.abs(a).max():.2f} rms {stats(a)[1]:.3f} (eski {oldp:.2f}/{oldr:.3f})")
