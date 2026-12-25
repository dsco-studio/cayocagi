using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Rozetler (basarimlar): cihazda tutulur, kazanilinca seker odulu + ust bant bildirimi.
    // v1.2: Game Center'a "cayocagi.ach.<id>" kimligiyle gonderilir (COGameCenter.Sync).
    public static class COAchievements
    {
        public class Ach
        {
            public string id;
            public string icon;
            public int reward;
            public Func<bool> done;
            public Func<float> progress;      // 0..1 (panelde ilerleme cubugu)
            public string Title => COLoc2.T("ach." + id + ".t");
            public string Desc => COLoc2.T("ach." + id + ".d");
        }

        static int Completed => Mathf.Min(COSave.level - 1, COLevels.Count);
        static int Perfect()
        {
            int n = 0;
            foreach (var c in COSave.stars) if (c == '3') n++;
            return n;
        }
        static int OwnedCount()
        {
            int n = 0;
            foreach (var it in COCollection.All) if (it.price > 0 && COCollection.Owned(it)) n++;
            return n;
        }
        static float R(float v, float max) => Mathf.Clamp01(v / max);

        public static readonly Ach[] All =
        {
            new Ach { id = "first",   icon = "tea",        reward = 20,  done = () => Completed >= 1,   progress = () => R(Completed, 1) },
            new Ach { id = "l25",     icon = "tea",        reward = 40,  done = () => Completed >= 25,  progress = () => R(Completed, 25) },
            new Ach { id = "l50",     icon = "tea",        reward = 60,  done = () => Completed >= 50,  progress = () => R(Completed, 50) },
            new Ach { id = "l100",    icon = "tea",        reward = 80,  done = () => Completed >= 100, progress = () => R(Completed, 100) },
            new Ach { id = "l150",    icon = "tea",        reward = 150, done = () => Completed >= 150, progress = () => R(Completed, 150) },
            new Ach { id = "s100",    icon = "star",       reward = 50,  done = () => COSave.TotalStars() >= 100, progress = () => R(COSave.TotalStars(), 100) },
            new Ach { id = "s300",    icon = "star",       reward = 100, done = () => COSave.TotalStars() >= 300, progress = () => R(COSave.TotalStars(), 300) },
            new Ach { id = "p25",     icon = "star",       reward = 60,  done = () => Perfect() >= 25, progress = () => R(Perfect(), 25) },
            new Ach { id = "combo",   icon = "hint",       reward = 40,  done = () => COSave.combo3 >= 1, progress = () => R(COSave.combo3, 1) },
            new Ach { id = "d7",      icon = "daily",      reward = 60,  done = () => COSave.dailyBest >= 7, progress = () => R(COSave.dailyBest, 7) },
            new Ach { id = "clean20", icon = "check",      reward = 60,  done = () => COSave.bestStreak >= 20, progress = () => R(COSave.bestStreak, 20) },
            new Ach { id = "col6",    icon = "collection", reward = 60,  done = () => OwnedCount() >= 6, progress = () => R(OwnedCount(), 6) },
            new Ach { id = "sugar",   icon = "sugar",      reward = 40,  done = () => COSave.sugarMelted >= 20, progress = () => R(COSave.sugarMelted, 20) },
            new Ach { id = "lid",     icon = "lid",        reward = 50,  done = () => COSave.lidsOpened >= 10, progress = () => R(COSave.lidsOpened, 10) },
            new Ach { id = "ord1",    icon = "samovar",    reward = 40,  done = () => COSave.stOrders >= 1, progress = () => R(COSave.stOrders, 1) },
            new Ach { id = "week4",   icon = "samovar",    reward = 120, done = () => COSave.stWeeks >= 4, progress = () => R(COSave.stWeeks, 4) },
            new Ach { id = "sets",    icon = "collection", reward = 300, done = () => COCollection.SetsClaimed() >= 4, progress = () => R(COCollection.SetsClaimed(), 4) },
        };

        public static bool Has(string id)
        {
            foreach (var s in COSave.ach.Split(',')) if (s == id) return true;
            return false;
        }

        public static int EarnedCount()
        {
            int n = 0;
            foreach (var a in All) if (Has(a.id)) n++;
            return n;
        }

        // olaylardan sonra cagrilir: yeni kazanilanlari isaretler, odulu verir, bildirir
        public static void Check()
        {
            bool any = false;
            foreach (var a in All)
            {
                if (Has(a.id) || !a.done()) continue;
                COSave.ach = string.IsNullOrEmpty(COSave.ach) ? a.id : COSave.ach + "," + a.id;
                COSave.coins += a.reward;
                COAchBanner.Enqueue(a);
                any = true;
            }
            if (any)
            {
                COSave.Save();
                COGameCenter.Sync();
                if (COApp.I != null) { COApp.I.Hud.AnimateCoinsTo(COSave.coins, 0.6f); COApp.I.RefreshHome(); }
            }
        }
    }

    // Ustten kayan rozet bandi (sirayla, oyunu durdurmaz)
    public class COAchBanner : MonoBehaviour
    {
        static COAchBanner inst;
        readonly Queue<COAchievements.Ach> queue = new Queue<COAchievements.Ach>();
        bool running;

        public static void Create(Transform canvas)
        {
            var rt = COUI.Rect(canvas, "RozetBandi");
            COUI.Stretch(rt);
            inst = rt.gameObject.AddComponent<COAchBanner>();
        }

        public static void Enqueue(COAchievements.Ach a)
        {
            if (inst == null || CODebugTour.VideoMode) return;      // tanitim videosunda bildirim cikmasin
            inst.queue.Enqueue(a);
            if (!inst.running) inst.StartCoroutine(inst.Run());
        }

        IEnumerator Run()
        {
            running = true;
            while (queue.Count > 0)
            {
                var a = queue.Dequeue();
                var card = COUI.Img(transform, "Bant", COArt.Pill, new Color(0, 0, 0, 0));
                var rt = card.rectTransform;
                COUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, 140), new Vector2(860, 150));
                var zemin = COUI.Img(rt, "Zemin", COArt.Pill, COColors.A(COColors.Night, 0.96f));
                COUI.Stretch(zemin.rectTransform, 11, 11, 11, 11);               // koseler cercevenin altinda kalsin (disari tasiyordu)
                var br = COUI.Img(rt, "Cerceve", COArt.PillBorder, COColors.Gold);
                COUI.Stretch(br.rectTransform);
                var circ = COUI.Img(rt, "Ikon", COArt.Circle, COColors.Gold);
                COUI.Place(circ.rectTransform, new Vector2(0, 0.5f), new Vector2(82, 0), new Vector2(104, 104));
                var ic = COUI.Icon(circ.transform, a.icon, new Vector2(64, 64), COColors.Night);
                ic.rectTransform.anchoredPosition = Vector2.zero;
                // sagda odul: yazi saga dayali, para simgesi yazinin hemen solunda; ad ve aciklama kalan yere sigar
                var rw = COUI.Txt(rt, "+" + a.reward, 36, COColors.Gold, true, TextAnchor.MiddleRight);
                COUI.Place(rw.rectTransform, new Vector2(1, 0.5f), new Vector2(-46, 0), new Vector2(150, 50), new Vector2(1, 0.5f));
                float odul = Mathf.Min(150, rw.preferredWidth), yer = 860 - 156 - (46 + odul + 74);
                var sg = COUI.Icon(rt, "sugar", new Vector2(52, 52), Color.white);
                COUI.Place(sg.rectTransform, new Vector2(1, 0.5f), new Vector2(-46 - odul - 34, 0), new Vector2(52, 52));
                var t = COUI.Txt(rt, COLoc.F("ach.new", a.Title), 38, COColors.Cream, true, TextAnchor.MiddleLeft);
                COUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(156, 20), new Vector2(yer, 56), new Vector2(0, 0.5f));
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 20; t.resizeTextMaxSize = 38; t.verticalOverflow = VerticalWrapMode.Truncate;   // uzun rozet adi ikinci satira tasip aciklamaya binmesin
                var d = COUI.Txt(rt, a.Desc, 28, COColors.A(COColors.Cream, 0.8f), false, TextAnchor.MiddleLeft);
                COUI.Place(d.rectTransform, new Vector2(0, 0.5f), new Vector2(156, -26), new Vector2(yer, 44), new Vector2(0, 0.5f));
                d.resizeTextForBestFit = true; d.resizeTextMinSize = 17; d.resizeTextMaxSize = 28; d.verticalOverflow = VerticalWrapMode.Truncate;
                COAudio.Play("sfx_star", 0.75f, 0f, 1.25f);
                COHaptics.Play(COHaptics.Kind.Success);
                // guvenli alan: centik altina insin
                float topInset = (Screen.height - COKenar.Alan.yMax) / Mathf.Max(1f, ((RectTransform)transform).lossyScale.y);
                float down = -110 - topInset;
                yield return COAnim.Run(0.4f, k => rt.anchoredPosition = new Vector2(0, Mathf.LerpUnclamped(140, down, COAnim.OutBack(k, 1.6f))));
                yield return COTime.Wait(2.4f);
                yield return COAnim.Run(0.3f, k => rt.anchoredPosition = new Vector2(0, Mathf.Lerp(down, 160, COAnim.InCubic(k))));
                Destroy(card.gameObject);
            }
            running = false;
        }
    }

    // Rozetler penceresi
    public class COAchPanel : COModal
    {
        public static void Show()
        {
            var m = Spawn<COAchPanel>("Rozetler");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var badge = COUI.Img(cardBg.transform, "Rozet", COArt.Circle, COColors.Night);
            COUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            COUI.GoldRing(badge.transform);
            var bi = COUI.Icon(badge.transform, "trophy", new Vector2(120, 120), COColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 4);
            StartCoroutine(COAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(COLoc.T("ach.title"), -170, 62);
            Body(COLoc.F("ach.sub", COAchievements.EarnedCount(), COAchievements.All.Length), -222, 50, 32).alignment = TextAnchor.MiddleCenter;

            var view = COUI.Img(cardBg.transform, "Gorunum", COArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -290);
            view.gameObject.AddComponent<RectMask2D>();
            var content = COUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 30;

            // 3 sutunlu madalya izgarasi: kazanilan = parlak altin madalyon, kilitli = tas madalyon + ilerleme
            const int cols = 3;
            const float tw = 264, th = 394, gx = 276, gy = 408;      // aciklama uc satira cikarsa da basliga ve cubuga degmez
            var list = new List<COAchievements.Ach>(COAchievements.All);
            list.Sort((a, b) => (COAchievements.Has(b.id) ? 1 : 0).CompareTo(COAchievements.Has(a.id) ? 1 : 0));
            for (int i = 0; i < list.Count; i++)
            {
                var a = list[i];
                bool has = COAchievements.Has(a.id);
                int r = i / cols, c = i % cols;
                var tile = COUI.Img(content, a.id, COArt.CardBg, has ? new Color(1f, 0.94f, 0.78f) : new Color(1f, 0.97f, 0.91f));
                COUI.Place(tile.rectTransform, new Vector2(0.5f, 1), new Vector2((c - 1) * gx, -8 - r * gy), new Vector2(tw, th), new Vector2(0.5f, 1));
                var tb = COUI.Img(tile.transform, "Cerceve", COArt.CardBorder, has ? COColors.Gold : COColors.A(COColors.GoldDark, 0.4f));
                COUI.Stretch(tb.rectTransform);
                // madalyon
                var med = COUI.Img(tile.transform, "Madalyon", COArt.Node(has ? "gold" : "locked"), Color.white);
                med.preserveAspect = true;
                COUI.Place(med.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(170, 170));
                var inner = COUI.Img(med.transform, "Ic", COArt.Circle, has ? COColors.Night : COColors.A(COColors.Ink, 0.55f));
                COUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, has ? 0 : 6), new Vector2(76, 76));
                var ic = COUI.Icon(inner.transform, a.icon, new Vector2(50, 50), has ? COColors.Gold : COColors.A(COColors.Cream, 0.75f));
                ic.rectTransform.anchoredPosition = new Vector2(0, 1);
                if (has) med.gameObject.AddComponent<COBob>();
                var t = COUI.Txt(tile.transform, a.Title, 30, COColors.Ink, true);
                COUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -206), new Vector2(tw - 24, 40), new Vector2(0.5f, 1));
                COUI.Fit(t, 18);
                var d = COUI.Txt(tile.transform, a.Desc, 23, COColors.InkSoft, false);
                COUI.Place(d.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(tw - 26, 78), new Vector2(0.5f, 1));
                d.resizeTextForBestFit = true; d.resizeTextMinSize = 16; d.resizeTextMaxSize = 23; d.lineSpacing = 0.9f; d.verticalOverflow = VerticalWrapMode.Truncate;
                // alt: kazanildi seridi ya da ilerleme cubugu + odul
                if (has)
                {
                    var ok = COUI.Img(tile.transform, "Tamam", COArt.Pill, COColors.Green);
                    COUI.Place(ok.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(tw - 50, 50));
                    var ck = COUI.Icon(ok.transform, "check", new Vector2(34, 34), COColors.Cream);
                    var ot = COUI.Txt(ok.transform, "+" + a.reward, 28, COColors.Cream, true);
                    COUI.CenterRow(ck, ot, 6);
                }
                else
                {
                    float p = Mathf.Clamp01(a.progress());
                    var bar = COUI.Img(tile.transform, "Cubuk", COArt.Pill, COColors.A(COColors.Ink, 0.14f));
                    COUI.Place(bar.rectTransform, new Vector2(0.5f, 0), new Vector2(-34, 40), new Vector2(150, 34));
                    var fill = COUI.Img(bar.transform, "Dolu", COArt.Pill, COColors.Tea);
                    fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.18f, p), 1);
                    fill.rectTransform.offsetMin = new Vector2(3, 3); fill.rectTransform.offsetMax = new Vector2(-3, -3);
                    fill.enabled = p > 0.001f;
                    var pt = COUI.Txt(bar.transform, Mathf.FloorToInt(p * 100) + "%", 22, COColors.Ink, true);
                    COUI.Stretch(pt.rectTransform, 0, 1, 0, 0);
                    var rwp = COUI.Img(tile.transform, "Odul", COArt.Pill, COColors.A(COColors.Gold, 0.35f));
                    COUI.Place(rwp.rectTransform, new Vector2(0.5f, 0), new Vector2(82, 40), new Vector2(82, 40));
                    var rw = COUI.Txt(rwp.transform, "+" + a.reward, 22, COColors.Ink, true);
                    COUI.Stretch(rw.rectTransform, 0, 1, 0, 0);
                }
            }
            float y = -(((list.Count + cols - 1) / cols) * gy + 20);
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
