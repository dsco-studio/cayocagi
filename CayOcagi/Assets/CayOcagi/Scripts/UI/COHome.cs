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
            COUI.Place(titleRt, new Vector2(0.5f, 1), new Vector2(0, -360), new Vector2(900, 250));
            divider = COUI.Img(inner, "Susleme", COArt.Get("home_divider"), Color.white);
            divider.preserveAspect = true;
            COUI.Place(divider.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -510), new Vector2(720, 57));
            sub = COUI.Txt(inner, "", 34, new Color(0.97f, 0.91f, 0.78f, 0.92f), true);
            COUI.Place(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -570), new Vector2(900, 50));
            var sh = sub.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.5f);
            sh.effectDistance = new Vector2(0, -3);

            // oyna
            var play = COUI.Btn(inner, "Oyna", new Vector2(560, 180), COColors.Green, () => COApp.I.Play());
            playRt = (RectTransform)play.transform;
            COUI.Place(playRt, new Vector2(0.5f, 0), new Vector2(0, 175), new Vector2(560, 180));
            var face = play.transform.Find("Yuz");
            playText = COUI.Txt(face, "", 68, COColors.Cream, true);
            COUI.Place(playText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 28), new Vector2(520, 84));
            var s1 = playText.gameObject.AddComponent<Shadow>();
            s1.effectColor = new Color(0, 0, 0, 0.25f); s1.effectDistance = new Vector2(0, -3);
            levelText = COUI.Txt(face, "", 32, COColors.A(COColors.Cream, 0.88f), true);
            COUI.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(520, 46));

            // Oyna'nin solunda: Gunluk Cay
            dailyGlow = COUI.Img(inner, "GunlukIsik", COArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            COUI.Place(dailyGlow.rectTransform, new Vector2(0.5f, 0), new Vector2(-395, 190), new Vector2(300, 300));
            var daily = COUI.RoundButton(inner, "GunlukCay", "daily", 150, COColors.Cream, COColors.TeaDark, () => CODailyCard.Show());
            dailyRt = (RectTransform)daily.transform;
            COUI.Place(dailyRt, new Vector2(0.5f, 0), new Vector2(-395, 190), new Vector2(150, 150));
            dailyLabel = SideLabel(daily.transform);
            dailyBadge = COUI.Img(daily.transform.Find("Yuz"), "Durum", COArt.Pill, COColors.Gold);
            COUI.Place(dailyBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 4), new Vector2(124, 50));
            dailyBadgeText = COUI.Txt(dailyBadge.transform, "", 26, COColors.Ink, true);
            COUI.Stretch(dailyBadgeText.rectTransform, 0, 2, 0, 0);
            dailyCheck = COUI.Icon(dailyBadge.transform, "check", new Vector2(34, 34), COColors.Cream);

            // Oyna'nin saginda: Koleksiyon
            var col = COUI.RoundButton(inner, "Koleksiyon", "collection", 150, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenCollection());
            COUI.Place((RectTransform)col.transform, new Vector2(0.5f, 0), new Vector2(395, 190), new Vector2(150, 150));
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

            Refresh();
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

        public void Refresh()
        {
            COUI.RefreshTeaCup(heroRt);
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

        void Update()
        {
            if (group.alpha < 0.05f) return;
            // nefes alan isik
            float k = 0.27f + 0.05f * Mathf.Sin(Time.unscaledTime * 1.3f);
            glow.color = new Color(1f, 0.77f, 0.43f, k);
            // gunun cayi hazirsa butonun arkasinda yumusak altin nabiz
            float dk = COSave.DailyDoneToday ? 0f : 0.25f + 0.2f * Mathf.Sin(Time.unscaledTime * 2.4f);
            dailyGlow.color = new Color(1f, 0.8f, 0.4f, dk);
            // buhar
            steamTimer -= Time.unscaledDeltaTime;
            if (steamTimer <= 0f)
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
            gameObject.SetActive(true);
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
