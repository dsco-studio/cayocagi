#if UNITY_ANDROID
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CayOcagi.EditorTools
{
    // Android katmanli (adaptive) simge: telefon simgeyi daire/kare keserken beyaz cerceve olusmaz.
    // Katmanlar tools/art/simge_android.py ile uretilir (Icon/simge_arka.png, simge_on.png).
    public class COSimgeAndroid : IPreprocessBuildWithReport
    {
        const string Kok = "Assets/CayOcagi/Icon/";
        public int callbackOrder => -60;

        public void OnPreprocessBuild(BuildReport r)
        {
            if (r.summary.platform != BuildTarget.Android) return;
            Texture2D arka = Yukle("simge_arka.png"), on = Yukle("simge_on.png");
            if (arka == null || on == null) { Debug.LogWarning("Android simgesi: katman bulunamadi"); return; }
            var l = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
            foreach (var i in l) i.SetTextures(arka, on);   // 0 = arka, 1 = on
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, l);
            Debug.Log("Android simgesi: katmanli simge ayarlandi (" + l.Length + " boy)");
        }

        static Texture2D Yukle(string ad)
        {
            var ti = AssetImporter.GetAtPath(Kok + ad) as TextureImporter;
            if (ti != null && (ti.mipmapEnabled || ti.textureCompression != TextureImporterCompression.Uncompressed || ti.npotScale != TextureImporterNPOTScale.None))
            {
                ti.mipmapEnabled = false; ti.npotScale = TextureImporterNPOTScale.None; ti.alphaIsTransparency = true;
                ti.textureCompression = TextureImporterCompression.Uncompressed; ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Kok + ad);
        }
    }
}
#endif
