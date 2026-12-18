"""Cay Ocagi 2.0 (18.12.2026): 500 bolum + hamle siniri.
- Bolum 1-150: mevcut levels.json'daki dizilisler AYNEN kalir (oyuncularin yildizlari/ilerlemesi bozulmasin);
  yalniz zorluk etiketi yeni dalgaya gore yeniden verilir (intro_* bolumleri normal kalir).
- Bolum 151-500: yeni uretilir (mevcut mekanikler: bugu, demleme, seker kupu, renk kapagi, demlenen bardak).
- Zorluk dalgasi (Lokum Ustasi gibi, 12'lik): 6. ve 9. bolum "hard", 12. bolum "vhard". 1., 2. ve 7. bolum nefes (-1 renk).
- Hamle siniri (m): insan-benzeri bot (puzzle.playout_success'in hamle sayan hali) ile; kazanilan oyunlarin hamle
  dagiliminin q yuzdeligi (normal 0.80, zor 0.55, cok zor 0.40), alt sinir ceil(par*1.25)+2, ust sinir par*2.2+6.

Calistir:
  python3 gen_levels4.py gen 151 325     # (paralel: ikinci cekirdekte 326 500) -> gen4_<a>_<b>.json
  python3 gen_levels4.py merge           # 1-150 + uretilenler -> levels4.json (etiketler)
  python3 gen_levels4.py limits          # hamle sinirlari -> levels.json (version 4)
  python3 verify.py && python3 convert_levels.py
"""
import json, math, os, random, sys, time
from puzzle import *
import gen_levels as G
import gen_levels2 as G2
import gen_levels3 as G3

SEED = 20261218
TOTAL = 500


def wave(n):
    k = (n - 1) % 12 + 1
    return 2 if k == 12 else 1 if k in (6, 9) else 0


def tag_for(n, old_tag=""):
    if old_tag.startswith("intro"):
        return old_tag
    t = wave(n)
    return "vhard" if t == 2 else "hard" if t == 1 else ""


