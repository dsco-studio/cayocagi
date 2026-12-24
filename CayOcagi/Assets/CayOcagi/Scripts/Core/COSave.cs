using UnityEngine;

namespace CayOcagi
{
    // Oyuncu ilerlemesi ve ayarlar (cihazda, PlayerPrefs).
    public static class COSave
    {
        const string P = "co1_";

        public static int level = 1;          // oynanacak bolum
        public static int coins;
        public static int undos = 5;          // bolum basina yenilenir
        public static bool sfx = true, ambience = true, haptics = true, music = true, colorblind = false;
        public static string lang = "tr";
        public static int tutorialDone;       // bit maskesi: 1=ilk bolum, 2=buhar, 4=demleme, 8=seker, 16=kapak
        public static int levelsPlayed;
        public static int bestStreak, streak; // hic geri almadan ust uste
        // gunluk cay: son tamamlanan gun (yyyyMMdd), ust uste gun serisi, en iyi seri
        public static int dailyLast, dailyStreak, dailyBest;

        // koleksiyon: sahip olunan urunler (virgullu id), secili bardak/tabak/masa
        public static string owned = "";
        public static string selGlass = "g_classic", selSaucer = "s_red", selTable = "t_oak";
        // yildizlar: bolum basina en iyi yildiz, karakter dizisi ('0'..'3'), indeks = bolum-1
        public static string stars = "";
        // v1.1: hatirlatma, puan istegi, kilometre taslari, basarimlar, sayaclar, secili sus
        public static bool remind, remindAsked;
        public static bool noAds;             // 'Reklamlari kaldir' satin alindi
        public static int interCount;         // gosterilen gecis reklami sayisi
        public static int rated;              // bit: 1/2 = eski 20/60 (v2.0.1), 4/8/16 = 8/25/80. bolum puan istegi (v2.0.2)
        public static int milestones;         // bit: 1 = 50, 2 = 100, 4 = 150 kutlamasi verildi
        public static string ach = "";        // kazanilan basarimlar (virgullu id)
        public static int sugarMelted, lidsOpened, combo3;
        public static string selDecor = "d_none";
        public static long savedAt;           // son kayit zamani (UTC tick), iCloud birlestirmesi icin
        // v1.2: hareketi azalt (erisilebilirlik), istatistikler, Cay Defteri
        public static bool reduceMotion;
        public static bool big;                // buyuk yazi
        public static int stPours, stGlasses, stBrews, stHints, stUndos, stDaily, stSeconds;
        public static int bookSeen;           // bit maskesi: okunmus Cay Defteri kartlari
        // v2.0: tasima bayragi (1 = eski kayit yeni ekonomiye tasindi), cay yolculugu (odulu verilen duraklar, bit),
        // guclendirici stoklari, 30 gunluk hediye takvimi
        public static int v2;
        public static int journey;
        public static int bUndo, bStrainer, bGlass, bHint, bMoves3, bFog, bStartGlass;
        public static int giftDay, giftLast;   // siradaki gun (0..29), son alinan tarih (yyyyMMdd)
        // v2.1: Haftanin Siparisi (COOrder): hafta numarasi, siparisler, buyuk odulu alinan hafta, toplam siparis / hafta
        public static int wkKey, wkBonus, stOrders, stWeeks; public static string wkData = "";
        public static int setClaim;            // v2.1.1: odulu alinan koleksiyon takimlari (bit = COCollection.Kind)
        public static bool siraGor;            // "Sira Bende" anlatimi goruldu
        public static string siraY = "";       // v3.0 "Sira Bende" yildizlari: her ozel bolum bir rakam (0 = bitmedi)
        public static int SiraYildiz(int k) => k >= 1 && k <= siraY.Length ? siraY[k - 1] - '0' : 0;
        public static bool SiraKoy(int k, int n) { while (siraY.Length < k) siraY += "0"; if (n <= siraY[k - 1] - '0') return false; siraY = siraY.Substring(0, k - 1) + (char)('0' + Mathf.Clamp(n, 0, 9)) + siraY.Substring(k); return true; }
        // kayit yuklenmeden (or. editorde Play sirasinda kod yeniden derlenince statikler sifirlanir) ASLA yazma:
        // yoksa varsayilan degerler oyuncunun kaydinin ustune yazilir (7 Ara 21:50'de editorde yasandi).
        public static bool Loaded;

