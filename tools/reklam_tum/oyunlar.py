# oyun basina: hangi ekran, nereden kirpilir, hangi yazi. (mx,my) = kirpma merkezi (0..1), son sayi = genisligin kaci alinir
KA=C['cay']['kok']; KH=C['hali']['kok']; KU=C['uu']['kok']; KV=C['vz']['kok']; KP=C['pati']['kok']
C['pati'].update(zbuyut=1.22,zy=.0)
def hali_once(l):
    a=video('hali',l,.3); a.paste(video('hali',l,6.4).crop((0,0,1080,215)),(0,0)); return a
O=dict(
 cay=dict(k191=(400,566),z191=(410,566),ky191=.545,zy191=.545,kperde=.26,maskot=KA+'Art/usta_cheer.png',maskot2=KA+'Art/usta_wink.png',maskot3=KA+'Art/usta_think.png',dikey=.50,
  kanca=lambda l:(ekran('cv',l,'magaza_oyun2'),.5,.545,1.0), zor=lambda l:(ekran('cv',l,'magaza_oyun1'),.5,.545,1.0),
  ikili=lambda l:((video('cay',l,14.2),.5,.545,1.0),(video('cay',l,23.7),.5,.545,1.0)),
  coklu=lambda l:(ekran('cv',l,'magaza_yolculuk'),ekran('cv',l,'magaza_ana'),ekran('cv',l,'magaza_koleksiyon')),
  yazi=dict(tr=dict(kanca='Hangi bardağa\ndökersin?',karakter='Çayını al,\nsıralamaya başla',ikili='Karışık çayları\nsırala!',etiket=('ÖNCE','SONRA'),serit='ÇOK ZOR',zor='Bunu çözebilir\nmisin?',coklu="Rize'den İstanbul'a\nçay yolculuğu"),
            en=dict(kanca='Which glass\nwould you pick?',karakter='Grab a cup\nand start sorting',ikili='Sort the\nmixed-up teas!',etiket=('BEFORE','AFTER'),serit='SUPER HARD',zor='Can you solve\nthis one?',coklu='A tea journey\nacross Türkiye'))),
 hali=dict(k191=(430,566),z191=(430,566),kperde=.30,ik4x5=(552,826,980),maskot=KH+'Art/pamuk_cheer.png',maskot2=KH+'Art/pamuk_wink.png',maskot3=KH+'Art/pamuk_surprise.png',dikey=.46,
  kanca=lambda l:(ekran('hv',l,'magaza_oyun3'),.5,.49,1.0), zor=lambda l:(ekran('he',l,'oyun_camur'),.5,.49,1.0),
  ikili=lambda l:((hali_once(l),.5,.49,.98),(video('hali',l,10.7),.5,.49,.98)),
  coklu=lambda l:(ekran('hv',l,'magaza_dukkan'),ekran('hv',l,'magaza_oyun2'),ekran('hv',l,'magaza_album')),
  yazi=dict(tr=dict(kanca='Bu halı\nkurtulur mu?',karakter='Fırçala, yıka,\nrahatla!',ikili='Kirden\npırıltıya!',etiket=('ÖNCE','SONRA'),serit='ÇOK KİRLİ',zor='Altında hangi\ndesen saklı?',coklu='Halıları yıka,\ndükkânını süsle'),
            en=dict(kanca='Can this rug\nbe saved?',karakter='Scrub, rinse,\nrelax!',ikili='From filthy\nto spotless!',etiket=('BEFORE','AFTER'),serit='EXTRA DIRTY',zor='Which pattern\nhides beneath?',coklu='Wash the rugs,\ndecorate your shop'))),
 vz=dict(maskot=KV+'Art/ari_selam.png',maskot2=KV+'Art/ari_sevinc.png',maskot3=KV+'Art/ari_dusun.png',dikey=.47,kbul=0,
  kanca=lambda l:(ekran('vz_ek',l,'oyun97'),.5,.52,1.0), zor=lambda l:(ekran('vz_ek',l,'oyun150'),.5,.52,1.0),
  ikili=lambda l:((ekran('vz_ek',l,'buyuk_oyun'),.5,.53,1.0),(ekran('vz_ek',l,'oyun97'),.5,.53,1.0)),
  coklu=lambda l:(ekran('vz_ek',l,'oyun141'),ekran('vz_ek',l,'koy'),ekran('vz_ek',l,'nisanlar')),
  yazi=dict(tr=dict(kanca='Saklı kelimeyi\nbulabilir misin?',karakter='Kelimeden\nkelimeye uç!',ikili='Harfleri bul,\nkelimeyi uçur!',etiket=('BAK','BUL'),serit='ZOR BÖLÜM',zor='Buradan hangi\nkelime çıkar?',coklu='Kelime bul,\narı köyünü kur'),
            en=dict(kanca='Can you spot\nthe hidden word?',karakter='Fly from word\nto word!',ikili='Find the letters,\nfly the word!',etiket=('LOOK','FIND'),serit='HARD LEVEL',zor='Which word\nstarts here?',coklu='Find words, build\nyour bee village'))),
 uu=dict(maskot=KU+'Art/pamuk_cheer.png',maskot2=KU+'Art/pamuk_wink.png',maskot3=KU+'Art/pamuk_think.png',dikey=.50,mh={'9x16':770,'1x1':590,'4x5':735},
  kanca=lambda l:(ekran('uu_mag',l,'mag_raf36'),.5,.505,1.0), zor=lambda l:(ekran('uu_mag',l,'mag_raf430'),.5,.505,1.0),
  ikili=lambda l:((ekran('uu_mag',l,'mag_raf190'),.5,.50,1.0),(ekran('uu_mag',l,'mag_kazandin'),.5,.45,1.0)),
  coklu=lambda l:(ekran('uu_mag',l,'mag_raf300'),ekran('uu_mag',l,'mag_dukkanlar'),ekran('uu_mag',l,'mag_ana')),
  yazi=dict(tr=dict(kanca='Üçüncüyü\ngörebiliyor musun?',karakter='Çarşı seni\nbekliyor!',ikili='Üç tane bul,\ntezgâhı temizle!',etiket=('ÖNCE','SONRA'),serit='ÇOK ZOR',zor='Raf dolmadan\nbitirebilir misin?',coklu='16 dükkân,\nyüzlerce bölüm'),
            en=dict(kanca='Can you spot\nthe third one?',karakter='The bazaar\nis waiting!',ikili='Find three,\nclear the counter!',etiket=('BEFORE','AFTER'),serit='SUPER HARD',zor='Can you finish\nbefore it fills up?',coklu='16 shops,\nhundreds of levels'))),
 pati=dict(maskot=KP+'Art/kap_mutlu.png',maskot2=KP+'Art/kap_mutlu.png',maskot3=KP+'Art/kap_isaret.png',dikey=.50,ky=.35,
  kanca=lambda l:(ekran('pt_mg',l,'58_9_0.6'),.5,.47,1.0), zor=lambda l:(ekran('pt_mg',l,'47_9_0.6'),.5,.47,1.0),
  ikili=lambda l:((ekran('pt_mg',l,'58_9_0.6'),.5,.68,1.0),(ekran('pt_mg',l,'112_9_0.6'),.5,.37,1.0)),
  coklu=lambda l:(ekran('pt_mg',l,'ev_1_10'),ekran('pt_mg',l,'gs_9_0.6'),ekran('pt_mg',l,'ev_3_18')),
  yazi=dict(tr=dict(kanca='Önce hangi\nvapuru gönderirsin?',karakter='Kediler karşıya\ngeçmek istiyor!',ikili='Vapuru gönder,\nkedileri topla!',etiket=('SEÇ','TOPLA'),serit='ÇOK ZOR',zor='Yer bitmeden\nhepsini geçir!',coklu="Kedi Sahili'ni\nkur!"),
            en=dict(kanca='Which ferry\ngoes first?',karakter='The cats want\nto cross!',ikili='Send a ferry,\npick up the cats!',etiket=('CHOOSE','COLLECT'),serit='SUPER HARD',zor='Get them all across\nbefore you run out!',coklu='Build your own\nCat Cove!'))),
)

