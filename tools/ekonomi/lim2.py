"""Hamle siniri v2: 'orta' insan benzeri oyuncunun (olc2) sinirsiz oyunlarindaki kazanma adim dagilimindan.
Hedef: kazanilabilen oyunlarin normalde %90'i, zorda %70'i, cok zorda %50'si sinir icinde bitsin.
python3 lim2.py <bas> <son> <deneme> > adimlar.jsonl   (her satir: {"n":..,"steps":[...]} )"""
import sys, json, random, os
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "levels"))
from puzzle import *
from puzzle import _cls
a, b, T = int(sys.argv[1]), int(sys.argv[2]), int(sys.argv[3])
L = {l["n"]: l for l in json.load(open(os.path.join(os.path.dirname(__file__), "..", "levels", "levels.json")))["levels"]}
P = 0.85
def play(S, rng, limit=400):
    st = S; visited = {canon(st)}
    for step in range(limit):
        if is_solved(st): return step
        mvs = [m for m in legal_moves(st) if canon(apply(st, m)) not in visited]
        if not mvs: return -1
        ordered = heuristic_order(st, mvs)
        if rng.random() < P:
            best = ordered[0]; grp = [m for m in ordered if _cls(st, m) == _cls(st, best)]; mv = rng.choice(grp)
        else: mv = rng.choice(mvs)
        st = apply(st, mv); visited.add(canon(st))
    return -1
for n in range(a, b + 1):
    rng = random.Random(n * 13 + 5); S = from_level(L[n])
    steps = sorted(s for s in (play(S, rng) for _ in range(T)) if s >= 0)
    print(json.dumps({"n": n, "steps": steps}), flush=True)
