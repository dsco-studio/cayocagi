# Cay Ocagi 3.0 modelleri 1: bardak, tabak, raflar, tezgah, semaver, kapak, seker, kasik, fener
# kit ekseni: x sag, y uzak, z yukari -> Unity x, z, y
import sys; from kit import *
CIK=sys.argv[1] if len(sys.argv)>1 else 'model'
Prof=[0.6200,0.6450,0.6695,0.6925,0.7131,0.7308,0.7454,0.7572,0.7661,0.7723,0.7759,0.7769,0.7755,0.7717,0.7656,0.7573,0.7472,0.7354,0.7223,0.7081,0.6931,0.6776,0.6619,0.6462,0.6309,0.6163,0.6025,0.5900,0.5789,0.5696,0.5623,0.5573,0.5550,0.5555,0.5586,0.5643,0.5721,0.5821,0.5938,0.6072,0.6220,0.6381,0.6551,0.6728,0.6912,0.7099,0.7287,0.7475,0.7660,0.7840,0.8014,0.8178,0.8334,0.8482,0.8623,0.8756,0.8882,0.9002,0.9116,0.9225,0.9328,0.9427,0.9522,0.9613,0.9700]
Y0,Y1=(440-852)/200,(440-36)/200                       # dis cam alt/ust (COGlass ile ayni olcu)
yk=lambda i: Y0+(Y1-Y0)*i/64
dis=[(Prof[i],yk(i)) for i in range(0,65,2)]
def ic_r(y):
    t=min(max((852-(440-y*200))/816,0),1)*64; i=min(63,int(t)); return Prof[i]+(Prof[i+1]-Prof[i])*(t-i)-.08
LB=-1.76
def bardak():
    n=40; L=[]
    # dis yuzey: taban alti -> yuvarlak dip -> yan -> agiz
    p=[(.0,Y0+.03),(.40,Y0+.03),(.52,Y0),(.58,Y0+.02)]+[(r,y) for r,y in dis if y>Y0+.05]
    yaz('bardak_dis',donel_(p,n=n,sert=60,renk='FFFFFF',mal=CAM,par=.9),CIK,aoyok=True)
    ic=[(.0,LB-.02),(.30,LB-.015),(ic_r(LB)-.06,LB),(ic_r(LB+.06),LB+.06)]+[(ic_r(y),y) for y in np.linspace(LB+.16,Y1-.02,34)]
    yaz('bardak_ic',donel_(ic,n=n,sert=60,renk='FFFFFF',mal=CAM,par=.9),CIK,aoyok=True)
    rk=Prof[64]-.035; yaz('bardak_agiz',simit_((0,0,Y1),rk,.042,n=44,m=8,renk='F0C566',mal=METAL,par=.9),CIK,aoyok=True)
    # kalin cam taban icindeki parlak halka (kirilma hissi)
    yaz('bardak_taban',birles([simit_((0,0,Y0+.10),.50,.05,n=36,m=7,renk='FFFFFF',mal=CAM,par=.9),simit_((0,0,Y0+.24),.44,.035,n=36,m=6,renk='FFFFFF',mal=CAM,par=.9)]),CIK,aoyok=True)
def tabak():
    p=[(.0,.02),(.62,.02),(.66,0),(.74,.0),(.78,.03),(1.0,.10),(1.22,.205),(1.275,.235),(1.285,.255),(1.265,.268),(1.20,.250),(1.0,.160),(.82,.105),(.76,.085),(.70,.062),(.0,.055)]
    yaz('tabak',donel_(p,n=48,sert=50,renk='FFFFFF',mal=CINI,par=.62),CIK,zemin=0,uzak=.5)
def raf():
    # raf tahtasi: on kenari yuvarlak pahli, altinda ince profil; genislik 1 birim -> oyunda x olcegi
    L=[]; b=kutu_((0,.12,-.11),(12.4,3.35,.22),r=.055,seg=2,renk='FFFFFF',mal=AHX,par=.42,mask=1.0); L.append(b)
    L.append(kutu_((0,-1.42,-.27),(12.4,.14,.16),r=.04,seg=2,renk='D8D8D8',mal=AHX,par=.35,mask=1.0))
    yaz('raf',birles(L),CIK,zemin=None,uzak=.6)
def dikme():
    L=[kutu_((0,.1,5.0),(.62,3.5,10.4),r=.05,seg=2,renk='E8E8E8',mal=AHZ,par=.38,mask=1.0),kutu_((0,-1.72,5.0),(.34,.10,10.4),r=.045,seg=2,renk='FFFFFF',mal=AHZ,par=.42,mask=1.0)]
    yaz('dikme',birles(L),CIK,zemin=None,uzak=.6)
