# Google Play one cikan gorsel zemini (1024x500, 2 kat cizilir): oyunun kendi 3B cay ocagi, solda logo ve serit icin sakin alan. python3 one_cikan.py -> ui/one_cikan.png
import json,subprocess,cv2,numpy as np
from acilis import *
def one(w=2048,h=1000,H=8.7,ck=.835,ycu=3.5,dx=3.15,q=1,cik='cik/one.png',D=30):
    oran=w/h; T=H/2; ct=T-ck*H; yc=ct+ycu; d=DEKOR['garden']; L=[]
    zA=13; oA=(D+zA)/D; g=H*oran*oA*1.06; hh=g*1920/1080; ust=yc+(T-yc)*oA+.2
    L.append(n('duzlem',0,ust-hh+1.2,zA,s=[g,hh,1],g='arka',golgesiz=1,u=dict(uUv=[1,1,0,0]),doku=dict(tArka=['ui/acilis_arka.png',1,0])))
    L.append(n('tezgah',0,ct,0,s=[1.7,1,1],ton=d['ah'])); L.append(n('duzlem',0,ct-1.12,-2.16,s=[30,.86,1],g='bez',golgesiz=1,u=dict(uBez=[3.4*1.6,18*1.6,0,0]),doku=dict(tBez=['dok/bez_garden.png',1,1])))
    L.append(n('on_tahta',0,ct-.55,0,ton='5C3820'))
    s=1.18; hz=-.35; L.append(n('acilis_tepsi',dx,ct,hz,s=.86)); by=ct+.03; bardak(L,dx,by+2.11*s,s,[20]*4,z=hz)
    for x,z,r in ((1.02,-.62,18),(1.18,-.18,-24)): L.append(n('kup',dx+x,by+.52,hz+z-.2,r=r,s=.62))
    ks=1.40
    K=((-3.35,5.3,'dede',12,('agiz_a','goz_a'),((-.48,.66,-.74),(.48,.66,-.74)),(0,0)),(-1.75,5.9,'ogrenci',-6,('agiz_a','goz_k'),((-.48,.66,-.74),(.48,.66,-.74)),(0,0)),(2.05,5.4,'balikci',-9,('agiz_a','goz_a'),((-.48,.66,-.74),(1.00,2.05,-.42)),(0,0)))
    for x,z,a,bk,(ag,gz),el,tw in K: kisi(L,dx+x,ct-.62*ks,z,TIP[a],s=ks,r=-(dx+x)*1.2,goz=gz,agiz=ag,bk=bk,eller=el,bx=-3)
    ms=1.16; sx=dx+4.75; sz=3.0; L+=[n('semaver',sx,ct,sz,-14,ms),n('demlik',sx,ct+2.90*ms,sz,-14,ms*.92),n('demlik_kapak',sx,ct+(2.90+.755*.92)*ms,sz,-14,ms*.92)]
    dk=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',1,2]]; o=dict(w=w*q,h=h*q,D=D,yc=yc,H=H,gun=[-.46,.62,-.70],gunR=[1.52,1.27,.98],gok=[.44,.41,.42],yer=[.29,.20,.15],zaman=2.0,yol=YOL,nesneler=L,dokular=dk,gOrta=[0,ct-1,0],gBoy=12,cik=cik)
    yz=by+2.11*s+(LB+4*UH)*s; f=D/(D+hz); o['_buhar']=((.5+dx*f/(H*oran))*w,(T-(yc+(yz-yc)*f))/H*h,s*f/H*h); return o
if __name__=='__main__':
    o=one(); json.dump([{k:v for k,v in o.items()}],open('one.json','w')); r=subprocess.run(['node','sah.js','one.json'],capture_output=True,text=True); print([l for l in (r.stdout+r.stderr).split('\n') if l and 'proxy' not in l and 'accounts' not in l][:6])
    I=cv2.imread(o['cik']).astype(np.float32); h,w=I.shape[:2]; x,y,b=o['_buhar']; I=buhar(I,x,y-4,b); xx=np.linspace(0,1,w)[None,:,None]; yy=np.linspace(0,1,h)[:,None,None]
    I=I*(1-.42*np.clip((.52-xx)/.30,0,1)*1.0)*(1-.18*np.clip((yy-.86)/.14,0,1)); cv2.imwrite('ui/one_cikan.png',np.clip(I,0,255).astype(np.uint8)); print(I.shape)
