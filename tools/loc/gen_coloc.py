# -*- coding: utf-8 -*-
"""COLoc.cs ureticisi (v1.2, 4 dil: tr, en, de, az).
Kullanim: python gen_coloc.py <eski COLoc.cs> <yeni COLoc.cs>
Eski dosyadaki TR/EN metinleri okur, loc_de_az.py'deki DE/AZ cevirileri ve yeni anahtarlari ekler.
Yeni metin eklerken: 4 dilli olarak loc_de_az.NEW'e yaz, sonra bu betigi calistir.
"""
import re, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from loc_de_az import DE_AZ, NEW

src = open(sys.argv[1], encoding='utf-8').read()
pat = r'\{\s*"([^"]+)",\s*new\[\]\s*\{\s*"((?:[^"\\]|\\.)*)",\s*"((?:[^"\\]|\\.)*)"(?:,\s*"((?:[^"\\]|\\.)*)",\s*"((?:[^"\\]|\\.)*)")?\s*\}\s*\}'
items = []
for m in re.finditer(pat, src, re.S):
    k, tr, en = m.group(1), m.group(2), m.group(3)
    if k in NEW: continue
    if k not in DE_AZ: raise SystemExit("DE/AZ cevirisi eksik: " + k)
    de, az = DE_AZ[k]
    items.append((k, tr, en, de, az))
have = {i[0] for i in items}
for k, v in NEW.items():
    if k not in have: items.append((k,) + tuple(v))

def esc(s):
    # loc_de_az.py'deki metinler ham; C# icin kacis (eski dosyadan gelenler zaten kacisli)
    return s
def q(s, raw):
    if raw: s = s.replace('\\', '\\\\').replace('"', '\\"')
    return '"' + s + '"'

newkeys = set(NEW.keys())
lines = []
for k, tr, en, de, az in items:
    if k in newkeys:
        vals = [q(x, True) for x in (tr, en, de, az)]
    else:
        vals = [q(tr, False), q(en, False), q(de, True), q(az, True)]
    lines.append('            { "%s", new[] { %s } },' % (k, ", ".join(vals)))

for k, tr, en, de, az in items:
    for s in (de, az):
        for ph in re.findall(r'\{\d\}', tr):
            if ph not in s: raise SystemExit("yer tutucu eksik %s %s" % (k, ph))

out = '''using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Metinler: Turkce, Ingilizce, Almanca, Azerice (v1.2).
    // URETILMIS DOSYA: tools/loc/gen_coloc.py ile yazildi. Yeni metni loc_de_az.py'ye 4 dilli ekleyip betigi calistir.
    public static class COLoc
    {
        public static readonly string[] Langs = { "tr", "en", "de", "az" };

        static string cachedLang;
        static int cachedIdx;
        public static int Idx
        {
            get
            {
                if (cachedLang != COSave.lang)
                {
                    cachedLang = COSave.lang;
                    cachedIdx = System.Array.IndexOf(Langs, cachedLang);
                    if (cachedIdx < 0) cachedIdx = 1;
                }
                return cachedIdx;
            }
        }

        public static bool En => Idx == 1;
        // Turkce ve Azerice: i/İ ve ı/I ayrimi
        public static bool Turkic => Idx == 0 || Idx == 3;

        public static string NextLang(string l)
        {
            int i = System.Array.IndexOf(Langs, l);
            return Langs[(i + 1 + Langs.Length) % Langs.Length];
        }

        // ilk acilis: cihaz dili (Azerice Unity'nin dil listesinde yok, kultur adindan okunur)
        public static string SystemLang()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Turkish: return "tr";
                case SystemLanguage.German: return "de";
            }
            try
            {
                var c = System.Globalization.CultureInfo.CurrentUICulture;
                if (c != null && c.TwoLetterISOLanguageName == "az") return "az";
            }
            catch { }
            return "en";
        }

        static readonly Dictionary<string, string[]> t = new Dictionary<string, string[]>
        {
@@ENTRIES@@
        };

        static readonly string[][] months =
        {
            new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" },
            new[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" },
            new[] { "Januar", "Februar", "März", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember" },
            new[] { "yanvar", "fevral", "mart", "aprel", "may", "iyun", "iyul", "avqust", "sentyabr", "oktyabr", "noyabr", "dekabr" },
        };
        static readonly string[][] days =
        {
            new[] { "Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi" },
            new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" },
            new[] { "Sonntag", "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag" },
            new[] { "bazar", "bazar ertəsi", "çərşənbə axşamı", "çərşənbə", "cümə axşamı", "cümə", "şənbə" },
        };

        // kulturden bagimsiz tarih (iOS'ta kultur verisi kirpilabilir)
        public static string Date(System.DateTime d)
        {
            int dw = (int)d.DayOfWeek, m = d.Month - 1, i = Idx;
            switch (i)
            {
                case 1: return days[1][dw] + ", " + months[1][m] + " " + d.Day;
                case 2: return days[2][dw] + ", " + d.Day + ". " + months[2][m];
                case 3: return d.Day + " " + months[3][m] + ", " + days[3][dw];
                default: return d.Day + " " + months[0][m] + " " + days[0][dw];
            }
        }

        // kisa tarih (paylasim metni)
        public static string DateShort(System.DateTime d)
        {
            int m = d.Month - 1;
            switch (Idx)
            {
                case 1: return months[1][m] + " " + d.Day;
                case 2: return d.Day + ". " + months[2][m];
                case 3: return d.Day + " " + months[3][m];
                default: return d.Day + " " + months[0][m];
            }
        }

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return key;
            int i = Idx;
            return i < v.Length && !string.IsNullOrEmpty(v[i]) ? v[i] : v[1];
        }

        public static string F(string key, params object[] args) => string.Format(T(key), args);

        // Turkce/Azerice'ye uygun kucuk harf (I -> ı, İ -> i); cumle icinde ad kullanirken
        public static string Lower(string s)
        {
            if (!Turkic) return s.ToLowerInvariant();
            return s.Replace('I', 'ı').Replace('İ', 'i').ToLowerInvariant();
        }
    }
}
'''.replace('@@ENTRIES@@', "\n".join(lines))
open(sys.argv[2], 'w', encoding='utf-8').write(out)
print("anahtar:", len(items))
