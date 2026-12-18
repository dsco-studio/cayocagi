"""gen_levels.py ciktisini (levels.json) Unity bicimine cevirir:
Assets/CayOcagi/Resources/Levels/levels.json  ->  {"version":1,"levels":[{n,g:["1,4,2",""],h:[gi,ui,...],tag,par}]}
Bolum 1 ogretici icin elle sabitlenir: [[1,1,2,2],[2,2,1,1],[]]."""
import json, sys
src = sys.argv[1] if len(sys.argv) > 1 else "levels.json"
dst = sys.argv[2] if len(sys.argv) > 2 else "../../CayOcagi/Assets/CayOcagi/Resources/Levels/levels.json"
d = json.load(open(src))
out = []
for l in d["levels"]:
    g, h, par = l["glasses"], l["hidden"], l["par"]
    if l["n"] == 1:
        g, h, par = [[1, 1, 2, 2], [2, 2, 1, 1], []], [], 3
    o = {"n": l["n"], "g": [",".join(map(str, x)) for x in g], "h": [v for p in h for v in p], "tag": l["tag"], "par": par}
    if l.get("lids"):                       # Hesap B: kapakli bardaklar [bardak, anahtar renk] ciftleri
        o["l"] = [v for p in l["lids"] for v in p]
    if l.get("m"):                          # v2.0: hamle siniri
        o["m"] = l["m"]
    out.append(o)
json.dump({"version": d.get("version", 1), "levels": out}, open(dst, "w"), separators=(",", ":"))
print(len(out), "bolum yazildi ->", dst)
