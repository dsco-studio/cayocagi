using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEngine;

namespace CayOcagi.EditorTools
{
    // Oyunun dillerini magazaya ve isletim sistemine tanitir.
    // iOS: CFBundleLocalizations + <dil>.lproj/InfoPlist.strings (App Store "Diller" listesi, ana ekrandaki ad, izleme izni metni).
    // Android: res/values-<dil>/app_name (ana ekrandaki ad).
    public static class CODiller
    {
        // kod (iOS), ana ekrandaki ad
        public static readonly (string kod, string ad)[] Liste =
        {
            ("tr", "Çay Ocağı"),
            ("en", "Çay Ocağı"),
            ("de", "Çay Ocağı"),
            ("az", "Çay Ocağı"),
            ("es", "Çay Ocağı"),
            ("fr", "Çay Ocağı"),
            ("it", "Çay Ocağı"),
            ("pt-BR", "Çay Ocağı"),
        };

        public static readonly Dictionary<string, string> Izleme = new Dictionary<string, string>
        {
            { "tr", "Sana daha uygun reklamlar gösterebilmek için." },
            { "en", "To show you more relevant ads." },
            { "de", "Um dir passendere Werbung zu zeigen." },
            { "az", "Sənə daha uyğun reklamlar göstərmək üçün." },
            { "es", "Para mostrarte anuncios más relevantes." },
            { "fr", "Pour t'afficher des publicités plus pertinentes." },
            { "it", "Per mostrarti annunci più pertinenti." },
            { "pt-BR", "Para mostrar anúncios mais relevantes para você." },
        };

        public const string Uluslararasi = "Çay Ocağı";      // listede olmayan dillerde ana ekrandaki ad
    }

    public class CODillerAndroid : IPreprocessBuildWithReport
    {
        public int callbackOrder => 12;
        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android) return;
            string kok = "Assets/Plugins/Android/CayOcagiAyar.androidlib/res";
            var adlar = new Dictionary<string, string>();
            foreach (var k in new[] { "ar", "bg", "cs", "da", "el", "et", "fa", "fi", "hi", "hr", "hu", "in", "iw", "ja", "ka", "kk", "ko", "lt", "lv", "ms", "nb", "nl", "pl", "ro", "ru", "sk", "sl", "sr", "sv", "th", "uk", "ur", "uz", "vi", "zh" })
                adlar[k] = CODiller.Uluslararasi;
            foreach (var d in CODiller.Liste) adlar[d.kod.Split('-')[0]] = d.ad;
            foreach (var a in adlar)
            {
                string dir = kok + "/values-" + a.Key;
                Directory.CreateDirectory(dir);
                string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<!-- Editor/CODiller.cs tarafindan uretilir; elle degistirme. -->\n<resources>\n  <string name=\"app_name\">" +
                             System.Security.SecurityElement.Escape(a.Value).Replace("&apos;", "\\'") + "</string>\n</resources>\n";
                string p = dir + "/ad.xml";
                if (!File.Exists(p) || File.ReadAllText(p) != xml) File.WriteAllText(p, xml);
            }
        }
    }

#if UNITY_IOS
    public static class CODillerIos
    {
        [PostProcessBuild(120)]
        public static void OnPostBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string plistPath = Path.Combine(path, "Info.plist");
            var plist = new UnityEditor.iOS.Xcode.PlistDocument();
            plist.ReadFromFile(plistPath);
            var dizi = plist.root.CreateArray("CFBundleLocalizations");
            foreach (var d in CODiller.Liste) dizi.AddString(d.kod);
            plist.root.SetString("CFBundleDevelopmentRegion", "en");
            plist.root.SetBoolean("CFBundleAllowMixedLocalizations", true);
            plist.WriteToFile(plistPath);

            string projPath = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path);
            var proj = new UnityEditor.iOS.Xcode.PBXProject();
            proj.ReadFromFile(projPath);
            string ana = proj.GetUnityMainTargetGuid();
            foreach (var d in CODiller.Liste)
            {
                string klasor = d.kod + ".lproj";
                Directory.CreateDirectory(Path.Combine(path, klasor));
                var s = new StringBuilder();
                s.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<!DOCTYPE plist PUBLIC \"-//Apple//DTD PLIST 1.0//EN\" \"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n<plist version=\"1.0\">\n<dict>\n");
                s.Append("\t<key>CFBundleDisplayName</key>\n\t<string>" + System.Security.SecurityElement.Escape(d.ad) + "</string>\n");
                s.Append("\t<key>NSUserTrackingUsageDescription</key>\n\t<string>" + System.Security.SecurityElement.Escape(CODiller.Izleme[d.kod]) + "</string>\n");
                s.Append("</dict>\n</plist>\n");
                File.WriteAllText(Path.Combine(path, klasor, "InfoPlist.strings"), s.ToString(), new UTF8Encoding(false));
                string g = proj.AddFolderReference(klasor, klasor);
                proj.AddFileToBuild(ana, g);
            }
            proj.WriteToFile(projPath);
            Debug.Log("Cay Ocagi: diller tanitildi (" + CODiller.Liste.Length + ")");
        }
    }
#endif
}
