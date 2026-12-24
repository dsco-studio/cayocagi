# UI'daki renkli cay (glass_mask): duz beyaz yerine 3B cayin isigiyla golgelenmis beyaz -> renkle carpilinca hacimli durur
import cv2,numpy as np,json,subprocess
from sahne import n,ic_r,LB,UH,YOL
A='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'
s=1.0; K=[[.86,.86,.86,0]]*1; S=[LB-.1,LB+4*UH]; u=dict(uKat=[*K,*[[0,0,0,0]]*5],uSin=[(S+[9]*8)[:4],(S+[9]*8)[4:8]],uYuk=[0,1,0,1],uMrk=[0,0,0,0],uDal=[0,ic_r(S[-1]),0,0])
L=[n('bardak_ic',0,0,0,g='cay',say=1,on=1,yuz='arka',s=s,u=dict(u,uCayT=[0,1,0,0])),n('bardak_ic',0,0,0,g='cay',say=1,on=1,s=s,u=dict(u,uCayT=[1,1,0,0]))]
o=dict(w=880,h=1760,D=60,yc=12,H=4.4,gun=[-.46,.62,-.70],gunR=[1.1,1.06,1.0],gok=[.52,.52,.54],yer=[.34,.32,.31],zaman=2.0,yol=YOL,nesneler=L,dokular=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',0,2]],gOrta=[0,0,0],gBoy=6,arka=[0,0,0],cik='cik/mask.png')
json.dump([o],open('mask.json','w')); print(subprocess.run(['node','sah.js','mask.json'],capture_output=True,text=True).stdout[:200])
r=cv2.imread('cik/mask.png').astype(np.float32).mean(-1)/255; al=(r>.02); bb=np.argwhere(al); y0,x0=bb.min(0); y1,x1=bb.max(0); print('3B kutu',y0/2,y1/2,x0/2,x1/2); k=r[y0:y1+1,x0:x1+1]
import subprocess as sp; sp.run(['git','-C','/home/claude/cayocagi','checkout','--','CayOcagi/Assets/CayOcagi/Resources/Art/glass_mask.png'])
m=cv2.imread(A+'glass_mask.png',-1); b2=np.argwhere(m[...,3]>8); Y0,X0=b2.min(0); Y1,X1=b2.max(0); k=cv2.resize(k,(X1-X0+1,Y1-Y0+1),interpolation=cv2.INTER_AREA)
# satir satir genislik esitle (siluetler birebir ayni degil)
o2=np.ones((880,440),np.float32); al2=m[...,3]>8
for y in range(Y0,Y1+1):
    q=np.where(al2[y])[0]; src=k[y-Y0]; w=np.where(src>.03)[0]
    if len(q)<4 or len(w)<4: o2[y]=o2[y-1]; continue
    o2[y,q[0]:q[-1]+1]=np.interp(np.linspace(w[0]+1,w[-1]-1,q[-1]-q[0]+1),np.arange(len(src)),src)
for y in range(Y0,Y0+48): o2[y]=o2[Y0+52]*(1.06 if y>Y0+6 else 1.0)
v=np.percentile(o2[al2],92); g=np.clip(o2/v,0,1); g=cv2.GaussianBlur(g,(0,0),1.2); g=.34+.66*g; m[...,:3]=np.where(al2[...,None],(g[...,None]*255),255).astype(np.uint8)
cv2.imwrite(A+'glass_mask.png',m)
def on(c):
    a=cv2.imread(A+'glass.png',-1).astype(np.float32); c=np.array(c[::-1],np.float32)/255; t=np.full((880,440,3),(205,228,240),np.float32); am=m[...,3:].astype(np.float32)/255; t=t*(1-am)+m[...,:3]*c*am; ag=a[...,3:]/255; return (t*(1-ag)+a[...,:3]*ag).astype(np.uint8)
cv2.imwrite('cik/on.png',cv2.resize(np.hstack([on(c) for c in ((245,197,66),(200,52,28),(79,168,106),(47,123,230),(244,231,207),(74,36,18))]),None,fx=.5,fy=.5,interpolation=cv2.INTER_AREA))
