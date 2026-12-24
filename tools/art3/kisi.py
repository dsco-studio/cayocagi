# Cay Ocagi 3.0 modelleri 2: musteriler (oyuncak heykelcik bicimi). Parcalar ayri: govde, bas, sac/sapka, goz, agiz, kas, biyik, gozluk, kollar (iki kemik)
# kit ekseni: x sag, y uzak (on = -y), z yukari. Bas parcalarinin ekseni boyun ustu (0,0,1.62)
import sys; from kit import *
CIK=sys.argv[1] if len(sys.argv)>1 else 'model'
TEN,KUMAS,SAC=14,15,12
BZ=1.62    # bas ekseni yuksekligi (parcalar buraya gore sifirlanir)
def karis(*r): return np.array(r,float)
def B(p): return p+np.array([0,0,BZ])
# ---- bas ----
def f_bas(kadin):
    def f(p):
        q=B(p); jw=.44 if kadin else .52; d=elips(q,(0,.02,2.30),(.63,.61,.62)); d=bir(d,elips(q,(0,-.05,2.02),(jw,.50,.43)),.20)
        d=bir(d,elips(np.stack([np.abs(q[...,0]),q[...,1],q[...,2]],-1),(.27,-.36,2.03),(.21,.20,.19)),.12)                      # yanak
        d=bir(d,elips(q,(0,-.44,1.80),(.17,.14,.12)),.10)                                                                       # cene
        ax=np.stack([np.abs(q[...,0]),q[...,1],q[...,2]],-1); d=cik(d,elips(ax,(.235,-.70,2.285),(.17,.14,.17)),.12)              # goz cukuru
        k=elips(ax,(.655,.05,2.16),(.075,.135,.185)); k=cik(k,elips(ax,(.725,.0,2.17),(.045,.08,.115)),.03); d=bir(d,k,.05)       # kulak
        n=elips(q,(0,-.655,2.12),(.085,.10,.095)) if kadin else elips(q,(0,-.665,2.10),(.125,.135,.125)); n=bir(n,koni(q,(0,-.585,2.30),(0,-.66,2.14),.05,.075 if kadin else .10),.06); d=bir(d,n,.05)
        b=koni(q,(0,.05,1.34),(0,.02,1.86),.245 if not kadin else .20,.25 if not kadin else .205); return bir(d,b,.08)
    return f
def boya_bas(kadin):
    def c(V,N):
        q=B(V); n=len(q); C=np.tile([1,1,1,1.],(n,1)); ax=np.abs(q[:,0])
        al=np.exp(-(((ax-.33)/.15)**2+((q[:,2]-2.02)/.115)**2))*(q[:,1]<-.2); C[:,:3]*=1-al[:,None]*np.array([.03,.23,.22])*(1.15 if kadin else .85)
        br=np.exp(-((q[:,0]/.12)**2+((q[:,2]-2.09)/.11)**2))*(q[:,1]<-.62); C[:,:3]*=1-br[:,None]*np.array([.02,.13,.13])
        ku=np.exp(-(((ax-.70)/.07)**2+((q[:,2]-2.15)/.13)**2)); C[:,:3]*=1-ku[:,None]*np.array([.03,.16,.15]); return C
    return c
def baslar():
    for ad,k in (('bas_e',False),('bas_k',True)): yaz(ad,govde(f_bas(k),(-.85,-.95,-.36),(.85,.80,1.42),.036,boya_bas(k),3600,mal=TEN,par=.30),CIK,zemin=None,uzak=.35)
