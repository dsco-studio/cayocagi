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

        Image buyFace; Text buyLbl, buyPrice, shortText; Button shopBtn; int price; int lastCoins = -1;

        void Build()
        {
            var board = COApp.I.Board;
            bool adLeft = board.ExtraMovesByAd < MaxAdsPerTry;
            price = PriceFor(board.ExtraMovesBought);
            BuildBase(new Vector2(860, 1320), false);

            var usta = COUsta.Portrait(cardBg.transform, COUsta.Mood.Think, 230);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(230, 230));
            COUI.Ribbon(cardBg.transform, Title(COLoc2.T("oom.title"), -300, 60));
            Body(COLoc2.T("oom.body"), -400, 110, 34);

            // 1) reklam izle: her zaman gorunur (hak bittiyse ya da reklam hazir degilse soluk, dokununca aciklar)
            float y = 690;
            var ad = MainButton("", COColors.Gold, COColors.Ink, y, 640, () =>
            {
                if (!adLeft) { COToast.Show(COLoc2.T("oom.adLimit"), 2f); return; }
                if (!COAds.RewardedReady) { COToast.Show(COLoc.T("ad.fail"), 2f); return; }
                COAds.ShowRewarded(ok =>
                {
                    if (!ok) { COToast.Show(COLoc.T("ad.fail")); return; }
                    Close(() => { board.AddMoves(ExtraMoves, true); COAudio.Play("sfx_buy", 0.8f); });
                });
            });
            COConfirm.AdLabel(ad.transform.Find("Yuz"), COLoc2.T("oom.ad"));
            if (!adLeft || !COAds.RewardedReady) COUI.Group(ad.gameObject).alpha = 0.55f;

            // 2) sekerle al: yetmiyorsa ayni dugme Carsi'ya goturur
            y -= 160;
            var buy = MainButton("", COColors.Green, COColors.Cream, y, 640, () =>
            {
                if (COSave.coins < price) { COShop.Show(); return; }
                if (!COApp.I.Spend(price)) return;
                Close(() => { board.AddMoves(ExtraMoves, false); COAudio.Play("sfx_buy", 0.8f); });
            });
            var face = buy.transform.Find("Yuz");
            buyFace = face.GetComponent<Image>();
            buyLbl = COUI.Txt(face, COLoc2.T("oom.buy"), 42, COColors.Cream, true, TextAnchor.MiddleLeft);
            COUI.Place(buyLbl.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 2), new Vector2(330, 80), new Vector2(0, 0.5f));
            var sg = COUI.Icon(face, "sugar", new Vector2(70, 70), Color.white);
            COUI.Place(sg.rectTransform, new Vector2(1, 0.5f), new Vector2(-190, 2), new Vector2(70, 70));
            buyPrice = COUI.Txt(face, price.ToString(), 46, COColors.Cream, true, TextAnchor.MiddleLeft);
            COUI.Place(buyPrice.rectTransform, new Vector2(1, 0.5f), new Vector2(-80, 2), new Vector2(140, 80));

            // seker yetmiyorsa: aciklama + "Carsi'dan seker al" kisayolu
            shortText = COUI.Txt(cardBg.transform, "", 28, COColors.TeaDark, true);
            COUI.Place(shortText.rectTransform, new Vector2(0.5f, 0), new Vector2(0, y - 92), new Vector2(760, 40));
            shopBtn = COUI.Btn(cardBg.transform, "CarsiKisayol", new Vector2(420, 84), COColors.Gold, () => COShop.Show());
            COUI.Place((RectTransform)shopBtn.transform, new Vector2(0.5f, 0), new Vector2(0, y - 160), new Vector2(420, 84));
            var sf = shopBtn.transform.Find("Yuz");
            var si = COUI.Icon(sf, "shop", new Vector2(56, 56), Color.white);
            var st = COUI.Txt(sf, COLoc2.T("oom.shop"), 32, COColors.Ink, true);
            COUI.CenterRow(si, st, 10, 300);

            MainButton(COLoc2.T("oom.retry"), COColors.Tea, COColors.Cream, 196, 640, () => Close(() => COApp.I.RestartLevel()));

            var home = COUI.Btn(cardBg.transform, "AnaSayfa", new Vector2(360, 70), new Color(0, 0, 0, 0), () => Close(() => COApp.I.ShowHome()), null, false);
            COUI.Place((RectTransform)home.transform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(360, 70));
            COUI.Label(home, COLoc2.T("oom.home"), 34, COColors.InkSoft, false);

            RefreshAfford();
            COAudio.Error();
        }

        // Carsi'dan seker alip donunce dugme kendiliginden guncellensin
        void Update() { if (COSave.coins != lastCoins) RefreshAfford(); }

        void RefreshAfford()
        {
            lastCoins = COSave.coins;
            bool afford = COSave.coins >= price;
            buyFace.color = afford ? COColors.Green : COColors.CreamDark;
            buyLbl.color = buyPrice.color = afford ? COColors.Cream : COColors.InkSoft;
            shortText.text = afford ? "" : COLoc2.F("oom.short", price - COSave.coins);
            shopBtn.gameObject.SetActive(!afford);
        }
    }
}
