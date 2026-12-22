using System.Collections;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace CayOcagi
{
    // v1.2: platforma ozel kucuk koprüler (Plugins/iOS/COPlatform.mm).
    //  - cihazin "Hareketi Azalt" ayari
    //  - paylasim sayfasi (UIActivityViewController)
    //  - Game Center (giris, siralama tablosu, basarim)
    // Editor'de ve diger platformlarda guvenli bos davranis gosterir.
    public static class COPlatform
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] [return: MarshalAs(UnmanagedType.U1)] static extern bool co_reduce_motion();
        [DllImport("__Internal")] static extern void co_share(string text, string path);
#endif

        public static bool SystemReduceMotion()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return co_reduce_motion(); } catch { return false; }
#else
            return false;
#endif
        }

        // metin + (varsa) resim dosyasini sistemin paylasim sayfasiyla paylas
        public static void Share(string text, string imagePath)
        {
#if UNITY_IOS && !UNITY_EDITOR
            co_share(text, imagePath ?? "");
#elif UNITY_ANDROID && !UNITY_EDITOR
            // Android: sistemin paylasim penceresi (yalnizca metin; resim icin FileProvider gerekir)
            try
            {
                using (var ic = new AndroidJavaClass("android.content.Intent"))
                using (var intent = new AndroidJavaObject("android.content.Intent"))
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    intent.Call<AndroidJavaObject>("setAction", ic.GetStatic<string>("ACTION_SEND"));
                    intent.Call<AndroidJavaObject>("setType", "text/plain");
                    intent.Call<AndroidJavaObject>("putExtra", ic.GetStatic<string>("EXTRA_TEXT"), text);
                    using (var chooser = ic.CallStatic<AndroidJavaObject>("createChooser", intent, COLoc.T("share.btn")))
                        act.Call("startActivity", chooser);
                }
            }
            catch (System.Exception e) { Debug.LogWarning("Cay Ocagi paylasim: " + e.Message); }
#else
            GUIUtility.systemCopyBuffer = text;
            Debug.Log("Cay Ocagi paylasim (editor): metin panoya kopyalandi -> " + text + (string.IsNullOrEmpty(imagePath) ? "" : "\nresim: " + imagePath));
            COToast.Show(COLoc.T("share.copied"), 1.6f);
#endif
        }
    }

    // Paylasilacak sonuc: ekranin o anki goruntusu (sonuc karti acikken) + kisa metin.
    public static class COShare
    {
        public static string DailyText(int stars, int moves, int streak)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(COLoc.T("app.title")).Append(" · ").Append(COLoc.DateShort(System.DateTime.Now));
            if (stars > 0) { sb.Append(" · "); for (int i = 0; i < stars; i++) sb.Append('\u2B50'); }
            if (moves > 0) sb.Append(" · ").Append(COLoc.F("share.moves", moves));
            if (streak > 0) sb.Append(" · \U0001F525").Append(COLoc.F("share.days", streak));
            return sb.ToString();
        }

        public static IEnumerator ShareScreen(string text)
        {
            yield return new WaitForEndOfFrame();
            string path = null;
            Texture2D tex = null;
            try
            {
                tex = ScreenCapture.CaptureScreenshotAsTexture();
                path = System.IO.Path.Combine(Application.temporaryCachePath, "cay_ocagi_gunun_cayi.png");
                System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            }
            catch (System.Exception e) { Debug.LogWarning("Cay Ocagi paylasim resmi: " + e.Message); path = null; }
            finally { if (tex != null) Object.Destroy(tex); }
            COPlatform.Share(text, path);
        }
    }

    // Game Center: siralama tablolari ve basarimlar. Kimlikler App Store Connect'te ayni yazilmali
    // (bkz. C:\Cay Ocagi\SIRADAKI_GOREV2.md -> "Game Center kimlikleri").
    public static class COGameCenter
    {
        public const string BoardStars = "cayocagi.stars";          // toplam yildiz
        public const string BoardDaily = "cayocagi.dailystreak";    // en uzun gunluk cay serisi
        public const string BoardLevels = "cayocagi.levels";        // bitirilen bolum sayisi
        public const string AchPrefix = "cayocagi.ach.";            // + rozet id (first, l25, ...)

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void co_gc_auth();
        [DllImport("__Internal")] [return: MarshalAs(UnmanagedType.U1)] static extern bool co_gc_ready();
        [DllImport("__Internal")] static extern void co_gc_score(string board, long value);
        [DllImport("__Internal")] static extern void co_gc_ach(string id, double percent);
        [DllImport("__Internal")] static extern void co_gc_show(int state);
#endif

        public static bool Supported
        {
            get
            {
#if UNITY_IOS && !UNITY_EDITOR
                return true;
#else
                return false;
#endif
            }
        }

        public static bool Ready
        {
            get
            {
#if UNITY_IOS && !UNITY_EDITOR
                try { return co_gc_ready(); } catch { return false; }
#else
                return false;
#endif
            }
        }

        // acilista bir kez: Apple kendi giris ekranini gerekirse gosterir; giris olunca her sey esitlenir
        public static IEnumerator Authenticate()
        {
#if UNITY_IOS && !UNITY_EDITOR
            co_gc_auth();
            for (int i = 0; i < 90 && !Ready; i++) yield return new WaitForSecondsRealtime(2f);
            if (Ready) Sync();
#else
            yield break;
#endif
        }

        // tum skorlar ve kazanilmis rozetler (Game Center ayni degeri tekrar gonderince bir sey degismez)
        public static void Sync()
        {
            if (!Ready) return;
#if UNITY_IOS && !UNITY_EDITOR
            co_gc_score(BoardStars, COSave.TotalStars());
            co_gc_score(BoardDaily, COSave.dailyBest);
            co_gc_score(BoardLevels, Mathf.Min(COSave.level - 1, COLevels.Count));
            foreach (var a in COAchievements.All)
                if (COAchievements.Has(a.id) && a.id != "ord1" && a.id != "week4") co_gc_ach(AchPrefix + a.id, 100.0);   // yeni ikisi Game Center'da tanimli degil
#endif
        }

        // 0 = varsayilan pano, 1 = siralamalar, 2 = basarimlar
        public static void Show(int state = 0)
        {
#if UNITY_IOS && !UNITY_EDITOR
            if (!Ready) { COToast.Show(COLoc.T("gc.signin"), 2f); co_gc_auth(); return; }
            co_gc_show(state);
#else
            COToast.Show(COLoc.T("gc.editor"), 1.6f);
#endif
        }
    }
}
