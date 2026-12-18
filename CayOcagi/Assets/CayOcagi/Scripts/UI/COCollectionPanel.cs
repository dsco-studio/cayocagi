using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // "Cay Ocagim" koleksiyon penceresi: sekmeler (Bardak / Tabak / Masa), 2 sutunlu kaydirilabilir urun izgarasi.
    // Her kart: onizleme, ad, durum (Secili / Sec / fiyat / kilit).
    public class COCollectionPanel : COModal
    {
        const float CardW = 860 * 0.5f - 34, CardH = 500;
        COCollection.Kind tab = COCollection.Kind.Glass;
        readonly List<Button> tabButtons = new List<Button>();
        RectTransform content;
        ScrollRect scroll;
        Text coinText;

        public static void Show()
        {
            var m = Spawn<COCollectionPanel>("Koleksiyon");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);

            var badge = COUI.Img(cardBg.transform, "Rozet", COArt.Circle, COColors.Night);
            COUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            COUI.Stretch(COUI.Img(badge.transform, "Halka", COArt.Ring, COColors.Gold).rectTransform);
            var ic = COUI.Icon(badge.transform, "collection", new Vector2(126, 126), COColors.Gold);
            ic.rectTransform.anchoredPosition = new Vector2(0, 2);
            StartCoroutine(COAnim.Pop(badge.transform, 0.5f, 0.3f));

            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            // sol ustte seker
            var pill = COUI.Img(cardBg.transform, "Seker", COArt.Pill, COColors.CreamDark);
            COUI.Place(pill.rectTransform, new Vector2(0, 1), new Vector2(130, -70), new Vector2(200, 80));
            var sg = COUI.Icon(pill.transform, "sugar", new Vector2(62, 62), Color.white);
            COUI.Place(sg.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 2), new Vector2(62, 62));
            coinText = COUI.Txt(pill.transform, "", 38, COColors.Ink, true);
            COUI.Stretch(coinText.rectTransform, 70, 2, 10, 0);

            Title(COLoc.T("col.title"), -170, 62);
            Body(COLoc.T("col.sub"), -222, 50, 32).alignment = TextAnchor.MiddleCenter;

            // sekmeler
            for (int i = 0; i < 4; i++)
            {
                var k = (COCollection.Kind)i;
                var b = COUI.Btn(cardBg.transform, "Sekme" + i, new Vector2(196, 92), COColors.CreamDark, () => SetTab(k), null, false);
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2((i - 1.5f) * 206, -312), new Vector2(196, 92));
                COUI.Fit(COUI.Label(b, COLoc.T("col.tab" + i), 32, COColors.InkSoft), 20);
                tabButtons.Add(b);
            }

            // kaydirilabilir izgara
            var view = COUI.Img(cardBg.transform, "Gorunum", COArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = new Vector2(0, 0); vrt.anchorMax = new Vector2(1, 1);
            vrt.offsetMin = new Vector2(24, 40); vrt.offsetMax = new Vector2(-24, -376);
            view.gameObject.AddComponent<RectMask2D>();
            content = COUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = Vector2.zero;
            scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = vrt;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.scrollSensitivity = 30;

            SetTab(COCollection.Kind.Glass);
        }

        void SetTab(COCollection.Kind k)
        {
            tab = k;
            for (int i = 0; i < tabButtons.Count; i++)
            {
                bool on = i == (int)k;
                tabButtons[i].transform.Find("Yuz").GetComponent<Image>().color = on ? COColors.Tea : COColors.CreamDark;
                tabButtons[i].GetComponentInChildren<Text>().color = on ? COColors.Cream : COColors.InkSoft;
            }
            Rebuild(null);
        }

        void Rebuild(string celebrate)
        {
            coinText.text = COSave.coins.ToString();
            foreach (Transform c in content) Destroy(c.gameObject);
            int i = 0;
            foreach (var it in COCollection.Of(tab))
            {
                int col = i % 2, row = i / 2;
                var card = ItemCard(it);
                COUI.Place(card, new Vector2(0.5f, 1), new Vector2((col - 0.5f) * (CardW + 24), -16 - row * (CardH + 24)), new Vector2(CardW, CardH), new Vector2(0.5f, 1));
                if (it.id == celebrate) StartCoroutine(Celebrate(card));
                i++;
            }
            int rows = (i + 1) / 2;
            content.sizeDelta = new Vector2(0, 32 + rows * (CardH + 24));
            if (celebrate == null) content.anchoredPosition = Vector2.zero;
        }

        RectTransform ItemCard(COCollection.Item it)
        {
            bool owned = COCollection.Owned(it);
            bool unlocked = COCollection.Unlocked(it);
            bool selected = COCollection.SelectedId(it.kind) == it.id;

            var bg = COUI.Img(content, it.id, COArt.Round, selected ? COColors.A(COColors.Gold, 0.22f) : COColors.A(COColors.CreamDark, 0.55f));
            var rt = bg.rectTransform;
            var br = COUI.Img(rt, "Cerceve", COArt.CardBorder, selected ? COColors.Gold : COColors.A(COColors.Gold, 0.35f));
            COUI.Stretch(br.rectTransform);

            var th = COUI.Img(rt, "Onizleme", COArt.Get(it.Thumb), unlocked || owned ? Color.white : new Color(0.55f, 0.52f, 0.5f, 1f));
            th.preserveAspect = true;
            COUI.Place(th.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(300, 300), new Vector2(0.5f, 1));
            if (!unlocked && !owned)
            {
                var lk = COUI.Img(th.transform, "Kilit", COArt.Circle, COColors.A(COColors.Ink, 0.82f));
                COUI.Place(lk.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(110, 110));
                var li = COUI.Icon(lk.transform, "lock", new Vector2(58, 58), COColors.Cream);
                li.rectTransform.anchoredPosition = new Vector2(0, 2);
            }

            var name = COUI.Txt(rt, COLoc.T(it.NameKey), 32, COColors.Ink, true);
            COUI.Place(name.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -350), new Vector2(CardW - 20, 50));

            // durum / eylem
            var act = new Vector2(CardW - 70, 96);
            var actPos = new Vector2(0, 66);
            if (selected)
            {
                var p = COUI.Img(rt, "Secili", COArt.Pill, COColors.Green);
                COUI.Place(p.rectTransform, new Vector2(0.5f, 0), actPos, new Vector2(CardW - 90, 80));
                var ck = COUI.Icon(p.transform, "check", new Vector2(44, 44), COColors.Cream);
                COUI.Place(ck.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-70, 2), new Vector2(44, 44));
                var t = COUI.Txt(p.transform, COLoc.T("col.selected"), 34, COColors.Cream, true, TextAnchor.MiddleLeft);
                COUI.Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(40, 2), new Vector2(170, 60));
            }
            else if (owned)
            {
                var b = COUI.Btn(rt, "Sec", act, COColors.Cream, () => { COCollection.Select(it); COAudio.Play("sfx_select", 0.6f); Rebuild(it.id); });
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), actPos, act);
                COUI.Label(b, COLoc.T("col.select"), 38, COColors.Ink);
            }
            else if (unlocked)
            {
                bool afford = COSave.coins >= it.price;
                var b = COUI.Btn(rt, "Al", act, afford ? COColors.Green : COColors.CreamDark, () => Buy(it));
                COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), actPos, act);
                var face = b.transform.Find("Yuz");
                var sg = COUI.Icon(face, "sugar", new Vector2(60, 60), Color.white);
                COUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-58, 6), new Vector2(60, 60));
                var pt = COUI.Txt(face, it.price.ToString(), 42, afford ? COColors.Cream : COColors.InkSoft, true, TextAnchor.MiddleLeft);
                COUI.Place(pt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(46, 6), new Vector2(130, 70));
            }
            else
            {
                string req = !COCollection.LevelOk(it) ? COLoc.F("col.lock", it.level) : COLoc.F("col.lockStars", it.stars);
                var p = COUI.Img(rt, "Kilitli", COArt.Pill, COColors.A(COColors.Ink, 0.10f));
                COUI.Place(p.rectTransform, new Vector2(0.5f, 0), actPos, new Vector2(CardW - 90, 80));
                var li = COUI.Icon(p.transform, COCollection.LevelOk(it) ? "star" : "lock", new Vector2(40, 40), COColors.InkSoft);
                COUI.Place(li.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-82, 2), new Vector2(40, 40));
                var t = COUI.Txt(p.transform, req, 32, COColors.InkSoft, true, TextAnchor.MiddleLeft);
                COUI.Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(26, 2), new Vector2(190, 60));
            }
            return rt;
        }

        void Buy(COCollection.Item it)
        {
            COConfirm.Show(COLoc.T(it.NameKey), COLoc.T("col.buyQ"), "collection", it.price, () =>
            {
                if (!COApp.I.Spend(it.price)) return;
                COCollection.Own(it);
                COCollection.Select(it);
                COAudio.Play("sfx_buy", 0.85f, 0f);
                COHaptics.Play(COHaptics.Kind.Success);
                Rebuild(it.id);
            });
        }

        // yeni secilen/alinan kart: esneyerek buyur, arkasinda altin isik
        IEnumerator Celebrate(RectTransform card)
        {
            var glow = COUI.Img(content, "Isik", COArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = card.anchorMin;
            glow.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            glow.rectTransform.anchoredPosition = card.anchoredPosition + new Vector2(0, -CardH * 0.5f);
            glow.rectTransform.sizeDelta = new Vector2(CardW * 1.6f, CardH * 1.4f);
            glow.transform.SetSiblingIndex(card.GetSiblingIndex());
            yield return COAnim.Run(0.5f, t =>
            {
                if (card == null) return;
                card.localScale = Vector3.one * Mathf.LerpUnclamped(0.9f, 1f, COAnim.OutBack(t, 2.6f));
                if (glow) glow.color = new Color(1f, 0.8f, 0.4f, Mathf.Sin(t * Mathf.PI) * 0.8f);
            });
            if (glow) Destroy(glow.gameObject);
        }

        public override void Close(System.Action after = null)
        {
            COApp.I.RefreshHome();
            base.Close(after);
        }
    }
}
