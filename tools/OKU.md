# tools/ — üretim betikleri (Python 3)

Oyundaki tüm görseller, sesler ve bölümler bu betiklerle **koddan** üretildi (lisans riski yok).
Gerekenler: `pip install numpy scipy pillow matplotlib`. Fontlar: Poppins (Resources/Fonts), Lora (title için, Google Fonts'tan indirilir).
Betikler çıktıyı kendi klasörlerindeki `out/` ya da `out2/` klasörüne yazar; sonra ilgili dosya
`CayOcagi/Assets/CayOcagi/Resources/Art|Audio|Levels` içine kopyalanır.

| Dosya | Ne üretir |
|---|---|
| art/art.py | v1 görseller: arka plan (eski), UI şekilleri, ikonlar (ic_*), fx_*, eski bardak. `make_icons()` vb. |
| art/art2.py | **v2 bardak** (glass.png 440x880, glass_mask.png) ve **porselen tabak** (saucer.png 600x180). PPU 200. Bardak profili `_PT/_PR` kübik spline — DEĞİŞİRSE COGlass.cs içindeki `Prof` tablosu (65 örnek) yeniden üretilmeli. |
| art/preview2.py | Unity'deki sıvı çizimini taklit eden önizleme + `shade()` ışık fonksiyonu (COArt.LiquidBand ile aynı formül) + palet. |
| art/bg2.py | bg_garden.png (bahçe + bal rengi meşe masa; masa kenarı %36). |
| art/icon2.py | app_icon_1024.png (yeşil zemin, tavşan kanı çay). |
| art/wing.py / hero.py | win_glass.png (kazanma rozeti), hero_glass.png (ana sayfa büyük çay). |
| art/home2.py | home_title.png (Lora Bold altın), home_divider.png, fx_glow.png. |
| art/ui2.py | ui_btn, ui_btn_circle, ui_ring, ui_card, ui_card_border, ui_pill_border (3B butonlar/kartlar, gri tonlu → koddan renklenir). |
| art/sugar.py | ic_sugar.png (şeker küpü). |
| audio/sfx2.py | **v2 sesler** (`python3 sfx2.py sfx`), **müzik** (`music`, 45.7 sn döngü), `make_ambience()` (bahçe sesi, zil gibi tonal ses YOK). |
| audio/sfx.py | v1 sesler (artık kullanılmıyor, referans). |
| levels/puzzle.py | Kurallar + DFS çözücü + zorluk ölçüsü. |
| levels/gen_levels.py | 150 bölüm üretir (çözülebilirlik doğrulanmış). |
| levels/convert_levels.py | levels.json → Unity biçimi (Bölüm 1 öğretici için sabit). |
