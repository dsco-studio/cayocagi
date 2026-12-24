# Cay Ocagi 3.0 dokulari: ortam (cam/metal yansimasi), tabak ustleri, cam bezemeleri, cini, bez/kilim seritleri, parcacik
import numpy as np, cv2, math, cairocffi as cairo
A='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'
rng=np.random.RandomState(7)
# --- ortam haritasi (enlem-boylam, 512x256, dogrusal degil sRGB; alfa = parlaklik carpani /4) ---
def ortam():
    W,H=512,256; u=(np.arange(W)+.5)/W; v=(np.arange(H)+.5)/H; uu,vv=np.meshgrid(u,v); y=np.sin((.5-vv)*np.pi); az=(uu-.5)*2*np.pi   # az=0: +z (ileri), kamera arkasi az=pi
    c=np.zeros((H,W,3),np.float32)
    ust=np.array([.30,.17,.09]); orta=np.array([.62,.38,.20]); alt=np.array([.20,.11,.06]); k=np.clip(y,0,1)[...,None]; k2=np.clip(-y,0,1)[...,None]
    c+=orta*(1-k)*(1-k2)+ust*k+alt*k2
    c*=(.82+.18*np.cos(az*3+1)[...,None])
    def kutu(a0,a1,y0,y1,renk,yum=.05):   # yumusak kenarli isikli dikdortgen
        d=np.angle(np.exp(1j*(az-(a0+a1)/2))); w=(a1-a0)/2; m=np.clip((w-np.abs(d))/yum+.5,0,1)*np.clip((y-y0)/yum+.5,0,1)*np.clip((y1-y)/yum+.5,0,1); return m[...,None]*np.array(renk)
    # kameranin arkasinda soldan buyuk pencere (serin beyaz), sagdan ince uzun pencere (ilik), tepede sicak serit
    # pencereler tavandan yere iner: bardagin asagi bakan (agza dogru acilan) yuzu de isigi yakalasin, serit kesilmesin
    sol=(.62+.38*np.clip((y+.75)/.9,0,1))[...,None]; p=kutu(-2.50,-2.14,-.93,.86,[3.9,3.9,3.9],.03); cizgi=(np.abs(y-.18)<.016)|(np.abs(y+.46)<.014); p*=np.where(cizgi,.35,1)[...,None]; c+=p*sol; c+=kutu(-2.02,-1.93,-.90,.80,[2.2,2.1,2.0],.03)*sol
    p=kutu(1.86,2.02,-.91,.82,[3.2,2.8,2.2],.03); c+=p*sol
    c+=kutu(-.55,.55,.55,.72,[1.5,1.0,.5],.08)
    for a,yy,r,s in [(-1.2,.55,.07,2.8),(-.75,.42,.05,2.0),(.9,.5,.07,2.6),(1.35,.36,.05,1.8),(2.7,.6,.06,2.2),(-3.0,.62,.05,1.6),(.2,.33,.04,1.4)]:
        d=np.angle(np.exp(1j*(az-a)))*np.sqrt(np.maximum(1-yy*yy,.1)); q=np.exp(-((d/r)**2+((y-yy)/r)**2)); c+=q[...,None]*np.array([1.0,.66,.30])*s
    m=np.maximum(c.max(-1,keepdims=True),1e-4); al=np.clip(m/4,1/255,1); rgb=np.clip(c/(al*4),0,1); s=np.where(rgb<=.0031308,rgb*12.92,1.055*rgb**(1/2.4)-.055)
    im=np.concatenate([s[...,::-1],np.sqrt(al)],-1); cv2.imwrite('dok/ortam.png',(im*255+.5).astype(np.uint8))
    cv2.imwrite('cik/ortam_bak.png',(np.clip(c/2.2,0,1)[...,::-1]**(1/2.2)*255).astype(np.uint8))
# --- tabaklar: egik elips -> tepeden 512 kare ---
def tabak(ad,cik):
    im=cv2.imread(A+ad+'.png',-1).astype(np.float32); al=im[...,3]; ys,xs=np.where(al>200); x0,x1,y0,y1=xs.min(),xs.max(),ys.min(),ys.max()
    # ust yuzey elipsi: genislik tum, yukseklik alt kenar kalinligi haric
    cx=(x0+x1)/2; rx=(x1-x0)/2; col=al[:,int(cx)]>200; yy=np.where(col)[0]; top,bot=yy.min(),yy.max(); kal=(bot-top)*.075; ry=(bot-top-kal)/2; cy=top+ry
    N=512; g=(np.arange(N)+.5)/N*2-1; X,Y=np.meshgrid(g,g); r=np.hypot(X,Y)
    # hafif perspektif: uzak taraf kisalir
    p=.10; yp=Y/(1+p*(-Y)); mx=(cx+X*rx*.995*(1+p*.35*Y)).astype(np.float32); my=(cy+yp*ry*.985).astype(np.float32); o=cv2.remap(im,mx,my,cv2.INTER_CUBIC,borderMode=cv2.BORDER_REPLICATE); o=np.clip(o,0,255)
    # goruntudeki pismis isik gecisini yumusat: buyuk olcekli parlaklik duzelt
    rgb=o[...,:3]; l=rgb.max(-1); 
    return o,r
ortam()
for a,c in (('saucer','tabak'),('saucer_navy','tabak_navy'),('saucer_iznik','tabak_iznik'),('saucer_silver','tabak_silver')):
    o,r=tabak(a,c); cv2.imwrite(f'dok/{c}.png',o[...,:3].astype(np.uint8))
# --- cam bezemesi: altin / kazima (sade camdan fark) ---
g=cv2.imread(A+'glass.png',-1).astype(np.float32)
for a in ('gold','etched'):
    d=cv2.imread(A+f'glass_{a}.png',-1).astype(np.float32); m=np.abs(d[...,:3]*d[...,3:]/255-g[...,:3]*g[...,3:]/255).max(-1); m[:190]=0; m[640:]=0; m=cv2.GaussianBlur(m,(0,0),.8); al=np.clip((m-22)/60,0,1)
    if a=='gold': rgb=d[...,:3]*1.0
    else: rgb=np.full_like(d[...,:3],245)
    o=np.dstack([rgb,al*255]); cv2.imwrite(f'dok/bezeme_{a}.png',o.astype(np.uint8)); print(a,(al>.3).mean())
k=[cv2.resize(cv2.imread(f'dok/{c}.png'),(300,300)) for c in ('tabak','tabak_navy','tabak_iznik','tabak_silver')]; b=[cv2.resize(cv2.imread(f'dok/bezeme_{a}.png',-1),(150,300)) for a in ('gold','etched')]; b=[(x[...,:3]*(x[...,3:]/255.)+90*(1-x[...,3:]/255.)).astype(np.uint8) for x in b]
cv2.imwrite('cik/dk1.png',np.hstack(k+b+[cv2.resize(cv2.imread('cik/ortam_bak.png'),(600,300))]))
