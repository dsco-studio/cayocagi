using System.Collections.Generic;

namespace CayOcagi
{
    // Ipucu icin cozucu (v2.1): mevcut durumdan kisa bir cozumun ilk hamlesini bulur.
    // Agirlikli en-iyi-once arama; bardaklar tek sayiya paketlenir, bardak sirasi onemsizdir.
    // Gizli birimlerin gercek renkleri bilinir. Uc sonuc: yol var / kesin yok / sinirda bulunamadi.
    // v2.0'daki derinlik oncelikli arama da dogru cevap veriyordu ama yolu uzundu ve "yok" ile "bulamadim"i ayirmiyordu;
    // ipucunun cikmazdan geri sarabilmesi icin (COBoard.IpucuBul) "kesin yok" bilgisi gerekiyor.
    // Dogrulama: 500 bolumun hepsi + 12.344 rastgele ara durum eski cozucuyle karsilastirildi, celiski yok (tools/levels/cozucu).
    public static class COSolver
    {
        public enum Sonuc { Var, Yok, Bilinmiyor }

        public const int DugumSiniri = 260000;

        // lids: kapakli bardaklar (0 = yok/acik, anahtar renk ya da Timer + kalan); null olabilir
        public static bool FirstMove(List<List<int>> state, int[] lids, out int from, out int to) =>
            Coz(state, lids, out from, out to, out _) == Sonuc.Var;

        public static bool FirstMove(List<List<int>> state, out int from, out int to) => FirstMove(state, null, out from, out to);

        // ---- paket: birim basina 6 bit (5 renk + 1 gizli), alttan uste; ust 8 bit kapak ----
        static uint Paketle(List<int> g, int lid)
        {
            uint v = 0;
            for (int i = 0; i < g.Count; i++) v |= (uint)((CORules.Col(g[i]) & 31) | (CORules.IsHidden(g[i]) ? 32 : 0)) << (6 * i);
            return v | ((uint)(lid & 255) << 24);
        }

        static int Boy(uint g) { g &= 0xFFFFFF; return g == 0 ? 0 : g < 64 ? 1 : g < 4096 ? 2 : g < 262144 ? 3 : 4; }
        static int Birim(uint g, int i) => (int)((g >> (6 * i)) & 63);
        static int Kapak(uint g) => (int)(g >> 24);

        static bool Tamam(uint g)
        {
            if (Boy(g) != 4) return false;
            int c = Birim(g, 0) & 31;
            return c != Liquid.Seker && (Birim(g, 1) & 31) == c && (Birim(g, 2) & 31) == c && (Birim(g, 3) & 31) == c;
        }

        static void UstBlok(uint g, int boy, out int renk, out int adet)
        {
            renk = Birim(g, boy - 1); adet = 1;
            for (int i = boy - 2; i >= 0 && Birim(g, i) == renk; i--) adet++;
        }

        static bool Demleme(int a, int b) => (a == Liquid.Demli && b == Liquid.Su) || (a == Liquid.Su && b == Liquid.Demli);

        // CORules.CanPour ile ayni
        static bool Dokulur(uint s, uint d)
        {
            int bs = Boy(s); if (bs == 0) return false;
            int sc = Birim(s, bs - 1); if (sc == Liquid.Seker) return false;
            int bd = Boy(d); if (bd == 0) return true;
            int dc = Birim(d, bd - 1);
            if (dc == Liquid.Seker) return true;
            return bd < 4 && (sc == dc || Demleme(sc, dc));
        }