        [System.Serializable]
        class Snap
        {
            public int level, coins, tutorialDone, levelsPlayed, bestStreak, streak, dailyLast, dailyStreak, dailyBest;
            public string owned, selGlass, selSaucer, selTable, selDecor, stars, ach;
            public int rated, milestones, sugarMelted, lidsOpened, combo3;
            public int stPours, stGlasses, stBrews, stHints, stUndos, stDaily, stSeconds, bookSeen;
            public bool remindAsked, noAds;
            public long savedAt;
            public int v2, journey, bUndo, bStrainer, bGlass, bHint, bMoves3, bFog, bStartGlass, giftDay, giftLast;
            public int wkKey, wkBonus, stOrders, stWeeks, setClaim; public string wkData, siraY;
        }

        static Snap ToSnap() => new Snap
        {
            level = level, coins = coins, tutorialDone = tutorialDone, levelsPlayed = levelsPlayed, bestStreak = bestStreak, streak = streak,
            dailyLast = dailyLast, dailyStreak = dailyStreak, dailyBest = dailyBest, owned = owned, selGlass = selGlass, selSaucer = selSaucer,
            selTable = selTable, selDecor = selDecor, stars = stars, ach = ach, rated = rated, milestones = milestones,
            sugarMelted = sugarMelted, lidsOpened = lidsOpened, combo3 = combo3, remindAsked = remindAsked, noAds = noAds, savedAt = savedAt,
            stPours = stPours, stGlasses = stGlasses, stBrews = stBrews, stHints = stHints, stUndos = stUndos, stDaily = stDaily,
            stSeconds = stSeconds, bookSeen = bookSeen,
            v2 = v2, journey = journey, bUndo = bUndo, bStrainer = bStrainer, bGlass = bGlass, bHint = bHint, bMoves3 = bMoves3,
            bFog = bFog, bStartGlass = bStartGlass, giftDay = giftDay, giftLast = giftLast,
            wkKey = wkKey, wkBonus = wkBonus, stOrders = stOrders, stWeeks = stWeeks, wkData = wkData, setClaim = setClaim, siraY = siraY,
        };

        static void FromSnap(Snap n)
        {
            level = Mathf.Max(1, n.level); coins = n.coins; tutorialDone = n.tutorialDone; levelsPlayed = n.levelsPlayed; bestStreak = n.bestStreak;
            streak = n.streak; dailyLast = n.dailyLast; dailyStreak = n.dailyStreak; dailyBest = n.dailyBest; owned = n.owned ?? "";
            selGlass = n.selGlass ?? "g_classic"; selSaucer = n.selSaucer ?? "s_red"; selTable = n.selTable ?? "t_oak"; selDecor = n.selDecor ?? "d_none";
            stars = n.stars ?? ""; ach = n.ach ?? ""; rated = n.rated; milestones = n.milestones; sugarMelted = n.sugarMelted;
            lidsOpened = n.lidsOpened; combo3 = n.combo3; remindAsked = n.remindAsked; savedAt = n.savedAt;
            noAds = noAds || n.noAds;          // satin alim hicbir zaman geri alinmaz
            stPours = n.stPours; stGlasses = n.stGlasses; stBrews = n.stBrews; stHints = n.stHints; stUndos = n.stUndos;
            stDaily = n.stDaily; stSeconds = n.stSeconds; bookSeen = n.bookSeen;
            v2 = n.v2; journey = n.journey; bUndo = n.bUndo; bStrainer = n.bStrainer; bGlass = n.bGlass; bHint = n.bHint;
            bMoves3 = n.bMoves3; bFog = n.bFog; bStartGlass = n.bStartGlass; giftDay = n.giftDay; giftLast = n.giftLast;
            wkKey = n.wkKey; wkBonus = n.wkBonus; stOrders = n.stOrders; stWeeks = n.stWeeks; wkData = n.wkData ?? ""; setClaim = n.setClaim; siraY = n.siraY ?? "";
            totalStarsCache = -1;
            Migrate(false);                    // iCloud'dan gelen eski (1.x) kayit da yeni ekonomiye tasinir
        }

        // v2.0 tasima: 1.x oyuncusunun sekeri x3 (eski odul ~10/bolum, yenisi 25+), baslangic guclendiricileri.
        // Gecilmis duraklarin odulu ilk kazanmada COJourney tarafindan verilir. Yeni oyuncu: 300 seker.
        public const int StartCoins = 300;
        static void Migrate(bool freshInstall)
        {
            if (v2 != 0) return;
            if (freshInstall) coins = StartCoins;
            else
            {
                coins = coins * 3;
                // 1.x'te 150'den sonrasi Usta moduydu; 2.0'da 151-500 yeni normal bolumler: oradan baslat
                if (level > 151) level = 151;
                if (stars.Length > 150) stars = stars.Substring(0, 150);
            }
            bUndo += 3; bStrainer += 1; bGlass += 2; bHint += 2; bMoves3 += 1; bFog += 1; bStartGlass += 1;
            v2 = 1;
        }

