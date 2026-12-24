# yeni ana sayfa ve "Sira Bende!" bolumunun 3B zemini (oyundaki CODunya / COMusteri olculeriyle)
import json,sys,math
from sahne import *
from kisi_sahne import kisi,TIP
ART='/K/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'
def ev(w=1080,h=2337,evTez=.508,cik='cik/yeni_ev.png',km=('dede','balikci','hanim'),skin='garden'):
    oran=w/h; H=10.8/oran; T=H/2; D=60; K=min(1.12,max(.6,H/23.4)); KK=min(1,.165*H/3.9); ct=T-.25*H; boy=.94*H; px=ct+(.5-evTez)*boy; ust=px+boy/2; yc=ust-.7*boy/23.4; d=DEKOR[skin]; L=[]
    zA=16; oA=(D+zA)/D; g=boy*oran*oA*1.10; hh=g*1920/1080; yu=yc+(ust-yc)*oA+.25; L.append(n('duzlem',0,yu-hh,zA,s=[g,hh,1],g='arka',golgesiz=1,u=dict(uUv=[1,1,0,0],uTon=[1,1,1,1]),doku=dict(tArka=[ART+d['bg']+'.png',1,0])))
    L.append(n('tezgah',0,ct,0,s=[1,K,K],ton=d['ah'])); L.append(n('duzlem',0,ct-1.12*K,-2.16*K,s=[18,.86*K,1],g='bez',golgesiz=1,u=dict(uBez=[3.4,18,0,0]),doku=dict(tBez=[f'dok/bez_{skin}.png',1,1])))
    hp=.60*H; L.append(n('duzlem',0,ct-.5*K-hp,1.76,s=[12.6,hp,1],g='panel',u=dict(uPan=[.42,hp,d['tip'],0],uP1=[*hx(d['p'][0]),.42],uP2=[*hx(d['p'][1]),1],uP3=[*hx(d['p'][2]),1]),doku=dict(tDesen=['dok/cini.png',1,1])))
    ms=.92*KK; sx=5.4-1.36*KK-.24; L+=[n('semaver',sx,ct,.9,-14,ms),n('demlik',sx,ct+2.90*ms,.9,-14,ms*.92),n('demlik_kapak',sx,ct+(2.90+.755*.92)*ms,.9,-14,ms*.92)]
    ks=KK*1.13; sag=5.4-2.72*KK; sol=-5.35; en=(sag-sol)/3; dur=((-.48,.66,-.74),(.48,.66,-.74))
    for i,a in enumerate(km):
        x=sol+en*(i+.5); kisi(L,x,ct-.62*ks,5.35,TIP[a],s=ks,r=(6,0,-5)[i],goz='goz_a',agiz=('agiz_g','agiz_a','agiz_g')[i],bk=(10,-6,12)[i],eller=dur); s=.335*ks; bardak(L,x+.02+.88*ks,ct+2.11*s,s,[2]*4,z=3.60,dal=0)
    dk=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',1,2]]; return dict(w=w,h=h,D=D,yc=yc,H=boy,ky=px,gun=[-.46,.62,-.70],gunR=[1.52,1.27,.98],gok=[.42,.39,.40],yer=[.27,.19,.14],zaman=2.0,yol=YOL,nesneler=L,dokular=dk,gOrta=[0,ct-3,0],gBoy=H/2+3,cik=cik)
DEKOR['sira']=dict(ah='4E2C1E',p=('7A1826','D9A447','F1DDB0'),bg='bg_sira',tip=0)
def sira(dur,w=1080,h=2337,tezF=.262,cik='cik/yeni_sira.png',km=('ogrenci','hanim','gezgin'),kisiK=1.0,tw=(0,0)):
    oran=w/h; H=10.8/oran; T=H/2; D=60; K=min(1.12,max(.6,H/23.4)); KK=min(1,.165*H/3.9); ct=T-tezF*H; yc=T-.7*H/23.4; d=DEKOR['sira']; L=[]; N=len(dur)
    zA=16; oA=(D+zA)/D; g=H*oran*oA*1.10; hh=g*1920/1080; yu=yc+(T-yc)*oA+.25; L.append(n('duzlem',0,yu-hh,zA,s=[g,hh,1],g='arka',golgesiz=1,u=dict(uUv=[1,1,0,0]),doku=dict(tArka=['ui/bg_sira.png',1,0])))
    L.append(n('tezgah',0,ct,0,s=[1,K,K],ton=d['ah'])); L.append(n('duzlem',0,ct-1.12*K,-2.16*K,s=[18,.86*K,1],g='bez',golgesiz=1,u=dict(uBez=[3.4,18,0,0]),doku=dict(tBez=['dok/bez_sira.png',1,1])))
    pr=math.ceil(N/2); bo=min(2.9,10.1/max(1,pr)); alt0=T-.862*H; B=[ct-(ct-alt0)*.505,alt0]; s=min(1.12,bo*.78/2.2,(B[0]-B[1])/5.0)
    ust=ct-.5*K
    for i,b in enumerate(B):
        L.append(n('raf',0,b,0,ton=d['ah'])); hp=ust-b; L.append(n('duzlem',0,b,1.70,s=[12.6,hp,1],g='panel',u=dict(uPan=[.42,hp,0,0],uP1=[*hx(d['p'][0]),.30],uP2=[*hx(d['p'][1]),1],uP3=[*hx(d['p'][2]),1]),doku=dict(tDesen=['dok/cini_sira.png',1,1]))); ust=b-.22
    for x in (-5.75,5.75): L.append(n('dikme',x,B[-1]-.2,0,s=[1,(ct-.4*K-B[-1])/10.2,1],ton=d['ah']))
    L.append(n('dolap',0,B[-1]-.22,0,ton=d['ah']))
    ks=KK*1.13*kisiK; en=11.0/3; dr=((-.48,.66,-.74),(.48,.66,-.74)); bas=[]
    for i,a in enumerate(km): x=(i-1)*en*1.02-.52*ks; kisi(L,x,ct-.62*ks,5.35,TIP[a],s=ks,r=(6,0,-5)[i],goz='goz_a',agiz=('agiz_a','agiz_g','agiz_g')[i],bk=(10,-6,12)[i],eller=dr); bas.append((x,ct-.62*ks,ks))
    ix=0
    for r in range(2):
        kal=N-ix; c=max(1,min(kal,min(pr,math.ceil(kal/(2-r)))))
        for j in range(c): x=(j-(c-1)*.5)*bo; bardak(L,x,B[r]+2.11*s,s,dur[ix]); ix+=1
    dk=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',1,2]]; return dict(w=w,h=h,D=D,yc=yc,H=H,gun=[-.46,.62,-.70],gunR=[1.50,1.08,.72],gok=[.36,.35,.50],yer=[.27,.17,.13],zaman=2.0,yol=YOL,nesneler=L,dokular=dk,gOrta=[0,0,0],gBoy=H/2+2.5,cik=cik,_bas=bas,_ct=ct,_yc=yc,_T=T)
if __name__=='__main__':
    A=[[5,11,3,13],[9,3,11,6],[9,5,11,13],[6,9,5,13],[5,6,6,3],[11,3,13,9],[],[]]
    json.dump([ev(evTez=.473),sira(A)],open('taslak.json','w'))
