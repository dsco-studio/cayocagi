"""Hesap A (v1.2): son bolumlere cesitlilik + yeni mekanik "demlenen bardak".
- Bolum 1-110: mevcut levels.json'dan AYNEN alinir (oyuncularin ilerlemesi/yildizlari bozulmasin).
- Bolum 111-150 yeniden uretilir:
    * renk egrisi: 111-125 -> 9, 126-150 -> 10; her 5. bolum zor (+1, 141+ icin 11'e kadar)
    * nefes: n % 5 == 1 (-1 renk) ve yeni olarak n % 5 == 2 (-1 renk, daha kolay hedef)
    * tek bos bardak: n % 5 == 3 -> 1 bos bardak, 2 renk az (farkli tur zorluk)
    * demlenen bardak: 126'da tanitilir; sonra n % 3 == 1 olan bolumlerde 1 (141+ icin 2) sayacli kapak
    * seker kupu (n % 3 == 2) ve renk kapagi (n % 3 == 0) gen_levels2'deki gibi devam eder
  Her bolum puzzle.solve ile cozulur; par = par.best_par (isin aramasi ile kisa cozum).
Calistir:  python3 gen_levels3.py   ->  levels.json (uzerine yazar; eskisi levels_v2.json olarak saklanir)
Sonra:     python3 verify.py && python3 convert_levels.py
"""
import json, os, random, shutil, sys, time
from puzzle import *
import gen_levels as G
import gen_levels2 as G2
from par import best_par

KEEP = 110
SEED = 20261208


def spec3(n):
    s = G2.spec2(n)
    s["timers"] = 0
    hard = (n % 5 == 0)
    c = 9 if n <= 125 else 10
    if hard:
        c = min(c + 1, 11 if n >= 141 else 10)
    breather = n % 5 in (1, 2)
    if breather:
        c -= 1
    one_empty = (n % 5 == 3)
    if one_empty:
        c -= 3                      # tek bos bardak cok sikistiriyor: 3 renk az
        s["empty"] = 1
    s["colors"] = c
    base = 0.95 - 0.55 * min(1.0, (n - 1) / 140)
    if hard: base -= 0.15
    if breather: base += 0.14
    s["target"] = max(0.12, min(0.98, base))
    s["tag"] = "hard" if hard else ""
    # demlenen bardak
    if n == 126:
        s["timers"] = 1; s["tag"] = "intro_timer"; s["mix"] = None; s["hidden"] = 0; s["sugar"] = 0; s["lids"] = 0
        s["colors"] = 8; s["empty"] = 2
    elif n > 126 and n % 3 == 1:
        s["timers"] = 1 if n < 141 else 2
    # iki renk kapagi varsa bir renk az (aksi halde oyuncu-taklit basarisi ~%5)
    if s["lids"] >= 2:
        s["colors"] -= 1
    # tek bos bardakli bolumlerde ek mekanik yuku azalt
    if one_empty:
        s["hidden"] = min(s["hidden"], 2)
        s["lids"] = 0
        s["timers"] = min(s["timers"], 1)
    return s


def pick_timers(state, lids, k, rng):
    """sayacli kapak: dolu, karisik, kapaksiz, sekersiz bir bardak; sayac 4..8 hamle"""
    lids = list(lids)
    gis = [gi for gi, g in enumerate(state) if len(g) == CAP and SEKER not in g and not lids[gi]
           and len({col(u) for u in g}) >= 2]
    rng.shuffle(gis)
    placed = 0
    for gi in gis[:k]:
        lids[gi] = TIMER + rng.randint(4, 8)
        placed += 1
    return lids, placed


def build3(n, rng, candidates=24):
    s = spec3(n)
    best = None
    for _ in range(candidates * 4):
        gl = G2.deal2(G2.make_units2(s, rng), s, rng)
        if s["hidden"]:
            gl = G.hide(gl, G2.pick_hidden2(gl, s["hidden"], rng))
        lids = G2.pick_lids(gl, s["lids"], rng) if s["lids"] else [0] * len(gl)
        if s["lids"] and sum(1 for x in lids if 0 < x < TIMER) < s["lids"]:
            continue
        if s["timers"]:
            lids, placed = pick_timers(gl, lids, s["timers"], rng)
            if placed < s["timers"]:
                continue
        S = mk(gl, lids)
        sol, nodes = solve(S)
        if sol is None:
            continue
        if len(sol) < s["colors"] * 2:
            continue
        if s["mix"] and not any(G2.mixes(S, sol)):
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
    par = best_par(S) or len(sol)
    out = {
        "n": n,
        "glasses": [[col(u) for u in g] for g in gl],
        "hidden": [[gi, ui] for gi, g in enumerate(gl) for ui, u in enumerate(g) if u & HID],
        "tag": s["tag"],
        "par": min(par, len(sol)),
        "rate": round(rate, 2),
        "target": round(s["target"], 2),
        "nodes": nodes,
    }
    lid_list = [[gi, c] for gi, c in enumerate(lids) if c]
    if lid_list:
        out["lids"] = lid_list
    return out


if __name__ == "__main__":
    if not os.path.exists("levels_v2.json"):
        shutil.copy("levels.json", "levels_v2.json")
    old = json.load(open("levels_v2.json"))["levels"]
    levels = [l for l in old if l["n"] <= KEEP]
    first = int(sys.argv[1]) if len(sys.argv) > 1 else KEEP + 1
    last = int(sys.argv[2]) if len(sys.argv) > 2 else 150
    t0 = time.time()
    done = {}
    if os.path.exists("gen3_partial.json"):
        done = {l["n"]: l for l in json.load(open("gen3_partial.json"))}
    for n in range(first, last + 1):
        if n in done:
            continue
        t = time.time()
        lv = build3(n, random.Random(SEED * 1000 + n))
        done[n] = lv
        json.dump(list(done.values()), open("gen3_partial.json", "w"))
        tm = sum(1 for _, c in lv.get("lids", []) if c > TIMER)
        print(f"{n:3d} bardak={len(lv['glasses'])} bos={sum(1 for g in lv['glasses'] if not g)} par={lv['par']:3d} "
              f"rate={lv['rate']:.2f} target={lv['target']:.2f} seker={sum(g.count(SEKER) for g in lv['glasses'])} "
              f"kapak={len(lv.get('lids', [])) - tm} sayac={tm} {lv['tag']} {time.time()-t:.1f}s", flush=True)
    if all(n in done for n in range(KEEP + 1, 151)):
        levels += [done[n] for n in range(KEEP + 1, 151)]
        json.dump({"version": 3, "cap": CAP, "levels": levels}, open("levels.json", "w"), separators=(",", ":"))
        print("levels.json yazildi, toplam", round(time.time() - t0, 1), "sn")
