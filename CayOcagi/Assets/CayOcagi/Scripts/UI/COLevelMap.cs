using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Bolum haritasi: 150 bolum, 5 sutun. Bitenler yildizlariyla, siradaki yesil ve nabiz atar, ilerisi kilitli.
    // Biten bolume dokununca tekrar oynanir (ilerleme degismez; yalnizca yeni yildizlar odullendirilir).
    public class COLevelMap : COModal
    {
        RectTransform current;
        int from = 1, to;                 // v2.0: duragin bolum araligi
        string cityTitle;

        public static void Show() => Show(1, 0, null);

        public static void Show(int from, int to, string title)
        {
            var m = Spawn<COLevelMap>("Bolumler");
            m.from = Mathf.Max(1, from); m.to = to; m.cityTitle = title;
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var badge = COUI.Img(cardBg.transform, "Rozet", COArt.Circle, COColors.Night);
            COUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            COUI.Stretch(COUI.Img(badge.transform, "Halka", COArt.Ring, COColors.Gold).rectTransform);
            var bi = COUI.Icon(badge.transform, "map", new Vector2(118, 118), COColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 2);
            StartCoroutine(COAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            // toplam yildiz
            var pill = COUI.Img(cardBg.transform, "Yildiz", COArt.Pill, COColors.CreamDark);
            COUI.Place(pill.rectTransform, new Vector2(0, 1), new Vector2(140, -70), new Vector2(220, 80));
            var si = COUI.Icon(pill.transform, "star", new Vector2(54, 54), COColors.Gold);
            COUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 2), new Vector2(54, 54));
            var st = COUI.Txt(pill.transform, COSave.TotalStars() + "/" + COLevels.Count * 3, 30, COColors.Ink, true);
            COUI.Stretch(st.rectTransform, 64, 2, 8, 0);

            Title(string.IsNullOrEmpty(cityTitle) ? COLoc.T("map.title") : cityTitle, -170, 62);
            Body(COLoc.T("map.sub"), -222, 50, 30).alignment = TextAnchor.MiddleCenter;

            // durak gorseli (kaydirilmaz) + uzerinde kivrilan bolum yolu (asagidan yukari)
            var frame = COUI.Img(cardBg.transform, "Cerceve", COArt.Round, COColors.GoldDark);
            var frt = frame.rectTransform;
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
            frt.offsetMin = new Vector2(18, 18); frt.offsetMax = new Vector2(-18, -278);
            var view = COUI.Img(frt, "Gorunum", COArt.Round, Color.white, true);
            var vrt = view.rectTransform;
            COUI.Stretch(vrt, 6, 6, 6, 6);
            view.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            int stop = COJourney.StopOf(Mathf.Max(1, from));
            var bgSpr = COArt.Get(COJourney.Image(stop));
            if (bgSpr != null)
            {
                var bg = COUI.Img(vrt, "Manzara", bgSpr, new Color(0.93f, 0.93f, 0.93f, 1));
                var bgrt = bg.rectTransform;
                bgrt.anchorMin = bgrt.anchorMax = new Vector2(0.5f, 0.5f);
                var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = bgSpr.rect.width / bgSpr.rect.height;
            }
            // kenarlarda hafif karartma: yazilar ve dugumler resmin ustunde okunur kalsin
            var veil = COUI.Img(vrt, "Ortu", COArt.Px, new Color(0.08f, 0.05f, 0.03f, 0.18f));
            COUI.Stretch(veil.rectTransform);

            var content = COUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.decelerationRate = 0.12f;

            int n = to > 0 ? Mathf.Min(to, COLevels.Count) : COLevels.Count;
            int done = Mathf.Min(COSave.level - 1, n);
            int cnt = Mathf.Max(1, n - from + 1);
            float h = cnt * Step + PadTop + PadBottom;
            content.sizeDelta = new Vector2(0, h);

            // once yol noktalari (dugumlerin altinda kalsin)
            var dots = COUI.Rect(content, "Yol");
            COUI.Stretch(dots);
            for (int i = from; i < n; i++)
            {
                Vector2 p0 = NodePos(i - from, h), p1 = NodePos(i - from + 1, h);
                bool walked = i + 1 <= done + 1;
                for (int k = 1; k <= 3; k++)
                {
                    var q = Vector2.Lerp(p0, p1, k / 4f);
                    var sh = COUI.Img(dots, "G", COArt.Circle, new Color(0.1f, 0.05f, 0.02f, 0.45f));
                    COUI.Place(sh.rectTransform, new Vector2(0.5f, 1), q + new Vector2(0, -3), new Vector2(26, 26));
                    var dt = COUI.Img(dots, "N", COArt.Circle, walked ? COColors.Gold : COColors.A(COColors.Cream, 0.92f));
                    COUI.Place(dt.rectTransform, new Vector2(0.5f, 1), q, new Vector2(20, 20));
                }
            }
            for (int i = from; i <= n; i++)
                Cell1(content, i, NodePos(i - from, h), i <= done, i == done + 1);

            var foot = COUI.Txt(content, COLoc2.T("map.master"), 28, COColors.Cream);
            foot.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.7f);
            COUI.Place(foot.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -48), new Vector2(760, 70));
            StartCoroutine(ScrollToCurrent(content, vrt, Mathf.Clamp(done + 1 - from, 0, cnt - 1), h));
        }

        const float Step = 150, PadTop = 150, PadBottom = 130, Swing = 250;

        // k. dugumun konumu: alttan baslar, yukari dogru yilan gibi kivrilir
        static Vector2 NodePos(int k, float h)
        {
            float y = -(h - PadBottom - k * Step);
            float x = Mathf.Sin(k * Mathf.PI / 3f) * Swing;   // duzenli S: 0, +, +, 0, -, -
            return new Vector2(x, y);
        }

        void Cell1(RectTransform content, int i, Vector2 pos, bool finished, bool isNext)
        {
            var d = COLevels.Get(i);
            bool hard = COLevels.IsHard(d), vhard = COLevels.IsVeryHard(d);
            bool locked = !finished && !isNext;
            const float S = 124;            // dairenin capi
            const float L = S * 1.3f;       // gorsel tuvali (daire tam ortada, kilit/sus payi)
            // yapay zeka madalyon dugumleri: krem (gecilmis), altin (3 yildiz), yesil (siradaki),
            // kirmizi/bordo (zor/cok zor), tas (kilitli)
            string kind = locked ? "locked" : isNext ? "green" : vhard ? "vhard" : hard ? "red" : "cream";
            if (finished && !hard && COSave.StarsOf(i) >= 3) kind = "gold";
            var shd = COUI.Img(content, "G" + i, COArt.Circle, new Color(0.08f, 0.04f, 0.02f, 0.38f));
            COUI.Place(shd.rectTransform, new Vector2(0.5f, 1), pos + new Vector2(0, -S * 0.42f), new Vector2(S * 0.95f, S * 0.32f));
            var b = COUI.Btn(content, "B" + i, new Vector2(L, L), Color.white, () => Pick(i, locked), COArt.Node(kind), false);
            var rt = (RectTransform)b.transform;
            COUI.Place(rt, new Vector2(0.5f, 1), pos, new Vector2(L, L));
            var faceT = b.transform.Find("Yuz");
            faceT.GetComponent<Image>().preserveAspect = true;
            bool light = kind == "cream" || kind == "gold";
            var t = COUI.Txt(faceT, i.ToString(), i >= 100 ? 40 : 48, light ? COColors.Ink : COColors.Cream, true);
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            COUI.Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, kind == "locked" ? 8 : 0), new Vector2(S, S * 0.6f));
            if (!light)
            {
                var ol = t.gameObject.AddComponent<Outline>();
                ol.effectColor = new Color(0.1f, 0.03f, 0.01f, 0.75f);
                ol.effectDistance = new Vector2(2, -2);
            }
            if (kind == "locked") t.color = COColors.A(COColors.Cream, 0.9f);
            // zor bolum: dairenin alt kenarinda kucuk kirmizi serit
            if (hard && !locked)
            {
                var hb = COUI.Img(faceT, "Zor", COArt.Pill, vhard ? COColors.TeaDark : COColors.Tea);
                COUI.Place(hb.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -S * 0.5f), new Vector2(78, 30));
                var ht = COUI.Txt(hb.transform, vhard ? "!!" : "!", 24, COColors.Cream, true);
                COUI.Stretch(ht.rectTransform);
            }
            // yeni mekanik isareti: dairenin sag ust kenari
            string mech = d.tag == "intro_hidden" ? "question" : d.tag == "intro_mix" ? "tea" : d.tag == "intro_sugar" ? "sugar" : d.tag == "intro_lid" ? "lid" : null;
            if (mech != null)
            {
                var mb = COUI.Img(faceT, "Mekanik", COArt.Circle, COColors.Night);
                COUI.Place(mb.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(S * 0.38f, S * 0.38f), new Vector2(50, 50));
                COUI.Stretch(COUI.Img(mb.transform, "H", COArt.Ring, COColors.Gold).rectTransform);
                var mi = COUI.Icon(mb.transform, mech, new Vector2(32, 32), mech == "sugar" ? Color.white : COColors.Gold);
                mi.rectTransform.anchoredPosition = Vector2.zero;
            }
            // yildizlar: dugumun ustunde yay
            if (finished)
            {
                int s = COSave.StarsOf(i);
                for (int k = 0; k < 3; k++)
                {
                    var si = COUI.Icon(content, "star", new Vector2(40, 40), k < s ? COColors.Gold : COColors.A(COColors.Cream, 0.55f));
                    COUI.Place(si.rectTransform, new Vector2(0.5f, 1), pos + new Vector2((k - 1) * 38, 62 + (k == 1 ? 8 : 0)), new Vector2(40, 40));
                }
            }
            if (isNext)
            {
                current = rt;
                rt.gameObject.AddComponent<COMapPulse>();
                // Usta siradaki bolumun yaninda bekler
                var u = COUsta.Portrait(content, COUsta.Mood.Smile, 96);
                float side = pos.x > 0 ? -1 : 1;
                COUI.Place(u, new Vector2(0.5f, 1), pos + new Vector2(side * 140, 0), new Vector2(96, 96));
            }
        }

        void Pick(int i, bool locked)
        {
            if (locked) { COAudio.Error(); return; }
            Close(() => COApp.I.PlayLevel(i));
        }

        IEnumerator ScrollToCurrent(RectTransform content, RectTransform view, int k, float h)
        {
            yield return null;
            float nodeTop = -NodePos(k, h).y;
            float target = nodeTop - view.rect.height * 0.55f;
            float max = Mathf.Max(0, h - view.rect.height);
            content.anchoredPosition = new Vector2(0, Mathf.Clamp(target, 0, max));
        }
    }

    // siradaki bolum butonu: yavas nabiz
    public class COMapPulse : MonoBehaviour
    {
        void Update()
        {
            float s = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 3.2f);
            transform.localScale = new Vector3(s, s, 1);
        }
    }
}
