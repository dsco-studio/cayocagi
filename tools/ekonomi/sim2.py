# Çay Ocağı 2.0 ekonomi simülasyonu (500 bölüm, hamle sınırı, çay yolculuğu haritası)
# Çalıştır: python3 tools/ekonomi/sim2.py
import random, statistics as st

N = 500
def tier(n):            # 12'lik dalga: 6. ve 9. zor, 12. çok zor (Lokum'daki ritim)
    k = (n - 1) % 12 + 1
    return 2 if k == 12 else 1 if k in (6, 9) else 0
WIN_RATE = {0: 0.80, 1: 0.55, 2: 0.38}        # ilk denemede kazanma olasılığı (bot hedefleri)
REWARD = {0: 25, 1: 40, 2: 60}                # kazanma ödülü (şeker)
PER_MOVE, MOVE_CAP = 5, 8                      # kalan hamle başına 5, en fazla 8 hamle
# çay yolculuğu: 8 durak (Rize → İstanbul); durağa varınca 600 şeker + her güçlendiriciden 1; her 10 bölümde küçük kese 60
STOPS = [40, 90, 150, 220, 290, 360, 430, 500]
STOP_BONUS, PURSE10 = 600, 60
DAILY_TEA = 40                                 # günün çayı
GIFT_30 = [50]*6 + [150] + [60]*6 + [200] + [70]*6 + [250] + [80]*8 + [400]   # 30 günlük takvim
MORE_MOVES = [500, 700, 900]                   # +5 hamle (aynı denemede artan)
BOOSTER_PACK = {"geri": 240, "bardak": 300, "suzgec": 450}  # 3'lü paket
LEVELS_PER_DAY = 8

def run(profile, seed):
    rnd = random.Random(seed)
    coins = 300; spent_help = 0; ads = 0; stuck_buys = 0; boosters = {"geri": 3, "bardak": 2, "suzgec": 1}
    region = 0; low = coins; curve = {}
    for n in range(1, N + 1):
        t = tier(n)
        if n % LEVELS_PER_DAY == 0:
            day = n // LEVELS_PER_DAY
            coins += DAILY_TEA + GIFT_30[(day - 1) % 30] * (2 if profile["ad"] and rnd.random() < .7 else 1)
        tries = 0
        while True:
            tries += 1
            p = WIN_RATE[t] + 0.15 * (tries - 1)          # her denemede öğrenir
            # güçlendirici kullanır mı?
            if tries >= 2 and t > 0 and rnd.random() < profile["booster"]:
                k = rnd.choice(list(boosters))
                if boosters[k] == 0 and coins >= BOOSTER_PACK[k] and rnd.random() < profile["buy"]:
                    coins -= BOOSTER_PACK[k]; spent_help += BOOSTER_PACK[k]; boosters[k] += 3
                if boosters[k] > 0: boosters[k] -= 1; p += 0.25
            if rnd.random() < min(p, 0.97):
                left = rnd.randint(0, MOVE_CAP + 4) if t == 0 else rnd.randint(0, 5)
                gain = REWARD[t] + PER_MOVE * min(left, MOVE_CAP)
                if profile["ad"] and rnd.random() < 0.5: gain *= 2; ads += 1
                coins += gain
                break
            # kaybetti: +5 hamle?
            if profile["ad"] and rnd.random() < 0.5:
                ads += 1
                if rnd.random() < 0.6: coins += REWARD[t]; break
            if coins >= MORE_MOVES[0] and rnd.random() < profile["buy"]:
                coins -= MORE_MOVES[0]; spent_help += MORE_MOVES[0]; stuck_buys += 1
                if rnd.random() < 0.7: coins += REWARD[t]; break
        if n % 10 == 0: coins += PURSE10
        if n in STOPS:
            coins += STOP_BONUS; region += 1
            for k in boosters: boosters[k] += 1
        low = min(low, coins); curve[n] = coins
    return dict(coins=coins, help=spent_help, ads=ads, stuck=stuck_buys, low=low, curve=curve, region=region)

profiles = {
    "Reklam izlemeyen, harcayan":  {"ad": False, "booster": .6, "buy": .8},
    "Reklam izlemeyen, cimri":     {"ad": False, "booster": .3, "buy": .2},
    "Reklam izleyen, harcayan":    {"ad": True,  "booster": .6, "buy": .8},
}
for name, pr in profiles.items():
    rs = [run(pr, s) for s in range(200)]
    print(f"\n== {name}")
    for n in (20, 50, 100, 200, 300, 500):
        print(f"  Bölüm {n:3}: ortalama şeker {st.mean(r['curve'][n] for r in rs):7.0f}")
    print(f"  Yardıma harcanan (ort.): {st.mean(r['help'] for r in rs):.0f} | +5 hamle alımı: {st.mean(r['stuck'] for r in rs):.1f} | izlenen reklam: {st.mean(r['ads'] for r in rs):.0f}")
    print(f"  Yolculuk: {st.mean(r['region'] for r in rs):.1f}/8 durak | en düşük bakiye (ort.): {st.mean(r['low'] for r in rs):.0f}")
