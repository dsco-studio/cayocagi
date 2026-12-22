using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace CayOcagi
{
    // v2.1 Haftanin Siparisi: her hafta (pazartesi baslar) Cayci Usta'ya uc cay siparisi gelir. Kazanilan her bolumde
    // tamamlanan bardaklar siparise sayilir (yarida birakilan bolum sayilmaz). Biten siparisin odulu alinir;
    // ucu de bitince buyuk odul verilir. Cesitler oyuncunun onundeki bolumlerde en cok cikan caylardan secilir.
    public static class COOrder
    {
        public const int Count = 3, Horizon = 30;                  // siparis, bakilan bolum sayisi
        public const int BonusCoins = 150;                         // ucu de bitince (+ 1 ipucu + 1 suzgec)

        public class Item { public int liq, target, have; public bool claimed; public bool Done => have >= target; public int Reward => 60 + target * 3; }

        static Item[] items; static int yuklenen = -1;

        // 1 Ocak 2024 pazartesi: o gunden bugune gecen hafta
        public static int WeekKey(DateTime d) => (int)((d.Date - new DateTime(2024, 1, 1)).TotalDays / 7.0);
        public static int DaysLeft { get { int dw = ((int)DateTime.Now.DayOfWeek + 6) % 7; return 7 - dw; } }      // pazartesi 7 ... pazar 1

        public static Item[] Items { get { Ensure(); return items; } }
        public static bool BonusClaimed => (COSave.wkBonus == WeekKey(DateTime.Now));
        public static bool AllClaimed { get { foreach (var i in Items) if (!i.claimed) return false; return true; } }
        public static bool AnyClaimable { get { foreach (var i in Items) if (i.Done && !i.claimed) return true; return false; } }
        public static int Have { get { int t = 0; foreach (var i in Items) t += Mathf.Min(i.have, i.target); return t; } }
        public static int Need { get { int t = 0; foreach (var i in Items) t += i.target; return t; } }

        static void Ensure()
        {
            int k = WeekKey(DateTime.Now);
            if (items != null && yuklenen == k) return;
            if (COSave.wkKey == k && Parse(COSave.wkData)) { yuklenen = k; return; }
            Create(k);
            yuklenen = k;
            Store();
        }

        static bool Parse(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            var p = s.Split(';');
            if (p.Length != Count) return false;
            var r = new Item[Count];
            for (int i = 0; i < Count; i++)
            {
                var a = p[i].Split(':');
                if (a.Length != 4 || !int.TryParse(a[0], out int l) || !int.TryParse(a[1], out int t) || !int.TryParse(a[2], out int h)) return false;
                if (l <= 0 || l >= Liquid.Su || t <= 0) return false;
                r[i] = new Item { liq = l, target = t, have = h, claimed = a[3] == "1" };
            }
            items = r;
            return true;
        }

        static void Store()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Count; i++)
            {
                if (i > 0) sb.Append(';');
                var x = items[i];
                sb.Append(x.liq.ToString(CultureInfo.InvariantCulture)).Append(':').Append(x.target.ToString(CultureInfo.InvariantCulture)).Append(':').Append(x.have.ToString(CultureInfo.InvariantCulture)).Append(':').Append(x.claimed ? '1' : '0');
            }
            COSave.wkKey = yuklenen;
            COSave.wkData = sb.ToString();
            COSave.Save();
        }

        // ondeki bolumlerde kac bardak hangi caydan cikiyor (demleme olan bolumlerde demli + su = tavsan kani)
        static int[] Bardaklar(int bas)
        {
            var birim = new int[Liquid.Count];
            for (int n = bas; n < bas + Horizon; n++)
            {
                var d = COLevels.Get(n);
                if (d == null || d.g == null) continue;
                bool mix = COLevels.HasMix(d);
                foreach (var line in d.g)
                    if (!string.IsNullOrEmpty(line))
                        foreach (var p in line.Split(','))
                        {
                            if (!int.TryParse(p, out int c)) continue;
                            c = CORules.Col(c);
                            if (mix && (c == Liquid.Demli || c == Liquid.Su)) c = Liquid.Tavsan;
                            if (c > 0 && c < Liquid.Su) birim[c]++;
                        }
            }
            for (int i = 0; i < birim.Length; i++) birim[i] /= CORules.Cap;
            return birim;
        }

        static void Create(int hafta)
        {
            var say = Bardaklar(Mathf.Max(1, COSave.level));
            var sira = new List<int>();
            for (int c = 1; c < Liquid.Su; c++) if (say[c] >= 4) sira.Add(c);
            sira.Sort((a, b) => say[b] != say[a] ? say[b].CompareTo(say[a]) : a.CompareTo(b));
            // en cok cikan 6 cesitten haftaya gore 3'u: her hafta degissin
            if (sira.Count > 6) sira.RemoveRange(6, sira.Count - 6);
            var rng = new System.Random(hafta * 7919 + 31);
            for (int i = sira.Count - 1; i > 0; i--) { int j = rng.Next(i + 1); (sira[i], sira[j]) = (sira[j], sira[i]); }
            for (int c = 1; c < Liquid.Su && sira.Count < Count; c++) if (!sira.Contains(c)) sira.Add(c);
            items = new Item[Count];
            for (int i = 0; i < Count; i++) items[i] = new Item { liq = sira[i], target = Mathf.Clamp(Mathf.RoundToInt(say[sira[i]] * 0.5f), 4, 30) };
            Array.Sort(items, (a, b) => a.target.CompareTo(b.target));
        }

        // bolum kazanilinca: tamamlanan bardaklarin renkleri. Yeni biten siparis varsa true.
        public static bool OnWin(IEnumerable<int> renkler)
        {
            Ensure();
            bool degisti = false, yeni = false;
            foreach (int c in renkler)
                foreach (var x in items)
                    if (x.liq == c && !x.Done) { x.have++; degisti = true; if (x.Done) yeni = true; }
            if (degisti) Store();
            return yeni;
        }

        public static int Claim(int i)
        {
            var x = Items[i];
            if (!x.Done || x.claimed) return 0;
            x.claimed = true;
            COSave.coins += x.Reward;
            COSave.stOrders++;
            Store();
            COOlay.Gonder("order_claim", "liquid", x.liq, "target", x.target);
            return x.Reward;
        }

        public static bool ClaimBonus()
        {
            if (!AllClaimed || BonusClaimed) return false;
            COSave.coins += BonusCoins; COSave.bHint++; COSave.bStrainer++;
            COSave.wkBonus = WeekKey(DateTime.Now);
            COSave.stWeeks++;
            COSave.Save();
            COOlay.Gonder("order_bonus", "weeks", COSave.stWeeks);
            return true;
        }

        // yalniz test/ekran turu
        public static void DebugFill(int i, int have) { Ensure(); items[i].have = Mathf.Min(have, items[i].target); Store(); }
    }
}
