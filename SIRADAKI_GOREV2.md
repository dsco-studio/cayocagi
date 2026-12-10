# Sıradaki görev 2: v1.2 geliştirmeleri (kullanıcı onayı 7 Ara 20:13)

> Hazırlayan: Hesap A. Her madde bitince `PROJE_DURUMU.md` günlüğüne yaz ve buradaki kutuyu işaretle.
> Kurallar CLAUDE.md'de. Stil: krem/altın/çay kırmızısı, 3B butonlar, altın çerçeveli kartlar, Lora başlık + Poppins.
> **DURUM (7 Ara 20:50, Hesap A): 9 maddenin hepsi yapıldı, derlendi (0 hata), editörde test edildi.** Ayrıntı PROJE_DURUMU.md günlüğünde.
> Mağaza ekran görüntüleri ve App Store metinleri (A grubu) bu listede YOK, sonra yapılacak.

- [x] **11 İpucu doğrulama** — ipucu → hedefe dokun → çay gerçekten gösterilen bardağa dökülüyor mu (editörde test).
- [x] **9 Hareketi azalt** — Ayarlar'da anahtar (COSave.reduceMotion). Açıkken: kamera sarsıntısı yok, konfeti/patlama azaltılmış, kombo yazısı sade, geçişler kısa, ana sayfa buharı/ışık nabzı yumuşak. iOS sistem ayarı (UIAccessibilityIsReduceMotionEnabled) ilk açılışta varsayılan olarak okunabilir.
- [x] **10 Pil tasarrufu** — oyun alanında 60 fps; ana sayfa/menü/pencere açıkken ve 20 sn dokunulmazsa 30 fps; arka plana alınca ses/müzik durur.
- [x] **3 Günün Çayı paylaşımı** — CODailyWin'de "Paylaş" butonu: metin ("Çay Ocağı · 7 Aralık · ⭐⭐⭐ · 14 hamle · 🔥5 gün" + uygulama linki yeri) + oluşturulan küçük görsel (sonuç kartı PNG). iOS'ta UIActivityViewController (Plugins/iOS .mm), editörde panoya kopyala + Console. Metin TR/EN.
- [x] **4 Game Center** — giriş (Social.localUser.Authenticate, iOS'ta GameKit), skor tabloları: toplam yıldız, Günün Çayı serisi; 14 rozet → Game Center başarımları (ID tablosu dokümana). Giriş yoksa oyun sessizce devam eder. Apple tarafında App Store Connect'e leaderboard/achievement ID'leri girilecek → listeyi PROJE_DURUMU'na yaz.
- [x] **8 İstatistikler** — Rozetler penceresinin yanına/ayarlara "İstatistikler": demlenen bardak sayısı, oynanan bölüm, toplam hamle, en uzun Günün Çayı serisi, 3★ bölüm sayısı, kullanılan ipucu, harcanan şeker, oyun süresi. COSave'e sayaçlar.
- [x] **6 Çay Defteri** — her 10 bölümde bir (15 kart) kısa çay kültürü kartı (TR/EN, 2–3 cümle, doğru bilgi; uydurma tarih/rakam yok): ince belli bardak, Rize çayı, tavşan kanı, demlik-çaydanlık, semaver, çay ocağı kültürü, ıhlamur, adaçayı, kuşburnu, sahlep, şeker küpü, çay bahçeleri, Karadeniz hasadı (Mayıs–Ekim), çay tabağı, misafire çay ikramı. Açılınca bildirim + "Çay Defteri" penceresi (kitap görünümü, kilitli kartlar silik). Rozetlerle bağlanabilir.
- [x] **5 Almanca + Azerbaycan Türkçesi** — COLoc'a DE ve AZ (dil seçimi döngü: Türkçe → English → Deutsch → Azərbaycanca). Sistem dili ilk açılışta. Tüm metinler (Çay Defteri dahil). Uzun Almanca metinler taşmamalı (iPhone + iPad ekran kontrolü). Gizlilik/destek sayfalarına DE/AZ opsiyonel.
- [x] **7 Çaycı karakteri** — özgün karakter "Çaycı Usta" (bıyıklı, yelekli, elinde tepsi; marka/tanınmış karakter benzetmesi yok). Koddan üretilen düz/yumuşak gölgeli çizim (tools/art), 4–5 ifade (gülümse, göz kırp, şaşır, alkış, çay sun). Kullanım: öğretici balonunda, kazanma penceresinde kısa söz ("Eline sağlık!", "Usta işi!"), Günün Çayı kartında, tanıtım kartlarında. Ana sayfayı kalabalıklaştırma.
