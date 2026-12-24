using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // 3.0 "Sira Bende": musterilerin caylari sirayla istedigi ozel bolumlerin arayuzu.
    // Cizim: krem daire icinde renkli bardak; oyundaki istek balonlariyla ayni.
    public static class COSiraUI
    {
        public static RectTransform Cay(Transform ust, int renk, float d, int no = 0)
        {
            var k = COUI.Rect(ust, "Cay" + renk); k.sizeDelta = new Vector2(d, d);
            var z = COUI.Img(k, "Zemin", COArt.Circle, COColors.Hex("FFF8EA")); COUI.Stretch(z.rectTransform);
            float h = d * .80f, w = h * COArt.Get("glass").rect.width / COArt.Get("glass").rect.height;
            var c = COUI.Img(k, "Sivi", COArt.Get("glass_mask"), Liquid.ColorOf(renk)); COUI.Place(c.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(w, h)); c.type = Image.Type.Filled; c.fillMethod = Image.FillMethod.Vertical; c.fillOrigin = (int)Image.OriginVertical.Bottom; c.fillAmount = .88f;
            var g = COUI.Img(k, "Cam", COArt.Get("glass"), Color.white); COUI.Place(g.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(w, h));
            if (COSave.colorblind) { var s = COUI.Icon(k, "sym" + renk, new Vector2(d * .34f, d * .34f), Color.white); s.rectTransform.anchoredPosition = new Vector2(0, -d * .04f); }
            if (no > 0)
            {
                var b = COUI.Img(k, "NoZemin", COArt.Circle, COColors.Tea); COUI.Place(b.rectTransform, new Vector2(.86f, .86f), Vector2.zero, new Vector2(d * .42f, d * .42f));
                var t = COUI.Txt(b.transform, no.ToString(), Mathf.RoundToInt(d * .29f), COColors.Cream, true); COUI.Stretch(t.rectTransform, 0, 1, 0, 0); t.horizontalOverflow = HorizontalWrapMode.Overflow;
            }
            return k;
        }
    }

    // ustteki serit: istenen caylar soldan saga; siradaki buyuk ve altin halkali, gidenler soluk ve tikli
    public class COSiraSerit : MonoBehaviour
    {
        COBoard b; RectTransform kok; readonly List<RectTransform> yuva = new List<RectTransform>(); readonly List<Image> halka = new List<Image>(), tik = new List<Image>(); readonly List<CanvasGroup> grup = new List<CanvasGroup>(); int[] cizilen; bool renkKoru; float ara, olcek; int sonN = -1;

        public static COSiraSerit Kur(RectTransform root, COBoard board)
        {
            var z = COUI.Img(root, "SiraSeridi", COArt.Pill, COColors.A(COColors.Night, .74f)); z.raycastTarget = false; COUI.Place(z.rectTransform, new Vector2(.5f, 1), new Vector2(0, -250), new Vector2(600, 86)); z.pixelsPerUnitMultiplier = 1.48f;
            var br = COUI.Img(z.transform, "Cerceve", COArt.PillBorder, COColors.A(COColors.Gold, .75f)); br.pixelsPerUnitMultiplier = 1.48f; COUI.Stretch(br.rectTransform);
            var s = z.gameObject.AddComponent<COSiraSerit>(); s.kok = z.rectTransform; s.b = board; board.SiraDegisti += s.Yenile; s.Yenile(); return s;
        }
        void OnDestroy() { if (b != null) b.SiraDegisti -= Yenile; }

        public void Yenile()
        {
            bool v = b.Sira != null; if (gameObject.activeSelf != v) gameObject.SetActive(v); if (!v) { cizilen = null; return; }
            if (cizilen != b.Sira || renkKoru != COSave.colorblind) Ciz();
            if (sonN >= 0 && b.SiraN > sonN && isActiveAndEnabled) for (int i = sonN; i < b.SiraN && i < yuva.Count; i++) StartCoroutine(COAnim.Punch(yuva[i], .30f, .35f)); sonN = b.SiraN;
        }
        void Ciz()
        {
            foreach (var y in yuva) if (y != null) Destroy(y.gameObject); yuva.Clear(); halka.Clear(); tik.Clear(); grup.Clear(); cizilen = b.Sira; renkKoru = COSave.colorblind; sonN = -1; int n = cizilen.Length; ara = Mathf.Min(82f, 700f / n); kok.sizeDelta = new Vector2(ara * n + 40, 86);
            for (int i = 0; i < n; i++)
            {
                var y = COUI.Rect(kok, "Yuva" + i); COUI.Place(y, new Vector2(.5f, .5f), new Vector2((i - (n - 1) * .5f) * ara, 0), new Vector2(60, 60)); var h = COUI.Img(y, "Halka", COArt.Circle, COColors.Gold); COUI.Place(h.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(71, 71)); var c = COSiraUI.Cay(y, cizilen[i], 60); c.anchoredPosition = Vector2.zero;
                var tk = COUI.Icon(y, "check", new Vector2(42, 42), Color.white); COUI.Place(tk.rectTransform, new Vector2(.5f, .5f), new Vector2(15, -14), new Vector2(42, 42)); yuva.Add(y); halka.Add(h); tik.Add(tk); grup.Add(COUI.Group(c.gameObject)); y.localScale = Vector3.one * .9f;
            }
        }
        void Update()
        {
            float o = CODunya.I != null ? Mathf.Lerp(.86f, 1f, CODunya.I.Uzunluk) : 1f; if (o != olcek) { olcek = o; kok.localScale = Vector3.one * o; kok.anchoredPosition = new Vector2(0, -207 - 43 * o); }     // kisa ekranda kuculur, hamle satirina yaslanir
            float T = COTime.T, k = 1 - Mathf.Exp(-COTime.Dt * 10); for (int i = 0; i < yuva.Count; i++)
            {
                bool simdi = i == b.SiraN, gitti = i < b.SiraN; float s = simdi ? 1.18f + (COSave.reduceMotion ? 0 : .04f * Mathf.Sin(T * 4.2f)) : gitti ? .74f : .90f; yuva[i].localScale = Vector3.one * Mathf.Lerp(yuva[i].localScale.x, s, k);
                halka[i].enabled = simdi; tik[i].enabled = gitti; grup[i].alpha = Mathf.Lerp(grup[i].alpha, gitti ? .45f : 1, k);
            }
        }
    }

    // davet / aciklama karti
    public class COSiraKart : COWin
    {
        public static void Show(int k, Action basla, Action sonra) { var d = COLevels.GetSira(k); if (d == null) { sonra?.Invoke(); return; } var m = Spawn<COSiraKart>("SiraBende"); m.Kur(k, d, basla, sonra); }
        void Kur(int k, LevelDef d, Action basla, Action sonra)
        {
            BuildBase(new Vector2(880, 1190), false); Badge(COColors.Night, COArt.Icon("sira"), 214);
            var t = Title(COLoc2.T("sira.t"), -178, 60); COUI.Ribbon(cardBg.transform, t, true); var alt = Body(k + " / " + COLevels.SiraSayisi, -256, 46, 32); alt.alignment = TextAnchor.MiddleCenter;
            // ilk uc istek
            var r = COUI.Rect(cardBg.transform, "Ornek"); COUI.Place(r, new Vector2(.5f, 1), new Vector2(0, -388), new Vector2(620, 170)); int n = Mathf.Min(3, d.s.Length);
            for (int i = 0; i < n; i++) { var c = COSiraUI.Cay(r, d.s[i], i == 0 ? 156 : 134, i + 1); c.anchoredPosition = new Vector2((i - (n - 1) * .5f) * 196, 0); if (!COSave.reduceMotion) StartCoroutine(Belir(c, .25f + i * .22f)); if (i < n - 1) { var ok = COUI.Icon(r, "play", new Vector2(40, 40), COColors.InkSoft); ok.rectTransform.anchoredPosition = new Vector2((i - (n - 1) * .5f) * 196 + 100, 0); } }
            var g = Body(COLoc2.T("sira.b"), -500, 250, 34); g.alignment = TextAnchor.UpperCenter; COUI.Fit(g, 24);
            // odul satiri
            var o = COUI.Img(cardBg.transform, "Odul", COArt.Pill, COColors.A(COColors.Gold, .30f)); o.pixelsPerUnitMultiplier = 1.5f; COUI.Place(o.rectTransform, new Vector2(.5f, 1), new Vector2(0, -808), new Vector2(560, 84)); var ot = COUI.Fit(COUI.Txt(o.transform, COLoc2.T("sira.prize"), 34, COColors.Ink, true), 22); COUI.Stretch(ot.rectTransform, 96, 2, 24, 0); var oi = COUI.Icon(o.transform, "star", new Vector2(62, 62), Color.white); COUI.Place(oi.rectTransform, new Vector2(0, .5f), new Vector2(54, 2), new Vector2(62, 62));
            MainButton(COLoc2.T("sira.go"), COColors.Green, COColors.Cream, 196, 560, () => Close(basla));
            var v = COUI.Btn(cardBg.transform, "Sonra", new Vector2(420, 80), new Color(0, 0, 0, 0), () => Close(sonra), null, false); COUI.Place((RectTransform)v.transform, new Vector2(.5f, 0), new Vector2(0, 84), new Vector2(420, 80)); COUI.Label(v, COLoc2.T("sira.later"), 36, COColors.InkSoft, false);
        }
        IEnumerator Belir(RectTransform c, float b) { c.localScale = Vector3.zero; yield return COTime.Wait(b); COAudio.Play("sfx_star", .35f, .05f, 1.3f); yield return COAnim.Pop(c, .35f, .2f); }
    }
}
