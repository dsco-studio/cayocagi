using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v2.0 test: yazi tasmasi turu. Yalnizca WebGL adresinde "tasma=1" varsa (ya da editorde) calisir.
    // 4 dilde her ekrani acar, her Text'in sigdigi satir sayisini olcer, tasanlari konsola yazar:
    //   TASMA|dil|ekran|yol|satir/kapasite|punto|kutu|metin
    // Sonunda "TASMA_BITTI|adet" yazar. Oyuncu bu modu hic gormez.
    public static class CODebugTour
    {
        // ekran turu (CI, Linux oyuncusu): -ekranTuru <klasor>  -> her dil/ekran icin PNG
        public static string ShotDir
        {
            get
            {
                var a = Environment.GetCommandLineArgs();
                for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-ekranTuru") return a[i + 1];
                return null;
            }
        }

        public static bool Wanted
        {
            get
            {
#if UNITY_EDITOR
                return false;
#else
                if (ShotDir != null) return true;
                string u = Application.absoluteURL ?? "";
                return u.Contains("tasma=1");
#endif
            }
        }

        // WebGL ekran turu: ?ekran=1 -> her ekranda konsola EKRAN_CEK yazar, disaridaki Chrome goruntuyu alir
        static bool WebShots => (Application.absoluteURL ?? "").Contains("ekran=1");

        static int count;
        static readonly HashSet<string> seen = new HashSet<string>();

        public static IEnumerator Heartbeat()
        {
            while (true)
            {
                Debug.Log("EKRAN_TURU: kalp " + Time.frameCount + " kare, " + Mathf.RoundToInt(Time.realtimeSinceStartup) + " sn");
                yield return new WaitForSecondsRealtime(5f);
            }
        }

        public static IEnumerator Run()
        {
            yield return new WaitForSecondsRealtime(3f);
            var app = COApp.I;
            string oldLang = COSave.lang;
            var steps = new List<KeyValuePair<string, Action>>
            {
                Step("ana_sayfa", () => { }),
                Step("ana_kilit", () => { int l = COSave.level; COSave.level = 3; app.RefreshHome(); COSave.level = l; }), Step("ana_hazir", () => { app.RefreshHome(); }),
                Step("yolculuk", () => COJourneyMap.Show()),
                Step("durak_karti", () => COStopCard.Show(2, null)),
                Step("bolum_haritasi", () => COLevelMap.Show(1, 40, "Rize")),
                Step("carsi", () => COShop.Show()),
                Step("hediye", () => COGift.Show()),
                Step("ayarlar", () => COSettings.Show(false)),
                Step("diller", () => CODilPanel.Show(false)),
                Step("siparis", () => { COOrder.DebugFill(0, 99); COOrder.DebugFill(1, 5); COOrderPanel.Show(); }),
                Step("ana_siparis", () => app.RefreshHome()),
                Step("istatistik", () => COStatsPanel.Show()),
                Step("rozetler", () => app.OpenAchievements()),
                Step("rozet_bandi", () => { var u = COAchievements.All[0]; foreach (var x in COAchievements.All) if (x.Title.Length > u.Title.Length) u = x; COAchBanner.Enqueue(u); }),   // en uzun adli rozet: yazi tasmasin
                Step("koleksiyon", () => app.OpenCollection()),
                Step("cay_kitabi", () => COBookPanel.Show()),
                Step("cay_karti", () => COBookCard.Show(0)),
                Step("nasil_oynanir", () => COHowTo.Show()),
                Step("tanitim0", () => COIntroCard.Show(0, null)),
                Step("tanitim1", () => COIntroCard.Show(1, null)),
                Step("tanitim2", () => COIntroCard.Show(2, null)),
                Step("tanitim3", () => COIntroCard.Show(3, null)),
                Step("tanitim4", () => COIntroCard.Show(4, null)),
                Step("tanitim5", () => COIntroCard.Show(5, null)),
                Step("tanitim6", () => COIntroCard.Show(6, null)),
                Step("gunun_cayi", () => CODailyCard.Show()),
                Step("gunun_cayi_kazan", () => CODailyWin.Show(40, 10, 3, null)),
                Step("kazandin", () => COWin.Show(12, true, 40, 8, 5, 3, null)),
                Step("kutlama", () => COMilestone.Show(500, null)),
                Step("oyun", () => app.PlayLevel(5)),
                Step("oyun_zor", () => app.PlayLevel(6)),
                Step("oyun_cokzor", () => app.PlayLevel(24)),
                Step("oyun_bugu", () => app.PlayLevel(16)),
                Step("oyun_seker", () => app.PlayLevel(61)),
                Step("oyun_kapak", () => app.PlayLevel(101)),
                Step("oyun_demleme", () => app.PlayLevel(126)),
                Step("oyun_buyuk", () => app.PlayLevel(480)),
                Step("oyun_karma1", () => { Clean(); app.PlayLevel(154); }), Step("oyun_karma2", () => { Clean(); app.PlayLevel(400); }), Step("harita_karma", () => { Vitrin(); COLevelMap.Show(281, 340, COJourney.Name(5)); }),
                Step("buyuk_ayarlar", () => { COSave.big = true; COBuyuk.Yenile(); app.OnLanguageChanged(); app.ShowHome(); COSettings.Show(false); }), Step("buyuk_carsi", () => COShop.Show()), Step("buyuk_hediye", () => COGift.Show()), Step("buyuk_siparis", () => COOrderPanel.Show()), Step("buyuk_nasil", () => COHowTo.Show()), Step("buyuk_gunun", () => CODailyCard.Show()), Step("buyuk_kazandin", () => COWin.Show(12, true, 40, 8, 5, 3, null)), Step("buyuk_ana", () => { Clean(); app.ShowHome(); }), Step("buyuk_oyun", () => { Clean(); app.PlayLevel(5); }), Step("buyuk_son", () => { COSave.big = false; COBuyuk.Yenile(); app.OnLanguageChanged(); app.ShowHome(); }),
                Step("hamle_bitti", () => COOutOfMoves.Show()),
                Step("sira_kart", () => { COSave.siraGor = false; COSiraKart.Show(1, null, null); }), Step("sira_davet", () => COSiraKart.Show(2, null, null)), Step("sira_oyun", () => { Clean(); app.PlaySira(1); }), Step("sira_oyun9", () => { Clean(); app.PlaySira(45); }), Step("sira_kazan", () => COSiraWin.Show(3, 100, 3, true, k => { }, () => { }, () => { })), Step("sira_ana", () => { app.ShowHome(); }), Step("sira_panel", () => COSiraPanel.Show()),
                Step("onay", () => COConfirm.Show(COLoc2.T("shop.title"), COLoc2.T("strainer.body"), "strainer", 200, () => { }, () => { })),
                Step("ogretici", () => { COSave.tutorialDone &= ~1; app.PlayLevel(1); }),
                Step("ogretici2", () => { var t = UnityEngine.Object.FindAnyObjectByType<COTutorial>(); if (t != null) t.ShowBubbleKey("tut.2"); }),
                // magaza gorselleri icin temiz oyun ekranlari (tanitim kartsiz, baslangic guclendiricisiz)
                Step("magaza_oyun1", () => { Clean(); app.PlayLevel(480); }),
                Step("magaza_oyun2", () => { Clean(); app.PlayLevel(126); }),
                Step("magaza_oyun3", () => { Clean(); app.PlayLevel(61); Debug.Log("VSAHNE|seker"); }),
                Step("magaza_ana", () => { Vitrin(); app.ShowHome(); }),
                Step("magaza_yolculuk", () => { Vitrin(); COJourneyMap.Show(); }),
                Step("magaza_harita", () => { Vitrin(); COLevelMap.Show(161, 220, COJourney.Name(3)); }),
                Step("magaza_siparis", () => { Vitrin(); COOrder.DebugFill(0, 99); COOrder.DebugFill(1, 7); COOrder.DebugFill(2, 3); COOrderPanel.Show(); }),
                Step("magaza_koleksiyon", () => { Vitrin(); app.OpenCollection(); }),
                Step("kol_masa", () => { Vitrin(); Clean(); COSave.level = 460; COSave.setClaim = 1; COSave.owned = "g_gold,g_etched,g_frost,s_navy,d_sugarbowl,d_teapot,d_samovar,d_simit,d_vase,d_lamp,d_radio,t_walnut,t_yayla,t_bogaz"; COCollectionPanel.Show(COCollection.Kind.Table); }),
                Step("kol_sus", () => COCollectionPanel.Show(COCollection.Kind.Decor)), Step("kol_bardak", () => COCollectionPanel.Show()),
                Step("kol_oyun1", () => { COCollection.Select(COCollection.Find("t_bogaz")); COCollection.Select(COCollection.Find("d_radio")); app.PlayLevel(5); }), Step("kol_ana1", () => app.ShowHome()),
                Step("kol_oyun2", () => { COCollection.Select(COCollection.Find("t_yayla")); COCollection.Select(COCollection.Find("d_vase")); app.PlayLevel(26); }), Step("kol_ana2", () => { COCollection.Select(COCollection.Find("d_lamp")); app.ShowHome(); }), Step("kol_ana3", () => { COCollection.Select(COCollection.Find("d_simit")); app.ShowHome(); }),
                Step("magaza_hediye", () => { Vitrin(); COGift.Show(); }),
                Step("magaza_kazan", () => { Vitrin(); Clean(); app.PlayLevel(214); app.Board.DebugCozulmus(214, 14); COWin.Show(214, true, 40, 14, 7, 3, null); }),
            };
            int oldTut = COSave.tutorialDone, oldM3 = COSave.bMoves3, oldSG = COSave.bStartGlass;
            count = 0; seen.Clear(); int ortu = 0;
            // &adim=<desen> yalniz o ekranlar (magaza gorselleri), &diller=es,fr yalniz o diller
            string desen = UrlParam("adim"), dl = UrlParam("diller"); if (desen != null) steps.RemoveAll(s => !System.Text.RegularExpressions.Regex.IsMatch(s.Key, desen));
            var diller = dl != null ? dl.Split(',') : COLoc.Langs;
            COSave.level = Mathf.Max(COSave.level, 37);            // yolculuk + siparis levhasi gorunsun
            // ipucu sinamasi: cikmaza girip ipucu istemek (son cozulebilir ana donmeli)
            foreach (int bn in desen == null ? new[] { 24, 61, 126 } : new int[0])
            {
                Clean(); COSave.bHint = 5;
                foreach (Transform c in app.ModalRoot) UnityEngine.Object.Destroy(c.gameObject);
                app.PlayLevel(bn);
                yield return new WaitForSecondsRealtime(1.5f);
                yield return app.Board.DebugCikmazIpucu(() => app.Hud.DebugHint());
                if (WebShots) { Debug.Log("EKRAN_CEK|ipucu_" + bn); yield return new WaitForSecondsRealtime(2.5f); }
            }
            foreach (Transform c in app.ModalRoot) UnityEngine.Object.Destroy(c.gameObject);   // sinamadan kalan pencere ekranlara karismasin
            foreach (var lang in diller)
            {
                COSave.lang = lang;
                app.OnLanguageChanged();
                app.ShowHome();
                yield return new WaitForSecondsRealtime(1.2f);
                foreach (var st in steps)
                {
                    var before = Children(app.ModalRoot);
                    try { st.Value(); } catch (Exception e) { Debug.Log("TASMA_HATA|" + lang + "|" + st.Key + "|" + e.Message); }
                    yield return new WaitForSecondsRealtime(Bekleme(st.Key));
                    Audit(lang, st.Key);
                    ortu += CODenetim.Bak(lang, st.Key, app.ModalRoot, seen);
                    if (ShotDir != null) Debug.Log("EKRAN_TURU: " + lang + " " + st.Key);
                    if (WebShots) { Debug.Log("EKRAN_CEK|" + lang + "_" + st.Key); yield return new WaitForSecondsRealtime(2.5f); }
                    if (ShotDir != null)
                    {
                        System.IO.Directory.CreateDirectory(ShotDir);
                        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(ShotDir, lang + "_" + st.Key + ".png"));
                        yield return new WaitForEndOfFrame();
                        yield return new WaitForSecondsRealtime(0.4f);
                    }
                    foreach (Transform c in app.ModalRoot) if (!before.Contains(c)) UnityEngine.Object.Destroy(c.gameObject);
                    yield return new WaitForSecondsRealtime(0.25f);
                }
                app.ShowHome();
                yield return new WaitForSecondsRealtime(0.8f);
            }
            COSave.lang = oldLang;
            COSave.tutorialDone = oldTut; COSave.bMoves3 = oldM3; COSave.bStartGlass = oldSG;
            COSave.Save();
            app.OnLanguageChanged();
            Debug.Log("ORTU_BITTI|" + ortu);
            Debug.Log("TASMA_BITTI|" + count);
            if (ShotDir != null) { yield return new WaitForSecondsRealtime(1f); Application.Quit(); }
        }

        // ---------------- v2.0 tanitim videosu ----------------
        // ?video=1&vlang=tr : oyun 30 kare/sn sabit zamanla ilerler (Time.captureFramerate), disaridaki Chrome her kareyi alir.
        // Sahneler: demleme -> bugu -> seker -> kisa bolum + kazandin -> yolculuk -> carsi -> ana sayfa. Sonunda VIDEO_BITTI.
        public static bool VideoMode
        {
            get
            {
#if UNITY_EDITOR
                return false;
#else
                return (Application.absoluteURL ?? "").Contains("video=1");
#endif
            }
        }

        static string UrlParam(string key)
        {
            string u = Application.absoluteURL ?? "";
            int i = u.IndexOf(key + "=");
            if (i < 0) return null;
            int j = u.IndexOfAny(new[] { '&', '#' }, i);
            return j < 0 ? u.Substring(i + key.Length + 1) : u.Substring(i + key.Length + 1, j - i - key.Length - 1);
        }

        static void ClearModals()
        {
            foreach (Transform c in COApp.I.ModalRoot) UnityEngine.Object.Destroy(c.gameObject);
        }

        public static IEnumerator VideoRun()
        {
            var app = COApp.I;
            string lang = UrlParam("vlang") ?? "en";
            COSave.lang = lang;
            COSave.sfx = true;
            COSave.level = 126;
            COSave.coins = 2300;
            Clean();
            app.OnLanguageChanged();
            app.ShowHome();
            COAchievements.Check();                       // ilerlemeye gore rozet bildirimleri kayittan once gelip gecsin
            yield return new WaitForSeconds(24f);         // acilis kapagi + rozet bildirimleri gecsin (bildirimler artik oyun saatiyle akiyor)
            ClearModals();
            yield return null;

            // 3.0 | A oncesi: kisa bolumun ilk hamleleri kayittan once oynanir, kayit bardaklarin doldugu ve musterilerin ictigi yerden baslar
            Clean(); app.PlayLevel(4); yield return new WaitForSeconds(0.4f); yield return app.Board.VideoPlay(7, 0f); while (app.Board.AnyBusy()) yield return null;
            Debug.Log("VIDEO_BASLA"); int kare0 = Time.frameCount;
            void Isaret(string ad) => Debug.Log("VSAHNE|" + ad + "|" + ((Time.frameCount - kare0) / 30f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));   // kurgu bu saniyeleri kullanir
            Isaret("dok"); yield return new WaitForSeconds(0.2f);
            yield return app.Board.VideoPlay(30, 0.12f);
            Isaret("kazandin"); yield return new WaitForSeconds(4.6f);
            // B: Sira Bende
            Isaret("sira"); ClearModals(); yield return null; Clean(); app.PlaySira(12);
            yield return new WaitForSeconds(0.8f);
            yield return app.Board.VideoPlay(3, 0.1f);
            // C: kapakli ve demlenen bardaklar
            Isaret("kapak"); ClearModals(); yield return null; Clean(); app.PlayLevel(126);
            yield return new WaitForSeconds(0.5f);
            yield return app.Board.VideoPlay(3, 0.1f);
            // D: yolculuk haritasi
            Isaret("yolculuk"); ClearModals(); yield return null; Vitrin(); app.ShowHome(); yield return null; ClearModals(); yield return null; COJourneyMap.Show();
            yield return new WaitForSeconds(2.3f);
            // E: Haftanin Siparisi
            Isaret("siparis"); ClearModals(); yield return null; COOrder.DebugFill(0, 99); COOrder.DebugFill(1, 7); COOrder.DebugFill(2, 3); COOrderPanel.Show();
            yield return new WaitForSeconds(2.3f);
            // F: ana sayfa
            Isaret("ana"); ClearModals(); yield return null; COSave.level = 126; app.RefreshHome();
            yield return new WaitForSeconds(2.4f);
            Debug.Log("VIDEO_BITTI");
        }

        // magaza gorselleri: ilerlemis oyuncu (yildizlar, sekerler, suslenmis ocak)
        public static void Vitrin()
        {
            Clean(); COSave.level = 214; COSave.coins = 2350; COSave.giftDay = 12; COSave.journey = 0x7FFFFFFF; var sb = new System.Text.StringBuilder(); for (int i = 1; i < 214; i++) sb.Append(i % 6 == 4 ? '2' : '3'); COSave.stars = sb.ToString(); COSave.InvalidateStars();
            foreach (var it in COCollection.All) if (it.level <= 100 && it.stars <= 0) COCollection.Own(it);
        }

        static void Clean() { COSave.tutorialDone = 0x7FFFFFFF; COSave.bMoves3 = 0; COSave.bStartGlass = 0; }

        static KeyValuePair<string, Action> Step(string n, Action a) => new KeyValuePair<string, Action>(n, a);

        // cekim artik tam bu surenin sonunda donar: yildiz dolmasi gibi uzun canlandirmalar bitmis olsun
        static float Bekleme(string ad) => ad.Contains("kazan") || ad.Contains("kutla") ? 4.4f : 1.7f;

        static HashSet<Transform> Children(Transform t)
        {
            var h = new HashSet<Transform>();
            foreach (Transform c in t) h.Add(c);
            return h;
        }

        static void Audit(string lang, string screen)
        {
            foreach (var tx in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (!tx.isActiveAndEnabled || string.IsNullOrEmpty(tx.text) || tx.color.a < 0.05f) continue;
                if (tx.GetComponent<COTapThrough>() != null) continue;
                bool hidden = false;
                foreach (var cg in tx.GetComponentsInParent<CanvasGroup>()) if (cg.alpha < 0.05f) { hidden = true; break; }
                if (hidden) continue;
                var r = tx.rectTransform.rect;
                if (r.width < 4f) continue;
                if (tx.resizeTextForBestFit)
                {
                    // kucultmeli yazi: yalnizca kesilmisse (tum harfler gorunmuyorsa) tasma say
                    var cg2 = new TextGenerator();                      // cizilmemis (kaydirma disi) yazilar icin de olc
                    cg2.Populate(tx.text, tx.GetGenerationSettings(new Vector2(r.width, r.height)));
                    if (tx.verticalOverflow == VerticalWrapMode.Overflow && cg2.lineCount > 1)
                    {
                        float top = 0; foreach (var ln in cg2.lines) top += ln.height; top /= Mathf.Max(0.0001f, tx.pixelsPerUnit);
                        if (top > r.height + tx.fontSize * 0.4f && seen.Add(lang + "|D|" + Path(tx.transform) + "|" + tx.text)) { count++; Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|dikey " + cg2.lineCount + " satir " + Mathf.RoundToInt(top) + "|" + tx.fontSize + "|" + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎")); }
                    }
                    int need = tx.text.Replace("\n", "").Replace(" ", "").Length;
                    int vis = 0;
                    for (int ci = 0; ci < cg2.characterCountVisible && ci < tx.text.Length; ci++) if (tx.text[ci] != ' ' && tx.text[ci] != '\n') vis++;
                    if (vis < need)
                    {
                        string k2 = lang + "|" + Path(tx.transform) + "|" + tx.text;
                        if (seen.Add(k2)) { count++; Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|kesik " + vis + "/" + need + "|" + tx.fontSize + "|" + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎")); }
                    }
                    continue;
                }
                var set = tx.GetGenerationSettings(new Vector2(r.width, r.height));
                set.verticalOverflow = VerticalWrapMode.Overflow;
                set.horizontalOverflow = HorizontalWrapMode.Wrap;
                var gen = new TextGenerator();
                gen.Populate(tx.text, set);
                int lines = gen.lineCount;
                float lh = tx.fontSize * tx.lineSpacing * 1.32f;
                int cap = Mathf.Max(1, Mathf.FloorToInt((r.height + tx.fontSize * 0.45f) / lh));
                string why = null;
                if (lines > cap) why = lines + "/" + cap;
                else
                {
                    // tek bir kelime kutudan genis mi
                    var one = tx.GetGenerationSettings(new Vector2(r.width, r.height));
                    one.horizontalOverflow = HorizontalWrapMode.Overflow;
                    foreach (var w in tx.text.Split(' ', '\n'))
                    {
                        if (w.Length < 2) continue;
                        float pw = gen.GetPreferredWidth(w, one) / Mathf.Max(0.0001f, tx.pixelsPerUnit);
                        if (pw > r.width * 1.02f) { why = "kelime:" + w; break; }
                    }
                }
                if (why == null) continue;
                string key = lang + "|" + Path(tx.transform) + "|" + tx.text;
                if (!seen.Add(key)) continue;
                count++;
                Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|" + why + "|" + tx.fontSize + "|" +
                          Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎"));
            }
        }

        static string Path(Transform t)
        {
            string p = t.name;
            for (int i = 0; i < 4 && t.parent != null; i++) { t = t.parent; p = t.name + "/" + p; }
            return p;
        }
    }

    // isaretleyici: olcumden muaf tutulacak yazilar icin (su an kullanilmiyor)
    public class COTapThrough : MonoBehaviour { }
}
