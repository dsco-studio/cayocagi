# 3.0 arayuz parcalari (emaye tabela, kara tahta, cekmece, pirinc etiket, zincir, sira fisi ...): yukseklik haritasindan, oyundaki
# 3B esyalarla AYNI isik, AYNI ortam yansimasi ve AYNI ahsap formuluyle (gl/nesne.glsl) cizilir. Cikti: ui/*.png
# olcu: 1080 genislikteki tuval pikseli ("birim"); Q = doku yogunlugu (Unity'de pixelsPerUnitMultiplier = Q)
import numpy as np, cv2, sys, os
Q=1.5; SS=2; K=Q*SS                                    # K: cizim pikseli / birim
GUN=np.array([1.52,1.27,.98]); GOK=np.array([.42,.39,.40]); YER=np.array([.27,.19,.14]); LY=np.array([-.46,.62,-.70]); LY=LY/np.linalg.norm(LY)
hx=lambda s: np.array([int(s[i:i+2],16)/255 for i in (0,2,4)])
lin=lambda c: c*(c*(c*0.305306011+0.682171111)+0.012522878)
def srgb(c): return np.where(c<=.0031308,c*12.92,1.055*np.power(np.maximum(c,1e-9),1/2.4)-.055)
_o=cv2.imread('dok/ortam.png',-1).astype(np.float32)/255; _o=np.dstack([lin(_o[...,2::-1]),(_o[...,3]**2*4)[...,None]]); ORT=[_o[...,:3]*_o[...,3:]]
for i in range(6): ORT.append(cv2.resize(cv2.GaussianBlur(ORT[-1],(0,0),1.0,borderType=cv2.BORDER_REPLICATE),None,fx=.5,fy=.5,interpolation=cv2.INTER_AREA))
def ortam(r,puruz):
    lod=min(5.99,puruz*6); i=int(lod); f=lod-i; u=np.arctan2(r[...,0],r[...,2])*.15915494+.5; v=np.arcsin(np.clip(r[...,1],-1,1))*.31830989+.5
    def al(m): h,w=m.shape[:2]; return cv2.remap(m.astype(np.float32),((u%1)*w-.5).astype(np.float32),((1-v)*h-.5).astype(np.float32),cv2.INTER_LINEAR,borderMode=cv2.BORDER_WRAP)
    return al(ORT[i])*(1-f)+al(ORT[i+1])*f
_g=cv2.imread('dok/gurultu.png',-1).astype(np.float32)/255; _g=_g[...,[2,1,0,3]] if _g.shape[2]==4 else np.dstack([_g[...,::-1],_g[...,0]])
def gur(u,v): h,w=_g.shape[:2]; return cv2.remap(_g,((u%1)*w).astype(np.float32),((v%1)*h).astype(np.float32),cv2.INTER_LINEAR,borderMode=cv2.BORDER_WRAP)
def izgara(w,h): W,H=int(round(w*K)),int(round(h*K)); x=(np.arange(W)+.5)/K; y=(np.arange(H)+.5)/K; return np.meshgrid(x,y)
def ykd(X,Y,x0,y0,x1,y1,r):      # yuvarlak koseli dikdortgen: ici eksi
    cx,cy=(x0+x1)/2,(y0+y1)/2; qx=np.abs(X-cx)-((x1-x0)/2-r); qy=np.abs(Y-cy)-((y1-y0)/2-r); return np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-r
def centik(X,Y,x0,y0,x1,y1,r):   # koseleri ice oyuk dikdortgen (eski emaye tabelalarin ic cizgisi)
    d=np.maximum(np.maximum(x0-X,X-x1),np.maximum(y0-Y,Y-y1))
    for cx in (x0,x1):
        for cy in (y0,y1): d=np.maximum(d,r-np.hypot(X-cx,Y-cy))
    return d
