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
            BuildBase(new Vector2(860, 950), onDone == null);
            // Caycı Usta anlatir
            var usta = COUsta.Portrait(cardBg.transform, fresh ? COUsta.Mood.Proud : COUsta.Mood.Talk, 250);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 30), new Vector2(250, 250));
            if (!COSave.reduceMotion) StartCoroutine(COAnim.Pop(usta, 0.45f, 0.6f));

            var head = Body(fresh ? COLoc.T("book.new") : COLoc.F("book.page", i + 1, COTeaBook.Count), -262, 44, 28);
            head.alignment = TextAnchor.MiddleCenter;
            head.color = COColors.TeaDark;
            var t = Title(COTeaBook.Title(i), -345, 54);
            t.color = COColors.Ink;
            var body = Body(COTeaBook.Text(i), -400, 330, 34);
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

            const float rowH = 132;
            float y = -8;
            for (int i = 0; i < COTeaBook.Count; i++)
            {
                int idx = i;
                bool open = COTeaBook.Unlocked(i);
                bool unseen = open && !COTeaBook.Seen(i);
                var b = COUI.Btn(content, "Sayfa" + (i + 1), new Vector2(820, rowH - 16),
                                 open ? COColors.A(COColors.Gold, unseen ? 0.34f : 0.18f) : COColors.A(COColors.CreamDark, 0.55f),
                                 open ? (Action)(() => Close(() => COBookCard.Show(idx))) : () => COToast.Show(COLoc.F("book.locked", COTeaBook.UnlockLevel(idx)), 1.6f),
                                 COArt.Round, false);
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(820, rowH - 16), new Vector2(0.5f, 1));
                var face = b.transform.Find("Yuz");
                var circ = COUI.Img(face, "No", COArt.Circle, open ? COColors.TeaDark : COColors.A(COColors.InkSoft, 0.25f));
                COUI.Place(circ.rectTransform, new Vector2(0, 0.5f), new Vector2(70, 0), new Vector2(84, 84));
                if (open)
                {
                    var no = COUI.Txt(circ.transform, (i + 1).ToString(), 38, COColors.Cream, true);
                    COUI.Stretch(no.rectTransform, 0, 2, 0, 0);
                }
                else
                {
                    var lk = COUI.Icon(circ.transform, "lock", new Vector2(44, 44), COColors.Cream);
                    lk.rectTransform.anchoredPosition = Vector2.zero;
                }
                var t = COUI.Txt(face, open ? COTeaBook.Title(i) : COLoc.T("book.lockedT"), 36, open ? COColors.Ink : COColors.InkSoft, true, TextAnchor.MiddleLeft);
                COUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(130, 18), new Vector2(560, 50), new Vector2(0, 0.5f));
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 24; t.resizeTextMaxSize = 36;
                var d = COUI.Txt(face, open ? (unseen ? COLoc.T("book.unread") : COLoc.F("book.page", i + 1, COTeaBook.Count))
                                            : COLoc.F("book.locked", COTeaBook.UnlockLevel(i)),
                                 26, unseen ? COColors.GreenDark : COColors.InkSoft, unseen, TextAnchor.MiddleLeft);
                COUI.Place(d.rectTransform, new Vector2(0, 0.5f), new Vector2(130, -24), new Vector2(560, 40), new Vector2(0, 0.5f));
                if (open)
                {
                    var arrow = COUI.Txt(face, "›", 64, COColors.TeaDark, true);
                    COUI.Place(arrow.rectTransform, new Vector2(1, 0.5f), new Vector2(-50, 6), new Vector2(60, 80));
                }
                y -= rowH;
            }
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
