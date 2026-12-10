import os, numpy as np, math
from PIL import Image, ImageDraw, ImageFilter
from art2 import radius_at, GW, GH, TOP, BOT, BASE, HALF, INSET
from preview2 import shade
OUT="out"
S=1024; W=S*2
yy,xx=np.mgrid[0:W,0:W].astype(np.float32)
r=np.sqrt((xx-W*0.5)**2+(yy-W*0.40)**2)/(W*0.78)
c0,c1=np.array([38,104,86]),np.array([10,38,32])
bg=c0+(c1-c0)*np.clip(r,0,1)[...,None]**1.2
img=Image.fromarray(np.clip(bg,0,255).astype(np.uint8)).convert("RGBA")
# glass liquid: full tavsan kani, top amber gradient
liq=np.zeros((GH,GW,4),np.float32); cx=GW/2; xs=np.arange(GW,dtype=np.float32)
top_y=BOT-0.86*(BOT-TOP); bot_y=BOT-BASE
for py in range(int(top_y),int(bot_y)):
    t=(BOT-py)/(BOT-TOP); rr=radius_at(t)*HALF-INSET
    nx=(xs-cx)/rr; m=np.clip(rr-np.abs(xs-cx)+.5,0,1)
    k=(py-top_y)/(bot_y-top_y)
    c=np.array([232,92,40])*(1-k)+np.array([150,26,14])*k
    rgb=(c/255)[None,:]*shade(nx)[:,None]*1.05
    liq[py,:,:3]=rgb; liq[py,:,3]=m
L=Image.fromarray((np.clip(liq,0,1)*255).astype(np.uint8),"RGBA")
d=ImageDraw.Draw(L); t=(BOT-top_y)/(BOT-TOP); rr=radius_at(t)*HALF-INSET
d.ellipse([cx-rr,top_y-11,cx+rr,top_y+11],fill=(246,150,90,255))
glass=Image.open(f"{OUT}/glass.png"); sau=Image.open(f"{OUT}/saucer.png")
sc=W*0.62/GH
gw,gh=int(GW*sc),int(GH*sc)
gx,gy=(W-gw)//2,int(W*0.83)-gh
s2=sau.resize((int(W*0.86),int(W*0.86*sau.height/sau.width)),Image.LANCZOS)
img.alpha_composite(s2,((W-s2.width)//2,int(W*0.83)-int(s2.height*0.48)))
img.alpha_composite(L.resize((gw,gh),Image.LANCZOS),(gx,gy))
img.alpha_composite(glass.resize((gw,gh),Image.LANCZOS),(gx,gy))
# buhar: yumusak kivrimli seritler
st=Image.new("RGBA",(W,W),(0,0,0,0)); ds=ImageDraw.Draw(st)
for k,off in enumerate((-0.07,0.03,0.11)):
    pts=[]
    for j in range(60):
        u=j/59; y=gy-W*0.02-u*W*0.16
        x=W*0.5+off*W+math.sin(u*math.pi*2.2+k)*W*0.025
        pts.append((x,y))
    ds.line(pts,fill=(255,255,255,int(150-30*k)),width=int(W*0.018),joint="curve")
st=st.filter(ImageFilter.GaussianBlur(W*0.008))
a=np.array(st); fade=np.clip((np.arange(W)-(gy-W*0.19))/(W*0.12),0,1)[:,None]; a[...,3]=(a[...,3]*fade).astype(np.uint8)
img.alpha_composite(Image.fromarray(a))
img.convert("RGB").resize((S,S),Image.LANCZOS).save(f"{OUT}/app_icon_1024.png")
img.convert("RGB").resize((360,360),Image.LANCZOS).save("/tmp/icon_prev.png")