def spec4(n):
    s = G3.spec3(n)                      # mekanik dagilimi (bugu/demleme/seker/kapak/sayac) gen3 kurallariyla
    t = wave(n)
    k = (n - 1) % 12 + 1
    c = 10 if n < 260 else 11
    if t >= 1: c = 11
    if k in (1, 2, 7): c -= 1            # nefes
    one_empty = (t == 2 and n % 24 == 0)  # her iki cok zordan biri tek bos bardak
    s["empty"] = 2
    if one_empty:
        s["empty"] = 1; c -= 3
        s["hidden"] = min(s["hidden"], 2); s["lids"] = 0; s["timers"] = min(s["timers"], 1)
    # mekanik yukunu ilerledikce biraz artir
    if s["hidden"]: s["hidden"] = min(s["hidden"] + (n - 150) // 120, 8)
    if s["lids"] >= 2 or s["timers"] >= 2: c -= 1
    s["colors"] = max(6, c)
    prog = min(1.0, (n - 150) / 350)
    base = 0.42 - 0.14 * prog
    if t == 1: base -= 0.12
    if t == 2: base -= 0.20
    if k in (1, 2, 7): base += 0.12
    s["target"] = max(0.08, min(0.9, base))
    s["tag"] = tag_for(n)
    return s


def build4(n, rng, candidates=20, s=None):
    s = s or spec4(n)
    best = None
    for _ in range(candidates * 4):
        gl = G2.deal2(G2.make_units2(s, rng), s, rng)
        if s["hidden"]:
            gl = G.hide(gl, G2.pick_hidden2(gl, s["hidden"], rng))
        lids = G2.pick_lids(gl, s["lids"], rng) if s["lids"] else [0] * len(gl)
        if s["lids"] and sum(1 for x in lids if 0 < x < TIMER) < s["lids"]:
            continue
        if s["timers"]:
            lids, placed = G3.pick_timers(gl, lids, s["timers"], rng)
            if placed < s["timers"]:
                continue
        S = mk(gl, lids)
        sol, nodes = solve(S)
        if sol is None or len(sol) < s["colors"] * 2:
            continue
        if s["mix"] and not any(G2.mixes(S, sol)):
            continue
        rate = playout_success(S, random.Random(rng.random()), tries=30)
        score = abs(rate - s["target"])
        if best is None or score < best[0]:
            best = (score, S, sol, rate, nodes)
        if best[0] < 0.04:
            break
    if best is None:
        raise RuntimeError(f"bolum {n} uretilemedi")
    _, S, sol, rate, nodes = best
    gl, lids = S
    from par import best_par
    par = best_par(S) or len(sol)
    out = {"n": n, "glasses": [[col(u) for u in g] for g in gl],
           "hidden": [[gi, ui] for gi, g in enumerate(gl) for ui, u in enumerate(g) if u & HID],
           "tag": s["tag"], "par": min(par, len(sol)), "rate": round(rate, 2), "target": round(s["target"], 2), "nodes": nodes}
    lid_list = [[gi, c] for gi, c in enumerate(lids) if c]
    if lid_list:
        out["lids"] = lid_list
    return out


def win_steps(S, rng, tries=60, max_steps=300):
    """playout_success ile ayni oyuncu modeli; kazanilan oyunlarin hamle sayilari"""
    out = []
    for _ in range(tries):
        st = S
        visited = {canon(st)}
        for step in range(max_steps):
            if is_solved(st):
                out.append(step)
                break
            mvs = [m for m in legal_moves(st) if canon(apply(st, m)) not in visited]
            if not mvs:
                break
            ordered = heuristic_order(st, mvs)
            if rng.random() < 0.7:
                best = ordered[0]
                group = [m for m in ordered if G3.__dict__.get("_cls", None) is None and False] or \
                        [m for m in ordered if __import__("puzzle")._cls(st, m) == __import__("puzzle")._cls(st, best)]
                mv = rng.choice(group)
            else:
                mv = rng.choice(mvs)
            st = apply(st, mv)
            visited.add(canon(st))
    return out


Q = {"": 0.80, "hard": 0.55, "vhard": 0.40}


def move_limit(lv):
    S = from_level(lv)
    par = lv["par"]
    steps = sorted(win_steps(S, random.Random(SEED + lv["n"])))
    tag = lv["tag"] if lv["tag"] in Q else ""
    lo = math.ceil(par * 1.25) + 2
    hi = int(par * 2.2) + 6
    if lv["tag"].startswith("intro") or lv["n"] <= 10:
        return max(lo, int(par * 2.0) + 6)          # ogretici/ilk bolumler: cok comert
    if not steps:
        return hi
    m = steps[min(len(steps) - 1, int(len(steps) * Q[tag]))]
    return max(lo, min(hi, m))


if __name__ == "__main__":
    cmd = sys.argv[1]
    if cmd == "gen":
        a, b = int(sys.argv[2]), int(sys.argv[3])
        fn = f"gen4_{a}_{b}.json"
        done = {l["n"]: l for l in json.load(open(fn))} if os.path.exists(fn) else {}
        for n in range(a, b + 1):
            if n in done:
                continue
            t = time.time()
            try:
                lv = build4(n, random.Random(SEED * 1000 + n))
            except RuntimeError:
                # tek bos bardakla cozulebilir bolum cikmadi: 2 bos bardakla tekrar (zorluk hamle siniriyla korunur)
                sp = spec4(n); sp["empty"] = max(2, sp["empty"])
                lv = build4(n, random.Random(SEED * 1000 + n + 7), s=sp)
            done[n] = lv
            json.dump([done[k] for k in sorted(done)], open(fn, "w"))
            print(f"{n:3d} bardak={len(lv['glasses'])} par={lv['par']:3d} rate={lv['rate']:.2f} hedef={lv['target']:.2f} {lv['tag']} {time.time()-t:.1f}s", flush=True)
    elif cmd == "merge":
        old = json.load(open("levels_v2.json" if os.path.exists("levels_v2.json") and False else "levels.json"))["levels"]
        levels = {l["n"]: l for l in old if l["n"] <= 150}
        for l in levels.values():
            l["tag"] = tag_for(l["n"], l.get("tag", ""))
        for fn in sorted(f for f in os.listdir(".") if f.startswith("gen4_") and f.endswith(".json")):
            for l in json.load(open(fn)):
                levels[l["n"]] = l
        missing = [n for n in range(1, TOTAL + 1) if n not in levels]
        print("eksik:", missing[:20], len(missing))
        json.dump({"version": 4, "cap": CAP, "levels": [levels[n] for n in sorted(levels)]}, open("levels4.json", "w"), separators=(",", ":"))
        print("levels4.json:", len(levels))
    elif cmd == "limits":
        d = json.load(open("levels4.json"))
        t0 = time.time()
        for lv in d["levels"]:
            lv["m"] = move_limit(lv)
            if lv["n"] % 25 == 0:
                print(lv["n"], lv["tag"], "par", lv["par"], "m", lv["m"], f"{time.time()-t0:.0f}s", flush=True)
        json.dump(d, open("levels.json", "w"), separators=(",", ":"))
        print("levels.json yazildi (hamle sinirlari)")
