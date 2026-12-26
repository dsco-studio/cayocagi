# Bütün oyunların reklam görselleri ve videoları (23 Ara 2026)

- `kurgu.py`: ham oyun kaydından reklam videosu kurar (kanca yazısı, soru, bitiş kartı; 9x16, 16x9, 1x1, 4x5; tr/en). Çıktılar: bu deponun `videolar` dalı, `<cay|hali|lokum|uu|vz|pati>_<tr|en>_<boy>.mp4`.
- `lokum/temizle.py` + `lokum/tam.py`: Lokum'un eski tanıtım videosundaki gömülü yazıları siler, müziğini çıkarıp yalnız efekt izini bırakır (ham kayıt yok, bulutta Lokum derlenemiyor).
- `reklam.py` + `oyunlar.py`: durağan reklam görselleri. `python3 reklam.py <oyun> tr,en` → 5 fikir × 4 ölçü (1200×628, 1200×1200, 1200×1500, 1080×1920). Çıktılar: `reklam-gorselleri` dalı.
- Kaynak ekranlar bulutta `/home/claude/gece/<klasör>/<dil>_<ekran>.jpg` (ekran turu çıktısı). Klasör yoksa ilgili oyunun `ekran` hedefi yeniden koşulur.
- Yazılar `oyunlar.py` içindeki `yazi` sözlüğünde. Mağaza kuralı: "Candy", "Crush", "Saga" yok.
- `hali3.py` + `hali3_video.py` (25 Ara 2026): Pırıl Halı **3.0 (3B)** reklam görselleri ve videoları. Kaynak kareler 3.0 mağaza çekiminden (`m3/ham/hali`) ve 3.0 ham videosundan (`m3/k/hali-video-<dil>/sessiz_<dil>.mp4`; önce/sonra 0,80 ve 9,75 sn, çamur 12,30, köpük 7,15). `python3 hali3.py tr` → 6 fikir × 3 ölçü; `python3 hali3_video.py tr 9x16|1x1|4x5 cikis.mp4`. Google Ads Android kampanyasında (24665563356) kullanılıyor.
- `cay3.py` + `cay3_video.py` (26 Ara 2026): Çay Ocağı **3.0 (3B)** reklam görselleri ve videoları. Kaynak: `m3/ham/cay` (3.0 mağaza kareleri) ve `m3/k/cay-video-<dil>`. `python3 cay3.py tr` → 6 fikir × 3 ölçü; `python3 cay3_video.py tr 9x16|4x5|1x1 cikis.mp4`. Görseller sitede `basin/cay/`. Google Ads Android kampanyasında kullanılıyor.
