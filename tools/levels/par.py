"""Hesap B (v1.1): par = daha kisa cozum. DFS'in ilk buldugu yol uzun olabiliyor (or. 112 hamle);
isin aramasi (beam search, g + h siralamasi) ile kisa bir yol bulunur, DFS ile kiyaslanip kisasi alinir.
  python3 par.py [levels.json]   -> levels.json'daki par alanlarini gunceller (bardaklar DEGISMEZ)
"""
import heapq, json, sys, time
from puzzle import *


def h(S):
    gl, lids = S
    k = 0
    for g in gl:
        for i in range(1, len(g)):
            if col(g[i]) != col(g[i - 1]):
                k += 1
        k += sum(1 for u in g if u == SEKER)
        if g and len(g) < CAP and not all(col(u) == col(g[0]) for u in g):
            k += 1
    return k + sum(1 for x in lids if x)


def beam(S0, width=400, max_depth=200):
    """seviye seviye: her derinlikte en iyi `width` durum (h'ye gore) tutulur"""
    seen = {canon(S0): 0}
    layer = [(h(S0), S0, [])]
    for d in range(max_depth):
        nxt = []
        for _, S, path in layer:
            for mv in legal_moves(S):
                ns = apply(S, mv)
                c = canon(ns)
                if c in seen and seen[c] <= d + 1:
                    continue
                seen[c] = d + 1
                p2 = path + [mv]
                if is_solved(ns):
                    return p2
                nxt.append((h(ns), ns, p2))
        if not nxt:
            return None
        nxt.sort(key=lambda x: x[0])
        layer = nxt[:width]
    return None


def best_par(S):
    sol, _ = solve(S)
    best = len(sol) if sol else None
    for w in (300, 1500):
        b = beam(S, w)
        if b is not None and (best is None or len(b) < best):
            best = len(b)
    return best


if __name__ == "__main__":
    fn = sys.argv[1] if len(sys.argv) > 1 else "levels.json"
    d = json.load(open(fn))
    t0 = time.time()
    for lv in d["levels"]:
        S = from_level(lv)
        old = lv["par"]
        lv["par"] = best_par(S)
        print(lv["n"], old, "->", lv["par"], flush=True)
    json.dump(d, open(fn, "w"), separators=(",", ":"))
    print("sure", round(time.time() - t0, 1))
