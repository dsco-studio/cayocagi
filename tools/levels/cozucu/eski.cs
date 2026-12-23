using System.Collections.Generic;
using System.Text;

namespace CayOcagi
{
    // Ipucu icin cozucu: mevcut durumdan cozume giden yolun ilk hamlesini bulur.
    // Derinlik oncelikli arama + ziyaret kumesi; bardak sirasi onemsiz oldugu icin anahtar siralanir.
    // Gizli birimlerin gercek renkleri durumda bilindigi icin cozucu onlari da hesaba katar.
    public static class COSolverEski
    {
        const int NodeLimit = 40000;

        // lids: kapakli bardaklar (0 = yok/acik, aksi halde anahtar renk); null olabilir
        public static bool FirstMove(List<List<int>> state, int[] lids, out int from, out int to)
        {
            from = to = -1;
            var seen = new HashSet<string>();
            int nodes = 0;
            var start = Clone(state);
            if (CORules.IsSolved(start)) return false;
            var l0 = lids != null ? (int[])lids.Clone() : new int[state.Count];
            return Dfs(start, l0, seen, ref nodes, 0, out from, out to);
        }

        public static bool FirstMove(List<List<int>> state, out int from, out int to) => FirstMove(state, null, out from, out to);

        static bool Dfs(List<List<int>> s, int[] lids, HashSet<string> seen, ref int nodes, int depth, out int f0, out int t0)
        {
            f0 = t0 = -1;
            if (++nodes > NodeLimit || depth > 160) return false;
            if (!seen.Add(Key(s, lids))) return false;
            foreach (var (i, j) in OrderedMoves(s, lids))
            {
                var c = Clone(s);
                var cl = (int[])lids.Clone();
                CORules.Pour(c[i], c[j]);
                CORules.OpenLids(c[j], cl);
                CORules.TickTimers(cl);
                if (CORules.IsSolved(c) || Dfs(c, cl, seen, ref nodes, depth + 1, out _, out _))
                {
                    f0 = i; t0 = j;
                    return true;
                }
                if (nodes > NodeLimit) return false;
            }
            return false;
        }

        // hamleleri umut verici siraya koy: tamamlayan > ayni renge > demleme > bos bardaga
        static List<(int, int)> OrderedMoves(List<List<int>> s, int[] lids)
        {
            var list = new List<(int score, int i, int j)>();
            for (int i = 0; i < s.Count; i++)
            {
                var src = s[i];
                if (src.Count == 0 || CORules.IsGlassDone(src) || (i < lids.Length && lids[i] != 0)) continue;
                CORules.TopRun(src, out int sc, out int sn);
                bool uniform = sn == src.Count;
                bool triedEmpty = false;
                for (int j = 0; j < s.Count; j++)
                {
                    if (i == j || !CORules.CanPourAt(s, lids, i, j)) continue;
                    var dst = s[j];
                    int score;
                    if (dst.Count == 0)
                    {
                        if (uniform || triedEmpty) continue;   // bos bardaklar esdeger
                        triedEmpty = true;
                        score = 4;
                    }
                    else
                    {
                        CORules.TopRun(dst, out int dc, out int dn);
                        if (dc == sc) score = (dn == dst.Count && dn + sn >= CORules.Cap) ? 0 : 1;
                        else score = 2;                         // demleme
                    }
                    list.Add((score, i, j));
                }
            }
            list.Sort((a, b) => a.score.CompareTo(b.score));
            var outList = new List<(int, int)>(list.Count);
            foreach (var m in list) outList.Add((m.i, m.j));
            return outList;
        }

        static string Key(List<List<int>> s, int[] lids)
        {
            var parts = new List<string>(s.Count);
            var sb = new StringBuilder();
            for (int gi = 0; gi < s.Count; gi++)
            {
                var g = s[gi];
                sb.Clear();
                if (gi < lids.Length && lids[gi] != 0) { sb.Append('L'); sb.Append(lids[gi]); sb.Append(':'); }
                foreach (var u in g) { sb.Append(u); sb.Append(','); }
                parts.Add(sb.ToString());
            }
            parts.Sort(System.StringComparer.Ordinal);
            return string.Join("|", parts);
        }

        static List<List<int>> Clone(List<List<int>> s)
        {
            var c = new List<List<int>>(s.Count);
            foreach (var g in s) c.Add(new List<int>(g));
            return c;
        }
    }
}
