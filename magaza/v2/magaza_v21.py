"""Cay Ocagi 2.1 magaza gorselleri: ilk kare oyun ani, 'Haftanin Siparisi' karesi, 8 dil. Cizim kodu magaza_v2.py'den.
python3 magaza_v21.py <ekran_turu_klasoru> <cikti_klasoru> [diller] [ipad]   (ekranlar: ?adim=magaza turu; son soz "ipad" ise yalniz iPad (ipad_) + Google Play tablet (tab_) boylari, ekranlar &boyut=1032x1376 turundan)"""
import sys, magaza_v2 as M
M.SCENES[:] = [("magaza_oyun1", "map_1", "usta_cheer", -4, "R"), ("magaza_oyun2", "map_2", "usta_think", 4, "L"), ("magaza_yolculuk", "map_3", "usta_smile", -4, "R"),
               ("magaza_siparis", "map_4", "usta_talk", 4, "L"), ("magaza_kazan", "map_5", "usta_proud", -4, "R"), ("magaza_koleksiyon", "map_6", "usta_wink", 4, "L"), ("magaza_hediye", "map_7", "usta_cheer", -4, "R")]
M.CAP = {
 "tr": [("Çayları sırala,", "ustalığını göster!"), ("Buğu, kapak, kesme şeker:", "hep yeni sürprizler"), ("Rize'den İstanbul'a", "çay yolculuğu"), ("Haftanın Siparişi:", "büyük ikramı kap!"), ("Yıldızları topla,", "ödülleri kap!"), ("Çay ocağını", "kendin süsle"), ("Her gün", "yeni bir hediye")],
 "en": [("Sort the tea,", "show your skill!"), ("Steam, lids, sugar cubes:", "always a new surprise"), ("A tea journey", "from Rize to Istanbul"), ("Orders of the Week:", "earn a big treat!"), ("Collect stars,", "grab the rewards!"), ("Decorate your", "own tea house"), ("A new gift", "every day")],
 "de": [("Sortiere den Tee,", "zeig dein Können!"), ("Dampf, Deckel, Zucker:", "immer neue Überraschungen"), ("Eine Teereise von", "Rize nach Istanbul"), ("Bestellung der Woche:", "hol dir die Belohnung!"), ("Sammle Sterne,", "hol dir Belohnungen!"), ("Gestalte dein", "eigenes Teehaus"), ("Jeden Tag", "ein neues Geschenk")],
 "az": [("Çayları sırala,", "ustalığını göstər!"), ("Buğu, qapaq, qənd:", "hər dəfə yeni sürpriz"), ("Rizədən İstanbula", "çay səyahəti"), ("Həftənin Sifarişi:", "böyük mükafatı qap!"), ("Ulduzları topla,", "mükafatları qap!"), ("Çay ocağını", "özün bəzə"), ("Hər gün", "yeni hədiyyə")],
 "es": [("¡Ordena los tés", "y demuestra tu arte!"), ("Vapor, tapas, azúcar:", "siempre una sorpresa"), ("Un viaje del té", "de Rize a Estambul"), ("Pedido de la semana:", "¡llévate el gran premio!"), ("¡Reúne estrellas", "y gana premios!"), ("Decora tu propia", "casa de té"), ("Un regalo nuevo", "cada día")],
 "fr": [("Triez les thés,", "montrez votre talent !"), ("Buée, couvercles, sucre :", "toujours une surprise"), ("Un voyage du thé", "de Rize à Istanbul"), ("Commande de la semaine :", "une belle récompense !"), ("Gagnez des étoiles", "et des récompenses !"), ("Décorez votre", "maison de thé"), ("Un nouveau cadeau", "chaque jour")],
 "it": [("Ordina i tè,", "mostra la tua arte!"), ("Vapore, coperchi, zucchero:", "sempre una sorpresa"), ("Un viaggio del tè", "da Rize a Istanbul"), ("Ordine della settimana:", "vinci il gran premio!"), ("Raccogli stelle", "e vinci premi!"), ("Decora la tua", "casa del tè"), ("Un nuovo regalo", "ogni giorno")],
 "pt": [("Organize os chás,", "mostre sua arte!"), ("Vapor, tampas, açúcar:", "sempre uma surpresa"), ("Uma viagem do chá", "de Rize a Istambul"), ("Pedido da semana:", "ganhe o grande prêmio!"), ("Junte estrelas", "e ganhe prêmios!"), ("Decore a sua", "casa de chá"), ("Um presente novo", "todo dia")],
}
# one cikan gorsel: logo biraz kucuk ve solda (Usta'nin eli logonun son harfine degmesin)
import inspect
exec(inspect.getsource(M.header).replace("W * 0.35", "W * 0.30").replace("lw = round(W * 0.58)", "lw = round(W * 0.53)").replace("rw = round(W * 0.50)", "rw = round(W * 0.47)").replace("rib.height * 0.32", "rib.height * 0.385"), M.__dict__)
M.TAG.update(de="TEE SORTIEREN", es="PUZLE DE ORDENAR TÉ", fr="PUZZLE DE TRI DE THÉ", it="PUZZLE DI TÈ", pt="PUZZLE DE CHÁ")
if __name__ == "__main__":
    langs = sys.argv[3].split(",") if len(sys.argv) > 3 else list(M.CAP)
    from concurrent.futures import ProcessPoolExecutor
    def is_(a):
        l, i, b = a; W, H = {"ios": (1290, 2796), "play": (1080, 1920), "ipad": (2064, 2752), "tab": (1440, 2560)}[b]; M.compose(l, i, W, H).save(f"{M.OUT}/{dict(ios='ios69', play='play', ipad='ipad', tab='tab')[b]}_{l}_{i+1}.jpg", quality=92); return a
    with ProcessPoolExecutor(2) as h: list(h.map(is_, [(l, i, b) for l in langs for i in range(7) for b in (("ipad", "tab") if "ipad" in sys.argv else ("ios", "play"))]))
    if "ipad" in sys.argv: print("ipad tamam"); sys.exit()
    for l in langs: M.header(l).save(f"{M.OUT}/play_{l}_one_cikan_1024x500.jpg", quality=94); print(l, "tamam")
