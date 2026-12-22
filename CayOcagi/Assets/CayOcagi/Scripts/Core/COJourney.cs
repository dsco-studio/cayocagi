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
            new[] { "Rize", "Rize", "Rize", "Rize", "Rize", "Rize", "Rize", "Rize" },
            new[] { "Trabzon", "Trabzon", "Trabzon", "Trabzon", "Trebisonda", "Trabzon", "Trebisonda", "Trebizonda" },
            new[] { "Samsun", "Samsun", "Samsun", "Samsun", "Samsun", "Samsun", "Samsun", "Samsun" },
            new[] { "Amasya", "Amasya", "Amasya", "Amasya", "Amasya", "Amasya", "Amasya", "Amasya" },
            new[] { "Ankara", "Ankara", "Ankara", "Ankara", "Ankara", "Ankara", "Ankara", "Ancara" },
            new[] { "Eskişehir", "Eskişehir", "Eskişehir", "Eskişehir", "Eskişehir", "Eskişehir", "Eskişehir", "Eskişehir" },
            new[] { "Bursa", "Bursa", "Bursa", "Bursa", "Bursa", "Bursa", "Bursa", "Bursa" },
            new[] { "İstanbul", "Istanbul", "Istanbul", "İstanbul", "Estambul", "Istanbul", "Istanbul", "Istambul" },
        };

        // durak basina kisa, dogru bir cay bilgisi (durak kartinda ve Cay Defteri'nde)
        static readonly string[][] facts =
        {
            new[] { "Türkiye'de çay tarımı 1940'lardan beri Rize'nin yamaçlarında yapılır; ilk hasat genelde mayıs ayında başlar.",
                    "Tea has been grown on Rize's slopes since the 1940s; the first harvest usually starts in May.",
                    "Seit den 1940er-Jahren wird an den Hängen von Rize Tee angebaut; die erste Ernte beginnt meist im Mai.",
                    "Türkiyədə çay 1940-cı illərdən bəri Rizənin yamaclarında becərilir; ilk yığım adətən mayda başlayır.",
                    "El té se cultiva en las laderas de Rize desde los años 40; la primera cosecha suele empezar en mayo.",
                    "On cultive le thé sur les pentes de Rize depuis les années 1940 ; la première récolte débute souvent en mai.",
                    "Il tè si coltiva sui pendii di Rize dagli anni '40; il primo raccolto inizia di solito a maggio.",
                    "O chá é cultivado nas encostas de Rize desde os anos 1940; a primeira colheita costuma começar em maio." },
            new[] { "Karadeniz'de çay demlenirken çaydanlığın altta kaynayan suyu, üstte demi tutar: iki katlı demlik buradan gelir.",
                    "On the Black Sea coast the double teapot keeps water boiling below and the brew warm on top.",
                    "An der Schwarzmeerküste kocht unten das Wasser, oben zieht der Tee: daher die doppelte Kanne.",
                    "Qara dəniz sahilində qoşa çaydanın altında su qaynayır, üstündə dəm saxlanılır.",
                    "En la costa del mar Negro, la tetera doble hierve el agua abajo y guarda el té caliente arriba.",
                    "Sur la mer Noire, la théière double fait bouillir l'eau en bas et garde le thé au chaud en haut.",
                    "Sul Mar Nero la teiera doppia bolle l'acqua sotto e tiene in caldo il tè sopra.",
                    "Na costa do Mar Negro, o bule duplo ferve a água embaixo e mantém o chá quente em cima." },
            new[] { "İnce belli bardak çayın rengini gösterir; iyi bir çay 'tavşan kanı' denen koyu kızıl renkte olur.",
                    "The tulip glass shows off the colour; good Turkish tea is a deep red called 'rabbit's blood'.",
                    "Das tulpenförmige Glas zeigt die Farbe; guter Tee hat ein tiefes Rot, 'Hasenblut' genannt.",
                    "Armudu stəkan çayın rəngini göstərir; yaxşı çay 'dovşan qanı' deyilən tünd qırmızı olur.",
                    "El vaso tulipán luce el color; el buen té turco es de un rojo intenso llamado 'sangre de conejo'.",
                    "Le verre tulipe montre la couleur ; un bon thé turc est d'un rouge profond dit « sang de lapin ».",
                    "Il bicchiere a tulipano mostra il colore; il buon tè turco è di un rosso detto 'sangue di coniglio'.",
                    "O copo tulipa mostra a cor; o bom chá turco tem um vermelho profundo chamado 'sangue de coelho'." },
            new[] { "Demlik kaynayan suyun buharıyla ısıtılır; çay genelde 10-15 dakika demlenir.",
                    "The teapot is warmed by the steam of the boiling water; the tea usually brews for 10-15 minutes.",
                    "Die Kanne wird vom Dampf des kochenden Wassers erwärmt; der Tee zieht meist 10-15 Minuten.",
                    "Dəmlik qaynayan suyun buxarı ilə qızdırılır; çay adətən 10-15 dəqiqə dəmlənir.",
                    "El vapor del agua hirviendo calienta la tetera; el té suele reposar de 10 a 15 minutos.",
                    "La vapeur de l'eau bouillante chauffe la théière ; le thé infuse en général 10 à 15 minutes.",
                    "Il vapore dell'acqua bollente scalda la teiera; il tè di solito riposa 10-15 minuti.",
                    "O vapor da água fervente aquece o bule; o chá costuma descansar de 10 a 15 minutos." },
            new[] { "Çay ocakları iş hanlarının ve çarşıların kalbidir: tepsiyle dükkân dükkân çay taşınır.",
                    "Tea houses are the heart of offices and bazaars: tea is carried shop to shop on a tray.",
                    "Teestuben sind das Herz von Basaren: Der Tee wird auf Tabletts von Laden zu Laden getragen.",
                    "Çay ocaqları bazarların ürəyidir: çay sinidə dükan-dükan daşınır.",
                    "Las casas de té son el corazón de los bazares: el té va de tienda en tienda en una bandeja.",
                    "Les salons de thé sont le cœur des bazars : le thé va de boutique en boutique sur un plateau.",
                    "Le sale da tè sono il cuore dei bazar: il tè va di negozio in negozio su un vassoio.",
                    "As casas de chá são o coração dos bazares: o chá vai de loja em loja em uma bandeja." },
            new[] { "'Açık mı, demli mi?' sorusu, çayın demi ile sıcak suyun oranını sorar.",
                    "'Light or strong?' asks how much brew and how much hot water goes into the glass.",
                    "'Hell oder stark?' fragt, wie viel Sud und wie viel heißes Wasser ins Glas kommt.",
                    "'Açıq, yoxsa tünd?' sualı dəmlə isti suyun nisbətini soruşur.",
                    "'¿Claro o cargado?' pregunta cuánto té y cuánta agua caliente van en el vaso.",
                    "« Léger ou fort ? » : c'est la part de thé et d'eau chaude dans le verre.",
                    "'Leggero o forte?' chiede quanto infuso e quanta acqua calda vanno nel bicchiere.",
                    "'Claro ou forte?' pergunta quanto chá e quanta água quente vão no copo." },
            new[] { "Çay genelde kesme şekerle içilir; şekeri ağızda tutup çayı üstünden içmeye 'kıtlama' denir.",
                    "Tea is often taken with sugar cubes; holding the cube in your mouth while sipping is called 'kıtlama'.",
                    "Tee wird oft mit Würfelzucker getrunken; den Würfel im Mund zu halten heißt 'kıtlama'.",
                    "Çay çox vaxt qənd ilə içilir; qəndi ağızda saxlayıb çay içməyə 'qırtlama' deyilir.",
                    "El té se toma con terrones de azúcar; beberlo con el terrón en la boca se llama 'kıtlama'.",
                    "Le thé se boit avec du sucre ; le boire avec le morceau en bouche s'appelle « kıtlama ».",
                    "Il tè si beve con le zollette; berlo tenendo la zolletta in bocca si chiama 'kıtlama'.",
                    "O chá é tomado com cubos de açúcar; beber com o cubo na boca se chama 'kıtlama'." },
            new[] { "Türkiye, kişi başına en çok çay içilen ülkelerden biridir.",
                    "Turkey is one of the countries that drinks the most tea per person.",
                    "Die Türkei gehört zu den Ländern mit dem höchsten Teeverbrauch pro Kopf.",
                    "Türkiyə adambaşına ən çox çay içilən ölkələrdən biridir.",
                    "Turquía es uno de los países donde más té se bebe por persona.",
                    "La Turquie est l'un des pays où l'on boit le plus de thé par personne.",
                    "La Turchia è uno dei Paesi in cui si beve più tè a persona.",
                    "A Turquia é um dos países que mais bebem chá por pessoa." },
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
