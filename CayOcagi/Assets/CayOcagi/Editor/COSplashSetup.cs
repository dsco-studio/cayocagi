using UnityEditor;
using UnityEngine;

namespace CayOcagi.EditorTools
{
    // Acilis (butun oyunlarimizda ayni duzen): oyunun kendi 3B cay ocagi + altta D&S Co. amblemi (Resources/Art/Acilis/acilis_tam.png, uretim tools/art3/acilis.py),
    // Unity logosu yok. Oyun ilk karede ayni gorselle baslar (COApp.Acilis), siyah kare gorunmez.
    public static class COSplashSetup
    {
        const string Logo = "Assets/CayOcagi/Marka/dsco_amblem.png";
        const string Bg = "Assets/CayOcagi/Resources/Art/Acilis/acilis_tam.png", BgYatay = "Assets/CayOcagi/Marka/acilis_yatay.png";   // uretim: tools/art3/acilis.py
        static readonly Color Ceviz = new Color(0.165f, 0.086f, 0.047f);

        static Sprite AsSprite(string path, int max)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return null;
            if (ti.textureType != TextureImporterType.Sprite || ti.maxTextureSize != max)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.maxTextureSize = max;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        public static void Apply()
        {
            var logo = AsSprite(Logo, 1024);
            var bg = AsSprite(Bg, 2048); var by = AsSprite(BgYatay, 2048);
            if (logo == null || bg == null) { PlayerSettings.SplashScreen.show = false; Debug.LogWarning("COSplashSetup: gorsel yok, acilis kapali"); return; }
            // iPhone: sistemin acilis resmi ilk oyun karesine kadar durur ve oyun ayni resimle baslar (COApp.Acilis); araya Unity acilisi girmez, acilis kisalir.
            PlayerSettings.SplashScreen.show = EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
            PlayerSettings.SplashScreen.backgroundColor = Ceviz;
            PlayerSettings.SplashScreen.background = by != null ? by : bg;
            PlayerSettings.SplashScreen.backgroundPortrait = bg;
            PlayerSettings.SplashScreen.overlayOpacity = 0f;
            PlayerSettings.SplashScreen.blurBackgroundImage = false;
            // amblem zemine gomulu: ayrica logo eklemek ikinci (ust uste) amblem gosteriyordu
            PlayerSettings.SplashScreen.logos = new PlayerSettings.SplashScreenLogo[0];
        }
    }
}
