# Acilis gorselleri (D&S ACILIS STANDARDI): oyunun kendi 3B cay ocagi. Onde buharı tuten buyuk tavsan kani cay (merkez %47), arkada gulen uc musteri, sagda semaver,
# ustte fenerler; amblem merkezi (540,1580), gorunen en 170 px. Dikey iPad y 240-1680, uzun telefon x 97-983 arasini gosterir; y 150-520 sakin (logo gelir).
# python3 acilis.py [olcek] -> ui/acilis_tam.png (1080x1920) + ui/acilis_yatay.png (2048x1536)
import sys,json,math,subprocess,os,numpy as np,cv2
import kit
from kit import *
from sahne import n,bardak,hx as _hx,YOL,RENK,LB,UH
from sahne import DEKOR
from kisi_sahne import kisi,TIP
hx=_hx; RENK[20]='8E220B'
ART='/K/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'; A='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'
def modeller():
    L=[]; r=np.random.RandomState(4)
    for i in range(-9,10): v=.92+.12*r.rand(); c='%02X%02X%02X'%tuple(min(255,int(q*v)) for q in (255,250,245)); L.append(kutu_((i*1.30,-1.30,-6.0),(1.27,.30,12),r=.045,seg=2,renk=c,mal=AHZ,par=.34,mask=1.0))
    L.append(kutu_((0,-1.12,-6.0),(27,.16,12),r=.02,renk='2B1A10',mal=DUZ,par=.05)); yaz('on_tahta',birles(L),'model',zemin=None,uzak=.5)
    p=[(.0,.02),(2.05,.02),(2.12,.04),(2.18,.10),(2.24,.20),(2.30,.235),(2.36,.235),(2.38,.205),(2.36,.18),(2.28,.12),(2.20,.02),(2.10,.0),(.0,.0)]
    yaz('acilis_tepsi',birles([donel_(p[::-1],n=72,sert=40,renk='E2B15C',mal=METAL,par=.74),simit_((0,0,.225),2.33,.035,n=72,m=8,renk='F4CE7E',mal=METAL,par=.86)]),'model',zemin=0,uzak=.5)
