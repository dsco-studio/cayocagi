using System;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace CayOcagi
{
    // Oyun ici olaylar (Firebase Analytics), hata kaydi (Crashlytics) ve magaza puan penceresi.
    // SDK yoksa ya da bir sey ters giderse sessizce bos gecer: oyun asla bu yuzden durmaz.
    // Olaylar: level_start, level_end, tutorial_complete, spend_virtual_currency, reward_ad, inter_ad, shop_open, iap_start, iap_result, gift_claim, rate_ask.
    public static class COOlay
    {
#if UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void CO_Olay(string ad, string json);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void CO_Hata(string ad, string mesaj, string iz);
#endif
        static int hataSayisi;
        static float bolumBasi;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Basla()
        {
            hataSayisi = 0;
            Application.logMessageReceived -= Kayit;
            Application.logMessageReceived += Kayit;
        }

        // ---- bolum olaylari ----
        // BolumBasla ... BolumBitti ciftleri: acik bolum varken yeni bolum baslarsa onceki "restart" sayilir; bitmis bolum iki kez yazilmaz.
        static int acik = -1;
        static string acikMod = "normal";

        public static void BolumBasla(int bolum, string mod = "normal")
        {
            if (acik >= 0) BolumBitti(false, 0, 0, false, "restart");
            acik = bolum; acikMod = mod;
            bolumBasi = Time.realtimeSinceStartup;
            Gonder("level_start", "level", bolum, "level_name", mod + " " + bolum.ToString(CultureInfo.InvariantCulture), "mode", mod);
        }

        // neden: kazanilmadiysa "moves" (hamle bitti), "stuck", "restart", "quit"
        public static void BolumBitti(bool kazandi, int hamle, int yildiz = 0, bool yardim = false, string neden = "")
        {
            if (acik < 0) return;
            int bolum = acik; acik = -1;
            int sn = Mathf.Clamp(Mathf.RoundToInt(Time.realtimeSinceStartup - bolumBasi), 0, 36000);
            Gonder("level_end", "level", bolum, "level_name", acikMod + " " + bolum.ToString(CultureInfo.InvariantCulture), "success", kazandi ? 1 : 0, "reason", kazandi ? "win" : neden,
                   "moves", hamle, "stars", yildiz, "help", yardim ? 1 : 0, "seconds", sn, "mode", acikMod);
            if (kazandi && bolum == 1 && acikMod == "normal") Gonder("tutorial_complete");
        }

        // oyun parasi harcama / kazanma (Firebase'in onerilen adlari)
        public static void Harcadi(int deger, string ne) => Gonder("spend_virtual_currency", "value", deger, "virtual_currency_name", "coin", "item_name", string.IsNullOrEmpty(ne) ? "other" : ne);
        public static void Kazandi(int deger, string neden) => Gonder("earn_virtual_currency", "value", deger, "virtual_currency_name", "coin", "source", neden);

        // ad: kucuk harf + alt cizgi (en cok 40 harf); degerler: string, int, long, float, bool
        public static void Gonder(string ad, params object[] p)
        {
            try
            {
#if UNITY_IOS && !UNITY_EDITOR
                CO_Olay(ad, Json(p));
#elif UNITY_ANDROID && !UNITY_EDITOR
                var fa = Analitik();
                if (fa == null) return;
                using (var b = new AndroidJavaObject("android.os.Bundle"))
                {
                    for (int i = 0; p != null && i + 1 < p.Length; i += 2)
                    {
                        string k = p[i] as string; object v = p[i + 1];
                        if (string.IsNullOrEmpty(k) || v == null) continue;
                        if (v is string s) b.Call("putString", k, s);
                        else if (v is float || v is double) b.Call("putDouble", k, Convert.ToDouble(v, CultureInfo.InvariantCulture));
                        else if (v is bool t) b.Call("putLong", k, t ? 1L : 0L);
                        else b.Call("putLong", k, Convert.ToInt64(v, CultureInfo.InvariantCulture));
                    }
                    fa.Call("logEvent", ad, b);
                }
#endif
            }
            catch (Exception) { }
        }

        static string Json(object[] p)
        {
            var sb = new StringBuilder("{");
            for (int i = 0; p != null && i + 1 < p.Length; i += 2)
            {
                string k = p[i] as string; object v = p[i + 1];
                if (string.IsNullOrEmpty(k) || v == null) continue;
                if (sb.Length > 1) sb.Append(',');
                sb.Append('"').Append(k).Append("\":");
                if (v is string s) sb.Append('"').Append(s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ").Replace("\r", " ")).Append('"');
                else if (v is bool t) sb.Append(t ? 1 : 0);
                else sb.Append(Convert.ToString(v, CultureInfo.InvariantCulture));
            }
            return sb.Append('}').ToString();
        }

        // ---- yakalanmayan C# hatalari: nedenini gorebilmek icin Crashlytics'e (oturum basina en cok 10) ----
        static void Kayit(string mesaj, string iz, LogType tur)
        {
            if (tur != LogType.Exception || hataSayisi >= 10) return;
            hataSayisi++;
            try
            {
#if UNITY_IOS && !UNITY_EDITOR
                CO_Hata("CSharp", mesaj ?? "", iz ?? "");
#elif UNITY_ANDROID && !UNITY_EDITOR
                using (var c = new AndroidJavaClass("com.google.firebase.crashlytics.FirebaseCrashlytics"))
                using (var fc = c.CallStatic<AndroidJavaObject>("getInstance"))
                using (var ex = new AndroidJavaObject("java.lang.Exception", (mesaj ?? "") + "\n" + (iz ?? "")))
                    fc.Call("recordException", ex);
#endif
            }
            catch (Exception) { }
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject analitik;
        static bool denendi;

        static AndroidJavaObject Etkinlik()
        {
            using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) return up.GetStatic<AndroidJavaObject>("currentActivity");
        }

        static AndroidJavaObject Analitik()
        {
            if (denendi) return analitik;
            denendi = true;
            try
            {
                using (var act = Etkinlik())
                using (var c = new AndroidJavaClass("com.google.firebase.analytics.FirebaseAnalytics"))
                    analitik = c.CallStatic<AndroidJavaObject>("getInstance", act);
            }
            catch (Exception) { analitik = null; }
            return analitik;
        }

        class Bitince : AndroidJavaProxy
        {
            readonly Action<AndroidJavaObject> f;
            public Bitince(Action<AndroidJavaObject> f) : base("com.google.android.gms.tasks.OnCompleteListener") { this.f = f; }
            public void onComplete(AndroidJavaObject gorev) { try { f(gorev); } catch (Exception) { } }
        }
#endif

        // Magaza puan penceresi: iOS'ta StoreKit, Android'de Google Play uygulama ici puanlama.
        public static void PuanIste(int bolum = 0)
        {
            Gonder("rate_ask", "level", bolum);
#if UNITY_IOS && !UNITY_EDITOR
            UnityEngine.iOS.Device.RequestStoreReview();
#elif UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                var act = Etkinlik();
                using (var fab = new AndroidJavaClass("com.google.android.play.core.review.ReviewManagerFactory"))
                {
                    var yon = fab.CallStatic<AndroidJavaObject>("create", act);
                    var gorev = yon.Call<AndroidJavaObject>("requestReviewFlow");
                    gorev.Call<AndroidJavaObject>("addOnCompleteListener", new Bitince(g =>
                    {
                        if (!g.Call<bool>("isSuccessful")) return;
                        var bilgi = g.Call<AndroidJavaObject>("getResult");
                        act.Call("runOnUiThread", new AndroidJavaRunnable(() => { try { yon.Call<AndroidJavaObject>("launchReviewFlow", act, bilgi); } catch (Exception) { } }));
                    }));
                }
            }
            catch (Exception) { }
#else
            Debug.Log("Cay Ocagi: magaza puan istegi (editorde gosterilmez)");
#endif
        }
    }
}
