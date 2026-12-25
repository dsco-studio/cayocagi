using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Tum modal pencereler icin ortak taban: karartma + kart + acilis/kapanis animasyonu
    public abstract class COModal : MonoBehaviour
    {
        protected RectTransform card;
        protected Image cardBg;
        protected CanvasGroup group;
        bool closing;

        // geri tusuyla kapatilabilir mi (arka plana dokununca kapanan pencereler)
        public bool BackClosable { get; private set; }
        // arka plana dokununca kapanmayan kartlarda Android geri tusu: kart kapanir, bu is yapilir (cogunda ana sayfa); null = geri tusu ise yaramaz
        public Action Geri;

        protected void BuildBase(Vector2 size, bool dimClose)
        {
            BackClosable = dimClose;
            var rt = (RectTransform)transform;
            COUI.Stretch(rt);
            COUI.Dim(rt, 0.72f, dimClose ? (Action)(() => Close()) : () => { });
            cardBg = COUI.Panel(rt, "Kart", size);
            card = (RectTransform)cardBg.transform.parent;
            COUI.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, 20), size);
            group = COUI.Group(gameObject);
            COApp.I.Board.InputLocked = true;
            COApp.Wake();
            StartCoroutine(COUI.ShowModal(card, group));
        }

        // 3.0 kazanma kartlari: ekranin ustu karartilmaz, sevinen musteriler gorunur; kart tezgahin altina iner
        protected void Sahneli()
        {
            if (COApp.I.HomeOpen) return; var d = transform.Find("Karartma"); if (d != null) { var i = d.GetComponent<Image>(); i.sprite = COUI.Gecis; i.type = Image.Type.Simple; }
            float h = ((RectTransform)transform).rect.height, w = card.sizeDelta.y; if (h < 100) return; float ust = h * (CODunya.TezF + .012f), y = h * .5f - ust - w * .5f; card.anchoredPosition = new Vector2(0, Mathf.Clamp(y, -h * .5f + w * .5f + 26, 20));
        }

        protected Text Title(string s, float y, int size = 58)
        {
            var t = COUI.Txt(cardBg.transform, s, size, COColors.Ink, true);
            COUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(card.sizeDelta.x - 80, 80));
            return t;
        }

        protected Text Body(string s, float y, float h, int size = 36)
        {
            var t = COUI.Txt(cardBg.transform, s, size, COColors.InkSoft);
            COUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(card.sizeDelta.x - 110, h), new Vector2(0.5f, 1));
            return t;
        }

        protected Button MainButton(string label, Color c, Color tc, float y, float w, Action a)
        {
            var b = COUI.Btn(cardBg.transform, "Buton", new Vector2(w, 128), c, a);
            if (y < 100) y += 14;   // alt cerceveye binmesin
            COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, y), new Vector2(w, 128));
            COUI.Label(b, label, 44, tc);
            return b;
        }

        // ana dugmenin altindaki sade ikinci secenek ("Daha sonra", "Ana sayfa")
        protected Button IkinciDugme(string label, float y, Action a)
        {
            var b = COUI.Btn(cardBg.transform, "Sonra", new Vector2(460, 88), new Color(0, 0, 0, 0), a, null, false); COUI.Place((RectTransform)b.transform, new Vector2(.5f, 0), new Vector2(0, y), new Vector2(460, 88)); COUI.Fit(COUI.Label(b, label, 36, COColors.InkSoft, false), 20); return b;
        }

        public virtual void Close(Action after = null)
        {
            if (closing) return;
            closing = true;
            StartCoroutine(COUI.HideModal(card, group, () =>
            {
                if (COApp.I.ModalCount() <= 1) COApp.I.Board.InputLocked = COApp.I.HomeOpen;
                Destroy(gameObject);
                after?.Invoke();
            }));
        }

        protected static T Spawn<T>(string name) where T : COModal
        {
            var rt = COUI.Rect(COApp.I.ModalRoot, name);
            return rt.gameObject.AddComponent<T>();
        }
    }

    // Seker harcama onayi
    public class COConfirm : COModal
    {
        // onAd verilirse "Reklam izle, ucretsiz al" secenegi de cikar (v1.3)
        public static void Show(string title, string body, string icon, int price, Action onBuy, Action onAd = null)
        {
            var m = Spawn<COConfirm>("Onay");
            bool hasBody = !string.IsNullOrEmpty(body);
            bool afford = COSave.coins >= price;
            float extra = onAd != null ? 150 : 0;
            m.BuildBase(new Vector2(820, (hasBody ? 700 : 620) + (afford ? 0 : 60) + extra), true);
            var circle = COUI.Img(m.cardBg.transform, "IkonZemin", COArt.Circle, COColors.CreamDark);
            COUI.Place(circle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(170, 170));
            var ic = COUI.Icon(circle.transform, icon, new Vector2(96, 96), COColors.Ink);
            ic.rectTransform.anchoredPosition = Vector2.zero;
            m.Title(title, -270);
            if (hasBody) m.Body(body, -320, 90, 32);

            var buy = m.MainButton("", afford ? COColors.Green : COColors.CreamDark, COColors.Cream, 190 + extra, 560, () =>
            {
                if (COSave.coins < price) { COToast.Show(COLoc.T("buy.short")); COAudio.Error(); return; }
                m.Close(onBuy);
            });
            var face = buy.transform.Find("Yuz");
            var sg = COUI.Icon(face, "sugar", new Vector2(70, 70), Color.white);
            COUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-70, 2), new Vector2(70, 70));
            var pt = COUI.Txt(face, price.ToString(), 50, afford ? COColors.Cream : COColors.InkSoft, true, TextAnchor.MiddleLeft);
            COUI.Place(pt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(60, 2), new Vector2(160, 80));

            if (onAd != null)
            {
                var ad = m.MainButton("", COColors.Gold, COColors.Ink, 190, 560, () => m.Close(onAd));
                AdLabel(ad.transform.Find("Yuz"), COLoc.T("ad.free"));
            }

            var cancel = COUI.Btn(m.cardBg.transform, "Vazgec", new Vector2(360, 80), new Color(0, 0, 0, 0), () => m.Close(), null, false);
            COUI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(360, 80));
            COUI.Label(cancel, COLoc.T("buy.cancel"), 36, COColors.InkSoft, false);
            if (!afford)
            {
                var s = COUI.Txt(m.cardBg.transform, COLoc.T("buy.short"), 32, COColors.TeaDark, true);
                COUI.Place(s.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 290 + extra), new Vector2(700, 50));
            }
        }

        // video simgesi + yazi (odullu reklam butonlari)
        public static void AdLabel(Transform face, string text, int size = 40)
        {
            // reklam: klaket ikonu (yazi yerine gorsel) + kisa yazi
            // simge + yazi birlikte dugmenin tam ortasinda; yazi sigmazsa kuculur
            var vi = COUI.Icon(face, "adfilm", new Vector2(78, 78), Color.white); var t = COUI.Txt(face, text, size, COColors.Ink, true);
            COUI.CenterRow(vi, t, 14, Mathf.Max(80, ((RectTransform)face).rect.width - 78 - 14 - 48), 6);
        }
    }

    // Bolum sonu
    public class COWin : COModal
    {
        protected Text rewardText;
        protected RectTransform rewardIcon;

        public static void Show(int level, bool hard, int baseReward, int bonus, int streak, int stars, Action onNext, string ad = null, Action geri = null)
        {
            var m = Spawn<COWin>("Kazandin"); m.ozelAd = ad; m.Geri = geri;
            m.Build(level, hard, baseReward, bonus, streak, stars, onNext);
        }

        string ozelAd;
        void Build(int level, bool hard, int baseReward, int bonus, int streak, int stars, Action onNext)
        {
            BuildBase(new Vector2(860, 1230), false); Sahneli();
            Badge(hard ? COColors.TeaDark : COColors.Night, null, 230);

            var title = Title(COLoc.T(hard ? "win.hard" : "win.title"), -178, 64);
            COUI.Ribbon(cardBg.transform, title, !hard);
            var sub = Body(ozelAd ?? COLevels.Title(null, level), -256, 50, 36);
            sub.alignment = TextAnchor.MiddleCenter;

            StarRow(-398, stars);
            RewardRow(-510, -620);

            // v1.2: Caycı Usta'nin bir sozu
            COUsta.Mood mood; string say;
            if (hard) { mood = COUsta.Mood.Proud; say = "usta.hard"; }
            else if (stars >= 3) { mood = COUsta.Mood.Proud; say = "usta.win2"; }
            else
            {
                int r = UnityEngine.Random.Range(0, 3);
                mood = r == 1 ? COUsta.Mood.Wink : COUsta.Mood.Smile;
                say = r == 0 ? "usta.win1" : r == 1 ? "usta.win3" : "usta.win4";
            }
            UstaSays(-765, mood, COLoc.T(say));

            float y = -870;
            if (bonus > 0)
            {
                var b = Body(COLoc2.F("win.moves", bonus), y, 46, 32);
                b.alignment = TextAnchor.MiddleCenter;
                b.color = COColors.GreenDark;
                y -= 50;
            }
            if (streak >= 3)
            {
                var s = Body(COLoc.F("win.streak", streak), y, 46, 30);
                s.alignment = TextAnchor.MiddleCenter;
            }

            Button next = null;
            next = MainButton(COLoc.T("win.next"), COColors.Green, COColors.Cream, 90, 600, () =>
            {
                next.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onNext)));
            });
            StartCoroutine(CountUp(baseReward + bonus));
            AdDouble(-620, baseReward + bonus);
        }

        // v1.3: odul satirinin saginda "2× (reklam)" butonu: izlenirse ayni odul bir kez daha eklenir
        protected void AdDouble(float rowY, int amount)
        {
            if (amount <= 0 || !COAds.RewardedReady) return;
            var row = cardBg.transform.Find("OdulSatiri") as RectTransform;
            if (row != null) row.anchoredPosition = new Vector2(-110, rowY);
            Button b = null;
            b = COUI.Btn(cardBg.transform, "ReklamIkiKat", new Vector2(220, 110), COColors.Gold, () =>
            {
                b.interactable = false;
                COAds.ShowRewarded(ok =>
                {
                    if (!ok) { b.interactable = true; return; }
                    COSave.coins += amount;
                    COSave.Save();
                    OrtalaOdul(amount * 2);
                    rewardText.text = "+" + (amount * 2);
                    StartCoroutine(COAnim.Punch(rewardText.transform.parent, 0.18f, 0.35f));
                    COAudio.Play("sfx_buy", 0.8f);
                    b.gameObject.SetActive(false);
                    if (row != null) row.anchoredPosition = new Vector2(0, rowY);
                }, "double_win");
            });
            COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(200, rowY), new Vector2(220, 110));
            COConfirm.AdLabel(b.transform.Find("Yuz"), "2×", 46);
        }

        // Caycı Usta portresi + konusma balonu (tek satir)
        protected void UstaSays(float y, COUsta.Mood mood, string text)
        {
            var row = COUI.Rect(cardBg.transform, "UstaSatiri");
            COUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(720, 124));
            // konusma balonu: ince ceviz cerceveli parsomen + Ustaya bakan kuyruk
            var tail = COUI.Img(row, "Kuyruk", COArt.Px, new Color(0.45f, 0.22f, 0.14f, 1f));
            COUI.Place(tail.rectTransform, new Vector2(0, 0.5f), new Vector2(140, -6), new Vector2(30, 30));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var bub = COUI.Img(row, "Balon", COArt.Panel, Color.white);
            bub.pixelsPerUnitMultiplier = 2.4f;
            COUI.Place(bub.rectTransform, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(580, 118), new Vector2(0, 0.5f));
            var tailIn = COUI.Img(row, "KuyrukIc", COArt.Px, new Color(0.95f, 0.84f, 0.68f, 1f));
            COUI.Place(tailIn.rectTransform, new Vector2(0, 0.5f), new Vector2(144, -6), new Vector2(20, 20));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var t = COUI.Txt(bub.transform, text, 32, COColors.Ink, true, TextAnchor.MiddleCenter);
            COUI.Stretch(t.rectTransform, 28, 12, 24, 10);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 22; t.resizeTextMaxSize = 32; t.verticalOverflow = VerticalWrapMode.Truncate;
            t.lineSpacing = 0.92f;
            var p = COUsta.Portrait(row, mood, 124);
            COUI.Place(p, new Vector2(0, 0.5f), new Vector2(62, 0), new Vector2(124, 124));
            if (!COSave.reduceMotion) StartCoroutine(COAnim.Pop(p, 0.45f, 0.5f));
        }

        // uc yildiz: ortadaki buyuk ve yukarida; kazanilanlar sirayla parlayarak dolar
        protected void StarRow(float y, int stars)
        {
            var row = COUI.Rect(cardBg.transform, "Yildizlar");
            COUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(520, 160));
            for (int i = 0; i < 3; i++)
            {
                float sz = i == 1 ? 150 : 118;
                var pos = new Vector2((i - 1) * 150, i == 1 ? 14 : -6);
                var empty = COUI.Icon(row, "star", new Vector2(sz, sz), COColors.A(COColors.InkSoft, 0.18f));
                COUI.Place(empty.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
                empty.transform.localRotation = Quaternion.Euler(0, 0, (i - 1) * -10f);
                if (i < stars) StartCoroutine(FillStar(row, pos, sz, (i - 1) * -10f, 0.45f + i * 0.28f, i));
            }
        }

        IEnumerator FillStar(RectTransform row, Vector2 pos, float sz, float rot, float delay, int i)
        {
            var glow = COUI.Img(row, "Isik", COArt.Get("fx_glow"), new Color(1f, 0.8f, 0.35f, 0f));
            COUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz * 2.4f, sz * 2.4f));
            var sh = COUI.Icon(row, "star", new Vector2(sz, sz), COColors.A(COColors.GoldDark, 0.9f));
            COUI.Place(sh.rectTransform, new Vector2(0.5f, 0.5f), pos + new Vector2(0, -6), new Vector2(sz, sz));
            var st = COUI.Icon(row, "star", new Vector2(sz, sz), COColors.Gold);
            COUI.Place(st.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
            var hi = COUI.Icon(st.transform, "star", new Vector2(sz * 0.55f, sz * 0.55f), new Color(1f, 0.93f, 0.7f, 0.85f));
            hi.rectTransform.anchoredPosition = new Vector2(-sz * 0.04f, sz * 0.05f);
            sh.transform.localRotation = st.transform.localRotation = Quaternion.Euler(0, 0, rot);
            sh.transform.localScale = st.transform.localScale = Vector3.zero;
            yield return COTime.Wait(delay);
            COAudio.Play("sfx_star", 0.8f, 0f, 1f + 0.12f * i);
            COHaptics.Play(COHaptics.Kind.Light);
            yield return COAnim.Run(0.42f, t =>
            {
                float s = Mathf.LerpUnclamped(1.7f, 1f, COAnim.OutBack(t, 2.2f));
                if (t < 0.15f) s = Mathf.Lerp(0f, 1.7f, t / 0.15f);
                st.transform.localScale = sh.transform.localScale = Vector3.one * s;
                glow.color = new Color(1f, 0.8f, 0.35f, Mathf.Sin(t * Mathf.PI) * 0.9f);
            });
            st.transform.localScale = sh.transform.localScale = Vector3.one;
            Destroy(glow.gameObject);
        }

        // ust: koyu daire, altin halka, icinde gorsel (karttan tasar)
        protected Image Badge(Color bg, Sprite icon, float iconSize, Color? iconColor = null)
        {
            // arkada yavasca donen altin isinlar (kutlama hissi)
            var rays = COUI.Img(cardBg.transform, "Isinlar", COArt.Get("fx_rays"), new Color(1f, 0.85f, 0.45f, 0.55f));
            COUI.Place(rays.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(640, 640));
            if (!COSave.reduceMotion) rays.gameObject.AddComponent<COSpin>();
            var badge = COUI.Img(cardBg.transform, "Rozet", COArt.Circle, bg);
            COUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            COUI.GoldRing(badge.transform);
            if (icon == null)
            {
                // secili koleksiyon bardagi + tabagi + buhar
                var tc = COUI.TeaCup(badge.transform, "win_cup", COUI.WinSaucer);
                COUI.Place(tc, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(iconSize, iconSize));
            }
            else
            {
                var cup = COUI.Img(badge.transform, "Gorsel", icon, iconColor ?? Color.white);
                cup.preserveAspect = true;
                COUI.Place(cup.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(iconSize, iconSize));
            }
            StartCoroutine(COAnim.Pop(badge.transform, 0.5f, 0.3f));
            return badge;
        }

        protected void RewardRow(float labelY, float rowY)
        {
            var lbl = Body(COLoc.T("win.reward"), labelY, 46, 32);
            lbl.alignment = TextAnchor.MiddleCenter;
            var row = COUI.Img(cardBg.transform, "OdulSatiri", COArt.Get("ui_plaque", 56f), Color.white, true);
            COUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, rowY), new Vector2(400, 136));
            var sg = COUI.Icon(row.transform, "sugar", new Vector2(96, 96), Color.white);
            COUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-92, 4), new Vector2(96, 96));
            rewardIcon = sg.rectTransform;
            rewardText = COUI.Txt(row.transform, "+0", 60, COColors.Cream, true, TextAnchor.MiddleLeft);
            COUI.Place(rewardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(56, 4), new Vector2(200, 90));
            var rto = rewardText.gameObject.AddComponent<Shadow>();
            rto.effectColor = new Color(0, 0, 0, 0.55f); rto.effectDistance = new Vector2(0, -3);
        }

        // seker + sayi birlikte kutunun ortasinda durur (sayi kac haneli olursa olsun)
        protected void OrtalaOdul(int total)
        {
            if (rewardText == null || rewardIcon == null) return;
            var rt = rewardText.rectTransform; string eski = rewardText.text;
            rewardText.text = "+" + total; float w = Mathf.Min(rewardText.preferredWidth, rt.sizeDelta.x), ik = rewardIcon.sizeDelta.x, sol = -(ik + w) * 0.5f; rewardText.text = eski;
            rewardIcon.anchoredPosition = new Vector2(sol + ik * 0.5f, rewardIcon.anchoredPosition.y);
            rt.anchoredPosition = new Vector2(sol + ik + rt.sizeDelta.x * 0.5f, rt.anchoredPosition.y);
        }

        protected IEnumerator CountUp(int total)
        {
            OrtalaOdul(total);
            yield return COTime.Wait(0.35f);
            int last = 0;
            yield return COAnim.Run(0.6f, t =>
            {
                int v = Mathf.RoundToInt(total * COAnim.OutCubic(t));
                if (v != last && v % 3 == 0) COAudio.Coin();
                last = v;
                rewardText.text = "+" + v;
            });
            StartCoroutine(COAnim.Punch(rewardText.transform.parent, 0.12f, 0.3f));
        }

        // seker ikonlari sayaca ucar
        protected IEnumerator FlyCoins(Action done)
        {
            var target = COApp.I.Hud.CoinTarget;
            int n = 8;
            for (int i = 0; i < n; i++)
            {
                var c = COUI.Icon(COApp.I.ModalRoot, "sugar", new Vector2(80, 80), Color.white);
                c.transform.position = rewardIcon.position;
                COApp.I.StartCoroutine(Fly(c.rectTransform, target, i == n - 1));
                yield return COTime.Wait(0.04f);
            }
            COApp.I.Hud.AnimateCoinsTo(COSave.coins, 0.4f);
            yield return COTime.Wait(0.25f);
            done?.Invoke();
        }

        static IEnumerator Fly(RectTransform c, RectTransform target, bool last)
        {
            Vector3 a = c.position;
            Vector3 mid = Vector3.Lerp(a, target.position, 0.5f) + new Vector3(UnityEngine.Random.Range(-220f, 220f), UnityEngine.Random.Range(60f, 220f), 0) * (Screen.height / 1920f);
            yield return COAnim.Run(0.55f, t =>
            {
                float e = COAnim.InCubic(t) * 0.6f + t * 0.4f;
                Vector3 p1 = Vector3.Lerp(a, mid, e);
                Vector3 p2 = Vector3.Lerp(mid, target.position, e);
                c.position = Vector3.Lerp(p1, p2, e);
                c.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.6f, t);
            });
            Destroy(c.gameObject);
            COApp.I.Hud.PunchCoins();
        }
    }

    // 50 / 100 / 150. bolum kutlamasi: hediye seker + konfeti; 150'de Usta modu duyurusu
    public class COMilestone : COWin
    {
        public static void Show(int n, Action onDone)
        {
            var m = Spawn<COMilestone>("KilometreTasi");
            m.Build(n, onDone);
        }

        void Build(int n, Action onDone)
        {
            int reward = COApp.MileReward(n);
            COSave.coins += reward;
            COSave.milestones |= COApp.MileBit(n);
            COSave.Save();
            BuildBase(new Vector2(860, n >= 150 ? 980 : 900), false);
            Badge(COColors.TeaDark, COArt.Icon("trophy"), 130, COColors.Gold);
            var title = Title(COLoc2.T("mile.t" + n), -178, 60);
            COUI.Ribbon(cardBg.transform, title);
            Body(COLoc2.T("mile.b" + n), -290, n >= 150 ? 180 : 110, 32).alignment = TextAnchor.UpperCenter;
            float y0 = n >= 150 ? -484 : -414;
            var row = COUI.Img(cardBg.transform, "OdulSatiri", COArt.Pill, COColors.CreamDark);
            COUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y0 - 60), new Vector2(360, 120));
            var sg = COUI.Icon(row.transform, "sugar", new Vector2(96, 96), Color.white);
            COUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-82, 2), new Vector2(96, 96));
            rewardIcon = sg.rectTransform;
            rewardText = COUI.Txt(row.transform, "+0", 60, COColors.Ink, true, TextAnchor.MiddleLeft);
            COUI.Place(rewardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(64, 2), new Vector2(190, 90));
            StartCoroutine(CountUp(reward));
            COAudio.Win();
            COHaptics.Play(COHaptics.Kind.Success);
            var b = COApp.I.Board;
            COFx.I.Confetti(CODunya.I.Duzlem(new Vector2(Screen.width * .5f, Screen.height * .05f)), b.ViewW, 140);
            Button btn = null;
            btn = MainButton(COLoc.T("mile.take"), COColors.Green, COColors.Cream, 90, 560, () =>
            {
                btn.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onDone)));
            });
        }
    }

    // Gunun cayi: seri gostergesi (7 bardak). Dolu olanlar cay kirmizisi, 7. gun altin.
    public static class COStreakRow
    {
        public const int Slots = 7;

        // returns: son dolan yuva (yoksa null)
        public static RectTransform Build(Transform parent, float y, int streak)
        {
            var row = COUI.Rect(parent, "Seri");
            COUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(Slots * 100, 96));
            int filled = streak <= 0 ? 0 : ((streak - 1) % Slots) + 1;
            RectTransform last = null;
            for (int i = 0; i < Slots; i++)
            {
                bool on = i < filled;
                bool gold = i == Slots - 1;
                var c = COUI.Img(row, "Gun" + (i + 1), COArt.Circle, on ? (gold ? COColors.Gold : COColors.Tea) : COColors.CreamDark);
                COUI.Place(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - (Slots - 1) * 0.5f) * 100, 0), new Vector2(84, 84));
                var ic = COUI.Icon(c.transform, "tea", new Vector2(56, 56), on ? COColors.Cream : COColors.A(COColors.InkSoft, 0.35f));
                ic.rectTransform.anchoredPosition = new Vector2(0, 2);
                if (on && gold) COUI.Img(c.transform, "Halka", COArt.Ring, COColors.GoldDark).rectTransform.sizeDelta = new Vector2(84, 84);
                if (on) last = c.rectTransform;
            }
            return last;
        }

        // son kazanilan gunu vurgula: buyuyerek gelir, arkasinda altin isik
        public static IEnumerator Celebrate(RectTransform slot, float delay)
        {
            if (slot == null) yield break;
            slot.localScale = Vector3.zero;
            var glow = COUI.Img(slot.parent, "Isik", COArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            glow.rectTransform.anchoredPosition = slot.anchoredPosition;
            glow.rectTransform.sizeDelta = new Vector2(220, 220);
            glow.transform.SetSiblingIndex(slot.GetSiblingIndex());
            yield return COTime.Wait(delay);
            COAudio.Play("sfx_reveal", 0.7f, 0f, 1.2f);
            COHaptics.Play(COHaptics.Kind.Light);
            yield return COAnim.Run(0.45f, t =>
            {
                if (slot == null) return;
                slot.localScale = Vector3.one * COAnim.OutBack(t, 2.4f);
                if (glow) glow.color = new Color(1f, 0.8f, 0.4f, Mathf.Sin(t * Mathf.PI) * 0.9f);
            });
            if (glow) UnityEngine.Object.Destroy(glow.gameObject);
        }
    }

    // Ana sayfadan acilan "Gunun Cayi" karti: seri, odul, Demle (ya da yeni caya kalan sure)
    public class CODailyCard : COModal
    {
        Text countdown;

        public static void Show()
        {
            var m = Spawn<CODailyCard>("GununCayi");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(860, 960), true);
            // v1.2: Caycı Usta gunun cayini sunar
            var usta = COUsta.Portrait(cardBg.transform, COSave.DailyDoneToday ? COUsta.Mood.Smile : COUsta.Mood.Talk, 240);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            StartCoroutine(COAnim.Pop(usta, 0.5f, 0.3f));

            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            Title(COLoc.T("daily.title"), -170, 62);
            Body(COLoc.Date(DateTime.Now), -222, 50, 34).alignment = TextAnchor.MiddleCenter;
            var say = Body("\u201C" + COLoc.T(COSave.DailyDoneToday ? "usta.dailyDone" : "usta.daily") + "\u201D", -290, 110, 32);
            say.alignment = TextAnchor.UpperCenter;

            int streak = COSave.DailyStreakNow;
            COStreakRow.Build(cardBg.transform, -470, streak);
            string st = streak > 0 ? COLoc.F("daily.streak", streak) : COLoc.T("daily.streak0");
            if (COSave.dailyBest > 1) st += "   ·   " + COLoc.F("daily.best", COSave.dailyBest);
            var stt = Body(st, -540, 50, 32);
            stt.alignment = TextAnchor.MiddleCenter;
            stt.color = COColors.Ink;

            // odul: 25 + seri bonusu (yarin/bugun kazanilacak)
            bool done = COSave.DailyDoneToday;
            int bonus = COApp.DailyBonus(streak + 1);          // bir sonraki demlemenin bonusu
            var row = COUI.Img(cardBg.transform, "Odul", COArt.Pill, COColors.CreamDark);
            COUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -650), new Vector2(540, 104));
            var lbl = COUI.Txt(row.transform, COLoc.T("daily.reward"), 32, COColors.InkSoft, true);
            var sg = COUI.Icon(row.transform, "sugar", new Vector2(76, 76), Color.white);
            var val = COUI.Txt(row.transform, COApp.DailyBase + (bonus > 0 ? "  +" + bonus : ""), 46, COColors.Ink, true);
            // "Odul  [seker] 25 +5" tek grup halinde ortada
            COUI.CenterRow(sg, val, 10);
            lbl.horizontalOverflow = HorizontalWrapMode.Overflow;
            float lw = Mathf.Min(lbl.preferredWidth, 170);
            if (lbl.preferredWidth > 170) lbl.fontSize = Mathf.FloorToInt(lbl.fontSize * 170f / lbl.preferredWidth);
            float shift = (lw + 18) / 2f;
            sg.rectTransform.anchoredPosition += new Vector2(shift, 0);
            val.rectTransform.anchoredPosition += new Vector2(shift, 0);
            COUI.Place(lbl.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(sg.rectTransform.anchoredPosition.x - 38 - 18 - lw / 2f, 2), new Vector2(lw + 6, 60));

            if (!done)
            {
                MainButton(COLoc.T("daily.play"), COColors.Green, COColors.Cream, 90, 560, () => Close(() => COApp.I.PlayDaily()));
            }
            else
            {
                var b = MainButton("", COColors.CreamDark, COColors.InkSoft, 90, 600, () => COAudio.Error());
                var face = b.transform.Find("Yuz");
                var ck = COUI.Icon(face, "check", new Vector2(56, 56), COColors.GreenDark);
                COUI.Place(ck.rectTransform, new Vector2(0, 0.5f), new Vector2(70, 6), new Vector2(56, 56));
                countdown = COUI.Txt(face, "", 40, COColors.Ink, true);
                COUI.Stretch(countdown.rectTransform, 90, 12, 24, 0);
                UpdateCountdown();
            }
        }

        float tick;
        void Update()
        {
            if (countdown == null) return;
            tick -= COTime.Dt;
            if (tick <= 0f) { tick = 0.5f; UpdateCountdown(); }
        }

        void UpdateCountdown()
        {
            var left = DateTime.Now.Date.AddDays(1) - DateTime.Now;
            if (left.TotalSeconds < 0) left = TimeSpan.Zero;
            countdown.text = COLoc.F("daily.next", string.Format("{0:00}:{1:00}:{2:00}", (int)left.TotalHours, left.Minutes, left.Seconds));
        }
    }

    // Gunun cayi kazanma penceresi
    public class CODailyWin : COWin
    {
        public static void Show(int baseReward, int bonus, int streak, Action onNext)
        {
            var m = Spawn<CODailyWin>("GununCayiKazandin"); m.Geri = onNext;
            m.Build(baseReward, bonus, streak, onNext);
        }

        void Build(int baseReward, int bonus, int streak, Action onNext)
        {
            BuildBase(new Vector2(860, 940), false);
            var usta = COUsta.Portrait(cardBg.transform, COUsta.Mood.Proud, 240);
            COUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            StartCoroutine(COAnim.Pop(usta, 0.5f, 0.3f));
            var title = Title(COLoc.T("daily.win"), -170, 58);
            title.color = COColors.TeaDark;
            Body(COLoc.Date(DateTime.Now), -222, 50, 34).alignment = TextAnchor.MiddleCenter;

            RewardRow(-310, -420);
            if (bonus > 0)
            {
                var b = Body(COLoc.F("daily.bonus", bonus), -500, 46, 32);
                b.alignment = TextAnchor.MiddleCenter;
                b.color = COColors.GreenDark;
            }
            var last = COStreakRow.Build(cardBg.transform, -620, streak);
            var stt = Body(COLoc.F("daily.streak", streak), -690, 50, 34);
            stt.alignment = TextAnchor.MiddleCenter;
            stt.color = COColors.Ink;
            StartCoroutine(COStreakRow.Celebrate(last, 1.1f));

            Button next = null;
            next = MainButton(COLoc.T("win.continue"), COColors.Green, COColors.Cream, 90, 450, () =>
            {
                next.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onNext)));
            });
            ((RectTransform)next.transform).anchoredPosition = new Vector2(-105, 90);

            // v1.2: Gunun Cayi sonucunu paylas (ekran goruntusu + kisa metin)
            var bd = COApp.I.Board;
            int stars = bd.Def.par > 0 ? COLevels.StarsFor(bd.Def.par, bd.Moves, bd.Assisted) : 0;
            string text = COShare.DailyText(stars, bd.Moves, streak);
            var share = COUI.Btn(cardBg.transform, "Paylas", new Vector2(240, 128), COColors.CreamDark, null);
            COUI.Place((RectTransform)share.transform, new Vector2(0.5f, 0), new Vector2(270, 90), new Vector2(240, 128));
            var sf = share.transform.Find("Yuz");
            var sic = COUI.Icon(sf, "share", new Vector2(54, 54), COColors.TeaDark);
            COUI.Place(sic.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 8), new Vector2(50, 50));
            var stx = COUI.Txt(sf, COLoc.T("share.btn"), 34, COColors.TeaDark, true, TextAnchor.MiddleLeft);
            COUI.Place(stx.rectTransform, new Vector2(0, 0.5f), new Vector2(86, 8), new Vector2(140, 56), new Vector2(0, 0.5f));
            stx.resizeTextForBestFit = true; stx.resizeTextMinSize = 20; stx.resizeTextMaxSize = 34; stx.verticalOverflow = VerticalWrapMode.Truncate;
            share.onClick.AddListener(() => COApp.I.StartCoroutine(COShare.ShareScreen(text)));
            StartCoroutine(CountUp(baseReward + bonus));
            AdDouble(-420, baseReward + bonus);
        }
    }

    // Ayarlar
    public class COSettings : COModal
    {
        bool fromGame;

        public static void Show(bool fromGame)
        {
            var m = Spawn<COSettings>("Ayarlar");
            m.fromGame = fromGame;
            m.Build();
        }

        RectTransform rows;     // kaydirilabilir satir listesi

        void Build()
        {
            float h = fromGame ? 1620 : 1470;
            // uzun ekranli telefonlarda tum satirlar kaydirmadan sigsin
            float refH = Screen.width > 0 && (float)Screen.width / Screen.height <= 0.6f ? 1080f * Screen.height / Screen.width : 1920f;
            h += Mathf.Clamp(refH - 300 - h, 0, 260);
            BuildBase(new Vector2(880, h), true);
            Title(COLoc.T("set.title"), -80, 60);
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));

            // alt sabit alan: (oyundaysa) ana sayfa, sifirla, surum
            float bottom = fromGame ? 330 : 180;
            var view = COUI.Img(cardBg.transform, "Gorunum", COArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(0, bottom); vrt.offsetMax = new Vector2(0, -150);
            view.gameObject.AddComponent<RectMask2D>();
            rows = COUI.Rect(vrt, "Satirlar");
            rows.anchorMin = new Vector2(0, 1); rows.anchorMax = new Vector2(1, 1);
            rows.pivot = new Vector2(0.5f, 1);
            rows.anchoredPosition = Vector2.zero;
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = rows; sr.viewport = vrt; sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Elastic; sr.scrollSensitivity = 30;

            const float step = 120;
            float y = -60;
            Toggle(COLoc.T("set.sfx"), "sound_on", y, () => COSave.sfx, v => { COSave.sfx = v; });
            y -= step;
            Toggle(COLoc.T("set.music"), "music", y, () => COSave.music, v => { COSave.music = v; COAudio.ApplyAmbience(); });
            y -= step;
            Toggle(COLoc.T("set.haptics"), "vibrate", y, () => COSave.haptics, v => { COSave.haptics = v; if (v) COHaptics.Play(COHaptics.Kind.Medium); });
            y -= step;
            Toggle(COLoc.T("set.cb"), "eye", y, () => COSave.colorblind, v => { COSave.colorblind = v; COApp.I.Board.RefreshAll(); });
            y -= step;
            Toggle(COLoc.T("set.motion"), "motion", y, () => COSave.reduceMotion, v => { COSave.reduceMotion = v; });
            y -= step;
            Toggle(COLoc.T("set.big"), "book", y, () => COSave.big, v => { COSave.big = v; COSave.Save(); COBuyuk.Yenile(); COApp.I.OnLanguageChanged(); Close(() => Show(fromGame)); });
            y -= step;
            Toggle(COLoc.T("set.remind"), "daily", y, () => COSave.remind, v => { COSave.remind = v; COPush.OnSettingChanged(v); });
            y -= step;
            Row(COLoc.T("set.lang"), "globe", y, COLoc.T("set.langName"), () => Close(() => CODilPanel.Show(fromGame)));
            y -= step;
            Row(COLoc.T("set.stats"), "stats", y, "›", () => Close(() => COStatsPanel.Show()));
            y -= step;
            if (COGameCenter.Supported)
            {
                Row(COLoc.T("set.gc"), "trophy", y, "›", () => COGameCenter.Show(0));
                y -= step;
            }
            Row(COLoc.T("set.howto"), "question", y, "›", () => Close(() => COHowTo.Show()));
            y -= step;
            // v1.3: reklamlar ve satin alma
            // v2.0: satin almalar (reklamsiz, geri yukleme, paketler) Carsi'da toplandi
            Row(COLoc2.T("shop.title"), "shop", y, "›", () => Close(() => COShop.Show()));
            y -= step;
            if (COAds.PrivacyOptionsRequired)
            {
                Row(COLoc.T("set.adPrivacy"), "eye", y, "›", () => COAds.ShowPrivacyOptions());
                y -= step;
            }
            Row(COLoc.T("set.privacy"), "lock", y, "›", () => Application.OpenURL(COApp.PrivacyUrl));
            y -= 70;
            rows.sizeDelta = new Vector2(0, -y);

            float by = -(h - bottom) - 20;
            if (fromGame)
            {
                var home = COUI.Btn(cardBg.transform, "AnaSayfa", new Vector2(560, 120), COColors.Tea, () => Close(() => COApp.I.ShowHome()));
                COUI.Place((RectTransform)home.transform, new Vector2(0.5f, 1), new Vector2(0, by - 60), new Vector2(560, 120));
                COUI.Label(home, COLoc.T("set.home"), 42, COColors.Cream);
                by -= 150;
            }

            var reset = COUI.Btn(cardBg.transform, "Sifirla", new Vector2(520, 76), new Color(0, 0, 0, 0), ConfirmReset, null, false);
            COUI.Place((RectTransform)reset.transform, new Vector2(0.5f, 1), new Vector2(0, by - 40), new Vector2(520, 76));
            COUI.Label(reset, COLoc.T("set.reset"), 30, COColors.TeaDark, false);

            var ver = COUI.Txt(cardBg.transform, COLoc.F("set.version", Application.version), 26, COColors.InkSoft);
            COUI.Place(ver.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 64), new Vector2(700, 40));
        }

        RectTransform RowBase(string label, string icon, float y, float labelW = 330)
        {
            var row = COUI.Img(rows, "Satir", COArt.Round, COColors.A(COColors.CreamDark, 0.6f));
            COUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(760, 110));
            var ic = COUI.Icon(row.transform, icon, new Vector2(58, 58), COColors.InkSoft);
            COUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(58, 58));
            var t = COUI.Txt(row.transform, label, 36, COColors.Ink, true, TextAnchor.MiddleLeft);
            COUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(110, 2), new Vector2(labelW, 70), new Vector2(0, 0.5f));
            // uzun etiket (DE/AZ): tek satirda kalsin, gerekirse yazi kuculsun
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            float pw = t.preferredWidth;
            if (pw > labelW) t.fontSize = Mathf.Max(20, Mathf.FloorToInt(t.fontSize * labelW / pw));   // buyuk yazi acikken de ayni kutu
            return row.rectTransform;
        }

        void Toggle(string label, string icon, float y, Func<bool> get, Action<bool> set)
        {
            var row = RowBase(label, icon, y);
            Image track = null, knob = null;
            Text state = null;
            Button b = null;
            b = COUI.Btn(row, "Anahtar", new Vector2(150, 76), COColors.Green, () =>
            {
                bool v = !get();
                set(v);
                COSave.Save();
                Apply(v, track, knob, state, true);
            }, null, false);
            COUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-100, 0), new Vector2(150, 76));
            track = b.transform.Find("Yuz").GetComponent<Image>();
            knob = COUI.Img(track.transform, "Topuz", COArt.Circle, Color.white);
            knob.rectTransform.sizeDelta = new Vector2(62, 62);
            state = COUI.Txt(row, "", 26, COColors.InkSoft, true, TextAnchor.MiddleRight);
            COUI.Place(state.rectTransform, new Vector2(1, 0.5f), new Vector2(-190, 0), new Vector2(120, 50), new Vector2(1, 0.5f));
            Apply(get(), track, knob, state, false);
        }

        void Apply(bool v, Image track, Image knob, Text state, bool animate)
        {
            track.color = v ? COColors.Green : new Color(0.72f, 0.66f, 0.58f);
            state.text = COLoc.T(v ? "set.on" : "set.off");
            float to = v ? 37 : -37;
            if (!animate) { knob.rectTransform.anchoredPosition = new Vector2(to, 0); return; }
            float from = knob.rectTransform.anchoredPosition.x;
            StartCoroutine(COAnim.Run(0.18f, t => knob.rectTransform.anchoredPosition = new Vector2(Mathf.LerpUnclamped(from, to, COAnim.OutBack(t)), 0)));
        }

        void Row(string label, string icon, float y, string value, Action onClick)
        {
            var row = RowBase(label, icon, y, 270);
            var b = COUI.Btn(row, "Deger", new Vector2(230, 76), COColors.Cream, onClick, null, false);
            COUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-140, 0), new Vector2(230, 76));
            COUI.Label(b, value, value.Length <= 2 ? 52 : value.Length > 10 ? 26 : 32, COColors.Ink);
        }

        void ConfirmReset()
        {
            Close(() => COAsk.Show(COLoc.T("set.reset"), COLoc.T("set.resetQ"), COLoc.T("set.resetYes"), () => COApp.I.ResetProgress()));
        }
    }

    // Evet/hayir sorusu
    public class COAsk : COModal
    {
        public static void Show(string title, string body, string yes, Action onYes, bool info = false)
        {
            var m = Spawn<COAsk>("Soru");
            m.BuildBase(new Vector2(820, info ? 560 : 620), true);
            m.Title(title, -90);
            m.Body(body, -150, 200, 34).alignment = TextAnchor.UpperCenter;
            m.MainButton(yes, COColors.Tea, COColors.Cream, info ? 120 : 190, 560, () => m.Close(onYes));
            if (info) return;                                    // v2.0: bilgi karti (vazgec yok)
            var cancel = COUI.Btn(m.cardBg.transform, "Vazgec", new Vector2(360, 80), new Color(0, 0, 0, 0), () => m.Close(), null, false);
            COUI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(360, 80));
            COUI.Label(cancel, COLoc.T("buy.cancel"), 36, COColors.InkSoft, false);
        }
    }

    // Yeni mekanik tanitimi: 0 bugu, 1 demleme, 2 seker kupu, 3 kapakli bardak, 4 temel dokme
    public class COIntroCard : COModal
    {
        public const int Hidden = 0, Mix = 1, Sugar = 2, Lid = 3, Basic = 4, Timer = 5, Karma = 6;
        public static readonly string[] Keys = { "intro.hidden", "intro.mix", "intro.sugar", "intro.lid", "intro.basic", "intro.timer", "intro.karma" };

        public static void Show(bool mix, Action done) => Show(mix ? Mix : Hidden, done);

        public static void Show(int kind, Action done)
        {
            var m = Spawn<COIntroCard>("Tanitim"); m.Geri = done;
            m.BuildBase(new Vector2(860, 860), false);
            m.Title(COLoc.T(Keys[kind] + ".t"), -90, 62);
            var usta = COUsta.Portrait(m.cardBg.transform, COUsta.Mood.Talk, 130);
            COUI.Place(usta, new Vector2(0, 1), new Vector2(36, 6), new Vector2(130, 130));   // kartin sol ust kosesinden tasar
            var stage = COUI.Rect(m.cardBg.transform, "Gorsel");
            COUI.Place(stage, new Vector2(0.5f, 1), new Vector2(0, -280), new Vector2(700, 220));
            BuildStage(stage, kind);
            m.Body(COLoc.T(Keys[kind] + ".b"), -420, 220, 34).alignment = TextAnchor.UpperCenter;
            m.MainButton(COLoc.T("intro.ok"), COColors.Green, COColors.Cream, 80, 520, () => m.Close(done));
        }

        // mekanigin kucuk gorsel anlatimi (tanitim karti ve "Nasil oynanir" sayfalari):
        // kodla cizilmis daireler yerine tabakli minik ince belli bardaklar
        public static void BuildStage(RectTransform stage, int kind)
        {
            if (kind == Mix)
            {
                Chip(stage, -240, Liquid.Demli, false);
                Sign(stage, -120, "+");
                Chip(stage, 0, Liquid.Su, false);
                Sign(stage, 120, "=");
                Done(Chip(stage, 240, Liquid.Tavsan, false)).gameObject.AddComponent<COBob>();
            }
            else if (kind == Sugar)
            {
                Chip(stage, -240, Liquid.Tavsan, false, 0.45f);
                Sign(stage, -120, "+");
                var cube = COUI.Icon(stage, "sugar", new Vector2(150, 150), Color.white);
                cube.rectTransform.anchoredPosition = new Vector2(0, 0);
                cube.gameObject.AddComponent<COBob>();
                Sign(stage, 120, "=");
                Done(Chip(stage, 240, Liquid.Tavsan, false)).gameObject.AddComponent<COBob>();
            }
            else if (kind == Lid || kind == Timer)
            {
                int liq = kind == Lid ? Liquid.Elma : Liquid.Adacayi;
                Kapakli(stage, -170, liq, kind == Timer);
                Arrow(stage);
                Done(Chip(stage, 170, liq, false));
            }
            else if (kind == Karma)
            {
                // kapakli bardak + kesme seker + demlenen bardak
                Kapakli(stage, -230, Liquid.Elma, false);
                Sign(stage, -115, "+");
                var cube = COUI.Icon(stage, "sugar", new Vector2(140, 140), Color.white);
                cube.rectTransform.anchoredPosition = Vector2.zero;
                cube.gameObject.AddComponent<COBob>();
                Sign(stage, 115, "+");
                Kapakli(stage, 230, Liquid.Adacayi, true);
            }
            else if (kind == Basic)
            {
                Chip(stage, -170, Liquid.Tavsan, false, 0.4f).gameObject.AddComponent<COBob>();
                Arrow(stage);
                Done(Chip(stage, 170, Liquid.Tavsan, false));
            }
            else
            {
                Chip(stage, -170, Liquid.Elma, true).gameObject.AddComponent<COBob>();
                Arrow(stage);
                Chip(stage, 170, Liquid.Elma, false);
            }
        }

        // kapakli (renkli boncuk) ya da demlenen (sayili boncuk) bardak
        static void Kapakli(RectTransform stage, float x, int liq, bool sayac)
        {
            var g = Chip(stage, x, liq, false, 0.5f);
            var lid = COUI.Img(g, "Kapak", COArt.Get("lid"), Color.white);
            lid.preserveAspect = true;
            COUI.Place(lid.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 176), new Vector2(120, 72), new Vector2(0.5f, 0));
            var knob = COUI.Img(lid.transform, "Boncuk", COArt.Get("lid_knob"), sayac ? new Color(1f, 0.86f, 0.45f) : Liquid.ColorOf(liq));
            COUI.Place(knob.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 54), new Vector2(sayac ? 58 : 40, sayac ? 58 : 40));
            if (sayac)
            {
                var num = COUI.Txt(knob.transform, "3", 36, new Color(0.25f, 0.12f, 0.04f), true);
                COUI.Stretch(num.rectTransform, 0, 2, 0, 0);
            }
            g.gameObject.AddComponent<COBob>();
        }

        static void Arrow(RectTransform stage)
        {
            var arrow = COUI.Icon(stage, "play", new Vector2(72, 72), COColors.InkSoft);
            arrow.rectTransform.anchoredPosition = new Vector2(0, 10);
        }

        // tamamlanmis bardak: sag ustte yesil onay rozeti
        static RectTransform Done(RectTransform glass)
        {
            var b = COUI.Img(glass, "Onay", COArt.Circle, COColors.Green);
            COUI.Place(b.rectTransform, new Vector2(1, 0), new Vector2(6, 180), new Vector2(56, 56));
            COUI.Stretch(COUI.Img(b.transform, "H", COArt.Ring, COColors.Cream).rectTransform);
            var ck = COUI.Icon(b.transform, "check", new Vector2(38, 38), COColors.Cream);
            ck.rectTransform.anchoredPosition = Vector2.zero;
            return glass;
        }

        // tabak + bardak + renkli sivi (dolu orani 'fill'); bugulu ise gri sis ve "?"
        static RectTransform Chip(RectTransform parent, float x, int liquid, bool steamy, float fill = 0.82f)
        {
            var root = COUI.Rect(parent, "Bardak");
            COUI.Place(root, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(110, 220));
            var saucer = COUI.Img(root, "Tabak", COArt.Get("saucer"), Color.white);
            saucer.preserveAspect = true;
            COUI.Place(saucer.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 0), new Vector2(160, 48), new Vector2(0.5f, 0));
            const float GW = 90, GH = 180;
            var liq = COUI.Img(root, "Sivi", COArt.Get("glass_mask"), steamy ? new Color(0.62f, 0.66f, 0.72f) : Liquid.ColorOf(liquid));
            liq.type = Image.Type.Filled;
            liq.fillMethod = Image.FillMethod.Vertical;
            liq.fillOrigin = (int)Image.OriginVertical.Bottom;
            liq.fillAmount = fill;
            COUI.Place(liq.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(GW, GH), new Vector2(0.5f, 0));
            var glass = COUI.Img(root, "Cam", COArt.Get("glass"), Color.white);
            COUI.Place(glass.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(GW, GH), new Vector2(0.5f, 0));
            if (steamy)
            {
                var q = COUI.Icon(root, "question", new Vector2(64, 64), new Color(1, 1, 1, 0.95f));
                COUI.Place(q.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(64, 64), new Vector2(0.5f, 0));
            }
            return root;
        }

        static void Sign(RectTransform parent, float x, string s)
        {
            var t = COUI.Txt(parent, s, 80, COColors.InkSoft, true);
            COUI.Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 4), new Vector2(90, 120));
        }
    }

    // Ayarlar -> "Nasil oynanir": tum mekanikler sayfa sayfa (onceki / sonraki, sayfa noktalari)
    public class COHowTo : COModal
    {
        static readonly int[] Pages = { COIntroCard.Basic, COIntroCard.Hidden, COIntroCard.Mix, COIntroCard.Sugar, COIntroCard.Lid, COIntroCard.Timer, COIntroCard.Karma };
        int page;
        Text title, body;
        RectTransform stage;
        Image[] dots;
        CanvasGroup content;

        public static void Show()
        {
            var m = Spawn<COHowTo>("NasilOynanir");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(880, 980), true);
            var close = COUI.RoundButton(cardBg.transform, "Kapat", "close", 92, COColors.CreamDark, COColors.Ink, () => Close());
            COUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var head = Body(COLoc.T("howto.title"), -56, 44, 30);
            head.alignment = TextAnchor.MiddleCenter;
            var holder = COUI.Rect(cardBg.transform, "Icerik");
            COUI.Stretch(holder);
            content = COUI.Group(holder.gameObject);
            title = COUI.Txt(holder, "", 58, COColors.Ink, true);
            COUI.Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -140), new Vector2(760, 80));
            stage = COUI.Rect(holder, "Gorsel");
            COUI.Place(stage, new Vector2(0.5f, 1), new Vector2(0, -320), new Vector2(700, 220));
            body = COUI.Txt(holder, "", 34, COColors.InkSoft);
            COUI.Place(body.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -450), new Vector2(760, 220), new Vector2(0.5f, 1));
            body.alignment = TextAnchor.UpperCenter;

            var prev = COUI.RoundButton(cardBg.transform, "Onceki", "play", 104, COColors.Cream, COColors.TeaDark, () => Go(-1));
            COUI.Place((RectTransform)prev.transform, new Vector2(0.5f, 0), new Vector2(-300, 110), new Vector2(104, 104));
            prev.transform.Find("Yuz/Ikon").localScale = new Vector3(-1, 1, 1);
            var next = COUI.RoundButton(cardBg.transform, "Sonraki", "play", 104, COColors.Green, COColors.Cream, () => Go(1));
            COUI.Place((RectTransform)next.transform, new Vector2(0.5f, 0), new Vector2(300, 110), new Vector2(104, 104));
            dots = new Image[Pages.Length];
            for (int i = 0; i < Pages.Length; i++)
            {
                dots[i] = COUI.Img(cardBg.transform, "Nokta", COArt.Circle, COColors.CreamDark);
                COUI.Place(dots[i].rectTransform, new Vector2(0.5f, 0), new Vector2((i - (Pages.Length - 1) * 0.5f) * 44, 110), new Vector2(24, 24));
            }
            Fill();
        }

        void Go(int d)
        {
            page = (page + d + Pages.Length) % Pages.Length;
            StopAllCoroutines();
            StartCoroutine(Swap(d));
        }

        IEnumerator Swap(int d)
        {
            yield return COAnim.Run(0.12f, t => { content.alpha = 1f - t; ((RectTransform)content.transform).anchoredPosition = new Vector2(-60f * d * t, 0); });
            Fill();
            yield return COAnim.Run(0.18f, t => { content.alpha = t; ((RectTransform)content.transform).anchoredPosition = new Vector2(60f * d * (1f - COAnim.OutCubic(t)), 0); });
        }

        void Fill()
        {
            int kind = Pages[page];
            title.text = COLoc.T(COIntroCard.Keys[kind] + ".t");
            body.text = COLoc.T(COIntroCard.Keys[kind] + ".b");
            foreach (Transform c in stage) Destroy(c.gameObject);
            COIntroCard.BuildStage(stage, kind);
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].color = i == page ? COColors.Tea : COColors.CreamDark;
                dots[i].rectTransform.sizeDelta = i == page ? new Vector2(30, 30) : new Vector2(22, 22);
            }
        }
    }

    // hafif yukari asagi sallanma
    public class COBob : MonoBehaviour
    {
        public float Amp = 10f, Speed = 2.2f;
        RectTransform rt;
        Vector2 basePos;
        void Start() { rt = (RectTransform)transform; basePos = rt.anchoredPosition; }
        void Update() { if (rt) rt.anchoredPosition = basePos + new Vector2(0, Mathf.Sin(COTime.T * Speed) * Amp); }
    }
}
