"""Hamle sinirlari v2 (olcumlu): 'orta' oyuncunun sinirsiz kazanmalarindaki adim dagilimindan (adimlar*.jsonl).
Kazanilabilen oyunlarin normalde %90'i, zorda %70'i, cok zorda %50'si sinir icinde biter. levels.json'a 'm' yazar."""
import json, math
P = '../levels/levels.json'; d = json.load(open(P)); L = {l['n']: l for l in d['levels']}
S = {}
for f in ('adimlar.jsonl', 'adimlar_yeni.jsonl'):
    for line in open(f):
        r = json.loads(line); S[r['n']] = r['steps']
Q = {0: 0.90, 1: 0.70, 2: 0.50}
def tier(l): return {'vhard': 2, 'hard': 1}.get(l['tag'], 0)
rep = {0: [], 1: [], 2: []}
for n, l in L.items():
    par, t, st = l['par'], tier(l), sorted(S[n])
    lo = {0: math.ceil(par * 1.3) + 3, 1: math.ceil(par * 1.15) + 2, 2: par + 2}[t]
    hi = math.ceil(par * 2.2) + 6
    if len(st) >= 12: m = st[min(len(st) - 1, int(len(st) * Q[t]))]
    else: m = math.ceil(par * {0: 1.6, 1: 1.35, 2: 1.2}[t]) + {0: 4, 1: 3, 2: 2}[t]
    if l['tag'].startswith('intro') or n <= 10: m = max(m, par * 2 + 6)
    m = max(lo, min(hi, m)); l['m'] = m
    if n > 10: rep[t].append((sum(1 for s in st if s <= m) / 300, len(st) / 300, m / par))
d['levels'] = [L[n] for n in sorted(L)]
json.dump(d, open(P, 'w'), separators=(",", ":"))
for t in (0, 1, 2):
    r = rep[t]; print("tier", t, "adet", len(r), "sinirla kazanma %.2f" % (sum(x[0] for x in r) / len(r)), "sinirsiz %.2f" % (sum(x[1] for x in r) / len(r)), "m/par %.2f" % (sum(x[2] for x in r) / len(r)))