# ---- yuz parcalari (bas eksenine gore) ----
def Y(x,y,z): return (x,y,z-BZ)
def yuzler():
    L=[]
    for s in (-1,1):
        L+=[kure_(Y(s*.232,-.585,2.275),(.088,.045,.122),18,13,renk='1B120E',mal=CAM if False else DUZ,par=.95),kure_(Y(s*.232+.030,-.628,2.322),(.030,.014,.036),10,8,renk='FFFFFF',mal=10,par=.2),kure_(Y(s*.232-.028,-.626,2.232),(.015,.009,.017),8,6,renk='E8DCD0',mal=10,par=.2)]
    yaz('goz_a',birles(L),CIK,aoyok=True)
    L=[]
    for s in (-1,1): L.append(tup_(egri([Y(s*.232-.105,-.578,2.245),Y(s*.232-.055,-.606,2.300),Y(s*.232,-.612,2.318),Y(s*.232+.055,-.606,2.300),Y(s*.232+.105,-.578,2.245)],14),np.concatenate([np.linspace(.012,.021,7),np.linspace(.021,.012,7)]),m=8,renk='2A1810',mal=DUZ,par=.4))
    yaz('goz_k',birles(L),CIK,aoyok=True)
    L=[]
    for s in (-1,1): L.append(tup_(egri([Y(s*.115,-.603,2.452),Y(s*.225,-.600,2.492),Y(s*.345,-.548,2.455)],12),np.concatenate([np.linspace(.020,.034,6),np.linspace(.034,.012,6)]),m=8,renk='FFFFFF',mal=SAC,par=.25,mask=1.0))
    yaz('kas',birles(L),CIK,aoyok=True)
    yaz('agiz_g',tup_(egri([Y(-.150,-.520,1.948),Y(-.08,-.566,1.905),Y(0,-.578,1.893),Y(.08,-.566,1.905),Y(.150,-.520,1.948)],16),np.concatenate([np.linspace(.010,.019,8),np.linspace(.019,.010,8)]),m=8,renk='7E2C22',mal=DUZ,par=.35),CIK,aoyok=True)
    # acik gulen agiz: yarim ay
    def fa(p): q=B(p); d=elips(q,(0,-.545,1.945),(.155,.070,.135)); return cik(d,kutu(q,(0,-.6,2.06),(.4,.4,.105),.02),.02)
    def ba(V,N): q=B(V); C=np.tile(np.append(R('5A1712'),0),(len(q),1)); dl=np.clip(1-((q[:,0]/.10)**2+((q[:,2]-1.850)/.052)**2),0,1)>.05; C[dl,:3]=R('E0645A'); ds=q[:,2]>1.928; C[ds,:3]=R('FFF8EE'); return C
    yaz('agiz_a',govde(fa,(-.2,-.70,1.76-BZ),(.2,-.42,2.0-BZ),.013,ba,900,mal=DUZ,par=.45),CIK,aoyok=True)
    yaz('agiz_o',birles([kure_(Y(0,-.566,1.905),(.055,.030,.058),14,10,renk='4A130F',mal=DUZ,par=.4),simit_(Y(0,-.578,1.905),.054,.014,n=18,m=7,don=rot('x',90),renk='B4574B',mal=DUZ,par=.4)]),CIK,aoyok=True)
    # biyik (gur, uclari kivrik)
    def fb(p):
        q=B(p); ax=np.stack([np.abs(q[...,0]),q[...,1],q[...,2]],-1); d=koni(ax,(.045,-.655,1.995),(.215,-.590,1.955),.070,.055); return bir(d,koni(ax,(.215,-.590,1.955),(.325,-.515,2.010),.052,.018),.03)
    yaz('biyik',govde(fb,(-.40,-.78,1.84-BZ),(.40,-.42,2.12-BZ),.018,lambda V,N: np.tile([1,1,1,1.],(len(V),1)),1100,mal=SAC,par=.22),CIK,aoyok=True)
    # sakal
    def fs(p):
        q=B(p); d=elips(q,(0,-.10,1.955),(.555,.545,.440)); d=np.maximum(d,q[...,2]-2.10-.35*np.clip(np.abs(q[...,0])-.40,0,1)*3.2); d=np.maximum(d,q[...,1]-.12); d=cik(d,elips(q,(0,-.62,2.02),(.235,.20,.155)),.05); return d
    yaz('sakal',govde(fs,(-.65,-.75,1.46-BZ),(.65,.2,2.35-BZ),.030,None,1500,mal=SAC,par=.18,renk='FFFFFF',mask=1) if False else govde(fs,(-.65,-.75,1.46-BZ),(.65,.2,2.35-BZ),.030,lambda V,N: np.tile([1,1,1,1.],(len(V),1)),1500,mal=SAC,par=.18),CIK,aoyok=True)
    L=[]
    for s in (-1,1): L.append(simit_(Y(s*.235,-.660,2.272),.168,.020,n=30,m=8,don=rot('x',90),renk='FFFFFF',mal=DUZ,par=.7,mask=1.0)); L.append(tup_([Y(s*.40,-.645,2.30),Y(s*.56,-.40,2.31),Y(s*.665,.02,2.27)],.016,m=6,renk='FFFFFF',mal=DUZ,par=.6,mask=1.0))
    L.append(tup_(egri([Y(-.072,-.672,2.290),Y(0,-.700,2.315),Y(.072,-.672,2.290)],8),.017,m=7,renk='FFFFFF',mal=DUZ,par=.7,mask=1.0)); yaz('gozluk',birles(L),CIK,aoyok=True)
