# -*- coding: utf-8 -*-
"""Ek diller (es, fr, it, pt): ek_diller.txt -> Core/COLocEk.cs
Satir: anahtar | es | fr | it | pt. Kullanim: python tools/loc/ek_diller.py
COLoc.T ve COLoc2.T bu tabloya dil sirasi 4 ve uzerindeyse bakar; eksik metin Ingilizce gorunur.
Denetim: her anahtar oyunda olmali, oyundaki her anahtar burada olmali, yer tutucular ayni kalmali."""
import os, re, sys
K = os.path.dirname(os.path.abspath(__file__)); C = os.path.join(K, "../../CayOcagi/Assets/CayOcagi/Scripts/Core")
pat = r'\{\s*"([^"]+)",\s*new\[\]\s*\{\s*((?:"(?:[^"\\]|\\.)*"\s*,?\s*)+)\}\s*\}'
oyun = {}
for f in ("COLoc.cs", "COLoc2.cs"):
    for m in re.finditer(pat, open(os.path.join(C, f), encoding="utf-8").read(), re.S):
        oyun[m.group(1)] = re.findall(r'"((?:[^"\\]|\\.)*)"', m.group(2))
ek, hata = {}, []
for n, l in enumerate(open(os.path.join(K, "ek_diller.txt"), encoding="utf-8"), 1):
    l = l.rstrip("\n")
    if not l.strip() or l.startswith("#"): continue
    p = l.split(" | ")
    if len(p) != 5: hata.append("satir %d: %d parca" % (n, len(p))); continue
    if p[0] in ek: hata.append("iki kez: " + p[0])
    ek[p[0]] = p[1:]
for k in oyun:
    if k not in ek: hata.append("eksik: " + k)
for k, v in ek.items():
    if k not in oyun: hata.append("fazla: " + k); continue
    yt = sorted(set(re.findall(r"\{\d\}", oyun[k][1])))
    for d, s in zip(("es", "fr", "it", "pt"), v):
        if sorted(set(re.findall(r"\{\d\}", s))) != yt: hata.append("yer tutucu %s %s: %s" % (k, d, s))
        if '"' in s: hata.append("tirnak %s %s" % (k, d))
        if not s.strip(): hata.append("bos %s %s" % (k, d))
if hata: print("\n".join(hata)); sys.exit(1)
o = ["using System.Collections.Generic;", "", "namespace CayOcagi", "{",
     "    // Ek diller: Ispanyolca, Fransizca, Italyanca, Portekizce (Brezilya). URETILMIS DOSYA: tools/loc/ek_diller.py", "    public static class COLocEk", "    {",
     "        public static readonly Dictionary<string, string[]> T = new Dictionary<string, string[]>", "        {"]
o += ['            { "%s", new[] { %s } },' % (k, ", ".join('"%s"' % s.replace("\\", "\\\\") for s in v)) for k, v in ek.items()]
o += ["        };", "    }", "}", ""]
open(os.path.join(C, "COLocEk.cs"), "w", encoding="utf-8").write("\n".join(o)); print("tamam:", len(ek), "anahtar x 4 dil")
