"""Koleksiyonun uzun yol parcalari (23 Ara 2026): 4 masa susu + 2 masa. Kaynaklar AI (bulutta /home/claude/cay_art/v5: sus.png, bogaz.png, yayla.png).
python3 tools/art5/koleksiyon.py [kaynak klasoru]  ->  Resources/Art/decor_*.png, bg_*.png, thumb_*.png"""
import sys,os,cv2,numpy as np
from PIL import Image,ImageFilter
K=sys.argv[1] if len(sys.argv)>1 else '/home/claude/cay_art/v5'; A=os.path.dirname(os.path.abspath(__file__))+'/../../CayOcagi/Assets/CayOcagi/Resources/Art/'
im=Image.open(K+'/sus.png').convert('RGBA'); al=np.asarray(im)[...,3]; n,lab,st,_=cv2.connectedComponentsWithStats((al>24).astype(np.uint8),connectivity=8)
P=sorted([i for i in range(1,n) if st[i][4]>4000],key=lambda i:st[i][0]); assert len(P)==4,[tuple(st[i]) for i in P]
BOY=dict(radio=(336,None),lamp=(None,440),vase=(None,440),simit=(318,None)); zemin=Image.open(A+'thumb_d_none.png').convert('RGBA')
for ad,i in zip(('radio','lamp','vase','simit'),P):
    x,y,w,h=st[i][:4]; m=np.where(cv2.dilate((lab==i).astype(np.uint8),np.ones((5,5)))>0,al,0).astype(np.uint8); o=im.copy(); o.putalpha(Image.fromarray(m)); o=o.crop((max(0,x-2),max(0,y-2),x+w+2,y+h+2)); W,H=BOY[ad]; k=W/o.width if W else H/o.height
    o=o.resize((round(o.width*k),round(o.height*k)),Image.LANCZOS); o.save(A+f'decor_{ad}.png'); t=zemin.copy(); q=min(214/o.height,232/o.width); u=o.resize((round(o.width*q),round(o.height*q)),Image.LANCZOS); t.alpha_composite(u,((300-u.width)//2,266-u.height)); t.save(A+f'thumb_d_{ad}.png'); print(ad,o.size)
for ad,ty in (('bogaz',.665),('yayla',.655)):
    b=Image.open(K+f'/{ad}.png').convert('RGB').resize((1080,1920),Image.LANCZOS); a=np.asarray(b).astype(np.float32); c=cv2.GaussianBlur(a,(0,0),4.2); s=a+(a-cv2.GaussianBlur(a,(0,0),1.6))*.55
    yy,xx=np.mgrid[0:1920,0:1080].astype(np.float32); g=np.clip((yy/1920-.10)/.12,0,1)*np.clip((ty-yy/1920)/.02,0,1); g*=.55+.45*np.clip(1-(np.abs(xx-540)-330)/200,0,1); g=cv2.GaussianBlur(g,(0,0),9)[...,None]; r=np.clip(s*(1-g)+c*g,0,255).astype(np.uint8)   # orta bolge yumusak, masa ve kenarlar net
    Image.fromarray(r).save(A+f'bg_{ad}.png'); Image.fromarray(r[560:1640]).resize((300,300),Image.LANCZOS).save(A+f'thumb_t_{ad}.png'); print(ad,'keskinlik %.1f'%cv2.Laplacian(cv2.cvtColor(r,cv2.COLOR_RGB2GRAY)[500:1150,150:930].astype(np.float64),cv2.CV_64F).std())