        static long Score(Snap n)
        {
            int st = 0;
            if (n.stars != null) foreach (var c in n.stars) st += c - '0';
            return (long)n.level * 100000 + st * 10 + (string.IsNullOrEmpty(n.ach) ? 0 : n.ach.Split(',').Length);
        }

        // acilista: iCloud'daki kayit daha ilerideyse (ya da esit ve daha yeniyse) onu al
        static void CloudMerge()
        {
            string json = COCloud.Pull();
            if (string.IsNullOrEmpty(json)) return;
            Snap c;
            try { c = JsonUtility.FromJson<Snap>(json); } catch (System.Exception) { return; }
            if (c == null) return;
            var local = ToSnap();
            long sc = Score(c), sl = Score(local);
            if (sc > sl || (sc == sl && c.savedAt > local.savedAt))
            {
                FromSnap(c);
                SavePrefs();
                Debug.Log("Cay Ocagi: iCloud kaydi alindi (bolum " + level + ")");
            }
        }

        public static void PushCloud()
        {
            if (Loaded) COCloud.Push(JsonUtility.ToJson(ToSnap()));
        }

        public static int StarsOf(int level)
        {
            int i = level - 1;
            return i >= 0 && i < stars.Length ? stars[i] - '0' : 0;
        }

        public static bool SetStars(int level, int n)          // daha iyiyse kaydeder
        {
            if (level < 1 || n <= StarsOf(level)) return false;
            var sb = new System.Text.StringBuilder(stars);
            while (sb.Length < level) sb.Append('0');
            sb[level - 1] = (char)('0' + Mathf.Clamp(n, 0, 3));
            stars = sb.ToString();
            totalStarsCache = -1;
            return true;
        }

        static int totalStarsCache = -1;
        public static void InvalidateStars() => totalStarsCache = -1;
        public static int TotalStars()
        {
            if (totalStarsCache >= 0) return totalStarsCache;
            int t = 0;
            foreach (var c in stars) t += c - '0';
            totalStarsCache = t;
            return t;
        }

        public static int DateKey(System.DateTime d) => d.Year * 10000 + d.Month * 100 + d.Day;
        public static int Today => DateKey(System.DateTime.Now);
        public static int Yesterday => DateKey(System.DateTime.Now.Date.AddDays(-1));
        public static bool DailyDoneToday => dailyLast == Today;
        // gecerli seri: dun ya da bugun oynanmadiysa sifirlanmis sayilir
        public static int DailyStreakNow => (dailyLast == Today || dailyLast == Yesterday) ? dailyStreak : 0;

