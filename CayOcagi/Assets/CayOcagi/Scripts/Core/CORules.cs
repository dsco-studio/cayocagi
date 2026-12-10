using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Sivi turleri. Sayilar bolum dosyasiyla (levels.json) ayni olmali.
    public static class Liquid
    {
        public const int Empty = 0;
        public const int Acik = 1, Tavsan = 2, Demli = 3, Elma = 4, Ihlamur = 5, Adacayi = 6,
                         Kusburnu = 7, Sahlep = 8, Mavi = 9, Bogurtlen = 10, Portakal = 11, Su = 12;
        public const int Seker = 13;         // seker kupu (sivi degil): Bolum 61+
        public const int Count = 14;

        static readonly Color[] colors =
        {
            new Color(0, 0, 0, 0),
            Hex(0xF5C542), // acik cay (v1.2 renk ayrimi)
            Hex(0xC8341C), // tavsan kani
            Hex(0x4A2412), // demli: koyu kahve (v1.2: tavsan kani/kusburnundan ayrissin)
            Hex(0xF58FB0), // elma cayi (acik pembe)
            Hex(0xB5D63A), // ihlamur
            Hex(0x4FA86A), // adacayi
            Hex(0xC21E6E), // kusburnu (gul kurusu-magenta)
            Hex(0xF4E7CF), // sahlep
            Hex(0x2F7BE6), // mavi cicek cayi
            Hex(0x8A3FC4), // bogurtlen (mor)
            Hex(0xF5831F), // portakal kabugu
            Hex(0xBFE6F5), // sicak su
            Hex(0xF8F3E8), // seker kupu
        };

        public static Color ColorOf(int id)
        {
            id = CORules.Col(id);
            return id >= 0 && id < colors.Length ? colors[id] : Color.magenta;
        }

        // ustteki ince parlak cizgi icin biraz acik ton
        public static Color Highlight(int id)
        {
            var c = ColorOf(id);
            return Color.Lerp(c, Color.white, 0.28f);
        }

        public static string NameKey(int id) => "liq." + CORules.Col(id);

        static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
    }

    // Bir dokmenin sonucu (animasyon icin onceki/sonraki haller dahil)
    public class PourResult
    {
        public int from, to;
        public int color;          // dokulen renk
        public int amount;         // dokulen birim
        public int mixPairs;       // demleme cifti sayisi (0 = karisma yok)
        public bool revealed;      // kaynakta gizli birim acildi
        public int melted;         // hedefte eriyen seker kupu sayisi
        public List<int> openedLids; // bu dokmeyle acilan kapakli bardaklar
        public int[] srcBefore, srcAfter, dstBefore, dstAfter;
    }

    // Oyun kurallari. Python uretici (gen/puzzle.py) ile birebir ayni olmali.
    public static class CORules
    {
        public const int Cap = 4;
        public const int Hid = 0x40;     // gizli (buharli) birim isareti
        // v1.2 demlenen bardak: kapak degeri Timer + kalan hamle (kapali kapak gibi kilitli)
        public const int Timer = 100;
        public static bool IsTimer(int lid) => lid > Timer;

        // her dokmeden sonra: sayacli kapaklar 1 azalir, 0'a inen acilir (acilanlarin indeksleri doner)
        public static List<int> TickTimers(int[] lids)
        {
            var opened = new List<int>();
            if (lids == null) return opened;
            for (int k = 0; k < lids.Length; k++)
            {
                if (lids[k] <= Timer) continue;
                lids[k]--;
                if (lids[k] <= Timer) { lids[k] = 0; opened.Add(k); }
            }
            return opened;
        }

        public static bool AnyTimer(int[] lids)
        {
            if (lids == null) return false;
            foreach (var l in lids) if (l > Timer) return true;
            return false;
        }

        public static int Col(int u) => u & ~Hid;
        public static bool IsHidden(int u) => (u & Hid) != 0;
        public static bool IsSugar(int u) => u == Liquid.Seker;
        static bool TopIsSugar(List<int> g) => g.Count > 0 && g[g.Count - 1] == Liquid.Seker;

        static bool IsMixPair(int a, int b) =>
            (a == Liquid.Demli && b == Liquid.Su) || (a == Liquid.Su && b == Liquid.Demli);

        // ustteki ayni renkli ve gorunur blok
        public static void TopRun(List<int> g, out int color, out int count)
        {
            color = Liquid.Empty; count = 0;
            if (g.Count == 0) return;
            color = g[g.Count - 1];
            count = 1;
            for (int i = g.Count - 2; i >= 0; i--)
            {
                if (g[i] == color) count++;
                else break;
            }
        }

        // seker kupu: alinamaz; ustunde seker olan bardaga her cay dokulebilir (seker erir, yer acilir)
        public static bool CanPour(List<int> src, List<int> dst)
        {
            if (src.Count == 0) return false;
            TopRun(src, out int sc, out _);
            if (sc == Liquid.Seker) return false;
            if (TopIsSugar(dst)) return true;
            if (dst.Count >= Cap) return false;
            if (dst.Count == 0) return true;
            TopRun(dst, out int dc, out _);
            return sc == dc || IsMixPair(sc, dc);
        }

        // kapakli bardaklar dahil (lids[i] != 0: kapali, deger = anahtar renk)
        public static bool CanPourAt(List<List<int>> state, int[] lids, int i, int j)
        {
            if (i == j) return false;
            if (lids != null && ((i < lids.Length && lids[i] != 0) || (j < lids.Length && lids[j] != 0))) return false;
            return CanPour(state[i], state[j]);
        }

        // bir bardak tamamlaninca o renkteki kapaklar acilir. Acilan bardak indeksleri doner.
        public static List<int> OpenLids(List<int> doneGlass, int[] lids)
        {
            var opened = new List<int>();
            if (lids == null || !IsGlassDone(doneGlass)) return opened;
            int c = Col(doneGlass[0]);
            for (int k = 0; k < lids.Length; k++)
                if (lids[k] == c) { lids[k] = 0; opened.Add(k); }
            return opened;
        }

        // src ve dst yerinde degisir
        public static PourResult Pour(List<int> src, List<int> dst)
        {
            var r = new PourResult { srcBefore = src.ToArray(), dstBefore = dst.ToArray() };
            TopRun(src, out int sc, out int sn);
            if (TopIsSugar(dst))
            {
                // ustteki seker kupleri erir; cay kalanin ustune eklenir (demleme olmaz)
                TopRun(dst, out _, out int k);
                dst.RemoveRange(dst.Count - k, k);
                int am = Mathf.Min(sn, Cap - dst.Count);
                r.color = sc; r.amount = am; r.melted = k;
                src.RemoveRange(src.Count - am, am);
                if (src.Count > 0 && IsHidden(src[src.Count - 1])) { src[src.Count - 1] = Col(src[src.Count - 1]); r.revealed = true; }
                for (int q = 0; q < am; q++) dst.Add(sc);
                r.srcAfter = src.ToArray();
                r.dstAfter = dst.ToArray();
                return r;
            }
            int space = Cap - dst.Count;
            int a = Mathf.Min(sn, space);
            r.color = sc;
            r.amount = a;
            src.RemoveRange(src.Count - a, a);
            if (src.Count > 0 && IsHidden(src[src.Count - 1]))
            {
                src[src.Count - 1] = Col(src[src.Count - 1]);
                r.revealed = true;
            }

            if (dst.Count == 0)
            {
                for (int k = 0; k < a; k++) dst.Add(sc);
            }
            else
            {
                TopRun(dst, out int dc, out int dn);
                if (dc == sc)
                {
                    for (int k = 0; k < a; k++) dst.Add(sc);
                }
                else
                {
                    // demleme: 1 demli + 1 su = 2 tavsan kani
                    int p = Mathf.Min(a, dn);
                    dst.RemoveRange(dst.Count - dn, dn);
                    for (int k = 0; k < dn - p; k++) dst.Add(dc);
                    for (int k = 0; k < 2 * p; k++) dst.Add(Liquid.Tavsan);
                    for (int k = 0; k < a - p; k++) dst.Add(sc);
                    r.mixPairs = p;
                }
            }
            r.srcAfter = src.ToArray();
            r.dstAfter = dst.ToArray();
            return r;
        }

        public static bool IsGlassDone(List<int> g)
        {
            if (g.Count != Cap) return false;
            int c = Col(g[0]);
            if (c == Liquid.Seker) return false;
            for (int i = 1; i < g.Count; i++) if (Col(g[i]) != c) return false;
            return true;
        }

        public static bool IsSolved(List<List<int>> state)
        {
            foreach (var g in state)
                if (g.Count > 0 && !IsGlassDone(g)) return false;
            return true;
        }

        // anlamli bir hamle kaldi mi (tek renkli bardagi bosa dokmek sayilmaz)
        public static bool HasUsefulMove(List<List<int>> state, int[] lids = null)
        {
            for (int i = 0; i < state.Count; i++)
            {
                var src = state[i];
                if (src.Count == 0) continue;
                TopRun(src, out _, out int sn);
                bool uniform = sn == src.Count;
                for (int j = 0; j < state.Count; j++)
                {
                    if (i == j) continue;
                    var dst = state[j];
                    if (!CanPourAt(state, lids, i, j)) continue;
                    // sayac bekleniyorsa her dokme ise yarar (sayaci ilerletir)
                    if (dst.Count == 0 && uniform && !AnyTimer(lids)) continue;
                    return true;
                }
            }
            return false;
        }
    }
}