TINT=lambda V,N: np.tile([1,1,1,1.],(len(V),1))
kafa=lambda q,e=0.0: bir(elips(q,(0,.02,2.30),(.63+e,.61+e,.62+e)),elips(q,(0,.12,2.06),(.52+e,.50+e,.44+e)),.18)
def saclar():
    # kisa erkek saci
    def f1(p):
        q=B(p); d=kafa(q,.055); d=np.maximum(d,-(q[...,2]-(2.46+.62*np.clip(-q[...,1]-.15,-.9,.6)*.55))+0); d=bir(d,elips(q,(.16,-.42,2.80),(.34,.24,.15)),.12); d=bir(d,elips(q,(-.20,-.34,2.82),(.30,.26,.14)),.12)
        yan=np.maximum(kafa(q,.045),np.maximum(q[...,1]*-1-.12,2.0-q[...,2])); return np.minimum(d,yan)
    yaz('sac_kisa',govde(f1,(-.82,-.80,1.86-BZ),(.82,.82,3.05-BZ),.036,TINT,2000,mal=SAC,par=.30),CIK,aoyok=True)
    # kel: enseden saran sac
    def f2(p): q=B(p); d=kafa(q,.05); d=np.maximum(d,np.maximum(q[...,2]-2.40-.10*np.sin(q[...,0]*3),1.95-q[...,2])); return np.maximum(d,-q[...,1]-.10)
    yaz('sac_kel',govde(f2,(-.82,-.30,1.86-BZ),(.82,.82,2.60-BZ),.034,TINT,1300,mal=SAC,par=.25),CIK,aoyok=True)
    # uzun sac: arkada omuza iner, onde yana ayrik
    def f3(p):
        q=B(p); d=kafa(q,.065); al=2.42+.30*np.clip(-q[...,1],0,1)-.10*np.abs(q[...,0]-.12); d=np.maximum(d,np.where(q[...,1]<-.12,al-q[...,2],-1)); ark=elips(q,(0,.20,1.95),(.70,.46,.86)); ark=np.maximum(ark,-q[...,1]-.10); d=bir(d,ark,.10)
        ax=np.stack([np.abs(q[...,0]),q[...,1],q[...,2]],-1); lu=koni(ax,(.60,-.16,2.42),(.62,-.10,1.42),.15,.12); d=bir(d,lu,.08); d=bir(d,elips(q,(-.22,-.50,2.66),(.34,.14,.17)),.08); d=bir(d,elips(q,(.30,-.46,2.70),(.26,.15,.15)),.08); return d
    yaz('sac_uzun',govde(f3,(-.95,-.80,1.02-BZ),(.95,.85,3.05-BZ),.038,TINT,2600,mal=SAC,par=.42),CIK,aoyok=True)
    yaz('sac_uzun_s',govde(lambda p: np.maximum(f3(p),B(p)[...,2]-2.60),(-.95,-.80,1.02-BZ),(.95,.85,2.75-BZ),.038,TINT,2200,mal=SAC,par=.42),CIK,aoyok=True)
    # topuz
    def f4(p):
        q=B(p); d=kafa(q,.055); al=2.40+.34*np.clip(-q[...,1],0,1); d=np.maximum(d,np.where(q[...,1]<-.10,al-q[...,2],1.92-q[...,2])); d=bir(d,elips(q,(0,.16,3.06),(.30,.28,.25)),.05); return d
    yaz('sac_topuz',govde(f4,(-.82,-.80,1.80-BZ),(.82,.82,3.40-BZ),.036,TINT,2000,mal=SAC,par=.40),CIK,aoyok=True)
    # kivircik
    r=np.random.RandomState(4); K=[]
    for i in range(80):
        a=r.rand()*2*np.pi; e=np.arcsin(r.rand()*1.05-.05); d=np.array([np.cos(a)*np.cos(e),np.sin(a)*np.cos(e),np.sin(e)]); c=np.array([0,.04,2.36])+d*np.array([.62,.60,.60]); 
        if c[1]<-.30 and c[2]<2.56: continue
        K.append((c,.17+.06*r.rand()))
    def f5(p):
        q=B(p); d=np.maximum(kafa(q,.05),np.where(q[...,1]<-.10,2.55-q[...,2],2.0-q[...,2]))
        for c,rr in K: d=bir(d,np.linalg.norm(q-c,axis=-1)-rr,.03)
        return d
    yaz('sac_kivir',govde(f5,(-1.0,-.95,1.80-BZ),(1.0,1.0,3.30-BZ),.040,TINT,3200,mal=SAC,par=.28),CIK,zemin=None,uzak=.25)
