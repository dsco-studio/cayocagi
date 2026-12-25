using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v1.2: Istatistikler. Hepsi cihazdaki sayaclardan (COSave) okunur; hicbir veri disari gitmez.
    public class COStatsPanel : COModal
    {
        public static void Show()
        {
            var m = Spawn<COStatsPanel>("Istatistikler");
            m.Build();
        }

        static int Perfect()
        {
            int n = 0;
            foreach (var c in COSave.stars) if (c == '3') n++;
            return n;
        }

        static string Duration(int sec)
        {
            int h = sec / 3600, m = (sec / 60) % 60;
            return h > 0 ? COLoc.F("st.hm", h, m) : COLoc.F("st.m", Mathf.Max(0, m));
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1480), true);
            var badge = COUI.Img(cardBg.transform, "Rozet", COArt.Circle, COColors.Night);
            COUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(220, 220));
            COUI.GoldRing(badge.transform);
            var bi = COUI.Icon(badge.transform, "stats", new Vector2(110, 110), COColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 2);
            StartCoroutine(COAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(COLoc.T("st.title"), -160, 60);

            int done = Mathf.Min(COSave.level - 1, COLevels.Count);
            var items = new (string icon, string label, string value)[]
            {
                ("tea",        COLoc.T("st.levels"),  done + " / " + COLevels.Count),
                ("star",       COLoc.T("st.stars"),   COSave.TotalStars().ToString()),
                ("star",       COLoc.T("st.perfect"), Perfect().ToString()),
                ("daily",      COLoc.T("st.daily"),   COSave.stDaily.ToString()),
                ("daily",      COLoc.T("st.dbest"),   COLoc.F("share.days", COSave.dailyBest)),
                ("check",      COLoc.T("st.clean"),   COSave.bestStreak.ToString()),
                ("tea",        COLoc.T("st.pours"),   COSave.stPours.ToString("N0")),
                ("collection", COLoc.T("st.glasses"), COSave.stGlasses.ToString("N0")),
                ("leaf",       COLoc.T("st.brews"),   COSave.stBrews.ToString("N0")),
                ("sugar",      COLoc.T("st.sugar"),   COSave.sugarMelted.ToString()),
                ("hint",       COLoc.T("st.hints"),   COSave.stHints.ToString()),
                ("undo",       COLoc.T("st.undos"),   COSave.stUndos.ToString()),
                ("trophy",     COLoc.T("st.badges"),  COAchievements.EarnedCount() + " / " + COAchievements.All.Length),
                ("music",      COLoc.T("st.time"),    Duration(COSave.stSeconds)),
            };

            // iki sutunlu kutucuklar
            const float tw = 390, th = 150, gx = 16, gy = 16;
            float top = -240;
            for (int i = 0; i < items.Length; i++)
            {
                int col = i % 2, row = i / 2;
                float x = (col == 0 ? -1 : 1) * (tw + gx) * 0.5f;
                float y = top - row * (th + gy);
                var tile = COUI.Img(cardBg.transform, "Kutu", COArt.Round, COColors.A(COColors.CreamDark, 0.6f));
                COUI.Place(tile.rectTransform, new Vector2(0.5f, 1), new Vector2(x, y), new Vector2(tw, th), new Vector2(0.5f, 1));
                var ic = COUI.Icon(tile.transform, items[i].icon, new Vector2(52, 52), COColors.A(COColors.TeaDark, 0.85f));
                COUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 0), new Vector2(52, 52));
                var v = COUI.Txt(tile.transform, items[i].value, 46, COColors.Ink, true, TextAnchor.MiddleLeft);
                COUI.Place(v.rectTransform, new Vector2(0, 0.5f), new Vector2(96, 20), new Vector2(tw - 112, 60), new Vector2(0, 0.5f));
                v.resizeTextForBestFit = true; v.resizeTextMinSize = 28; v.resizeTextMaxSize = 46; v.verticalOverflow = VerticalWrapMode.Truncate;
                var l = COUI.Fit(COUI.Txt(tile.transform, items[i].label, 26, COColors.InkSoft, false, TextAnchor.MiddleLeft), 18);
                COUI.Place(l.rectTransform, new Vector2(0, 0.5f), new Vector2(96, -30), new Vector2(tw - 112, 44), new Vector2(0, 0.5f));
                l.resizeTextForBestFit = true; l.resizeTextMinSize = 18; l.resizeTextMaxSize = 26; l.verticalOverflow = VerticalWrapMode.Truncate;
                // kutucuklar sirayla belirir
                if (!COSave.reduceMotion) StartCoroutine(COAnim.Pop(tile.transform, 0.28f + i * 0.025f, 0.75f));
            }
        }
    }
}