aa=lambda d,g=.5: np.clip(.5-d*K*g,0,1)                 # kenar yumusatma (birim uzaklik -> kapsama)
yum=lambda a,b,x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def ahsap(X,Y,ton=None,yon='x',o=.010,kay=(0,0)):       # nesne.glsl m==2/3 (1 birim = o dunya birimi)
    a,b=(X,Y) if yon=='x' else (Y,X); a=a*o+kay[0]; b=b*o+kay[1]; g=gur(a*.045,b*.62); h=gur(a*.13,b*2.6+.3); dm=gur(a*.02,b*.21+.6)[...,2]; dl=.34+.62*g[...,0]+.34*h[...,1]+.42*dm; alb=np.repeat(dl[...,None],3,2); t=yum(.7,1.2,dl)[...,None]; alb=alb*(np.array([.92,.86,.80])*(1-t)+np.array([1.08,1.02,.92])*t)
    return alb*(1 if ton is None else lin(hx(ton))), ((g[...,0]-.5)*.4+(h[...,0]-.5)*.6)
def cizdir(h,alb,par=.5,met=0.0,ao=None,kab=None,gol=1.0,sar=.30,ek=None):
    """h: yukseklik (birim), alb: dogrusal renk, par: parlaklik, met: metal, kab: ince kabarti egimi"""
    gy,gx=np.gradient(cv2.GaussianBlur(h.astype(np.float32),(0,0),.6)); gx=gx*K; gy=-gy*K
    if kab is not None: gx=gx+kab*.20; gy=gy+kab*.20
    N=np.dstack([-gx,-gy,-np.ones_like(gx)]); N/=np.linalg.norm(N,axis=2,keepdims=True); par=np.asarray(par,np.float32)*np.ones_like(h); met=(np.asarray(met,np.float32)*np.ones_like(h))[...,None]; ao=np.ones_like(h) if ao is None else ao
    nl=N@LY; d=(np.clip((nl+sar)/(1+sar),0,1)*gol)[...,None]; ort=(YER*(1-(N[...,1:2]*.5+.5))+GOK*(N[...,1:2]*.5+.5))*(.30+.70*ao[...,None]); c=alb*(GUN*d+ort)*(1-met*.80)
    Hv=LY+np.array([0,0,-1.]); Hv/=np.linalg.norm(Hv); nh=np.clip(N@Hv,0,1); p2=(par*par); c=c+GUN*(np.power(nh,10+410*p2)*(.02+1.28*p2)*np.maximum(nl,0)*gol)[...,None]*((1-met)+alb*1.5*met)
    nv=np.clip(-N[...,2],0,1); f=1-nv; fr=(.04+.96*f**5)[...,None]; R=2*nv[...,None]*N-np.array([0,0,-1.])*1.0; R=2*(N@np.array([0,0,-1.]))[...,None]*N-np.array([0,0,-1.])
    o=np.zeros_like(c); 
    for q in np.unique(np.round(par,2)):
        m=np.abs(par-q)<.011
        if m.any(): ys,xs=np.where(m); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1; t=ortam(R[y0:y1,x0:x1],.75*(1-q)); mm=m[y0:y1,x0:x1][...,None]; o[y0:y1,x0:x1]=np.where(mm,t,o[y0:y1,x0:x1])
    c=c+o*((1-met)*fr*par[...,None]*1.15+met*alb*(.85+.6*fr))*(.40+.60*ao[...,None])
    if ek is not None: c=c+ek
    return c
def son(c,a,ad,golge=None):
    """ton egrisi, sRGB, kucultme, kaydet. golge: ayri (siyah) alfa katmani altta"""
    c=np.maximum(c,0); m=c.max(-1,keepdims=True); k=np.where(m>.70,(.70+(1-np.exp(-(m-.70)/.36))*.30)/np.maximum(m,1e-6),1); c=c*k*(1-yum(1.0,2.6,m)*.45)+np.minimum(m,1)*yum(1.0,2.6,m)*.45
    if golge is not None:
        gr,ga=golge; A=a+ga*(1-a); c=np.where(A[...,None]>1e-4,(c*a[...,None]+lin(gr)*(ga*(1-a))[...,None])/np.maximum(A[...,None],1e-4),c); a=A
    h,w=a.shape; W,H=int(round(w/SS)),int(round(h/SS)); p=cv2.resize((c*a[...,None]).astype(np.float32),(W,H),interpolation=cv2.INTER_AREA); al=cv2.resize(a.astype(np.float32),(W,H),interpolation=cv2.INTER_AREA); c=np.where(al[...,None]>1e-4,p/np.maximum(al[...,None],1e-4),0)
    s=srgb(np.clip(c,0,1)); 
    # saydam piksellerin rengi komsudan alinir (kenarda koyu cizgi olmasin)
    im=np.dstack([s[...,::-1],al]); d=im.copy(); mk=(al>.02).astype(np.float32)
    for r in (2,4,8): b=cv2.blur(im[...,:3]*mk[...,None],(2*r+1,2*r+1)); n=cv2.blur(mk,(2*r+1,2*r+1))[...,None]; d[...,:3]=np.where((al[...,None]<=.02)&(n>1e-3)&(d[...,:3].sum(-1,keepdims=True)<=1e-6),b/np.maximum(n,1e-3),d[...,:3])
    d[...,3]=al; cv2.imwrite(f'ui/{ad}.png',(np.clip(d,0,1)*255+.5).astype(np.uint8)); return d