def sapkalar():
    # kasket (sekiz koseli)
    def f1(p):
        q=B(p); d=elips(q,(0,.03,2.72),(.72,.74,.30)); d=np.maximum(d,2.60-q[...,2]); b=np.maximum(elips(q,(0,.02,2.55),(.675,.655,.40)),np.maximum(2.50-q[...,2],q[...,2]-2.66)); d=bir(d,b,.04)
        s=np.maximum(np.maximum(elips(q-np.stack([np.zeros_like(q[...,0]),np.zeros_like(q[...,0]),-.30*q[...,0]**2],-1),(0,-.52,2.56),(.56,.46,.055)),q[...,1]+.42),-9); return bir(d,s,.02)
    def b1(V,N): q=B(V); C=np.tile([1,1,1,1.],(len(q),1)); a=np.arctan2(q[:,0],q[:,1]); C[:,:3]*=np.where((np.abs(((a*8/(2*np.pi))%1)-.5)>.465)&(q[:,2]>2.72),.80,1)[:,None]; C[(q[:,2]<2.655)&(q[:,1]>-.45),:3]*=.86; return C
    K=govde(f1,(-.85,-1.08,2.36-BZ),(.85,.88,3.10-BZ),.034,b1,2400,mal=KUMAS,par=.08); yaz('kasket',birles([K,kure_(Y(0,.03,3.02),(.05,.05,.03),10,7,renk='FFFFFF',mal=KUMAS,mask=1.0)]),CIK,zemin=None,uzak=.25)
    # bere: katlanmis kenar + ponpon
    def f2(p): q=B(p); d=np.maximum(elips(q,(0,.05,2.52),(.71,.70,.66)),2.50-q[...,2]); k=np.maximum(elips(q,(0,.04,2.52),(.765,.745,.60)),np.maximum(2.46-q[...,2],q[...,2]-2.70)); return bir(d,k,.03)
    def b2(V,N): q=B(V); C=np.tile([1,1,1,1.],(len(q),1)); a=np.arctan2(q[:,0],q[:,1]); C[:,:3]*=(.90+.10*np.cos(a*34))[:,None]; C[q[:,2]<2.70,:3]*=.90; return C
    yaz('bere',govde(f2,(-.86,-.80,2.36-BZ),(.86,.90,3.28-BZ),.034,b2,2600,mal=YUN,par=.06),CIK,zemin=None,uzak=.25); yaz('ponpon',kure_(Y(0,.05,3.24),(.17,.17,.16),16,11,renk='FFFFFF',mal=YUN,par=.05,mask=1.0),CIK,aoyok=True)
    # yazma (basortusu): yuzu cevreler, cene altinda dugum
    def f3(p):
        q=B(p); d=elips(q,(0,.07,2.32),(.735,.715,.735)); d=bir(d,elips(q,(0,.10,1.84),(.60,.56,.50)),.18); d=bir(d,elips(q,(0,.02,1.42),(.66,.50,.30)),.12); yuz=elips(q,(0,-.74,2.16),(.525,.62,.565)); d=cik(d,yuz,.05); d=np.maximum(d,1.24-q[...,2]); d=bir(d,elips(q,(0,-.56,1.60),(.13,.11,.10)),.04); return d
    M=[govde(f3,(-.90,-.90,1.16-BZ),(.90,.95,3.16-BZ),.034,TINT,4200,mal=KUMAS,par=.10)]
    kn=lambda p: elips(B(p),(0,-.74,2.16),(.525,.62,.565)); M.append(govde(lambda p: np.maximum(np.abs(f3(p))-.026,np.abs(kn(p)-.03)-.030),(-.75,-.95,1.5-BZ),(.75,.1,2.95-BZ),.020,None,1800,mal=KUMAS,par=.12,renk='FFF1D2'))
    r=np.random.RandomState(9); say=0
    while say<34:
        v=r.normal(size=3); v/=np.linalg.norm(v); o=np.array([[0,.07,2.25-BZ]]); t=.2
        for _ in range(40): t+=f3(o+v*t)[0]*.9
        q=(o+v*t)[0]
        if kn(q[None])[0]<.13 or q[2]+BZ<1.45: continue
        N0=egim(f3,q[None],.01)[0]; u=np.cross(N0,(0,0,1.)); u/=max(np.linalg.norm(u),1e-6); w=np.cross(N0,u); D=np.stack([u,w,N0],1); a0=r.rand()*6
        if min([np.linalg.norm(q-e) for e in getattr(sapkalar,'CC',[np.array([9,9,9])])])<.21: continue
        sapkalar.CC=getattr(sapkalar,'CC',[])+[q]; say+=1
        for k in range(5): a=a0+k*2*np.pi/5; M.append(kure_(q+(u*np.cos(a)+w*np.sin(a))*.040,(.032,.032,.012),8,6,don=D,renk='FFF3DC',mal=KUMAS,par=.1))
        M.append(kure_(q+N0*.006,(.022,.022,.014),8,6,don=D,renk='EDB23E',mal=KUMAS,par=.1))
    yaz('yazma',birles(M),CIK,zemin=None,uzak=.25)
    # balikci / yagmur sapkasi yerine hasir sapka (gezgin)
    def f4(p): q=B(p); d=np.maximum(elips(q,(0,.04,2.62),(.66,.65,.50)),2.60-q[...,2]); k=np.maximum(np.linalg.norm((q[...,:2]-np.array([0,.02]))*np.array([1,1.02]),axis=-1)-1.02,np.abs(q[...,2]-2.62-.10*(np.abs(q[...,0])**2))-.035); return bir(d,k,.05)
    def b4(V,N): q=B(V); C=np.tile(np.append(R('E8CE94'),0),(len(q),1)); rr=np.hypot(q[:,0],q[:,1]); C[:,:3]*=(.90+.10*np.sin(rr*70))[:,None]; b=(q[:,2]>2.70)&(q[:,2]<2.84)&(rr<.72); C[b,:]=[1,1,1,1]; return C
    yaz('hasir',govde(f4,(-1.12,-1.12,2.48-BZ),(1.12,1.12,3.2-BZ),.036,b4,2600,mal=KUMAS,par=.08),CIK,zemin=None,uzak=.25)
