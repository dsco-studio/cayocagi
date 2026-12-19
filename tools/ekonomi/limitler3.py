"""Hamle sinirini par'a gore sikilastirir (kullanici: 'bolumler cok kolay, hamle cok fazla', 19.12.2026).
Eski sinir bot (%85 acgozlu) olcumune gore 2-2.5 x par'di. Yeni:
  1-10   : par + max(4, ceil(0.5 par))
  normal : ceil(1.45 par) + 2
  zor    : ceil(1.30 par) + 2
  cok zor: ceil(1.20 par) + 2
Her zaman m >= par + 3 (par cozucunun buldugu bir cozum oldugu icin bolum hep cozulebilir).
python3 limitler3.py <levels.json> [<levels.json> ...]"""
import json, math, sys
def lim(i, d):
    p = d["par"]
    if i < 10: m = p + max(4, math.ceil(0.5 * p))
    elif d.get("tag") == "vhard": m = math.ceil(1.20 * p) + 2
    elif d.get("tag") == "hard": m = math.ceil(1.30 * p) + 2
    else: m = math.ceil(1.45 * p) + 2
    # bugulu katman: oyuncu rengi bilmeden oynar (cozucu bilir) -> +3; kapakli bardak -> +2
    if d.get("h") or d.get("hidden"): m += 3
    if d.get("l") or d.get("lids"): m += 2
    return max(m, p + 3)
for path in sys.argv[1:]:
    L = json.load(open(path, encoding="utf-8"))
    lv = L["levels"] if isinstance(L, dict) else L
    old = [d.get("m", 0) for d in lv]
    for i, d in enumerate(lv): d["m"] = lim(i, d)
    json.dump(L, open(path, "w", encoding="utf-8"), ensure_ascii=False, separators=(",", ":"))
    print(path, "ortalama m", round(sum(old) / len(old), 1), "->", round(sum(d["m"] for d in lv) / len(lv), 1))
