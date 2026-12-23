"""Genis pencere ve acilis gorselleri: python3 genis.py  (kaynak: Resources/Art; cikti: Art/perde.jpg, Marka/acilis_yatay.png)"""
import os
import numpy as np
from PIL import Image,ImageFilter,ImageDraw
H=os.path.dirname(os.path.abspath(__file__)); V=H+'/../../CayOcagi/Assets/CayOcagi/'; O=V+'Resources/Art/'; SUTUN=0.76
def kapla(im,w,h,cy=.5): r=max(w/im.width,h/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x=(im.width-w)//2; y=round((im.height-h)*cy); return im.crop((x,y,x+w,y+h))
p=kapla(Image.open(O+'bg_garden.png').convert('RGB'),1024,768,.35).filter(ImageFilter.GaussianBlur(11)); q=np.asarray(p).astype(np.float32)*0.62+np.array([6,8,6],np.float32); p=Image.fromarray(q.clip(0,255).astype(np.uint8)); p.save(O+'perde.jpg',quality=88)
# yatay acilis: oyundaki sutun duzeniyle ayni
tam=Image.open(O+'Acilis/acilis_tam.png').convert('RGB'); W,Hh=2048,1536; y=kapla(p,W,Hh); sw=round(Hh*SUTUN); x0=(W-sw)//2; g=Image.new('L',(W,Hh)); ImageDraw.Draw(g).rectangle((x0,0,x0+sw,Hh),fill=150)
y=Image.composite(Image.new('RGB',(W,Hh),(16,10,6)),y,g.filter(ImageFilter.GaussianBlur(26))); y.paste(kapla(tam,sw,Hh),(x0,0)); y.save(V+'Marka/acilis_yatay.png'); print('tamam',tam.size,p.size,y.size)
