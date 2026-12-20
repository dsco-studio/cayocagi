namespace CayOcagi
{
    // 2.0.1: reklam olcumu kimlikleri (gizli degil; uygulamanin icine gomulur).
    // Meta: developers.facebook.com -> uygulama -> Ayarlar > Temel (Uygulama Kimligi) ve Gelismis > Guvenlik (Istemci Belirteci).
    // App Secret (Uygulama Gizli Anahtari) ASLA buraya yazilmaz.
    // Firebase: Editor/Olcum/GoogleService-Info.plist (iOS) ve Editor/Olcum/google-services.json (Android) dosyalarindan okunur.
    public static class COOlcumAyar
    {
        public const string FacebookAppId = "";
        public const string FacebookClientToken = "";
        public static bool FacebookVar => FacebookAppId.Length > 0 && FacebookClientToken.Length > 0;
    }
}
