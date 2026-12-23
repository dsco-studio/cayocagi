"""2.1.1 (23.12.2026): "Karisik Siparis" bolumleri. 151'den sonra her 12'lik dalganin 4. ve 10. bolumu, o gune kadar HIC yan yana
gelmemis kurallari birlestirir (seker + kapak, seker + sayac, kapak + sayac; 260'tan sonra bugu da katilir; 380'den sonra uclu).
Zorluk hedefi ve hamle siniri gen_levels4 ile ayni; dalgadaki yerleri normal bolum oldugu icin zor/cok zor sirasi degismez.
  python3 gen_mix.py gen 0 2 ; python3 gen_mix.py gen 1 2     # iki cekirdek -> mix_<k>.json
  python3 gen_mix.py merge                                      # levels.json icine yazar (etiket "mix"), par + hamle siniri dahil
  python3 verify.py && python3 convert_levels.py
"""
import json, os, random, sys, time
from puzzle import *
import gen_levels4 as G4

NS = [n for n in range(151, 501) if (n - 1) % 12 + 1 in (4, 10)]
IKI = [("sk", dict(sugar=2, lids=1)), ("ss", dict(sugar=2, timers=1)), ("ks", dict(lids=1, timers=1))]
BUG = [("bsk", dict(sugar=1, lids=1, hidden=3)), ("bks", dict(lids=1, timers=1, hidden=3)), ("bss", dict(sugar=2, timers=1, hidden=3))]
UC = [("sks", dict(sugar=2, lids=1, timers=1)), ("skk", dict(sugar=2, lids=2)), ("bsks", dict(sugar=1, lids=1, timers=1, hidden=2))]


def spec(i, n):
    s = G4.spec4(n)
    havuz = IKI if n < 260 else IKI + BUG if n < 380 else BUG + UC + IKI[:1]
    ad, k = havuz[i % len(havuz)]
    c = 10 if n < 260 else 11
    c -= 1 if len(k) == 2 else 2
    s.update(mix=None, sugar=0, lids=0, timers=0, hidden=0, empty=2, colors=c, tag="mix")
    s.update(k)
    return ad, s


def uret(i, n):
    ad, s = spec(i, n)
    for d in range(4):
        try:
            lv = G4.build4(n, random.Random(20261223 * 1000 + n + d * 7), candidates=16, s=s)
            break
        except RuntimeError:
            s["colors"] -= 1
    lv["kombo"] = ad
    lv["m"] = G4.move_limit(lv)
    return lv


if __name__ == "__main__":
    if sys.argv[1] == "gen":
        k, kac = int(sys.argv[2]), int(sys.argv[3]); fn = f"mix_{k}.json"
        done = {l["n"]: l for l in json.load(open(fn))} if os.path.exists(fn) else {}
        for i, n in enumerate(NS):
            if i % kac != k or n in done:
                continue
            t = time.time(); lv = uret(i, n); done[n] = lv
            json.dump([done[x] for x in sorted(done)], open(fn, "w"))
            print(f"{n:3d} {lv['kombo']:5s} bardak={len(lv['glasses'])} par={lv['par']:3d} m={lv['m']:3d} rate={lv['rate']:.2f} hedef={lv['target']:.2f} {time.time()-t:.1f}s", flush=True)
    else:
        d = json.load(open("levels.json")); L = {l["n"]: l for l in d["levels"]}; say = 0
        for f in ("mix_0.json", "mix_1.json"):
            for l in json.load(open(f)):
                l = dict(l); l.pop("kombo", None); L[l["n"]] = l; say += 1
        d["levels"] = [L[n] for n in sorted(L)]
        json.dump(d, open("levels.json", "w"), separators=(",", ":")); print("yazildi", say, len(d["levels"]))
