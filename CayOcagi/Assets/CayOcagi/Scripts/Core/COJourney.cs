using UnityEngine;

namespace CayOcagi
{
    // v2.0: Cay yolculugu (Rize -> Istanbul). Bolumler 8 duraga bolunur; bir duragin son bolumu bitince
    // durak odulu (seker + her guclendiriciden 1) bir kez verilir. Her 10 bolumde kucuk kese.
    // Gorseller: Resources/Art/map_1..8 (tools/art2/yerlestir.py).
    public static class COJourney
    {
        public const int StopBonus = 600, PurseEvery = 10, PurseCoins = 60;
        // her duragin son bolumu (dahil). Son durak 500.
        public static readonly int[] StopEnd = { 40, 90, 150, 220, 290, 360, 430, 500 };
        public static int Count => StopEnd.Length;

        static readonly string[][] names =
        {
            new[] { "Rize", "Rize", "Rize", "Rize" },
            new[] { "Trabzon", "Trabzon", "Trabzon", "Trabzon" },
            new[] { "Samsun", "Samsun", "Samsun", "Samsun" },
            new[] { "Amasya", "Amasya", "Amasya", "Amasya" },
            new[] { "Ankara", "Ankara", "Ankara", "Ankara" },
            new[] { "Eskişehir", "Eskişehir", "Eskişehir", "Eskişehir" },
            new[] { "Bursa", "Bursa", "Bursa", "Bursa" },
            new[] { "İstanbul", "Istanbul", "Istanbul", "İstanbul" },
        };

        // durak basina kisa, dogru bir cay bilgisi (durak kartinda ve Cay Defteri'nde)
        static readonly string[][] facts =
        {
            new[] { "Türkiye'de çay tarımı 1940'lardan beri Rize'nin yamaçlarında yapılır; ilk hasat genelde mayıs ayında başlar.",
                    "Tea has been grown on Rize's slopes since the 1940s; the first harvest usually starts in May.",
                    "Seit den 1940er-Jahren wird an den Hängen von Rize Tee angebaut; die erste Ernte beginnt meist im Mai.",
                    "Türkiyədə çay 1940-cı illərdən bəri Rizənin yamaclarında becərilir; ilk yığım adətən mayda başlayır." },
            new[] { "Karadeniz'de çay demlenirken çaydanlığın altta kaynayan suyu, üstte demi tutar: iki katlı demlik buradan gelir.",
                    "On the Black Sea coast the double teapot keeps water boiling below and the brew warm on top.",
                    "An der Schwarzmeerküste kocht unten das Wasser, oben zieht der Tee: daher die doppelte Kanne.",
                    "Qara dəniz sahilində qoşa çaydanın altında su qaynayır, üstündə dəm saxlanılır." },
            new[] { "İnce belli bardak çayın rengini gösterir; iyi bir çay 'tavşan kanı' denen koyu kızıl renkte olur.",
                    "The tulip glass shows off the colour; good Turkish tea is a deep red called 'rabbit's blood'.",
                    "Das tulpenförmige Glas zeigt die Farbe; guter Tee hat ein tiefes Rot, 'Hasenblut' genannt.",
                    "Armudu stəkan çayın rəngini göstərir; yaxşı çay 'dovşan qanı' deyilən tünd qırmızı olur." },
            new[] { "Demlik kaynayan suyun buharıyla ısıtılır; çay genelde 10-15 dakika demlenir.",
                    "The teapot is warmed by the steam of the boiling water; the tea usually brews for 10-15 minutes.",
                    "Die Kanne wird vom Dampf des kochenden Wassers erwärmt; der Tee zieht meist 10-15 Minuten.",
                    "Dəmlik qaynayan suyun buxarı ilə qızdırılır; çay adətən 10-15 dəqiqə dəmlənir." },
            new[] { "Çay ocakları iş hanlarının ve çarşıların kalbidir: tepsiyle dükkân dükkân çay taşınır.",
                    "Tea houses are the heart of offices and bazaars: tea is carried shop to shop on a tray.",
                    "Teestuben sind das Herz von Basaren: Der Tee wird auf Tabletts von Laden zu Laden getragen.",
                    "Çay ocaqları bazarların ürəyidir: çay sinidə dükan-dükan daşınır." },
            new[] { "'Açık mı, demli mi?' sorusu, çayın demi ile sıcak suyun oranını sorar.",
                    "'Light or strong?' asks how much brew and how much hot water goes into the glass.",
                    "'Hell oder stark?' fragt, wie viel Sud und wie viel heißes Wasser ins Glas kommt.",
                    "'Açıq, yoxsa tünd?' sualı dəmlə isti suyun nisbətini soruşur." },
            new[] { "Çay genelde kesme şekerle içilir; şekeri ağızda tutup çayı üstünden içmeye 'kıtlama' denir.",
                    "Tea is often taken with sugar cubes; holding the cube in your mouth while sipping is called 'kıtlama'.",
                    "Tee wird oft mit Würfelzucker getrunken; den Würfel im Mund zu halten heißt 'kıtlama'.",
                    "Çay çox vaxt qənd ilə içilir; qəndi ağızda saxlayıb çay içməyə 'qırtlama' deyilir." },
            new[] { "Türkiye, kişi başına en çok çay içilen ülkelerden biridir.",
                    "Turkey is one of the countries that drinks the most tea per person.",
                    "Die Türkei gehört zu den Ländern mit dem höchsten Teeverbrauch pro Kopf.",
                    "Türkiyə adambaşına ən çox çay içilən ölkələrdən biridir." },
        };