# ---- govdeler (omuz, gogus; kollar ayri) ----
def govdeler():
    def tors(q,e=0): d=super_(q,(0,.05,.36),(.80+e,.47+e,.92+e),2.7); d=bir(d,elips(q,(0,.05,1.02),(.92+e,.42+e,.34+e)),.22); return bir(d,koni(q,(0,.06,1.1),(0,.04,1.46),.34+e,.24+e),.14)
    ks=lambda a,b,k=.03: -bir(-a,-b,k)      # yumusak kesisim
    G=lambda f,**k: govde(f,(-1.10,-.68,-.50),(1.10,.72,1.74),.034,k.pop('boya',TINT),k.pop('h',2600),**k)
    gom=lambda r: G(tors,boya=None,h=1500,mal=KUMAS,par=.10,renk=r)
    # a) gomlek + yelek (ton: yelek), yaka ve dugmeler
    def yel(p): y=np.abs(tors(p,.030))-.026; on=np.where(p[...,1]<.12,.10+.36*np.clip(p[...,2]-.40,0,2)-np.abs(p[...,0]),-1); return ks(ks(ks(y,on),p[...,2]-1.16),np.abs(p[...,0])-.72)
    yaka=lambda p: ks(np.abs(koni(p,(0,.05,1.16),(0,.03,1.46),.36,.27))-.026,np.maximum(1.24-p[...,2],np.maximum(p[...,2]-1.45,.10-np.abs(p[...,0])-.9*np.clip(p[...,1]+.1,0,1))))
    dug=[kure_((0,-.475+.012*k,z),(.042,.022,.042),12,8,renk='C9A25A',mal=METAL,par=.6) for k,z in enumerate((.02,.26,.50,.74,.96))]
    yaz('gv_yelek',birles([gom('F6F0E4'),G(yel,mal=KUMAS,par=.10),G(yaka,boya=None,h=700,mal=KUMAS,par=.12,renk='FFFBF2')]+dug),CIK,zemin=None,uzak=.4)
    # b) kazak: balikci yaka + iki ince serit
    def kaz(p): d=tors(p,.02); return bir(d,np.maximum(np.abs(np.hypot(p[...,0],p[...,1]-.04)-.285)-.075,np.abs(p[...,2]-1.46)-.13),.05)
    def ser(p): z=p[...,2]; b=np.minimum(np.abs(z-.80)-.045,np.minimum(np.abs(z-.66)-.022,np.abs(z-.94)-.022)); return ks(np.abs(tors(p,.022))-.016,b,.008)
    yaz('gv_kazak',birles([G(kaz,mal=YUN,par=.06),G(ser,boya=None,h=2200,mal=YUN,par=.06,renk='FBF0DC')]),CIK,zemin=None,uzak=.4)
    # c) hirka + bluz (ton: hirka)
    def hir(p): y=np.abs(tors(p,.032))-.028; on=np.where(p[...,1]<.12,.13+.14*np.clip(p[...,2]-.55,0,2)-np.abs(p[...,0]),-1); return ks(ks(y,on),p[...,2]-1.30-.10*np.clip(p[...,1],0,1))
    pul=[kure_((x,-.472-.004*abs(z),z),(.026,.012,.026),8,6,renk='E07A6E',mal=KUMAS) for x,z in ((-.05,.10),(.06,.26),(-.06,.42),(.05,.58),(-.04,.74),(.08,.88),(-.10,.94))]+[kure_((.20+.02*z,-.505+.02*z*z,z),(.040,.024,.040),12,8,renk='F3E3BE',mal=CINI,par=.6) for z in (.02,.28,.54)]
    yaz('gv_hirka',birles([gom('FBF1E2'),G(hir,mal=KUMAS,par=.08)]+pul),CIK,zemin=None,uzak=.4)
    # atki
    yaz('atki',birles([simit_((0,.03,1.42),.34,.135,n=30,m=12,renk='FFFFFF',mal=YUN,par=.05,mask=1.0),tup_(egri([(.16,-.36,1.36),(.24,-.52,1.05),(.26,-.56,.62)],12),[.12]*11+[.10],m=10,renk='FFFFFF',mal=YUN,par=.05,mask=1.0)]),CIK,zemin=None,uzak=.3)
