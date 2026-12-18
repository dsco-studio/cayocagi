"""WebGL index.html'ine dikey (telefon oranli) tam ekran stili ekler. python3 webgl_tam_ekran.py <index.html>"""
import sys
p = sys.argv[1]; s = open(p, encoding="utf-8").read()
CSS = """<style id="co-tam-ekran">
html,body{margin:0;height:100%;background:#2a1a10;overflow:hidden}
#unity-container{position:fixed!important;top:0!important;left:50%!important;transform:translateX(-50%)!important;
  width:min(100vw,calc(100vh * 0.4615))!important;height:100vh!important}
#unity-canvas{width:100%!important;height:100%!important;background:#2a1a10}
#unity-footer{display:none!important}
</style>
"""
if "co-tam-ekran" not in s:
    s = s.replace("</head>", CSS + "</head>", 1)
s = s.replace('<title>Unity Web Player | Cay Ocagi</title>', '<title>Çay Ocağı</title>')
open(p, "w", encoding="utf-8").write(s)
print("tam ekran stili eklendi:", p)
