# 3B modellerden saydam ikon: siyah ve beyaz zeminde iki cizim -> alfa. python3 ikon.py -> cik/ic_*.png
import json,subprocess,numpy as np,cv2,copy,sys
from sahne import bardak,n,RENK,YOL
def sah(L,H,yc,cik,D=46,kx=0,ky=0,w=768): return dict(w=w,h=w,D=D,yc=yc,H=H,kx=kx,ky=ky,gun=[-.46,.62,-.70],gunR=[1.52,1.30,1.04],gok=[.50,.47,.48],yer=[.30,.22,.17],zaman=2.0,yol=YOL,nesneler=L,dokular=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',0,2]],gOrta=[0,0,0],gBoy=8,cik=cik)
def cizdir(isler):
    J=[]
    for ad,s in isler:
        for z,c in (('b',[0,0,0]),('w',[1,1,1])): q=copy.deepcopy(s); q['arka']=c; q['cik']=f'cik/{ad}_{z}.png'; J.append(q)
    json.dump(J,open('ikon.json','w')); print(subprocess.run(['node','sah.js','ikon.json'],capture_output=True,text=True).stdout[-600:])
    for ad,s in isler:
        b=cv2.imread(f'cik/{ad}_b.png').astype(np.float32)/255; w=cv2.imread(f'cik/{ad}_w.png').astype(np.float32)/255; a=np.clip(1-(w-b).mean(-1),0,1); a[a<.03]=0; c=np.where(a[...,None]>0,b/np.maximum(a[...,None],.02),0); o=np.dstack([np.clip(c,0,1),a]); o[...,:3]*=o[...,3:]; o=cv2.resize(o,(256,256),interpolation=cv2.INTER_AREA); al=o[...,3:]; o[...,:3]=np.where(al>0,o[...,:3]/np.maximum(al,1e-3),0); cv2.imwrite(f'cik/{ad}.png',(np.clip(o,0,1)*255).astype(np.uint8))
if __name__=='__main__':
    L=[n('tepsi',0,0,0,s=1.0)]; s=.52
    for i,(x,z,k) in enumerate([(-1.12,-.25,[1,1,1,1]),(1.12,-.25,[6,6,6,6]),(0,.55,[2,2,2,2])]): bardak(L,x,.16+2.11*s,s,k,z=z)
    cizdir([('ic_sira',sah(L,4.6,30,'x',ky=.8))])
    o=cv2.imread('cik/ic_sira.png',-1).astype(np.float32); al=o[...,3:]/255; cv2.imwrite('cik/on.png',np.hstack([(o[...,:3]*al+np.array([220,240,250])*(1-al)).astype(np.uint8),(o[...,:3]*al+np.array([60,40,30])*(1-al)).astype(np.uint8)]))
