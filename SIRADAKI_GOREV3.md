# Sıradaki görev 3: Yayın derlemeleri (Google Play önce, sonra iOS)

> Hazırlayan: Hesap A, 7 Ara 2026 22:35. Kurallar CLAUDE.md'de. Önce PROJE_DURUMU.md günlüğünün en üstünü oku.

## Kararlar (kullanıcı)
- Google Play için kişisel hesap + kapalı test (12 testçi/14 gün) **Testers Community** (testerscommunity.com, 15 $ / 15 testçi, iade garantili) ile yapılacak.
- Alternatif not edildi: D&S Co. resmi kayıtlıysa D-U-N-S + kurumsal Play hesabı test şartından muaf (kullanıcı henüz cevaplamadı).
- androidclosedtester.com (8 $) önerilmedi: sahip/adres yok, iade sayfası boş.

## Yapılanlar (22:30, Hesap A) — DERLENMEDİ / TEST EDİLMEDİ
- `Editor/COBuild.cs` (YENİ): Menü "Çay Ocağı/Android AAB üret (Google Play)" ve "Derleme desteğini kontrol et".
  Ayrıca istek dosyası: `C:\Cay Ocagi\CayOcagi\Build\istek.txt` içine `kontrol` ya da `android` yaz → editör 2 sn'de bir bakar,
  sonucu `CayOcagi\Build\durum.txt`'ye yazar (menü tıklamadan derleme için; Unity menüleri ekran görüntüsünde görünmüyor).
  Ayarlar: IL2CPP, ARMv7+ARM64, minSdk 26, hedef API otomatik (en yüksek), AAB, stripping Low. Çıktı: `C:\Cay Ocagi\Build\CayOcagi-1.0.0-1.aab`.
- İmzalama anahtarı oluşturuldu: `C:\Cay Ocagi\gizli\cayocagi-upload.keystore` (JKS, takma ad cayocagi) + `keystore.txt` (şifre) + `OKU_GIZLI.txt`.
  **Kullanıcı bu klasörü yedeklemeli, kimseyle paylaşmamalı.** SHA-256: 77:79:CE:29:0D:5F:25:C4:D0:C3:1A:1C:8E:64:A7:F5:5A:EB:68:C9:32:61:BA:6C:7E:4F:3A:FA:EF:B8:1D:33
- `Packages/manifest.json`'a `com.unity.mobile.notifications: 2.4.3` eklendi (Android hatırlatma bildirimi). Unity paketi indirecek.
- Android kodu: `COPush` (Android: AndroidNotificationCenter, kanal "gunun_cayi", Android 13 izin isteği), `COPlatform.Share` (Android: metin paylaşım penceresi), `COHaptics` (VIBRATE izni için Handheld.Vibrate referansı), `COApp.OnBack` (Android geri tuşu: kapatılabilir pencereyi kapat → ana sayfa → uygulamayı arka plana al), `COModal.BackClosable`.

## Sıradaki adımlar
1. **Unity'yi öne getir (open_application Unity; Hub öne gelirse küçült), Play KAPALIYKEN Ctrl+R**, Console 0 hata olmalı. Paket inmezse Package Manager'dan kontrol.
   Muhtemel derleme hataları: `Unity.Notifications.Android` API adları (2.4: AndroidNotificationCenter, AndroidNotificationChannel, Importance, PermissionRequest, PermissionStatus, UserPermissionToPost), `AndroidSdkVersions.AndroidApiLevel26`.
2. `Build\istek.txt` = `kontrol` → `durum.txt`'de Android desteği VAR mı bak. YOKSA kullanıcı Unity Hub > Installs > 6000.6.12f1 > Add modules: **Android Build Support (+ OpenJDK, Android SDK & NDK)** kursun.
3. `istek.txt` = `android` → ilk IL2CPP derlemesi yavaş bilgisayarda 15-30 dk sürebilir. durum.txt'yi izle. Aktif hedef Android'e geçince asset reimport olur.
4. Kullanıcı yapacak: Google Play Console kişisel hesap (25 $, kimlik doğrulama birkaç gün), uygulama oluştur (paket com.dsco.cayocagi), Play App Signing açık, AAB'yi **Kapalı test** kanalına yükle, Testers Community'ye kayıt bağlantısını ver. 14 gün sonra üretim erişimi başvurusu (Testers Community cevap metinlerini veriyor).
5. Play mağaza bilgileri hazırlanacak: Veri güvenliği formu = veri toplanmaz; içerik derecelendirme anketi; gizlilik URL https://dsco-studio.github.io/cayocagi/privacy.html; 512x512 ikon, 1024x500 öne çıkan görsel, telefon ekran görüntüleri (A grubu işi).
6. Android eksikleri (bilinçli): iCloud yedeği yok, Game Center yok (rozetler yerel), puan isteği yok, paylaşımda resim yok (yalnız metin), bildirim küçük ikonu varsayılan (Mobile Notifications ayarından eklenebilir), adaptif ikon yok.
7. Sonra iOS hattı (eski plan): Apple Developer, CSR/p12 (OpenSSL), App ID (iCloud + Game Center), provisioning, App Store Connect (Game Center kimlikleri PROJE_DURUMU 20:30 kaydında), Unity Build Automation ya da Mac, TestFlight. iOS'ta Mobile Notifications paketiyle kendi COPush.mm'nin çakışmadığını TestFlight'ta kontrol et.
