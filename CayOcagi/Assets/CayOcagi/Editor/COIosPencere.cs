#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace CayOcagi.EditorTools
{
    // iPhone yalniz dikey, iPad dort yon (Apple pencere kipleri icin zorunlu tutuyor) + ilk acilis ekrani oyunun kendi gorseli (gri kare yok).
    public static class COIosPencere
    {
        [PostProcessBuild(140)]
        public static void OnPostBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string pp = Path.Combine(path, "Info.plist"); var pl = new PlistDocument(); pl.ReadFromFile(pp);
            var tel = pl.root.CreateArray("UISupportedInterfaceOrientations"); tel.AddString("UIInterfaceOrientationPortrait");
            var pad = pl.root.CreateArray("UISupportedInterfaceOrientations~ipad");
            foreach (var y in new[] { "Portrait", "PortraitUpsideDown", "LandscapeLeft", "LandscapeRight" }) pad.AddString("UIInterfaceOrientation" + y);
            pl.root.SetBoolean("UIRequiresFullScreen", false); pl.WriteToFile(pp);

            const string tam = "Assets/CayOcagi/Resources/Art/Acilis/acilis_tam.png", yatay = "Assets/CayOcagi/Marka/acilis_yatay.png"; int n = 0;
            foreach (var f in Directory.GetFiles(path, "LaunchScreen-*.png")) { string ad = Path.GetFileName(f); File.Copy(ad.Contains("Landscape") ? yatay : tam, f, true); n++; }
            Debug.Log("COIosPencere: yonler + " + n + " acilis gorseli");
        }
    }
}
#endif
