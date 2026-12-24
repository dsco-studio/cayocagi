# Çay Ocağı — Claude için çalışma talimatı

> Bu dosyayı **her oturumun başında oku**. Güncel iş: `SIRADAKI_GOREV4.md` (Google Play v2; iOS App Store incelemesinde). Projenin güncel durumu, yapılacaklar ve değişiklik
> geçmişi `PROJE_DURUMU.md` dosyasında. Bu klasör (`C:\Cay Ocagi`) iki farklı Claude hesabından
> sırayla kullanılıyor; kesintisiz devam edebilmek için aşağıdaki kurallar zorunlu.

## Zorunlu kurallar
1. **Kullanıcıyla her zaman Türkçe konuş.** (Serkan Karahan, D&S Co.)
2. **Her değişiklikten sonra `PROJE_DURUMU.md` güncellenir:**
   - "Değişiklik günlüğü" bölümünün **en üstüne** tarih-saat + hangi hesap/oturum + ne yapıldı + hangi dosyalar.
   - "Yapılacaklar" listesinde biteni işaretle, yeni çıkanı ekle.
   - Mimari/karar değiştiyse ilgili bölümü de düzelt.
   - Günlük kısa ama eksiksiz olsun: bir sonraki Claude sadece bu dosyayı okuyarak devam edebilmeli.
3. **Dokunma:** `C:\Dedemin Deposu` (kullanıcının kendi oyunu, sadece referans olarak okunabilir).
   Nazar uygulaması (`C:\Users\Serkan\Desktop\nazar`) **donduruldu**, üzerinde çalışma.
   Sitedeki Dedemin Deposu sayfalarına (`privacy.html`, `index.html`) izin almadan dokunma.
4. Yayıncı yok, kendimiz yayınlıyoruz. **v1.3'ten itibaren reklam (AdMob: ödüllü + geçiş, banner yok) ve tek satın alma ("Reklamları kaldır") VAR**; analiz yok. Mağaza gizlilik beyanları artık "Veri toplanmaz" değil (AdMob verisi). Reklam kimlikleri `Scripts/Systems/COAds.cs` başında; şu an Google TEST kimlikleri.
5. Büyük karar/harcama gerektiren adımları (Apple, ücretli servis, mağaza gönderimi) kullanıcıya sormadan yapma.

## Klasörler
- `C:\Cay Ocagi\CayOcagi` — Unity 6000.6.12f1 projesi (Universal 2D/URP, yeni Input System).
- `C:\Cay Ocagi\CayOcagi\Assets\CayOcagi` — oyunun tamamı (Scripts, Editor, Plugins/iOS, Resources).
- `C:\Cay Ocagi\tools` — görsel/ses/bölüm üretim betikleri (Python). Bkz. `tools/OKU.md`.
- `C:\Cay Ocagi\site\cayocagi` — gizlilik + destek sayfalarının yedeği.
- `C:\Users\Serkan\Desktop\DSCo_Site\dsco-studio.github.io` — GitHub Pages deposu (kullanıcı push eder).
- `C:\Cay Ocagi\CayOcagi\Screenshots` — editörde Ctrl+Shift+K ile alınan ekran görüntüleri (Assets dışında).

## Unity'de nasıl çalışılır / test edilir
- Sahne kurulumu yok: `COApp` `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` ile her şeyi koddan kurar.
  SampleScene (Main Camera + Global Light 2D) build listesinde kalmalı.
- Dosya değişince editörde **Ctrl+R** (yenile/derle), sonra **Ctrl+P** (Play). Bilgisayar yavaş: derleme ~45-60 sn.
- Game görünümü: "iPhone 1080x2340" (ve "iPad 1536x2048") özel çözünürlükleri ekli.
- Editör menüsü **Çay Ocağı**: Proje ayarlarını uygula / Ekran görüntüsü al (Ctrl+Shift+K) / İlerlemeyi sıfırla.
- Yalnızca editörde çalışan test kısayolları (önce oyun ekranına tıkla):
  F1 +100 şeker · F2 bölümü anında kazan · F4 Bölüm 100 · F5 sonraki bölüm · F6 Bölüm 16 (buğu) ·
  F7 Bölüm 31 (demleme) · F3 Bölüm 151 (Usta) · F9 kilitli test durumu · N reklamsız bayrağı aç/kapat · F8 sahnedeki sprite'ların dökümünü `Screenshots/dump.txt`'e yazar.
  (Hesap B) PageUp Bölüm 61 (şeker) · PageDown Bölüm 101 (kapak) · End çözücü bölümü kendisi oynar ·
  F10 günün çayını yeniden oynanabilir yap · F11 "dün oynandı, 6 gün seri" · F12 kombo yazıları ·
  Home sıradaki müzik · C şeker/kapak/sayaç yönlendirmesi.
  (Hesap A v1.2) T Bölüm 126 (demlenen bardak) · Y bilinen test kaydını geri yükle (Bölüm 107).
  DİKKAT: F3–F7, PageUp/Down, T kısayolları KAYITLI bölümü değiştirir; test bitince Y ile ya da F4 + F5'lerle geri al.
  Shift'li kısayollar bilgisayar kontrolüyle algılanmıyor; tek tuş kullan. Ekran görüntüsü adı saniyeye göre: aynı saniyede ikinci çekim üzerine yazar.
