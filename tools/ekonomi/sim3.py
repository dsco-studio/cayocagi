"""Cay Ocagi 2.0 ekonomi simulasyonu v3 (olcumlu kazanma oranlari + yeni fiyatlar). python3 sim3.py
Insan oyuncu botdan iyi kabul edilir: ilk deneme kazanma ~ normal .85 / zor .65 / cok zor .50 (Lokum hedefleri).
Kaybedislerin %60'i hamle bitmesi (+5 hamle %75 kurtarir), %40'i takilma (+1 bardak %55 kurtarir)."""
import random, statistics as st
N = 500
def tier(n):
    k = (n - 1) % 12 + 1
    return 2 if k == 12 else 1 if k in (6, 9) else 0
P0 = {0: 0.85, 1: 0.65, 2: 0.50}
REWARD = {0: 25, 1: 40, 2: 60}; PER_MOVE, CAP = 5, 8
LEFT = {0: 5, 1: 2, 2: 1}
STOPS = [40, 90, 150, 220, 290, 360, 430, 500]; STOP_BONUS = 600; PURSE = 60
GIFT = [50]*6 + [150] + [60]*6 + [200] + [70]*6 + [250] + [80]*8 + [400]
DAILY = 40; PER_DAY = 8
MOVES = [500, 700, 900]; GLASS = 400; GLASS3 = 1000
COLL = sorted([(600,10),(1000,30),(1600,60),(800,20),(1200,40),(1800,70),(1400,50),(2000,80),(2400,90),(2600,110),(2800,130),(1000,25),(1400,45),(2000,75)], key=lambda x: x[1])
MILE = {50: 300, 100: 600, 500: 2000}
def run(pr, seed):
    R = random.Random(seed); c = 300; st_ = {"glass": 2, "moves3": 1, "undo": 3}
    help_spent = coll_spent = 0; short = 0; ads = 0; owned = set(); curve = {}
    for n in range(1, N + 1):
        t = tier(n)
        if n % PER_DAY == 0:
            d = n // PER_DAY; g = GIFT[(d - 1) % 30]
            c += g * (2 if pr["ad"] and R.random() < .6 else 1)
            if R.random() < .6: c += DAILY
        p = P0[t] - (0.05 if n > 150 else 0)
        if st_["moves3"] > 0 and t > 0 and R.random() < pr["use"]: st_["moves3"] -= 1; p += 0.08
        tries = 0
        while True:
            tries += 1
            if R.random() < min(.97, p):
                gain = REWARD[t] + PER_MOVE * min(CAP, max(0, int(R.gauss(LEFT[t], 2))))
                if pr["ad"] and R.random() < .5: gain *= 2; ads += 1
                c += gain; break
            out_of_moves = R.random() < .6
            if out_of_moves:
                if pr["ad"] and R.random() < .6: ads += 1; 
                elif R.random() < pr["buy"]:
                    price = MOVES[0]
                    if c >= price: c -= price; help_spent += price
                    else: short += 1; p += 0.12; continue
                else: p += 0.12; continue
                if R.random() < .75: c += REWARD[t]; break
            else:
                if st_["glass"] > 0 and R.random() < pr["use"]: st_["glass"] -= 1; ok = R.random() < .55
                elif R.random() < pr["buy"] * 0.6:
                    if c >= GLASS: c -= GLASS; help_spent += GLASS; ok = R.random() < .55
                    else: short += 1; ok = False
                else: ok = False
                if ok: c += REWARD[t]; break
            p += 0.12
        if n % 10 == 0: c += PURSE
        if n in MILE: c += MILE[n]
        if n in STOPS:
            c += STOP_BONUS
            for k in st_: st_[k] += 1
        for price, lvl in COLL:
            if lvl <= n and (price, lvl) not in owned and c >= price + 500 and R.random() < pr["coll"]:
                c -= price; coll_spent += price; owned.add((price, lvl))
        curve[n] = c
    return dict(c=c, help=help_spent, coll=coll_spent, short=short, ads=ads, curve=curve, owned=len(owned))
PR = {"cimri": dict(buy=.15, use=.3, coll=.3, ad=False), "orta": dict(buy=.5, use=.6, coll=.5, ad=False),
      "harcayan": dict(buy=.9, use=.9, coll=.8, ad=False), "reklamci": dict(buy=.3, use=.6, coll=.5, ad=True)}
for k, pr in PR.items():
    rs = [run(pr, s) for s in range(200)]
    m = lambda f: int(st.mean(r[f] for r in rs))
    cur = {n: int(st.median(r["curve"][n] for r in rs)) for n in (40, 100, 150, 220, 300, 400, 500)}
    print(f"{k:9s} son {m('c'):6d} | yardima {m('help'):6d} | koleksiyon {m('coll'):6d} ({st.mean(r['owned'] for r in rs):.1f}/14) | sekeri yetmedi {m('short'):3d} kez | reklam {m('ads'):4d}")
    print("          seker egrisi (medyan):", cur)