# ---------------- Lokum Ustasi: ham ekran kaydi yok; ekran, oyunun kendi parcalariyla ve ayni yerlesimle kurulur ----------------
TAS=dict(l='akide_limon',n='akide_nane',c='cezerye',f='lokum_fistik',g='lokum_gul',B='ozel_bomba',C='ozel_cizgi',K='ozel_kasik',P='paket')
T1=['lcnlccnc','flcnfcfn','nngnnlff','nlccffgn','fgllfglf','lgfcgcgl','ncgnnfgf','clcgcfcl']
T2=['glfcngfl','cngglfcn','fccnglng','nglfccfl','lfngnglc','gcfllnfg','fnlcgfcn','cgnfclgl']
def lk_tahta(sat,w,dondur=0,ozel=()):
    """w genislikte tahta (tepsi cercevesi + karo + taslar)"""
    A=LK+'Art/'; N=len(sat); h=w/(N+1.0); im=Image.new('RGBA',(w,w),(0,0,0,0)); tp=Image.open(A+'Board/tepsi.png').convert('RGBA').resize((w,w),Image.LANCZOS); im.alpha_composite(tp)
    ka=[Image.open(A+f'Board/karo_{x}.png').convert('RGBA').resize((math.ceil(h),)*2,Image.LANCZOS) for x in 'ab']; oz={(r,c):k for r,c,k in ozel}
    for r in range(N):
        for c in range(N): im.alpha_composite(ka[(r+c)%2],(round(h/2+c*h),round(h/2+r*h)))
    for r in range(N):
        for c in range(N):
            k=sat[r][c]; q=Image.open(A+f'Pieces/{TAS[k]}.png').convert('RGBA'); b=round(h*1.06); q=q.resize((b,b),Image.LANCZOS); im.alpha_composite(q,(round(h/2+c*h+h/2-b/2),round(h/2+r*h+h/2-b/2)))
            if (r,c) in oz: e=Image.open(A+f'Pieces/{TAS[oz[(r,c)]]}.png').convert('RGBA').resize((b,b),Image.LANCZOS); im.alpha_composite(e,(round(h/2+c*h+h/2-b/2),round(h/2+r*h+h/2-b/2)))
    return im.rotate(dondur,Image.BICUBIC,expand=True) if dondur else im
