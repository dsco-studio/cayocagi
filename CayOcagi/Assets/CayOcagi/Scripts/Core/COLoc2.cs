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
            // cay yolculugu
            { "map.journey", new[] { "Çay Yolculuğu", "Tea Journey", "Tee-Reise", "Çay Səyahəti" } },
            { "map.journeySub", new[] { "Rize'den İstanbul'a · {0}/{1} bölüm", "From Rize to Istanbul · {0}/{1} levels", "Von Rize nach Istanbul · {0}/{1} Level", "Rizədən İstanbula · {0}/{1} bölmə" } },
            { "map.range", new[] { "Bölüm {0}–{1}", "Levels {0}–{1}", "Level {0}–{1}", "Bölmə {0}–{1}" } },
            { "map.here", new[] { "Buradasın", "You are here", "Du bist hier", "Buradasan" } },
            { "map.locked", new[] { "Bölüm {0}'e gelince açılır", "Opens at level {0}", "Öffnet bei Level {0}", "{0}-cü bölmədə açılır" } },
            { "stop.title", new[] { "{0}'ya vardın!", "You reached {0}!", "Du hast {0} erreicht!", "{0}-ya çatdın!" } },
            { "btn.great", new[] { "Harika!", "Great!", "Super!", "Əla!" } },
            { "purse", new[] { "Şeker kesesi +{0}", "Sugar purse +{0}", "Zuckerbeutel +{0}", "Qənd kisəsi +{0}" } },
            // guclendiriciler
            { "hud.strainer", new[] { "Süzgeç", "Strainer", "Sieb", "Süzgəc" } },
            { "strainer.none", new[] { "Bu bölümde buğulu katman yok.", "No foggy layers in this level.", "Keine beschlagenen Schichten in diesem Level.", "Bu bölmədə buğulu qat yoxdur." } },
            { "strainer.buy", new[] { "Süzgeç", "Strainer", "Sieb", "Süzgəc" } },
            { "strainer.body", new[] { "Bütün buğulu katmanlar açılır.", "Reveals every foggy layer.", "Deckt alle beschlagenen Schichten auf.", "Bütün buğulu qatlar açılır." } },
            { "undo.none3", new[] { "Geri alma hakkın bitti. 3 geri alma al?", "No undos left. Get 3 more?", "Keine Rückgängig mehr. 3 weitere holen?", "Geri alma haqqın bitdi. 3 dənə al?" } },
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
