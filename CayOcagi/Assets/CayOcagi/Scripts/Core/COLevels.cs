using System;
using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    [Serializable]
    public class LevelDef
    {
        public int n;
        public string[] g;     // her bardak: "1,4,2" (alttan uste), bos bardak ""
        public int[] h;        // gizli birimler: bardak,sira,bardak,sira...
        public string tag;     // "", "hard", "intro_hidden", "intro_mix", "intro_sugar", "intro_lid", "mix", "daily"
        public int par;        // cozucunun buldugu hamle sayisi
        public int[] l;        // kapakli bardaklar: bardak,anahtarRenk,bardak,anahtarRenk...
        public int m;          // v2.0: hamle siniri (0 = par'dan hesaplanir)
        public int[] s;        // v3.0 "Sira Bende": caylarin istenme sirasi (renkler)
    }

    [Serializable]
    class LevelFile
    {
        public int version;
        public LevelDef[] levels;
    }

    // Bolumleri Resources/Levels/levels.json'dan okur. 150'den sonrasi "usta" modu:
    // eski bolumler renkleri degistirilerek yeniden gelir (cozulebilirlik korunur).
    public static class COLevels
    {
        static LevelDef[] all;

        public static int Count
        {
            get { Load(); return all.Length; }
        }

        static void Load()
        {
            if (all != null) return;
            var ta = Resources.Load<TextAsset>("Levels/levels");
            if (ta == null)
            {
                Debug.LogError("Cay Ocagi: Resources/Levels/levels.json bulunamadi");
                all = new LevelDef[0];
                return;
            }
            all = JsonUtility.FromJson<LevelFile>(ta.text).levels;
        }

        public static bool IsMaster(int number) => number > Count;

        public static LevelDef Get(int number)
        {
            Load();
            if (all.Length == 0) return null;
            if (number <= all.Length) return all[number - 1];
            // usta modu: 31..son arasindan deterministik secim + renk karistirma
            var rng = new System.Random(number * 7919 + 17);
            return Remix(number, rng, true);
        }

        // gunun cayi: tarihe gore deterministik (herkes ayni gun ayni bulmacayi oynar)
        public static LevelDef GetDaily(int dateKey)
        {
            Load();
            if (all.Length == 0) return null;
            var rng = new System.Random(dateKey * 31 + 977);
            var d = Remix(0, rng, false);
            d.tag = "daily";
            return d;
        }

        static LevelDef Remix(int number, System.Random rng, bool keepHard)
        {
            // usta modu: 31..son; gunun cayi: 31..220 arasindan, cok zor olmayan (v2.0: 500 bolum)
            int from = Mathf.Min(31, all.Length);
            int to = keepHard ? all.Length : Mathf.Min(220, all.Length);
            var src = all[from - 1 + rng.Next(to - from + 1)];
            for (int k = 0; k < 8 && !keepHard && src.tag == "vhard"; k++) src = all[from - 1 + rng.Next(to - from + 1)];
            int[] perm = ColorPermutation(rng);
            // v2.0: usta modunda zorluk etiketi (zor/cok zor) ve hamle siniri korunur
            var d = new LevelDef { n = number, h = src.h, tag = keepHard && (src.tag == "hard" || src.tag == "vhard") ? src.tag : "", par = src.par, m = keepHard ? src.m : 0, g = new string[src.g.Length] };
            if (src.l != null && src.l.Length > 0)
            {
                d.l = (int[])src.l.Clone();
                for (int k = 1; k < d.l.Length; k += 2)
                    if (d.l[k] < perm.Length) d.l[k] = perm[d.l[k]];      // sayacli kapak (>= 100) degismez
            }
            for (int i = 0; i < src.g.Length; i++)
            {
                if (string.IsNullOrEmpty(src.g[i])) { d.g[i] = ""; continue; }
                var parts = src.g[i].Split(',');
                for (int k = 0; k < parts.Length; k++) parts[k] = perm[int.Parse(parts[k])].ToString();
                d.g[i] = string.Join(",", parts);
            }
            return d;
        }

        public static bool IsDaily(LevelDef d) => d != null && d.tag == "daily";
        // v3.0 "Sira Bende": her 10 bolumde bir acilan ozel bolumler (tools/levels/sira). Ana ilerlemeyi degistirmez.
        static LevelDef[] siralar;
        static LevelDef[] Siralar { get { if (siralar == null) { var t = Resources.Load<TextAsset>("Levels/siparis"); siralar = t != null ? JsonUtility.FromJson<LevelFile>(t.text).levels : new LevelDef[0]; } return siralar; } }
        public static int SiraSayisi => Siralar.Length;
        public static LevelDef GetSira(int k) => k >= 1 && k <= Siralar.Length ? Siralar[k - 1] : null;
        public static bool IsSira(LevelDef d) => d != null && d.tag == "sira";
        // ilerlemeye gore acilmis son ozel bolum (10. bolum bitince 1.)
        public static int SiraAcik => Mathf.Min(SiraSayisi, (COSave.level - 1) / 10);
        // oynanmamis ilk ozel bolum; yoksa 0
        public static int SiraBekleyen { get { for (int k = 1; k <= SiraAcik; k++) if (COSave.SiraYildiz(k) == 0) return k; return 0; } }

        // ust plakada ve pencerelerde gorunen ad
        public static string Title(LevelDef d, int number)
        {
            if (IsDaily(d)) return COLoc.T("daily.title");
            if (IsSira(d)) return COLoc2.T("sira.t") + " " + d.n;
            return IsMaster(number) ? COLoc.F("master", number - Count) : COLoc.F("level", number);
        }

        // demli, tavsan kani ve su sabit kalir (demleme kurali bunlara bagli)
        static int[] ColorPermutation(System.Random rng)
        {
            var perm = new int[Liquid.Count];
            for (int i = 0; i < perm.Length; i++) perm[i] = i;
            var free = new List<int> { Liquid.Acik, Liquid.Elma, Liquid.Ihlamur, Liquid.Adacayi, Liquid.Kusburnu,
                                       Liquid.Sahlep, Liquid.Mavi, Liquid.Bogurtlen, Liquid.Portakal };
            var shuffled = new List<int>(free);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
            }
            for (int i = 0; i < free.Count; i++) perm[free[i]] = shuffled[i];
            return perm;
        }

        public static List<List<int>> BuildState(LevelDef d)
        {
            var s = new List<List<int>>();
            foreach (var line in d.g)
            {
                var g = new List<int>();
                if (!string.IsNullOrEmpty(line))
                    foreach (var p in line.Split(',')) g.Add(int.Parse(p));
                s.Add(g);
            }
            if (d.h != null)
                for (int k = 0; k + 1 < d.h.Length; k += 2)
                {
                    int gi = d.h[k], ui = d.h[k + 1];
                    if (gi < s.Count && ui < s[gi].Count && ui < s[gi].Count - 1) s[gi][ui] |= CORules.Hid;
                }
            return s;
        }

        public static bool HasMix(LevelDef d)
        {
            foreach (var line in d.g)
                if (!string.IsNullOrEmpty(line))
                    foreach (var p in line.Split(','))
                        if (int.Parse(p) == Liquid.Su) return true;
            return false;
        }

        public static bool IsHard(LevelDef d) => d != null && (d.tag == "hard" || d.tag == "vhard");
        public static bool IsVeryHard(LevelDef d) => d != null && d.tag == "vhard";
        // 2.1.1: "Karisik Siparis" = daha once yan yana gelmemis iki-uc kural ayni bolumde (tools/levels/gen_mix.py)
        public static bool IsMixed(LevelDef d) => d != null && d.tag == "mix";

        // v2.0: 0 normal, 1 zor, 2 cok zor (bolum verisindeki tag'den)
        public static int TierOf(LevelDef d) => d == null || IsDaily(d) ? 0 : d.tag == "vhard" ? 2 : d.tag == "hard" ? 1 : 0;

        // v2.0: hamle siniri. Veride m varsa o (zorluk botunun ayari), yoksa kisa cozumden (par) cömert bir pay.
        // Gunun cayi ve par'i bilinmeyen bolumler sinirsiz (0).
        public static int MoveLimit(LevelDef d)
        {
            if (d == null || IsDaily(d) || d.par <= 0) return 0;
            if (d.m > 0) return d.m;
            int t = TierOf(d);
            float f = t == 2 ? 1.25f : t == 1 ? 1.4f : 1.7f;
            return Mathf.CeilToInt(d.par * f) + (t == 2 ? 2 : t == 1 ? 3 : 5);
        }

        public static bool HasSugar(LevelDef d)
        {
            foreach (var line in d.g)
                if (!string.IsNullOrEmpty(line))
                    foreach (var p in line.Split(','))
                        if (int.Parse(p) == Liquid.Seker) return true;
            return false;
        }

        // renk kapagi (anahtar renk 1..13) var mi
        public static bool HasLids(LevelDef d)
        {
            if (d.l == null) return false;
            for (int k = 1; k < d.l.Length; k += 2) if (d.l[k] > 0 && d.l[k] < CORules.Timer) return true;
            return false;
        }

        // v1.2: demlenen bardak (sayacli kapak) var mi
        public static bool HasTimers(LevelDef d)
        {
            if (d.l == null) return false;
            for (int k = 1; k < d.l.Length; k += 2) if (d.l[k] > CORules.Timer) return true;
            return false;
        }

        // bardak basina kapak anahtar rengi (0 = kapak yok)
        public static int[] BuildLids(LevelDef d, int count)
        {
            var lids = new int[count];
            if (d.l != null)
                for (int k = 0; k + 1 < d.l.Length; k += 2)
                    if (d.l[k] < count) lids[d.l[k]] = d.l[k + 1];
            return lids;
        }

        // yildiz: par = kisa cozum (tools/levels/par.py). <= par*1.2+2: 3, <= par*1.6: 2, digeri 1.
        // geri al / ipucu / +bardak kullanildiysa en fazla 2.
        public static int StarsFor(int par, int moves, bool assisted)
        {
            int s = par <= 0 || moves <= Mathf.CeilToInt(par * 1.2f) + 2 ? 3 : moves <= Mathf.CeilToInt(par * 1.6f) ? 2 : 1;
            if (assisted) s = Mathf.Min(s, 2);
            return s;
        }
    }
}
