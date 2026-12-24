using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // "Sira Bende!": musterilerin caylari numara sirasiyla istedigi ozel bolumler. Kendi dekoru (CODunya: aksam, bordo cini, kareli ortu),
    // kendi levhasi, seridi, bolum listesi, gecisi ve kazanma karti vardir; ana yolun bolumleriyle karismaz.
    public static class COSiraUI
    {
        public static readonly Color Bordo = COColors.Hex("8E1F2B"), Koyu = COColors.Hex("4A0C16"), Krem = COColors.Hex("FFECC4"), Altin = COColors.Hex("F8CD78");

        // istenen cay: krem daire icinde renkli bardak
        public static RectTransform Cay(Transform ust, int renk, float d, int no = 0)
        {
            var k = COUI.Rect(ust, "Cay" + renk); k.sizeDelta = new Vector2(d, d); var z = COUI.Img(k, "Zemin", COArt.Circle, COColors.Hex("FFF8EA")); COUI.Stretch(z.rectTransform); Bardak(k, renk, d * .80f, .88f);
            if (no > 0) { var b = COUI.Img(k, "NoZemin", COArt.Circle, COColors.Tea); COUI.Place(b.rectTransform, new Vector2(.86f, .86f), Vector2.zero, new Vector2(d * .42f, d * .42f)); var t = COUI.Txt(b.transform, no.ToString(), Mathf.RoundToInt(d * .29f), COColors.Cream, true); COUI.Stretch(t.rectTransform, 0, 1, 0, 0); t.horizontalOverflow = HorizontalWrapMode.Overflow; }
            return k;
        }
        public static Image Bardak(Transform k, int renk, float h, float dolu)
        {
            float w = h * COArt.Get("glass").rect.width / COArt.Get("glass").rect.height; var c = COUI.Img(k, "Sivi", COArt.Get("glass_mask"), Liquid.ColorOf(renk)); COUI.Place(c.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(w, h)); c.type = Image.Type.Filled; c.fillMethod = Image.FillMethod.Vertical; c.fillOrigin = (int)Image.OriginVertical.Bottom; c.fillAmount = dolu;
            var g = COUI.Img(k, "Cam", COArt.Get("glass"), Color.white); COUI.Place(g.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(w, h)); if (COSave.colorblind) { var s = COUI.Icon(k, "sym" + renk, new Vector2(h * .42f, h * .42f), Color.white); s.rectTransform.anchoredPosition = new Vector2(0, -h * .05f); } return c;
        }
        // sira fisi (tezgahtaki musterilerin elindekiyle ayni): ustte numara; altini cagiran doldurur
        public static RectTransform Fis(Transform ust, string no, float en, Color c)
        {
            var k = COUI.Rect(ust, "Fis" + no); k.sizeDelta = new Vector2(en, en * 238 / 152f); var z = COUI.Img(k, "Yuz", COArt.Get("sira_fis"), c, true); COUI.Stretch(z.rectTransform); var t = COUI.Txt(z.transform, no, Mathf.RoundToInt(en * .46f), Krem, true); COUI.Place(t.rectTransform, new Vector2(.5f, .5f), new Vector2(0, en * .385f), new Vector2(en * .74f, en * .60f)); t.horizontalOverflow = HorizontalWrapMode.Overflow; Golge(t, Koyu); return k;
        }
        public static void Golge(Text t, Color c, float y = -3) { var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = c; s.effectDistance = new Vector2(0, y); }
        // bordo emaye levha: buyuk ad + altinda kucuk satir
        public static RectTransform Levha(Transform ust, float en, float boy, out Text ad, out Text altT, float adP = 44, float altP = 27)
        {
            var k = COUI.Rect(ust, "SiraLevhasi"); k.sizeDelta = new Vector2(en, boy); var z = COUI.Img(k, "Yuz", COArt.Get("sira_levha", 78), Color.white); z.pixelsPerUnitMultiplier = 1.5f * 122f / boy; float p = 14 * boy / 122f; COUI.Stretch(z.rectTransform, -p, -p, -p, -p);
            ad = COUI.Fit(COUI.Txt(k, "", Mathf.RoundToInt(adP), Krem, true), 20); COUI.Place(ad.rectTransform, new Vector2(.5f, .5f), new Vector2(0, boy * .120f), new Vector2(en - boy * .62f, boy * .50f)); Golge(ad, Koyu); altT = COUI.Fit(COUI.Txt(k, "", Mathf.RoundToInt(altP), Altin, true), 15); COUI.Place(altT.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -boy * .165f), new Vector2(en - boy * .62f, boy * .30f)); return k;
        }
        public static string No(int k) => COLoc2.F("sira.no", k, COLevels.SiraSayisi);
        public static int Yildizlar { get { int n = 0; for (int k = 1; k <= COLevels.SiraSayisi; k++) n += COSave.SiraYildiz(k); return n; } }
        // k'den sonra oynanacak ozel bolum: once ilerideki, yoksa atlanan; hepsi bittiyse 0
        public static int Sonraki(int k) { for (int q = k + 1; q <= COLevels.SiraAcik; q++) if (COSave.SiraYildiz(q) == 0) return q; return COLevels.SiraBekleyen; }
    }

    // oyunun ustundeki genis serit: solda kalan hamle, ortada istenen caylar (siradaki buyuk, altin halkali, "Simdi" etiketli), sagda yildizlar
    public class COSiraSerit : MonoBehaviour
    {
        COBoard b; RectTransform kok, etiket; Text hamle, etiketT; readonly Image[] yildiz = new Image[3]; readonly List<RectTransform> yuva = new List<RectTransform>(); readonly List<Image> halka = new List<Image>(), tik = new List<Image>(); readonly List<GameObject> no = new List<GameObject>(); readonly List<CanvasGroup> grup = new List<CanvasGroup>(); int[] cizilen; bool renkKoru; float en, olcek = -1; int sonN = -1; const float Boy = 128;

        public static COSiraSerit Kur(RectTransform root, COBoard board)
        {
            var r = COUI.Rect(root, "SiraSeridi"); COUI.Place(r, new Vector2(.5f, 1), new Vector2(0, -162), new Vector2(1020, Boy), new Vector2(.5f, 1)); var s = r.gameObject.AddComponent<COSiraSerit>(); s.kok = r; s.b = board; s.Hazirla(); board.SiraDegisti += s.Yenile; s.Yenile(); return s;
        }
        void Hazirla()
        {
            var z = COUI.Img(kok, "Zemin", COArt.Get("sira_serit", 64), Color.white); z.pixelsPerUnitMultiplier = 1.5f; COUI.Stretch(z.rectTransform, -14, -14, -14, -14);
            var hg = COUI.Icon(kok, "moves", new Vector2(58, 58), Color.white); COUI.Place(hg.rectTransform, new Vector2(0, .5f), new Vector2(62, 0), new Vector2(58, 58)); hamle = COUI.Fit(COUI.Txt(kok, "", 44, COColors.Cream, true), 26); COUI.Place(hamle.rectTransform, new Vector2(0, .5f), new Vector2(140, 1), new Vector2(92, 64));
            for (int i = 0; i < 3; i++) { yildiz[i] = COUI.Icon(kok, "star", new Vector2(48, 48), Color.white); COUI.Place(yildiz[i].rectTransform, new Vector2(1, .5f), new Vector2(-158 + i * 48, 2), new Vector2(48, 48)); }
        }
        void OnDestroy() { if (b != null) b.SiraDegisti -= Yenile; }

        public void Hamle(string s, Color c, int y, bool vur)
        {
            hamle.text = s; hamle.color = c; for (int i = 0; i < 3; i++) yildiz[i].color = i < y ? Color.white : COColors.A(COColors.Cream, .25f); if (vur && isActiveAndEnabled && y < 3) StartCoroutine(COAnim.Punch(yildiz[y].transform, .6f, .45f));
        }
        public void Vur() { if (isActiveAndEnabled) StartCoroutine(COAnim.Punch(hamle.transform, .18f, .25f)); }

        public void Yenile()
        {
            bool v = b.Sira != null; if (gameObject.activeSelf != v) gameObject.SetActive(v); if (!v) { cizilen = null; return; } if (cizilen != b.Sira || renkKoru != COSave.colorblind) Ciz(); etiketT.text = COLoc2.T("sira.now"); etiket.sizeDelta = new Vector2(Mathf.Clamp(etiketT.preferredWidth + 34, 92, 150), 38);
            if (sonN >= 0 && b.SiraN > sonN && isActiveAndEnabled) for (int i = sonN; i < b.SiraN && i < yuva.Count; i++) StartCoroutine(COAnim.Punch(yuva[i].GetChild(1), .30f, .35f)); sonN = b.SiraN;
        }
        void Ciz()
        {
            foreach (var y in yuva) if (y != null) Destroy(y.gameObject); if (etiket != null) Destroy(etiket.gameObject); yuva.Clear(); halka.Clear(); tik.Clear(); grup.Clear(); no.Clear(); cizilen = b.Sira; renkKoru = COSave.colorblind; sonN = -1; int n = cizilen.Length;
            for (int i = 0; i < n; i++)
            {
                var y = COUI.Rect(kok, "Yuva" + i); COUI.Place(y, new Vector2(.5f, .5f), Vector2.zero, new Vector2(96, 96)); var h = COUI.Img(y, "Halka", COArt.Circle, COColors.Gold); COUI.Place(h.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(114, 114)); var c = COSiraUI.Cay(y, cizilen[i], 96, i + 1); c.anchoredPosition = Vector2.zero; no.Add(c.Find("NoZemin").gameObject);
                var tk = COUI.Icon(y, "check", new Vector2(66, 66), Color.white); COUI.Place(tk.rectTransform, new Vector2(.5f, .5f), new Vector2(18, -16), new Vector2(66, 66)); yuva.Add(y); halka.Add(h); tik.Add(tk); grup.Add(COUI.Group(c.gameObject)); y.localScale = Vector3.one * .7f;
            }
            var e = COUI.Img(kok, "Etiket", COArt.Pill, COColors.Gold); etiket = e.rectTransform; COUI.Place(etiket, new Vector2(.5f, .5f), new Vector2(0, -60), new Vector2(104, 38)); etiketT = COUI.Txt(etiket, "", 25, COColors.Ink, true); COUI.Stretch(etiketT.rectTransform, 4, 3, 4, 1); etiketT.horizontalOverflow = HorizontalWrapMode.Overflow; Yer(1);
        }
        // caylarin yeri: siradaki buyuk, iki yaninda biraz bosluk; hepsi ortalanir
        void Yer(float k)
        {
            int n = yuva.Count; if (n == 0) return; float orta = en - 400, ek = 34, ara = Mathf.Min(98, (orta - ek) / n), kucuk = Mathf.Min(76, ara - 6) / 96f, top = n * ara + (b.SiraN < n ? ek : 0), x = -top * .5f; float T = COTime.T;
            for (int i = 0; i < n; i++)
            {
                bool simdi = i == b.SiraN, gitti = i < b.SiraN; float w = ara + (simdi ? ek : 0), hx = x + w * .5f + 2; x += w; float s = simdi ? 1 + (COSave.reduceMotion ? 0 : .025f * Mathf.Sin(T * 4.2f)) : gitti ? kucuk * .86f : kucuk; var y = yuva[i]; y.anchoredPosition = new Vector2(Mathf.Lerp(y.anchoredPosition.x, hx, k), simdi ? 5 : 0); y.localScale = Vector3.one * Mathf.Lerp(y.localScale.x, s, k);
                halka[i].enabled = simdi; tik[i].enabled = gitti; no[i].SetActive(!simdi && !gitti); grup[i].alpha = Mathf.Lerp(grup[i].alpha, gitti ? .45f : 1, k); if (simdi) etiket.anchoredPosition = new Vector2(Mathf.Lerp(etiket.anchoredPosition.x, hx, k), -58);
            }
            bool var = b.SiraN < n; if (etiket.gameObject.activeSelf != var) etiket.gameObject.SetActive(var);
        }
        void Update()
        {
            float w = Mathf.Min(((RectTransform)kok.parent).rect.width - 60, 1180), o = CODunya.I != null ? CODunya.I.SeritO : 1f; w /= o; if (Mathf.Abs(w - en) > 1 || o != olcek) { en = w; olcek = o; kok.sizeDelta = new Vector2(w, Boy); kok.localScale = Vector3.one * o; Yer(1); }     // kisa ekranda kuculur
            Yer(1 - Mathf.Exp(-COTime.Dt * 10));
        }
    }

    // ---------------- ilk kez: kisa anlatim (uc cay sirayla dolar, "erken hazirlanan bekler"); sonraki davetler: yalniz siradaki caylar ----------------
    public class COSiraKart : COWin
    {
        public static void Show(int k, Action basla, Action sonra) { var d = COLevels.GetSira(k); if (d == null) { sonra?.Invoke(); return; } var m = Spawn<COSiraKart>("SiraAnlatim"); m.Kur(k, d, basla, sonra); }
        void Kur(int k, LevelDef d, Action basla, Action sonra)
        {
            bool ilk = !COSave.siraGor; COSave.siraGor = true; COSave.Save(); BuildBase(new Vector2(880, ilk ? 1270 : 990), false); Badge(COSiraUI.Bordo, COArt.Icon("sira"), 214); var t = Title(COLoc2.T("sira.t"), -178, 60); COUI.Ribbon(cardBg.transform, t); var alt = Body(COLoc2.T("sira.sub") + "  ·  " + k + " / " + COLevels.SiraSayisi, -256, 46, 32); alt.alignment = TextAnchor.MiddleCenter;
            // 1) istenen siraya gore hazirla
            var r = COUI.Rect(cardBg.transform, "Ornek"); COUI.Place(r, new Vector2(.5f, 1), new Vector2(0, -438), new Vector2(720, 240)); int n = Mathf.Min(3, d.s.Length); var F = new RectTransform[n]; var S = new Image[n]; var T = new Image[n]; var H = new Image[n];
            for (int i = 0; i < n; i++)
            {
                float x = (i - (n - 1) * .5f) * 212; H[i] = COUI.Img(r, "Isik", COArt.Get("fx_glow"), new Color(1, .80f, .36f, 0)); COUI.Place(H[i].rectTransform, new Vector2(.5f, .5f), new Vector2(x, 0), new Vector2(330, 330)); F[i] = COSiraUI.Fis(r, (i + 1).ToString(), 146, Color.white); COUI.Place(F[i], new Vector2(.5f, .5f), new Vector2(x, 0), F[i].sizeDelta); var y = COUI.Rect(F[i], "Cay"); COUI.Place(y, new Vector2(.5f, .5f), new Vector2(0, -50), new Vector2(60, 104)); S[i] = COSiraUI.Bardak(y, d.s[i], 104, .88f);
                T[i] = COUI.Icon(F[i], "check", new Vector2(74, 74), Color.white); COUI.Place(T[i].rectTransform, new Vector2(.5f, .5f), new Vector2(44, -84), new Vector2(74, 74)); if (i < n - 1) { var ok = COUI.Icon(r, "play", new Vector2(40, 40), COColors.InkSoft); ok.rectTransform.anchoredPosition = new Vector2(x + 106, 0); }
            }
            StartCoroutine(Ornek(F, S, T, H)); if (ilk) Anlat(d.s[n - 1], n);
            // odul
            var o = COUI.Img(cardBg.transform, "Odul", COArt.Pill, COColors.A(COColors.Gold, .30f)); COUI.Place(o.rectTransform, new Vector2(.5f, 1), new Vector2(0, ilk ? -882 : -604), new Vector2(560, 84)); var ot = COUI.Fit(COUI.Txt(o.transform, COLoc2.T("sira.prize"), 34, COColors.Ink, true), 22); COUI.Stretch(ot.rectTransform, 96, 2, 24, 0); var oi = COUI.Icon(o.transform, "star", new Vector2(62, 62), Color.white); COUI.Place(oi.rectTransform, new Vector2(0, .5f), new Vector2(54, 2), new Vector2(62, 62));
            MainButton(COLoc2.T("sira.go"), COColors.Green, COColors.Cream, 196, 560, () => Close(basla)); IkinciDugme(COLoc2.T("sira.later"), 84, () => Close(sonra));
        }
        void Anlat(int renk, int no)
        {
            var g = Body(COLoc2.T("sira.b"), -574, 96, 37); g.alignment = TextAnchor.MiddleCenter; g.color = COColors.Ink; COUI.Fit(g, 22);
            // 2) erken hazirlanan cay rafta bekler, bir yildiz gider
            var e = COUI.Img(cardBg.transform, "Uyari", COArt.CardBg, COColors.A(COColors.TeaDark, .13f)); e.pixelsPerUnitMultiplier = 1.8f; COUI.Place(e.rectTransform, new Vector2(.5f, 1), new Vector2(0, -748), new Vector2(740, 132)); var ec = COSiraUI.Cay(e.transform, renk, 92, no); COUI.Place(ec, new Vector2(0, .5f), new Vector2(78, 0), new Vector2(92, 92)); var ys = COUI.Icon(e.transform, "star", new Vector2(70, 70), Color.white); COUI.Place(ys.rectTransform, new Vector2(1, .5f), new Vector2(-100, 6), new Vector2(70, 70)); var eks = COUI.Txt(e.transform, "-1", 40, COColors.TeaDark, true); COUI.Place(eks.rectTransform, new Vector2(1, .5f), new Vector2(-48, -4), new Vector2(64, 60)); eks.horizontalOverflow = HorizontalWrapMode.Overflow;
            var et = COUI.Fit(COUI.Txt(e.transform, COLoc2.T("sira.b2"), 30, COColors.Ink, false, TextAnchor.MiddleLeft), 18); et.rectTransform.anchorMin = new Vector2(0, 0); et.rectTransform.anchorMax = new Vector2(1, 1); et.rectTransform.offsetMin = new Vector2(146, 10); et.rectTransform.offsetMax = new Vector2(-146, -10);
        }
        IEnumerator Ornek(RectTransform[] F, Image[] S, Image[] T, Image[] H)
        {
            int n = F.Length; for (int tur = 0; ; tur++)
            {
                for (int i = 0; i < n; i++) { S[i].fillAmount = 0; T[i].transform.localScale = Vector3.zero; H[i].color = new Color(1, .80f, .36f, 0); } yield return COTime.Wait(tur == 0 ? .45f : .35f);
                for (int i = 0; i < n; i++)
                {
                    int q = i; if (COSave.reduceMotion) { S[q].fillAmount = .88f; H[q].color = new Color(1, .80f, .36f, .8f); T[q].transform.localScale = Vector3.one; yield return COTime.Wait(.9f); H[q].color = new Color(1, .80f, .36f, 0); continue; }
                    yield return COAnim.Run(.95f, t => { S[q].fillAmount = .88f * COAnim.InOutCubic(t); H[q].color = new Color(1, .80f, .36f, .85f * Mathf.Clamp01(t * 5)); F[q].localScale = Vector3.one * (1 + .10f * Mathf.Sin(Mathf.Clamp01(t * 1.2f) * Mathf.PI)); }); if (tur == 0) COAudio.Play("sfx_star", .35f, .05f, 1.2f + i * .1f); StartCoroutine(COAnim.Run(.35f, t => H[q].color = new Color(1, .80f, .36f, .85f * (1 - t)))); yield return COAnim.Pop(T[q].transform, .28f, .2f); yield return COTime.Wait(.12f);
                }
                yield return COTime.Wait(1.6f);
            }
        }
    }

    // ---------------- ozel bolumler: 50 sira fisi ----------------
    public class COSiraPanel : COModal
    {
        public static bool IlkKez => !COSave.siraGor && COSiraUI.Yildizlar == 0;
        const int Sut = 5; const float En = 146, AdimX = 160, AdimY = 244;
        public static void Show() { var m = Spawn<COSiraPanel>("SiraBolumleri"); m.Kur(); }
        void Kur()
        {
            float hk = ((RectTransform)COApp.I.ModalRoot).rect.height; BuildBase(new Vector2(920, Mathf.Min(1640, hk - 150)), true); var lv = COSiraUI.Levha(cardBg.transform, 700, 156, out var ad, out var altT, 56, 33); COUI.Place(lv, new Vector2(.5f, 1), new Vector2(0, -34), lv.sizeDelta); ad.text = COLoc2.T("sira.t"); altT.text = COLoc2.T("sira.sub");
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close()); COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-40, -34), new Vector2(92, 92)); COUI.Genislet(close, 16);
            var bilgi = Body(COLoc2.T("sira.b"), -128, 84, 32); bilgi.alignment = TextAnchor.MiddleCenter; bilgi.color = COColors.Ink; COUI.Fit(bilgi, 20); bilgi.rectTransform.sizeDelta = new Vector2(560, 84); bilgi.rectTransform.anchoredPosition = new Vector2(-100, -128);
            var pill = COUI.Img(cardBg.transform, "Yildiz", COArt.Pill, COColors.CreamDark); COUI.Place(pill.rectTransform, new Vector2(1, 1), new Vector2(-176, -170), new Vector2(210, 72)); var si = COUI.Icon(pill.transform, "star", new Vector2(52, 52), Color.white); COUI.Place(si.rectTransform, new Vector2(0, .5f), new Vector2(40, 2), new Vector2(52, 52)); var st = COUI.Fit(COUI.Txt(pill.transform, COSiraUI.Yildizlar + "/" + COLevels.SiraSayisi * 3, 30, COColors.Ink, true), 18); COUI.Stretch(st.rectTransform, 68, 2, 12, 0);
            int bek = COLevels.SiraBekleyen; bool dug = bek > 0;
            // kaydirmali alan: bordo zemin uzerinde fisler
            var cer = COUI.Img(cardBg.transform, "Cerceve", COArt.Round, COSiraUI.Koyu); var frt = cer.rectTransform; frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = new Vector2(36, dug ? 196 : 42); frt.offsetMax = new Vector2(-36, -226); var gor = COUI.Img(frt, "Gorunum", COArt.Round, COColors.Hex("6A1622"), true); COUI.Stretch(gor.rectTransform, 5, 5, 5, 5); gor.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var ic = COUI.Rect(gor.transform, "Icerik"); ic.anchorMin = new Vector2(0, 1); ic.anchorMax = new Vector2(1, 1); ic.pivot = new Vector2(.5f, 1); int n = COLevels.SiraSayisi, sat = Mathf.CeilToInt(n / (float)Sut); float h = sat * AdimY + 40; ic.sizeDelta = new Vector2(0, h);
            var sr = gor.gameObject.AddComponent<ScrollRect>(); sr.content = ic; sr.viewport = gor.rectTransform; sr.horizontal = false; sr.scrollSensitivity = 40; sr.movementType = ScrollRect.MovementType.Clamped; sr.decelerationRate = .12f;
            for (int k = 1; k <= n; k++) Yaprak(ic, k, new Vector2(((k - 1) % Sut - (Sut - 1) * .5f) * AdimX, -20 - AdimY * ((k - 1) / Sut + .5f)), k == bek);
            StartCoroutine(Kay(ic, gor.rectTransform, ((Mathf.Max(1, dug ? bek : COLevels.SiraAcik) - 1) / Sut + .5f) * AdimY, h));
            if (dug) { var b = MainButton(COLoc2.T("sira.go"), COColors.Green, COColors.Cream, 96, 560, () => Close(() => COApp.I.PlaySira(bek))); }
        }
        void Yaprak(RectTransform ic, int k, Vector2 yer, bool sirada)
        {
            bool acik = k <= COLevels.SiraAcik; int y = COSave.SiraYildiz(k); if (sirada) { var g = COUI.Img(ic, "Isik", COArt.Get("fx_glow"), new Color(1, .80f, .36f, .95f)); COUI.Place(g.rectTransform, new Vector2(.5f, 1), yer, new Vector2(330, 360)); }
            var f = COSiraUI.Fis(ic, k.ToString(), En, acik ? Color.white : new Color(.50f, .46f, .46f)); COUI.Place(f, new Vector2(.5f, 1), yer, f.sizeDelta); var yz = f.Find("Yuz"); if (!acik) yz.GetComponentInChildren<Text>().color = COColors.A(COSiraUI.Krem, .55f);
            var b = f.gameObject.AddComponent<Button>(); b.targetGraphic = yz.GetComponent<Image>(); b.transition = Selectable.Transition.None; f.gameObject.AddComponent<COPress>().Target = (RectTransform)yz; b.onClick.AddListener(() => { if (!acik) { COAudio.Error(); COToast.Show(COLoc.F("book.locked", k * 10), 1.6f); return; } COAudio.Tap(); Close(() => COApp.I.PlaySira(k)); });
            if (!acik) { var l = COUI.Icon(yz, "lock", new Vector2(56, 56), Color.white); COUI.Place(l.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -34), new Vector2(56, 56)); var t = COUI.Fit(COUI.Txt(yz, COLoc.F("level", k * 10), 24, COColors.Ink, true), 12); COUI.Place(t.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -80), new Vector2(116, 34)); }
            else if (sirada) { var c = COUI.Rect(yz, "Cay"); COUI.Place(c, new Vector2(.5f, .5f), new Vector2(0, -36), new Vector2(50, 84)); COSiraUI.Bardak(c, COLevels.GetSira(k).s[0], 84, .88f); var h = COUI.Img(yz, "Etiket", COArt.Pill, COColors.Gold); COUI.Place(h.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -92), new Vector2(116, 38)); var t = COUI.Fit(COUI.Txt(h.transform, COLoc2.T("sira.now"), 25, COColors.Ink, true), 14); COUI.Stretch(t.rectTransform, 8, 3, 8, 1); f.gameObject.AddComponent<COMapPulse>(); }
            else for (int i = 0; i < 3; i++) { var s = COUI.Icon(yz, "star", new Vector2(i == 1 ? 46 : 38, i == 1 ? 46 : 38), i < y ? Color.white : COColors.A(COColors.InkSoft, .28f)); COUI.Place(s.rectTransform, new Vector2(.5f, .5f), new Vector2((i - 1) * 37, i == 1 ? -44 : -56), s.rectTransform.sizeDelta); }
        }
        IEnumerator Kay(RectTransform ic, RectTransform g, float y, float h) { yield return null; ic.anchoredPosition = new Vector2(0, Mathf.Clamp(y - g.rect.height * .5f, 0, Mathf.Max(0, h - g.rect.height))); }
    }

    // ---------------- kazanma karti: siradaki ozel bolum ya da ana sayfa ----------------
    public class COSiraWin : COWin
    {
        public static void Show(int k, int odul, int yildiz, bool ipucu, Action<int> git, Action liste, Action ev) { var m = Spawn<COSiraWin>("SiraKazandin"); m.Kur(k, odul, yildiz, ipucu, git, liste, ev); }
        void Kur(int k, int odul, int yildiz, bool ipucu, Action<int> git, Action liste, Action ev)
        {
            BuildBase(new Vector2(860, 1230), false); Sahneli(); Badge(COSiraUI.Bordo, COArt.Icon("sira"), 214); var t = Title(COLoc2.T("sira.done"), -178, 62); COUI.Ribbon(cardBg.transform, t); var alt = Body(COLoc2.T("sira.t") + "  ·  " + COSiraUI.No(k), -256, 50, 34); alt.alignment = TextAnchor.MiddleCenter; COUI.Fit(alt, 20);
            StarRow(-398, yildiz); RewardRow(-510, -620); int son = COSiraUI.Sonraki(k); UstaSays(-765, yildiz >= 3 ? COUsta.Mood.Proud : COUsta.Mood.Smile, COLoc.T(yildiz >= 3 ? "usta.win2" : "usta.win1"));
            string not = ipucu ? COLoc2.T("sira.prize") : son == 0 && COLevels.SiraAcik < COLevels.SiraSayisi ? COLoc2.F("sira.at", (COLevels.SiraAcik + 1) * 10) : null; if (not != null) { var nt = Body(not, -862, 48, 32); nt.alignment = TextAnchor.MiddleCenter; nt.color = COColors.GreenDark; COUI.Fit(nt, 20); }
            Button ana = null; ana = MainButton(COLoc2.T(son > 0 ? "sira.next" : "sira.sub"), COColors.Green, COColors.Cream, 196, 620, () => { ana.interactable = false; StartCoroutine(FlyCoins(() => Close(() => { if (son > 0) git(son); else liste(); }))); }); COUI.Fit(ana.transform.Find("Yuz").GetComponentInChildren<Text>(), 24);
            if (son > 0) { var b1 = IkinciDugme(COLoc2.T("sira.sub"), 84, () => Close(liste)); var b2 = IkinciDugme(COLoc2.T("oom.home"), 84, () => Close(ev)); ((RectTransform)b1.transform).sizeDelta = ((RectTransform)b2.transform).sizeDelta = new Vector2(350, 88); ((RectTransform)b1.transform).anchoredPosition += new Vector2(-182, 0); ((RectTransform)b2.transform).anchoredPosition += new Vector2(182, 0); var cz = COUI.Img(cardBg.transform, "Ayrac", COArt.Px, COColors.A(COColors.InkSoft, .35f)); COUI.Place(cz.rectTransform, new Vector2(.5f, 0), new Vector2(0, 86), new Vector2(3, 44)); } else IkinciDugme(COLoc2.T("oom.home"), 84, () => Close(ev));
            StartCoroutine(CountUp(odul)); AdDouble(-620, odul);
        }
    }

    // ---------------- gecis: bordo cinili perde, ortada levha; dekor perde kapaliyken degisir ----------------
    public class COSiraGecis : MonoBehaviour
    {
        public static bool Var { get; private set; }
        // ad bos ise yalniz kisa bir perde (kipten cikarken)
        public static void Ac(string ad, string altS, Action orta) { if (Var) { orta(); return; } var r = COUI.Rect(COApp.I.ModalRoot.parent, "SiraGecisi"); COUI.Stretch(r); r.SetAsLastSibling(); r.gameObject.AddComponent<COSiraGecis>().StartCoroutine(r.GetComponent<COSiraGecis>().Yuru(ad, altS, orta)); }
        void OnDestroy() => Var = false;
        IEnumerator Yuru(string ad, string altS, Action orta)
        {
            Var = true; var r = (RectTransform)transform; var g = COUI.Group(gameObject); g.alpha = 0; var z = new GameObject("Perde", typeof(RectTransform)).AddComponent<RawImage>(); z.transform.SetParent(r, false); COUI.Stretch(z.rectTransform, -4, -4, -4, -4); var tx = Resources.Load<Texture2D>("Art/sira_perde"); if (tx != null) { tx.wrapMode = TextureWrapMode.Repeat; z.texture = tx; } else z.color = COSiraUI.Koyu; z.raycastTarget = true; yield return null; z.uvRect = new Rect(0, 0, r.rect.width / 560f, r.rect.height / 560f);
            RectTransform lv = null; if (!string.IsNullOrEmpty(ad)) { var isik = COUI.Img(r, "Isik", COArt.Get("fx_glow"), new Color(1, .78f, .40f, .55f)); COUI.Place(isik.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 60), new Vector2(1300, 900)); lv = COSiraUI.Levha(r, 880, 230, out var a, out var b, 82, 46); COUI.Place(lv, new Vector2(.5f, .5f), new Vector2(0, 60), lv.sizeDelta); a.text = ad; b.text = altS; }
            bool sakin = COSave.reduceMotion; yield return COAnim.Run(lv != null ? .26f : .16f, t => { g.alpha = t; if (lv != null && !sakin) lv.localScale = Vector3.one * Mathf.LerpUnclamped(.6f, 1, COAnim.OutBack(t)); }); orta(); yield return null; yield return COTime.Wait(lv != null ? .55f : .08f);
            g.blocksRaycasts = false; yield return COAnim.Run(.34f, t => { g.alpha = 1 - t; if (lv != null && !sakin) lv.localScale = Vector3.one * (1 + .12f * t); }); Destroy(gameObject);
        }
    }
}
