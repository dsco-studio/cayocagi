# Reklam araçları (Aralık 2026)
- `sablon.html` + `varlik/` → `python3 yap.py` → `cikti/<tr|en>/<genel|mraid|google|meta>/index.html` (+ Google zip).
  Tek dosyalık oynanabilir reklam (HTML5 canvas): 2 bölüm (3 bardak rehberli, 5 bardak), bitiş kartı, App Store bağlantısı.
  Mağaza açma sırası: FbPlayableAd → ExitApi (Google) → playableSDK (TikTok) → dapi (ironSource) → mraid.open → window.open.
  `?video=1&lvl=1` : video kaydı modu (üst çubuk/ses düğmesi/balon gizli, sesler konsola `VSES|...`).
- `node kayit_pl.js <index.html> <klasör> <lvl> <sn>` : oynanabiliri sanal saatle 30 fps kare kare kaydeder (rehber eli ile otomatik oynar).
- `python3 reklam_video.py <dil> <kare_klasörü> <oyun_sessiz.mp4|-> <oyun_sesler.txt|-> <çıkış>` : 9:16 + 4:5 + 1:1 reklam videosu
  (kanca yazıları + oyun kesitleri [VSAHNE işaretleri] + bitiş kartı, müzik + efektler).
- DİKKAT: `varlik/mask.png` RGBA olmalı (saydamlık = bardak içi). Gri tonlu kaydedilirse sıvı dikdörtgen görünür.
