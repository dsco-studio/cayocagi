"""Lokum tanitim videosundaki gomulu yazilari siler: 886x1920 sessiz video + efekt sesi (muzik cikarilmis).
Yazi seridi (y 446-548) oyun ekranlarinda sabittir: yazisiz tek kareden (96) geri konur; tepsi donerken seridin icine giren tahta kosesi aciyla yeniden cizilir."""
import cv2,numpy as np,subprocess,sys,wave
l=sys.argv[1]; V=f'/tmp/yt/lokum_{l}_dikey.mp4'; FPS=30; X0,X1=97,983; Y0,Y1=440,549
def kare(i): c=cv2.VideoCapture(V); c.set(cv2.CAP_PROP_POS_FRAMES,i); ok,a=c.read(); return a[:,X0:X1].copy()
c=cv2.VideoCapture(V); K=[]
while len(K)<438:
    ok,a=c.read(); K.append(a[:,X0:X1].copy())
def alt(a): m=a[Y0:Y1].astype(np.int16); return int(((m[...,2]>150)&(m[...,1]>105)&(m[...,0]<130)&(m[...,2]-m[...,0]>60))[14:92].sum())
s=[alt(a) for a in K]; t96=min(range(90,102),key=lambda i:s[i]); print(l,'temiz kare',t96,s[t96]); TS=K[t96][Y0:Y1].copy()
import os
if l=='tr': np.save('serit.npy',TS)
else: TS=np.load('serit.npy')   # Ingilizce kayitta tam yazisiz kare yok; zemin ayni
# donme: tahta kutusu
bx,by,bw,bh=0,539,886,882; ref=K[205]; tahta=ref[by:by+bh,bx:bx+bw].copy(); cx,cy=bx+bw/2,by+bh/2; print('ref')
arka=TS.copy()           # donme sirasinda sabit cerceve yok: 536 ve altini ustteki satirla doldur
for y in range(534-Y0,Y1-Y0): arka[y]=TS[533-Y0]
q=4
def don(a,olc=1.0):
    M=cv2.getRotationMatrix2D((cx,cy),-a,olc); im=np.zeros((1920,886,4),np.uint8); im[by:by+bh,bx:bx+bw,:3]=tahta; im[by:by+bh,bx:bx+bw,3]=255
    return cv2.warpAffine(im,M,(886,1920),flags=cv2.INTER_LINEAR)
hal=np.zeros((1920//2,886//2,4),np.uint8); _t=cv2.resize(tahta,(bw//2,bh//2),interpolation=cv2.INTER_AREA); hal[by//2:by//2+bh//2,bx//2:bx//2+bw//2,:3]=_t; hal[by//2:by//2+bh//2,bx//2:bx//2+bw//2,3]=255; hal[by//2+20:by//2+bh//2-20,bx//2+20:bx//2+bw//2-20,3]=0
def bul(a,k0,k1):   # yalniz cerceve halkasi: taslar donerken dogruldugu icin aciyi sasirtiyor
    f=cv2.resize(a,(443,960),interpolation=cv2.INTER_AREA).astype(np.int16)[285:760]; en=None
    def dene(ang,o=1.0): r=cv2.warpAffine(hal,cv2.getRotationMatrix2D((cx/2,cy/2),-ang,o),(443,960))[285:760]; m=r[...,3]>250; return np.abs(r[...,:3].astype(np.int16)-f).sum(2)[m].mean()
    for ad in (2.0,.25):
        u,v=k0,k1
        for ang in np.arange(u,v,ad) if ad==2.0 else np.arange(en[1]-2,en[1]+2.01,ad):
            d=dene(ang)
            if en is None or d<en[0]: en=(d,ang)
    return en
donen={}; on=0.; bitti=False
for i in range(206,245):
    e=bul(K[i],-1,40) if on<3 else bul(K[i],max(25,on-14),min(118,on+36))
    if on>=60 and not bitti:            # tepsi yerine oturunca oyun cerceveyi duz (0 derece) cizer
        z=bul(K[i],-1,1)
        if z[0]<60: bitti=True
    if bitti: e=(0,0.)
    donen[i]=e; on=e[1] if not bitti else 0.
print([(i,round(float(e[0])),float(e[1])) for i,e in donen.items()])
np.save(f'donen_{l}.npy',np.array([(i,e[0],e[1]) for i,e in donen.items()]))
def ince(a,ang0):   # aci + olcek (donerken tepsi hafifce kuculup buyur)
    en=None
    for ad,do,so in ((1.5,6,(.84,.88,.92,.96,1.0,1.04)),(.5,1.5,None),(.2,.5,None)):
        A0,O0=(ang0,1.0) if en is None else en[1:]
        for o in (so or (O0-.02,O0-.01,O0,O0+.01,O0+.02)):
            for g in np.arange(A0-do,A0+do+.01,ad):
                d=dene2(a,g,o)
                if en is None or d<en[0]: en=(d,g,o)
    return en
def dene2(a,ang,o):
    r=cv2.warpAffine(hal,cv2.getRotationMatrix2D((cx/2,cy/2),-ang,o),(443,960))[285:760]; m=r[...,3]>250; return np.abs(r[...,:3].astype(np.int16)-a).sum(2)[m].mean()
# --- uygula ---
ilk=next(i for i in sorted(donen) if donen[i][1]>3); son_=next(i for i in range(ilk+5,245) if donen[i][1]<.01); print('donme',ilk,son_)
def yazmaske(a):   # gomulu yazi: serit icinde sari harf + lacivert kontur (genisletilmis)
    m=a[Y0:Y1].astype(np.int16); h=((m[...,2]>140)&(m[...,1]>95)&(m[...,2]-m[...,0]>50)).astype(np.uint8); return h
cik=[]
for i,a in enumerate(K):
    a=a.copy()
    if ilk<=i<son_:
        e=ince(cv2.resize(K[i],(443,960),interpolation=cv2.INTER_AREA).astype(np.int16)[285:760],donen[i][1]); print(i,[round(float(x),2) for x in e],end=' '); r=don(e[1],e[2])[Y0:Y1]; al=r[...,3:4].astype(np.float32)/255; a[Y0:Y1]=(r[...,:3]*al+arka*(1-al)).astype(np.uint8)
        # kenar isigi: serit ile alttaki gercek goruntu arasinda 3 satir yumusat
    else: a[Y0:Y1]=TS
    cik.append(a)
import pickle
w=cv2.VideoWriter(f'temiz_{l}.avi',cv2.VideoWriter_fourcc(*'MJPG'),FPS,(886,1920)); w.set(cv2.VIDEOWRITER_PROP_QUALITY,96)
for a in cik: w.write(a)
w.release()
r=[cv2.resize(cik[i][300:1500],(300,406),interpolation=cv2.INTER_AREA) for i in list(range(ilk,ilk+13))+[son_]]
cv2.imwrite(f'/tmp/lktem_{l}.jpg',np.vstack([np.hstack(r[:7]),np.hstack(r[7:])]),[1,90])