- Menü **Çay Ocağı → Bölümleri doğrula (C# çözücü)**: 150 bölüm + 40 Usta + 60 günün çayını C# kurallarıyla çözer (Console'a sonuç).
- Console'u kontrol et: 0 hata olmalı.
- **Dosya yazmadan / Ctrl+R'den ÖNCE Play'i kapat.** Play içinde derleme statikleri sıfırlar (COSave.Loaded koruması var ama yine de yapma).
- Unity Hub penceresi her derlemeden sonra öne gelebiliyor: önce `open_application Unity`, gerekirse Hub'ı küçült.

## Kod kuralları ve bilinen tuzaklar (önemli!)
- C# derleyici yok → değişiklikleri Unity'de derleyip Console'dan doğrula.
- `COUI` içindeki fabrika metodları `Img/Txt/Btn` adını kullanır (metod adı `Image/Text/Button` olursa tip adıyla çakışır).
- **SpriteMask içindeki yarı saydam sprite'lar opak çiziliyor** (URP 2D). Maskeli olanlar (sıvı katmanları,
  ayırıcı çizgiler) OPAK olmalı. Yarı saydam şeyler (yüzey elipsi, "?" buğu işareti, renk körü simgeleri) maskesiz çizilir.
- `Sprite.Create` ile 1 piksel yüksekliğinde doku kullanırken `SpriteMeshType.FullRect` şart (Tight mesh daralıyor).
- Bardak sprite'ları 200 PPU (glass, glass_mask, saucer). `COGlass` sabitleri: LiquidBottom -1.76, LiquidTop 1.612,
  RimY 2.02, LipRight (0.98, 2.0). `InnerRadius()` → `Prof[]` tablosu art2.py profilinden üretilir; profil değişirse tablo da değişmeli.
- Her bardak kendi `SortingGroup`'unda (maske sadece kendi sıvısını keser). Kaldırılan bardak 400 sırasına çıkar.
- Sıvı katmanları `COArt.LiquidBand` (opak yatay ışık dokusu, x ölçeği = o yükseklikteki iç yarıçap).
- Eğik bardakta sıvı: `SetTilt` → sıvı kökü dünyaya hizalanır, her katman seviyesi **eşit alan** ile hesaplanır
  (AreaBelow / LevelForArea). Dökme açısı `COGlass.PourAngle(area)` ile sıvının ağıza ulaştığı açı.
- `COAnim.Punch` ardışık çağrılarda dinlenme ölçeğini saklar (önceden ölçek birikip şeker sayacı büyüyordu).
- Iş akışı (bu ortamda): bulutta dosya üret → `/mnt/user-data/outputs` → device_commit_files ile cihaza yaz.
  Cihazda silme izni yok: `tar x` var olan dosyanın üstüne yazamaz → tar'ı geçici klasöre aç, `cat kaynak > hedef` ile yerinde yaz.
- Bölüm üretimi (Hesap B): `tools/levels/gen_levels2.py` (1–60 korunur, 61–150 yeni mekaniklerle) → `par.py` (kısa par) → `verify.py` → `convert_levels.py`.
- Unity doğrusal renk uzayında yarı saydam UI katmanları (cam) altındakini soluk gösterir: cam+sıvı gibi katmanları Python'da önceden birleştir.
  Ekran kontrolü için computer-use (Unity, File Explorer izinleri), görüntüyü Screenshots'tan alıp incele.
- iOS: `Plugins/iOS/COHaptics.mm` (titreşim), `Editor/COEditor.cs` içinde `#if UNITY_IOS` post-build
  (ITSAppUsesNonExemptEncryption=false, CFBundleDisplayName "Çay Ocağı").
