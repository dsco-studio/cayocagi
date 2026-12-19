"""Tanitim videosuna ses: oyun muzigi + kayit sirasinda calan efektler (sesler_XX.txt: kare ad ses perde).
python3 video_ses.py <sessiz.mp4> <sesler.txt> <Audio klasoru> <cikis.mp4> [sure_sn]
Ayrica <cikis>_play.mp4: 1080x1920 (yanlari bulanik arka planla doldurulmus) Play/YouTube surumu."""
import sys, subprocess, wave, numpy as np

vid, ses, adir, out = sys.argv[1:5]
dur = float(sys.argv[5]) if len(sys.argv) > 5 else None
SR = 48000


def load(path):
    with wave.open(path) as w:
        n, ch, sw, sr = w.getnframes(), w.getnchannels(), w.getsampwidth(), w.getframerate()
        raw = w.readframes(n)
    if sw == 2:
        a = np.frombuffer(raw, np.int16).astype(np.float32) / 32768
    elif sw == 3:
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


def vid_len(p):
    r = subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", p], capture_output=True, text=True)
    return float(r.stdout.strip())


L = dur or vid_len(vid)
N = int(L * SR)
mix = np.zeros((N, 2), np.float32)
mus = load(f"{adir}/mus_cayocagi.wav")
while len(mus) < N:
    mus = np.concatenate([mus, mus])
mus = mus[:N] * 0.42
fi, fo = int(0.4 * SR), int(1.2 * SR)
mus[:fi] *= np.linspace(0, 1, fi)[:, None]
mus[-fo:] *= np.linspace(1, 0, fo)[:, None]
mix += mus
cache = {}
for line in open(ses):
    p = line.split()
    if len(p) < 4:
        continue
    fr, name, vol, pitch = int(p[0]), p[1], float(p[2]), float(p[3])
    if name not in cache:
        try:
            cache[name] = load(f"{adir}/{name}.wav")
        except Exception:
            cache[name] = None
    c = cache[name]
    if c is None:
        continue
    if abs(pitch - 1) > 0.01:
        idx = np.arange(0, len(c), pitch)
        c = np.stack([np.interp(idx, np.arange(len(c)), c[:, k]) for k in range(2)], 1)
    s = int(fr / 30 * SR)
    if s >= N:
        continue
    e = min(N, s + len(c))
    mix[s:e] += c[: e - s] * vol * 0.9
peak = np.abs(mix).max()
if peak > 0.95:
    mix *= 0.95 / peak
pcm = (mix * 32767).astype(np.int16)
with wave.open("/tmp/_ses.wav", "wb") as w:
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes(pcm.tobytes())
t = ["-t", f"{L:.3f}"]
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", vid, "-i", "/tmp/_ses.wav", *t, "-c:v", "copy", "-c:a", "aac", "-b:a", "256k",
                "-ar", "48000", "-movflags", "+faststart", out], check=True)
play = out.replace(".mp4", "_play.mp4")
subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", vid, "-i", "/tmp/_ses.wav", *t, "-filter_complex",
                "[0:v]split[a][b];[a]scale=1080:1920:force_original_aspect_ratio=increase,crop=1080:1920,boxblur=30:3,eq=brightness=-0.12[bg];"
                "[b]scale=-2:1920[fg];[bg][fg]overlay=(W-w)/2:0,format=yuv420p[v]",
                "-map", "[v]", "-map", "1:a", "-c:v", "libx264", "-preset", "medium", "-crf", "18", "-r", "30",
                "-c:a", "aac", "-b:a", "256k", "-movflags", "+faststart", play], check=True)
print("tamam", out, play, f"{L:.2f} sn")
