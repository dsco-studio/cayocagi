namespace CayOcagi
{
    // 2.0.1: reklam olcumu kimlikleri (gizli degil; uygulamanin icine gomulur).
    // Meta: developers.facebook.com -> uygulama -> Ayarlar > Temel (Uygulama Kimligi) ve Gelismis > Guvenlik (Istemci Belirteci).
    // App Secret (Uygulama Gizli Anahtari) ASLA buraya yazilmaz.
    // Firebase: Editor/Olcum/GoogleService-Info.plist (iOS) ve Editor/Olcum/google-services.json (Android) dosyalarindan okunur.
    public static class COOlcumAyar
    {
        public const string FacebookAppId = "1966385564520684";
        public const string FacebookClientToken = "c8936956cc61a8404b6e67092e780675";
        public static bool FacebookVar => FacebookAppId.Length > 0 && FacebookClientToken.Length > 0;
    }
}
