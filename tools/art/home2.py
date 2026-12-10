import numpy as np, math
from PIL import Image, ImageDraw, ImageFont, ImageFilter
OUT='out'
LORA='/usr/share/fonts/truetype/google-fonts/Lora-Variable.ttf'
def lora(size, style='Bold'):
    f=ImageFont.truetype(LORA,size)
    try: f.set_variation_by_name(style)
    except Exception as e: print('var',e, f.get_variation_names())
    return f
S=2
def title():
    W,H=1000*S,300*S
    f=lora(190*S,'Bold')
    txt='Çay Ocağı'
    m=Image.new('L',(W,H),0); d=ImageDraw.Draw(m)
    bb=d.textbbox((0,0),txt,font=f)
    x=(W-(bb[2]-bb[0]))//2-bb[0]; y=(H-(bb[3]-bb[1]))//2-bb[1]+6*S
    d.text((x,y),txt,font=f,fill=255)
    a=np.asarray(m,np.float32)/255
    # dolgu: krem-altin dikey degrade + ust parlama
    yy=np.linspace(0,1,H)[:,None]*np.ones((1,W))
    top=np.array([255,244,214]); mid=np.array([244,206,128]); bot=np.array([214,154,64])
    t=np.clip((yy-0.25)/0.55,0,1)[...,None]
    col=np.where(t<0.5, top+(mid-top)*(t*2), mid+(bot-mid)*((t-0.5)*2))
    # kontur: genisletilmis maske
    stroke=np.asarray(m.filter(ImageFilter.MaxFilter(9)),np.float32)/255
    shadow=np.asarray(m.filter(ImageFilter.MaxFilter(9)).filter(ImageFilter.GaussianBlur(10*S)),np.float32)/255
    sh_off=np.zeros_like(shadow); o=10*S; sh_off[o:]=shadow[:-o]
    img=np.zeros((H,W,4),np.float32)
    # golge
    img[...,:3]=np.array([30,12,4]); img[...,3]=sh_off*0.55
    # kontur (koyu kahve)
    sc=np.array([74,32,14])
    img[...,:3]=img[...,:3]*(1-stroke[...,None])+sc*stroke[...,None]
    img[...,3]=np.maximum(img[...,3],stroke)
    # ic kabartma: ustten 2px kaydirilmis maske farki -> alt kenarda koyu
    sh2=np.zeros_like(a); sh2[3*S:]=a[:-3*S]
    emb=np.clip(a-sh2,0,1)   # ust kenar
    fill=col*(1+0.25*emb[...,None])
    img[...,:3]=img[...,:3]*(1-a[...,None])+fill*a[...,None]
    img[...,3]=np.maximum(img[...,3],a)
    img[...,3]*=255
    out=Image.fromarray(np.clip(img,0,255).astype(np.uint8),"RGBA").resize((W//S,H//S),Image.LANCZOS)
    bbox=out.getbbox(); out=out.crop((bbox[0]-10,bbox[1]-10,bbox[2]+10,bbox[3]+10))
    out.save(f'{OUT}/home_title.png'); print('title',out.size)

def divider():
    W,H=760*S,60*S
    im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    gold=(233,182,92,255); cy=H//2; cx=W//2
    # iki yanda incelen cizgiler
    for side in (-1,1):
        for k in range(300):
            x0=cx+side*(60*S+k*S); w=max(1,int(4*S*(1-k/300)))
            d.ellipse([x0-w/2,cy-w/2,x0+w/2,cy+w/2],fill=gold)
        # kucuk baklava
        xd=cx+side*42*S
        d.polygon([(xd,cy-8*S),(xd+8*S,cy),(xd,cy+8*S),(xd-8*S,cy)],fill=gold)
    # orta: lale/cay bardagi silueti
    pts=[]
    for k in range(41):
        t=k/40; y=cy+20*S-t*40*S
        r=(0.62+0.18*math.sin(t*math.pi*1.6+0.3)-0.25*math.sin(t*math.pi))*14*S+4*S*t
        pts.append((cx+r,y))
    pts2=[(2*cx-x,y) for x,y in reversed(pts)]
    d.polygon(pts+pts2,fill=gold)
    im=im.resize((W//S,H//S),Image.LANCZOS); im.save(f'{OUT}/home_divider.png'); print('div')

def glow():
    W=512; yy,xx=np.mgrid[0:W,0:W].astype(np.float32)
    r=np.sqrt((xx-W/2)**2+(yy-W/2)**2)/(W/2)
    a=np.clip(1-r,0,1)**2.2
    img=np.dstack([np.full((W,W),255),np.full((W,W),255),np.full((W,W),255),a*255]).astype(np.uint8)
    Image.fromarray(img,'RGBA').save(f'{OUT}/fx_glow.png')
title(); divider(); glow()
