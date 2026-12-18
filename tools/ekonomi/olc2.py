"""Cay Ocagi 2.0 zorluk/guclendirici olcumu (Lokum'daki Araclar/ekonomi/olc.py karsiligi).
Insan benzeri oyuncu: hamlelerin p'si en iyi gorunen gruptan, kalani rastgele; ayni duruma geri donmez.
Her bolum icin, hamle siniri m ile: temel / +3 hamle / +5 hamle / +1 bos bardak kazanma oranlari.
python3 olc2.py <oyuncu: acemi|orta|iyi> <bas> <son> <deneme> > cikti.tsv"""
import sys, json, random, os
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "levels"))
from puzzle import *
from puzzle import _cls
P = {"acemi": 0.70, "orta": 0.85, "iyi": 0.95}[sys.argv[1]]
a, b, T = int(sys.argv[2]), int(sys.argv[3]), int(sys.argv[4]); ADIM = int(sys.argv[5]) if len(sys.argv) > 5 else 1
L = {l["n"]: l for l in json.load(open(os.path.join(os.path.dirname(__file__), "..", "levels", "levels.json")))["levels"]}

def play(S, limit, rng):
    st = S; visited = {canon(st)}
    for step in range(limit):
        if is_solved(st): return step
        mvs = [m for m in legal_moves(st) if canon(apply(st, m)) not in visited]
        if not mvs: return -1
        ordered = heuristic_order(st, mvs)
        if rng.random() < P:
            best = ordered[0]; grp = [m for m in ordered if _cls(st, m) == _cls(st, best)]
            mv = rng.choice(grp)
        else:
            mv = rng.choice(mvs)
        st = apply(st, mv); visited.add(canon(st))
    return step + 1 if is_solved(st) else -1

def rate(S, limit, rng):
    w = 0; left = 0
    for _ in range(T):
        r = play(S, limit, rng)
        if r >= 0: w += 1; left += limit - r
    return w / T, (left / w if w else 0)

print("n\ttier\tpar\tm\ttemel\tkalan\tarti3\tarti5\tbardak\tsinirsiz")
for n in range(a, b + 1, ADIM):
    lv = L[n]; m = lv["m"]; S = from_level(lv); rng = random.Random(n)
    tier = 2 if lv["tag"] == "vhard" else 1 if lv["tag"] == "hard" else 0
    r0, kal = rate(S, m, rng); r3, _ = rate(S, m + 3, rng); r5, _ = rate(S, m + 5, rng)
    gl, lids = S; S2 = (gl + ((),), lids + (0,)); rb, _ = rate(S2, m, rng); ru, _ = rate(S, 400, rng)
    print(f"{n}\t{tier}\t{lv['par']}\t{m}\t{r0:.2f}\t{kal:.1f}\t{r3:.2f}\t{r5:.2f}\t{rb:.2f}\t{ru:.2f}", flush=True)
