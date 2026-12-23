using UnityEngine;
using UnityEngine.UI;

namespace @NS@
{
    // Genis pencere (iPad yatay, iPad pencere kipi, katlanan telefon, Android bolunmus ekran): oyun ortada dikey bir sutunda kalir,
    // yanlari oyunun kendi bulanik manzarasi (Resources/Art/perde) doldurur. Dikey telefonda ve dikey iPad'de hicbir sey degismez.
    public static class @P@Sutun
    {
        public const float EnGenis = 0.76f;                          // sutunun en buyuk en/boy orani (dikey iPad: 0.75)
        public static float W => Mathf.Min(Screen.width, Screen.height * EnGenis);
        public static float X0 => (Screen.width - W) * 0.5f;
        public static float Oran => W / Mathf.Max(1f, Screen.height); // kamera yerlesimi ekranin degil sutunun oranina bakar
        public static bool Var => Screen.width - W > 2f;

        // iPad dort yone de doner (Apple pencere kipleri icin zorunlu tutuyor). Telefonda yalniz dikey.
        public static void Yonler()
        {
#if UNITY_IOS && !UNITY_EDITOR
            if (!SystemInfo.deviceModel.StartsWith("iPad")) return;
            Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
#endif
        }

        // tuvalin icine sutunu ve en uste yan perdeleri kurar; butun arayuz donen sutuna eklenir
        public static RectTransform Kur(RectTransform tuval)
        {
            var s = Yeni(tuval, "Sutun"); s.gameObject.AddComponent<@P@SutunAlan>().Uygula();
            var p = Yeni(tuval, "Perde"); p.gameObject.AddComponent<@P@Perde>().Kur(tuval); return s;
        }
        internal static RectTransform Yeni(Transform ust, string ad)
        {
            var r = (RectTransform)new GameObject(ad, typeof(RectTransform)).transform; r.SetParent(ust, false);
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r;
        }
    }

    public class @P@SutunAlan : MonoBehaviour
    {
        int w = -1, h = -1;
        void Update() => Uygula();
        public void Uygula()
        {
            if ((w == Screen.width && h == Screen.height) || Screen.width <= 0) return; w = Screen.width; h = Screen.height; var r = (RectTransform)transform;
            r.anchorMin = new Vector2(@P@Sutun.X0 / w, 0); r.anchorMax = new Vector2((@P@Sutun.X0 + @P@Sutun.W) / w, 1); r.offsetMin = r.offsetMax = Vector2.zero;
        }
    }

    // Sutunun iki yanini orten perdeler. Her seyin ustunde durur: sutundan tasan parcalari da orter, dokunusu keser.
    public class @P@Perde : MonoBehaviour
    {
        RectTransform tuval; readonly RawImage[] yan = new RawImage[2]; Vector2 son; float oran = 4f / 3f; static Texture2D golge;

        public void Kur(RectTransform t)
        {
            tuval = t; var tex = Resources.Load<Texture2D>("Art/perde"); if (tex != null) oran = (float)tex.width / tex.height;
            for (int i = 0; i < 2; i++)
            {
                var y = @P@Sutun.Yeni(transform, i == 0 ? "Sol" : "Sag"); yan[i] = y.gameObject.AddComponent<RawImage>(); yan[i].texture = tex; yan[i].raycastTarget = true; if (tex == null) yan[i].color = new Color(0.10f, 0.10f, 0.14f);
                var g = @P@Sutun.Yeni(y, "Golge"); var gi = g.gameObject.AddComponent<RawImage>(); gi.texture = Golge(); gi.raycastTarget = false; gi.uvRect = i == 0 ? new Rect(0, 0, 1, 1) : new Rect(1, 0, -1, 1);
                g.anchorMin = new Vector2(i == 0 ? 1 : 0, 0); g.anchorMax = new Vector2(i == 0 ? 1 : 0, 1); g.pivot = new Vector2(i == 0 ? 1 : 0, 0.5f); g.sizeDelta = new Vector2(70, 0); g.anchoredPosition = Vector2.zero;
            }
            Uygula();
        }
        static Texture2D Golge()                                     // sutunun kenarina dusen yumusak golge
        {
            if (golge != null) return golge; golge = new Texture2D(32, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int x = 0; x < 32; x++) { float t = x / 31f; golge.SetPixel(x, 0, new Color(0.05f, 0.03f, 0.02f, 0.55f * t * t)); } golge.Apply(false, true); return golge;
        }
        void LateUpdate() => Uygula();
        void Uygula()
        {
            var b = new Vector2(Screen.width, Screen.height); if (b == son || b.x <= 0) return; son = b; bool var = @P@Sutun.Var; float k = var ? @P@Sutun.X0 / b.x : 0, a = b.x / b.y;
            // resim butun pencereyi kaplar; iki yan ayni resmin parcasidir
            float uw = Mathf.Min(1, a / oran), vh = Mathf.Min(1, oran / a), u0 = (1 - uw) / 2, v0 = (1 - vh) / 2;
            for (int i = 0; i < 2; i++)
            {
                yan[i].gameObject.SetActive(var); if (!var) continue; var r = yan[i].rectTransform;
                r.anchorMin = new Vector2(i == 0 ? 0 : 1 - k, 0); r.anchorMax = new Vector2(i == 0 ? k : 1, 1); r.offsetMin = r.offsetMax = Vector2.zero;
                yan[i].uvRect = new Rect(i == 0 ? u0 : u0 + uw * (1 - k), v0, uw * k, vh);
            }
        }
    }
}
