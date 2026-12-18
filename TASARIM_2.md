# Çay Ocağı 2.0 — Tasarım (18 Aralık 2026, Serkan onayladı)

Hedef: Lokum Ustası seviyesinde görsel, ses, içerik ve oynanış. App Store'da yayındaki oyunun güncellemesi (2.0);
mevcut oyuncuların ilerlemesi, şekeri, koleksiyonu ve "Reklamları kaldır" satın alımı korunur.

## Serkan'ın kararları (18.12.2026 18:58)
- **Zorluk: hamle sınırı** (Lokum gibi). Hamle biterse: +5 hamle (ödüllü reklam ya da şeker) veya tekrar dene. Can/enerji/bekleme YOK.
- ~~Hikâye: Çay ocağını onar~~ → **19:04 Serkan: onarım OLMAYACAK** (çok kredi). Yerine **Çay yolculuğu haritası** (aşağıda).
- **500 bölüm**, hepsi çözücüyle doğrulanır.
- Müzik ve efektler baştan yapılacak (mevcutlar beğenilmedi). Görseller Lokum kalitesinde yeniden yapılacak.

## Çekirdek oynanış
- Bardak sıralama (kapasite 4) korunur: üstteki aynı renkli blok dökülür; hedef boşsa ya da üstü aynı renkse.
- **Hamle sınırı** = çözücünün kısa çözümü (par) × katsayı. Katsayılar zorluk botuyla ayarlanır (hedef ilk deneme kazanma oranı: normal %80, zor %55, çok zor %38).
- Zorluk ritmi Lokum'daki gibi 12'lik dalga: 6. ve 9. bölüm zor, 12. bölüm çok zor.
- Bitiş kutlaması: kalan hamle kadar (en fazla 8) bardaktan buhar/ışıltı, her biri +5 şeker.
- Mevcut mekanikler korunur: buğulu (gizli) katman, demleme (Demli + Sıcak su → Tavşan kanı), şeker küpü, kapaklı bardak, sayaçlı (demlenen) kapak.
- Yeni mekanik adayları (500 bölüme yayılacak, sırası bölüm üretiminde kesinleşir):
  buzlu bardak (yanındaki iki bardak tamamlanınca çözülür) · çatlak bardak (sınırlı sayıda dökülebilir) ·
  ince bardak (kapasite 3) / sürahi (kapasite 6) · kilitli bardak + anahtar katmanı · semaver musluğu (her N hamlede bir katman verir) ·
  tepsi siparişi (belirli çaydan N bardak hazırla — ikincil hedef).

## Güçlendiriciler
- Bölüm içi: **Geri Al** (son dökmeyi geri alır, hamleyi iade eder), **+1 Boş Bardak**, **Süzgeç** (bir bardağın üst katmanını kenardaki tabağa alır), **İpucu**.
- Bölüm öncesi: **+3 hamle**, **Buğuyu sil** (gizli katmanlar açık başlar), **Boş bardakla başla**.
- Seri ödülü: art arda kazanılan bölümlerde sonraki bölüme küçük bir avantaj (en fazla 3).

## Meta: Çay yolculuğu haritası (Serkan 19:04)
- Bölümler Rize'den İstanbul'a giden bir yol üzerinde dizilir. 8 durak:
  Rize (40) · Trabzon (90) · Samsun (150) · Amasya (220) · Ankara (290) · Eskişehir (360) · Bursa (430) · İstanbul (500).
- Her durak = 1 harita görseli (o şehrin çay kültürü havasında). Durağa varınca: 600 şeker + her güçlendiriciden 1 + şehir kartı
  (Çay Defteri'ne o şehirden kısa, doğru bir çay bilgisi).
- Her 10 bölümde küçük kese: 60 şeker.
- Onarım sahnesi, yıldız sandığı ve unvanlar YOK (Serkan yalnız haritayı seçti).

## Ekonomi (para birimi: şeker — eski kayıtlarla uyumlu)
- Kazanma: normal 25 / zor 40 / çok zor 60 + 5 × kalan hamle (en fazla 8). Ödüllü reklamla ×2.
- Günün Çayı: 40. Günlük hediye: 30 günlük takvim (7., 14., 21. ve 30. gün büyük ödül).
- Harcama: +5 hamle 500 → 700 → 900 (aynı denemede), güçlendirici 3'lü paketleri 240–450,
  koleksiyon (bardak, tabak, masa, süs; yeni fiyatlar 1.000–5.000, sonradan eklenen ürünlerle).
- Simülasyon: `tools/ekonomi/sim2.py` (3 oyuncu tipi × 200 oyun). Sonuç (18.12, harita sürümü):
  harcayan oyuncu bakiyesi 600–1.400 arasında dolaşıyor (asla tıkanmıyor),
  cimri ve reklam izleyen oyuncu biriktiriyor (500. bölümde 16–26 bin) → koleksiyon fiyatları buna göre artırıldı. Son ayar, bölümler üretilip zorluk botu çalışınca yapılacak.

## Satın almalar (Lokum ile aynı yapı, fiyatlar koddaki gibi)
- `com.dsco.cayocagi.noads` Reklamları kaldır (MEVCUT ürün, korunur)
- Usta paketi (reklamsız + şeker + güçlendiriciler), 3 şeker paketi (küçük/orta/büyük). Ürün kimlikleri ve fiyatlar kod yazılırken kesinleşir.

## Kayıt uyumluluğu (yayındaki oyuncular)
- `level` korunur (oyuncu kaldığı bölüm numarasından devam eder; yeni 500'lük listede).
- Haritada geçtikleri durakların ödülleri bir kerede verilir.
- Eski şeker ×3 (eski ödüller ~10/bölümdü, yenisi ~25+).
- Sahip olunan koleksiyon ürünleri ve seçimler korunur; `noAds` korunur.

## Görsel ve ses
- Harita durakları (8), Çaycı Usta (5 ruh hali), ikonlar, koleksiyon, logo, uygulama ikonu: yapay zekâ ile (kredi harcar → her grup için önce maliyet + Serkan onayı).
  Tahmin (18.12): ~55 görsel + %25 tekrar ≈ 70 görsel × ~190 kredi ≈ 13.300 kredi (hesapta 83.707 kalmıştı).
- Sıvılar dökülürken hareket ettiği için kodla çizilmeye devam eder; cam, tabak, buhar, ışık yeniden yapılır.
- Müzik ve efektler baştan.

## Altyapı
- Bulut derlemesi: `.github/workflows/derle.yml` + `Editor/COCIBuild.cs` (WebGL önizleme / Android AAB / iOS Xcode).
  Unity lisansı GitHub gizli bilgilerinden (UNITY_USERNAME, UNITY_PASSWORD) — 18.12'de eklendi.
  18.12 ilk deneme başlamadı: GitHub Actions aylık ücretsiz hakkı dolmuştu (Lokum'un Mac derlemeleri). Hak yenilenince ya da harcama limiti konunca çalışır.
- iOS son adım: Codemagic (Lokum'daki gibi).
