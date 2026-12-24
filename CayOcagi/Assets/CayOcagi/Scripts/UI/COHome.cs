using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Acilis ekrani: altin baslik, sahne ortasinda buhari tuten tavsan kani cay, altta "Oyna".
    // Oyun tahtasi bu ekran acikken gizlidir.
    public class COHome : MonoBehaviour
    {
        RectTransform root, inner, heroRt, titleRt, playRt, steamRoot, coinPill, dailyRt;
        Image dailyBadge, dailyGlow;
        Text dailyBadgeText, dailyLabel;
        Image dailyCheck, colBadge, bookBadge;
        Text colLabel, colBadgeText, bookBadgeText;
        Text sub, playText, levelText, coinText, starText;
        Image glow, divider;
        CanvasGroup group;
        float steamTimer;
        // v2.0: arka planda bulunulan duragin resmi + yolculuk karti
        RawImage cityBg;
        Text cityName, cityLevels;
        RectTransform cityFill;
        Text giftLabel, shopLabel; Image giftDot;
        Text stopLabel; Image cityThumb;
        // v2.1: Haftanin Siparisi levhasi
        Text ordTitle, ordCount; RectTransform ordFill, ordRt; Image ordDot;

        public static COHome Create(RectTransform canvasRoot, RectTransform safe)
        {
            var rt = COUI.Rect(canvasRoot, "AnaSayfa");
            COUI.Stretch(rt);
            var h = rt.gameObject.AddComponent<COHome>();
            h.root = rt;
            h.Build();
            return h;
        }

        void Build()
        {
            group = COUI.Group(gameObject);

            // v2.0: duragin resmi (ekrani kaplar) + ustte/altta okunurluk icin koyu gecis
            cityBg = new GameObject("SehirResmi", typeof(RectTransform)).AddComponent<RawImage>();
            cityBg.transform.SetParent(root, false);
            COUI.Stretch(cityBg.rectTransform);
            cityBg.raycastTarget = false;
            cityBg.enabled = false;                                    // v3.0: arkada canli 3B cay ocagi var; duragin resmi yolculuk kartinda
            var shade = new GameObject("Golgelendirme", typeof(RectTransform)).AddComponent<RawImage>();
            shade.transform.SetParent(root, false);
            COUI.Stretch(shade.rectTransform);
            shade.raycastTarget = false;
            shade.texture = ShadeTex();

            inner = COUI.Rect(root, "Guvenli");
            COUI.Stretch(inner);
            inner.gameObject.AddComponent<COSafeArea>();

            // sahne: cayin arkasinda sicak isik havuzu
            glow = COUI.Img(inner, "Isik", COArt.Get("fx_glow"), new Color(1f, 0.77f, 0.43f, 0.30f));
            COUI.Place(glow.rectTransform, new Vector2(0.5f, 0.18f), new Vector2(0, 470), new Vector2(1150, 1150));

            // buhar katmani (bardagin arkasinda degil onunde, ustten cikar)
            // secili koleksiyon bardagi ve tabagi ile cizilir (katmanli)
            heroRt = COUI.TeaCup(inner, "hero_cup", COUI.HeroSaucer);
            COUI.Place(heroRt, new Vector2(0.5f, 0.18f), new Vector2(0, 0), new Vector2(980, 856), new Vector2(0.5f, 0));
            steamRoot = COUI.Rect(inner, "Buhar");
            COUI.Place(steamRoot, new Vector2(0.5f, 0.18f), new Vector2(0, 822), new Vector2(10, 10));

            // baslik + susleme + alt baslik
            var title = COUI.Img(inner, "Baslik", COArt.Get("home_title"), Color.white);
            title.preserveAspect = true;
            titleRt = title.rectTransform;
            COUI.Place(titleRt, new Vector2(0.5f, 1), new Vector2(0, -330), new Vector2(940, 420));   // v2.0: yapay zeka logosu (cay bardakli)
            divider = COUI.Img(inner, "Susleme", COArt.Get("home_divider"), Color.white);
            divider.preserveAspect = true;
            COUI.Place(divider.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -540), new Vector2(560, 40));
            // alt baslik: manzara uzerinde okunur kalsin diye koyu yari saydam serit
            // alt baslik: logonun altinda kirmizi kumas serit
            var subBg = COUI.Img(inner, "AltBaslikZemin", COArt.RibbonRed, Color.white);
            COUI.Place(subBg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -612), new Vector2(640, 150));
            sub = COUI.Txt(inner, "", 36, new Color(1f, 0.95f, 0.82f, 1f), true);
            COUI.Place(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -598), new Vector2(900, 54));
            var sh = sub.gameObject.AddComponent<Outline>();
            sh.effectColor = new Color(0.12f, 0.05f, 0.01f, 0.8f);
            sh.effectDistance = new Vector2(2, -2);

            // oyna
            // alt duzen (alttan yukari): 4 yuvarlak dugme satiri, ustunde genis Oyna, onun ustunde yolculuk karti
            var play = COUI.Btn(inner, "Oyna", new Vector2(660, 190), COColors.Green, () => COApp.I.Play());
            playRt = (RectTransform)play.transform;
            COUI.Place(playRt, new Vector2(0.5f, 0), new Vector2(0, 500), new Vector2(660, 190));
            var face = play.transform.Find("Yuz");
            playText = COUI.Txt(face, "", 68, COColors.Cream, true);
            COUI.Place(playText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 28), new Vector2(520, 84));
            var s1 = playText.gameObject.AddComponent<Shadow>();
            s1.effectColor = new Color(0, 0, 0, 0.25f); s1.effectDistance = new Vector2(0, -3);
            levelText = COUI.Txt(face, "", 32, COColors.A(COColors.Cream, 0.88f), true);
            COUI.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(520, 46));

            // Oyna'nin solunda: Gunluk Cay
            dailyGlow = COUI.Img(inner, "GunlukIsik", COArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            COUI.Place(dailyGlow.rectTransform, new Vector2(0.5f, 0), new Vector2(-390, 250), new Vector2(290, 290));
            var daily = COUI.RoundButton(inner, "GunlukCay", "daily", 140, COColors.Cream, COColors.TeaDark, () => CODailyCard.Show());
            dailyRt = (RectTransform)daily.transform;
            COUI.Place(dailyRt, new Vector2(0.5f, 0), new Vector2(-390, 250), new Vector2(140, 140));
            dailyLabel = SideLabel(daily.transform);
            dailyBadge = COUI.Img(daily.transform.Find("Yuz"), "Durum", COArt.Pill, COColors.Gold);
            COUI.Place(dailyBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 4), new Vector2(124, 50));
            dailyBadgeText = COUI.Txt(dailyBadge.transform, "", 26, COColors.Ink, true);
            COUI.Stretch(dailyBadgeText.rectTransform, 0, 2, 0, 0);
            dailyCheck = COUI.Icon(dailyBadge.transform, "check", new Vector2(34, 34), COColors.Cream);

            // Oyna'nin saginda: Koleksiyon
            var col = COUI.RoundButton(inner, "Koleksiyon", "collection", 140, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenCollection());
            COUI.Place((RectTransform)col.transform, new Vector2(0.5f, 0), new Vector2(390, 250), new Vector2(140, 140));
            colLabel = SideLabel(col.transform);
            colBadgeText = COUI.Badge(col.transform.Find("Yuz"), COColors.Tea, COColors.Cream, out colBadge);

            // ust: ayarlar ve seker
            var set = COUI.RoundButton(inner, "Ayarlar", "settings", 116, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenSettings(false));
            COUI.Place((RectTransform)set.transform, new Vector2(0, 1), new Vector2(96, -92), new Vector2(116, 116));
            // bolum haritasi ve rozetler
            var map = COUI.RoundButton(inner, "Bolumler", "map", 116, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenMap());
            COUI.Place((RectTransform)map.transform, new Vector2(0, 1), new Vector2(232, -92), new Vector2(116, 116));
            var tro = COUI.RoundButton(inner, "Rozetler", "trophy", 116, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenAchievements());
            COUI.Place((RectTransform)tro.transform, new Vector2(0, 1), new Vector2(368, -92), new Vector2(116, 116));
            // v1.2: Cay Defteri (okunmamis sayfa sayisi rozetle)
            var book = COUI.RoundButton(inner, "CayDefteri", "book", 116, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenBook());
            COUI.Place((RectTransform)book.transform, new Vector2(0, 1), new Vector2(504, -92), new Vector2(116, 116));
            bookBadgeText = COUI.Badge(book.transform.Find("Yuz"), COColors.Green, COColors.Cream, out bookBadge);
            var coin = COUI.Img(inner, "Seker", COArt.Pill, COColors.A(COColors.Cream, 0.96f));
            coinPill = coin.rectTransform;
            COUI.Place(coinPill, new Vector2(1, 1), new Vector2(-150, -92), new Vector2(230, 96));
            var cb = COUI.Img(coin.transform, "Cerceve", COArt.PillBorder, COColors.A(COColors.Gold, 0.7f));
            COUI.Stretch(cb.rectTransform);
            var ci = COUI.Icon(coin.transform, "sugar", new Vector2(76, 76), Color.white);
            COUI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(46, 2), new Vector2(76, 76));
            coinText = COUI.Txt(coin.transform, "0", 44, COColors.Ink, true);
            COUI.Stretch(coinText.rectTransform, 80, 2, 14, 0);

            // toplam yildiz (sekerin solunda)
            var star = COUI.Img(inner, "Yildiz", COArt.Pill, COColors.A(COColors.Cream, 0.96f));
            COUI.Place(star.rectTransform, new Vector2(1, 1), new Vector2(-395, -92), new Vector2(210, 96));
            var sb = COUI.Img(star.transform, "Cerceve", COArt.PillBorder, COColors.A(COColors.Gold, 0.7f));
            COUI.Stretch(sb.rectTransform);
            var si = COUI.Icon(star.transform, "star", new Vector2(62, 62), COColors.Gold);
            COUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(46, 3), new Vector2(62, 62));
            starText = COUI.Txt(star.transform, "0", 44, COColors.Ink, true);
            COUI.Stretch(starText.rectTransform, 76, 2, 14, 0);

            // v2.0: hediye takvimi (sol) ve carsi (sag), alt dugmelerin ustunde
            var gift = COUI.RoundButton(inner, "Hediye", "gift", 140, COColors.Cream, COColors.TeaDark, () => { if (COApp.I.ModalCount() == 0) COGift.Show(); });
            COUI.Place((RectTransform)gift.transform, new Vector2(0.5f, 0), new Vector2(-130, 250), new Vector2(140, 140));
            giftLabel = SideLabel(gift.transform);
            giftDot = COUI.Img(gift.transform.Find("Yuz"), "Nokta", COArt.Circle, COColors.Tea);
            COUI.Place(giftDot.rectTransform, new Vector2(1, 1), new Vector2(-14, -14), new Vector2(40, 40));
            var shop = COUI.RoundButton(inner, "Carsi", "shop", 140, COColors.Cream, COColors.TeaDark, () => { if (COApp.I.ModalCount() == 0) COShop.Show(); });
            COUI.Place((RectTransform)shop.transform, new Vector2(0.5f, 0), new Vector2(130, 250), new Vector2(140, 140));
            shopLabel = SideLabel(shop.transform);

            // v3.0: "Sira Bende" (acilmis ve oynanmamis ozel bolum varsa, sagda semaverin ustunde)
            var sb3 = COUI.RoundButton(inner, "SiraBende", "sira", 150, COColors.Cream, COColors.TeaDark, () => { int k = COLevels.SiraBekleyen; if (k > 0 && COApp.I.ModalCount() == 0) COSiraKart.Show(k, () => COApp.I.PlaySira(k), null); });
            siraRt = (RectTransform)sb3.transform; COUI.Place(siraRt, new Vector2(1, 1), new Vector2(-122, -742), new Vector2(150, 150)); siraLabel = SideLabel(sb3.transform); siraBadgeText = COUI.Badge(sb3.transform.Find("Yuz"), COColors.Tea, COColors.Cream, out siraBadge); sb3.gameObject.AddComponent<COMapPulse>();

            // v2.0: eski cay sahnesi yerine sehir resmi; ortada yolculuk karti
            heroRt.gameObject.SetActive(false);
            glow.gameObject.SetActive(false);
            steamRoot.gameObject.SetActive(false);
            // yolculuk karti: ceviz levha, solda sehir madalyonu, ortada durak + ilerleme, sagda "haritaya git"
            var jrt = COUI.Rect(inner, "YolculukKarti");
            COUI.Place(jrt, new Vector2(0.5f, 0), new Vector2(0, 790), new Vector2(900, 236));
            var jsh = COUI.Img(jrt, "Golge", COArt.Shadow, new Color(0, 0, 0, 0.45f));
            COUI.Stretch(jsh.rectTransform, -30, -44, -30, -18);
            var jc = COUI.Img(jrt, "Levha", COArt.Get("ui_plaque", 56f), Color.white, true);
            COUI.Stretch(jc.rectTransform);
            var jb = jrt.gameObject.AddComponent<Button>();
            jb.targetGraphic = jc;
            jb.transition = Selectable.Transition.None;
            jb.onClick.AddListener(() => { StartCoroutine(COAnim.Punch(jrt, 0.06f)); COApp.I.OpenMap(); });
            // sehir madalyonu
            var med = COUI.Img(jc.transform, "Madalyon", COArt.Circle, COColors.Night);
            COUI.Place(med.rectTransform, new Vector2(0, 0.5f), new Vector2(128, 4), new Vector2(178, 178));
            med.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            cityThumb = COUI.Img(med.transform, "Sehir", COArt.Px, Color.white);
            COUI.Stretch(cityThumb.rectTransform);
            cityThumb.preserveAspect = false;
            var mring = COUI.Img(jc.transform, "Halka", COArt.Get("portrait_ring"), Color.white);
            mring.preserveAspect = true;
            COUI.Place(mring.rectTransform, new Vector2(0, 0.5f), new Vector2(128, 4), new Vector2(214, 214));
            stopLabel = COUI.Txt(jc.transform, "", 26, new Color(0.98f, 0.82f, 0.48f), true, TextAnchor.MiddleLeft);
            COUI.Place(stopLabel.rectTransform, new Vector2(0, 1), new Vector2(248, -40), new Vector2(480, 36), new Vector2(0, 1));
            cityName = COUI.Txt(jc.transform, "", 56, COColors.Cream, true, TextAnchor.MiddleLeft);
            COUI.Place(cityName.rectTransform, new Vector2(0, 1), new Vector2(248, -72), new Vector2(480, 70), new Vector2(0, 1));
            var cno = cityName.gameObject.AddComponent<Shadow>();
            cno.effectColor = new Color(0, 0, 0, 0.5f); cno.effectDistance = new Vector2(0, -3);
            var bar = COUI.Img(jc.transform, "Cubuk", COArt.Pill, new Color(0.10f, 0.05f, 0.03f, 0.75f));
            COUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(248, 38), new Vector2(470, 48), new Vector2(0, 0));
            var fill = COUI.Img(bar.transform, "Dolu", COArt.Pill, COColors.Gold);
            cityFill = fill.rectTransform;
            cityFill.anchorMin = Vector2.zero; cityFill.anchorMax = new Vector2(0.1f, 1);
            cityFill.offsetMin = new Vector2(4, 4); cityFill.offsetMax = new Vector2(-4, -4);
            cityLevels = COUI.Txt(bar.transform, "", 28, COColors.Cream, true);
            COUI.Stretch(cityLevels.rectTransform, 0, 2, 0, 0);
            var clo = cityLevels.gameObject.AddComponent<Outline>();
            clo.effectColor = new Color(0.1f, 0.04f, 0.01f, 0.8f); clo.effectDistance = new Vector2(2, -2);
            // sag: harita dugmesi (altin daire + ok)
            var go = COUI.Img(jc.transform, "Git", COArt.Circle, COColors.Gold);
            COUI.Place(go.rectTransform, new Vector2(1, 0.5f), new Vector2(-84, 4), new Vector2(104, 104));
            COUI.Stretch(COUI.Img(go.transform, "H", COArt.Ring, COColors.GoldDark).rectTransform);
            var gi = COUI.Icon(go.transform, "map", new Vector2(62, 62), Color.white);
            gi.rectTransform.anchoredPosition = new Vector2(0, 2);
            BuildOrder();
            susLeke = COUI.Img(inner, "SusGolge", COArt.Leke, new Color(0.06f, 0.02f, 0.01f, 0.55f));
            susImg = COUI.Img(inner, "Sus", COArt.Px, Color.white);

            Refresh();
        }

        // secili masa susu (koleksiyon) ustteki levhanin kenarinda durur
        Image susImg, susLeke;
        void RefreshSus()
        {
            string s = COCollection.DecorSprite;
            var sp = string.IsNullOrEmpty(s) ? null : COArt.Get(s, 0, new Vector2(0.5f, 0.03f), 200f);
            susImg.gameObject.SetActive(false); susLeke.gameObject.SetActive(false); return;      // v3.0: secilen sus 3B tezgahta duruyor
#pragma warning disable 0162
            susImg.sprite = sp;
            float k = Mathf.Min(200f / sp.rect.width, 172f / sp.rect.height), ust = ordRt.gameObject.activeSelf ? 1004 + 82 : 790 + 118;
            COUI.Place(susImg.rectTransform, new Vector2(0.5f, 0), new Vector2(330, ust - 12), new Vector2(sp.rect.width * k, sp.rect.height * k), new Vector2(0.5f, 0));
            float gen = Mathf.Min(sp.rect.width, sp.rect.height * 0.9f) * k * 1.15f;
            COUI.Place(susLeke.rectTransform, new Vector2(0.5f, 0), new Vector2(330, ust - 6), new Vector2(gen, gen * 0.17f));
#pragma warning restore 0162
        }

        // v2.1: yolculuk kartinin ustunde ince levha: semaver + "Haftanin Siparisi" + ilerleme
        void BuildOrder()
        {
            ordRt = COUI.Rect(inner, "SiparisKarti");
            COUI.Place(ordRt, new Vector2(0.5f, 0), new Vector2(0, 1004), new Vector2(900, 164));
            var sh = COUI.Img(ordRt, "Golge", COArt.Shadow, new Color(0, 0, 0, 0.40f));
            COUI.Stretch(sh.rectTransform, -26, -36, -26, -14);
            var lv = COUI.Img(ordRt, "Levha", COArt.Get("ui_plaque", 56f), Color.white, true);
            COUI.Stretch(lv.rectTransform);
            var b = ordRt.gameObject.AddComponent<Button>();
            b.targetGraphic = lv; b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => { if (COApp.I.ModalCount() > 0) return; StartCoroutine(COAnim.Punch(ordRt, 0.06f)); COOrderPanel.Show(); });
            var ic = COUI.Icon(lv.transform, "samovar", new Vector2(100, 100), Color.white);
            COUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(128, 4), new Vector2(100, 100));
            ordTitle = COUI.Fit(COUI.Txt(lv.transform, "", 34, COColors.Cream, true, TextAnchor.MiddleLeft), 22);
            COUI.Place(ordTitle.rectTransform, new Vector2(0, 1), new Vector2(248, -57), new Vector2(470, 46), new Vector2(0, 0.5f));
            var bar = COUI.Img(lv.transform, "Cubuk", COArt.Pill, new Color(0.10f, 0.05f, 0.03f, 0.75f));
            COUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(248, 41), new Vector2(470, 38), new Vector2(0, 0));
            var fill = COUI.Img(bar.transform, "Dolu", COArt.Pill, COColors.Green);
            ordFill = fill.rectTransform;
            ordFill.anchorMin = Vector2.zero; ordFill.anchorMax = new Vector2(0.1f, 1);
            ordFill.offsetMin = new Vector2(4, 4); ordFill.offsetMax = new Vector2(-4, -4);
            ordCount = COUI.Txt(bar.transform, "", 26, COColors.Cream, true);
            COUI.Stretch(ordCount.rectTransform, 0, 2, 0, 0);
            var ol = ordCount.gameObject.AddComponent<Outline>();
            ol.effectColor = new Color(0.1f, 0.04f, 0.01f, 0.8f); ol.effectDistance = new Vector2(2, -2);
            var go = COUI.Img(lv.transform, "Git", COArt.Circle, COColors.Gold);
            COUI.Place(go.rectTransform, new Vector2(1, 0.5f), new Vector2(-84, 2), new Vector2(84, 84));
            COUI.Stretch(COUI.Img(go.transform, "H", COArt.Ring, COColors.GoldDark).rectTransform);
            var gi = COUI.Icon(go.transform, "sugar", new Vector2(54, 54), Color.white);
            gi.rectTransform.anchoredPosition = new Vector2(0, 1);
            ordDot = COUI.Img(go.transform, "Nokta", COArt.Circle, COColors.Tea);
            COUI.Place(ordDot.rectTransform, new Vector2(1, 1), new Vector2(-6, -6), new Vector2(34, 34));
        }

        void RefreshOrder()
        {
            // ilk bolumlerde yeni oyuncunun kafasi karismasin
            bool var = COSave.level >= 6;
            ordRt.gameObject.SetActive(var);
            if (!var) return;
            ordTitle.text = COLoc2.T("ord.title");
            int h = COOrder.Have, n = Mathf.Max(1, COOrder.Need);
            ordCount.text = COOrder.BonusClaimed ? COLoc.T("daily.done") : h + " / " + n;
            ordFill.anchorMax = new Vector2(Mathf.Max(0.08f, Mathf.Clamp01((float)h / n)), 1);
            ordFill.GetComponent<Image>().enabled = h > 0;
            ordDot.gameObject.SetActive(COOrder.AnyClaimable || (COOrder.AllClaimed && !COOrder.BonusClaimed));
        }

        // ust %28 ve alt %30 koyu, orta acik dikey gecis
        static Texture2D shadeTex;
        static Texture2D ShadeTex()
        {
            if (shadeTex != null) return shadeTex;
            const int H = 256;
            shadeTex = new Texture2D(1, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < H; y++)
            {
                float v = y / (H - 1f);                                   // 0 = alt, 1 = ust
                float a = Mathf.Max(Mathf.SmoothStep(0f, 1f, (0.46f - v) / 0.34f) * 0.62f, Mathf.Clamp01((v - 0.74f) / 0.26f) * 0.46f);
                shadeTex.SetPixel(0, y, new Color(0.07f, 0.035f, 0.015f, a));
            }
            shadeTex.Apply();
            return shadeTex;
        }

        Vector2 lastRootSize;

        // sehir resmini ekrani kaplayacak sekilde kirp (ekran boyutu ilk karede henuz bilinmeyebilir: Update'te de bakilir)
        void FitCity()
        {
            var sz = root.rect.size;
            if (cityBg.texture == null || sz.x < 1f || sz.y < 1f) return;
            lastRootSize = sz;
            float a = sz.x / sz.y, ta = (float)cityBg.texture.width / cityBg.texture.height;
            cityBg.uvRect = a < ta ? new Rect(0.5f - a / ta * 0.5f, 0, a / ta, 1) : new Rect(0, 0.5f - ta / a * 0.5f, 1, ta / a);
        }

        void RefreshCity()
        {
            int stop = COJourney.CurrentStop;
            var spr = COArt.Get(COJourney.Image(stop));
            if (spr != null) { cityBg.texture = spr.texture; FitCity(); }
            cityName.text = COJourney.Name(stop);
            if (spr != null) { cityThumb.sprite = spr; cityThumb.preserveAspect = false; FitThumb(spr); }
            int a0 = COJourney.StartOf(stop), b0 = COJourney.EndOf(stop);
            int doneHere = Mathf.Clamp(COJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1);
            stopLabel.text = COLoc2.F("home.stop", stop + 1, COJourney.Count) + "  ·  " + COLoc2.F("map.range", a0, b0);
            cityLevels.text = doneHere + " / " + (b0 - a0 + 1);
            cityFill.anchorMax = new Vector2(Mathf.Max(0.08f, COJourney.Progress(stop)), 1);
        }

        // sehir resmini madalyonda kare kirp (dikey resim: ortadan kare)
        void FitThumb(Sprite spr)
        {
            var rt = cityThumb.rectTransform;
            float ar = spr.rect.width / spr.rect.height;
            float d = 178f;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = ar < 1 ? new Vector2(d, d / ar) : new Vector2(d * ar, d);
            rt.anchoredPosition = new Vector2(0, ar < 1 ? -d * 0.15f : 0);
        }

        Text SideLabel(Transform parent)
        {
            var t = COUI.Txt(parent, "", 30, COColors.Cream, true);
            COUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -32), new Vector2(260, 44));
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.12f, 0.06f, 0.03f, 0.75f);
            o.effectDistance = new Vector2(2, -2);
            var s2 = t.gameObject.AddComponent<Shadow>();
            s2.effectColor = new Color(0, 0, 0, 0.45f);
            s2.effectDistance = new Vector2(0, -4);
            return t;
        }

        RectTransform siraRt; Text siraLabel, siraBadgeText; Image siraBadge;
        public void Refresh()
        {
            COUI.RefreshTeaCup(heroRt);
            RefreshCity();
            RefreshOrder(); RefreshSus();
            int bek = COLevels.SiraBekleyen; siraRt.gameObject.SetActive(bek > 0); if (bek > 0) { siraLabel.text = COLoc2.T("sira.t"); int say = 0; for (int k = 1; k <= COLevels.SiraAcik; k++) if (COSave.SiraYildiz(k) == 0) say++; siraBadge.gameObject.SetActive(say > 0); siraBadgeText.text = say.ToString(); }
            giftLabel.text = COLoc2.T("home.gift");
            shopLabel.text = COLoc2.T("home.shop");
            giftDot.gameObject.SetActive(COGift.Ready);
            colLabel.text = COLoc.T("col.btn");
            int nc = COCollection.NewCount();
            colBadge.gameObject.SetActive(nc > 0);
            colBadgeText.text = nc.ToString();
            int nb = COTeaBook.UnseenCount();
            bookBadge.gameObject.SetActive(nb > 0);
            bookBadgeText.text = nb.ToString();
            bool dd = COSave.DailyDoneToday;
            dailyLabel.text = COLoc.T("daily.btn");
            dailyBadge.color = dd ? COColors.Green : COColors.Gold;
            dailyBadgeText.text = dd ? "" : COLoc.T("daily.ready");
            dailyCheck.gameObject.SetActive(dd);
            dailyBadge.rectTransform.sizeDelta = dd ? new Vector2(64, 50) : new Vector2(Mathf.Max(110, dailyBadgeText.preferredWidth + 36), 50);
            string s = COLoc.T("app.sub");
            if (COLoc.Turkic) s = s.Replace('i', 'İ').Replace('ı', 'I');   // Turkce/Azerice buyuk harf
            sub.text = Spaced(s.ToUpperInvariant());
            var subBg = sub.transform.parent.Find("AltBaslikZemin") as RectTransform;
            if (subBg != null)
            {
                float w = Mathf.Clamp(sub.preferredWidth + 320, 600, 960), h = Mathf.Min(150, w * 0.24f);
                subBg.sizeDelta = new Vector2(w, h);
                // kumas bandi gorselin ust kisminda: bant ortasi yazinin ortasina gelsin
                subBg.anchoredPosition = new Vector2(0, sub.rectTransform.anchoredPosition.y - h * 0.18f);
            }
            playText.text = COLoc.T("home.play");
            int n = COSave.level;
            levelText.text = COLevels.IsMaster(n) ? COLoc.F("master", n - COLevels.Count) : COLoc.F("level", n);
            coinText.text = COSave.coins.ToString();
            starText.text = COSave.TotalStars().ToString();
        }

        // harf araligi (legacy Text'te yok): harfler arasina ince bosluk
        static string Spaced(string s)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var ch in s)
            {
                sb.Append(ch);
                sb.Append(ch == ' ' ? "  " : " ");
            }
            return sb.ToString().TrimEnd();
        }

        // 3.0 kisa ekran (tablet, eski telefon, tarayici): logo kuculur, alt baslik gizlenir, tezgah kartlarin ustune cikar; musteriler hep gorunur
        int hizW = -1, hizH = -1; float hizU = -1; bool hizOrd;
        void Hizala(bool zorla)
        {
            bool o = ordRt.gameObject.activeSelf; if (!zorla && hizW == Screen.width && hizH == Screen.height && hizOrd == o && hizU == COKenar.Ust) return; hizU = COKenar.Ust; hizW = Screen.width; hizH = Screen.height; hizOrd = o;
            Canvas.ForceUpdateCanvases(); bool kisa = inner.rect.height < 2060f; titleRt.localScale = Vector3.one * (kisa ? .72f : 1f); titleRt.anchoredPosition = new Vector2(0, kisa ? -286 : -330); divider.gameObject.SetActive(!kisa); sub.gameObject.SetActive(!kisa); var z = inner.Find("AltBaslikZemin"); if (z) z.gameObject.SetActive(!kisa); siraRt.anchoredPosition = kisa ? new Vector2(-112, -372) : new Vector2(-122, -742);
            var k = new Vector3[4]; (o ? ordRt : (RectTransform)inner.Find("YolculukKarti")).GetWorldCorners(k); CODunya.I.EvTez = Mathf.Max(.442f, (k[1].y - 53f * inner.lossyScale.y) / Mathf.Max(1, Screen.height));
        }

        void Update()
        {
            Hizala(false);
            if (group.alpha < 0.05f) return;
            if (root.rect.size != lastRootSize) FitCity();
            // nefes alan isik
            float k = 0.27f + 0.05f * Mathf.Sin(COTime.T * 1.3f);
            glow.color = new Color(1f, 0.77f, 0.43f, k);
            // gunun cayi hazirsa butonun arkasinda yumusak altin nabiz
            float dk = COSave.DailyDoneToday ? 0f : 0.25f + 0.2f * Mathf.Sin(COTime.T * 2.4f);
            dailyGlow.color = new Color(1f, 0.8f, 0.4f, dk);
            // buhar (v2.0: cay sahnesi gizliyse yok)
            steamTimer -= COTime.Dt;
            if (steamTimer <= 0f && steamRoot.gameObject.activeInHierarchy)
            {
                steamTimer = Random.Range(0.45f, 0.8f);
                StartCoroutine(Wisp());
            }
        }

        IEnumerator Wisp()
        {
            var w = COUI.Img(steamRoot, "Tutam", COArt.Get("fx_wisp"), new Color(1, 1, 1, 0));
            var rt = w.rectTransform;
            rt.pivot = new Vector2(0.5f, 0f);
            float x0 = Random.Range(-80f, 80f);
            float sway = Random.Range(18f, 40f) * (Random.value < 0.5f ? -1 : 1);
            float s0 = Random.Range(0.55f, 0.8f), s1 = s0 * Random.Range(1.3f, 1.6f);
            // buhar alt basliga ulasmadan sonsun (genis ekranlarda alan daha az)
            float scale = Mathf.Max(0.001f, inner.lossyScale.y);
            float subBottom = sub.rectTransform.position.y / scale - 40f;
            float avail = subBottom - steamRoot.position.y / scale;
            float rise = Mathf.Clamp(Mathf.Min(Random.Range(220f, 320f), avail * 0.4f), 60f, 320f);
            s1 = Mathf.Clamp((avail + 40f - rise) / 480f, 0.3f, s1);
            s0 = Mathf.Min(s0, s1);
            float dur = Random.Range(2.6f, 3.4f);
            bool flip = Random.value < 0.5f;
            rt.sizeDelta = new Vector2(160, 480);
            yield return COAnim.Run(dur, t =>
            {
                if (rt == null) return;
                float e = COAnim.OutCubic(t);
                rt.anchoredPosition = new Vector2(x0 + Mathf.Sin(t * Mathf.PI * 1.4f) * sway, -40f + e * rise);
                float s = Mathf.Lerp(s0, s1, t);
                rt.localScale = new Vector3(flip ? -s : s, s, 1);
                float a = Mathf.Clamp01(t / 0.25f) * Mathf.Clamp01((1f - t) / 0.5f) * 0.55f;
                w.color = new Color(1, 1, 1, a);
            });
            if (w != null) Destroy(w.gameObject);
        }

        public bool IsOpen => gameObject.activeSelf && group.alpha > 0.01f;

        public void Show(bool animate)
        {
            Refresh();
            gameObject.SetActive(true); Hizala(true);
            group.blocksRaycasts = true;
            StopAllCoroutines();
            foreach (Transform c in steamRoot) Destroy(c.gameObject);
            if (!animate) { group.alpha = 1; return; }
            StartCoroutine(Enter());
        }

        IEnumerator Enter()
        {
            group.alpha = 0;
            Vector2 hp = heroRt.anchoredPosition, tp = titleRt.anchoredPosition, pp = playRt.anchoredPosition;
            yield return COAnim.Run(0.55f, t =>
            {
                float e = COAnim.OutCubic(t);
                group.alpha = Mathf.Clamp01(t * 2.2f);
                heroRt.anchoredPosition = hp + new Vector2(0, -60f * (1 - e));
                titleRt.anchoredPosition = tp + new Vector2(0, 40f * (1 - e));
                playRt.anchoredPosition = pp + new Vector2(0, -80f * (1 - COAnim.OutBack(t)));
            });
            heroRt.anchoredPosition = hp; titleRt.anchoredPosition = tp; playRt.anchoredPosition = pp;
        }

        public void Hide()
        {
            group.blocksRaycasts = false;
            StopAllCoroutines();
            StartCoroutine(HideRoutine());
        }

        IEnumerator HideRoutine()
        {
            float a0 = group.alpha;
            yield return COAnim.Run(0.3f, t => group.alpha = Mathf.Lerp(a0, 0f, COAnim.OutCubic(t)));
            foreach (Transform c in steamRoot) Destroy(c.gameObject);
            gameObject.SetActive(false);
        }
    }
}
