"""App Store / Play tanitim videosu: gercek hizdaki oyun kaydindan sahne isaretlerine gore <=29.8 sn kesit + ses.
python3 onizleme_video.py <sessiz.mp4> <sesler.txt> <cikis.mp4>
Ayrica <cikis>_play.mp4 (1080x1920, yanlar bulanik)."""
import sys, subprocess, wave, os
import numpy as np

vid, sesf, out = sys.argv[1:4]
FPS, SR = 30, 48000
AUD = "/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Audio"
marks, ev = {}, []
for l in open(sesf):
    p = l.split()
    if len(p) == 2 and p[1].startswith("#"):
        marks[p[1][1:]] = int(p[0])
    elif len(p) >= 4:
        ev.append((int(p[0]), p[1], float(p[2]), float(p[3])))
nfr = int(round(float(subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", vid],
                                     capture_output=True, text=True).stdout) * FPS))
order = ["demleme", "bugu", "seker", "bolum", "kazandin", "yolculuk", "hediye", "ana"]
nxt = {k: (marks[order[i + 1]] if i + 1 < len(order) else nfr) for i, k in enumerate(order)}
# (bas ofset sn, en fazla sure sn)
plan = {"demleme": (0.3, 99), "bugu": (0.15, 99), "seker": (0.15, 99), "bolum": (0.3, 99), "kazandin": (1.3, 2.1),
        "yolculuk": (0.1, 1.7), "hediye": (0.1, 1.5), "ana": (0, 1.6)}
segs = []
for k in order:
    a = marks[k] + int(plan[k][0] * FPS)
    b = min(nxt[k], a + int(plan[k][1] * FPS))
    segs.append([k, a, b])
LIM = int(29.8 * FPS)
tot = sum(b - a for _, a, b in segs)
# fazlaysa once bolum, sonra demleme basindan kirp (hamle arasinda kesmek icin tam hamle surelerine yuvarlanmaz; kisa)
for k in ["bolum", "demleme", "seker", "bugu"]:
    if tot <= LIM:
        break
    s = next(x for x in segs if x[0] == k)
    cut = min(tot - LIM, (s[2] - s[1]) - 2 * FPS)
    if cut > 0:
        s[1] += cut; tot -= cut
print("kesitler", segs, "sure", round(tot / FPS, 2))

sel = "+".join(f"between(n\\,{a}\\,{b - 1})" for _, a, b in segs)
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", vid, "-vf", f"select='{sel}',setpts=N/{FPS}/TB",
                "-c:v", "libx264", "-preset", "slow", "-crf", "18", "-pix_fmt", "yuv420p", "/tmp/_on_v.mp4"], check=True)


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


N = int(tot / FPS * SR)
mix = np.zeros((N, 2), np.float32)
mus = load(AUD + "/mus_cayocagi.wav")
while len(mus) < N:
    mus = np.concatenate([mus, mus])
mus = mus[:N] * 0.42
fi, fo = int(0.3 * SR), int(1.2 * SR)
mus[:fi] *= np.linspace(0, 1, fi)[:, None]; mus[-fo:] *= np.linspace(1, 0, fo)[:, None]
mix += mus
cache, off = {}, 0
for _, a, b in segs:
    for f, nm, vol, pit in ev:
        if a <= f < b:
            if nm not in cache:
                pth = f"{AUD}/{nm}.wav"; cache[nm] = load(pth) if os.path.exists(pth) else None
            c = cache[nm]
            if c is None:
                continue
            if abs(pit - 1) > 0.01:
                idx = np.arange(0, len(c), pit)
                c = np.stack([np.interp(idx, np.arange(len(c)), c[:, k]) for k in range(2)], 1)
            s0 = int((off + f - a) / FPS * SR)
            e0 = min(N, s0 + len(c))
            if s0 < N:
                mix[s0:e0] += c[:e0 - s0] * vol * 0.9
    off += b - a
pk = np.abs(mix).max()
if pk > 0.95:
    mix *= 0.95 / pk
with wave.open("/tmp/_on_a.wav", "wb") as w_:
    w_.setnchannels(2); w_.setsampwidth(2); w_.setframerate(SR); w_.writeframes((mix * 32767).astype(np.int16).tobytes())
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", "/tmp/_on_v.mp4", "-i", "/tmp/_on_a.wav", "-c:v", "copy", "-c:a", "aac", "-b:a", "256k",
                "-ar", "48000", "-shortest", "-movflags", "+faststart", out], check=True)
play = out.replace(".mp4", "_play.mp4")
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", out, "-filter_complex",
                "[0:v]split[a][b];[a]scale=1080:1920:force_original_aspect_ratio=increase,crop=1080:1920,boxblur=30:3,eq=brightness=-0.12[bg];"
                "[b]scale=-2:1920[fg];[bg][fg]overlay=(W-w)/2:0,format=yuv420p", "-c:v", "libx264", "-preset", "slow", "-crf", "19",
                "-c:a", "copy", "-movflags", "+faststart", play], check=True)
print("bitti", out)
