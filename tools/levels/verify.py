"""Hesap B: levels.json'daki tum bolumleri puzzle.py cozucusuyle dogrular (par ve cozulebilirlik).
python3 verify.py [levels.json]"""
import json, sys
from puzzle import *
d = json.load(open(sys.argv[1] if len(sys.argv) > 1 else "levels.json"))
bad = 0
for lv in d["levels"]:
    S = from_level(lv)
    sol, nodes = solve(S)
    ok = sol is not None
    if not ok or len(sol) < lv["par"]:
        bad += (not ok)
        print(lv["n"], "COZUM" if ok else "COZUMSUZ!", "par", lv["par"], "->", len(sol) if ok else None)
print("toplam", len(d["levels"]), "cozumsuz", bad)