def sahne(w,h,H,ck,ycu,yatay=False,q=2,cik='cik/ac.png',D=30):
    """H: z=0'da gorunen boy (birim), ck: tezgah ustunun ekrandaki yeri (z=0, ustten oran), ycu: kameranin tezgahtan yuksekligi"""
    oran=w/h; T=H/2; ct=T-ck*H; yc=ct+ycu; d=DEKOR['garden']; L=[]
    zA=13; oA=(D+zA)/D; g=max(H*oran,H*1080/1920*(1.0 if not yatay else 1.0))*oA*1.06; hh=g*1920/1080; ust=yc+(T-yc)*oA+.2
    L.append(n('duzlem',0,ust-hh,zA,s=[g,hh,1],g='arka',golgesiz=1,u=dict(uUv=[1,1,0,0]),doku=dict(tArka=['ui/acilis_arka.png',1,0])))
    L.append(n('tezgah',0,ct,0,s=[1.6 if yatay else 1,1,1],ton=d['ah'])); L.append(n('duzlem',0,ct-1.12,-2.16,s=[29 if yatay else 18,.86,1],g='bez',golgesiz=1,u=dict(uBez=[3.4*(1.6 if yatay else 1),18*(1.6 if yatay else 1),0,0]),doku=dict(tBez=['dok/bez_garden.png',1,1]))); L.append(n('on_tahta',0,ct-.55,0,ton='5C3820'))
    # kahraman: pirinc tepside tavsan kani cay
    s=1.18; hz=-.35; L.append(n('acilis_tepsi',0,ct,hz,s=.86)); by=ct+.03; bardak(L,0,by+2.11*s,s,[20]*4,z=hz)
    for x,z,r in ((1.02,-.62,18),(1.18,-.18,-24)): L.append(n('kup',x*1.0,by+.52,hz+z*1.0-.2,r=r,s=.62))
    # musteriler
    ks=1.36
    K=((-2.96,5.3,'dede',10,('agiz_a','goz_a'),((-.48,.66,-.74),(.48,.66,-.74)),(0,0)),(-1.53,5.9,'ogrenci',-6,('agiz_a','goz_k'),((-.48,.66,-.74),(.48,.66,-.74)),(0,0)),(1.80,5.4,'balikci',-9,('agiz_a','goz_a'),((-.48,.66,-.74),(.48,.66,-.74) if not yatay else (1.00,2.05,-.42)),(0,0)))
    if yatay: K=K+((-5.6,5.5,'teyze',12,('agiz_a','goz_a'),((-.48,.66,-.74),(.48,.66,-.74)),(0,0)),)
    for x,z,a,bk,(ag,gz),el,tw in K: kisi(L,x,ct-.62*ks,z,TIP[a],s=ks,r=-x*1.6,goz=gz,agiz=ag,bk=bk,eller=el,bx=-3)
    ms=1.12 if not yatay else 1.16; sx=3.86 if not yatay else 5.0; sz=3.0; L+=[n('semaver',sx,ct,sz,-14,ms),n('demlik',sx,ct+2.90*ms,sz,-14,ms*.92),n('demlik_kapak',sx,ct+(2.90+.755*.92)*ms,sz,-14,ms*.92)]
    dk=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',1,2]]; o=dict(w=w*q,h=h*q,D=D,yc=yc,H=H,gun=[-.46,.62,-.70],gunR=[1.52,1.27,.98],gok=[.44,.41,.42],yer=[.29,.20,.15],zaman=2.0,yol=YOL,nesneler=L,dokular=dk,gOrta=[0,ct-1,0],gBoy=9.5 if not yatay else 12,cik=cik)
    # buharin cikacagi yer (cay yuzeyi) ekranda
    yz=by+2.11*s+(LB+4*UH)*s; f=D/(D+hz); o['_buhar']=((.5)*w,(T-(yc+(yz-yc)*f))/H*h,s*f/H*h); return o
def arka():
    im=cv2.imread(A+'bg_garden.png').astype(np.float32); b=cv2.GaussianBlur(im,(0,0),5.0); y=np.linspace(0,1,im.shape[0])[:,None,None]; k=np.clip((y-.10)/.12,0,1); o=im*(1-k)+b*k; cv2.imwrite('ui/acilis_arka.png',np.clip(o,0,255).astype(np.uint8))
def buhar(I,x,y,b):
    """cay yuzeyinden kivrilarak yukselen teller (oyunun kendi buhar cizimi fx_wisp); b: 1 birimin piksel boyu"""
    w0=cv2.imread(A+'fx_wisp.png',-1).astype(np.float32); al=w0[...,3]>10; ys,xs=np.where(al); w0=w0[ys.min():ys.max()+1,xs.min():xs.max()+1]; h,w=I.shape[:2]
    for dx,dy,bo,ter,aci,g in ((-.46,-.05,1.15,1,4,.42),(.46,-.10,1.25,-1,-5,.40),(.02,.05,1.70,1,-2,.62)):
        k=bo*b/w0.shape[0]; p=cv2.resize(w0,(int(w0.shape[1]*k*.86),int(w0.shape[0]*k)),interpolation=cv2.INTER_AREA if k<1 else cv2.INTER_CUBIC); p=p[:,::ter]; ph,pw=p.shape[:2]; pad=int(.25*ph); p=cv2.copyMakeBorder(p,pad,pad,pad,pad,cv2.BORDER_CONSTANT,value=(255,255,255,0)); M=cv2.getRotationMatrix2D((p.shape[1]/2,p.shape[0]/2),aci,1); p=np.clip(cv2.warpAffine(p,M,(p.shape[1],p.shape[0])),0,255); u=np.linspace(0,1,p.shape[0])[:,None]; a_=p[...,3]/255*g*np.clip((1-u)/.35,0,1)*np.clip(u/.30,0,1)**.8; a_=cv2.GaussianBlur(a_.astype(np.float32),(0,0),b*.012)
        x0=int(x+dx*b-p.shape[1]/2); y1=int(y-dy*b)+pad; y0=y1-p.shape[0]; ya,xa=max(0,y0),max(0,x0); yb,xb=min(h,y1),min(w,x0+p.shape[1]); P=I[ya:yb,xa:xb]; q=a_[ya-y0:yb-y0,xa-x0:xb-x0][...,None]; c=p[ya-y0:yb-y0,xa-x0:xb-x0,:3]*.25+np.array([236,246,255],np.float32)*.75; I[ya:yb,xa:xb]=P*(1-q)+c*q
    return I
