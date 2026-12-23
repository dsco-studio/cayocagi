using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Metinler: Turkce, Ingilizce, Almanca, Azerice (v1.2). Ispanyolca, Fransizca, Italyanca, Portekizce: COLocEk (v2.1).
    // URETILMIS DOSYA: tools/loc/gen_coloc.py ile yazildi. Yeni metni loc_de_az.py'ye 4 dilli ekleyip betigi calistir.
    public static class COLoc
    {
        public static readonly string[] Langs = { "tr", "en", "de", "az", "es", "fr", "it", "pt" };
        // dil seciminde gorunen adlar (dilin kendi yaziminda)
        public static readonly string[] LangNames = { "Türkçe", "English", "Deutsch", "Azərbaycanca", "Español", "Français", "Italiano", "Português" };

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
                case SystemLanguage.Spanish: return "es";
                case SystemLanguage.French: return "fr";
                case SystemLanguage.Italian: return "it";
                case SystemLanguage.Portuguese: return "pt";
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
            { "app.title", new[] { "Çay Ocağı", "Çay Ocağı", "Çay Ocağı", "Çay Ocağı" } },
            { "app.sub", new[] { "Bardak Sıralama", "Tea Sort Puzzle", "Tee-Sortierpuzzle", "Stəkan Çeşidləmə" } },
            { "home.play", new[] { "Oyna", "Play", "Spielen", "Oyna" } },
            { "level", new[] { "Bölüm {0}", "Level {0}", "Level {0}", "Bölmə {0}" } },
            { "master", new[] { "Usta {0}", "Master {0}", "Meister {0}", "Usta {0}" } },
            { "hud.hard", new[] { "ZOR", "HARD", "SCHWER", "ÇƏTİN" } },
            { "hud.undo", new[] { "Geri al", "Undo", "Zurück", "Geri al" } },
            { "hud.restart", new[] { "Baştan", "Restart", "Neustart", "Yenidən" } },
            { "hud.hint", new[] { "İpucu", "Hint", "Tipp", "İpucu" } },
            { "hint.none", new[] { "Buradan çıkış yok, geri almayı dene", "No way forward from here, try undo", "Hier geht es nicht weiter, versuch Rückgängig", "Buradan çıxış yoxdur, geri almağı yoxla" } },
            { "set.cb", new[] { "Renk körü modu", "Colorblind mode", "Farbenblind-Modus", "Rəng korluğu rejimi" } },
            { "hud.glass", new[] { "+1 Bardak", "+1 Glass", "+1 Glas", "+1 Stəkan" } },
            { "win.title", new[] { "Afiyet olsun!", "Enjoy your tea!", "Wohl bekomm's!", "Nuş olsun!" } },
            { "win.hard", new[] { "Usta işi!", "Masterful!", "Meisterhaft!", "Ustalıqla!" } },
            { "win.next", new[] { "Sonraki bölüm", "Next level", "Nächstes Level", "Növbəti bölmə" } },
            { "win.reward", new[] { "Kazanılan şeker", "Sugar earned", "Zucker verdient", "Qazanılan şəkər" } },
            { "win.bonus", new[] { "Yardımsız bitirdin  +{0}", "No-help bonus  +{0}", "Ohne Hilfe geschafft  +{0}", "Köməksiz bitirdin  +{0}" } },
            { "win.streak", new[] { "Üst üste {0} temiz bölüm", "{0} clean levels in a row", "{0} saubere Level in Folge", "Ardıcıl {0} təmiz bölmə" } },
            { "daily.title", new[] { "Günün Çayı", "Daily Tea", "Tee des Tages", "Günün Çayı" } },
            { "daily.btn", new[] { "Günlük Çay", "Daily Tea", "Tagestee", "Gündəlik Çay" } },
            { "daily.ready", new[] { "Hazır", "Ready", "Bereit", "Hazır" } },
            { "daily.done", new[] { "Tamamlandı", "Done", "Fertig", "Tamamlandı" } },
            { "daily.desc", new[] { "Her gün yeni bir bulmaca. Her gün demle, serini büyüt!", "A fresh puzzle every day. Brew daily to grow your streak!", "Jeden Tag ein neues Rätsel. Brüh täglich auf und lass deine Serie wachsen!", "Hər gün yeni bir tapmaca. Hər gün dəmlə, seriyanı böyüt!" } },
            { "daily.play", new[] { "Demle", "Brew", "Aufbrühen", "Dəmlə" } },
            { "daily.next", new[] { "Yeni çay  {0}", "Next tea in {0}", "Neuer Tee in {0}", "Yeni çay  {0}" } },
            { "daily.win", new[] { "Günün çayı demlendi!", "Today's tea is brewed!", "Der Tee des Tages ist fertig!", "Günün çayı dəmləndi!" } },
            { "daily.streak", new[] { "{0} günlük seri", "{0}-day streak", "{0}-Tage-Serie", "{0} günlük seriya" } },
            { "daily.streak0", new[] { "Seri başlat: bugün demle", "Start a streak: brew today", "Starte eine Serie: heute aufbrühen", "Seriyaya başla: bu gün dəmlə" } },
            { "daily.best", new[] { "En iyi: {0}", "Best: {0}", "Rekord: {0}", "Ən yaxşı: {0}" } },
            { "daily.bonus", new[] { "Seri bonusu  +{0}", "Streak bonus  +{0}", "Serienbonus  +{0}", "Seriya bonusu  +{0}" } },
            { "daily.reward", new[] { "Ödül", "Reward", "Belohnung", "Mükafat" } },
            { "win.continue", new[] { "Devam", "Continue", "Weiter", "Davam" } },
            { "col.btn", new[] { "Koleksiyon", "Collection", "Sammlung", "Kolleksiya" } },
            { "col.title", new[] { "Çay Ocağım", "My Tea House", "Mein Teehaus", "Çay Ocağım" } },
            { "col.sub", new[] { "Bardağını, tabağını ve masanı seç", "Pick your glass, saucer and table", "Wähle Glas, Untertasse und Tisch", "Stəkanını, nəlbəkini və masanı seç" } },
            { "col.tab0", new[] { "Bardak", "Glasses", "Gläser", "Stəkan" } },
            { "col.tab1", new[] { "Tabak", "Saucers", "Untertassen", "Nəlbəki" } },
            { "col.tab2", new[] { "Masa", "Tables", "Tische", "Masa" } },
            { "col.selected", new[] { "Seçili", "In use", "Aktiv", "Seçilib" } },
            { "col.select", new[] { "Seç", "Use", "Wählen", "Seç" } },
            { "col.lock", new[] { "Bölüm {0}", "Level {0}", "Level {0}", "Bölmə {0}" } },
            { "col.lockStars", new[] { "{0} yıldız", "{0} stars", "{0} Sterne", "{0} ulduz" } },
            { "col.buyQ", new[] { "Koleksiyonuna ekle", "Add to your collection", "Zur Sammlung hinzufügen", "Kolleksiyana əlavə et" } },
            { "col.unlocked", new[] { "Koleksiyonda yeni: {0}", "New in collection: {0}", "Neu in der Sammlung: {0}", "Kolleksiyada yeni: {0}" } },
            { "col.g_classic", new[] { "Klasik ince belli", "Classic tulip", "Klassisch tailliert", "Klassik armudu" } },
            { "col.g_gold", new[] { "Altın yaldızlı", "Gold rimmed", "Mit Goldrand", "Qızıl haşiyəli" } },
            { "col.g_etched", new[] { "Kakmalı kesme", "Cut crystal", "Geschliffenes Kristall", "Kəsmə büllur" } },
            { "col.g_frost", new[] { "Buzlu cam", "Frosted glass", "Milchglas", "Buzlu şüşə" } },
            { "col.s_red", new[] { "Kırmızı kenarlı", "Red rim", "Roter Rand", "Qırmızı haşiyəli" } },
            { "col.s_navy", new[] { "Lacivert altın", "Navy & gold", "Marineblau & Gold", "Tünd göy və qızıl" } },
            { "col.s_iznik", new[] { "İznik çini", "Iznik tile", "Iznik-Kachel", "İznik kaşısı" } },
            { "col.s_silver", new[] { "Gümüş", "Silver", "Silber", "Gümüş" } },
            { "col.t_oak", new[] { "Bal rengi meşe", "Honey oak", "Honigeiche", "Bal rəngli palıd" } },
            { "col.t_walnut", new[] { "Ceviz", "Walnut", "Nussbaum", "Qoz" } },
            { "col.t_mosaic", new[] { "Mozaik taş", "Stone mosaic", "Steinmosaik", "Daş mozaika" } },
            { "col.t_kilim", new[] { "Kilim örtü", "Kilim cloth", "Kelim-Decke", "Kilim örtük" } },
            { "col.t_spring", new[] { "Bahar örtüsü", "Spring cloth", "Frühlingsdecke", "Yaz örtüyü" } },
            { "col.t_winter", new[] { "Kış ekosesi", "Winter plaid", "Winterkaro", "Qış damalı" } },
            { "col.tab3", new[] { "Süs", "Decor", "Deko", "Bəzək" } },
            { "col.d_none", new[] { "Süssüz", "No decor", "Ohne Deko", "Bəzəksiz" } },
            { "col.d_sugarbowl", new[] { "Şekerlik", "Sugar bowl", "Zuckerdose", "Qəndqabı" } },
            { "col.d_teapot", new[] { "Çaydanlık", "Double teapot", "Doppelkanne", "Qoşa çaydan" } },
            { "col.d_samovar", new[] { "Semaver", "Samovar", "Samowar", "Samovar" } },
            { "col.d_simit", new[] { "Simit tepsisi", "Simit tray", "Simit-Tablett", "Simit məcməyisi" } },
            { "col.d_vase", new[] { "Laleli vazo", "Tulip vase", "Tulpenvase", "Laləli vaza" } },
            { "col.d_lamp", new[] { "Gaz lambası", "Oil lamp", "Öllampe", "Neft lampası" } },
            { "col.d_radio", new[] { "Eski radyo", "Old radio", "Altes Radio", "Köhnə radio" } },
            { "col.t_yayla", new[] { "Yayla sabahı", "Highland morning", "Hochlandmorgen", "Yaylaq səhəri" } },
            { "col.t_bogaz", new[] { "Boğaz akşamı", "Bosphorus evening", "Abend am Bosporus", "Boğaz axşamı" } },
            { "combo.1", new[] { "Güzel!", "Nice!", "Schön!", "Gözəl!" } },
            { "combo.2", new[] { "Harika!", "Great!", "Super!", "Əla!" } },
            { "combo.3", new[] { "Ustalık!", "Masterful!", "Meisterhaft!", "Ustalıq!" } },
            { "set.remind", new[] { "Günlük hatırlatma", "Daily reminder", "Tägliche Erinnerung", "Gündəlik xatırlatma" } },
            { "set.howto", new[] { "Nasıl oynanır", "How to play", "Spielanleitung", "Necə oynanılır" } },
            { "howto.title", new[] { "NASIL OYNANIR", "HOW TO PLAY", "SO WIRD GESPIELT", "NECƏ OYNANILIR" } },
            { "intro.basic.t", new[] { "Çayları sırala", "Sort the teas", "Sortiere die Tees", "Çayları çeşidlə" } },
            { "intro.basic.b", new[] { "Bir bardağa dokun, sonra dökeceğin bardağa dokun. Yalnızca aynı çayın üstüne ya da boş bardağa dökebilirsin. Her bardakta tek çeşit kalsın!", "Tap a glass, then tap where to pour. You can pour only onto the same tea or into an empty glass. Make every glass a single tea!", "Tippe auf ein Glas und dann auf das Ziel. Du kannst nur auf denselben Tee oder in ein leeres Glas gießen. In jedes Glas nur eine Sorte!", "Bir stəkana toxun, sonra tökəcəyin stəkana toxun. Yalnız eyni çayın üstünə və ya boş stəkana tökə bilərsən. Hər stəkanda bir növ qalsın!" } },
            { "push.title", new[] { "Günün çayı demlendi ☕", "Today's tea is brewed ☕", "Der Tee des Tages ist fertig ☕", "Günün çayı dəmləndi ☕" } },
            { "push.body", new[] { "Yeni günlük bulmaca seni bekliyor.", "A fresh daily puzzle is waiting.", "Ein neues Tagesrätsel wartet auf dich.", "Yeni gündəlik tapmaca səni gözləyir." } },
            { "push.bodyStreak", new[] { "{0} günlük serini bozma, bugünün çayını demle!", "Keep your {0}-day streak: brew today's tea!", "Halte deine {0}-Tage-Serie: brüh den heutigen Tee auf!", "{0} günlük seriyanı qoru, bu günün çayını dəmlə!" } },
            { "push.askT", new[] { "Hatırlatayım mı?", "Want a reminder?", "Soll ich dich erinnern?", "Xatırladım?" } },
            { "push.askB", new[] { "Her akşam 20:00'de günün çayını hatırlatayım, serin bozulmasın.", "I'll remind you of the daily tea at 8 pm so your streak stays alive.", "Ich erinnere dich jeden Abend um 20 Uhr an den Tagestee, damit deine Serie hält.", "Hər axşam saat 20:00-da günün çayını xatırladım ki, seriyan qırılmasın." } },
            { "push.yes", new[] { "Evet, hatırlat", "Yes, remind me", "Ja, erinnern", "Bəli, xatırlat" } },
            { "coach.lid", new[] { "Bu bardak kilitli. Boncuğun rengindeki çayla ({0}) bir bardağı doldur.", "This glass is locked. Fill a glass with the knob's tea ({0}).", "Dieses Glas ist gesperrt. Füll ein Glas mit dem Tee des Knopfes ({0}).", "Bu stəkan kilidlidir. Düymənin rəngindəki çayla ({0}) bir stəkanı doldur." } },
            { "map.title", new[] { "Bölümler", "Levels", "Level", "Bölmələr" } },
            { "map.sub", new[] { "Bitirdiğin bölümleri tekrar oyna, yıldızlarını tamamla", "Replay finished levels to earn more stars", "Spiel beendete Level erneut und hol dir mehr Sterne", "Bitirdiyin bölmələri yenidən oyna, ulduzlarını tamamla" } },
            { "map.master", new[] { "150'den sonra Usta modu: bilinen bölümler yeni renklerle", "After 150, Master mode: known levels in new colors", "Nach Level 150: Meistermodus mit bekannten Leveln in neuen Farben", "150-dən sonra Usta rejimi: tanış bölmələr yeni rənglərlə" } },
            { "map.replay", new[] { "Yeni yıldız  +{0}", "New stars  +{0}", "Neue Sterne  +{0}", "Yeni ulduz  +{0}" } },
            { "mile.t50", new[] { "50 bölüm!", "50 levels!", "50 Level!", "50 bölmə!" } },
            { "mile.t100", new[] { "100 bölüm!", "100 levels!", "100 Level!", "100 bölmə!" } },
            { "mile.t150", new[] { "Çay Ustası oldun!", "You're a Tea Master!", "Du bist Teemeister!", "Çay ustası oldun!" } },
            { "mile.b50", new[] { "Çay ocağında artık bir kalfasın. Bu emeğin karşılığı:", "You're a seasoned brewer now. Here's a gift:", "Du bist jetzt ein erfahrener Teekoch. Dein Geschenk:", "Çay ocağında artıq bir şagird deyilsən. Zəhmətinin əvəzi:" } },
            { "mile.b100", new[] { "Yüz bardak çay, yüz tatlı sohbet. Hediyen:", "A hundred glasses of tea. Your gift:", "Hundert Gläser Tee, hundert gute Gespräche. Dein Geschenk:", "Yüz stəkan çay, yüz şirin söhbət. Hədiyyən:" } },
            { "mile.b150", new[] { "Tüm bölümleri bitirdin. Usta modu açıldı: bildiğin bulmacalar yeni renklerle seni bekliyor.", "You finished every level. Master mode is open: familiar puzzles in new colors.", "Du hast alle Level geschafft. Der Meistermodus ist offen: bekannte Rätsel in neuen Farben.", "Bütün bölmələri bitirdin. Usta rejimi açıldı: tanış tapmacalar yeni rənglərlə səni gözləyir." } },
            { "mile.take", new[] { "Teşekkürler!", "Thanks!", "Danke!", "Sağ ol!" } },
            { "ach.title", new[] { "Rozetler", "Badges", "Abzeichen", "Nişanlar" } },
            { "ach.sub", new[] { "{0} / {1} rozet kazanıldı", "{0} of {1} badges earned", "{0} von {1} Abzeichen verdient", "{0} / {1} nişan qazanıldı" } },
            { "ach.new", new[] { "Yeni rozet: {0}", "New badge: {0}", "Neues Abzeichen: {0}", "Yeni nişan: {0}" } },
            { "ach.first.t", new[] { "İlk Demlik", "First Brew", "Erster Aufguss", "İlk dəmləmə" } },
            { "ach.first.d", new[] { "İlk bölümü bitir", "Finish the first level", "Schließe das erste Level ab", "İlk bölməni bitir" } },
            { "ach.l25.t", new[] { "Çaycı Çırağı", "Apprentice", "Lehrling", "Çayçı şagirdi" } },
            { "ach.l25.d", new[] { "25 bölüm bitir", "Finish 25 levels", "Schließe 25 Level ab", "25 bölmə bitir" } },
            { "ach.l50.t", new[] { "Çaycı Kalfası", "Journeyman", "Geselle", "Çayçı kalfası" } },
            { "ach.l50.d", new[] { "50 bölüm bitir", "Finish 50 levels", "Schließe 50 Level ab", "50 bölmə bitir" } },
            { "ach.l100.t", new[] { "Çay Ocağı Sahibi", "Tea House Owner", "Teehausbesitzer", "Çay ocağının sahibi" } },
            { "ach.l100.d", new[] { "100 bölüm bitir", "Finish 100 levels", "Schließe 100 Level ab", "100 bölmə bitir" } },
            { "ach.l150.t", new[] { "Çay Ustası", "Tea Master", "Teemeister", "Çay ustası" } },
            { "ach.l150.d", new[] { "150 bölümün hepsini bitir", "Finish all 150 levels", "Schließe alle 150 Level ab", "150 bölmənin hamısını bitir" } },
            { "ach.s100.t", new[] { "Yıldızlı Bardak", "Starry Glass", "Sternenglas", "Ulduzlu stəkan" } },
            { "ach.s100.d", new[] { "100 yıldız topla", "Collect 100 stars", "Sammle 100 Sterne", "100 ulduz topla" } },
            { "ach.s300.t", new[] { "Yıldız Yağmuru", "Star Shower", "Sternenregen", "Ulduz yağışı" } },
            { "ach.s300.d", new[] { "300 yıldız topla", "Collect 300 stars", "Sammle 300 Sterne", "300 ulduz topla" } },
            { "ach.p25.t", new[] { "Kusursuz Demleme", "Perfect Brew", "Perfekter Aufguss", "Qüsursuz dəmləmə" } },
            { "ach.p25.d", new[] { "25 bölümde 3 yıldız al", "Get 3 stars on 25 levels", "Hol 3 Sterne in 25 Leveln", "25 bölmədə 3 ulduz al" } },
            { "ach.combo.t", new[] { "Ustalık!", "Masterful!", "Meisterhaft!", "Ustalıq!" } },
            { "ach.combo.d", new[] { "Art arda 4 bardak tamamla", "Complete 4 glasses in a row", "Fülle 4 Gläser nacheinander", "Ardıcıl 4 stəkan tamamla" } },
            { "ach.d7.t", new[] { "Haftalık Müdavim", "Weekly Regular", "Stammgast", "Həftəlik müştəri" } },
            { "ach.d7.d", new[] { "7 gün üst üste günün çayını iç", "Brew the daily tea 7 days in a row", "Trink 7 Tage in Folge den Tee des Tages", "7 gün ardıcıl günün çayını iç" } },
            { "ach.clean20.t", new[] { "Yardımsız Usta", "No Help Needed", "Ganz ohne Hilfe", "Köməksiz usta" } },
            { "ach.clean20.d", new[] { "Üst üste 20 bölümü yardımsız bitir", "Finish 20 levels in a row without help", "Schaffe 20 Level in Folge ohne Hilfe", "Ardıcıl 20 bölməni köməksiz bitir" } },
            { "ach.col6.t", new[] { "Koleksiyoncu", "Collector", "Sammler", "Kolleksiyaçı" } },
            { "ach.col6.d", new[] { "Koleksiyonda 6 ürüne sahip ol", "Own 6 collection items", "Besitze 6 Sammlungsstücke", "Kolleksiyada 6 əşyan olsun" } },
            { "ach.sugar.t", new[] { "Şekerci", "Sugar Rush", "Zuckerschnute", "Qəndçi" } },
            { "ach.lid.t", new[] { "Kapak Avcısı", "Lid Hunter", "Deckeljäger", "Qapaq ovçusu" } },
            { "ach.lid.d", new[] { "10 kapak aç", "Open 10 lids", "Öffne 10 Deckel", "10 qapaq aç" } },
            { "stuck.title", new[] { "Hamle kalmadı", "No moves left", "Keine Züge mehr", "Gediş qalmadı" } },
            { "stuck.body", new[] { "Geri al, baştan başla ya da boş bir bardak ekle.", "Undo, restart or add an empty glass.", "Mach einen Zug rückgängig, starte neu oder füg ein leeres Glas hinzu.", "Geri al, yenidən başla və ya boş stəkan əlavə et." } },
            { "undo.none", new[] { "Bu bölümde geri alma hakkın bitti", "No undos left for this level", "Keine Rückgängig-Züge mehr in diesem Level", "Bu bölmədə geri alma haqqın bitdi" } },
            { "undo.buy", new[] { "+5 geri alma", "+5 undos", "+5 Rückgängig", "+5 geri alma" } },
            { "glass.used", new[] { "Bu bölümde boş bardak eklendi", "Extra glass already added", "In diesem Level schon ein Glas hinzugefügt", "Bu bölmədə boş stəkan artıq əlavə olunub" } },
            { "glass.buy", new[] { "Boş bardak ekle", "Add an empty glass", "Leeres Glas hinzufügen", "Boş stəkan əlavə et" } },
            { "buy.price", new[] { "{0} şeker", "{0} sugar", "{0} Zucker", "{0} şəkər" } },
            { "ad.watch", new[] { "Reklam izle", "Watch an ad", "Werbung ansehen", "Reklama bax" } },
            { "ad.free", new[] { "Reklamla ücretsiz al", "Free with an ad", "Gratis mit Werbung", "Reklamla pulsuz al" } },
            { "ad.notReady", new[] { "Reklam şu an hazır değil, biraz sonra dene", "No ad available right now, try again soon", "Gerade keine Werbung verfügbar, versuch es gleich nochmal", "Hazırda reklam yoxdur, bir az sonra yoxla" } },
            { "ad.hintB", new[] { "Kısa bir reklam izleyip ipucunu ücretsiz alabilirsin.", "Watch a short ad to get this hint for free.", "Sieh dir kurz Werbung an und erhalte den Tipp gratis.", "Qısa reklama baxıb ipucunu pulsuz ala bilərsən." } },
            { "iap.noads", new[] { "Reklamları kaldır", "Remove ads", "Werbung entfernen", "Reklamları sil" } },
            { "iap.noadsB", new[] { "Bölüm aralarındaki reklamlar bir daha çıkmaz. Ödüllü reklamlar yalnızca sen istersen.", "No more ads between levels. Rewarded ads stay optional.", "Keine Werbung mehr zwischen den Levels. Belohnte Werbung bleibt freiwillig.", "Bölmələr arasında reklam bir daha çıxmaz. Mükafatlı reklamlar istəyə bağlıdır." } },
            { "iap.buy", new[] { "Satın al", "Buy", "Kaufen", "Satın al" } },
            { "iap.restore", new[] { "Alımları geri yükle", "Restore purchases", "Käufe wiederherstellen", "Alışları bərpa et" } },
            { "iap.done", new[] { "Teşekkürler! Reklamlar kaldırıldı.", "Thank you! Ads removed.", "Danke! Werbung entfernt.", "Təşəkkürlər! Reklamlar silindi." } },
            { "iap.restored", new[] { "Satın alımlar geri yüklendi", "Purchases restored", "Käufe wiederhergestellt", "Alışlar bərpa edildi" } },
            { "iap.none", new[] { "Geri yüklenecek satın alım bulunamadı", "No purchases to restore", "Keine Käufe zum Wiederherstellen", "Bərpa ediləcək alış tapılmadı" } },
            { "iap.fail", new[] { "Satın alma tamamlanamadı", "Purchase could not be completed", "Kauf konnte nicht abgeschlossen werden", "Alış tamamlanmadı" } },
            { "iap.owned", new[] { "Reklamsız", "Ad-free", "Werbefrei", "Reklamsız" } },
            { "iap.unavailable", new[] { "Mağazaya şu an bağlanılamıyor", "Store is unavailable right now", "Store gerade nicht erreichbar", "Mağazaya hazırda qoşulmaq olmur" } },
            { "set.adPrivacy", new[] { "Reklam gizliliği", "Ad privacy", "Werbe-Datenschutz", "Reklam məxfiliyi" } },
            { "buy.short", new[] { "Yeterli şekerin yok", "Not enough sugar", "Nicht genug Zucker", "Kifayət qədər şəkərin yoxdur" } },
            { "buy.cancel", new[] { "Vazgeç", "Cancel", "Abbrechen", "İmtina" } },
            { "buy.confirm", new[] { "Al", "Buy", "Kaufen", "Al" } },
            { "undo.nothing", new[] { "Geri alınacak hamle yok", "Nothing to undo", "Nichts rückgängig zu machen", "Geri alınacaq gediş yoxdur" } },
            { "intro.hidden.t", new[] { "Buğulu bardaklar", "Steamy glasses", "Beschlagene Gläser", "Buğlu stəkanlar" } },
            { "intro.hidden.b", new[] { "Buğulu katmanların ne olduğu görünmez. Üstündekileri dökünce buğu dağılır ve rengi ortaya çıkar.", "Steamy layers are hidden. Pour out the tea above them and the steam clears.", "Beschlagene Schichten sind verdeckt. Gieß den Tee darüber ab, dann verzieht sich der Dampf und die Farbe zeigt sich.", "Buğlu qatların nə olduğu görünmür. Üstündəkiləri tökəndə buğ çəkilir və rəngi görünür." } },
            { "intro.mix.t", new[] { "Demleme", "Brewing", "Aufbrühen", "Dəmləmə" } },
            { "intro.mix.b", new[] { "Demli çaya sıcak su dökersen ya da suya demli dökersen karışır: tavşan kanı çay olur!", "Pour hot water onto strong tea (or strong tea onto hot water) and they brew into the perfect amber tea!", "Gieß heißes Wasser auf starken Tee (oder starken Tee auf heißes Wasser), dann entsteht der perfekte bernsteinrote Tee!", "Tünd çaya qaynar su töksən və ya suya tünd çay töksən qarışır: ideal qırmızı çay alınır!" } },
            { "intro.lid.t", new[] { "Kapaklı bardak", "Lidded glass", "Glas mit Deckel", "Qapaqlı stəkan" } },
            { "intro.lid.b", new[] { "Kapalı bardağa dokunulmaz. Kapağın boncuğuyla aynı renkte bir bardağı tamamla, kapak açılsın.", "A lidded glass is locked. Complete a glass in the knob's color and the lid pops off.", "Ein Glas mit Deckel ist gesperrt. Füll ein Glas in der Farbe des Knopfes, dann springt der Deckel ab.", "Qapalı stəkana toxunmaq olmur. Düymə ilə eyni rəngdə bir stəkanı tamamla, qapaq açılsın." } },
            { "intro.ok", new[] { "Anladım", "Got it", "Verstanden", "Başa düşdüm" } },
            { "tut.1", new[] { "Bir bardağa dokun, sonra dökmek istediğin bardağa dokun.", "Tap a glass, then tap where you want to pour it.", "Tippe auf ein Glas und dann auf das Glas, in das du gießen willst.", "Bir stəkana toxun, sonra tökmək istədiyin stəkana toxun." } },
            { "tut.2", new[] { "Yalnızca aynı çayın üstüne ya da boş bardağa dökebilirsin. Her bardakta tek çeşit kalsın!", "You can pour only onto the same tea or into an empty glass. Sort every glass!", "Du kannst nur auf denselben Tee oder in ein leeres Glas gießen. Sortiere jedes Glas!", "Yalnız eyni çayın üstünə və ya boş stəkana tökə bilərsən. Hər stəkanda bir növ qalsın!" } },
            { "set.title", new[] { "Ayarlar", "Settings", "Einstellungen", "Parametrlər" } },
            { "set.sfx", new[] { "Ses efektleri", "Sound effects", "Soundeffekte", "Səs effektləri" } },
            { "set.music", new[] { "Müzik", "Music", "Musik", "Musiqi" } },
            { "set.amb", new[] { "Bahçe ambiyansı", "Garden ambience", "Gartenatmosphäre", "Bağ ab-havası" } },
            { "set.haptics", new[] { "Titreşim", "Haptics", "Vibration", "Titrəmə" } },
            { "set.lang", new[] { "Dil", "Language", "Sprache", "Dil" } },
            { "set.langName", new[] { "Türkçe", "English", "Deutsch", "Azərbaycanca" } },
            { "set.privacy", new[] { "Gizlilik politikası", "Privacy policy", "Datenschutz", "Məxfilik siyasəti" } },
            { "set.home", new[] { "Ana sayfa", "Home", "Startseite", "Ana səhifə" } },
            { "set.reset", new[] { "İlerlemeyi sıfırla", "Reset progress", "Fortschritt zurücksetzen", "İrəliləyişi sıfırla" } },
            { "set.resetQ", new[] { "Tüm ilerleme ve şekerler silinecek. Emin misin?", "All progress and sugar will be deleted. Are you sure?", "Aller Fortschritt und Zucker werden gelöscht. Bist du sicher?", "Bütün irəliləyiş və şəkərlər silinəcək. Əminsən?" } },
            { "set.resetYes", new[] { "Evet, sıfırla", "Yes, reset", "Ja, zurücksetzen", "Bəli, sıfırla" } },
            { "set.on", new[] { "Açık", "On", "An", "Açıq" } },
            { "set.off", new[] { "Kapalı", "Off", "Aus", "Bağlı" } },
            { "set.close", new[] { "Kapat", "Close", "Schließen", "Bağla" } },
            { "set.version", new[] { "Sürüm {0}  ·  D&S Co.", "Version {0}  ·  D&S Co.", "Version {0}  ·  D&S Co.", "Versiya {0}  ·  D&S Co." } },
            { "err.full", new[] { "Bu bardak dolu", "That glass is full", "Dieses Glas ist voll", "Bu stəkan doludur" } },
            { "err.color", new[] { "Yalnızca aynı çayın üstüne dökebilirsin", "Pour only onto the same tea", "Nur auf denselben Tee gießen", "Yalnız eyni çayın üstünə tökə bilərsən" } },
            { "toast.brewed", new[] { "Tavşan kanı demlendi!", "Perfectly brewed!", "Perfekt aufgebrüht!", "Mükəmməl dəmləndi!" } },
            { "liq.1", new[] { "Açık çay", "Light tea", "Heller Tee", "Açıq çay" } },
            { "liq.2", new[] { "Tavşan kanı", "Amber tea", "Bernsteintee", "Qırmızı çay" } },
            { "liq.3", new[] { "Demli çay", "Strong tea", "Starker Tee", "Tünd çay" } },
            { "liq.4", new[] { "Elma çayı", "Apple tea", "Apfeltee", "Alma çayı" } },
            { "liq.5", new[] { "Ihlamur", "Linden tea", "Lindenblütentee", "Cökə çayı" } },
            { "liq.6", new[] { "Adaçayı", "Sage tea", "Salbeitee", "Adaçayı" } },
            { "liq.7", new[] { "Kuşburnu", "Rosehip tea", "Hagebuttentee", "İtburnu çayı" } },
            { "liq.8", new[] { "Sahlep", "Salep", "Salep", "Səhləb" } },
            { "liq.9", new[] { "Mavi çiçek çayı", "Butterfly pea tea", "Blauer Blütentee", "Mavi çiçək çayı" } },
            { "liq.10", new[] { "Böğürtlen çayı", "Blackberry tea", "Brombeertee", "Böyürtkən çayı" } },
            { "liq.11", new[] { "Portakal çayı", "Orange peel tea", "Orangentee", "Portağal çayı" } },
            { "liq.12", new[] { "Sıcak su", "Hot water", "Heißes Wasser", "Qaynar su" } },
            { "lid.locked", new[] { "Kapağı açmak için bir bardak {0} tamamla", "Fill a glass of {0} to open the lid", "Füll ein Glas mit {0}, um den Deckel zu öffnen", "Qapağı açmaq üçün bir stəkan {0} tamamla" } },
            { "loop.nudge", new[] { "Aynı yerde dönüyor gibisin. İpucu ister misin?", "Going in circles? Try a hint.", "Drehst du dich im Kreis? Probier einen Tipp.", "Eyni yerdə fırlanırsan deyəsən. İpucu istəyirsən?" } },
            { "share.btn", new[] { "Paylaş", "Share", "Teilen", "Paylaş" } },
            { "share.copied", new[] { "Sonuç panoya kopyalandı", "Result copied to clipboard", "Ergebnis kopiert", "Nəticə kopyalandı" } },
            { "share.moves", new[] { "{0} hamle", "{0} moves", "{0} Züge", "{0} gediş" } },
            { "share.days", new[] { "{0} gün", "{0} days", "{0} Tage", "{0} gün" } },
            { "gc.signin", new[] { "Game Center'a giriş yapılıyor…", "Signing in to Game Center…", "Anmeldung bei Game Center …", "Game Center-ə daxil olunur…" } },
            { "gc.editor", new[] { "Game Center yalnızca iPhone ve iPad'de", "Game Center works on iPhone and iPad", "Game Center gibt es nur auf iPhone und iPad", "Game Center yalnız iPhone və iPad-də işləyir" } },
            { "set.motion", new[] { "Hareketi azalt", "Reduce motion", "Bewegung reduzieren", "Hərəkəti azalt" } },
            { "set.big", new[] { "Büyük yazı", "Larger text", "Größere Schrift", "Böyük yazı" } },
            { "set.stats", new[] { "İstatistikler", "Statistics", "Statistiken", "Statistika" } },
            { "set.gc", new[] { "Game Center", "Game Center", "Game Center", "Game Center" } },
            { "st.title", new[] { "İstatistikler", "Statistics", "Statistiken", "Statistika" } },
            { "st.levels", new[] { "Bitirilen bölüm", "Levels finished", "Geschaffte Level", "Bitirilən bölmə" } },
            { "st.stars", new[] { "Toplam yıldız", "Total stars", "Sterne gesamt", "Ümumi ulduz" } },
            { "st.perfect", new[] { "3 yıldızlı bölüm", "3-star levels", "Level mit 3 Sternen", "3 ulduzlu bölmə" } },
            { "st.daily", new[] { "İçilen günün çayı", "Daily teas brewed", "Tagestees gebrüht", "İçilən günün çayı" } },
            { "st.dbest", new[] { "En uzun günlük seri", "Longest daily streak", "Längste Tagesserie", "Ən uzun gündəlik seriya" } },
            { "st.clean", new[] { "En uzun yardımsız seri", "Longest no-help run", "Längste Serie ohne Hilfe", "Ən uzun köməksiz seriya" } },
            { "st.pours", new[] { "Dökülen çay", "Pours", "Eingießungen", "Tökülən çay" } },
            { "st.glasses", new[] { "Tamamlanan bardak", "Glasses completed", "Volle Gläser", "Tamamlanan stəkan" } },
            { "st.brews", new[] { "Demleme", "Brews", "Aufgüsse", "Dəmləmə" } },
            { "st.sugar", new[] { "Eriyen kesme şeker", "Sugar cubes melted", "Geschmolzene Würfel", "Əriyən qənd" } },
            { "st.hints", new[] { "Kullanılan ipucu", "Hints used", "Benutzte Tipps", "İstifadə olunan ipucu" } },
            { "st.undos", new[] { "Geri alma", "Undos", "Rückgängig", "Geri alma" } },
            { "st.badges", new[] { "Rozet", "Badges", "Abzeichen", "Nişan" } },
            { "st.time", new[] { "Oyun süresi", "Time played", "Spielzeit", "Oyun müddəti" } },
            { "st.hm", new[] { "{0} sa {1} dk", "{0}h {1}m", "{0} Std. {1} Min.", "{0} saat {1} dəq" } },
            { "st.m", new[] { "{0} dk", "{0}m", "{0} Min.", "{0} dəq" } },
            { "book.title", new[] { "Çay Defteri", "Tea Notebook", "Teeheft", "Çay Dəftəri" } },
            { "book.sub", new[] { "{0} / {1} sayfa açıldı", "{0} of {1} pages unlocked", "{0} von {1} Seiten freigeschaltet", "{0} / {1} səhifə açıldı" } },
            { "book.new", new[] { "Çay Defteri'ne yeni sayfa!", "New page in your Tea Notebook!", "Neue Seite im Teeheft!", "Çay Dəftərinə yeni səhifə!" } },
            { "book.page", new[] { "Sayfa {0} / {1}", "Page {0} of {1}", "Seite {0} von {1}", "Səhifə {0} / {1}" } },
            { "book.locked", new[] { "{0}. bölümde açılır", "Unlocks at level {0}", "Ab Level {0}", "Açılır: bölmə {0}" } },
            { "book.lockedT", new[] { "Kilitli sayfa", "Locked page", "Gesperrte Seite", "Kilidli səhifə" } },
            { "book.unread", new[] { "Yeni · okunmadı", "New · unread", "Neu · ungelesen", "Yeni · oxunmayıb" } },
            { "usta.name", new[] { "Çaycı Usta", "Master Brewer", "Teemeister", "Çayçı Usta" } },
            { "usta.win1", new[] { "Eline sağlık, tam kıvamında!", "Lovely work, just right!", "Gut gemacht, genau richtig!", "Əlinə sağlıq, lap qıvamındadır!" } },
            { "usta.win2", new[] { "Bu ocakta senin gibi usta az bulunur!", "Few brewers are as good as you!", "So gute Teemeister sind selten!", "Bu ocaqda sənin kimi usta az tapılar!" } },
            { "usta.win3", new[] { "Bir çay daha? Sıradaki hazır.", "Another glass? The next one's ready.", "Noch ein Glas? Das nächste ist fertig.", "Bir çay da? Növbəti hazırdır." } },
            { "usta.win4", new[] { "Afiyet olsun, demi yerinde!", "Enjoy, perfectly steeped!", "Wohl bekomm's, perfekt gezogen!", "Nuş olsun, dəmi yerindədir!" } },
            { "usta.hard", new[] { "Bu zordu, ama sen ustasın!", "That was tough, but you're a master!", "Das war schwer, aber du bist ein Meister!", "Bu çətin idi, amma sən ustasan!" } },
            { "usta.daily", new[] { "Bugünün çayını demledim, seni bekliyor!", "I've brewed today's tea, it's waiting for you!", "Der Tee des Tages ist fertig und wartet auf dich!", "Bu günün çayını dəmlədim, səni gözləyir!" } },
            { "usta.dailyDone", new[] { "Bugünkünü içtin, yarın yenisi demlenir.", "You've had today's, a new one brews tomorrow.", "Den heutigen hast du schon, morgen gibt es einen neuen.", "Bu günkünü içdin, sabah yenisi dəmlənir." } },
            { "usta.hello", new[] { "Hoş geldin! Ben Çaycı Usta. Hadi çayları sıralayalım.", "Welcome! I'm the Master Brewer. Let's sort some tea.", "Willkommen! Ich bin der Teemeister. Lass uns Tee sortieren.", "Xoş gəldin! Mən Çayçı Ustayam. Gəl çayları çeşidləyək." } },
            { "book.1.t", new[] { "\"Çay\" kelimesi", "The word \"tea\"", "Das Wort „Tee“", "\"Çay\" sözü" } },
            { "book.1.b", new[] { "Çay sözcüğü Çince \"cha\"dan gelir. Çayı kara yoluyla, İpek Yolu üzerinden tanıyan diller ona \"çay\" der; deniz ticaretiyle tanıyanlar ise \"tea\" ya da \"tee\" der.", "The word comes from Chinese. Languages that met tea over land, along the Silk Road, say something like \"chai\"; those that met it through sea trade say something like \"tea\".", "Das Wort stammt aus dem Chinesischen. Sprachen, die Tee über Land auf der Seidenstraße kennenlernten, sagen etwa „Chai“; Sprachen, die ihn über den Seehandel kennenlernten, sagen etwa „Tee“.", "Söz Çin dilindən gəlir. Çayı quru yolla, İpək Yolu üzərindən tanıyan dillər ona \"çay\" deyir; dəniz ticarəti ilə tanıyanlar isə \"tea\" kimi bir söz işlədir." } },
            { "book.2.t", new[] { "Rize ve Doğu Karadeniz", "Rize and the Black Sea", "Rize und das Schwarze Meer", "Rize və Şərqi Qara dəniz" } },
            { "book.2.b", new[] { "Türkiye'de çay tarımı neredeyse tamamen Doğu Karadeniz kıyısında yapılır. Bol yağış ve ılıman iklim çay bitkisini çok sever; bölgenin çay başkenti Rize'dir.", "Almost all of Turkey's tea grows on the eastern Black Sea coast. The tea plant loves its heavy rainfall and mild climate, and Rize is the region's tea capital.", "Fast der ganze türkische Tee wächst an der östlichen Schwarzmeerküste. Die Teepflanze liebt den vielen Regen und das milde Klima; die Teehauptstadt der Region ist Rize.", "Türkiyədə çay demək olar ki, tamamilə Şərqi Qara dəniz sahilində becərilir. Bol yağış və mülayim iqlim çay bitkisinə çox uyğundur; bölgənin çay paytaxtı Rizedir." } },
            { "book.3.t", new[] { "İlk adım: 1924", "First step: 1924", "Der erste Schritt: 1924", "İlk addım: 1924" } },
            { "book.3.b", new[] { "Rize'de çay yetiştirilmesinin yolunu açan kanun 1924'te çıktı. Bu çabanın öncülerinden Zihni Derin, Türk çaycılığının kurucusu olarak anılır.", "The law that paved the way for growing tea in Rize was passed in 1924. Zihni Derin, one of the pioneers of that effort, is remembered as the founder of Turkish tea growing.", "1924 wurde das Gesetz verabschiedet, das den Teeanbau in Rize ermöglichte. Zihni Derin, einer der Wegbereiter, gilt als Gründer des türkischen Teeanbaus.", "Rizedə çay yetişdirilməsinə yol açan qanun 1924-cü ildə qəbul edildi. Bu işin öncüllərindən olan Zihni Derin türk çayçılığının qurucusu kimi xatırlanır." } },
            { "book.4.t", new[] { "İlk fabrika", "The first factory", "Die erste Fabrik", "İlk fabrik" } },
            { "book.4.b", new[] { "Türkiye'nin ilk çay fabrikası 1947'de Rize'de açıldı. O günden beri taze yapraklar bahçeden fabrikaya, oradan da bardağa uzun bir yol yürür.", "Turkey's first tea factory opened in Rize in 1947. Since then, fresh leaves have travelled a long way from the garden to the factory and on to your glass.", "Die erste Teefabrik der Türkei wurde 1947 in Rize eröffnet. Seitdem legen frische Blätter einen langen Weg vom Garten über die Fabrik bis ins Glas zurück.", "Türkiyənin ilk çay fabriki 1947-ci ildə Rizedə açıldı. O vaxtdan təzə yarpaqlar bağdan fabrikə, oradan da stəkana uzun yol keçir." } },
            { "book.5.t", new[] { "İki katlı çaydanlık", "The double teapot", "Die Doppelkanne", "İkimərtəbəli çaydan" } },
            { "book.5.b", new[] { "Türk çayı iki katlı çaydanlıkta demlenir: altta su kaynar, üstteki demlikte kuru çay kaynar suyla demlenir. Bardakta demli çay sıcak suyla istenen kıvama açılır.", "Turkish tea is made in a stacked double teapot: water boils below, and the dry tea steeps in the small pot on top. In the glass, the strong brew is topped up with hot water to taste.", "Türkischer Tee entsteht in einer Doppelkanne: Unten kocht das Wasser, oben zieht der Tee in der kleinen Kanne. Im Glas wird der starke Sud nach Geschmack mit heißem Wasser verdünnt.", "Türk çayı ikimərtəbəli çaydanda dəmlənir: altda su qaynayır, üstdəki dəmlikdə quru çay qaynar su ilə dəmlənir. Stəkanda tünd çay qaynar su ilə istənilən qıvama gətirilir." } },
            { "book.6.t", new[] { "İnce belli bardak", "The tulip glass", "Das Tulpenglas", "İncəbelli stəkan" } },
            { "book.6.b", new[] { "Şeffaf ince belli bardakta çayın rengi görünür. Küçüktür, bu yüzden çay soğumadan içilir; kenarından tutulduğunda parmakları da yakmaz.", "In a clear tulip glass you can see the tea's colour. It is small, so the tea is finished while still hot, and holding it by the rim keeps your fingers from burning.", "Im klaren Tulpenglas sieht man die Farbe des Tees. Es ist klein, so trinkt man den Tee, solange er heiß ist, und am Rand gehalten verbrennt man sich nicht die Finger.", "Şəffaf incəbelli stəkanda çayın rəngi görünür. Kiçikdir, ona görə çay soyumadan içilir; kənarından tutanda barmaqları da yandırmır." } },
            { "book.7.t", new[] { "Tavşan kanı", "\"Rabbit's blood\"", "„Hasenblut“", "\"Dovşan qanı\"" } },
            { "book.7.b", new[] { "İyi demlenmiş, berrak ve koyu kırmızı çaya Türkiye'de \"tavşan kanı\" denir. Işıkta parlar; tadı ne sulu ne de acıdır.", "In Turkey, well-brewed, clear, deep-red tea is called \"tavşan kanı\", rabbit's blood. It glows in the light and tastes neither weak nor bitter.", "In der Türkei nennt man gut gezogenen, klaren, tiefroten Tee „tavşan kanı“, Hasenblut. Er leuchtet im Licht und schmeckt weder dünn noch bitter.", "Türkiyədə yaxşı dəmlənmiş, duru və tünd qırmızı çaya \"tavşan kanı\", yəni dovşan qanı deyilir. İşıqda parlayır; dadı nə sulu, nə də acıdır." } },
            { "book.8.t", new[] { "Açık mı, demli mi?", "Light or strong?", "Hell oder stark?", "Açıq, yoxsa tünd?" } },
            { "book.8.b", new[] { "Çay ocağında ilk soru budur. Demli çay koyu ve sert, açık çay daha bol suyla hafiftir. Herkes kendi kıvamını bilir, çaycı da müşterisininkini.", "That's the first question at any tea stand. Strong tea is dark and bold; light tea has more water and is milder. Everyone knows their own taste, and a good tea maker knows his customers'.", "Das ist die erste Frage an jedem Teestand. Starker Tee ist dunkel und kräftig, heller Tee hat mehr Wasser und ist milder. Jeder kennt seinen Geschmack, und ein guter Teekoch kennt den seiner Gäste.", "Çay ocağında ilk sual budur. Tünd çay qara və sərt, açıq çay isə daha çox su ilə yüngüldür. Hər kəs öz qıvamını bilir, çayçı da müştərisininkini." } },
            { "book.9.t", new[] { "Kıtlama", "Kıtlama", "Kıtlama", "Qəndlə çay" } },
            { "book.9.b", new[] { "Doğu Anadolu'da, özellikle Erzurum'da, şeker çoğu zaman çaya atılmaz. Şeker ağızda tutulur ve çay üstünden yudumlanır; buna kıtlama denir.", "In eastern Anatolia, especially in Erzurum, sugar often doesn't go into the glass. A sugar lump is held in the mouth and the tea is sipped through it; this is called \"kıtlama\".", "In Ostanatolien, besonders in Erzurum, kommt der Zucker oft nicht ins Glas. Man behält ein Stück Zucker im Mund und trinkt den Tee darüber; das nennt man „Kıtlama“.", "Şərqi Anadoluda, xüsusən Ərzurumda qənd çox vaxt çaya atılmır. Qənd ağızda saxlanılır və çay onun üstündən qurtum-qurtum içilir; buna \"kıtlama\" deyilir." } },
            { "book.10.t", new[] { "Çay ocağı", "The tea stand", "Der Teestand", "Çay ocağı" } },
            { "book.10.b", new[] { "İş hanlarında, çarşılarda ve atölyelerde küçük çay ocakları bulunur. Çaycı, askılı tepsiyle sıcak çayı dükkân dükkân taşır.", "Office blocks, bazaars and workshops in Turkey have small tea stands called \"çay ocağı\". The tea maker carries hot tea from shop to shop on a hanging tray.", "In Bürohäusern, Basaren und Werkstätten gibt es kleine Teestände, „Çay Ocağı“ genannt. Der Teekoch trägt den heißen Tee auf einem Hängetablett von Laden zu Laden.", "İş mərkəzlərində, bazarlarda və emalatxanalarda kiçik çay ocaqları olur. Çayçı isti çayı asma sinidə dükan-dükan daşıyır." } },
            { "book.11.t", new[] { "Sürgün sürgün hasat", "Harvest in flushes", "Ernte in Pflückungen", "Mərhələ-mərhələ yığım" } },
            { "book.11.b", new[] { "Çay yaprakları ilkbahardan sonbahara kadar birkaç dönemde toplanır. Bu dönemlere \"sürgün\" denir; ilkbaharın ilk sürgünü en çok aranandır.", "Tea leaves are picked in several rounds from spring to autumn. Each round is called a \"flush\", and the first spring flush is the most sought after.", "Teeblätter werden von Frühling bis Herbst in mehreren Runden gepflückt. Jede Runde heißt Pflückung, und die erste Frühlingspflückung ist am begehrtesten.", "Çay yarpaqları yazdan payıza qədər bir neçə mərhələdə yığılır. Bu mərhələlərə \"sürgün\" deyilir; yazın ilk sürgünü ən çox axtarılanıdır." } },
            { "book.12.t", new[] { "Siyah çay nasıl olur?", "How black tea is made", "So entsteht Schwarztee", "Qara çay necə hazırlanır?" } },
            { "book.12.b", new[] { "Taze yeşil yapraklar önce soldurulur, sonra kıvrılır, havayla oksitlenir ve kurutulur. Siyah çayın koyu rengini ve tadını bu oksitlenme verir.", "Fresh green leaves are withered, rolled, left to oxidise in the air and then dried. That oxidation gives black tea its dark colour and flavour.", "Frische grüne Blätter werden gewelkt, gerollt, an der Luft oxidiert und getrocknet. Diese Oxidation gibt dem Schwarztee seine dunkle Farbe und seinen Geschmack.", "Təzə yaşıl yarpaqlar əvvəl soldurulur, sonra burulur, hava ilə oksidləşir və qurudulur. Qara çaya tünd rəngini və dadını bu oksidləşmə verir." } },
            { "book.13.t", new[] { "Bitki çayları", "Herbal teas", "Kräutertees", "Bitki çayları" } },
            { "book.13.b", new[] { "Ihlamur, adaçayı ve kuşburnu aslında çay bitkisinden yapılmaz; bunlar bitki çaylarıdır. Anadolu'da kışın ıhlamur, sohbette adaçayı çok sevilir.", "Linden, sage and rosehip aren't made from the tea plant at all; they are herbal infusions. In Anatolia, linden is a winter favourite and sage is loved with conversation.", "Linde, Salbei und Hagebutte stammen gar nicht von der Teepflanze; es sind Kräuteraufgüsse. In Anatolien trinkt man im Winter gern Linde und beim Plaudern Salbei.", "Cökə, adaçayı və itburnu əslində çay bitkisindən hazırlanmır; bunlar bitki çaylarıdır. Anadoluda qışda cökə, söhbətdə adaçayı çox sevilir." } },
            { "book.14.t", new[] { "Armudu stəkan", "The armudu glass", "Das Armudu-Glas", "Armudu stəkan" } },
            { "book.14.b", new[] { "Azerbaycan'da çay armut biçimli \"armudu\" bardaklarla içilir. Yanında çoğu zaman reçel, kesme şeker ya da limon bulunur.", "In Azerbaijan, tea is drunk from pear-shaped \"armudu\" glasses, often served with jam, lump sugar or lemon on the side.", "In Aserbaidschan trinkt man Tee aus birnenförmigen „Armudu“-Gläsern, oft mit Konfitüre, Würfelzucker oder Zitrone dazu.", "Azərbaycanda çay armud formalı \"armudu\" stəkanlarda içilir. Yanında çox vaxt mürəbbə, qənd və ya limon olur." } },
            { "book.15.t", new[] { "Misafire çay", "Tea for guests", "Tee für Gäste", "Qonağa çay" } },
            { "book.15.b", new[] { "Anadolu'da misafire ilk ikram çoğu zaman çaydır ve bardak boşaldıkça tazelenir. Yeter demenin bilinen bir yolu, kaşığı bardağın üstüne yatırmaktır.", "In Anatolia, tea is usually the first thing offered to a guest, and the glass is refilled as soon as it's empty. A well-known way to say \"enough\" is to lay the spoon across the glass.", "In Anatolien bietet man Gästen meist zuerst Tee an, und das Glas wird nachgefüllt, sobald es leer ist. Wer genug hat, legt bekanntlich den Löffel quer über das Glas.", "Anadoluda qonağa ilk ikram çox vaxt çaydır və stəkan boşaldıqca təzələnir. \"Bəsdir\" deməyin tanınmış yolu qaşığı stəkanın üstünə qoymaqdır." } },
            { "hud.mixed", new[] { "KARIŞIK SİPARİŞ", "MIXED ORDER", "GEMISCHT", "QARIŞIQ SİFARİŞ" } },
            { "intro.karma.t", new[] { "Karışık Sipariş", "Mixed Order", "Gemischte Bestellung", "Qarışıq sifariş" } },
            { "intro.karma.b", new[] { "Bu bölümde iki ya da üç kural bir arada: kapak, kesme şeker, demlenme. Sırayı iyi seç. Karışık sipariş, zor bölüm kadar şeker kazandırır.", "Two or three rules meet in this level: lids, sugar cubes, steeping. Choose your order well. A mixed order pays as much sugar as a hard level.", "In diesem Level treffen zwei oder drei Regeln aufeinander: Deckel, Zuckerwürfel, Ziehzeit. Wähle die Reihenfolge gut. Dafür gibt es so viel Zucker wie für ein schweres Level.", "Bu bölmədə iki və ya üç qayda bir yerdədir: qapaq, qənd, dəmlənmə. Sıranı yaxşı seç. Qarışıq sifariş çətin bölmə qədər şəkər qazandırır." } },
            { "intro.timer.t", new[] { "Demlenen bardak", "Steeping glass", "Ziehendes Glas", "Dəmlənən stəkan" } },
            { "intro.timer.b", new[] { "Bu bardak demleniyor! Kapağındaki sayı her hamlede bir azalır; sıfır olunca kapak açılır. O zamana kadar bu bardağa dokunamazsın.", "This glass is steeping! The number on its lid drops by one with every move; at zero the lid pops off. Until then you can't use it.", "Dieses Glas zieht noch! Die Zahl auf dem Deckel sinkt mit jedem Zug um eins; bei null springt der Deckel ab. Bis dahin kannst du es nicht benutzen.", "Bu stəkan dəmlənir! Qapağındakı rəqəm hər gedişdə bir azalır; sıfır olanda qapaq açılır. O vaxta qədər bu stəkana toxuna bilməzsən." } },
            { "timer.locked", new[] { "Demleniyor: {0} hamle sonra açılır", "Steeping: opens in {0} moves", "Zieht noch: öffnet in {0} Zügen", "Dəmlənir: {0} gedişdən sonra açılır" } },
            { "coach.timer", new[] { "Bu bardak demleniyor. Diğer bardaklarla oyna; {0} hamle sonra kapağı açılır.", "This glass is steeping. Play with the others; its lid opens in {0} moves.", "Dieses Glas zieht noch. Spiel mit den anderen; der Deckel öffnet sich in {0} Zügen.", "Bu stəkan dəmlənir. Digər stəkanlarla oyna; {0} gedişdən sonra qapağı açılır." } },
            { "liq.13", new[] { "Kesme şeker", "Sugar cube", "Zuckerwürfel", "Qənd" } },
            { "intro.sugar.t", new[] { "Kesme şeker", "Sugar cubes", "Zuckerwürfel", "Qənd" } },
            { "intro.sugar.b", new[] { "Kesme şeker dökülemez. Üstüne hangi çayı dökersen dök, kesme şeker erir ve bardakta yer açılır.", "Sugar cubes can't be poured. Pour any tea on top and the sugar melts away, making room.", "Zuckerwürfel kann man nicht gießen. Gieß beliebigen Tee darauf, dann schmilzt der Zucker und macht Platz.", "Qənd tökülmür. Üstünə hansı çayı töksən, qənd əriyir və stəkanda yer açılır." } },
            { "coach.sugar", new[] { "Kesme şeker burada. Üstündeki çayı başka bardağa dök, sonra kesme şekerin üstüne çay dök.", "Sugar is here. Move the tea above it, then pour any tea onto the sugar.", "Hier ist Zucker. Gieß den Tee darüber woandershin, dann gieß Tee auf den Zucker.", "Qənd buradadır. Üstündəki çayı başqa stəkana tök, sonra qəndin üstünə çay tök." } },
            { "sugar.top", new[] { "Kesme şeker dökülmez, üstüne çay dök", "Sugar can't be poured, pour tea on it", "Zucker lässt sich nicht gießen, gieß Tee darauf", "Qənd tökülmür, üstünə çay tök" } },
            { "ach.sugar.d", new[] { "20 kesme şeker erit", "Melt 20 sugar cubes", "Lass 20 Zuckerwürfel schmelzen", "20 qənd parçası ərit" } },
        };

        static readonly string[][] months =
        {
            new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" },
            new[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" },
            new[] { "Januar", "Februar", "März", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember" },
            new[] { "yanvar", "fevral", "mart", "aprel", "may", "iyun", "iyul", "avqust", "sentyabr", "oktyabr", "noyabr", "dekabr" },
            new[] { "enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre" },
            new[] { "janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre" },
            new[] { "gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno", "luglio", "agosto", "settembre", "ottobre", "novembre", "dicembre" },
            new[] { "janeiro", "fevereiro", "março", "abril", "maio", "junho", "julho", "agosto", "setembro", "outubro", "novembro", "dezembro" },
        };
        static readonly string[][] days =
        {
            new[] { "Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi" },
            new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" },
            new[] { "Sonntag", "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag" },
            new[] { "bazar", "bazar ertəsi", "çərşənbə axşamı", "çərşənbə", "cümə axşamı", "cümə", "şənbə" },
            new[] { "domingo", "lunes", "martes", "miércoles", "jueves", "viernes", "sábado" },
            new[] { "dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi" },
            new[] { "domenica", "lunedì", "martedì", "mercoledì", "giovedì", "venerdì", "sabato" },
            new[] { "domingo", "segunda-feira", "terça-feira", "quarta-feira", "quinta-feira", "sexta-feira", "sábado" },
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
                case 4: return days[4][dw] + ", " + d.Day + " de " + months[4][m];
                case 5: return days[5][dw] + " " + d.Day + " " + months[5][m];
                case 6: return days[6][dw] + " " + d.Day + " " + months[6][m];
                case 7: return days[7][dw] + ", " + d.Day + " de " + months[7][m];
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
                case 4: return d.Day + " de " + months[4][m];
                case 5: return d.Day + " " + months[5][m];
                case 6: return d.Day + " " + months[6][m];
                case 7: return d.Day + " de " + months[7][m];
                default: return d.Day + " " + months[0][m];
            }
        }

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return key;
            int i = Idx;
            if (i >= 4 && COLocEk.T.TryGetValue(key, out var e)) return e[i - 4];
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
