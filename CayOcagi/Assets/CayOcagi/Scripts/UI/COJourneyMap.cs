using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v2.0: Cay yolculugu haritasi. 8 durak (Rize -> Istanbul) alt alta kartlar halinde; ustte Istanbul, altta Rize
    // (yolculuk asagidan yukari). Acik duraga dokununca o duragin bolumleri (COLevelMap) acilir.
    public class COJourneyMap : COModal
    {
        const float PanelW = 880, PanelH = 520, Gap = 70;

        public static void Show()
        {
            var m = Spawn<COJourneyMap>("Yolculuk");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(960, 1720), true);
            cardBg.sprite = COArt.CardBg;
            cardBg.color = COColors.Night;
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 96, COColors.Cream, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-72, -72), new Vector2(96, 96));
            var t = Title(COLoc2.T("map.journey"), -70, 60);
            t.color = COColors.Cream;
            var sub = Body(COLoc2.F("map.journeySub", COJourney.CompletedLevels, COJourney.EndOf(COJourney.Count - 1)), -132, 50, 30);
            sub.color = COColors.A(COColors.Cream, 0.8f);

            var view = COUI.Img(cardBg.transform, "Gorunum", COArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(20, 24); vrt.offsetMax = new Vector2(-20, -200);
            view.gameObject.AddComponent<RectMask2D>();
            var content = COUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.decelerationRate = 0.12f;

            int n = COJourney.Count, cur = COJourney.CurrentStop;
            // ustte son durak (Istanbul), altta ilk (Rize)
            for (int k = 0; k < n; k++)
            {
                int stop = n - 1 - k;
                float y = -40 - k * (PanelH + Gap);
                Panel(content, stop, y, stop == cur);
                if (k < n - 1) Dots(content, y - PanelH, COJourney.Reached(stop - 1));
            }
            content.sizeDelta = new Vector2(0, n * (PanelH + Gap) + 40);
            StartCoroutine(ScrollTo(content, vrt, n - 1 - cur));
        }

        void Panel(RectTransform content, int stop, float y, bool current)
        {
            bool unlocked = COJourney.Unlocked(stop), reached = COJourney.Reached(stop);
            var frame = COUI.Img(content, "Durak" + stop, COArt.Round, current ? COColors.Gold : COColors.A(COColors.Cream, unlocked ? 0.9f : 0.35f), true);
            COUI.Place(frame.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(PanelW, PanelH), new Vector2(0.5f, 1));
            var btn = frame.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => Pick(stop));

            // sehir resmi (9:16 gorselin ortasi, kartin oranina kirpilir)
            var spr = COArt.Get(COJourney.Image(stop));
            var raw = new GameObject("Resim", typeof(RectTransform)).AddComponent<RawImage>();
            raw.transform.SetParent(frame.transform, false);
            COUI.Stretch(raw.rectTransform, 10, 10, 10, 10);
            raw.raycastTarget = false;
            if (spr != null)
            {
                raw.texture = spr.texture;
                float aspect = (PanelW - 20) / (PanelH - 20);              // kart en/boy
                float vh = Mathf.Clamp01((1080f / aspect) / 1920f);       // dokunun gorunen yuksekligi (0..1)
                raw.uvRect = new Rect(0, 0.5f - vh * 0.5f, 1, vh);
            }
            raw.color = unlocked ? Color.white : new Color(0.35f, 0.35f, 0.38f, 1f);

            // alt bant: ad, bolum araligi, ilerleme
            var band = COUI.Img(frame.transform, "Bant", COArt.Px, new Color(0.06f, 0.09f, 0.08f, 0.72f));
            COUI.Place(band.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(PanelW - 20, 132), new Vector2(0.5f, 0));
            var name = COUI.Txt(band.transform, (stop + 1) + ". " + COJourney.Name(stop), 46, COColors.Cream, true, TextAnchor.MiddleLeft);
            COUI.Place(name.rectTransform, new Vector2(0, 1), new Vector2(30, -12), new Vector2(560, 60), new Vector2(0, 1));
            var range = COUI.Txt(band.transform, COLoc2.F("map.range", COJourney.StartOf(stop), COJourney.EndOf(stop)), 28, COColors.A(COColors.Cream, 0.8f), true, TextAnchor.MiddleRight);
            COUI.Place(range.rectTransform, new Vector2(1, 1), new Vector2(-30, -14), new Vector2(320, 56), new Vector2(1, 1));
            // ilerleme cubugu
            var bar = COUI.Img(band.transform, "Cubuk", COArt.Pill, COColors.A(COColors.Cream, 0.22f));
            COUI.Place(bar.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 22), new Vector2(PanelW - 80, 30), new Vector2(0.5f, 0));
            float p = COJourney.Progress(stop);
            if (p > 0.001f)
            {
                var fill = COUI.Img(bar.transform, "Dolu", COArt.Pill, reached ? COColors.Green : COColors.Gold);
                var frt = fill.rectTransform;
                frt.anchorMin = new Vector2(0, 0); frt.anchorMax = new Vector2(Mathf.Max(0.06f, p), 1);
                frt.offsetMin = Vector2.zero; frt.offsetMax = Vector2.zero;
            }

            if (!unlocked)
            {
                var lk = COUI.Icon(frame.transform, "lock", new Vector2(150, 150), Color.white);
                COUI.Place(lk.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(150, 150));
            }
            else if (reached)
            {
                var ck = COUI.Img(frame.transform, "Tamam", COArt.Circle, COColors.Green);
                COUI.Place(ck.rectTransform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(100, 100));
                var ci = COUI.Icon(ck.transform, "check", new Vector2(70, 70), Color.white);
                ci.rectTransform.anchoredPosition = Vector2.zero;
            }
            if (current && !reached)
            {
                // "Buradasin": Usta portresi + pin
                var pin = COUI.Icon(frame.transform, "pin", new Vector2(120, 120), Color.white);
                COUI.Place(pin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 110), new Vector2(120, 120));
                pin.gameObject.AddComponent<COMapPulse>();
                var here = COUI.Img(frame.transform, "Burada", COArt.Pill, COColors.Gold);
                COUI.Place(here.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(300, 64));
                var ht = COUI.Txt(here.transform, COLoc2.T("map.here"), 32, COColors.Ink, true);
                COUI.Stretch(ht.rectTransform, 0, 2, 0, 0);
            }
        }

        void Dots(RectTransform content, float yTop, bool lit)
        {
            for (int i = 0; i < 3; i++)
            {
                var d = COUI.Img(content, "Nokta", COArt.Circle, lit ? COColors.Gold : COColors.A(COColors.Cream, 0.3f));
                COUI.Place(d.rectTransform, new Vector2(0.5f, 1), new Vector2(0, yTop - 16 - i * 20), new Vector2(14, 14));
            }
        }

        void Pick(int stop)
        {
            if (!COJourney.Unlocked(stop)) { COAudio.Error(); COToast.Show(COLoc2.F("map.locked", COJourney.StartOf(stop))); return; }
            COAudio.Play("sfx_tap", 0.7f);
            Close(() => COLevelMap.Show(COJourney.StartOf(stop), COJourney.EndOf(stop), COJourney.Name(stop)));
        }

        IEnumerator ScrollTo(RectTransform content, RectTransform view, int index)
        {
            yield return null;
            float target = index * (PanelH + Gap) - (view.rect.height - PanelH) * 0.5f;
            float max = Mathf.Max(0, content.sizeDelta.y - view.rect.height);
            content.anchoredPosition = new Vector2(0, Mathf.Clamp(target, 0, max));
        }
    }

    // v2.0: Durak kutlamasi: sehir resmi, "X'e vardin!", cay bilgisi, odul.
    public class COStopCard : COModal
    {
        public static void Show(int stop, Action onDone)
        {
            var m = Spawn<COStopCard>("Durak");
            m.Build(stop, onDone);
        }

        void Build(int stop, Action onDone)
        {
            BuildBase(new Vector2(900, 1500), false);
            var spr = COArt.Get(COJourney.Image(stop));
            var raw = new GameObject("Resim", typeof(RectTransform)).AddComponent<RawImage>();
            raw.transform.SetParent(cardBg.transform, false);
            COUI.Place(raw.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(840, 620), new Vector2(0.5f, 1));
            raw.raycastTarget = false;
            if (spr != null) { raw.texture = spr.texture; float vh = (1080f / (840f / 620f)) / 1920f; raw.uvRect = new Rect(0, 0.55f - vh * 0.5f, 1, vh); }
            var usta = COUsta.Portrait(cardBg.transform, COUsta.Mood.Cheer, 240);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, -560), new Vector2(240, 240));
            Title(COLoc2.F("stop.title", COJourney.Name(stop)), -800, 60);
            Body(COJourney.Fact(stop), -880, 200, 32);
            // odul satiri
            var row = COUI.Rect(cardBg.transform, "Odul");
            COUI.Place(row, new Vector2(0.5f, 0), new Vector2(0, 330), new Vector2(760, 110));
            var sg = COUI.Icon(row, "sugar", new Vector2(96, 96), Color.white);
            COUI.Place(sg.rectTransform, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(96, 96));
            var amt = COUI.Txt(row, "+" + COJourney.StopBonus, 56, COColors.Ink, true, TextAnchor.MiddleLeft);
            COUI.Place(amt.rectTransform, new Vector2(0, 0.5f), new Vector2(120, 0), new Vector2(220, 90), new Vector2(0, 0.5f));
            string[] ic = { "undo", "strainer", "addglass", "hint" };
            for (int i = 0; i < ic.Length; i++)
            {
                var b = COUI.Icon(row, ic[i], new Vector2(84, 84), Color.white);
                COUI.Place(b.rectTransform, new Vector2(1, 0.5f), new Vector2(-370 + i * 100, 0), new Vector2(84, 84));
                var p1 = COUI.Txt(b.transform, "+1", 28, COColors.TeaDark, true);
                COUI.Place(p1.rectTransform, new Vector2(1, 0), new Vector2(-6, 10), new Vector2(60, 36));
            }
            MainButton(COLoc2.T("btn.great"), COColors.Green, COColors.Cream, 150, 560, () => Close(onDone));
            COAudio.Win();
            COFx.I.Confetti(new Vector3(0, 6, 0), 8, 60);
        }
    }
}
