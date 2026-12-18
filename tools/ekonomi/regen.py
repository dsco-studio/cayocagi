"""Bant disindaki bolumleri yeniden uretir (gen_levels4.build4 + 'orta' oyuncu olcumu).
python3 regen.py <parca_no> <parca_sayisi>  -> regen_<parca>.json"""
import sys, os, json, random
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "levels"))
os.chdir(os.path.join(os.path.dirname(__file__), "..", "levels"))
import gen_levels4 as G4
from puzzle import *
from puzzle import _cls
from bant import band
k, K = int(sys.argv[1]), int(sys.argv[2])
todo = json.load(open("../ekonomi/yenile.json"))[k::K]
out_fn = f"../ekonomi/regen_{k}.json"
done = json.load(open(out_fn)) if os.path.exists(out_fn) else {}
def rate(S, T=150, seed=1):
    rng = random.Random(seed); w = 0
    for _ in range(T):
        st = S; vis = {canon(st)}
        for step in range(400):
            if is_solved(st): w += 1; break
            mvs = [m for m in legal_moves(st) if canon(apply(st, m)) not in vis]
            if not mvs: break
            o = heuristic_order(st, mvs)
            if rng.random() < 0.85:
                b = o[0]; g = [m for m in o if _cls(st, m) == _cls(st, b)]; mv = rng.choice(g)
            else: mv = rng.choice(mvs)
            st = apply(st, mv); vis.add(canon(st))
    return w / T
for n in todo:
    if str(n) in done: continue
    s0 = G4.spec4(n); t = {"vhard": 2, "hard": 1}.get(s0["tag"], 0); lo, hi = band(n, t); mid = (lo + hi) / 2
    best = None
    for att in range(10):
        s = dict(s0)
        s["target"] = min(0.9, s0["target"] + 0.06 * att) if (best is None or best[1] < lo) else max(0.05, s0["target"] - 0.06 * att)
        if att >= 5: s["colors"] = max(6, s0["colors"] - 1)
        try:
            lv = G4.build4(n, random.Random(n * 1000 + 77 + att), s=s)
        except RuntimeError:
            continue
        r = rate(from_level(lv))
        if best is None or abs(r - mid) < abs(best[1] - mid): best = (lv, r)
        if lo <= r <= hi: break
    lv, r = best
    lv["orta"] = round(r, 3)
    done[str(n)] = lv
    json.dump(done, open(out_fn, "w"))
    print(n, t, "bant %.2f-%.2f" % (lo, hi), "sonuc %.2f" % r, "bardak", len(lv["glasses"]), flush=True)
