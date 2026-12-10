"""Hesap B: yeni mekaniklerle bolum uretimi.
- Bolum 1-60: mevcut levels.json'dan AYNEN alinir (degismez).
- Bolum 61-150: gen_levels.spec'e ek olarak seker kupu (61+) ve kapakli bardak (101+) ile yeniden uretilir,
  her bolum puzzle.solve ile dogrulanir.
Calistir:  python3 gen_levels2.py   ->  levels.json (uzerine yazar; eskisi levels_v1.json olarak saklanir)
Sonra:     python3 verify.py && python3 convert_levels.py
"""
import json, os, random, shutil, sys, time
from puzzle import *
import gen_levels as G

KEEP = 60
SEED = 20261207


def spec2(n):
    s = G.spec(n)
    s["sugar"] = 0
    s["lids"] = 0
    # seker kupu: 61'de tanitilir, sonra her 3 bolumde bir (n % 3 == 2)
    if n == 61:
        s["sugar"] = 2; s["tag"] = "intro_sugar"; s["mix"] = None; s["hidden"] = 0
    elif n > 61 and n % 3 == 2:
        s["sugar"] = min(1 + (n - 61) // 30, 3)
    # kapakli bardak: 101'de tanitilir, sonra her 3 bolumde bir (n % 3 == 0)
    if n == 101:
        s["lids"] = 1; s["tag"] = "intro_lid"; s["mix"] = None; s["hidden"] = 0; s["sugar"] = 0
    elif n > 101 and n % 3 == 0:
        s["lids"] = 1 if n < 144 else 2      # v1.1: 2 kapak yalnizca 144+ (daha once 130+ cok zordu)
    return s


def make_units2(s, rng):
    u = G.make_units(s, rng)
    return u + [SEKER] * s["sugar"]


def deal2(units, s, rng):
    u = units[:]
    filled = None
    for _ in range(80):
        rng.shuffle(u)
        filled = [tuple(u[k:k + CAP]) for k in range(0, len(u), CAP)]
        if any(top_run(g)[1] >= 3 or (len(set(g)) == 1) for g in filled):
            continue
        if any(sum(1 for i in range(1, len(g)) if g[i] == g[i - 1]) >= 2 for g in filled):
            continue
        # seker: ayni bardakta en fazla 1 kup, en ustte olmasin (oyuncu en az bir dokme ile ulassin)
        if any(g.count(SEKER) > 1 or (g and g[-1] == SEKER) for g in filled):
            continue
        break
    return tuple(filled) + tuple(() for _ in range(s["empty"]))


def pick_hidden2(state, k, rng):
    cands = [(gi, ui) for gi, g in enumerate(state) for ui in range(len(g) - 1) if g[ui] != SEKER]
    rng.shuffle(cands)
    return sorted(cands[:k])


def pick_lids(state, k, rng):
    """kapak: dolu, karisik bir bardak + o bardakta OLMAYAN, baska yerde 4'u bulunan anahtar renk"""
    counts = {}
    for g in state:
        for u in g:
            counts[col(u)] = counts.get(col(u), 0) + 1
    gis = [gi for gi, g in enumerate(state) if len(g) >= 3 and SEKER not in g]
    rng.shuffle(gis)
    lids = [0] * len(state)
    used_keys = set()
    for gi in gis[:k]:
        inside = {col(u) for u in state[gi]}
        keys = [c for c, n in counts.items() if n == CAP and c not in inside and c not in (SU, DEMLI, SEKER) and c not in used_keys]
        if not keys:
            continue
        c = rng.choice(sorted(keys))
        lids[gi] = c
        used_keys.add(c)
    return lids


def mixes(S, sol):
    out = []
    for i, j in sol:
        _, _, _, m = pour(S[0][i], S[0][j])
        out.append(m)
        S = apply(S, (i, j))
    return out


def sugar_melts(S, sol):
    """cozum boyunca eriyen seker sayisi"""
    k = 0
    for i, j in sol:
        d = S[0][j]
        if d and d[-1] == SEKER:
            k += top_run(d)[1]
        S = apply(S, (i, j))
    return k


def build2(n, rng, candidates=24):
    s = spec2(n)
    best = None
    for _ in range(candidates * 3):
        gl = deal2(make_units2(s, rng), s, rng)
        if s["hidden"]:
            gl = G.hide(gl, pick_hidden2(gl, s["hidden"], rng))
        lids = pick_lids(gl, s["lids"], rng) if s["lids"] else None
        if s["lids"] and sum(1 for x in lids if x) < s["lids"]:
            continue
        S = mk(gl, lids)
        sol, nodes = solve(S)
        if sol is None:
            continue
        if len(sol) < s["colors"] * 2:
            continue
        if s["mix"] and not any(mixes(S, sol)):
            continue
        rate = playout_success(S, random.Random(rng.random()), tries=40)
        score = abs(rate - s["target"])
        if best is None or score < best[0]:
            best = (score, S, sol, rate, nodes)
        if best[0] < 0.03:
            break
    if best is None:
        raise RuntimeError(f"bolum {n} uretilemedi")
    _, S, sol, rate, nodes = best
    gl, lids = S
    out = {
        "n": n,
        "glasses": [[col(u) for u in g] for g in gl],
        "hidden": [[gi, ui] for gi, g in enumerate(gl) for ui, u in enumerate(g) if u & HID],
        "tag": s["tag"],
        "par": len(sol),
        "rate": round(rate, 2),
        "target": round(s["target"], 2),
        "nodes": nodes,
    }
    lid_list = [[gi, c] for gi, c in enumerate(lids) if c]
    if lid_list:
        out["lids"] = lid_list
    return out


if __name__ == "__main__":
    src = "levels_v1.json" if os.path.exists("levels_v1.json") else "levels.json"
    if src == "levels.json":
        shutil.copy("levels.json", "levels_v1.json")
    old = json.load(open("levels_v1.json"))["levels"]
    levels = [l for l in old if l["n"] <= KEEP]
    t0 = time.time()
    for n in range(KEEP + 1, 151):
        t = time.time()
        lv = build2(n, random.Random(SEED * 1000 + n))
        levels.append(lv)
        print(f"{n:3d} par={lv['par']:3d} rate={lv['rate']:.2f} target={lv['target']:.2f} nodes={lv['nodes']:6d} "
              f"seker={sum(g.count(SEKER) for g in lv['glasses'])} kapak={len(lv.get('lids', []))} {lv['tag']} {time.time()-t:.1f}s", flush=True)
    json.dump({"version": 2, "cap": CAP, "levels": levels}, open("levels.json", "w"), separators=(",", ":"))
    print("toplam", round(time.time() - t0, 1), "sn")
