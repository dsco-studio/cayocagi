using System;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v2.0: Hamle bitti penceresi. Secenekler: odullu reklamla +5 (denemede en fazla 2), sekerle +5 (500 -> 700 -> 900),
    // tekrar dene, ana sayfa. Arka plana dokunarak kapanmaz (karar verilmeli).
    public class COOutOfMoves : COModal
    {
        public const int ExtraMoves = 5;
        public const int MaxAdsPerTry = 2;
        public static readonly int[] Prices = { 500, 700, 900 };

        public static int PriceFor(int bought) => Prices[Mathf.Clamp(bought, 0, Prices.Length - 1)];

        public static void Show()
        {
            var m = Spawn<COOutOfMoves>("HamleBitti");
            m.Build();
        }

        void Build()
        {
            var board = COApp.I.Board;
            bool adOk = COAds.RewardedReady && board.ExtraMovesByAd < MaxAdsPerTry;
            int price = PriceFor(board.ExtraMovesBought);
            bool afford = COSave.coins >= price;
            float h = 980 + (adOk ? 150 : 0);
            BuildBase(new Vector2(860, h), false);

            var usta = COUsta.Portrait(cardBg.transform, COUsta.Mood.Think, 230);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(230, 230));
            COUI.Ribbon(cardBg.transform, Title(COLoc2.T("oom.title"), -300, 60));
            Body(COLoc2.T("oom.body"), -380, 110, 34);

            float y = 400 + (adOk ? 150 : 0);
            if (adOk)
            {
                var ad = MainButton("", COColors.Gold, COColors.Ink, y, 620, () =>
                    COAds.ShowRewarded(ok =>
                    {
                        if (!ok) { COToast.Show(COLoc.T("ad.fail")); return; }
                        Close(() => { board.AddMoves(ExtraMoves, true); COAudio.Play("sfx_buy", 0.8f); });
                    }));
                COConfirm.AdLabel(ad.transform.Find("Yuz"), COLoc2.T("oom.ad"));
                y -= 150;
            }

            var buy = MainButton("", afford ? COColors.Green : COColors.CreamDark, COColors.Cream, y, 620, () =>
            {
                if (!COApp.I.Spend(price)) return;
                Close(() => { board.AddMoves(ExtraMoves, false); COAudio.Play("sfx_buy", 0.8f); });
            });
            var face = buy.transform.Find("Yuz");
            var lbl = COUI.Txt(face, COLoc2.T("oom.buy"), 42, afford ? COColors.Cream : COColors.InkSoft, true, TextAnchor.MiddleLeft);
            COUI.Place(lbl.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 2), new Vector2(300, 80), new Vector2(0, 0.5f));
            var sg = COUI.Icon(face, "sugar", new Vector2(70, 70), Color.white);
            COUI.Place(sg.rectTransform, new Vector2(1, 0.5f), new Vector2(-190, 2), new Vector2(70, 70));
            var pt = COUI.Txt(face, price.ToString(), 46, afford ? COColors.Cream : COColors.InkSoft, true, TextAnchor.MiddleLeft);
            COUI.Place(pt.rectTransform, new Vector2(1, 0.5f), new Vector2(-80, 2), new Vector2(140, 80));

            MainButton(COLoc2.T("oom.retry"), COColors.Tea, COColors.Cream, y - 160, 620, () => Close(() => COApp.I.RestartLevel()));

            var home = COUI.Btn(cardBg.transform, "AnaSayfa", new Vector2(360, 80), new Color(0, 0, 0, 0), () => Close(() => COApp.I.ShowHome()), null, false);
            COUI.Place((RectTransform)home.transform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(360, 80));
            COUI.Label(home, COLoc2.T("oom.home"), 36, COColors.InkSoft, false);

            COAudio.Error();
        }
    }
}
