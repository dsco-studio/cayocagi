"""Cay Ocagi oynanabilir reklam: sablon.html + varlik/ -> cikti/<dil>/<ag>/index.html (+ zip)
python3 yap.py"""
import base64, json, os, zipfile, pathlib

KOK = pathlib.Path(__file__).parent
V = KOK / "varlik"
CIK = KOK / "cikti"

TEXTS = {
    "tr": dict(sort="Çayları renklerine göre ayır!", yourTurn="Sıra sende!", yourTurnShort="Şimdi sen dene!",
               great="Harika!", master="Usta oldun!", install="İNDİR", cta="HEMEN İNDİR",
               endWin="Çaycılığın harika!", endFail="Az kaldı! Oyunda dene!",
               endSub="Rize'den İstanbul'a yüzlerce bölüm seni bekliyor"),
    "en": dict(sort="Sort the tea by color!", yourTurn="Your turn!", yourTurnShort="Now you try!",
               great="Great!", master="Tea master!", install="INSTALL", cta="PLAY NOW",
               endWin="You're a natural!", endFail="So close! Try the full game!",
               endSub="Hundreds of levels from Rize to Istanbul"),
}

IMGS = {"bg": "bg.jpg", "glass": "glass.png", "mask": "mask.png", "saucer": "saucer.png", "logo": "logo.png",
        "usta_cheer": "usta_cheer.png", "usta_talk": "usta_talk.png", "usta_proud": "usta_proud.png",
        "icon": "icon.jpg", "steam": "steam.png"}
SNDS = ["sfx_select", "sfx_pour_short", "sfx_complete", "sfx_star", "sfx_drop", "sfx_error", "mus"]


def uri(p, mime):
    return f"data:{mime};base64," + base64.b64encode(p.read_bytes()).decode()


def build(lang, ag):
    s = (KOK / "sablon.html").read_text(encoding="utf-8")
    imgs = {k: uri(V / f, "image/jpeg" if f.endswith(".jpg") else "image/png") for k, f in IMGS.items()}
    snds = {k: uri(V / f"{k}.mp3", "audio/mpeg") for k in SNDS}
    head = ""
    if ag == "google":
        head = ('<meta name="ad.size" content="width=320,height=480">\n'
                '<meta name="ad.orientation" content="portrait">\n'
                '<script type="text/javascript" src="https://tpc.googlesyndication.com/pagead/gadgets/html5/api/exitapi.js"></script>')
    elif ag == "mraid":
        head = '<script src="mraid.js"></script>'
    s = (s.replace("__LANG__", lang).replace("__HEAD__", head)
          .replace("__TEXTS__", json.dumps(TEXTS[lang], ensure_ascii=False))
          .replace("__ANDROID_URL__", "").replace("__FONT__", uri(V / "baloo.woff2", "font/woff2"))
          .replace("__IMAGES__", json.dumps(imgs)).replace("__SOUNDS__", json.dumps(snds)))
    d = CIK / lang / ag
    d.mkdir(parents=True, exist_ok=True)
    (d / "index.html").write_text(s, encoding="utf-8")
    if ag in ("google", "tiktok"):
        with zipfile.ZipFile(CIK / f"cayocagi_oynanabilir_{lang}_{ag}.zip", "w", zipfile.ZIP_DEFLATED) as z:
            z.write(d / "index.html", "index.html")
            if ag == "tiktok":
                z.writestr("config.json", json.dumps({"playable_orientation": 1, "playable_languages": [lang]}))
    return d / "index.html"


for lang in TEXTS:
    for ag in ("genel", "mraid", "google", "meta"):
        p = build(lang, ag)
        print(p, round(p.stat().st_size / 1024), "KB")
