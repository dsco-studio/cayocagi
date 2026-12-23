# Bütün oyunların reklam görselleri ve videoları (23 Ara 2026)

- `kurgu.py`: ham oyun kaydından reklam videosu kurar (kanca yazısı, soru, bitiş kartı; 9x16, 16x9, 1x1, 4x5; tr/en). Çıktılar: bu deponun `videolar` dalı, `<cay|hali|lokum|uu|vz|pati>_<tr|en>_<boy>.mp4`.
- `lokum/temizle.py` + `lokum/tam.py`: Lokum'un eski tanıtım videosundaki gömülü yazıları siler, müziğini çıkarıp yalnız efekt izini bırakır (ham kayıt yok, bulutta Lokum derlenemiyor).
- `reklam.py` + `oyunlar.py`: durağan reklam görselleri. `python3 reklam.py <oyun> tr,en` → 5 fikir × 4 ölçü (1200×628, 1200×1200, 1200×1500, 1080×1920). Çıktılar: `reklam-gorselleri` dalı.
- Kaynak ekranlar bulutta `/home/claude/gece/<klasör>/<dil>_<ekran>.jpg` (ekran turu çıktısı). Klasör yoksa ilgili oyunun `ekran` hedefi yeniden koşulur.
- Yazılar `oyunlar.py` içindeki `yazi` sözlüğünde. Mağaza kuralı: "Candy", "Crush", "Saga" yok.
