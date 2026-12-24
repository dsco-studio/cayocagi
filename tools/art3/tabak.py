import numpy as np, cv2
from scipy.optimize import least_squares
A='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'
def coz(ad):
    im=cv2.imread(A+ad+'.png',-1).astype(np.float32); al=im[...,3]
    xs=[];ys=[]
    for x in range(im.shape[1]):
        c=np.where(al[:,x]>190)[0]
        if len(c)>6: xs.append(x); ys.append(c.min())
    xs=np.array(xs,float); ys=np.array(ys,float); m=(xs>xs.min()+1)&(xs<xs.max()-1); xs=xs[m]; ys=ys[m]
    def f(p):
        cx,cy,a,b,t=p; c,s=np.cos(t),np.sin(t); X=(xs-cx)*c+(ys-cy)*s; Y=-(xs-cx)*s+(ys-cy)*c; r=np.hypot(X/a,Y/b); return (r-1)*b
    p=least_squares(f,[xs.mean(),ys.min()+75,(xs.max()-xs.min())/2,72,.0],loss='soft_l1',bounds=([200,40,200,40,-.12],[400,140,330,120,.12])).x; print(ad,np.round(p,2)); return im,p
def ust(ad,cik,kay,N=512):
    im,(cx,cy,a,b,t)=coz(ad); g=(np.arange(N)+.5)/N*2-1; X,Y=np.meshgrid(g,g); Y0=Y.copy(); R=np.hypot(X,Y); q=np.clip((R-.30)/(1-.30),0,1); q=1-q*q*(3-2*q); r=np.hypot(X,Y); Y=Y+kay*q; c,s=np.cos(t),np.sin(t); x=X*a*.997; y=Y*b*.99; mx=(cx+x*c-y*s).astype(np.float32); my=(cy+x*s+y*c).astype(np.float32); o=cv2.remap(im,mx,my,cv2.INTER_CUBIC,borderMode=cv2.BORDER_REPLICATE); o=np.clip(o,0,255)[...,:3]; 
    # kose bosluklarini kenar rengiyle doldur (mip sizintisi olmasin)
    f=np.minimum(1,.985/np.maximum(r,1e-6)); Yy=Y0; ix=np.clip(((X*f+1)/2*N),0,N-1).astype(np.float32); iy=np.clip(((Yy*f+1)/2*N),0,N-1).astype(np.float32); return cv2.remap(o.astype(np.float32),ix,iy,cv2.INTER_LINEAR).astype(np.uint8)
L=[]
for a,c,k in (('saucer','tabak',.13),('saucer_navy','tabak_navy',.13),('saucer_iznik','tabak_iznik',.17),('saucer_silver','tabak_silver',.24)):
    o=ust(a,c,k); cv2.imwrite(f'dok/{c}.png',o); L.append(cv2.resize(o,(380,380),interpolation=cv2.INTER_AREA))
cv2.imwrite('cik/tb.jpg',np.hstack(L))
# sade (kirmizi) tabak: sol yandaki en temiz dilim aynalanarak tam tur
o=cv2.imread('dok/tabak.png'); N=512; g=(np.arange(N)+.5)/N*2-1; X,Y=np.meshgrid(g,g); r=np.hypot(X,Y); t=np.arctan2(Y,-X); d=np.pi/8; q=np.abs(((t+d)%(2*d))-d)+np.radians(2); q=q*1.0; mx=((-r*np.cos(q)+1)/2*N).astype(np.float32); my=((r*np.sin(q)+1)/2*N).astype(np.float32); o=cv2.remap(o,mx,my,cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE); cv2.imwrite('dok/tabak.png',o); cv2.imwrite('cik/tb0.jpg',o)
