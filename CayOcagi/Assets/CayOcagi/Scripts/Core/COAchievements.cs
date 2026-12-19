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
            if (inst == null) return;
            inst.queue.Enqueue(a);
            if (!inst.running) inst.StartCoroutine(inst.Run());
        }

        IEnumerator Run()
        {
            running = true;
            while (queue.Count > 0)
            {
                var a = queue.Dequeue();
                var card = COUI.Img(transform, "Bant", COArt.Pill, COColors.A(COColors.Night, 0.96f));
                var rt = card.rectTransform;
                COUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, 140), new Vector2(860, 150));
                var br = COUI.Img(rt, "Cerceve", COArt.PillBorder, COColors.Gold);
                COUI.Stretch(br.rectTransform);
                var circ = COUI.Img(rt, "Ikon", COArt.Circle, COColors.Gold);
                COUI.Place(circ.rectTransform, new Vector2(0, 0.5f), new Vector2(82, 0), new Vector2(112, 112));
                var ic = COUI.Icon(circ.transform, a.icon, new Vector2(66, 66), COColors.Night);
                ic.rectTransform.anchoredPosition = Vector2.zero;
                var t = COUI.Txt(rt, COLoc.F("ach.new", a.Title), 38, COColors.Cream, true, TextAnchor.MiddleLeft);
                COUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(160, 20), new Vector2(560, 56), new Vector2(0, 0.5f));
                var d = COUI.Txt(rt, a.Desc, 28, COColors.A(COColors.Cream, 0.8f), false, TextAnchor.MiddleLeft);
                COUI.Place(d.rectTransform, new Vector2(0, 0.5f), new Vector2(160, -26), new Vector2(520, 44), new Vector2(0, 0.5f));
                var sg = COUI.Icon(rt, "sugar", new Vector2(52, 52), Color.white);
                COUI.Place(sg.rectTransform, new Vector2(1, 0.5f), new Vector2(-122, 0), new Vector2(52, 52));
                var rw = COUI.Txt(rt, "+" + a.reward, 36, COColors.Gold, true, TextAnchor.MiddleLeft);
                COUI.Place(rw.rectTransform, new Vector2(1, 0.5f), new Vector2(-48, 0), new Vector2(90, 50));
                COAudio.Play("sfx_star", 0.75f, 0f, 1.25f);
                COHaptics.Play(COHaptics.Kind.Success);
                // guvenli alan: centik altina insin
                float topInset = (Screen.height - Screen.safeArea.yMax) / Mathf.Max(1f, ((RectTransform)transform).lossyScale.y);
                float down = -110 - topInset;
                yield return COAnim.Run(0.4f, k => rt.anchoredPosition = new Vector2(0, Mathf.LerpUnclamped(140, down, COAnim.OutBack(k, 1.6f))));
                yield return new WaitForSecondsRealtime(2.4f);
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
            COUI.Stretch(COUI.Img(badge.transform, "Halka", COArt.Ring, COColors.Gold).rectTransform);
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

            const float rowH = 150;
            float y = -10;
            // kazanilanlar once
            var list = new List<COAchievements.Ach>(COAchievements.All);
            list.Sort((a, b) => (COAchievements.Has(b.id) ? 1 : 0).CompareTo(COAchievements.Has(a.id) ? 1 : 0));
            foreach (var a in list)
            {
                bool has = COAchievements.Has(a.id);
                var row = COUI.Img(content, a.id, COArt.CardBg, has ? new Color(1f, 0.95f, 0.82f) : new Color(0.93f, 0.89f, 0.82f));
                COUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(820, rowH - 14), new Vector2(0.5f, 1));
                var rb = COUI.Img(row.transform, "Cerceve", COArt.CardBorder, COColors.A(has ? COColors.Gold : COColors.InkSoft, has ? 0.95f : 0.3f));
                COUI.Stretch(rb.rectTransform);
                // madalya: odule gore bronz / gumus / altin
                Color tier = a.reward >= 80 ? COColors.Gold : a.reward >= 60 ? new Color(0.78f, 0.80f, 0.84f) : new Color(0.80f, 0.52f, 0.28f);
                var circ = COUI.Img(row.transform, "Ikon", COArt.Circle, has ? COColors.Night : COColors.A(COColors.InkSoft, 0.35f));
                COUI.Place(circ.rectTransform, new Vector2(0, 0.5f), new Vector2(76, 0), new Vector2(108, 108));
                var ring = COUI.Img(circ.transform, "Halka", COArt.Ring, has ? tier : COColors.A(COColors.Cream, 0.6f));
                COUI.Stretch(ring.rectTransform, -3, -3, -3, -3);
                var ic = COUI.Icon(circ.transform, a.icon, new Vector2(62, 62), has ? COColors.Gold : COColors.A(COColors.Cream, 0.4f));
                ic.rectTransform.anchoredPosition = new Vector2(0, 2);
                var t = COUI.Fit(COUI.Txt(row.transform, a.Title, 36, COColors.Ink, true, TextAnchor.MiddleLeft), 26);
                COUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(146, 22), new Vector2(470, 50), new Vector2(0, 0.5f));
                var d = COUI.Fit(COUI.Txt(row.transform, a.Desc, 28, COColors.InkSoft, false, TextAnchor.MiddleLeft), 20);
                COUI.Place(d.rectTransform, new Vector2(0, 0.5f), new Vector2(146, -22), new Vector2(470, 44), new Vector2(0, 0.5f));
                if (has)
                {
                    var ck = COUI.Img(row.transform, "Tamam", COArt.Circle, COColors.Green);
                    COUI.Place(ck.rectTransform, new Vector2(1, 0.5f), new Vector2(-70, 0), new Vector2(74, 74));
                    var ci = COUI.Icon(ck.transform, "check", new Vector2(44, 44), COColors.Cream);
                    ci.rectTransform.anchoredPosition = Vector2.zero;
                }
                else
                {
                    // ilerleme cubugu + odul
                    var bar = COUI.Img(row.transform, "Cubuk", COArt.Pill, COColors.A(COColors.Ink, 0.12f));
                    COUI.Place(bar.rectTransform, new Vector2(1, 0.5f), new Vector2(-104, -26), new Vector2(150, 22));
                    var fill = COUI.Img(bar.transform, "Dolu", COArt.Pill, COColors.Tea);
                    float p = Mathf.Clamp01(a.progress());
                    fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.12f, p), 1);
                    fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
                    fill.enabled = p > 0.001f;
                    var sg = COUI.Icon(row.transform, "sugar", new Vector2(44, 44), Color.white);
                    COUI.Place(sg.rectTransform, new Vector2(1, 0.5f), new Vector2(-148, 18), new Vector2(44, 44));
                    var rw = COUI.Txt(row.transform, "+" + a.reward, 30, COColors.Ink, true, TextAnchor.MiddleLeft);
                    COUI.Place(rw.rectTransform, new Vector2(1, 0.5f), new Vector2(-80, 18), new Vector2(90, 44));
                }
                y -= rowH;
            }
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