def tezgah():
    L=[kutu_((0,1.35,-.17),(18,6.9,.34),r=.10,seg=3,renk='FFFFFF',mal=AHX,par=.55,mask=1.0),
       kutu_((0,-1.86,-.43),(18,.36,.20),r=.07,seg=2,renk='DADADA',mal=AHX,par=.40,mask=1.0),
       kutu_((0,-1.76,-.60),(18,.24,.16),r=.05,seg=2,renk='BEBEBE',mal=AHX,par=.35,mask=1.0)]
    yaz('tezgah',birles(L),CIK,zemin=None,uzak=.8)
def dolap():
    # alt dolap: uc cekmece, pirinc kulplar
    L=[kutu_((0,.2,-2.0),(18,3.7,4.0),r=.05,renk='D2D2D2',mal=AHX,par=.30,mask=1.0)]
    for i in range(-2,3):
        x=i*3.55; L.append(kutu_((x,-1.70,-1.02),(3.30,.20,1.50),r=.07,seg=2,renk='F2F2F2',mal=AHX,par=.38,mask=1.0)); L.append(kutu_((x,-1.80,-1.02),(2.86,.10,1.06),r=.05,seg=2,renk='E0E0E0',mal=AHX,par=.38,mask=1.0))
        L.append(kure_((x,-2.0,-1.02),(.17,.13,.17),20,12,renk='E2B24E',mal=METAL,par=.85)); L.append(donel_([(.0,0),(.15,0),(.15,.03),(.07,.05),(.06,.16)],(x,-1.84,-1.02),n=16,don=rot('x',90),renk='C99536',mal=METAL,par=.8))
    yaz('dolap',birles(L),CIK,zemin=None,uzak=.7)
def semaver():
    k='E0A24A'; k2='C98232'; L=[]
    # ayaklar + kaide
    for a in range(4):
        q=np.radians(45+90*a); L.append(kure_((np.cos(q)*.66,np.sin(q)*.66,.10),(.15,.15,.12),14,9,renk=k2,mal=METAL,par=.8)); L.append(tup_([(np.cos(q)*.66,np.sin(q)*.66,.16),(np.cos(q)*.58,np.sin(q)*.58,.30),(np.cos(q)*.46,np.sin(q)*.46,.36)],.07,m=8,renk=k2,mal=METAL,par=.8))
    g=[(.0,.34),(.62,.34),(.66,.38),(.64,.44),(.50,.50),(.40,.60),(.37,.72),(.42,.80),(.52,.84),(.74,.96),(.92,1.20),(1.0,1.50),(1.02,1.80),(1.0,2.02),(.96,2.10),(1.02,2.14),(1.05,2.20),(1.02,2.26),(.94,2.30),(.86,2.42),(.66,2.54),(.50,2.60),(.46,2.66),(.46,2.78),(.52,2.80),(.54,2.84),(.52,2.88),(.40,2.90),(.0,2.90)]
    L.append(donel_(g,n=44,sert=42,renk=k,mal=METAL,par=.9))
    for z,r in ((1.02,.80),(1.50,1.012),(1.86,1.028)): L.append(simit_((0,0,z),r,.022,n=44,m=6,renk='F4CE7E',mal=METAL,par=.9))
    # dikine dilimler (kabartma)
    for i in range(16):
        q=2*np.pi*i/16; L.append(tup_([(np.cos(q)*r,np.sin(q)*r,z) for r,z in ((.93,1.20),(1.0,1.48),(1.016,1.66),(1.012,1.84))],[.02,.034,.034,.02],m=6,renk='EEBB62',mal=METAL,par=.85))
    # kulplar
    for s in (-1,1):
        L.append(tup_(egri([(s*1.0,0,2.02),(s*1.28,0,2.10),(s*1.40,0,1.90),(s*1.30,0,1.66),(s*1.02,0,1.62)],18),.052,m=9,renk=k2,mal=METAL,par=.85)); L.append(tup_([(s*1.375,0,2.03),(s*1.40,0,1.90),(s*1.36,0,1.76)],[.075,.09,.075],m=10,renk='5A2E18',mal=AHZ,par=.6))
    # musluk (one bakar)
    L+=[donel_([(.0,0),(.17,0),(.17,.05),(.10,.08),(.09,.42)],(0,-.92,1.28),n=18,don=rot('x',90),renk=k2,mal=METAL,par=.85),tup_(egri([(0,-1.30,1.28),(0,-1.46,1.26),(0,-1.52,1.14),(0,-1.52,1.02)],10),[.085,.08,.075,.065,.065,.065,.065,.06,.06,.06],m=10,renk=k,mal=METAL,par=.85),
        donel_([(.0,0),(.06,0),(.055,.18),(.0,.19)],(0,-1.24,1.34),n=12,renk=k2,mal=METAL,par=.85),kutu_((0,-1.24,1.56),(.34,.07,.09),r=.035,seg=2,renk='5A2E18',mal=AHX,par=.6)]
    yaz('semaver',birles(L),CIK,zemin=0,uzak=.7)
    # ustundeki porselen demlik (kapagi ayri oynar)
    D=[(.0,0),(.30,0),(.33,.03),(.42,.10),(.56,.28),(.60,.44),(.54,.60),(.40,.70),(.33,.73),(.33,.76),(.0,.76)]; P_=[donel_(D,n=36,sert=45,renk='FBF3E4',mal=CINI,par=.75)]
    P_.append(tup_(egri([(.50,0,.30),(.74,0,.40),(.84,0,.62),(.98,0,.72)],14),np.linspace(.12,.055,14),m=10,renk='FBF3E4',mal=CINI,par=.75)); P_.append(tup_(egri([(-.50,0,.56),(-.80,0,.62),(-.86,0,.38),(-.52,0,.24)],16),.05,m=9,renk='D9A441',mal=METAL,par=.8))
    for z,r in ((.30,.575),(.60,.548)): P_.append(simit_((0,0,z),r,.014,n=40,m=6,renk='D9A441',mal=METAL,par=.8))
    for i in range(9):   # lale bezekleri
        q=2*np.pi*i/9; c=np.array([np.cos(q),np.sin(q)]); L2=kure_((c[0]*.592,c[1]*.592,.445),(.05,.05,.075),10,8,renk='C8322A',mal=DUZ,par=.6); P_.append(L2); P_.append(kure_((c[0]*.575,c[1]*.575,.345),(.03,.03,.05),8,6,renk='2F7A4A',mal=DUZ,par=.5))
    yaz('demlik',birles(P_),CIK,zemin=0,uzak=.5)
    K=[donel_([(.34,0),(.35,.03),(.26,.12),(.12,.18),(.05,.20),(.045,.24),(.08,.28),(.085,.33),(.05,.38),(.0,.39)],n=28,sert=50,renk='FBF3E4',mal=CINI,par=.75),kure_((0,0,.33),(.09,.09,.08),14,9,renk='D9A441',mal=METAL,par=.8)]
    yaz('demlik_kapak',birles(K),CIK,zemin=None,uzak=.3)
