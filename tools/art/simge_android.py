"""Android katmanli (adaptive) simge: tam simge ortadaki gorunur alana (72/108 dp) oturur, kenarlar yumusakca uzatilir.
Boylece telefon simgeyi daire ya da kare keserken etrafinda beyaz cerceve olusmaz. python3 simge_android.py <simge_1024.png> <cikti klasoru>"""
import sys,os
from PIL import Image,ImageFilter
import numpy as np
g,o=sys.argv[1:3]; os.makedirs(o,exist_ok=True); N,B=432,300; k=(N-B)//2
im=Image.open(g).convert('RGB').resize((B,B),Image.LANCZOS); a=np.pad(np.array(im),((k,k),(k,k),(0,0)),'edge'); dis=Image.fromarray(a).filter(ImageFilter.GaussianBlur(9)); dis.paste(im,(k,k))
m=Image.new('L',(N,N),0); m.paste(255,(k+3,k+3,k+B-3,k+B-3)); m=m.filter(ImageFilter.GaussianBlur(2.2)); son=Image.composite(dis,Image.fromarray(a).filter(ImageFilter.GaussianBlur(9)),m); son.save(o+'/simge_arka.png'); Image.new('RGBA',(N,N),(0,0,0,0)).save(o+'/simge_on.png')
d=Image.new('L',(N*4,N*4),0)
from PIL import ImageDraw
r=144*4; ImageDraw.Draw(d).ellipse((N*2-r,N*2-r,N*2+r,N*2+r),fill=255); d=d.resize((N,N),Image.LANCZOS); on=Image.new('RGB',(N,N),'white'); on.paste(son,(0,0),d); on.crop((60,60,372,372)).save(o+'/_onizleme.png')
