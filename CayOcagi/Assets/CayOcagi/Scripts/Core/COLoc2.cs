using System.Collections.Generic;

namespace CayOcagi
{
    // v2.0 metinleri (elle yazilir; COLoc.cs uretilmis dosya oldugu icin ona dokunulmaz).
    // Dil sirasi COLoc.Langs ile ayni: tr, en, de, az; es/fr/it/pt COLocEk'te. Eksik dil -> Ingilizce.
    public static class COLoc2
    {
        static readonly Dictionary<string, string[]> t = new Dictionary<string, string[]>
        {
            // v3.0 "Sira Bende" ozel bolumleri
            { "sira.t", new[] { "Sıra Bende!", "My Turn!", "Ich bin dran!", "Növbə məndə!" } },
            { "sira.b", new[] { "Müşteriler sırayla ister. Önce 1 numaranın rengini tamamla.", "Customers are served in order. Finish number 1's color first.", "Die Gäste sind der Reihe nach dran. Mach zuerst die Farbe von Nummer 1 fertig.", "Müştərilər növbə ilə istəyir. Əvvəl 1 nömrənin rəngini tamamla." } },
            { "sira.go", new[] { "Başla", "Start", "Los geht's", "Başla" } },
            { "sira.later", new[] { "Daha sonra", "Later", "Später", "Sonra" } },
            { "sira.wrong", new[] { "Sırası değil! Önce {0}.", "Not yet! First {0}.", "Noch nicht! Zuerst {0}.", "Növbəsi deyil! Əvvəl {0}." } },
            { "sira.prize", new[] { "3 yıldıza +1 ipucu", "3 stars: +1 hint", "3 Sterne: +1 Tipp", "3 ulduza +1 ipucu" } },
            { "sira.b2", new[] { "Sırası gelmeden biten çay rafta bekler ve 1 yıldız götürür.", "A tea made too early waits on the shelf and costs 1 star.", "Zu früh fertiger Tee wartet im Regal und kostet 1 Stern.", "Növbəsi çatmadan hazırlanan çay rəfdə gözləyir və 1 ulduz aparır." } },
            { "sira.sub", new[] { "Özel bölümler", "Special levels", "Sonderlevel", "Xüsusi bölmələr" } },
            { "sira.no", new[] { "Özel {0} / {1}", "Special {0} / {1}", "Spezial {0} / {1}", "Xüsusi {0} / {1}" } },
            { "sira.new", new[] { "{0} yeni", "{0} new", "{0} neu", "{0} yeni" } },
            { "sira.now", new[] { "Şimdi", "Now", "Jetzt", "İndi" } },
            { "sira.next", new[] { "Sıradaki özel bölüm", "Next special level", "Nächstes Sonderlevel", "Növbəti xüsusi bölmə" } },
            { "sira.done", new[] { "Sıra tamam!", "All served!", "Alle bedient!", "Növbə tamam!" } },
            { "sira.at", new[] { "Yenisi: Bölüm {0}", "Next: Level {0}", "Nächstes: Level {0}", "Yenisi: bölmə {0}" } },
            // 3.0: Android geri tusu ana sayfada bir kez daha sorar (kapali test geri bildirimi)
            { "back.again", new[] { "Çıkmak için bir kez daha bas", "Press back again to exit", "Zum Beenden nochmal Zurück", "Çıxmaq üçün bir də bas" } },
            // ipucu (v2.1): cikmazda son cozulebilir ana geri sarar
            { "hint.rewind", new[] { "Buradan çıkış yoktu, biraz geri sardık. Şimdi bunu dök!", "That was a dead end, so we rewound a bit. Pour this one!", "Sackgasse! Wir haben zurückgespult. Gieß jetzt das hier!", "Buradan çıxış yox idi, bir az geri qaytardıq. İndi bunu tök!" } },
            { "hint.kept", new[] { "İpucu hakkın saklandı, dilediğin an kullan.", "Your hint is saved, use it any time.", "Dein Tipp ist gespeichert, nutze ihn jederzeit.", "İpucu haqqın saxlanıldı, istədiyin an istifadə et." } },
            // Haftanin Siparisi (v2.1)
            { "col.set", new[] { "Takım: {0} / {1} parça", "Set: {0} of {1} pieces", "Set: {0} von {1} Teilen", "Dəst: {0} / {1} parça" } },
            { "col.setDone", new[] { "Takım tamam!", "Set complete!", "Set komplett!", "Dəst tamamdır!" } },
            { "ach.sets.t", new[] { "Usta Koleksiyoncu", "Master Collector", "Meistersammler", "Usta Kolleksiyaçı" } },
            { "ach.sets.d", new[] { "Dört takımın da ödülünü al", "Take the reward of all four sets", "Hol dir die Belohnung aller vier Sets", "Dörd dəstin hamısının mükafatını al" } },
            { "ord.title", new[] { "Haftanın Siparişi", "Order of the Week", "Bestellung der Woche", "Həftənin Sifarişi" } },
            { "ord.body", new[] { "Kazandığın bölümlerde dolan her bardak siparişe sayılır.", "Every glass you fill in a level you win counts.", "Jedes volle Glas in gewonnenen Leveln zählt.", "Qazandığın bölmələrdə dolan hər stəkan sifarişə sayılır." } },
            { "ord.left", new[] { "Yeni siparişe {0} gün", "New order in {0} days", "Neue Bestellung in {0} Tagen", "Yeni sifarişə {0} gün" } },
            { "ord.last", new[] { "Son gün! Yarın yeni sipariş gelir", "Last day! A new order comes tomorrow", "Letzter Tag! Morgen kommt eine neue", "Son gün! Sabah yeni sifariş gəlir" } },
            { "ord.bonus", new[] { "Üçü de bitince büyük ödül", "Finish all three for the big reward", "Alle drei schaffen: große Belohnung", "Üçü də bitəndə böyük mükafat" } },
            { "ord.bonusTake", new[] { "Büyük ödülü al!", "Take the big reward!", "Große Belohnung holen!", "Böyük mükafatı al!" } },
            { "ord.bonusDone", new[] { "Haftanın ödülünü aldın", "Reward of the week taken", "Wochenbelohnung abgeholt", "Həftənin mükafatını aldın" } },
            { "ord.take", new[] { "Ödül hazır!", "Reward ready!", "Belohnung da!", "Mükafat hazır!" } },
            { "ord.ready", new[] { "Bir sipariş tamam! Ana sayfadan ödülünü al.", "An order is done! Take your reward on the home screen.", "Eine Bestellung ist fertig! Hol die Belohnung auf der Startseite.", "Bir sifariş hazırdır! Mükafatını ana səhifədən al." } },
            { "ach.ord1.t", new[] { "İlk Sipariş", "First Order", "Erste Bestellung", "İlk Sifariş" } },
            { "ach.ord1.d", new[] { "Bir haftalık sipariş tamamla", "Complete a weekly order", "Schließe eine Wochenbestellung ab", "Bir həftəlik sifariş tamamla" } },
            { "ach.week4.t", new[] { "Gedikli Çaycı", "House Favorite", "Stammkunde", "Sevimli Çayçı" } },
            { "ach.week4.d", new[] { "4 haftanın büyük ödülünü al", "Take the big reward in 4 weeks", "Hol 4-mal die große Wochenbelohnung", "4 həftənin böyük mükafatını al" } },
            // bildirimler (v2.1)
            { "push.t2", new[] { "Çaycı Usta seni bekliyor ☕", "The Master Brewer is waiting ☕", "Der Teemeister wartet ☕", "Çayçı Usta səni gözləyir ☕" } },
            { "push.t3", new[] { "Çayın soğumasın ☕", "Don't let your tea go cold ☕", "Lass den Tee nicht kalt werden ☕", "Çayın soyumasın ☕" } },
            { "push.b3", new[] { "Bölüm {0} bıraktığın yerde duruyor.", "Level {0} is right where you left it.", "Level {0} wartet, wo du aufgehört hast.", "Bölmə {0} qoyduğun yerdə durur." } },
            { "push.order", new[] { "Haftanın siparişine {0} bardak {1} kaldı.", "{0} more glasses of {1} for the order of the week.", "Noch {0} Gläser {1} für die Bestellung der Woche.", "Həftənin sifarişinə {0} stəkan {1} qaldı." } },
            { "push.stop", new[] { "{0} durağına {1} bölüm kaldı.", "{1} levels to go until {0}.", "Noch {1} Level bis {0}.", "{0} dayanacağına {1} bölmə qaldı." } },
            // hamle siniri
            // 1.x metinlerinin 2.0 karsiliklari (500 bolum)
            { "map.master", new[] { "500'den sonra Usta modu: bilinen bölümler yeni renklerle", "After 500, Master mode: known levels in new colors", "Nach Level 500: Meistermodus mit bekannten Leveln in neuen Farben", "500-dən sonra Usta rejimi: tanış bölmələr yeni rənglərlə" } },
            { "ach.l150.d", new[] { "150 bölüm bitir", "Finish 150 levels", "Schließe 150 Level ab", "150 bölmə bitir" } },
            { "mile.t500", new[] { "Çay Ustası oldun!", "You're a Tea Master!", "Du bist Teemeister!", "Çay ustası oldun!" } },
            { "mile.b500", new[] { "Rize'den İstanbul'a bütün yolu tamamladın. Usta modu açıldı: bildiğin bulmacalar yeni renklerle seni bekliyor.", "You made the whole journey from Rize to Istanbul. Master mode is open: familiar puzzles in new colors.", "Du hast die ganze Reise von Rize nach Istanbul geschafft. Der Meistermodus ist offen: bekannte Rätsel in neuen Farben.", "Rizədən İstanbula bütün yolu tamamladın. Usta rejimi açıldı: tanış tapmacalar yeni rənglərlə səni gözləyir." } },
            { "hud.moves", new[] { "hamle", "moves", "Züge", "gediş" } },
            { "oom.title", new[] { "Hamlen bitti!", "Out of moves!", "Keine Züge mehr!", "Gedişlərin bitdi!" } },
            { "oom.body", new[] { "Çaylar neredeyse hazır. +5 hamleyle kaldığın yerden devam et.", "The tea is almost ready. Get +5 moves and keep going.", "Der Tee ist fast fertig. Hol dir +5 Züge und mach weiter.", "Çaylar az qala hazırdır. +5 gedişlə qaldığın yerdən davam et." } },
            { "oom.ad", new[] { "İzle: +5 hamle", "Watch: +5 moves", "Ansehen: +5 Züge", "İzlə: +5 gediş" } },
            { "oom.buy", new[] { "+5 hamle", "+5 moves", "+5 Züge", "+5 gediş" } },
            { "oom.shop", new[] { "Çarşı'dan şeker al", "Get sugar in the Bazaar", "Zucker im Basar holen", "Bazardan qənd al" } },
            { "oom.short", new[] { "{0} şeker eksik", "You need {0} more sugar", "Dir fehlen {0} Zucker", "{0} qənd çatmır" } },
            { "oom.adLimit", new[] { "Bu denemede reklam hakkın bitti.", "No more ad boosts for this try.", "Keine Werbe-Boosts mehr für diesen Versuch.", "Bu cəhddə reklam haqqın bitdi." } },
            { "oom.retry", new[] { "Tekrar dene", "Try again", "Nochmal", "Yenidən sına" } },
            { "oom.home", new[] { "Ana sayfa", "Home", "Startseite", "Ana səhifə" } },
            { "win.moves", new[] { "Kalan hamle bonusu  +{0}", "Moves left bonus  +{0}", "Bonus für übrige Züge  +{0}", "Qalan gediş bonusu  +{0}" } },
            { "ad.fail", new[] { "Reklam şu an hazır değil, birazdan tekrar dene.", "No ad available right now, try again soon.", "Gerade keine Werbung verfügbar, versuch es gleich nochmal.", "Reklam hazırda yoxdur, bir azdan yenidən sına." } },
            // cay yolculugu
            { "map.journey", new[] { "Çay Yolculuğu", "Tea Journey", "Tee-Reise", "Çay Səyahəti" } },
            { "map.journeySub", new[] { "Rize'den İstanbul'a · {0}/{1} bölüm", "From Rize to Istanbul · {0}/{1} levels", "Von Rize nach Istanbul · {0}/{1} Level", "Rizədən İstanbula · {0}/{1} bölmə" } },
            { "map.range", new[] { "Bölüm {0}–{1}", "Levels {0}–{1}", "Level {0}–{1}", "Bölmə {0}–{1}" } },
            { "map.here", new[] { "Buradasın", "You are here", "Du bist hier", "Buradasan" } },
            { "map.locked", new[] { "Bölüm {0}'e gelince açılır", "Opens at level {0}", "Öffnet bei Level {0}", "{0}-ci bölmədə açılır" } },
            { "stop.title", new[] { "{0} vardın!", "You reached {0}!", "Du hast {0} erreicht!", "{0} çatdın!" } },
            { "btn.great", new[] { "Harika!", "Great!", "Super!", "Əla!" } },
            { "purse", new[] { "Şeker kesesi +{0}", "Sugar purse +{0}", "Zuckerbeutel +{0}", "Qənd kisəsi +{0}" } },
            // guclendiriciler
            { "hud.strainer", new[] { "Süzgeç", "Strainer", "Sieb", "Süzgəc" } },
            { "strainer.none", new[] { "Bu bölümde buğulu katman yok.", "No foggy layers in this level.", "Keine beschlagenen Schichten in diesem Level.", "Bu bölmədə buğulu qat yoxdur." } },
            { "strainer.buy", new[] { "Süzgeç", "Strainer", "Sieb", "Süzgəc" } },
            { "strainer.body", new[] { "Bütün buğulu katmanlar açılır.", "Reveals every foggy layer.", "Deckt alle beschlagenen Schichten auf.", "Bütün buğulu qatlar açılır." } },
            { "undo.buy3", new[] { "+3 geri alma", "+3 undos", "+3 Rückgängig", "+3 geri alma" } },
            { "undo.none3", new[] { "Geri alma hakkın bitti. 3 geri alma al?", "No undos left. Get 3 more?", "Keine Rückgängig mehr. 3 weitere holen?", "Geri alma haqqın bitdi. 3 dənə al?" } },
            // carsi
            { "b.startglass.s", new[] { "Başlangıç bardağı", "Starter glass", "Startglas", "Başlanğıc stəkanı" } },
            { "tip.moves.t", new[] { "Hamlelerin sayılı!", "Your moves are limited!", "Deine Züge sind begrenzt!", "Gedişlərin sayılıdır!" } },
            { "tip.moves.b", new[] { "Her bölümde belli sayıda hamlen var. Az hamleyle bitir, kalan her hamle için +{0} şeker kazan!", "Each level has a set number of moves. Finish with moves to spare and earn +{0} sugar for each one left!", "Jedes Level hat eine feste Zahl an Zügen. Bleiben Züge übrig, gibt es +{0} Zucker pro Zug!", "Hər bölmədə müəyyən sayda gedişin var. Az gedişlə bitir, qalan hər gediş üçün +{0} şəkər qazan!" } },
            { "tip.ok", new[] { "Anladım", "Got it", "Verstanden", "Başa düşdüm" } },
            { "shop.title", new[] { "Çarşı", "Bazaar", "Basar", "Bazar" } },
            { "shop.master", new[] { "Usta Paketi", "Master Bundle", "Meister-Paket", "Usta Paketi" } },
            { "shop.masterB", new[] { "Reklamlar kalkar + {0} şeker + her güçlendiriciden {1} tane", "No ads + {0} sugar + {1} of every booster", "Keine Werbung + {0} Zucker + je {1} Booster", "Reklamsız + {0} qənd + hər gücləndiricidən {1} ədəd" } },
            { "shop.sugar", new[] { "{0} şeker", "{0} sugar", "{0} Zucker", "{0} qənd" } },
            { "shop.boosters", new[] { "Güçlendiriciler (3'lü)", "Boosters (pack of 3)", "Booster (3er-Pack)", "Gücləndiricilər (3-lü)" } },
            { "shop.got", new[] { "Eklendi!", "Added!", "Hinzugefügt!", "Əlavə olundu!" } },
            { "b.undo", new[] { "Geri Al", "Undo", "Rückgängig", "Geri al" } },
            { "b.strainer", new[] { "Süzgeç", "Strainer", "Sieb", "Süzgəc" } },
            { "b.glass", new[] { "+1 Bardak", "+1 Glass", "+1 Glas", "+1 Stəkan" } },
            { "b.hint", new[] { "İpucu", "Hint", "Tipp", "İpucu" } },
            { "b.moves3", new[] { "+3 Hamle", "+3 Moves", "+3 Züge", "+3 Gediş" } },
            { "b.undo.d", new[] { "Son dökmeyi geri alır.", "Takes back your last pour.", "Nimmt den letzten Guss zurück.", "Son tökməni geri alır." } },
            { "b.strainer.d", new[] { "Bütün buğulu katmanları açar.", "Reveals all steamy layers.", "Deckt alle beschlagenen Schichten auf.", "Bütün buğulu qatları açır." } },
            { "b.glass.d", new[] { "Bölümün ortasında, takıldığında +1 boş bardak ekler.", "Adds +1 empty glass mid-level, when you're stuck.", "Fügt mitten im Level +1 leeres Glas hinzu.", "Bölmənin ortasında +1 boş stəkan əlavə edir." } },
            { "b.hint.d", new[] { "Doğru hamleyi gösterir.", "Shows a good move.", "Zeigt einen guten Zug.", "Düzgün gedişi göstərir." } },
            { "b.moves3.d", new[] { "Bölüme +3 hamleyle başla.", "Start the level with +3 moves.", "Starte das Level mit +3 Zügen.", "Bölməyə +3 gedişlə başla." } },
            { "b.startglass.s.d", new[] { "Bölüme baştan +1 boş bardakla başla (ilk hamleden önce).", "Start the level with +1 empty glass (before your first move).", "Starte das Level mit +1 leerem Glas (vor dem ersten Zug).", "Bölməyə əvvəldən +1 boş stəkanla başla (ilk gedişdən əvvəl)." } },
            { "b.startglass", new[] { "Bölüme +1 boş bardakla başla", "Start the level with +1 empty glass", "Starte das Level mit +1 leerem Glas", "Bölməyə +1 boş stəkanla başla" } },
            // hediye takvimi
            { "gift.title", new[] { "Günlük Hediye", "Daily Gift", "Tagesgeschenk", "Gündəlik Hədiyyə" } },
            { "gift.body", new[] { "Her gün uğra, 30. günde büyük hediye seni bekliyor!", "Drop by every day, a big gift waits on day 30!", "Schau jeden Tag vorbei, an Tag 30 wartet ein großes Geschenk!", "Hər gün gəl, 30-cu gündə böyük hədiyyə səni gözləyir!" } },
            { "gift.claim", new[] { "Al: {0} şeker", "Claim: {0} sugar", "Abholen: {0} Zucker", "Al: {0} qənd" } },
            { "gift.double", new[] { "İzle: {0} şeker", "Watch: {0} sugar", "Ansehen: {0} Zucker", "İzlə: {0} qənd" } },
            { "gift.got", new[] { "+{0} şeker!", "+{0} sugar!", "+{0} Zucker!", "+{0} qənd!" } },
            { "gift.sugar", new[] { "{0} şeker", "{0} sugar", "{0} Zucker", "{0} qənd" } },
            { "gift.take", new[] { "Al: {0}", "Claim: {0}", "Abholen: {0}", "Al: {0}" } },
            { "gift.double2", new[] { "İzle: {0}", "Watch: {0}", "Ansehen: {0}", "İzlə: {0}" } },
            { "gift.chest", new[] { "+ her güçlendiriciden 1", "+ 1 of each booster", "+ je 1 Booster", "+ hər gücləndiricidən 1" } },
            { "gift.tomorrow", new[] { "Yarın yeni hediye seni bekliyor.", "A new gift is waiting tomorrow.", "Morgen wartet ein neues Geschenk.", "Sabah yeni hədiyyə səni gözləyir." } },
            { "home.shop", new[] { "Çarşı", "Bazaar", "Basar", "Bazar" } },
            { "home.stop", new[] { "{0}. DURAK / {1}", "STOP {0} OF {1}", "STATION {0} VON {1}", "{0}. DAYANACAQ / {1}" } },
            { "home.gift", new[] { "Hediye", "Gift", "Geschenk", "Hədiyyə" } },
            { "home.book", new[] { "Defter", "Notebook", "Teeheft", "Dəftər" } },
            { "hud.vhard", new[] { "ÇOK ZOR", "SUPER HARD", "SEHR SCHWER", "ÇOX ÇƏTİN" } },
            { "win.vhard", new[] { "Çok zor bölüm bitti!", "Super hard level done!", "Sehr schweres Level geschafft!", "Çox çətin bölmə bitdi!" } },
        };

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return COLoc.T(key);
            int i = COLoc.Idx;
            if (i >= 4 && COLocEk.T.TryGetValue(key, out var e)) return e[i - 4];
            return i < v.Length && !string.IsNullOrEmpty(v[i]) ? v[i] : v[1];
        }

        public static string F(string key, params object[] args) => string.Format(T(key), args);
    }
}
