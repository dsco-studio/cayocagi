"""Bolum uretici: her bolum icin hedef zorluga en yakin, cozulebilir ve ilginc bir dizilim secer.
Cikti: levels.json (Unity: Assets/CayOcagi/Resources/Levels/levels.json)."""
import json, random, sys, time, statistics
from puzzle import *

RNG_SEED = 20261207
TOTAL = 150


def spec(n):
    """n. bolumun tasarimi (1'den baslar). Testere disli zorluk: her 5. bolum zor, ardindan nefes."""
    s = {"n": n, "empty": 2, "mix": None, "hidden": 0, "tag": ""}
    # renk sayisi egrisi
    if n == 1: c = 2
    elif n == 2: c = 3
    elif n <= 5: c = 3
    elif n <= 10: c = 4
    elif n <= 20: c = 5
    elif n <= 35: c = 6
    elif n <= 55: c = 7
    elif n <= 80: c = 8
    elif n <= 110: c = 9
    else: c = 10
    if n == 1: s["empty"] = 1
    hard = (n % 5 == 0 and n >= 10)
    breather = (n % 5 == 1 and n > 10)
    if hard: c = min(c + 1, 10)
    if breather: c = max(3, c - 1)
    s["colors"] = c
    # zorluk hedefi: oyuncu-taklit basari orani (yuksek = kolay)
    base = 0.95 - 0.55 * min(1.0, (n - 1) / 140)
    if hard: base -= 0.15
    if breather: base += 0.12
    s["target"] = max(0.12, min(0.98, base))
    s["tag"] = "hard" if hard else ""
    # buharli bardak (gizli katman): 16. bolumde tanitilir
    if n == 16:
        s["hidden"] = 2; s["tag"] = "intro_hidden"
    elif n > 16 and n % 4 == 0:
        s["hidden"] = min(2 + (n - 16) // 25, 8)
    # demleme: 31. bolumde tanitilir, sonra her 3 bolumde bir
    if n == 31:
        s["mix"] = (2, 6, 0); s["tag"] = "intro_mix"      # (su, demli, tavsan) -> 4 demli + 4 tavsan
    elif n > 31 and n % 3 == 1:
        s["mix"] = random.Random(n).choice([(2, 6, 0), (2, 2, 4), (2, 10, 0), (6, 6, 4)])
    return s


def make_units(s, rng):
    """Bardaklara dagitilacak birimler (renk listesi)."""
    c = s["colors"]
    units = []
    palette = [x for x in NORMAL_COLORS]
    if s["mix"]:
        w, d, t = s["mix"]
        units += [SU] * w + [DEMLI] * d + [TAVSAN] * t
        mix_glasses = (w + d + t) // CAP
        others = [x for x in palette if x not in (DEMLI, TAVSAN)]
        rng.shuffle(others)
        for col in others[: max(0, c - mix_glasses)]:
            units += [col] * CAP
    else:
        # ilk bolumlerde cay tonlari one cikar
        first = [ACIK, TAVSAN, DEMLI]
        rest = [x for x in palette if x not in first]
        rng.shuffle(rest)
        order = first + rest if s["n"] <= 10 else rng.sample(palette, len(palette))
        for col in order[:c]:
            units += [col] * CAP
    return units


def deal(units, s, rng):
    u = units[:]
    for _ in range(50):
        rng.shuffle(u)
        filled = [tuple(u[k:k + CAP]) for k in range(0, len(u), CAP)]
        # sikici baslangiclari ele: bir bardakta 3+ ayni renk ya da zaten bitmis bardak
        if any(top_run(g)[1] >= 3 or (len(set(g)) == 1) for g in filled):
            continue
        if any(sum(1 for i in range(1, len(g)) if g[i] == g[i - 1]) >= 2 for g in filled):
            continue
        return tuple(filled) + tuple(() for _ in range(s["empty"]))
    return tuple(filled) + tuple(() for _ in range(s["empty"]))


def pick_hidden(state, k, rng):
    """Gizlenecek birimler: ustteki birim hic gizlenmez. (bardak, sira) listesi."""
    cands = [(gi, ui) for gi, g in enumerate(state) for ui in range(len(g) - 1)]
    rng.shuffle(cands)
    return sorted(cands[:k])


def hide(state, positions):
    lst = [list(g) for g in state]
    for gi, ui in positions:
        lst[gi][ui] |= HID
    return tuple(tuple(g) for g in lst)


def build(n, rng, candidates=24):
    s = spec(n)
    best = None
    for _ in range(candidates):
        st = deal(make_units(s, rng), s, rng)
        if s["hidden"]:
            st = hide(st, pick_hidden(st, s["hidden"], rng))
        sol, nodes = solve(st)
        if sol is None:
            continue
        # cok kisa cozumleri ele (n>3)
        if n > 3 and len(sol) < s["colors"] * 2:
            continue
        rate = playout_success(st, random.Random(rng.random()), tries=40)
        score = abs(rate - s["target"])
        if s["mix"] and not any(apply_mixes(st, sol)):
            continue
        if best is None or score < best[0]:
            best = (score, st, sol, rate, nodes)
    if best is None:
        raise RuntimeError(f"bolum {n} uretilemedi")
    _, st, sol, rate, nodes = best
    hidden = [[gi, ui] for gi, g in enumerate(st) for ui, u in enumerate(g) if u & HID]
    return {
        "n": n,
        "glasses": [[col(u) for u in g] for g in st],
        "hidden": hidden,
        "tag": s["tag"],
        "par": len(sol),
        "rate": round(rate, 2),
        "target": round(s["target"], 2),
        "nodes": nodes,
    }


def apply_mixes(st, sol):
    """Cozum yolunda en az bir demleme oluyor mu (demleme bolumlerinde sart)."""
    out = []
    for mv in sol:
        i, j = mv
        _, _, _, mixed = pour(st[i], st[j])
        out.append(mixed)
        st = apply(st, mv)
    return out


if __name__ == "__main__":
    total = int(sys.argv[1]) if len(sys.argv) > 1 else TOTAL
    rng = random.Random(RNG_SEED)
    levels = []
    t0 = time.time()
    for n in range(1, total + 1):
        t = time.time()
        lv = build(n, rng)
        levels.append(lv)
        print(f"{n:3d} c={len([g for g in lv['glasses'] if g])} e={len([g for g in lv['glasses'] if not g])} "
              f"par={lv['par']:3d} rate={lv['rate']:.2f} target={lv['target']:.2f} nodes={lv['nodes']:6d} "
              f"{lv['tag']} {time.time()-t:.1f}s", flush=True)
    json.dump({"version": 1, "cap": CAP, "levels": levels}, open("levels.json", "w"), separators=(",", ":"))
    print("toplam", round(time.time() - t0, 1), "sn")