def dusen(a,dx,dy,b,g): M=np.float32([[1,0,dx*K],[0,1,dy*K]]); return cv2.GaussianBlur(cv2.warpAffine(a.astype(np.float32),M,(a.shape[1],a.shape[0])),(0,0),b*K)*g
def vida(X,Y,cx,cy,r,aci):      # yivli pirinc vida: (yukseklik, maske)
    d=np.hypot(X-cx,Y-cy); h=np.sqrt(np.maximum(1-(d/r)**2,0))*r*.55; a=np.radians(aci); yv=np.abs((X-cx)*np.sin(a)-(Y-cy)*np.cos(a)); h=h-np.where(yv<r*.17,r*.42,0)*(d<r*.92); return h,aa(d-r)

# ---------------- emaye tabela ----------------
def emaye(w,h,ad,renk,alt,krem='FBF1DC',kr=26,bor=12,cer=9,ic=15,cz=4.5,cen=26,vd=9,pay=14,parla=.88,cizgi=None,golge=True,vidalar=True):
    """w,h: tabela boyu; pay: golge icin kenar boslugu; bor: krem kenar, cer: pirinc cerceve, ic: cizginin kenardan uzakligi, cen: oyuk kose"""
    X,Y=izgara(w+2*pay,h+2*pay); X=X-pay; Y=Y-pay; d=ykd(X,Y,0,0,w,h,kr); A=aa(d)
    # yukseklik: pirinc boru cerceve, sonra krem dudak, sonra hafif bombeli alan
    t=np.clip(-d,0,None); H=np.where(t<cer,np.sqrt(np.maximum(1-((t-cer/2)/(cer/2))**2,0))*cer*.55,0); e=t-cer; dud=np.where(e>=0,3.2*np.exp(-((e-bor*.42)/(bor*.40))**2),0); H=H+dud
    df=t-cer-bor; H=H+np.where(df>0,2.2*(1-np.exp(-df/9)),0); nx=(X/w-.5)*2; ny=(Y/h-.5)*2; H=H+np.where(e>0,1,0)*6.0*(1-np.clip(ny,-1,1)**2*.9)*(h/330)
    # renk
    k=yum(0,1,Y/h)[...,None]; alan=lin(hx(renk))*(1-k)+lin(hx(alt))*k; kv=lin(hx(krem)); mk=aa(-df)[...,None]; alb=kv*(1-mk)+alan*mk
    x0=cer+bor+ic; dc=centik(X,Y,x0,x0,w-x0,h-x0,cen); mc=(aa(dc)*aa(-(dc+cz)))[...,None]; alb=alb*(1-mc)+(kv if cizgi is None else lin(hx(cizgi)))*mc
    met=aa(-(cer-t))*0.0+aa(t-cer); alb=alb*(1-met[...,None])+lin(hx('D9A24A'))*met[...,None]; par=np.where(t<cer,.82,parla)
    # emaye derinligi: kenara dogru koyulasir
    alb=alb*(1-.26*np.exp(-np.maximum(df,0)/16)[...,None]*mk)
    if vidalar:
        vx=cer+bor+ic+2; 
        for i,(cx,cy) in enumerate(((vx,vx),(w-vx,vx),(vx,h-vx),(w-vx,h-vx))): vh,vm=vida(X,Y,cx,cy,vd,(28,-40,70,15)[i]); g=np.exp(-np.maximum(np.hypot(X-cx-1.5,Y-cy-2.5)-vd,0)/3.0)*.45*(1-vm); alb=alb*(1-g[...,None]); H=H*(1-vm)+(vh+H.max())*vm; alb=alb*(1-vm[...,None])+lin(hx('E3B25A'))*vm[...,None]; met=np.maximum(met,vm); par=np.where(vm>.5,.80,par)
    ao=1-.45*np.exp(-np.abs(t-cer)/2.2)
    c=cizdir(H,alb,par,met,ao=ao)
    # pencere isigi: genis, yumusak capraz parilti (cok hafif)
    pr=np.exp(-((nx*.55*w/h+ny*.9+1.05)/.42)**2)*.075+np.exp(-((nx*.55*w/h+ny*.9+.30)/.07)**2)*.0
    c=c+(pr*(1-met))[...,None]*np.array([1.0,.98,.92])*mk
    g=None
    if golge: g=(hx('140702'),np.clip(dusen(A,2,8,5.5,.62)+dusen(A,1,2,1.4,.35),0,.85))
    return son(c,A,ad,g)

