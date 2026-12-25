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
            ("emptyglass", "b.startglass.s", 900, () => COSave.bStartGlass += 3),
        };

        Text coinText;

        public static void Show()
        {
            var m = Spawn<COShop>("Carsi");
            m.Build();
            COOlay.Gonder("shop_open", "level", COSave.level, "coins", COSave.coins);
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
                COUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -98), new Vector2(104, 104));
                // adet rozeti: ikonun sag altinda koyu kirmizi hap + krem "×3"
                var xb = COUI.Img(ic.transform, "Adet", COArt.Pill, COColors.TeaDark);
                COUI.Place(xb.rectTransform, new Vector2(1, 0), new Vector2(22, 4), new Vector2(76, 46));
                COUI.Stretch(COUI.Img(xb.transform, "H", COArt.PillBorder, COColors.A(COColors.Gold, 0.9f)).rectTransform);
                var x3 = COUI.Txt(xb.transform, "×3", 32, COColors.Cream, true);
                COUI.Stretch(x3.rectTransform, 0, 2, 0, 0);
                var tt = COUI.Txt(c.transform, COLoc2.T(pk.key), 28, COColors.Ink, true);
                COUI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -184), new Vector2(250, 56));
                tt.resizeTextForBestFit = true; tt.resizeTextMinSize = 16; tt.resizeTextMaxSize = 28; tt.lineSpacing = .9f; tt.verticalOverflow = VerticalWrapMode.Truncate;
                // "?" : ne ise yaradigini kisaca gosterir (+1 bardak / baslangic bardagi farki gibi)
                string dk = pk.key + ".d";
                var qb = COUI.RoundButton(c.transform, "Bilgi", "question", 56, COColors.Cream, COColors.TeaDark, () => COToast.Show(COLoc2.T(dk), 2.6f));
                COUI.Place((RectTransform)qb.transform, new Vector2(1, 1), new Vector2(-34, -34), new Vector2(56, 56));
                var b = COUI.Btn(c.transform, "Al", new Vector2(220, 92), COColors.Green, () =>
                {
                    if (!COApp.I.Spend(pk.price, "pack_" + pk.icon)) return;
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
        // 30 gunluk takvim: seker ve guclendiriciler karisik; 7., 14., 21. ve 30. gun buyuk sandik
        // (seker + her guclendiriciden 1). tur: s=seker u=geri al h=ipucu f=suzgec g=+1 bardak m=+3 hamle e=bos bardak
        struct Day { public char k; public int n; public Day(char k, int n) { this.k = k; this.n = n; } }
        static readonly Day[] Days =
        {
            new Day('s', 50), new Day('u', 1), new Day('s', 60), new Day('h', 1), new Day('s', 70), new Day('f', 1), new Day('s', 150),
            new Day('s', 60), new Day('m', 1), new Day('s', 70), new Day('u', 2), new Day('s', 80), new Day('h', 2), new Day('s', 200),
            new Day('s', 70), new Day('e', 1), new Day('s', 80), new Day('f', 1), new Day('s', 90), new Day('m', 1), new Day('s', 250),
            new Day('s', 80), new Day('u', 2), new Day('s', 90), new Day('h', 2), new Day('s', 100), new Day('g', 1), new Day('s', 100),
            new Day('f', 2), new Day('s', 400),
        };
        public static int Count => Days.Length;
        public static bool Ready => COSave.giftLast != COSave.Today;
        static bool Big(int d) => d == 6 || d == 13 || d == 20 || d == 29;

        static string IconOf(char k) => k == 'u' ? "undo" : k == 'h' ? "hint" : k == 'f' ? "strainer" : k == 'g' ? "addglass" : k == 'm' ? "moves" : k == 'e' ? "emptyglass" : "sugar";
        static string NameOf(char k) => k == 'u' ? COLoc2.T("b.undo") : k == 'h' ? COLoc2.T("b.hint") : k == 'f' ? COLoc2.T("b.strainer")
                                       : k == 'g' ? COLoc2.T("b.glass") : k == 'm' ? COLoc2.T("b.moves3") : k == 'e' ? COLoc2.T("b.startglass.s") : "";
        static string Label(Day x) => x.k == 's' ? x.n.ToString() : "×" + x.n;

        public static void Show()
        {
            var m = Spawn<COGift>("Hediye");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(940, 1520), true);
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var gi = COUI.Icon(cardBg.transform, "gift", new Vector2(150, 150), Color.white);
            COUI.Place(gi.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -100), new Vector2(150, 150));
            Title(COLoc2.T("gift.title"), -200, 60);
            COUI.Fit(Body(COLoc2.T("gift.body"), -262, 50, 30), 20).alignment = TextAnchor.MiddleCenter;

            int today = COSave.giftDay;
            bool ready = Ready;
            const int cols = 6; const float cw = 138, ch = 158;
            for (int d = 0; d < Days.Length; d++)
            {
                int r = d / cols, c = d % cols;
                bool done = d < today, isToday = d == today, big = Big(d);
                var x = Days[d];
                Color bg = big ? new Color(0.96f, 0.86f, 0.70f) : x.k == 's' ? new Color(1f, 0.97f, 0.90f) : new Color(0.90f, 0.95f, 0.88f);
                var cell = COUI.Img(cardBg.transform, "Gun" + d, COArt.CardBg, bg);
                COUI.Place(cell.rectTransform, new Vector2(0.5f, 1), new Vector2((c - (cols - 1) * 0.5f) * cw, -330 - r * ch), new Vector2(cw - 10, ch - 12), new Vector2(0.5f, 1));
                var brd = COUI.Img(cell.transform, "Cerceve", COArt.CardBorder,
                    isToday && ready ? COColors.Gold : big ? COColors.A(COColors.TeaDark, 0.8f) : COColors.A(COColors.GoldDark, 0.45f));
                COUI.Stretch(brd.rectTransform, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0);
                // gun seridi
                var rib = COUI.Img(cell.transform, "Gun", COArt.Pill, big ? COColors.TeaDark : isToday && ready ? COColors.Green : COColors.A(COColors.InkSoft, 0.75f));
                COUI.Place(rib.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(76, 32), new Vector2(0.5f, 1));
                var dl = COUI.Txt(rib.transform, (d + 1).ToString(), 22, COColors.Cream, true);
                COUI.Stretch(dl.rectTransform, 0, 1, 0, 0);
                var ic = COUI.Icon(cell.transform, big ? "chest" : IconOf(x.k), new Vector2(big ? 74 : 60, big ? 74 : 60), Color.white);
                COUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(big ? 74 : 60, big ? 74 : 60));
                var am = COUI.Txt(cell.transform, Label(x), 26, COColors.Ink, true);
                COUI.Place(am.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(124, 32), new Vector2(0.5f, 0));
                if (done)
                {
                    // alinmis: soluk + yesil onay
                    var veil = COUI.Img(cell.transform, "Ortu", COArt.CardBg, new Color(0.25f, 0.18f, 0.10f, 0.45f));
                    COUI.Stretch(veil.rectTransform);
                    var ok = COUI.Img(cell.transform, "Onay", COArt.Circle, COColors.Green);
                    COUI.Place(ok.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(64, 64));
                    COUI.Stretch(COUI.Img(ok.transform, "H", COArt.Ring, COColors.Cream).rectTransform);
                    var ck = COUI.Icon(ok.transform, "check", new Vector2(40, 40), COColors.Cream);
                    ck.rectTransform.anchoredPosition = Vector2.zero;
                }
                if (isToday && ready) cell.gameObject.AddComponent<COMapPulse>();
            }

            if (ready)
            {
                var t = Days[Mathf.Clamp(today, 0, Days.Length - 1)];
                MainButton(ClaimText(t, 1), COColors.Green, COColors.Cream, 230, 640, () => Claim(1));
                if (COAds.RewardedReady)
                {
                    var ad = MainButton("", COColors.Gold, COColors.Ink, 90, 640, () =>
                        COAds.ShowRewarded(ok => { if (ok) Claim(2); }, "gift_double"));
                    COConfirm.AdLabel(ad.transform.Find("Yuz"), COLoc2.F("gift.double2", ClaimShort(t, 2)));
                }
            }
            else Body(COLoc2.T("gift.tomorrow"), -1180, 60, 32).alignment = TextAnchor.MiddleCenter;
        }

        static string ClaimShort(Day t, int mult) => t.k == 's' ? COLoc2.F("gift.sugar", t.n * mult) : "+" + (t.n * mult) + " " + NameOf(t.k);
        static string ClaimText(Day t, int mult) => COLoc2.F("gift.take", ClaimShort(t, mult));

        void Claim(int mult)
        {
            if (!Ready) return;
            int d = Mathf.Clamp(COSave.giftDay, 0, Days.Length - 1);
            var t = Days[d];
            int n = t.n * mult;
            switch (t.k)
            {
                case 'u': COSave.bUndo += n; break;
                case 'h': COSave.bHint += n; break;
                case 'f': COSave.bStrainer += n; break;
                case 'g': COSave.bGlass += n; break;
                case 'm': COSave.bMoves3 += n; break;
                case 'e': COSave.bStartGlass += n; break;
                default: COSave.coins += n; break;
            }
            if (Big(d)) { COSave.bUndo++; COSave.bHint++; COSave.bGlass++; COSave.bStrainer++; }
            COSave.giftDay = (COSave.giftDay + 1) % Days.Length;
            COSave.giftLast = COSave.Today;
            COSave.Save();
            COOlay.Gonder("gift_claim", "day", d + 1, "mult", mult);
            COAudio.Play("sfx_pouch", 0.9f, 0.03f);
            COToast.Show(ClaimShort(t, mult) + (Big(d) ? "  ·  " + COLoc2.T("gift.chest") : ""), 2.2f);
            COApp.I.RefreshHome();
            Close();
        }
    }
}
