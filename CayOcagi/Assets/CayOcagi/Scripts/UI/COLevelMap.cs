using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Bolum haritasi: 150 bolum, 5 sutun. Bitenler yildizlariyla, siradaki yesil ve nabiz atar, ilerisi kilitli.
    // Biten bolume dokununca tekrar oynanir (ilerleme degismez; yalnizca yeni yildizlar odullendirilir).
    public class COLevelMap : COModal
    {
        const int Cols = 5;
        const float Cell = 158, RowH = 190;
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

            var view = COUI.Img(cardBg.transform, "Gorunum", COArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(24, 36); vrt.offsetMax = new Vector2(-24, -286);
            view.gameObject.AddComponent<RectMask2D>();
            var content = COUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.decelerationRate = 0.12f;

            int n = to > 0 ? Mathf.Min(to, COLevels.Count) : COLevels.Count;
            int done = Mathf.Min(COSave.level - 1, n);
            int cnt = n - from + 1;
            int rows = (cnt + Cols - 1) / Cols;
            for (int i = from; i <= n; i++)
            {
                int r = (i - from) / Cols, c = (i - from) % Cols;
                var pos = new Vector2((c - (Cols - 1) * 0.5f) * Cell, -RowH * 0.5f - r * RowH);
                Cell1(content, i, pos, i <= done, i == done + 1);
            }
            float h = rows * RowH + 120;
            var foot = COUI.Txt(content, COLoc2.T("map.master"), 28, COColors.InkSoft);
            COUI.Place(foot.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -rows * RowH - 50), new Vector2(780, 70));
            content.sizeDelta = new Vector2(0, h);
            StartCoroutine(ScrollToCurrent(content, vrt, Mathf.Max(0, done - from + 1)));
        }

        void Cell1(RectTransform content, int i, Vector2 pos, bool finished, bool isNext)
        {
            var d = COLevels.Get(i);
            bool hard = COLevels.IsHard(d);
            bool locked = !finished && !isNext;
            Color face = isNext ? COColors.Green : finished ? COColors.Cream : COColors.A(COColors.CreamDark, 0.75f);
            var b = COUI.Btn(content, "B" + i, new Vector2(124, 124), face, () => Pick(i, locked), COArt.BtnCircle, !locked);
            var rt = (RectTransform)b.transform;
            COUI.Place(rt, new Vector2(0.5f, 1), pos + new Vector2(0, 14), new Vector2(124, 124));
            var faceT = b.transform.Find("Yuz");
            var ring = COUI.Img(faceT, "Halka", COArt.Ring, hard ? COColors.Tea : COColors.A(COColors.Gold, locked ? 0.35f : 0.85f));
            COUI.Stretch(ring.rectTransform);
            var t = COUI.Txt(faceT, i.ToString(), locked ? 38 : 44, isNext ? COColors.Cream : locked ? COColors.A(COColors.InkSoft, 0.6f) : COColors.Ink, true);
            COUI.Stretch(t.rectTransform, 0, 8, 0, 0);
            // yeni mekanik isareti
            string mech = d.tag == "intro_hidden" ? "question" : d.tag == "intro_mix" ? "tea" : d.tag == "intro_sugar" ? "sugar" : d.tag == "intro_lid" ? "lid" : null;
            if (mech != null)
            {
                var mb = COUI.Img(faceT, "Mekanik", COArt.Circle, COColors.Night);
                COUI.Place(mb.rectTransform, new Vector2(1, 1), new Vector2(-14, -14), new Vector2(48, 48));
                var mi = COUI.Icon(mb.transform, mech, new Vector2(32, 32), mech == "sugar" ? Color.white : COColors.Gold);
                mi.rectTransform.anchoredPosition = Vector2.zero;
            }
            // yildizlar
            if (finished)
            {
                int s = COSave.StarsOf(i);
                for (int k = 0; k < 3; k++)
                {
                    var si = COUI.Icon(content, "star", new Vector2(36, 36), k < s ? COColors.Gold : COColors.A(COColors.InkSoft, 0.22f));
                    COUI.Place(si.rectTransform, new Vector2(0.5f, 1), pos + new Vector2((k - 1) * 34, -62 + (k == 1 ? -4 : 0)), new Vector2(36, 36));
                }
            }
            if (isNext) { current = rt; rt.gameObject.AddComponent<COMapPulse>(); }
        }

        void Pick(int i, bool locked)
        {
            if (locked) { COAudio.Error(); return; }
            Close(() => COApp.I.PlayLevel(i));
        }

        IEnumerator ScrollToCurrent(RectTransform content, RectTransform view, int done)
        {
            yield return null;
            int row = Mathf.Clamp(done / Cols, 0, 999);
            float target = row * RowH - view.rect.height * 0.4f;
            float max = Mathf.Max(0, content.sizeDelta.y - view.rect.height);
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
