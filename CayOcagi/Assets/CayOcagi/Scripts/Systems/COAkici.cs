using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CayOcagi
{
    // 3.0 akicilik bekcisi: telefon sahneyi 60 karede cizemiyorsa cizim cozunurlugu ve kenar yumusatma kademe kademe iner (yazilar etkilenmez).
    // Kademe inmek ise yaramiyorsa (or. dusuk guc kipi 30 kareye sabitler) geri alinir. Bulunan kademe kaydedilir, sonraki acilista oradan baslanir.
    public class COAkici : MonoBehaviour
    {
        const string Anahtar = "co3_kademe"; int kademe, say, yavas; float bekle = 4, top, once, bas; bool durdu; Light[] isik;
        public static void Kur(GameObject g) { string u = Application.absoluteURL ?? ""; if (CODebugTour.VideoMode || u.Contains("test=1") || u.Contains("ekran=1")) return; g.AddComponent<COAkici>(); }
        void Start() { bas = Time.unscaledTime; kademe = Mathf.Clamp(PlayerPrefs.GetInt(Anahtar, 0), 0, 3); if (kademe > 0 || Tam < 1) Uygula(); }
        // Android'de sahne hep ara dokuya cizilir (olcek .94, gozle ayirt edilmez): dogrudan ekrana cizimde sanal telefonun Vulkan surucusu renkleri koyu gosterdi, gercek telefonda olmasin
        static float Tam => Application.platform == RuntimePlatform.Android ? .94f : 1;
        void Update()
        {
            if (durdu) return; float dt = Time.unscaledDeltaTime; if (dt > .25f || Application.targetFrameRate == 30)
            {
                // ust uste 6 kare saniyede 4'ten yavas (acilistaki ilk 5 sn sayilmaz): tek takilma degil, telefon zorlaniyor; en hafif kademeye bir kerede in
                if (dt > .25f && Application.targetFrameRate != 30 && Time.unscaledTime - bas > 5 && ++yavas >= 6 && kademe < 3) { yavas = 0; once = 0; kademe = 3; Kaydet(); }
                bekle = 1.5f; top = 0; say = 0; return;
            }
            yavas = 0; if (bekle > 0) { bekle -= dt; return; } top += dt; say++; if (top < 2.5f) return; float ort = top / say; top = 0; say = 0;
            if (once > 0 && ort > once * .93f) { kademe--; durdu = true; Kaydet(); return; } if (once > 0) { Kaydet(); once = 0; }
            if (ort > .0245f && kademe < 3) { once = ort; kademe++; Uygula(); bekle = 1.5f; }
        }
        void Kaydet() { PlayerPrefs.SetInt(Anahtar, kademe); Uygula(); }
        void Uygula()
        {
            var rp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (rp == null) return; rp.renderScale = kademe == 0 ? Tam : kademe == 1 ? .88f : kademe == 2 ? .76f : .64f; rp.msaaSampleCount = kademe <= 1 ? 4 : 2; if (kademe == 0 && isik == null) return;
            if (isik == null) isik = System.Array.FindAll(FindObjectsByType<Light>(FindObjectsSortMode.None), l => l.enabled); foreach (var l in isik) if (l != null) l.shadows = kademe >= 2 ? LightShadows.Hard : LightShadows.Soft;
        }
    }
}