        public static void Load(bool cloud = true)
        {
            level = Mathf.Max(1, PlayerPrefs.GetInt(P + "level", 1));
            coins = PlayerPrefs.GetInt(P + "coins", 60);
            sfx = PlayerPrefs.GetInt(P + "sfx", 1) == 1;
            ambience = false;                   // v1.2: bahce ambiyansi kaldirildi
            music = PlayerPrefs.GetInt(P + "mus", 1) == 1;
            colorblind = PlayerPrefs.GetInt(P + "cb", 0) == 1;
            haptics = PlayerPrefs.GetInt(P + "hap", 1) == 1;
            // hareketi azalt: oyuncu secmediyse cihazin erisilebilirlik ayarindan gelir
            reduceMotion = PlayerPrefs.GetInt(P + "rm", COPlatform.SystemReduceMotion() ? 1 : 0) == 1;
            big = PlayerPrefs.GetInt(P + "big", 0) == 1;
            lang = PlayerPrefs.GetString(P + "lang", COLoc.SystemLang());
            tutorialDone = PlayerPrefs.GetInt(P + "tut", 0);
            levelsPlayed = PlayerPrefs.GetInt(P + "played", 0);
            bestStreak = PlayerPrefs.GetInt(P + "best", 0);
            streak = PlayerPrefs.GetInt(P + "streak", 0);
            dailyLast = PlayerPrefs.GetInt(P + "dLast", 0);
            dailyStreak = PlayerPrefs.GetInt(P + "dStreak", 0);
            dailyBest = PlayerPrefs.GetInt(P + "dBest", 0);
            owned = PlayerPrefs.GetString(P + "owned", "");
            selGlass = PlayerPrefs.GetString(P + "selG", "g_classic");
            selSaucer = PlayerPrefs.GetString(P + "selS", "s_red");
            selTable = PlayerPrefs.GetString(P + "selT", "t_oak");
            stars = PlayerPrefs.GetString(P + "stars", ""); siraY = PlayerPrefs.GetString(P + "siraY", ""); siraGor = PlayerPrefs.GetInt(P + "siraGor", 0) == 1;
            remind = PlayerPrefs.GetInt(P + "remind", 0) == 1;
            remindAsked = PlayerPrefs.GetInt(P + "remindAsked", 0) == 1;
            rated = PlayerPrefs.GetInt(P + "rated", 0);
            milestones = PlayerPrefs.GetInt(P + "miles", 0);
            noAds = PlayerPrefs.GetInt(P + "noAds", 0) == 1;
            interCount = PlayerPrefs.GetInt(P + "inter", 0);
            ach = PlayerPrefs.GetString(P + "ach", "");
            sugarMelted = PlayerPrefs.GetInt(P + "cSugar", 0);
            lidsOpened = PlayerPrefs.GetInt(P + "cLid", 0);
            combo3 = PlayerPrefs.GetInt(P + "cCombo", 0);
            selDecor = PlayerPrefs.GetString(P + "selD", "d_none");
            long.TryParse(PlayerPrefs.GetString(P + "savedAt", "0"), out savedAt);
            stPours = PlayerPrefs.GetInt(P + "sPour", 0);
            stGlasses = PlayerPrefs.GetInt(P + "sGlass", 0);
            stBrews = PlayerPrefs.GetInt(P + "sBrew", 0);
            stHints = PlayerPrefs.GetInt(P + "sHint", 0);
            stUndos = PlayerPrefs.GetInt(P + "sUndo", 0);
            stDaily = PlayerPrefs.GetInt(P + "sDaily", 0);
            stSeconds = PlayerPrefs.GetInt(P + "sSec", 0);
            bookSeen = PlayerPrefs.GetInt(P + "book", 0);
            v2 = PlayerPrefs.GetInt(P + "v2", 0);
            journey = PlayerPrefs.GetInt(P + "jrny", 0);
            bUndo = PlayerPrefs.GetInt(P + "bUndo", 0); bStrainer = PlayerPrefs.GetInt(P + "bStr", 0); bGlass = PlayerPrefs.GetInt(P + "bGlass", 0);
            bHint = PlayerPrefs.GetInt(P + "bHint", 0); bMoves3 = PlayerPrefs.GetInt(P + "bMv3", 0); bFog = PlayerPrefs.GetInt(P + "bFog", 0);
            bStartGlass = PlayerPrefs.GetInt(P + "bSGl", 0);
            giftDay = PlayerPrefs.GetInt(P + "gDay", 0); giftLast = PlayerPrefs.GetInt(P + "gLast", 0);
            wkKey = PlayerPrefs.GetInt(P + "wkKey", 0); wkBonus = PlayerPrefs.GetInt(P + "wkBonus", 0); wkData = PlayerPrefs.GetString(P + "wkData", "");
            stOrders = PlayerPrefs.GetInt(P + "sOrd", 0); stWeeks = PlayerPrefs.GetInt(P + "sWeek", 0); setClaim = PlayerPrefs.GetInt(P + "colSet", 0);
            bool fresh = !PlayerPrefs.HasKey(P + "level");
            Migrate(fresh);
            totalStarsCache = -1;
            Loaded = true;
            if (cloud) CloudMerge();
        }

        public static void Save()
        {
            if (!Loaded) return;
            savedAt = System.DateTime.UtcNow.Ticks;
            SavePrefs();
        }

