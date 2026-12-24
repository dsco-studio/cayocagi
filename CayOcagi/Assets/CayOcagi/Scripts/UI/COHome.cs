using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CayOcagi
{
    // Ana sayfa (3.1): ustte logo ve canli 3B tezgah; tezgahin onune zincirle asili emaye tabela (tek buyuk dugme: Oyna + yolculuk),
    // altinda uc kara tahta (Gunun Cayi, Sira Bende!, Haftanin Siparisi), en altta dolabin acik cekmeceleri (Hediye, Carsi, Koleksiyon, Defter, Rozetler).
    // Parcalar tools/art3/arayuz.py ile, 3B esyalarla ayni isikta cizilir. Olculer tuval pikselidir (telefonda genislik 1080).
    public class COHome : MonoBehaviour
    {
        const float TabelaB = 344, TahtaB = 286, DolapB = 250, Pay = 14;      // Pay: gorsellerin golge payi
        RectTransform root, inner, alt, titleRt, tabela; CanvasGroup group; Image serit; Text sub, playText, levelText, coinText, starText;

        // yolculuk (tabelanin alt seridi)
        Image cityThumb; Text cityName, cityLevels; RectTransform cityFill, bant, bar, harita, madalyon; readonly RectTransform[] sus = new RectTransform[2], zincir = new RectTransform[2], kanca = new RectTransform[2];

        class Tahta { public RectTransform kok, hap, dolu; public Image zemin, ikon, hapR, kilit; public Text ad, altAd, durum; public CanvasGroup g; public Func<int> kilitB; public Action ac; public string adK, altK; }
        class Cekmece { public RectTransform kok, on, ikon; public Image dolap, onR, rozet; public Text ad, sayi; public Func<string> adT; public Func<int> yeni; public bool acik; }
        readonly Tahta[] tahta = new Tahta[3]; readonly Cekmece[] cek = new Cekmece[5]; RectTransform kaide; CODunya.Gorunus tonG; bool giris;

        public static COHome Create(RectTransform canvasRoot, RectTransform safe)
        {
            var rt = COUI.Rect(canvasRoot, "AnaSayfa"); COUI.Stretch(rt); var h = rt.gameObject.AddComponent<COHome>(); h.root = rt; h.Build(); return h;
        }

        // ---------------- kurulum ----------------
        static Image Dilim(Transform ust, string ad, string sprite, float kenar, float carpan, Color c, bool dokun = false) { var i = COUI.Img(ust, ad, COArt.Get(sprite, kenar), c, dokun); i.pixelsPerUnitMultiplier = carpan; return i; }
        static void Golge(Text t, float y, Color c) { var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = c; s.effectDistance = new Vector2(0, y); }

        void Build()
        {
            group = COUI.Group(gameObject);
            var shade = new GameObject("Golgelendirme", typeof(RectTransform)).AddComponent<RawImage>(); shade.transform.SetParent(root, false); COUI.Stretch(shade.rectTransform); shade.raycastTarget = false; shade.texture = ShadeTex();
            inner = COUI.Rect(root, "Guvenli"); COUI.Stretch(inner); inner.gameObject.AddComponent<COSafeArea>();

            // logo + alt baslik seridi
            var title = COUI.Img(inner, "Baslik", COArt.Get("home_title"), Color.white); title.preserveAspect = true; titleRt = title.rectTransform; COUI.Place(titleRt, new Vector2(.5f, 1), new Vector2(0, -330), new Vector2(940, 420));
            serit = COUI.Img(inner, "AltBaslikZemin", COArt.RibbonRed, Color.white); COUI.Place(serit.rectTransform, new Vector2(.5f, 1), new Vector2(0, -580), new Vector2(620, 150));
            sub = COUI.Txt(inner, "", 36, new Color(1f, .95f, .82f, 1f), true); COUI.Place(sub.rectTransform, new Vector2(.5f, 1), new Vector2(0, -566), new Vector2(900, 54)); var sh = sub.gameObject.AddComponent<Outline>(); sh.effectColor = new Color(.12f, .05f, .01f, .8f); sh.effectDistance = new Vector2(2, -2);

            // ust cubuk: solda yalniz ayarlar, sagda yildiz ve seker
            var set = COUI.RoundButton(inner, "Ayarlar", "settings", 116, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenSettings(false)); COUI.Place((RectTransform)set.transform, new Vector2(0, 1), new Vector2(96, -92), new Vector2(116, 116)); COUI.Genislet(set, 12);
            coinText = Sayac("Seker", "sugar", 76, -150, 230); starText = Sayac("Yildiz", "star", 62, -395, 210);

            alt = COUI.Rect(inner, "Alt"); COUI.Place(alt, new Vector2(.5f, 0), Vector2.zero, new Vector2(1080, 1000), new Vector2(.5f, 0));
            kaide = COUI.Img(alt, "Kaide", COArt.Px, Color.white).rectTransform;             // dolap ekranin dibine kadar iner (ev cubugunun arkasi)
            for (int i = 0; i < 5; i++) cek[i] = CekmeceYap(i);
            TahtaYap(0, "GununCayi", "daily", "daily.title", null, () => 0, () => CODailyCard.Show());
            TahtaYap(1, "SiraBende", "sira", "sira.t", "sira.sub", () => COLevels.SiraAcik < 1 ? 10 : 0, SiraAc);
            TahtaYap(2, "SiparisTahtasi", "samovar", "ord.title", null, () => COSave.level < 6 ? 6 : 0, () => COOrderPanel.Show());
            TabelaYap(); Refresh();
        }

        Text Sayac(string ad, string ikon, float ik, float x, float en)
        {
            var p = COUI.Img(inner, ad, COArt.Pill, COColors.A(COColors.Cream, .96f)); COUI.Place(p.rectTransform, new Vector2(1, 1), new Vector2(x, -92), new Vector2(en, 96)); COUI.Stretch(COUI.Img(p.transform, "Cerceve", COArt.PillBorder, COColors.A(COColors.Gold, .7f)).rectTransform);
            var ic = COUI.Icon(p.transform, ikon, new Vector2(ik, ik), Color.white); COUI.Place(ic.rectTransform, new Vector2(0, .5f), new Vector2(46, 2), new Vector2(ik, ik)); var t = COUI.Txt(p.transform, "0", 44, COColors.Ink, true); COUI.Stretch(t.rectTransform, 80, 2, 14, 0); return COUI.Fit(t, 26);
        }

        // ---- emaye tabela: tamami "Oyna"; sag altta ustune igneli yuvarlak harita dugmesi ----
        void TabelaYap()
        {
            tabela = COUI.Rect(alt, "Tabela"); tabela.pivot = new Vector2(.5f, 1); tabela.anchorMin = tabela.anchorMax = new Vector2(.5f, 0);
            for (int i = 0; i < 2; i++)
            {
                var z = COUI.Img(tabela, "Zincir", COArt.Get("ev_zincir"), Color.white); z.type = Image.Type.Tiled; z.pixelsPerUnitMultiplier = 1.5f; zincir[i] = z.rectTransform; zincir[i].anchorMin = zincir[i].anchorMax = new Vector2(.5f, 1); zincir[i].pivot = new Vector2(.5f, 0);
                kanca[i] = COUI.Img(tabela, "Kanca", COArt.Get("ev_kanca"), Color.white).rectTransform; kanca[i].anchorMin = kanca[i].anchorMax = new Vector2(.5f, 1); kanca[i].sizeDelta = new Vector2(58, 58);
            }
            var b = COUI.Rect(tabela, "Oyna"); COUI.Stretch(b); var yuz = Dilim(b, "Yuz", "ev_tabela", 108, 1.5f, Color.white, true); COUI.Stretch(yuz.rectTransform, -Pay, -Pay, -Pay, -Pay); yuz.raycastPadding = Vector4.one * Pay;
            var btn = b.gameObject.AddComponent<Button>(); btn.targetGraphic = yuz; btn.transition = Selectable.Transition.None; btn.onClick.AddListener(() => { COAudio.Tap(); COHaptics.Play(COHaptics.Kind.Light); COApp.I.Play(); }); b.gameObject.AddComponent<COPress>().Target = yuz.rectTransform; var y = yuz.transform;
            var pr = COUI.Rect(y, "Parilti"); COUI.Stretch(pr, 38, 38, 38, 38); pr.gameObject.AddComponent<RectMask2D>(); pr.gameObject.AddComponent<COParilti>();
            for (int i = 0; i < 2; i++) { sus[i] = COUI.Img(y, "Sus", COArt.Get("ev_sus"), Color.white).rectTransform; COUI.Place(sus[i], new Vector2(.5f, .5f), Vector2.zero, new Vector2(150, 84)); sus[i].localScale = new Vector3(i == 0 ? 1 : -1, 1, 1); }
            playText = COUI.Txt(y, "", 118, COColors.Hex("FBF3E2"), true); COUI.Place(playText.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 72), new Vector2(430, 150)); Golge(playText, -6, COColors.Hex("0A3A22")); COUI.Fit(playText, 60);
            levelText = COUI.Txt(y, "", 46, COColors.Hex("FFE2A0"), true); COUI.Place(levelText.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -20), new Vector2(600, 62)); Golge(levelText, -3, COColors.Hex("0A3A22"));
            // yolculuk seridi: durak resmi + adi + ilerleme
            var bn = COUI.Img(y, "Yolculuk", COArt.CardBg, new Color(.02f, .10f, .06f, .62f)); bn.pixelsPerUnitMultiplier = 2f; bant = bn.rectTransform;
            var med = COUI.Img(y, "Madalyon", COArt.Circle, COColors.Night); madalyon = med.rectTransform; med.gameObject.AddComponent<Mask>().showMaskGraphic = true; cityThumb = COUI.Img(med.transform, "Sehir", COArt.Px, Color.white); cityThumb.preserveAspect = false;
            var hl = COUI.Img(y, "Halka", COArt.Get("portrait_ring"), Color.white); hl.preserveAspect = true; halka = hl.rectTransform;
            cityName = COUI.Fit(COUI.Txt(bn.transform, "", 38, COColors.Cream, true, TextAnchor.MiddleLeft), 20);
            var br = COUI.Img(bn.transform, "Cubuk", COArt.Pill, new Color(.02f, .07f, .04f, .95f)); bar = br.rectTransform; cityFill = COUI.Img(br.transform, "Dolu", COArt.Pill, COColors.Gold).rectTransform; cityFill.anchorMin = Vector2.zero; cityFill.offsetMin = new Vector2(3, 3); cityFill.offsetMax = new Vector2(-3, -3);
            cityLevels = COUI.Fit(COUI.Txt(bn.transform, "", 32, COColors.Cream, true, TextAnchor.MiddleRight), 18);
            var m = COUI.RoundButton(tabela, "Harita", "map", 112, COColors.Cream, COColors.TeaDark, () => COApp.I.OpenMap()); harita = (RectTransform)m.transform; COUI.Genislet(m, 14); var my = m.transform.Find("Yuz"); ((RectTransform)my.Find("Ikon")).sizeDelta = new Vector2(68, 68);
            var ig = COUI.Icon(my, "pin", new Vector2(58, 58), Color.white); COUI.Place(ig.rectTransform, new Vector2(.5f, .5f), new Vector2(34, 48), new Vector2(58, 58));
        }
        RectTransform halka;

        // ---- kara tahta: simge + iki satir ad + durum ----
        void TahtaYap(int i, string ad, string ikon, string adK, string altK, Func<int> kilitB, Action ac)
        {
            var t = tahta[i] = new Tahta { adK = adK, altK = altK, kilitB = kilitB, ac = ac }; t.kok = COUI.Rect(alt, ad); t.kok.anchorMin = t.kok.anchorMax = new Vector2(.5f, 0); t.g = COUI.Group(t.kok.gameObject);
            COUI.Stretch(COUI.Img(t.kok, "Golge", COArt.Shadow, new Color(.05f, .02f, .01f, .62f)).rectTransform, -24, -34, -24, -14);
            t.zemin = Dilim(t.kok, "Yuz", "ev_tahta", 70, 1.75f, Color.white, true); COUI.Stretch(t.zemin.rectTransform); var y = t.zemin.transform;
            t.ikon = COUI.Icon(y, ikon, new Vector2(124, 124), Color.white); COUI.Place(t.ikon.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 71), new Vector2(124, 124));
            t.ad = COUI.Fit(COUI.Txt(y, "", altK != null ? 36 : 34, altK != null ? COColors.Hex("FFDE96") : COColors.Cream, true), 18); t.ad.lineSpacing = .70f; if (altK != null) t.altAd = COUI.Fit(COUI.Txt(y, "", 29, COColors.Cream, true), 16);
            t.hapR = COUI.Img(y, "Durum", COArt.Pill, COColors.Gold); t.hap = t.hapR.rectTransform; var dl = COUI.Img(t.hap, "Dolu", COArt.Pill, COColors.Green); t.dolu = dl.rectTransform; t.dolu.anchorMin = Vector2.zero; t.dolu.offsetMin = new Vector2(3, 3); t.dolu.offsetMax = new Vector2(-3, -3);
            t.kilit = COUI.Icon(t.hap, "lock", new Vector2(34, 34), Color.white); COUI.Place(t.kilit.rectTransform, new Vector2(0, .5f), new Vector2(24, 1), new Vector2(34, 34)); t.durum = COUI.Fit(COUI.Txt(t.hap, "", 27, COColors.Ink, true), 15);
            var b = t.kok.gameObject.AddComponent<Button>(); b.targetGraphic = t.zemin; b.transition = Selectable.Transition.None; t.kok.gameObject.AddComponent<COPress>().Target = t.zemin.rectTransform;
            b.onClick.AddListener(() =>
            {
                if (COApp.I.ModalCount() > 0) return; COHaptics.Play(COHaptics.Kind.Light); int k = t.kilitB(); if (k > 0) { COAudio.Error(); COToast.Show(COLoc.F("book.locked", k), 1.6f); StartCoroutine(Salla(t.kok)); return; } COAudio.Tap(); t.ac();
            });
        }
        static IEnumerator Salla(RectTransform r) { if (COSave.reduceMotion) yield break; yield return COAnim.Run(.4f, t => { if (r != null) r.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * Mathf.PI * 5) * 2.2f * (1 - t)); }); if (r != null) r.localRotation = Quaternion.identity; }

        // Sira Bende!: ilk giriste kisa anlatim, sonra ozel bolumlerin listesi
        void SiraAc() { if (COSiraPanel.IlkKez) { int k = Mathf.Max(1, COLevels.SiraBekleyen); COSiraKart.Show(k, () => COApp.I.PlaySira(k), null); } else COSiraPanel.Show(); }

        // ---- cekmeceler ----
        Cekmece CekmeceYap(int i)
        {
            var c = new Cekmece(); string ad, ik; Action ac;
            switch (i)
            {
                case 0: ad = "Hediye"; ik = "gift"; c.adT = () => COLoc2.T("home.gift"); c.yeni = () => COGift.Ready ? -1 : 0; ac = () => COGift.Show(); break;
                case 1: ad = "Carsi"; ik = "shop"; c.adT = () => COLoc2.T("home.shop"); c.yeni = () => 0; ac = () => COShop.Show(); break;
                case 2: ad = "Koleksiyon"; ik = "collection"; c.adT = () => COLoc.T("col.btn"); c.yeni = COCollection.NewCount; ac = () => COApp.I.OpenCollection(); break;
                case 3: ad = "CayDefteri"; ik = "book"; c.adT = () => COLoc2.T("home.book"); c.yeni = COTeaBook.UnseenCount; ac = () => COApp.I.OpenBook(); break;
                default: ad = "Rozetler"; ik = "trophy"; c.adT = () => COLoc.T("ach.title"); c.yeni = () => 0; ac = () => COApp.I.OpenAchievements(); break;
            }
            c.kok = COUI.Rect(alt, ad); c.kok.anchorMin = c.kok.anchorMax = c.kok.pivot = new Vector2(.5f, 0); c.dolap = Dilim(c.kok, "Dolap", "ev_dolap", 40, 1.5f, Color.white, true); COUI.Stretch(c.dolap.rectTransform);
            c.ikon = COUI.Icon(c.kok, ik, new Vector2(122, 122), Color.white).rectTransform; COUI.Place(c.ikon, new Vector2(.5f, 0), new Vector2(0, 186), new Vector2(122, 122));
            c.on = COUI.Rect(c.kok, "Cekmece"); COUI.Place(c.on, new Vector2(.5f, 0), new Vector2(0, 82), new Vector2(204, 112)); c.onR = Dilim(c.on, "Yuz", "ev_cekmece", 48, 1.5f, Color.white); COUI.Stretch(c.onR.rectTransform, -Pay, -Pay, -Pay, -Pay);
            var e = Dilim(c.on, "Etiket", "ev_etiket", 26, 1.5f, Color.white); e.rectTransform.anchorMin = new Vector2(0, .5f); e.rectTransform.anchorMax = new Vector2(1, .5f); e.rectTransform.offsetMin = new Vector2(11, -32); e.rectTransform.offsetMax = new Vector2(-11, 32);
            c.ad = COUI.Fit(COUI.Txt(e.transform, "", 29, COColors.Ink, true), 14); COUI.Stretch(c.ad.rectTransform, 18, 13, 18, 11);
            c.sayi = COUI.Badge(c.kok, COColors.Tea, COColors.Cream, out c.rozet); COUI.Place(c.rozet.rectTransform, new Vector2(.5f, 0), new Vector2(56, 226), new Vector2(56, 50));
            var b = c.kok.gameObject.AddComponent<Button>(); b.targetGraphic = c.dolap; b.transition = Selectable.Transition.None; b.onClick.AddListener(() => { if (COApp.I.ModalCount() > 0 || c.acik) return; COAudio.Tap(); COHaptics.Play(COHaptics.Kind.Light); StartCoroutine(CekmeceAc(c, ac)); }); return c;
        }
        // dokununca cekmece one kayar, icindeki esya ziplar; pencere acilinca geri kapanir
        IEnumerator CekmeceAc(Cekmece c, Action ac)
        {
            c.acik = true; if (!COSave.reduceMotion) yield return COAnim.Run(.14f, t => CekmeceKoy(c, COAnim.OutCubic(t))); c.acik = false; if (COApp.I.ModalCount() == 0) ac(); if (!COSave.reduceMotion) yield return COAnim.Run(.30f, t => CekmeceKoy(c, 1 - COAnim.OutBack(t, 1.2f))); CekmeceKoy(c, 0);
        }
        static void CekmeceKoy(Cekmece c, float a) { c.on.anchoredPosition = new Vector2(0, 82 - 12 * a); c.on.localScale = Vector3.one * (1 + .045f * a); c.ikon.anchoredPosition = new Vector2(0, 186 + 16 * a); }

        // ust %26 ve alt %40 koyulasan dikey gecis: ust cubuk ve tahtalar okunur, tezgah ve musteriler aydinlik kalir
        static Texture2D shadeTex;
        static Texture2D ShadeTex()
        {
            if (shadeTex != null) return shadeTex; const int H = 256; shadeTex = new Texture2D(1, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < H; y++) { float v = y / (H - 1f), a = Mathf.Max(Mathf.SmoothStep(0, 1, (.44f - v) / .34f) * .56f, Mathf.Clamp01((v - .76f) / .24f) * .40f); shadeTex.SetPixel(0, y, new Color(.07f, .035f, .015f, a)); } shadeTex.Apply(); return shadeTex;
        }

        // ---------------- icerik ----------------
        public static string Buyuk(string s) { if (COLoc.Turkic) s = s.Replace('i', 'İ').Replace('ı', 'I'); return s.ToUpperInvariant(); }
        // harf araligi (legacy Text'te yok): harfler arasina ince bosluk
        static string Spaced(string s) { var sb = new System.Text.StringBuilder(); foreach (var ch in s) { sb.Append(ch); sb.Append(ch == ' ' ? "  " : " "); } return sb.ToString().TrimEnd(); }
        // iki satirlik ad: ortaya en yakin bosluktan bolunur
        static string Ikiye(string s) { int en = -1; for (int i = 1; i < s.Length - 1; i++) if (s[i] == ' ' && (en < 0 || Mathf.Abs(i - s.Length / 2) < Mathf.Abs(en - s.Length / 2))) en = i; return en < 0 ? s : s.Substring(0, en) + "\n" + s.Substring(en + 1); }

        public void Refresh()
        {
            // yolculuk
            int stop = COJourney.CurrentStop, a0 = COJourney.StartOf(stop), b0 = COJourney.EndOf(stop), burada = Mathf.Clamp(COJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1); var spr = COArt.Get(COJourney.Image(stop)); if (spr != null) { cityThumb.sprite = spr; float ar = spr.rect.width / spr.rect.height, d = 82; var ct = cityThumb.rectTransform; ct.anchorMin = ct.anchorMax = new Vector2(.5f, .5f); ct.sizeDelta = ar < 1 ? new Vector2(d, d / ar) : new Vector2(d * ar, d); ct.anchoredPosition = new Vector2(0, ar < 1 ? -d * .15f : 0); }
            cityName.text = COJourney.Name(stop); cityLevels.text = burada + "/" + (b0 - a0 + 1); cityFill.anchorMax = new Vector2(Mathf.Max(.10f, COJourney.Progress(stop)), 1); Cubuk();
            playText.text = Buyuk(COLoc.T("home.play")); int n = COSave.level; levelText.text = COLevels.IsMaster(n) ? COLoc.F("master", n - COLevels.Count) : COLoc.F("level", n); coinText.text = COSave.coins.ToString(); starText.text = COSave.TotalStars().ToString();
            sub.text = Spaced(Buyuk(COLoc.T("app.sub"))); float sw = Mathf.Clamp(sub.preferredWidth + 320, 600, 960), sh = Mathf.Min(150, sw * .24f); serit.rectTransform.sizeDelta = new Vector2(sw, sh); serit.rectTransform.anchoredPosition = new Vector2(0, sub.rectTransform.anchoredPosition.y - sh * .18f);
            for (int i = 0; i < 3; i++) TahtaYaz(i);
            foreach (var c in cek) { c.ad.text = c.adT(); int y = c.yeni(); c.rozet.gameObject.SetActive(y != 0); c.sayi.text = y > 0 ? y.ToString() : "!"; }
            Tonla();
        }

        void TahtaYaz(int i)
        {
            var t = tahta[i]; int kb = t.kilitB(); bool k = kb > 0; string ad = COLoc2.T(t.adK); t.ad.text = t.altK != null ? ad : Ikiye(ad); if (t.altAd != null) { t.altAd.text = COLoc2.T(t.altK); t.altAd.color = k ? COColors.A(COColors.Cream, .62f) : COColors.Cream; }
            t.zemin.color = k ? new Color(.62f, .60f, .58f) : Color.white; t.ikon.color = k ? new Color(.52f, .50f, .48f, .75f) : Color.white; t.ad.color = COColors.A(t.altK != null ? COColors.Hex("FFDE96") : COColors.Cream, k ? .62f : 1); t.kilit.gameObject.SetActive(k); t.dolu.gameObject.SetActive(false); float en = 0;
            if (k) { t.hapR.color = new Color(.10f, .07f, .05f, .92f); t.durum.color = COColors.A(COColors.Cream, .92f); t.durum.text = COLoc.F("book.locked", kb); en = 400; }
            else if (i == 0) { bool d = COSave.DailyDoneToday; t.hapR.color = d ? COColors.Green : COColors.Gold; t.durum.color = d ? COColors.Cream : COColors.Ink; t.durum.text = COLoc.T(d ? "daily.done" : "daily.ready"); }
            else if (i == 1)
            {
                int say = 0; for (int q = 1; q <= COLevels.SiraAcik; q++) if (COSave.SiraYildiz(q) == 0) say++; bool son = say == 0 && COLevels.SiraAcik < COLevels.SiraSayisi;
                t.hapR.color = say > 0 ? COColors.Tea : son ? new Color(.10f, .07f, .05f, .92f) : COColors.Green; t.durum.color = COColors.Cream; t.durum.text = say > 0 ? COLoc2.F("sira.new", say) : son ? COLoc2.F("sira.at", (COLevels.SiraAcik + 1) * 10) : COLoc.T("daily.done");
            }
            else
            {
                bool al = COOrder.AnyClaimable || (COOrder.AllClaimed && !COOrder.BonusClaimed), bit = COOrder.BonusClaimed; int h = COOrder.Have, m = Mathf.Max(1, COOrder.Need); t.hapR.color = al ? COColors.Tea : bit ? COColors.Green : new Color(.10f, .06f, .035f, .95f); t.durum.color = COColors.Cream; t.durum.text = al ? COLoc2.T("ord.take") : bit ? COLoc.T("daily.done") : h + " / " + m;
                if (!al && !bit) { t.dolu.gameObject.SetActive(h > 0); t.dolu.anchorMax = new Vector2(Mathf.Clamp(h / (float)m, .24f, 1), 1); en = 200; }
            }
            float enCok = Mathf.Max(120, t.kok.sizeDelta.x - 64), w = en >= 400 ? enCok : Mathf.Clamp(Mathf.Max(en, t.durum.text.Length * 15.5f + 44), 130, enCok); COUI.Place(t.hap, new Vector2(.5f, .5f), new Vector2(0, -96), new Vector2(w, 46)); COUI.Stretch(t.durum.rectTransform, k ? 42 : 12, 3, 12, 1);
            float ax = t.kok.sizeDelta.x - 50; if (t.altAd == null) COUI.Place(t.ad.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -29), new Vector2(ax, 84)); else { COUI.Place(t.ad.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -11), new Vector2(ax, 50)); COUI.Place(t.altAd.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -48), new Vector2(ax, 40)); }
        }

        // dolap, secili masanin ahsap tonundadir (3B tezgahla ayni)
        void Tonla() { var g = CODunya.I != null ? CODunya.I.G : null; if (g == null || g == tonG) return; tonG = g; var c = COColors.Hex(g.ahsap); foreach (var q in cek) { q.dolap.color = c; q.onR.color = c; } kaide.GetComponent<Image>().color = Color.Lerp(c, Color.black, .45f); }

        // ---------------- yerlesim ----------------
        int hizW = -1, hizH = -1; float hizU = -1, hizA = -1; Vector2 hizR;
        void Hizala(bool zorla)
        {
            if (!zorla && hizW == Screen.width && hizH == Screen.height && hizU == COKenar.Ust && hizA == COKenar.Alt && (inner.rect.size - hizR).sqrMagnitude < 1) return; hizU = COKenar.Ust; hizA = COKenar.Alt; hizW = Screen.width; hizH = Screen.height;
            Canvas.ForceUpdateCanvases(); hizR = inner.rect.size; float W = inner.rect.width, H = inner.rect.height, tam = root.rect.height; if (W < 10 || H < 10) return; float s = Mathf.Clamp(H / 1840f, .76f, 1f), en = W / s, ek = Mathf.Clamp((H - 2170f) * .12f, 0, 26), ic = Mathf.Clamp(en - 120, 700, 1180);
            alt.localScale = Vector3.one * s; alt.sizeDelta = new Vector2(en, 1000);
            // cekmeceler
            float g = en / 5; for (int i = 0; i < 5; i++) { cek[i].kok.sizeDelta = new Vector2(g + 1, DolapB); cek[i].kok.anchoredPosition = new Vector2((i - 2) * g, 0); cek[i].on.sizeDelta = new Vector2(g - 12, 112); } COUI.Place(kaide, new Vector2(.5f, 0), new Vector2(0, 6), new Vector2(en + 40, 400), new Vector2(.5f, 1));
            // tahtalar
            float ty = 236 + 30 + ek, kw = (ic - 48) / 3; for (int i = 0; i < 3; i++) { tahta[i].kok.sizeDelta = new Vector2(kw, TahtaB); tahta[i].kok.anchoredPosition = new Vector2((i - 1) * (kw + 24), ty + TahtaB * .5f); TahtaYaz(i); }
            // tabela
            float ust = ty + TahtaB + 30 + ek + TabelaB; tabela.sizeDelta = new Vector2(ic, TabelaB); tabela.anchoredPosition = tabYer = new Vector2(0, ust); float yx = ic * .5f; for (int i = 0; i < 2; i++) { float q = i == 0 ? -1 : 1; sus[i].anchoredPosition = new Vector2(q * (215 + 82), 66); }
            COUI.Place(bant, new Vector2(.5f, .5f), new Vector2(0, -94), new Vector2(ic - 176, 64)); COUI.Place(madalyon, new Vector2(.5f, .5f), new Vector2(-yx + 94, -94), new Vector2(82, 82)); COUI.Place(halka, new Vector2(.5f, .5f), new Vector2(-yx + 94, -94), new Vector2(100, 100)); COUI.Place(harita, new Vector2(.5f, .5f), new Vector2(yx - 84, -88), new Vector2(112, 112));
            COUI.Place(cityName.rectTransform, new Vector2(0, .5f), new Vector2(68, 1), new Vector2(190, 52), new Vector2(0, .5f)); COUI.Place(cityLevels.rectTransform, new Vector2(1, .5f), new Vector2(-76, 1), new Vector2(128, 52), new Vector2(1, .5f)); Cubuk();     // sayi harita dugmesine en az 20 px uzak
            // tezgah: ortusunun sacagi tabelanin hemen ustunde biter; zincirler tezgahin on kenarindaki kancalara cikar
            float olc = Mathf.Max(.0001f, inner.lossyScale.y), altB = tam * COKenar.Alt, ustT = altB + (ust + 12) * s; var D = CODunya.I; D.EvTabela(ustT / tam); float kn = (D.EvOn(.13f) * tam - altB) / s - ust; for (int i = 0; i < 2; i++) { float x = (i == 0 ? -1 : 1) * (yx - 150); zincir[i].sizeDelta = new Vector2(30, Mathf.Max(40, kn)); zincir[i].anchoredPosition = new Vector2(x, -4); kanca[i].anchoredPosition = new Vector2(x, kn); }
            // logo: musterilerin basindan yukarida kalan yere sigar; dar ekranda once alt baslik kalkar, sonra logo kuculur
            float bos = tam * (1 - COKenar.Ust) - D.EvBasUst * tam; bool srt = bos >= 634; serit.gameObject.SetActive(srt); sub.gameObject.SetActive(srt); float lo = Mathf.Clamp((bos - 118) / 424f, .52f, 1f); logoO = lo; titleRt.localScale = Vector3.one * lo; titleRt.anchoredPosition = logoYer = new Vector2(0, -(120 + 210 * lo));
        }
        // ilerleme cubugu durak adinin hemen saginda baslar, sayinin solunda biter
        void Cubuk() { float be = bant.sizeDelta.x; if (be < 400) return; float ad = Mathf.Min(cityName.preferredWidth, 190), sayi = Mathf.Min(cityLevels.preferredWidth, 128), x0 = 68 + ad + 24; COUI.Place(bar, new Vector2(0, .5f), new Vector2(x0, 0), new Vector2(be - x0 - 76 - sayi - 22, 34), new Vector2(0, .5f)); }
        Vector2 tabYer, logoYer; float logoO = 1;
        // acilis: logo bu yere suzulur (COApp.Acilis)
        public RectTransform Logo => titleRt;
        public void LogoGoster(bool v) => titleRt.GetComponent<Image>().enabled = v;

        float parT;
        void Update()
        {
            Hizala(false); Tonla(); if (group.alpha < .05f) return;
            // yeni ozel bolum varsa durum hapi hafifce nabiz atar
            bool nab = !COSave.reduceMotion; float T = COTime.T; for (int i = 0; i < 2; i++) { bool var = nab && tahta[i].kilitB() == 0 && (i == 0 ? !COSave.DailyDoneToday : COLevels.SiraBekleyen > 0); tahta[i].hap.localScale = Vector3.one * (var ? 1 + .035f * Mathf.Sin(T * 3.1f + i * 1.7f) : 1); }
        }

        // ---------------- acilis / kapanis ----------------
        public bool IsOpen => gameObject.activeSelf && group.alpha > 0.01f;

        public void Show(bool animate)
        {
            Refresh(); gameObject.SetActive(true); Hizala(true); group.blocksRaycasts = true; StopAllCoroutines(); foreach (var c in cek) { c.acik = false; CekmeceKoy(c, 0); } foreach (var t in tahta) { t.kok.localScale = Vector3.one; t.kok.localRotation = Quaternion.identity; } tabela.anchoredPosition = tabYer; titleRt.anchoredPosition = logoYer;
            if (!animate || COSave.reduceMotion) { if (!animate) { group.alpha = 1; return; } StartCoroutine(COAnim.Fade(group, 1, .25f)); return; } StartCoroutine(Enter());
        }

        IEnumerator Enter()
        {
            group.alpha = 0; float[] y0 = new float[5]; const float S = .62f;
            yield return COAnim.Run(S, t =>
            {
                float q = t * S, e = COAnim.OutCubic(t); group.alpha = Mathf.Clamp01(t * 2.4f); if (titleRt.GetComponent<Image>().enabled) titleRt.anchoredPosition = logoYer + new Vector2(0, 40f * (1 - e)); tabela.anchoredPosition = tabYer + new Vector2(0, 70f * (1 - COAnim.OutBack(Mathf.Clamp01(q / .46f), 1.5f)));
                for (int i = 0; i < 3; i++) tahta[i].kok.localScale = Vector3.one * Mathf.LerpUnclamped(.80f, 1, COAnim.OutBack(Mathf.Clamp01((q - .08f - i * .05f) / .34f)));
                for (int i = 0; i < 5; i++) cek[i].kok.anchoredPosition = new Vector2(cek[i].kok.anchoredPosition.x, -120f * (1 - COAnim.OutCubic(Mathf.Clamp01((q - i * .03f) / .36f))));
            });
            tabela.anchoredPosition = tabYer; titleRt.anchoredPosition = logoYer; for (int i = 0; i < 5; i++) cek[i].kok.anchoredPosition = new Vector2(cek[i].kok.anchoredPosition.x, 0); foreach (var t in tahta) t.kok.localScale = Vector3.one;
        }

        public void Hide() { group.blocksRaycasts = false; StopAllCoroutines(); StartCoroutine(HideRoutine()); }
        IEnumerator HideRoutine() { float a0 = group.alpha; yield return COAnim.Run(.3f, t => group.alpha = Mathf.Lerp(a0, 0f, COAnim.OutCubic(t))); gameObject.SetActive(false); }
    }

    // tabelanin uzerinden arada bir gecen capraz isik
    public class COParilti : MonoBehaviour
    {
        RectTransform s; Image im; static Sprite serit; float t;
        static Sprite Serit { get { if (serit != null) return serit; const int N = 64; var x = new Texture2D(N, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < N; i++) { float u = (i + .5f) / N * 2 - 1, a = Mathf.Exp(-u * u * 7f); x.SetPixel(i, 0, new Color(1, 1, 1, a * (1 - Mathf.Abs(u)))); } x.Apply(); return serit = Sprite.Create(x, new Rect(0, 0, N, 1), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect); } }
        void Awake() { im = COUI.Img(transform, "Isik", Serit, new Color(1, 1, .94f, .30f)); s = im.rectTransform; COUI.Place(s, new Vector2(0, .5f), Vector2.zero, new Vector2(150, 760)); s.localRotation = Quaternion.Euler(0, 0, -22); t = 1.2f; }
        void Update()
        {
            if (COSave.reduceMotion) { im.enabled = false; return; } t += COTime.Dt; float u = t % 5.2f / 1.25f; im.enabled = u < 1; if (u < 1) s.anchoredPosition = new Vector2(Mathf.Lerp(-220, ((RectTransform)transform).rect.width + 220, COAnim.InOutCubic(u)), 0);
        }
    }
}
