using System;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v1.2: Cay Defteri. Her 10 bolumde bir yeni sayfa acilir (10, 20, ... 150): cay kulturunden kisa, dogru bilgiler.
    // Metinler COLoc'ta "book.<n>.t" (baslik) ve "book.<n>.b" (metin), n = 1..15.
    public static class COTeaBook
    {
        public const int Count = 15;
        public static int UnlockLevel(int i) => (i + 1) * 10;              // i = 0..14
        static int Completed => Mathf.Min(COSave.level - 1, COLevels.Count);
        public static bool Unlocked(int i) => Completed >= UnlockLevel(i);
        public static bool Seen(int i) => (COSave.bookSeen & (1 << i)) != 0;
        public static string Title(int i) => COLoc.T("book." + (i + 1) + ".t");
        public static string Text(int i) => COLoc.T("book." + (i + 1) + ".b");

        public static int UnlockedCount()
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (Unlocked(i)) n++;
            return n;
        }

        public static int UnseenCount()
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (Unlocked(i) && !Seen(i)) n++;
            return n;
        }

        public static void MarkSeen(int i)
        {
            if (Seen(i)) return;
            COSave.bookSeen |= 1 << i;
            COSave.Save();
            COApp.I?.RefreshHome();
        }

        // bitirilen bolum yeni bir sayfa actiysa onun indeksini dondurur, yoksa -1
        public static int PageForLevel(int level)
        {
            if (level % 10 != 0) return -1;
            int i = level / 10 - 1;
            return i >= 0 && i < Count ? i : -1;
        }
    }

    // Tek sayfa: yeni acilinca ve defterden secilince gosterilir
    public class COBookCard : COModal
    {
        public static void Show(int i, Action onDone = null)
        {
            var m = Spawn<COBookCard>("DefterSayfasi");
            m.Build(i, onDone);
        }

        void Build(int i, Action onDone)
        {
            bool fresh = !COTeaBook.Seen(i);
            COTeaBook.MarkSeen(i);
            BuildBase(new Vector2(860, 880), onDone == null);
            // Caycı Usta anlatir
            var usta = COUsta.Portrait(cardBg.transform, fresh ? COUsta.Mood.Proud : COUsta.Mood.Talk, 250);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 30), new Vector2(250, 250));
            if (!COSave.reduceMotion) StartCoroutine(COAnim.Pop(usta, 0.45f, 0.6f));

            var head = Body(fresh ? COLoc.T("book.new") : COLoc.F("book.page", i + 1, COTeaBook.Count), -150, 44, 30);
            head.alignment = TextAnchor.MiddleCenter;
            head.color = COColors.TeaDark;
            var t = Title(COTeaBook.Title(i), -232, 56);
            t.color = COColors.Ink;
            var body = Body(COTeaBook.Text(i), -290, 330, 34);
            body.alignment = TextAnchor.UpperCenter;
            body.lineSpacing = 1.1f;
            body.resizeTextForBestFit = true; body.resizeTextMinSize = 22; body.resizeTextMaxSize = 34; body.verticalOverflow = VerticalWrapMode.Truncate;

            if (fresh) { COAudio.Play("sfx_reveal", 0.6f, 0f, 1f); COHaptics.Play(COHaptics.Kind.Light); }
            MainButton(COLoc.T(onDone != null ? "win.continue" : "set.close"), COColors.Green, COColors.Cream, 80, 520, () => Close(onDone));
        }
    }

    // Defter: tum sayfalar (kilitliler hangi bolumde acilacagini soyler)
    public class COBookPanel : COModal
    {
        static readonly string[] Icons = { "globe", "pin", "leaf", "key", "teapot", "tea", "tea", "eye", "sugar", "samovar", "leaf", "lantern", "leaf", "tea", "gift" };

        public static void Show()
        {
            var m = Spawn<COBookPanel>("CayDefteri");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var usta = COUsta.Portrait(cardBg.transform, COUsta.Mood.Smile, 240);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 26), new Vector2(240, 240));
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(COLoc.T("book.title"), -236, 60);
            Body(COLoc.F("book.sub", COTeaBook.UnlockedCount(), COTeaBook.Count), -284, 46, 30).alignment = TextAnchor.MiddleCenter;

            var view = COUI.Img(cardBg.transform, "Gorunum", COArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -350);
            view.gameObject.AddComponent<RectMask2D>();
            var content = COUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 30;

            // icindekiler listesi: her sayfa bir satir. Solda madalyon (acik: konu ikonu, yeni: yesil, kilitli: tas),
            // ortada "SAYFA n" + baslik, kilitliyse acilacagi bolume kadar ilerleme cubugu; sagda ok.
            const float rowH = 190;      // etiket + baslik + (rozet ya da ilerleme cubugu) ust uste binmeden sigar
            float y = -8;
            for (int i = 0; i < COTeaBook.Count; i++)
            {
                int idx = i;
                bool open = COTeaBook.Unlocked(i);
                bool unseen = open && !COTeaBook.Seen(i);
                var b = COUI.Btn(content, "Sayfa" + (i + 1), new Vector2(820, rowH - 14),
                                 open ? new Color(1f, 0.97f, 0.90f) : new Color(0.95f, 0.91f, 0.84f),
                                 open ? (Action)(() => Close(() => COBookCard.Show(idx))) : () => COToast.Show(COLoc.F("book.locked", COTeaBook.UnlockLevel(idx)), 1.6f),
                                 COArt.CardBg, true);
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(820, rowH - 14), new Vector2(0.5f, 1));
                var face = b.transform.Find("Yuz");
                var brd = COUI.Img(face, "Cerceve", COArt.CardBorder, open ? COColors.A(COColors.Gold, unseen ? 1f : 0.7f) : COColors.A(COColors.GoldDark, 0.3f));
                COUI.Stretch(brd.rectTransform);
                // sol: madalyon
                var med = COUI.Img(face, "Madalyon", COArt.Node(!open ? "locked" : unseen ? "green" : "cream"), Color.white);
                med.preserveAspect = true;
                COUI.Place(med.rectTransform, new Vector2(0, 0.5f), new Vector2(86, 0), new Vector2(150, 150));
                if (open)
                {
                    var inner = COUI.Img(med.transform, "Ic", COArt.Circle, COColors.Night);
                    COUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(70, 70));
                    var ic = COUI.Icon(inner.transform, Icons[i % Icons.Length], new Vector2(46, 46), COColors.Gold);
                    ic.rectTransform.anchoredPosition = new Vector2(0, 1);
                }
                else
                {
                    var no = COUI.Txt(med.transform, (i + 1).ToString(), 34, COColors.A(COColors.Cream, 0.9f), true);
                    COUI.Place(no.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(80, 50));
                    no.gameObject.AddComponent<Outline>().effectColor = new Color(0.1f, 0.05f, 0.02f, 0.7f);
                }
                // orta: sayfa etiketi + baslik
                var lab = COUI.Txt(face, COLoc.F("book.page", i + 1, COTeaBook.Count).ToUpperInvariant(), 22, open ? COColors.TeaDark : COColors.A(COColors.InkSoft, 0.8f), true, TextAnchor.MiddleLeft);
                COUI.Place(lab.rectTransform, new Vector2(0, 1), new Vector2(176, -22), new Vector2(520, 30), new Vector2(0, 1));
                var t = COUI.Txt(face, open ? COTeaBook.Title(i) : COLoc.T("book.lockedT"), 34, open ? COColors.Ink : COColors.InkSoft, true, TextAnchor.MiddleLeft);
                COUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(176, -52), new Vector2(520, 46), new Vector2(0, 1));
                COUI.Fit(t, 22);
                if (open)
                {
                    if (unseen)
                    {
                        var nb = COUI.Img(face, "Yeni", COArt.Pill, COColors.Green);
                        COUI.Place(nb.rectTransform, new Vector2(0, 0), new Vector2(176, 22), new Vector2(200, 38), new Vector2(0, 0));
                        var nt = COUI.Txt(nb.transform, COLoc.T("book.unread"), 20, COColors.Cream, true);
                        COUI.Stretch(nt.rectTransform, 8, 1, 8, 0);
                        COUI.Fit(nt, 14);
                        b.gameObject.AddComponent<COMapPulse>();
                    }
                    var go = COUI.Img(face, "Ok", COArt.Circle, COColors.A(COColors.Gold, 0.9f));
                    COUI.Place(go.rectTransform, new Vector2(1, 0.5f), new Vector2(-56, 0), new Vector2(64, 64));
                    var gi = COUI.Icon(go.transform, "play", new Vector2(34, 34), COColors.Cream);
                    gi.rectTransform.anchoredPosition = new Vector2(2, 0);
                }
                else
                {
                    // acilisa kadar ilerleme
                    int need = COTeaBook.UnlockLevel(i);
                    int done = Mathf.Clamp(COSave.level - 1, 0, need);
                    var bar = COUI.Img(face, "Cubuk", COArt.Pill, COColors.A(COColors.Ink, 0.12f));
                    COUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(176, 22), new Vector2(560, 36), new Vector2(0, 0));
                    var fill = COUI.Img(bar.transform, "Dolu", COArt.Pill, COColors.A(COColors.Tea, 0.8f));
                    float p = need > 0 ? (float)done / need : 0;
                    fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.1f, p), 1);
                    fill.rectTransform.offsetMin = new Vector2(3, 3); fill.rectTransform.offsetMax = new Vector2(-3, -3);
                    fill.enabled = p > 0.001f;
                    var bt = COUI.Txt(bar.transform, COLoc.F("book.locked", need) + "  ·  " + done + "/" + need, 21, COColors.Ink, true);
                    COUI.Stretch(bt.rectTransform, 6, 1, 6, 0);
                    COUI.Fit(bt, 14);
                }
                y -= rowH;
            }
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