        static string Pick(string[] a) { int i = COLoc.Idx; return i < a.Length ? a[i] : a[1]; }

        public static string Name(int stop) => Pick(names[Mathf.Clamp(stop, 0, Count - 1)]);
        public static string Fact(int stop) => Pick(facts[Mathf.Clamp(stop, 0, Count - 1)]);
        // "-e/-a" hal eki (TR: Samsun'a, Rize'ye; AZ: Samsuna, Rizeyə); diger dillerde ad aynen
        public static string NameTo(int stop)
        {
            string n = Name(stop);
            if (!COLoc.Turkic || string.IsNullOrEmpty(n)) return n;
            const string vowels = "aıouAIOUeiöüEİÖÜəƏ";
            char last = '\0';
            for (int i = n.Length - 1; i >= 0; i--) if (vowels.IndexOf(n[i]) >= 0) { last = n[i]; break; }
            bool back = "aıouAIOU".IndexOf(last) >= 0;
            bool endsVowel = vowels.IndexOf(n[n.Length - 1]) >= 0;
            if (COLoc.Idx == 0) return n + "'" + (endsVowel ? "y" : "") + (back ? "a" : "e");
            return n + (endsVowel ? "y" : "") + (back ? "a" : "ə");
        }

        public static string Image(int stop) => "map_" + (Mathf.Clamp(stop, 0, Count - 1) + 1);

        public static int StartOf(int stop) => stop <= 0 ? 1 : StopEnd[stop - 1] + 1;
        public static int EndOf(int stop) => StopEnd[Mathf.Clamp(stop, 0, Count - 1)];

        // bolum hangi durakta (Usta modu dahil son duraga sayilir)
        public static int StopOf(int level)
        {
            for (int i = 0; i < Count; i++) if (level <= StopEnd[i]) return i;
            return Count - 1;
        }

        public static int CurrentStop => StopOf(Mathf.Max(1, COSave.level));
        public static int CompletedLevels => Mathf.Max(0, COSave.level - 1);

        // duraktaki ilerleme 0..1
        public static float Progress(int stop)
        {
            int a = StartOf(stop), b = EndOf(stop);
            return Mathf.Clamp01((CompletedLevels - a + 1) / (float)(b - a + 1));
        }

        public static bool Reached(int stop) => CompletedLevels >= EndOf(stop);
        public static bool Unlocked(int stop) => stop == 0 || Reached(stop - 1);
        public static bool Rewarded(int stop) => (COSave.journey & (1 << stop)) != 0;

        // bolum kazanildiktan sonra cagrilir: odulu verilmemis, ulasilmis ilk durak (yoksa -1). Odulu kaydeder.
        public static int ClaimReached()
        {
            for (int i = 0; i < Count; i++)
            {
                if (!Reached(i) || Rewarded(i)) continue;
                COSave.journey |= 1 << i;
                COSave.coins += StopBonus;
                COSave.bUndo++; COSave.bStrainer++; COSave.bGlass++; COSave.bHint++;
                COSave.Save();
                return i;
            }
            return -1;
        }
    }
}