def kapak():
    p=[(1.02,-.10),(1.06,-.08),(1.08,-.03),(1.05,.02),(.99,.05),(.965,.12),(.95,.20),(.93,.26),(.86,.44),(.70,.62),(.48,.74),(.30,.79),(.27,.80),(.27,.84),(.24,.86),(.20,.84),(.16,.80),(.0,.79)]
    L=[donel_(p,n=48,sert=38,renk='D9A648',mal=METAL,par=.86)]; L.append(simit_((0,0,.10),.975,.018,n=48,m=6,renk='F0CE80',mal=METAL,par=.9)); L.append(simit_((0,0,.30),.925,.016,n=48,m=6,renk='F0CE80',mal=METAL,par=.9))
    for i in range(18):
        q=2*np.pi*i/18; c=np.array([np.cos(q),np.sin(q)]); L.append(kure_((c[0]*.955,c[1]*.955,.20),(.045,.045,.045),8,6,renk='F0CE80',mal=METAL,par=.9)); q+=np.pi/18; c=np.array([np.cos(q),np.sin(q)]); L.append(kure_((c[0]*.955,c[1]*.955,.20),(.028,.028,.065),8,6,renk='B8812F',mal=METAL,par=.8))
    yaz('kapak',birles(L),CIK,zemin=None,uzak=.4)
    yaz('boncuk',kure_((0,0,0),(.27,.27,.27),28,18,renk='FFFFFF',mal=CINI,par=.9,mask=1.0),CIK,aoyok=True)
def seker():
    yaz('kup',kutu_((0,0,0),(.56,.56,.50),r=.07,seg=2,renk='FFFDF8',mal=TAS,par=.25),CIK,aoyok=True)
def kasik():
    t=np.linspace(0,1,16); L=[tup_([(0,0,.55+1.75*x) for x in t],.028+.016*t**3,m=8,renk='E9E4DA',mal=METAL,par=.9),kure_((0,0,.28),(.17,.055,.30),16,12,renk='E9E4DA',mal=METAL,par=.9),kure_((0,0,2.34),(.075,.03,.11),12,9,renk='E9E4DA',mal=METAL,par=.9)]
    yaz('kasik',birles(L),CIK,aoyok=True)
if __name__=='__main__':
    bardak(); tabak(); raf(); dikme(); tezgah(); dolap(); semaver(); kapak(); seker(); kasik()