- `Resources/CO_SpriteUnlit.mat` derlemede Sprite-Unlit shader'ının dahil olmasını sağlar, silme.
- **Metinler (v1.2): `COLoc.cs` ÜRETİLMİŞ dosya, elle düzenleme.** 4 dil (tr, en, de, az). Yeni/değişen metin →
  `tools/loc/loc_de_az.py` (`NEW` sözlüğüne 4 dilli; eski anahtarların DE/AZ'ı `DE_AZ`'da) → 
  `python tools/loc/gen_coloc.py <COLoc.cs> <COLoc.cs>` (eski dosyadaki TR/EN'i okuyup yeniden yazar). Büyük harf için `COLoc.Turkic` (TR+AZ).
- Çaycı Usta görselleri `tools/art/usta.py` (5 ruh hali, 512px) → `Resources/Art/usta_*.png`; UI'da `COUsta.Portrait(parent, mood, size)`.
- Platform köprüsü `Systems/COPlatform.cs` + `Plugins/iOS/COPlatform.mm`: Hareketi Azalt, paylaşım sayfası, Game Center. Game Center kimlikleri PROJE_DURUMU günlüğünde (20:30 kaydı).

- Gizli dosyalar `C:\Cay Ocagi\gizli\` (imzalama anahtarı + şifre). Asla paylaşma/commit etme; COBuild.cs şifreyi oradan okur ve proje ayarlarına kaydetmez.

## 2.0 notları (bulut oturumu, Aralık 2026)
- Tasarım: `TASARIM_2.md` (hamle sınırı, 500 bölüm, Rize→İstanbul çay yolculuğu, Çarşı, hediye takvimi; ONARIM YOK).
- 2.0 metinleri `Core/COLoc2.cs` içinde ELLE yazılır (4 dil); `COLoc2.T/F` bulamazsa `COLoc.T`'ye düşer. `COLoc.cs` hâlâ üretilmiş dosya.
- Bulutta Unity'siz tip denetimi: `/home/claude/unityref/derle_kontrol.sh <Assets> <ios|android|webgl|editor>` (bulut ortamı sıfırlanırsa referans DLL'leri yeniden kopyalamak gerekir).
- Renkli (AI) ikonlar `COArt.IsColorIcon` ile boyanmadan çizilir; görsel yerleştirme `tools/art2/yerlestir.py` (kaynaklar bulutta `/home/claude/cay_art`).
- Bölümler: `tools/levels/gen_levels4.py gen a b` → `merge` → `limits` → `verify.py levels4.json` → `convert_levels.py` (alan `m` = hamle sınırı).
- Yeni IAP kimlikleri: `com.dsco.cayocagi.master` (kalıcı), `sugar_small/medium/large` (tüketilir) — mağazalarda açılmalı.
- Bulut derlemesi: `gh api -X POST repos/dsco-studio/cayocagi/actions/workflows/derle.yml/dispatches -f ref=main -f 'inputs[hedef]=webgl'`; durumu `.../actions/workflows/derle.yml/runs` ile izle (genel runs listesinde GitHub Pages çalışmaları da var, karışır). WebGL önizleme: https://dsco-studio.github.io/cayocagi/onizleme/ (kök artık oyun tanıtım sayfası + gizlilik/destek, kaynak `tools/ci/site/`; `?tasma=1` = yazı taşması turu, sonuç tarayıcı konsolunda).
- Ekonomi/zorluk araçları ve rakamlar: `tools/ekonomi/OKU.txt`.

## 3.0 notları (dal `v3`, Aralık 2026)
- Oyun artık 3B: bardak/raf/müşteri kodu `Scripts/Gor` + `Game/COGlass.cs`. Yukarıdaki SpriteMask / 200 PPU / SortingGroup tuzakları 2.x içindir.
- `Resources/Shader/CO*.shader` ve `Resources/Model/*.bytes` ÜRETİLMİŞ dosyalardır: kaynak `tools/art3` (`gl/*.glsl`, `dukkan.py`, `kisi.py`, `dekor.py`), çevirici `cevir_cay.py`. Elle düzenleme.
- Özel bölümler "Sıra Bende!": `tools/levels/sira/derle.sh` → `dotnet out/sira.dll levels.json siparis.json 50`.
- Deneme: `?test=1` + `tools/ci/kare.js`; ayrıntı PROJE_DURUMU 24 Ara 06:00 kaydı.
