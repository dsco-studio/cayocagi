using UnityEngine;

namespace CayOcagi
{
    // Centik ve ev cubugu: ekranin guvenli alani. Arayuz de dunya da (tezgah, raflar) ayni olcuyu buradan okur.
    // Ust cubugun kendi boslugu zaten var; bu yuzden centigin altinda bir parca geri alinir (ada ve centik yine acikta kalir).
    // Deneme: COTest "kenar 69 40" -> ustten binde 69, alttan binde 40 bosluk varmis gibi davranir (centikli iPhone).
    public static class COKenar
    {
        public static float DenemeUst, DenemeAlt;
        public static Rect Alan
        {
            get
            {
                float H = Screen.height; var r = DenemeUst <= 0 && DenemeAlt <= 0 ? Screen.safeArea : new Rect(0, DenemeAlt * H, Screen.width, H * (1 - DenemeUst - DenemeAlt)); float ust = Mathf.Max(0, H - r.yMax), alt = Mathf.Max(0, r.yMin);
                ust -= Mathf.Min(.021f * H, ust * .30f); alt *= .65f; return new Rect(r.xMin, alt, r.width, H - ust - alt);
            }
        }
        public static float Ust => Mathf.Clamp01((Screen.height - Alan.yMax) / Mathf.Max(1f, Screen.height));     // ekran boyuna oran
        public static float Alt => Mathf.Clamp01(Alan.yMin / Mathf.Max(1f, Screen.height));
        public static bool Centik => Ust > .025f;
    }
}