def amblem(I,x,y,en):
    m=cv2.imread('/home/claude/pati/tools/art/dsco_amblem.png',-1).astype(np.float32); al=m[...,3]>24; ys,xs=np.where(al); m=m[ys.min():ys.max()+1,xs.min():xs.max()+1]; en=int(en); bo=round(m.shape[0]*en/m.shape[1]); a=cv2.resize(m[...,3:]/255,(en,bo),interpolation=cv2.INTER_AREA); c=cv2.resize(m[...,:3]*(m[...,3:]/255),(en,bo),interpolation=cv2.INTER_AREA); h,w=I.shape[:2]; k=en/170; x0,y0=int(round(x-en/2)),int(round(y-bo/2)); al=np.zeros((h,w),np.float32); al[y0:y0+bo,x0:x0+en]=a; M=np.float32([[1,0,0],[0,1,7*k]]); g=cv2.GaussianBlur(cv2.warpAffine(al,M,(w,h)),(0,0),8*k)*.70; I=I*(1-g[...,None])+np.array([6,12,26],np.float32)*g[...,None]; P=I[y0:y0+bo,x0:x0+en]; I[y0:y0+bo,x0:x0+en]=P*(1-a[...,None])+c; return I
def isle(o,ad,w,h,am):
    I=cv2.imread(o['cik']).astype(np.float32); I=cv2.resize(I,(w,h),interpolation=cv2.INTER_AREA); x,y,b=o['_buhar']; I=buhar(I,x,y-4,b); 
    yy=np.linspace(0,1,h)[:,None,None]; xx=np.linspace(-1,1,w)[None,:,None]; v=1-.30*np.clip((yy-.70)/.30,0,1)-.16*np.clip((.14-yy)/.14,0,1); v=v*(1-.16*np.clip(np.abs(xx)-.55,0,1)); I=I*v
    I=amblem(I,*am); cv2.imwrite(f'ui/{ad}.png',np.clip(I,0,255).astype(np.uint8),[16,9]); print(ad,os.path.getsize(f'ui/{ad}.png')//1024,'KB')
if __name__=='__main__':
    q=float(sys.argv[1]) if len(sys.argv)>1 else 2; q=int(q) if q>=1 else q
    if not os.path.exists('model/on_tahta.bytes') or 'model' in sys.argv: modeller()
    arka(); a=sahne(1080,1920,14.6,.612,6.4,q=q,cik='cik/ac_t.png'); b=sahne(2048,1536,12.6,.600,5.6,True,q=1,cik='cik/ac_y.png'); json.dump([{k:v for k,v in x.items()} for x in ((a,b) if 'yok' not in sys.argv else (a,))],open('acilis.json','w')); print(subprocess.run(['node','sah.js','acilis.json'],capture_output=True,text=True).stdout[-300:])
    isle(a,'acilis_tam',1080,1920,(540,1580,170))
    if 'yok' not in sys.argv: isle(b,'acilis_yatay',2048,1536,(1024,1264,136))
