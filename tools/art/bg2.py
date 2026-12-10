import math, random, numpy as np
from PIL import Image, ImageFilter
W,H=1080,1920
rng=np.random.default_rng(11)
yy,xx=np.mgrid[0:H,0:W].astype(np.float32)
TT=int(H*0.36)
img=np.zeros((H,W,3),np.float32)
# ---- bahce: derin petrol yesili, ustte koyu
y=yy/H
top=np.array([14,40,38]); mid=np.array([34,78,66])
sky=top+(mid-top)*np.clip(y/0.36,0,1)[...,None]**1.3
img[:]=sky
# bulanik yapraklar (koyu lekeler)
leaf=np.zeros((H//8,W//8),np.float32)
for k in range(70):
    cx,cy=rng.uniform(0,W/8),rng.uniform(0,TT/8)
    r=rng.uniform(4,14)
    leaf+=rng.uniform(0.3,1)*np.exp(-(((np.arange(W//8)[None,:]-cx)**2+(np.arange(H//8)[:,None]-cy)**2)/(2*r*r)))
leaf=np.array(Image.fromarray(leaf).resize((W,H),Image.BICUBIC))
img*= (1-0.22*np.clip(leaf,0,1))[...,None]
# ip lambalar: sarkik iki ip uzerinde sicak bokeh
glow=np.zeros((H,W),np.float32)
for rope,(y0,amp) in enumerate(((150,70),(300,55))):
    for k in range(14):
        x=(k+0.5)/14*W+rng.uniform(-20,20)
        yv=y0+amp*math.sin(x/W*math.pi)+rng.uniform(-8,8)
        r=rng.uniform(16,30)*(1.0 if rope==0 else 0.8)
        glow+=rng.uniform(0.6,1.0)*np.exp(-(((xx-x)**2+(yy-yv)**2)/(2*r*r)))
        glow+=0.25*np.exp(-(((xx-x)**2+(yy-yv)**2)/(2*(r*3)**2)))
for k in range(30):
    x,yv=rng.uniform(0,W),rng.uniform(40,TT-60); r=rng.uniform(40,90)
    glow+=rng.uniform(0.04,0.12)*np.exp(-(((xx-x)**2+(yy-yv)**2)/(2*r*r)))
img+=glow[...,None]*np.array([255,190,105])*0.6
# ---- masa: bal rengi mese, yatay tahtalar
plank=170
wood_light=np.array([176,112,64]); wood_dark=np.array([150,92,52])
gn=rng.normal(0,1,(H//4+1,W//90+2)).astype(np.float32)
grain=np.array(Image.fromarray(gn).resize((W,H),Image.BICUBIC))
fine=rng.normal(0,1,(H,W//3+1)).astype(np.float32)
fine=np.array(Image.fromarray(fine).resize((W,H),Image.BILINEAR))
for i,y0 in enumerate(range(TT,H,plank)):
    y1=min(H,y0+plank)
    base=wood_light if i%2==0 else wood_dark
    ph=rng.uniform(0,6.28)
    rings=0.5+0.5*np.sin((yy[y0:y1]-y0)/plank*math.pi*rng.uniform(3,6)+grain[y0:y1]*1.6+ph)
    seg=base[None,None,:]*(0.90+0.10*rings[...,None]+0.035*fine[y0:y1,:,None])
    img[y0:y1]=seg
    img[y0:y0+2]*=0.45; img[y0+2:y0+5]*=1.10
# masa on kenari
img[TT:TT+12]=np.array([196,128,76]); img[TT+12:TT+20]*=0.55
# isik: bardaklarin durdugu ortada sicak yumusak isik havuzu
light=np.exp(-(((xx-W*0.5)/(W*0.62))**2+((yy-H*0.60)/(H*0.36))**2))
img[TT:]*= (0.58+0.62*light[TT:,:,None])
# masa ustune duşen bahce isigi (ust kisimda hafif parlak serit)
img[TT:TT+260]*= (1+0.10*np.exp(-((yy[TT:TT+260]-TT)/120)**2))[...,None]
# vinyet
v=1-0.35*(((xx-W/2)/(W*0.78))**2+((yy-H*0.5)/(H*0.72))**2)
img*=np.clip(v,0.5,1)[...,None]
Image.fromarray(np.clip(img,0,255).astype(np.uint8)).save('out/bg_garden.png')