# ---------------- kahvehane kara tahtasi: oyunun ceviz+altin pencere cercevesi (ui_panel), icinde arduvaz ----------------
SANAT='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'
def tahta(ad='ev_tahta',renk='2B3A35',alt='1C2824'):
    p=cv2.imread(SANAT+'ui_panel.png',-1).astype(np.float32)/255; h,w=p.shape[:2]; rgb=p[...,2::-1]; hsv=cv2.cvtColor(rgb,cv2.COLOR_RGB2HSV)
    # parsomen ic: acik ve az doygun; cerceve icindeki en buyuk bagli bolge
    m=((hsv[...,2]>.66)&(hsv[...,1]<.62)).astype(np.uint8); n,lab,st,_=cv2.connectedComponentsWithStats(m,connectivity=4); m=(lab==lab[h//2,w//2]).astype(np.uint8); m=cv2.morphologyEx(m,cv2.MORPH_CLOSE,np.ones((9,9),np.uint8)); m=cv2.dilate(m,np.ones((3,3),np.uint8)); ma=cv2.GaussianBlur(m.astype(np.float32),(0,0),.9)
    yy,xx=np.mgrid[0:h,0:w].astype(np.float32); r=np.random.RandomState(4)
    k=(yy/h)[...,None]; z=lin(hx(renk))*(1-k)+lin(hx(alt))*k; g=gur(xx/260,yy/300)[...,0]; g2=gur(xx/90+.3,yy/420)[...,1]; z=z*(.82+.36*g+.12*g2)[...,None]
    # silinmis tebesir izi: genis yaylar
    iz=np.zeros((h,w),np.float32)
    for i in range(9): cx,cy=r.uniform(60,w-60),r.uniform(80,h-60); cv2.ellipse(iz,(int(cx),int(cy)),(int(r.uniform(70,150)),int(r.uniform(24,60))),r.uniform(-30,10),r.uniform(170,220),r.uniform(300,350),float(r.uniform(.3,1)),int(r.uniform(16,34)))
    iz=cv2.GaussianBlur(iz,(0,0),7)*(.5+gur(xx/40,yy/160)[...,0]); z=z+(iz*.030)[...,None]*np.array([.9,.95,.9])
    di=cv2.distanceTransform(m,cv2.DIST_L2,5); z=z*(1-.62*np.exp(-di/11))[...,None]; z=z*(1-.18*np.clip(((xx/w-.5)**2+(yy/h-.5)**2)*2,0,1))[...,None]
    o=lin(rgb)*(1-ma[...,None])+z*ma[...,None]; o=srgb(np.clip(o,0,1)); cv2.imwrite(f'ui/{ad}.png',(np.dstack([o[...,::-1],p[...,3]])*255+.5).clip(0,255).astype(np.uint8))
# ---------------- cekmece: on yuz ve arkadaki goz (notr ahsap; Unity'de masanin ahsap tonuyla carpilir) ----------------
def cekmece(w=204,h=112,pay=14):
    X,Y=izgara(w+2*pay,h+2*pay); X=X-pay; Y=Y-pay; d=ykd(X,Y,0,0,w,h,13); A=aa(d); t=-d
    H=5.5*(1-np.exp(-np.maximum(t,0)/4.5)); ig=ykd(X,Y,15,15,w-15,h-15,8); H=H-2.6*np.exp(-(ig/2.4)**2)+np.where(ig<0,1.6*(1-np.exp(ig/3.2)),0)
    alb,kab=ahsap(X,Y,o=.012,kay=(.31,.12)); ust=np.exp(-np.maximum(Y,0)/2.2); alb=alb*(1+.35*ust[...,None]); ao=1-.50*np.exp(-(ig/3.0)**2); c=cizdir(H,alb*.80,.40,0,ao=ao,kab=kab*.5); g=(hx('140702'),np.clip(dusen(A,1.5,8,5.0,.70)+dusen(A,.8,2,1.2,.35),0,.88)); return son(c,A,'ev_cekmece',g)
def dolapgoz(w=216,h=250,ust=54,goz=64,pay=0):
    """dolabin on yuzu: ustte tezgah pervazi, ortada karanlik goz (cekmecenin icinden yukari bakan bosluk), altta govde. 1 goz genisligi, yanlara dosenir"""
    X,Y=izgara(w,h); alb,kab=ahsap(X,Y,o=.012,kay=(.0,.55)); H=np.zeros_like(X); 
    # pervaz (yuvarlak on kenar)
    p=(Y<ust)&(Y>=ust-34); q=(Y-(ust-34))/34; H=np.where(p,7*np.sqrt(np.maximum(1-((q-.42)/.60)**2,0)),0); A=np.where(Y<ust-34,0,1.0); A=np.where(np.abs(Y-(ust-34))<1,aa((ust-34)-Y),A)
    gd=ykd(X,Y,12,ust+6,w-12,ust+goz+110,9); ic=aa(gd); H=H+np.where(gd<0,-10*(1-np.exp(gd/2.0)),0); ao=1-.70*np.exp(-np.maximum(Y-ust,0)/7)*(Y>ust); c=cizdir(H,alb*.62,.34,0,ao=ao,kab=kab*.4)
    # cekmece gozu: icerisi koyu ceviz (dikine damarli arka tahta), ustten ve yanlardan yumusak golge
    ar,_=ahsap(X,Y,yon='y',o=.016,kay=(.4,.15)); gy=yum(ust+2,ust+goz+26,Y); yn=1-.45*np.exp(-np.minimum(X-12,w-12-X)/9); kara=ar*(.055+.20*gy)[...,None]*yn[...,None]*np.array([1.04,.96,.90]); c=c*(1-ic[...,None])+kara*ic[...,None]; return son(c,A,'ev_dolap')
def etiket(w=170,h=52,pay=6):
    X,Y=izgara(w+2*pay,h+2*pay); X=X-pay; Y=Y-pay; d=ykd(X,Y,0,0,w,h,9); A=aa(d); t=-d; cer=6.5; H=np.where(t<cer,np.sqrt(np.maximum(1-((t-cer/2)/(cer/2))**2,0))*cer*.62,0); km=aa(t*0+(cer-t)) ; g=gur(X/60,Y/60)[...,0]; kag=lin(hx('F6E9CC'))*(.90+.14*g)[...,None]; kag=kag*(1-.42*np.exp(-np.maximum(t-cer,0)/4.5)*(.6+.4*yum(0,-1,(Y/h-.5)*2)))[...,None]
    alb=lin(hx('DDA94E'))*(1-km[...,None])+kag*km[...,None]; met=1-km; c=cizdir(H,alb,np.where(t<cer,.80,.08),met,ao=1-.4*np.exp(-np.abs(t-cer)/2)); g=(hx('140702'),np.clip(dusen(A,.8,2.4,1.6,.60),0,.8)); return son(c,A,'ev_etiket',g)
# ---------------- zincir: pirinc baklalar; dosenebilir ----------------
def zincir(w=30,h=150,ad='ev_zincir'):
    X,Y=izgara(w,h); cx=w/2; H=np.full_like(X,-9.0); L=30.0
    def yuz(y0):    # onden gorunen bakla: uzun halka
        yy=np.maximum(np.abs(Y-y0)-6.5,0); d=np.abs(np.hypot(X-cx,yy)-8.2); return np.where(d<2.7,np.sqrt(np.maximum(2.7**2-d**2,0)),-9)
    def yan(y0): yy=np.maximum(np.abs(Y-y0)-9.5,0); d=np.hypot(X-cx,yy); return np.where(d<2.9,np.sqrt(np.maximum(2.9**2-d**2,0))+1.6,-9)
    for i in range(-1,int(h/L)+2): H=np.maximum(H,yuz(i*L+7.5)); H=np.maximum(H,yan(i*L+22.5))
    A=np.clip((H+1.0)/1.2,0,1); A=(H>-1).astype(np.float32); alb=np.ones(X.shape+(3,))*lin(hx('D9A24A')); c=cizdir(np.maximum(H,0),alb,.80,1.0,ao=np.clip(.45+H/4,0,1)); g=(hx('140702'),np.clip(dusen(A,2,3.5,1.8,.55),0,.7)); return son(c,A,ad,g)
def kanca(w=58,h=58):
    X,Y=izgara(w,h); cx,cy=w/2,h/2-3; d=np.hypot(X-cx,Y-cy); r=19; A=aa(d-r); H=np.where(d<r,3+2.5*np.sqrt(np.maximum(1-(d/r)**2,0)),0)+3.2*np.exp(-((d-r+3)/1.8)**2); kv=np.hypot(X-cx,(Y-cy)); H=H+np.where(kv<9,np.sqrt(np.maximum(81-kv**2,0))*.8,0); alb=np.ones(X.shape+(3,))*lin(hx('DDA54C')); c=cizdir(H,alb,.80,1.0,ao=1-.4*np.exp(-((d-10)/2)**2)); g=(hx('140702'),np.clip(dusen(A,1.5,4,2.4,.6),0,.75)); return son(c,A,'ev_kanca',g)
# ---------------- sira fisi: ustu bordo (numara), alti krem (istenen cay); kenari tirtikli ----------------
def fis(w=132,h=218,ad='sira_fis',bordo='9C2030',koyu='6E1220',krem='FFF6E4',pay=10,bas=.46):
    X,Y=izgara(w+2*pay,h+2*pay); X=X-pay; Y=Y-pay; d=ykd(X,Y,0,0,w,h,14); n=9; aw=w/n; tr=np.minimum(np.hypot((X%aw)-aw/2,Y+1.5),np.hypot((X%aw)-aw/2,Y-h-1.5)); ty=h*bas; yn=np.minimum(np.hypot(X,Y-ty),np.hypot(X-w,Y-ty)); d=np.maximum(d,np.maximum(4.2-tr,8-yn)); A=aa(d)
    k=yum(0,ty,Y)[...,None]; ustr=lin(hx(bordo))*(1-k*.6)+lin(hx(koyu))*k*.6; g=gur(X/80,Y/80)[...,0]; alr=lin(hx(krem))*(.94+.08*g)[...,None]; m=aa(Y-ty)[...,None]; alb=ustr*m+alr*(1-m); dk=aa(np.abs(Y-ty)-.9)*((X%9)<5.2)*(yn>9); alb=alb*(1-dk[...,None])+lin(hx('E9C27A'))*dk[...,None]
    cz=aa(np.abs(ykd(X,Y,7,9,w-7,ty-7,8))-1.1)[...,None]; alb=alb*(1-cz)+lin(hx('E9B45A'))*cz; H=1.6*(1-np.exp(-np.maximum(-d,0)/2.0)); c=cizdir(H,alb,np.where(Y<ty,.45,.12),0.0); gl=(hx('140702'),np.clip(dusen(A,1.5,5,3.4,.55),0,.8)); return son(c,A,ad,gl)
def onizle(adlar,cik,zemin=(64,78,58),sut=4):
    L=[]
    for a in adlar: im=cv2.imread(f'ui/{a}.png',-1).astype(np.float32); im=im if im.shape[2]==4 else np.dstack([im,np.full(im.shape[:2],255,np.float32)]); al=im[...,3:]/255; L.append((im[...,:3]*al+np.array(zemin)*(1-al)).astype(np.uint8))
    rows=[]
    for i in range(0,len(L),sut): r=L[i:i+sut]; hh=max(x.shape[0] for x in r); rows.append(np.hstack([np.pad(x,((0,hh-x.shape[0]+12),(6,6),(0,0)),constant_values=60) for x in r]))
    W=max(r.shape[1] for r in rows); cv2.imwrite(cik,np.vstack([np.pad(r,((0,0),(0,W-r.shape[1]),(0,0)),constant_values=60) for r in rows]))
# ---------------- sirasi gelen fisin cevresindeki altin isik (musterinin yuzunu soldurmaz: yalniz kenarda) ----------------
def isik(w=132,h=218,pay=46,ad='sira_isik'):
    X,Y=izgara(w+2*pay,h+2*pay); X=X-pay; Y=Y-pay; d=ykd(X,Y,-3,-3,w+3,h+3,18); a=np.where(d<0,1.0,np.exp(-(np.maximum(d,0)/13.0)**1.5)); a=a*(1-.25*yum(0,30,d)); c=np.ones(X.shape+(3,))*lin(hx('FFCF5C')); c=c+(np.exp(-(np.maximum(d,0)/5.0)**2)*.35)[...,None]; return son(c,np.clip(a,0,1),ad)
# ---------------- kip gecisi: bordo-altin yildizli cini (dosenir) ----------------
def perde(ad='sira_perde',N=512):
    t=cv2.imread('dok/cini_sira.png',-1).astype(np.float32)/255; z=np.ones(t.shape[:2]+(3,))*lin(hx('5A101D')); m=t[...,2:3]*.36; z=z*(1-m)+lin(hx('B88030'))*m; m=t[...,1:2]*.40; z=z*(1-m)+lin(hx('E0C48C'))*m; z=z*(1-.40*t[...,0:1]); y,x=np.mgrid[0:N,0:N]/N; z=z*(.90+.16*gur(x*2,y*2)[...,:1]); cv2.imwrite(f'ui/{ad}.png',(srgb(np.clip(z,0,1))[...,::-1]*255+.5).astype(np.uint8))
# ---------------- tabela susu: ince altin dal + lale (OYNA yazisinin iki yani) ----------------
def tabelasus(w=150,h=84,ad='ev_sus'):
    import cairocffi as cairo; from desen import lale,yaprak
    W_,H_=int(w*K),int(h*K); s_=cairo.ImageSurface(cairo.FORMAT_ARGB32,W_,H_); c=cairo.Context(s_); c.scale(K,K); c.set_source_rgba(1,1,1,1); c.set_line_cap(cairo.LINE_CAP_ROUND); m=h/2
    c.set_line_width(3.2); c.move_to(4,m+2); c.curve_to(36,m+20,60,m-20,92,m); c.stroke(); c.set_line_width(2.6); c.move_to(58,m-4); c.curve_to(48,m-30,26,m-30,24,m-16); c.curve_to(23,m-7,34,m-6,35,m-13); c.stroke(); c.move_to(50,m+4); c.curve_to(56,m+30,80,m+32,84,m+18); c.curve_to(86,m+9,75,m+7,73,m+14); c.stroke()
    lale(c,90,m,34,math.pi/2); yaprak(c,72,m-3,20,.55); yaprak(c,40,m+7,17,2.55); yaprak(c,22,m+6,15,.35); c.arc(6,m+2,3.6,0,7); c.fill()
    a=np.frombuffer(bytes(s_.get_data()),np.uint8).reshape(H_,s_.get_stride()//4,4)[:,:W_,3].astype(np.float32)/255; col=np.ones(a.shape+(3,))*lin(hx('F2CB78')); return son(col*1.0,a,ad,(hx('06301C'),dusen(a,0,2.2,.9,.55)))
import math
if __name__=='__main__':
    ne=sys.argv[1:]
    I={'ev_tabela':lambda: emaye(480,344,'ev_tabela','23935A','0E5636'),
       'sira_levha':lambda: emaye(420,122,'sira_levha','A32233','6B0F1D',kr=22,bor=8,cer=7,ic=9,cz=3.2,cen=16,vd=6,cizgi='F0C46A',krem='F6E3BE'),
       'sira_serit':lambda: emaye(420,128,'sira_serit','5C1520','33080F',kr=26,bor=3,cer=8,ic=6,cz=2.0,cen=0.1,vd=6,cizgi='C98F3E',krem='E9BE6E',vidalar=False,parla=.70),
       'sira_perde':perde,'sira_isik':isik,'ev_tahta':tahta,'ev_cekmece':cekmece,'ev_dolap':dolapgoz,'ev_etiket':etiket,'ev_zincir':zincir,'ev_kanca':kanca,'sira_fis':fis,'ev_sus':tabelasus}
    for k,f in I.items():
        if not ne or k in ne: f()
    onizle(list(I),'cik/ui1.png')