        static void SavePrefs()
        {
            PlayerPrefs.SetInt(P + "level", level);
            PlayerPrefs.SetInt(P + "coins", coins);
            PlayerPrefs.SetInt(P + "sfx", sfx ? 1 : 0);
            PlayerPrefs.SetInt(P + "amb", ambience ? 1 : 0);
            PlayerPrefs.SetInt(P + "mus", music ? 1 : 0);
            PlayerPrefs.SetInt(P + "cb", colorblind ? 1 : 0);
            PlayerPrefs.SetInt(P + "hap", haptics ? 1 : 0);
            PlayerPrefs.SetString(P + "lang", lang);
            PlayerPrefs.SetInt(P + "tut", tutorialDone);
            PlayerPrefs.SetInt(P + "played", levelsPlayed);
            PlayerPrefs.SetInt(P + "best", bestStreak);
            PlayerPrefs.SetInt(P + "streak", streak);
            PlayerPrefs.SetInt(P + "dLast", dailyLast);
            PlayerPrefs.SetInt(P + "dStreak", dailyStreak);
            PlayerPrefs.SetInt(P + "dBest", dailyBest);
            PlayerPrefs.SetString(P + "owned", owned);
            PlayerPrefs.SetString(P + "selG", selGlass);
            PlayerPrefs.SetString(P + "selS", selSaucer);
            PlayerPrefs.SetString(P + "selT", selTable);
            PlayerPrefs.SetString(P + "stars", stars); PlayerPrefs.SetString(P + "siraY", siraY); PlayerPrefs.SetInt(P + "siraGor", siraGor ? 1 : 0);
            PlayerPrefs.SetInt(P + "remind", remind ? 1 : 0);
            PlayerPrefs.SetInt(P + "remindAsked", remindAsked ? 1 : 0);
            PlayerPrefs.SetInt(P + "rated", rated);
            PlayerPrefs.SetInt(P + "miles", milestones);
            PlayerPrefs.SetInt(P + "noAds", noAds ? 1 : 0);
            PlayerPrefs.SetInt(P + "inter", interCount);
            PlayerPrefs.SetString(P + "ach", ach);
            PlayerPrefs.SetInt(P + "cSugar", sugarMelted);
            PlayerPrefs.SetInt(P + "cLid", lidsOpened);
            PlayerPrefs.SetInt(P + "cCombo", combo3);
            PlayerPrefs.SetString(P + "selD", selDecor);
            PlayerPrefs.SetString(P + "savedAt", savedAt.ToString());
            PlayerPrefs.SetInt(P + "rm", reduceMotion ? 1 : 0);
            PlayerPrefs.SetInt(P + "big", big ? 1 : 0);
            PlayerPrefs.SetInt(P + "sPour", stPours);
            PlayerPrefs.SetInt(P + "sGlass", stGlasses);
            PlayerPrefs.SetInt(P + "sBrew", stBrews);
            PlayerPrefs.SetInt(P + "sHint", stHints);
            PlayerPrefs.SetInt(P + "sUndo", stUndos);
            PlayerPrefs.SetInt(P + "sDaily", stDaily);
            PlayerPrefs.SetInt(P + "sSec", stSeconds);
            PlayerPrefs.SetInt(P + "book", bookSeen);
            PlayerPrefs.SetInt(P + "v2", v2);
            PlayerPrefs.SetInt(P + "jrny", journey);
            PlayerPrefs.SetInt(P + "bUndo", bUndo); PlayerPrefs.SetInt(P + "bStr", bStrainer); PlayerPrefs.SetInt(P + "bGlass", bGlass);
            PlayerPrefs.SetInt(P + "bHint", bHint); PlayerPrefs.SetInt(P + "bMv3", bMoves3); PlayerPrefs.SetInt(P + "bFog", bFog);
            PlayerPrefs.SetInt(P + "bSGl", bStartGlass);
            PlayerPrefs.SetInt(P + "gDay", giftDay); PlayerPrefs.SetInt(P + "gLast", giftLast);
            PlayerPrefs.SetInt(P + "wkKey", wkKey); PlayerPrefs.SetInt(P + "wkBonus", wkBonus); PlayerPrefs.SetString(P + "wkData", wkData);
            PlayerPrefs.SetInt(P + "sOrd", stOrders); PlayerPrefs.SetInt(P + "sWeek", stWeeks); PlayerPrefs.SetInt(P + "colSet", setClaim);
            PlayerPrefs.Save();
        }

        public static void ResetProgress()
        {
            string keepLang = lang;
            bool s = sfx, a = ambience, h = haptics, m = music, cb = colorblind, rm = reduceMotion, bg = big;
            PlayerPrefs.DeleteAll();
            Load(false);
            totalStarsCache = -1;
            lang = keepLang; sfx = s; ambience = a; haptics = h; music = m; colorblind = cb; reduceMotion = rm; big = bg;
            Save();
            PushCloud();          // sifirlama iCloud'a da yazilsin (bir sonraki acilista eski kayit geri gelmesin)
        }
    }
}
