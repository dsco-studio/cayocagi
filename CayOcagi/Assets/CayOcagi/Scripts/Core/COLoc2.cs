using System.Collections.Generic;

namespace CayOcagi
{
    // v2.0 metinleri (elle yazilir; COLoc.cs uretilmis dosya oldugu icin ona dokunulmaz).
    // Dil sirasi COLoc.Langs ile ayni: tr, en, de, az. Eksik dil -> Ingilizce.
    public static class COLoc2
    {
        static readonly Dictionary<string, string[]> t = new Dictionary<string, string[]>
        {
            // hamle siniri
            { "hud.moves", new[] { "hamle", "moves", "Züge", "gediş" } },
            { "oom.title", new[] { "Hamlen bitti!", "Out of moves!", "Keine Züge mehr!", "Gedişlərin bitdi!" } },
            { "oom.body", new[] { "Çaylar neredeyse hazır. +5 hamleyle kaldığın yerden devam et.", "The tea is almost ready. Get +5 moves and keep going.", "Der Tee ist fast fertig. Hol dir +5 Züge und mach weiter.", "Çaylar az qala hazırdır. +5 gedişlə qaldığın yerdən davam et." } },
            { "oom.ad", new[] { "İzle: +5 hamle", "Watch: +5 moves", "Ansehen: +5 Züge", "İzlə: +5 gediş" } },
            { "oom.buy", new[] { "+5 hamle", "+5 moves", "+5 Züge", "+5 gediş" } },
            { "oom.retry", new[] { "Tekrar dene", "Try again", "Nochmal", "Yenidən sına" } },
            { "oom.home", new[] { "Ana sayfa", "Home", "Startseite", "Ana səhifə" } },
            { "win.moves", new[] { "Kalan hamle bonusu  +{0}", "Moves left bonus  +{0}", "Bonus für übrige Züge  +{0}", "Qalan gediş bonusu  +{0}" } },
            { "ad.fail", new[] { "Reklam şu an hazır değil, birazdan tekrar dene.", "No ad available right now, try again soon.", "Gerade keine Werbung verfügbar, versuch es gleich nochmal.", "Reklam hazırda yoxdur, bir azdan yenidən sına." } },
            { "hud.vhard", new[] { "ÇOK ZOR", "SUPER HARD", "SEHR SCHWER", "ÇOX ÇƏTİN" } },
            { "win.vhard", new[] { "Çok zor bölüm bitti!", "Super hard level done!", "Sehr schweres Level geschafft!", "Çox çətin bölmə bitdi!" } },
        };

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return COLoc.T(key);
            int i = COLoc.Idx;
            return i < v.Length && !string.IsNullOrEmpty(v[i]) ? v[i] : v[1];
        }

        public static string F(string key, params object[] args) => string.Format(T(key), args);
    }
}