        // CORules.Pour ile ayni
        static void Dok(ref uint s, ref uint d)
        {
            int bs = Boy(s), bd = Boy(d);
            UstBlok(s, bs, out int sc, out int sn);
            uint ks = s & 0xFF000000, kd = d & 0xFF000000;
            int dc = 0, dn = 0;
            if (bd > 0) UstBlok(d, bd, out dc, out dn);
            bool seker = bd > 0 && dc == Liquid.Seker;
            if (seker) { bd -= dn; d = kd | (d & ((1u << (6 * bd)) - 1)); }
            int a = sn < 4 - bd ? sn : 4 - bd;
            bs -= a;
            s = ks | (s & ((1u << (6 * bs)) - 1));
            if (bs > 0) s &= ~(32u << (6 * (bs - 1)));                     // ustteki gizli birim acilir
            if (!seker && bd > 0 && dc != sc)
            {
                int p = a < dn ? a : dn;                                    // 1 demli + 1 su = 2 tavsan kani
                bd -= dn; d = kd | (d & ((1u << (6 * bd)) - 1));
                for (int k = 0; k < dn - p; k++) d |= (uint)dc << (6 * bd++);
                for (int k = 0; k < 2 * p; k++) d |= (uint)Liquid.Tavsan << (6 * bd++);
                for (int k = 0; k < a - p; k++) d |= (uint)sc << (6 * bd++);
            }
            else for (int k = 0; k < a; k++) d |= (uint)sc << (6 * bd++);
        }

        // kalan is tahmini: renk bloklari - renk sayisi (+ kapali bardaklar)
        static int Tahmin(uint[] b, int o, int n)
        {
            int blok = 0; uint renkler = 0;
            for (int k = 0; k < n; k++)
            {
                uint g = b[o + k]; int boy = Boy(g); if (boy == 0) continue;
                int onceki = -1;
                for (int i = 0; i < boy; i++)
                {
                    int c = Birim(g, i) & 31;
                    if (c == Liquid.Seker) { if (onceki != c) blok++; onceki = c; continue; }
                    renkler |= 1u << c;
                    if (c != onceki) blok++;
                    onceki = c;
                }
                if (Kapak(g) != 0) blok++;
            }
            int rs = 0; while (renkler != 0) { renkler &= renkler - 1; rs++; }
            return blok - rs;
        }

        static ulong Ozet(uint[] b, int o, int n)
        {
            // sirali diziden 64 bit ozet
            ulong h = 1469598103934665603UL;
            for (int k = 0; k < n; k++) { h ^= b[o + k]; h *= 0x9E3779B97F4A7C15UL; h ^= h >> 29; }
            h *= 0xBF58476D1CE4E5B9UL; h ^= h >> 32;
            return h;
        }

        static void Sirala(uint[] b, int o, int n)
        {
            for (int i = 1; i < n; i++)
            {
                uint v = b[o + i]; int j = i - 1;
                while (j >= 0 && b[o + j] > v) { b[o + j + 1] = b[o + j]; j--; }
                b[o + j + 1] = v;
            }
        }

