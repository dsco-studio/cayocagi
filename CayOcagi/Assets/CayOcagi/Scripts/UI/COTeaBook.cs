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
            body.resizeTextForBestFit = true; body.resizeTextMinSize = 24; body.resizeTextMaxSize = 34;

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

            // 3 sutunlu defter sayfalari: acik sayfa = resimli kart, kilitli = muhurlu kart
            const int cols = 3;
            const float cw = 262, ch = 318, gx = 274, gy = 334;
            int rows = (COTeaBook.Count + cols - 1) / cols;
            for (int i = 0; i < COTeaBook.Count; i++)
            {
                int idx = i;
                bool open = COTeaBook.Unlocked(i);
                bool unseen = open && !COTeaBook.Seen(i);
                int r = i / cols, c = i % cols;
                var pos = new Vector2((c - 1) * gx, -10 - r * gy);
                var b = COUI.Btn(content, "Sayfa" + (i + 1), new Vector2(cw, ch),
                                 open ? new Color(1f, 0.97f, 0.9f) : new Color(0.86f, 0.81f, 0.73f),
                                 open ? (Action)(() => Close(() => COBookCard.Show(idx))) : () => COToast.Show(COLoc.F("book.locked", COTeaBook.UnlockLevel(idx)), 1.6f),
                                 COArt.CardBg, true);
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), pos, new Vector2(cw, ch), new Vector2(0.5f, 1));
                var face = b.transform.Find("Yuz");
                var brd = COUI.Img(face, "Cerceve", COArt.CardBorder, COColors.A(open ? COColors.Gold : COColors.InkSoft, open ? 0.9f : 0.35f));
                COUI.Stretch(brd.rectTransform);
                // ust: ikon madalyonu
                var med = COUI.Img(face, "Madalyon", COArt.Circle, open ? COColors.Night : COColors.A(COColors.InkSoft, 0.45f));
                COUI.Place(med.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -84), new Vector2(128, 128));
                COUI.Stretch(COUI.Img(med.transform, "Halka", COArt.Ring, open ? COColors.Gold : COColors.A(COColors.Cream, 0.5f)).rectTransform);
                var ic = COUI.Icon(med.transform, open ? Icons[i % Icons.Length] : "lock", new Vector2(76, 76), Color.white);
                ic.rectTransform.anchoredPosition = new Vector2(0, 2);
                // sayfa numarasi kurdelesi
                var rib = COUI.Img(face, "No", COArt.Pill, open ? COColors.TeaDark : COColors.A(COColors.InkSoft, 0.6f));
                COUI.Place(rib.rectTransform, new Vector2(0, 1), new Vector2(46, -30), new Vector2(64, 40));
                var no = COUI.Txt(rib.transform, (i + 1).ToString(), 26, COColors.Cream, true);
                COUI.Stretch(no.rectTransform, 0, 2, 0, 0);
                var t = COUI.Txt(face, open ? COTeaBook.Title(i) : COLoc.F("book.locked", COTeaBook.UnlockLevel(i)),
                                 30, open ? COColors.Ink : COColors.InkSoft, true);
                COUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 74), new Vector2(cw - 28, 96));
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 20; t.resizeTextMaxSize = 30;
                t.lineSpacing = 0.9f;
                if (unseen)
                {
                    var nb = COUI.Img(face, "Yeni", COArt.Pill, COColors.Green);
                    COUI.Place(nb.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(150, 42));
                    var nt = COUI.Txt(nb.transform, COLoc.T("book.unread"), 22, COColors.Cream, true);
                    COUI.Stretch(nt.rectTransform, 8, 2, 8, 0);
                    COUI.Fit(nt, 14);
                    b.gameObject.AddComponent<COMapPulse>();
                }
            }
            float y = -(rows * gy + 20);
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