def lk_ekran(l,sat,dondur=0,ozel=(),olc=1.0):
    A=LK+'Art/'; z=Image.new('RGBA',(1080,2340),(14,18,52,255)); a=Image.open(A+'Backgrounds/arka_oyun.jpg').convert('RGBA'); r=2340/a.height; a=a.resize((round(a.width*r),2340),Image.LANCZOS); z.alpha_composite(a.crop(((a.width-1080)//2,0,(a.width-1080)//2+1080,2340)))
    m=Image.open(H+f"lokumustasi/magaza/ios_{l}/{l.upper()}_01.png").convert('RGBA'); s=m.crop((192,826,1090,1118)); s=s.resize((1052,round(s.height*1052/s.width)),Image.LANCZOS); z.alpha_composite(yuvar(s,34),(14,64))
    t=lk_tahta(sat,round(1040*olc),dondur,ozel); koy(z,t,540,1190); return z.convert('RGB')
def lk_dondur(sat): return [''.join(sat[len(sat)-1-c][r] for c in range(len(sat))) for r in range(len(sat))]
def lk_mag(l,i): return Image.open(H+f"lokumustasi/magaza/ios_{l}/{l.upper()}_0{i}.png").convert('RGB')

def lk_telefon(l,n):
    im=lk_mag(l,n); q={4:((113,285),(67,1198),(536,1223),(582,310)),5:((52,313),(99,1164),(536,1136),(489,285))}[n]; return im.transform((1080,2100),Image.QUAD,[v*2 for p in q for v in p],Image.BICUBIC)
C['lokum'].update(zincir=True,tr=dict(cta='Hemen Oyna'),en=dict(cta='Play Now'))
O['lokum']=dict(maskot=LK+'Art/Cirak/sunum.png',maskot2=LK+'Art/Cirak/yildiz.png',maskot3=LK+'Art/Cirak/azim.png',dikey=.50,oran=.80,kzemin=LK+'Art/Backgrounds/arka_ana.jpg',
  kanca=lambda l:(lk_ekran(l,T2,ozel=[(2,3,'C'),(5,5,'K'),(4,1,'B'),(3,6,'C')]),.5,.49,1.0), zor=lambda l:(lk_ekran(l,T1,ozel=[(3,0,'C'),(6,4,'B')]),.5,.49,1.0),
  ikili=lambda l:((lk_ekran(l,T1),.5,.49,1.0),(lk_ekran(l,T1,dondur=-16,olc=.88),.5,.49,1.0)),
  coklu=lambda l:(lk_ekran(l,T2,ozel=[(2,3,'C'),(5,5,'K'),(4,1,'B')]),lk_telefon(l,4),lk_telefon(l,5)),
  yazi=dict(tr=dict(kanca='Hangi hamle\ndaha tatlı?',karakter='Tatlı bir\nustalık işi',ikili='Tepsiyi çevir,\ntahta değişsin!',etiket=('Önce','Çevir!'),serit='Zor Bölüm',zor='Hamlelerin\nyetecek mi?',coklu='Tatlıları patlat,\ndükkânını kur'),
            en=dict(kanca='Which move\nis sweeter?',karakter='A sweet craft\nto master',ikili='Turn the tray,\nchange the board!',etiket=('Before','Turn it!'),serit='Hard Level',zor='Will your moves\nbe enough?',coklu='Pop the sweets,\nrebuild your shop')))