        // sira (3.0 "Sira Bende"): verilirse caylar yalniz bu sirayla tamamlanabilir
        public static Sonuc Coz(List<List<int>> state, int[] lids, out int from, out int to, out int hamle, int sinir = DugumSiniri, int[] sira = null)
        {
            from = to = -1; hamle = 0;
            int n = state.Count;
            if (n == 0 || CORules.IsSolved(state)) return Sonuc.Yok;
            var kok = new uint[n];
            for (int i = 0; i < n; i++) kok[i] = Paketle(state[i], lids != null && i < lids.Length ? lids[i] : 0);

            var havuz = new uint[4096 * n]; int adet = 0;                    // dugum k: havuz[k*n .. k*n+n)
            var ilk = new List<int>(4096);                                   // dugumun ilk hamlesi (i*64+j)
            var der = new List<int>(4096);                                   // derinlik
            var gorulen = new HashSet<ulong>();
            var kova = new List<Stack<int>>();                               // f degerine gore yiginlar
            int enAz = 0;
            var gec = new uint[n]; var say = sira != null ? new int[32] : null;

            // siradaki (henuz hazir olmayan) cay; hepsi hazirsa -1
            int Siradaki(uint[] b, int o)
            {
                System.Array.Clear(say, 0, 32); for (int k = 0; k < n; k++) if (Tamam(b[o + k])) say[Birim(b[o + k], 0) & 31]++;
                foreach (int c in sira) { if (say[c] > 0) say[c]--; else return c; }
                return -1;
            }

            void Koy(int f, int id)
            {
                while (kova.Count <= f) kova.Add(null);
                (kova[f] ??= new Stack<int>()).Push(id);
                if (f < enAz) enAz = f;
            }

            // bir durumun butun hamlelerini ac; cozum bulunursa true
            bool Ac(uint[] b, int o, int g, int ilkHamle, out int f0, out int len)
            {
                f0 = -1; len = 0;
                int istenen = sira != null ? Siradaki(b, o) : -1;
                bool sayac = false;
                for (int k = 0; k < n; k++) if (Kapak(b[o + k]) > CORules.Timer) { sayac = true; break; }
                for (int i = 0; i < n; i++)
                {
                    uint s = b[o + i];
                    int bs = Boy(s);
                    if (bs == 0 || Kapak(s) != 0 || Tamam(s)) continue;
                    if (ilkHamle >= 0 && i > 0 && b[o + i - 1] == s) continue;             // sirali durumda ayni bardak tekrar denenmez
                    UstBlok(s, bs, out _, out int sn);
                    bool tek = sn == bs, bosDenendi = false;
                    for (int j = 0; j < n; j++)
                    {
                        if (i == j) continue;
                        uint d = b[o + j];
                        if (Kapak(d) != 0 || !Dokulur(s, d)) continue;
                        if (Boy(d) == 0)
                        {
                            if (bosDenendi || (tek && !sayac)) continue;                   // bos bardaklar esdeger; tek renkliyi bosa dokmek yalniz sayac beklerken ise yarar
                            bosDenendi = true;
                        }
                        System.Array.Copy(b, o, gec, 0, n);
                        Dok(ref gec[i], ref gec[j]);
                        if (Tamam(gec[j]))
                        {
                            int c = Birim(gec[j], 0) & 31;
                            if (sira != null && c != istenen) continue;                     // sirasi gelmeyen cay bu yolda tamamlanmaz
                            for (int k = 0; k < n; k++) if (Kapak(gec[k]) == c) gec[k] &= 0xFFFFFF;
                        }
                        if (sayac)
                            for (int k = 0; k < n; k++)
                            {
                                int l = Kapak(gec[k]);
                                if (l <= CORules.Timer) continue;
                                l--; gec[k] = (gec[k] & 0xFFFFFF) | (l <= CORules.Timer ? 0u : (uint)l << 24);
                            }
                        int h0 = ilkHamle >= 0 ? ilkHamle : i * 64 + j;
                        bool bitti = true;
                        for (int k = 0; k < n; k++) if ((gec[k] & 0xFFFFFF) != 0 && !Tamam(gec[k])) { bitti = false; break; }
                        if (bitti) { f0 = h0; len = g + 1; return true; }
                        Sirala(gec, 0, n);
                        if (!gorulen.Add(Ozet(gec, 0, n))) continue;
                        if ((adet + 1) * n > havuz.Length) System.Array.Resize(ref havuz, havuz.Length * 2);
                        System.Array.Copy(gec, 0, havuz, adet * n, n);
                        ilk.Add(h0); der.Add(g + 1);
                        Koy(g + 1 + 3 * Tahmin(gec, 0, n), adet);
                        adet++;
                    }
                }
                return false;
            }

            if (Ac(kok, 0, 0, -1, out int ih, out hamle)) { from = ih / 64; to = ih % 64; return Sonuc.Var; }
            var su = new uint[n];
            while (true)
            {
                while (enAz < kova.Count && (kova[enAz] == null || kova[enAz].Count == 0)) enAz++;
                if (enAz >= kova.Count) return Sonuc.Yok;                                  // butun durumlar gezildi
                if (adet > sinir) return Sonuc.Bilinmiyor;
                int id = kova[enAz].Pop();
                System.Array.Copy(havuz, id * n, su, 0, n);
                if (Ac(su, 0, der[id], ilk[id], out ih, out hamle)) { from = ih / 64; to = ih % 64; return Sonuc.Var; }
            }
        }
    }
}
