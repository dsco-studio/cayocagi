using UnityEngine;

namespace CayOcagi
{
    // Oyunun efekt cagrilari (v3.0: hepsi COEfekt parcaciklarina gider). Konumlar oyun duzlemindedir (z = 0);
    // bardaklarin onunde gorunsun diye kameraya dogru alinir.
    public class COFx : MonoBehaviour
    {
        public static COFx I { get; private set; }
        public static void Create(Transform parent) { var go = new GameObject("Efektler"); go.transform.SetParent(parent, false); I = go.AddComponent<COFx>(); }
        static Vector3 On(Vector3 p, float z = -4.4f) => CODunya.I != null && p.z > z ? CODunya.I.Izdus(p, z) : p;

        public void SteamPuff(Vector3 pos, float width, int count = 7, float strength = 1f) => COEfekt.Buhar(On(pos), count, width, .62f + width * .22f, strength);
        public void SteamWisp(Vector3 pos, float width) => COEfekt.Tel(On(pos) + new Vector3(Random.Range(-width, width) * .32f, 0, 0), .34f + width * .16f);
        public void Sparkles(Vector3 pos, Color tint, int count = 10, float radius = 0.6f) => COEfekt.Pirilti(On(pos), tint, count, radius);
        public void Splash(Vector3 pos, Color tint, int count = 3, float scale = 1f) => COEfekt.Sicra(On(pos, -1.6f), tint, count, scale);
        public void Bubbles(Vector3 pos, float width, Color tint, int count = 8) => COEfekt.Kabarcik(On(pos, -1.4f), width, tint, count);
        public void Confetti(Vector3 center, float width, int count = 70) => COEfekt.Konfeti(On(center, -6f), width, count);
    }
}
