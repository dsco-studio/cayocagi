using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CayOcagi.EditorTools
{
    // v1.3: Google Mobile Ads ayar dosyasina (GoogleMobileAdsSettings) uygulama kimliklerini yazar.
    // Kimlikler COAds.AndroidAppId / IosAppId'den gelir (simdilik Google TEST kimlikleri).
    // Eklentinin ayar sinifi "internal" oldugu icin yansima + SerializedObject ile yapilir.
    [InitializeOnLoad]
    public static class COAdsSetup
    {
        static COAdsSetup()
        {
            EditorApplication.delayCall += () => Apply(false);
        }

        [MenuItem("Çay Ocağı/Reklam kimliklerini uygula (AdMob)")]
        public static void ApplyMenu() => Apply(true);

        static void Apply(bool verbose)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var type = TypeCache.GetTypesDerivedFrom<ScriptableObject>()
                .FirstOrDefault(t => t.FullName == "GoogleMobileAds.Editor.GoogleMobileAdsSettings");
            if (type == null) { if (verbose) Debug.LogWarning("Cay Ocagi: Google Mobile Ads paketi bulunamadi"); return; }
            UnityEngine.Object inst = null;
            var load = type.GetMethod("LoadInstance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (load != null) inst = load.Invoke(null, null) as UnityEngine.Object;
            if (inst == null)
            {
                var guid = AssetDatabase.FindAssets("t:GoogleMobileAdsSettings").FirstOrDefault();
                if (guid != null) inst = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(AssetDatabase.GUIDToAssetPath(guid));
            }
            if (inst == null) { if (verbose) Debug.LogWarning("Cay Ocagi: GoogleMobileAdsSettings olusturulamadi"); return; }
            var so = new SerializedObject(inst);
            bool changed = false;
            changed |= Set(so, "adMobAndroidAppId", CayOcagi.COAds.AndroidAppId);
            changed |= Set(so, "adMobIOSAppId", CayOcagi.COAds.IosAppId);
            changed |= Set(so, "userTrackingUsageDescription", "Sana daha uygun reklamlar gösterebilmek için. / To show you more relevant ads.", true);
            if (changed)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(inst);
                AssetDatabase.SaveAssets();
            }
            if (verbose || changed) Debug.Log("Cay Ocagi: AdMob kimlikleri uygulandi (Android " + CayOcagi.COAds.AndroidAppId + ", iOS " + CayOcagi.COAds.IosAppId + ")");
        }

        static bool Set(SerializedObject so, string field, string value, bool onlyIfEmpty = false)
        {
            var p = so.FindProperty(field);
            if (p == null || p.propertyType != SerializedPropertyType.String) return false;
            if (p.stringValue == value || (onlyIfEmpty && !string.IsNullOrEmpty(p.stringValue))) return false;
            p.stringValue = value;
            return true;
        }
    }

    // v1.3 (Hesap B): Unity 6.6'da AdMob'un (IPreprocessBuild) ve Mobile Notifications'in (AndroidProjectFilesModifier)
    // manifest eklemeleri ilk AAB'ye GIRMEDI (APPLICATION_ID yok -> uygulama acilista coker; bildirim izni/alicilari yok).
    // Cozum: kendi androidlib'imiz. Her Android derlemesinden once manifest COAds sabitlerinden yeniden yazilir.
    public class COAndroidManifest : IPreprocessBuildWithReport
    {
        public int callbackOrder => 10;
        const string Dir = "Assets/Plugins/Android/CayOcagiAyar.androidlib";

        // Google yedegi: yalniz oyun kaydi (PlayerPrefs) yedeklenir; reklam/olcum kimlikleri yeni telefona tasinmaz, 25 MB sinirina takilmaz.
        static void Yedek()
        {
            const string kayit = "<include domain=\"sharedpref\" path=\"com.dsco.cayocagi.v2.playerprefs.xml\"/>", bas = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n";
            string d = Dir + "/res/xml"; System.IO.Directory.CreateDirectory(d);
            void Yaz(string ad, string t) { string p = d + "/" + ad; if (!System.IO.File.Exists(p) || System.IO.File.ReadAllText(p) != t) System.IO.File.WriteAllText(p, t); }
            Yaz("yedek_eski.xml", bas + "<full-backup-content>\n  " + kayit + "\n</full-backup-content>\n");
            Yaz("yedek_kurallari.xml", bas + "<data-extraction-rules>\n  <cloud-backup>\n    " + kayit + "\n  </cloud-backup>\n  <device-transfer>\n    " + kayit + "\n  </device-transfer>\n</data-extraction-rules>\n");
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android) return;
            System.IO.Directory.CreateDirectory(Dir);
            Yedek();
            string xml =
"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
"<!-- Cay Ocagi: derleme oncesi Editor/COAdsSetup.cs (COAndroidManifest) tarafindan yazilir; elle degistirme. -->\n" +
"<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\" package=\"com.dsco.cayocagi.ayar\">\n" +
"  <uses-permission android:name=\"android.permission.POST_NOTIFICATIONS\" />\n" +
"  <uses-permission android:name=\"android.permission.RECEIVE_BOOT_COMPLETED\" />\n" +
"  <application android:allowBackup=\"true\" android:fullBackupContent=\"@xml/yedek_eski\" android:dataExtractionRules=\"@xml/yedek_kurallari\">\n" +
"    <meta-data android:name=\"com.google.android.gms.ads.APPLICATION_ID\" android:value=\"" + CayOcagi.COAds.AndroidAppId + "\" />\n" +
"    <receiver android:name=\"com.unity.androidnotifications.UnityNotificationManager\" android:exported=\"false\" />\n" +
"    <receiver android:name=\"com.unity.androidnotifications.UnityNotificationRestartReceiver\" android:exported=\"false\">\n" +
"      <intent-filter>\n" +
"        <action android:name=\"android.intent.action.BOOT_COMPLETED\" />\n" +
"      </intent-filter>\n" +
"    </receiver>\n" +
CayOcagi.EditorTools.COOlcum.AndroidManifestMeta() +
"  </application>\n" +
"</manifest>\n";
            string path = Dir + "/AndroidManifest.xml";
            if (!System.IO.File.Exists(path) || System.IO.File.ReadAllText(path) != xml)
                System.IO.File.WriteAllText(path, xml);
            Debug.Log("Cay Ocagi: Android manifest eklemeleri yazildi (AdMob " + CayOcagi.COAds.AndroidAppId + ", bildirimler)");
        }
    }

    // v1.4 (Hesap B, 10 Ara): Google eklentisinin kendi GoogleMobileAdsPlugin.androidlib'i Gradle projesine
    // ESKI (Google TEST) kimlikle kopyalaniyor (eklenti ayar degisikligini salt okunur PackageCache'e yazamiyor)
    // -> bizim androidlib'teki GERCEK kimlikle "Colliding Attributes" Gradle hatasi. Gradle projesi uretildikten
    // sonra tum androidlib manifestlerindeki APPLICATION_ID degerini gercek kimlikle esitliyoruz.
    public class COAdMobGradleFix : UnityEditor.Android.IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 999;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string id = CayOcagi.COAds.AndroidAppId;
            var rx = new System.Text.RegularExpressions.Regex(
                "(android:name=\"com\\.google\\.android\\.gms\\.ads\\.APPLICATION_ID\"\\s+android:value=\")[^\"]*(\")");
            int n = 0;
            foreach (var f in System.IO.Directory.GetFiles(path, "AndroidManifest.xml", System.IO.SearchOption.AllDirectories))
            {
                if (f.Replace('\\', '/').Contains("/build/")) continue;
                string t = System.IO.File.ReadAllText(f);
                if (!t.Contains("gms.ads.APPLICATION_ID")) continue;
                string u = rx.Replace(t, "${1}" + id + "${2}");
                if (u != t) { System.IO.File.WriteAllText(f, u); n++; }
            }
            Debug.Log("Cay Ocagi: Gradle manifestlerinde AdMob kimligi esitlendi (" + n + " dosya) -> " + id);
        }
    }
}
