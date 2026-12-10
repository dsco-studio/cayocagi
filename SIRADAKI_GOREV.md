# Sıradaki görev: v1 geliştirmeleri (1–8) — ✅ TAMAMLANDI (Hesap B, 7 Aralık 2026 19:05)

> Ayrıntılar ve kararlar: `PROJE_DURUMU.md` → değişiklik günlüğü. Kapaklı bardakta anahtar renk kapağın **boncuğunda** gösterilir (gerekçe günlükte).

> Hazırlayan: Hesap A · 7 Aralık 2026 18:08. Bu görev bitince `PROJE_DURUMU.md` güncellenir, bu dosyadaki maddeler işaretlenir.
> Hepsi Unity'de derlenip Play modunda test edilecek (Console 0 hata). Her madde bitince günlüğe yaz.
> Görsel/ses gerekiyorsa `tools/` betikleriyle koddan üret (lisans riski yok), stil mevcut oyunla aynı olsun
> (krem/altın/çay kırmızısı, Poppins + başlıklarda Lora, 3B butonlar `COUI.Btn`, altın çerçeveli kartlar `COUI.Card`).

## ✅ 1. Günlük çay (günlük bulmaca + seri)
- Ana sayfada "Günlük Çay" butonu (Oyna'nın üstünde/yanında, takvim/fincan ikonu, bugünkü durum: "Hazır" / "Tamamlandı ✓").
- Her gün tarihe göre deterministik bir bulmaca: 31–150 havuzundan tarih tohumlu seçim + renk karıştırma (COLevels.Get usta modu mantığı gibi).
- Ödül: 25 şeker + seri bonusu (gün sayısı × 5, en fazla +50). Seri bir gün kaçırılınca sıfırlanır.
- COSave: dailyLastDate (yyyyMMdd), dailyStreak, dailyBest. Günlük bulmaca ilerlemeyi (COSave.level) değiştirmez.
- Kazanınca özel pencere: "Günün çayı demlendi!" + seri göstergesi (alev yerine buhar/çay ikonları).

## ✅ 2. Koleksiyon: "Çay Ocağım" (şeker harcama alanı)
- Ana sayfada "Koleksiyon" butonu → kaydırılabilir panel: bardak stilleri, tabaklar, masa örtüleri/zeminler.
- Her 10 bölümde bir ürün kilidi açılır (bölüm şartı), şekerle satın alınır (örn. 150–600 şeker), seçilir.
- Örnek içerik (en az 4 bardak, 4 tabak, 3 masa):
  - Bardak: Klasik ince belli (varsayılan), altın yaldızlı ağızlı, desenli (kakmalı), buzlu cam.
  - Tabak: kırmızı kenarlı (varsayılan), lacivert-altın, yeşil İznik desenli, gümüş.
  - Masa: bal rengi meşe (varsayılan), ceviz, mozaik taş masa.
- Yeni görseller `tools/art/art2.py` mantığıyla üretilir; bardak varyantlarının iç profili AYNI kalmalı (COGlass.Prof ile uyumlu). Sadece cam süsü/rengi değişir.
- COSave: owned (liste), selectedGlass/Saucer/Table. COArt seçili varyantı yükler.

## ✅ 3. Yıldız sistemi
- Bölüm sonunda 1–3 yıldız: `par` (çözücü hamle sayısı) ile kıyas — ≤ par+2: 3★, ≤ par×1.5: 2★, diğer: 1★. Geri alma/ipucu/+bardak kullanımı en fazla 2★.
- COWin'de yıldızlar tek tek dolarak gelir (ses + parıltı). COSave'de bölüm başına en iyi yıldız (string/bitset).
- Ana sayfada toplam yıldız sayısı; koleksiyonda bazı ürünlerin şartı yıldız olabilir.

## ✅ 4. Kombo ve "Ustalık!" geri bildirimi
- Art arda (4 sn içinde) bardak tamamlanınca ekranda büyüyüp sönen yazı: 2'de "Güzel!", 3'te "Harika!", 4+'ta "Ustalık!" + buhar patlaması + hafif ekran sarsıntısı.
- Mevcut `completeCombo` sayacı (COBoard.OnGlassDone) kullanılır.

## ✅ 5. Bölüm geçiş animasyonu
- Kazanma penceresinde "Sonraki bölüm" → bardaklar sırayla buhar çıkararak yukarı kalkıp kaybolur, yeni bölümün bardakları düşerek gelir; aralarında kısa "çay doldurma" efekti (demlik silüeti ya da akıntı). 1 sn'yi geçmesin.

## ✅ 6. Yeni mekanikler (Bölüm 60 ve 100 civarı)
- **Şekerli çay (Bölüm 61+):** "Şeker küpü" katmanı (beyaz, küp simgeli). Üstüne sıcak çay dökülünce erir ve kaybolur (1 birim yer açılır); sıvıyı taşımaz. Kurallar CORules + `tools/levels/puzzle.py` çözücüsüne birlikte eklenmeli.
- **Kapaklı bardak (Bölüm 101+):** Bardağın ağzında kapak; kapak, o bardağın altındaki renkle aynı renkte bir bardak tamamlanınca açılır. Kapalıyken dökülemez/alınamaz.
- Her mekanik için tanıtım kartı (COIntroCard), çözücü güncellemesi (C# COSolver + Python), bölümler yeniden üretilip DOĞRULANMALI (`gen_levels.py`, `convert_levels.py`). Mevcut 1–60 bölümler aynı kalsın.

## ✅ 7. Bahçe canlılığı
- Arka plandaki ip lambalar hafifçe sallanıp parıldasın (ayrı katman sprite'lar ya da bg'den ayrılmış lamba katmanı), ara sıra süzülen 1–2 yaprak (yavaş, dikkat dağıtmayan), ana sayfada ve oyunda.

## ✅ 8. İkinci müzik parçası
- `tools/audio/sfx2.py` içindeki `make_music()` örnek alınarak farklı tempo/akorlu ikinci parça (örn. Hicaz yerine Rast/Uşşak havası, ney benzeri üflemeli tını). Parçalar sırayla çalsın (COAudio). Zil/telefon gibi tiz tekrarlı tonlardan kaçın.

## Bittiğinde (yapıldı)
- PROJE_DURUMU.md: tamamlananlar, mimari tablo (yeni dosyalar), ekonomi, günlük.
- Sonraki büyük adım: iOS derleme hattı (PROJE_DURUMU.md → "iOS yayın").