# ---- kollar: kemik ekseni +z, uzunluk .74 / .70 ----
def kollar():
    yaz('kol_ust',govde(lambda p: koni(p,(0,0,0),(0,0,.74),.235,.185),(-.30,-.30,-.28),(.30,.30,.98),.034,TINT,700,mal=KUMAS,par=.08),CIK,aoyok=True)
    def f(p): return koni(p,(0,0,-.02),(0,0,.60),.185,.150)
    M=govde(f,(-.26,-.26,-.24),(.26,.26,.80),.032,TINT,600,mal=KUMAS,par=.08); M=birles([M,simit_((0,0,.66),.125,.052,n=22,m=9,renk='E6E6E6',mal=KUMAS,par=.08,mask=1.0)]); yaz('kol_alt',M,CIK,aoyok=True)
    # el: avuc + parmaklar bitisik, basparmak ayri (kavrar durus: -y yonune avuc)
    def g(p):
        d=elips(p,(0,-.02,.84),(.125,.085,.15)); d=bir(d,koni(p,(-.055,-.05,.92),(-.055,-.17,1.02),.062,.052),.04); d=bir(d,koni(p,(.045,-.05,.93),(.05,-.17,1.03),.062,.052),.04); d=bir(d,koni(p,(.0,.0,.66),(0,0,.80),.085,.09),.05); return bir(d,koni(p,(.10,-.03,.80),(.14,-.15,.90),.050,.044),.03)
    yaz('el',govde(g,(-.24,-.30,.56),(.26,.16,1.14),.022,TINT,900,mal=TEN,par=.28),CIK,aoyok=True)
if __name__=='__main__':
    t=sys.argv[2] if len(sys.argv)>2 else 'hepsi'
    for a,f in (('bas',baslar),('yuz',yuzler),('sac',saclar),('sapka',sapkalar),('govde',govdeler),('kol',kollar)):
        if t in ('hepsi',a): f()
