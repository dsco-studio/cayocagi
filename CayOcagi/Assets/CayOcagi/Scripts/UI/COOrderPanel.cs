using System;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v2.1 Haftanin Siparisi penceresi: uc siparis satiri + ucu bitince buyuk odul
    public class COOrderPanel : COModal
    {
        public static void Show()
        {
            var m = Spawn<COOrderPanel>("Siparis");
            m.Build();
        }

        RectTransform liste;

        void Build()
        {
            BuildBase(new Vector2(940, 1310), true);
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var usta = COUsta.Portrait(cardBg.transform, COUsta.Mood.Cheer, 210);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(210, 210));
            var t = COUI.Fit(Title(COLoc2.T("ord.title"), -186, 58), 36);
            t.rectTransform.sizeDelta = new Vector2(780, 74);
            Body(COLoc2.T("ord.body"), -232, 96, 32).alignment = TextAnchor.UpperCenter;
            var kalan = COUI.Txt(cardBg.transform, COOrder.DaysLeft <= 1 ? COLoc2.T("ord.last") : COLoc2.F("ord.left", COOrder.DaysLeft), 30, COColors.TeaDark, true);
            COUI.Place(kalan.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -350), new Vector2(760, 44));
            liste = COUI.Rect(cardBg.transform, "Liste");
            COUI.Place(liste, new Vector2(0.5f, 1), new Vector2(0, -384), new Vector2(860, 960), new Vector2(0.5f, 1));
            Ciz();
        }

        void Ciz()
        {
            for (int i = liste.childCount - 1; i >= 0; i--) Destroy(liste.GetChild(i).gameObject);
            var it = COOrder.Items;
            float y = -104;
            for (int i = 0; i < it.Length; i++)
            {
                int k = i; var x = it[i];
                var row = COUI.Img(liste, "Satir", COArt.Round, COColors.A(COColors.CreamDark, 0.75f));
                COUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(850, 200));
                // cayin rengi: altin halkali damla + renk korlugu simgesi
                var dm = COUI.Img(row.transform, "Cay", COArt.Circle, Liquid.ColorOf(x.liq));
                COUI.Place(dm.rectTransform, new Vector2(0, 0.5f), new Vector2(92, 0), new Vector2(124, 124));
                COUI.Stretch(COUI.Img(dm.transform, "H", COArt.Ring, COColors.GoldDark).rectTransform);
                var sy = COUI.Icon(dm.transform, "sym" + x.liq, new Vector2(62, 62), COColors.A(Color.white, 0.92f));
                sy.rectTransform.anchoredPosition = Vector2.zero;
                var ad = COUI.Fit(COUI.Txt(row.transform, COLoc.T(Liquid.NameKey(x.liq)), 38, COColors.Ink, true, TextAnchor.MiddleLeft), 24);
                COUI.Place(ad.rectTransform, new Vector2(0, 1), new Vector2(176, -56), new Vector2(400, 54), new Vector2(0, 0.5f));
                var bar = COUI.Img(row.transform, "Cubuk", COArt.Pill, new Color(0.10f, 0.05f, 0.03f, 0.55f));
                COUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(176, 60), new Vector2(400, 56), new Vector2(0, 0.5f));
                float oran = Mathf.Clamp01((float)x.have / x.target);
                var fill = COUI.Img(bar.transform, "Dolu", COArt.Pill, x.Done ? COColors.Green : COColors.Gold);
                fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.13f, oran), 1);
                fill.rectTransform.offsetMin = new Vector2(4, 4); fill.rectTransform.offsetMax = new Vector2(-4, -4);
                if (x.have <= 0) fill.enabled = false;
                var sayi = COUI.Txt(bar.transform, Mathf.Min(x.have, x.target) + " / " + x.target, 32, COColors.Cream, true);
                COUI.Stretch(sayi.rectTransform, 0, 2, 0, 0);
                var ol = sayi.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0.1f, 0.04f, 0.01f, 0.8f); ol.effectDistance = new Vector2(2, -2);
                // sag: odul ya da durum
                if (x.claimed)
                {
                    var ok = COUI.Img(row.transform, "Onay", COArt.Circle, COColors.Green);
                    COUI.Place(ok.rectTransform, new Vector2(1, 0.5f), new Vector2(-130, 0), new Vector2(100, 100));
                    var ck = COUI.Icon(ok.transform, "check", new Vector2(62, 62), COColors.Cream); ck.rectTransform.anchoredPosition = Vector2.zero;
                }
                else
                {
                    var b = COUI.Btn(row.transform, "Al", new Vector2(220, 112), x.Done ? COColors.Green : COColors.CreamDark, () => Al(k), null, x.Done);
                    COUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-130, 0), new Vector2(220, 112));
                    COUI.IconRow(b.transform.Find("Yuz"), 56, x.Done ? COColors.Cream : COColors.InkSoft, "@sugar", "+" + x.Reward);
                    b.interactable = x.Done;
                    if (x.Done) StartCoroutine(Nabiz(b.transform));
                }
                y -= 216;
            }
            // buyuk odul
            y -= 14;
            bool hazir = COOrder.AllClaimed && !COOrder.BonusClaimed;
            var od = COUI.Btn(liste, "Buyuk", new Vector2(850, 176), hazir ? COColors.Green : COOrder.BonusClaimed ? COColors.CreamDark : COColors.Gold, () => BuyukAl(), null, true);
            COUI.Place((RectTransform)od.transform, new Vector2(0.5f, 1), new Vector2(0, y - 8), new Vector2(850, 176));
            var yuz = od.transform.Find("Yuz"); var renk = hazir ? COColors.Cream : COColors.Ink;
            var bt = COUI.Fit(COUI.Txt(yuz, COLoc2.T(COOrder.BonusClaimed ? "ord.bonusDone" : hazir ? "ord.bonusTake" : "ord.bonus"), 34, renk, true), 22);
            COUI.Place(bt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -44), new Vector2(780, 50));
            var kutu = COUI.Rect(yuz, "Oduller"); COUI.Place(kutu, new Vector2(0.5f, 0), new Vector2(0, 60), new Vector2(780, 80));
            COUI.IconRow(kutu, 60, renk, "@sugar", "+" + COOrder.BonusCoins, " ", "@hint", "+1", " ", "@strainer", "+1");
            od.interactable = hazir;
            if (hazir) StartCoroutine(Nabiz(od.transform));
        }

        System.Collections.IEnumerator Nabiz(Transform t)
        {
            while (t != null) { yield return COAnim.Punch(t, 0.05f, 0.5f); yield return COTime.Wait(0.9f); }
        }

        void Al(int i)
        {
            int od = COOrder.Claim(i);
            if (od <= 0) return;
            COAudio.Play("sfx_pouch", 0.9f, 0.03f);
            COHaptics.Play(COHaptics.Kind.Success);
            COToast.Show("+" + od + " " + COLoc.T("win.reward").ToLowerInvariant(), 1.6f);
            COApp.I.RefreshHome();
            COAchievements.Check();
            Ciz();
        }

        void BuyukAl()
        {
            if (!COOrder.ClaimBonus()) return;
            COAudio.Win();
            COHaptics.Play(COHaptics.Kind.Success);
            COApp.I.RefreshHome();
            COAchievements.Check();
            Ciz();
        }
    }

    // v2.1 dil secimi: dilin kendi adiyla liste
    public class CODilPanel : COModal
    {
        public static void Show(bool fromGame)
        {
            var m = Spawn<CODilPanel>("Diller");
            m.Build(fromGame);
        }

        void Build(bool fromGame)
        {
            int n = COLoc.Langs.Length, satir = (n + 1) / 2;
            float h = 250 + satir * 146;
            BuildBase(new Vector2(880, h), true);
            Title(COLoc.T("set.lang"), -84, 60);
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close(() => COSettings.Show(fromGame)));
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            for (int i = 0; i < n; i++)
            {
                string kod = COLoc.Langs[i]; bool secili = COSave.lang == kod;
                var b = COUI.Btn(cardBg.transform, "Dil_" + kod, new Vector2(372, 122), secili ? COColors.Green : COColors.Cream, () =>
                {
                    COSave.lang = kod;
                    COSave.Save();
                    COApp.I.OnLanguageChanged();
                    Close(() => COSettings.Show(fromGame));
                });
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(i % 2 == 0 ? -196 : 196, -230 - (i / 2) * 146), new Vector2(372, 122));
                COUI.Label(b, COLoc.LangNames[i], 38, secili ? COColors.Cream : COColors.Ink);
            }
        }
    }
}
