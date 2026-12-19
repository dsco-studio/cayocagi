using System;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v2.0: Carsi. Ustte gercek parayla paketler (usta paketi, reklamlari kaldir, 3 seker paketi),
    // altta sekerle guclendirici paketleri, en altta "Satin almalari geri yukle".
    public class COShop : COModal
    {
        // sekerle 3'lu guclendirici paketleri: ikon, ad anahtari, fiyat, verilecek stok
        static readonly (string icon, string key, int price, Action give)[] packs =
        {
            ("undo", "b.undo", 240, () => COSave.bUndo += 3),
            // v2.0 fiyatlar olcumle (tools/ekonomi/olc2.py): ~20 seker = 1 puan kazanma sansi (Lokum'daki oran)
            ("strainer", "b.strainer", 450, () => COSave.bStrainer += 3),
            ("addglass", "b.glass", 1000, () => COSave.bGlass += 3),
            ("hint", "b.hint", 240, () => COSave.bHint += 3),
            ("moves", "b.moves3", 450, () => COSave.bMoves3 += 3),
            ("teapot", "b.startglass.s", 900, () => COSave.bStartGlass += 3),
        };

        Text coinText;

        public static void Show()
        {
            var m = Spawn<COShop>("Carsi");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(960, 1760), true);
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 96, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-72, -72), new Vector2(96, 96));
            var badge = COUI.Icon(cardBg.transform, "shop", new Vector2(150, 150), Color.white);
            COUI.Place(badge.rectTransform, new Vector2(0, 1), new Vector2(132, -108), new Vector2(140, 140));
            Title(COLoc2.T("shop.title"), -70, 64);
            // seker bakiyesi
            var pill = COUI.Img(cardBg.transform, "Seker", COArt.Pill, COColors.CreamDark);
            COUI.Place(pill.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(260, 76));
            var si = COUI.Icon(pill.transform, "sugar", new Vector2(64, 64), Color.white);
            COUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(44, 2), new Vector2(64, 64));
            coinText = COUI.Txt(pill.transform, COSave.coins.ToString(), 38, COColors.Ink, true);
            COUI.Stretch(coinText.rectTransform, 76, 2, 12, 0);

            var view = COUI.Img(cardBg.transform, "Gorunum", COArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(24, 30); vrt.offsetMax = new Vector2(-24, -210);
            view.gameObject.AddComponent<RectMask2D>();
            var content = COUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;

            float y = -20;
            // usta paketi (buyuk kart)
            if (!COStore.MasterOwned)
            {
                var mc = COUI.Card(content, "UstaPaketi", new Vector2(880, 300), COColors.Night, 0.25f);
                var mrt = (RectTransform)mc.transform.parent;
                COUI.Place(mrt, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(880, 300), new Vector2(0.5f, 1));
                var usta = COUsta.Portrait(mc.transform, COUsta.Mood.Proud, 230);
                COUI.Place(usta, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(230, 230));
                var mt = COUI.Txt(mc.transform, COLoc2.T("shop.master"), 44, COColors.Gold, true, TextAnchor.MiddleLeft);
                COUI.Place(mt.rectTransform, new Vector2(0, 1), new Vector2(270, -30), new Vector2(580, 60), new Vector2(0, 1));
                var mb = COUI.Txt(mc.transform, COLoc2.F("shop.masterB", COStore.MasterCoins, COStore.MasterBoosters), 28, COColors.Cream, false, TextAnchor.UpperLeft);
                COUI.Place(mb.rectTransform, new Vector2(0, 1), new Vector2(270, -92), new Vector2(580, 100), new Vector2(0, 1));
                PriceButton(mc.transform, COStore.Price(COStore.MasterId), new Vector2(1, 0), new Vector2(-170, 60), () => Buy(COStore.MasterId));
                y -= 330;
            }
            // reklamlari kaldir + seker paketleri (4 kucuk kart, 2 sutun)
            var list = new System.Collections.Generic.List<(string id, string icon, string title)>();
            if (!COSave.noAds) list.Add((COStore.NoAdsId, "video", COLoc.T("iap.noads")));
            list.Add((COStore.SugarS, "sugar", COLoc2.F("shop.sugar", COStore.CoinsOf(COStore.SugarS))));
            list.Add((COStore.SugarM, "purse", COLoc2.F("shop.sugar", COStore.CoinsOf(COStore.SugarM))));
            list.Add((COStore.SugarL, "gift", COLoc2.F("shop.sugar", COStore.CoinsOf(COStore.SugarL))));
            for (int i = 0; i < list.Count; i++)
            {
                var it = list[i];
                float x = (i % 2 == 0 ? -1 : 1) * 222;
                var c = COUI.Card(content, "Paket", new Vector2(424, 300), COColors.A(COColors.CreamDark, 0.9f), 0.15f);
                var crt = (RectTransform)c.transform.parent;
                COUI.Place(crt, new Vector2(0.5f, 1), new Vector2(x, y - (i / 2) * 320), new Vector2(424, 300), new Vector2(0.5f, 1));
                var ic = COUI.Icon(c.transform, it.icon, new Vector2(110, 110), Color.white);
                COUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(110, 110));
                var tt = COUI.Txt(c.transform, it.title, 30, COColors.Ink, true);
                COUI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(400, 50));
                string id = it.id;
                PriceButton(c.transform, COStore.Price(id), new Vector2(0.5f, 0), new Vector2(0, 58), () => Buy(id));
            }
            y -= ((list.Count + 1) / 2) * 320 + 30;

            // sekerle guclendiriciler
            var head = COUI.Txt(content, COLoc2.T("shop.boosters"), 40, COColors.Ink, true);
            COUI.Place(head.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(860, 60), new Vector2(0.5f, 1));
            y -= 80;
            for (int i = 0; i < packs.Length; i++)
            {
                var pk = packs[i];
                float x = (i % 3 - 1) * 290;
                var c = COUI.Card(content, "Guclendirici", new Vector2(270, 320), COColors.A(COColors.CreamDark, 0.9f), 0.15f);
                var crt = (RectTransform)c.transform.parent;
                COUI.Place(crt, new Vector2(0.5f, 1), new Vector2(x, y - (i / 3) * 340), new Vector2(270, 320), new Vector2(0.5f, 1));
                var ic = COUI.Icon(c.transform, pk.icon, new Vector2(100, 100), Color.white);
                COUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -66), new Vector2(100, 100));
                var x3 = COUI.Txt(ic.transform, "x3", 30, COColors.TeaDark, true);
                COUI.Place(x3.rectTransform, new Vector2(1, 0), new Vector2(0, 8), new Vector2(60, 40));
                var tt = COUI.Txt(c.transform, COLoc2.T(pk.key), 26, COColors.Ink, true);
                COUI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -140), new Vector2(250, 70));
                tt.resizeTextForBestFit = true; tt.resizeTextMinSize = 18; tt.resizeTextMaxSize = 26;
                var b = COUI.Btn(c.transform, "Al", new Vector2(220, 92), COColors.Green, () =>
                {
                    if (!COApp.I.Spend(pk.price)) return;
                    pk.give(); COSave.Save();
                    COAudio.Play("sfx_buy", 0.8f);
                    COToast.Show(COLoc2.T("shop.got"), 1.6f);
                    coinText.text = COSave.coins.ToString();
                    COApp.I.Hud.Refresh();
                });
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(220, 92));
                var face = b.transform.Find("Yuz");
                var sg = COUI.Icon(face, "sugar", new Vector2(50, 50), Color.white);
                COUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-56, 4), new Vector2(50, 50));
                var pt = COUI.Txt(face, pk.price.ToString(), 34, COColors.Cream, true, TextAnchor.MiddleLeft);
                COUI.Place(pt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(40, 4), new Vector2(120, 60));
            }
            y -= 2 * 340 + 20;

            var restore = COUI.Btn(content, "GeriYukle", new Vector2(520, 90), new Color(0, 0, 0, 0), () => COStore.Restore(ok => { }), null, false);
            COUI.Place((RectTransform)restore.transform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(520, 90), new Vector2(0.5f, 1));
            COUI.Label(restore, COLoc.T("iap.restore"), 32, COColors.InkSoft, false);
            content.sizeDelta = new Vector2(0, -y + 120);
        }

        static void PriceButton(Transform parent, string price, Vector2 anchor, Vector2 pos, Action a)
        {
            var b = COUI.Btn(parent, "Fiyat", new Vector2(260, 96), COColors.Gold, a);
            COUI.Place((RectTransform)b.transform, anchor, pos, new Vector2(260, 96));
            COUI.Label(b, string.IsNullOrEmpty(price) ? "—" : price, 38, COColors.Ink);
        }

        void Buy(string id)
        {
            COStore.Buy(id, ok =>
            {
                if (!ok) return;
                coinText.text = COSave.coins.ToString();
                COApp.I.Hud.Refresh();
                if (id == COStore.MasterId || id == COStore.NoAdsId) Close(() => Show());   // kartlar yeniden dizilsin
            });
        }
    }

    // v2.0: 30 gunluk hediye takvimi. Gunde bir kez; 7., 14., 21. ve 30. gun buyuk hediye.
    public class COGift : COModal
    {
        public static readonly int[] Rewards = { 50, 50, 50, 50, 50, 50, 150, 60, 60, 60, 60, 60, 60, 200, 70, 70, 70, 70, 70, 70, 250, 80, 80, 80, 80, 80, 80, 80, 80, 400 };
        public static bool Ready => COSave.giftLast != COSave.Today;
        static bool Big(int d) => d == 6 || d == 13 || d == 20 || d == 29;

        public static void Show()
        {
            var m = Spawn<COGift>("Hediye");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(940, 1500), true);
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var gi = COUI.Icon(cardBg.transform, "gift", new Vector2(150, 150), Color.white);
            COUI.Place(gi.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -100), new Vector2(150, 150));
            Title(COLoc2.T("gift.title"), -200, 60);
            COUI.Fit(Body(COLoc2.T("gift.body"), -262, 50, 30), 20).alignment = TextAnchor.MiddleCenter;

            int today = COSave.giftDay;
            bool ready = Ready;
            const int cols = 6; const float cw = 140, ch = 150;
            for (int d = 0; d < Rewards.Length; d++)
            {
                int r = d / cols, c = d % cols;
                bool done = d < today, isToday = d == today;
                Color bg = done ? COColors.A(COColors.Green, 0.85f) : isToday && ready ? COColors.Gold : COColors.A(COColors.CreamDark, Big(d) ? 1f : 0.8f);
                var cell = COUI.Img(cardBg.transform, "Gun" + d, COArt.Round, bg);
                COUI.Place(cell.rectTransform, new Vector2(0.5f, 1), new Vector2((c - (cols - 1) * 0.5f) * cw, -350 - r * ch), new Vector2(cw - 12, ch - 12), new Vector2(0.5f, 1));
                var dl = COUI.Txt(cell.transform, (d + 1).ToString(), 24, done ? COColors.Cream : COColors.InkSoft, true);
                COUI.Place(dl.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(100, 34), new Vector2(0.5f, 1));
                var ic = COUI.Icon(cell.transform, done ? "check" : Big(d) ? "gift" : "sugar", new Vector2(Big(d) ? 70 : 56, Big(d) ? 70 : 56), Color.white);
                COUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -6), new Vector2(70, 70));
                var am = COUI.Txt(cell.transform, Rewards[d].ToString(), 24, done ? COColors.Cream : COColors.Ink, true);
                COUI.Place(am.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(120, 32), new Vector2(0.5f, 0));
                if (isToday && ready) cell.gameObject.AddComponent<COMapPulse>();
            }

            if (ready)
            {
                int amount = Rewards[Mathf.Clamp(today, 0, Rewards.Length - 1)];
                MainButton(COLoc2.F("gift.claim", amount), COColors.Green, COColors.Cream, 230, 600, () => Claim(1));
                if (COAds.RewardedReady)
                {
                    var ad = MainButton("", COColors.Gold, COColors.Ink, 90, 600, () =>
                        COAds.ShowRewarded(ok => { if (ok) Claim(2); }));
                    COConfirm.AdLabel(ad.transform.Find("Yuz"), COLoc2.F("gift.double", amount * 2));
                }
            }
            else Body(COLoc2.T("gift.tomorrow"), -1240, 60, 32).alignment = TextAnchor.MiddleCenter;
        }

        void Claim(int mult)
        {
            if (!Ready) return;
            int d = Mathf.Clamp(COSave.giftDay, 0, Rewards.Length - 1);
            COSave.coins += Rewards[d] * mult;
            if (Big(d)) { COSave.bUndo++; COSave.bHint++; COSave.bGlass++; }
            COSave.giftDay = (COSave.giftDay + 1) % Rewards.Length;
            COSave.giftLast = COSave.Today;
            COSave.Save();
            COAudio.Play("sfx_coin", 0.9f);
            COToast.Show(COLoc2.F("gift.got", Rewards[d] * mult), 1.8f);
            COApp.I.RefreshHome();
            Close();
        }
    }
}
