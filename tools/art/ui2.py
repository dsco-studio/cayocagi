import numpy as np, os
from PIL import Image, ImageDraw, ImageFilter
OUT='out'; S=4
def rr_mask(w,h,rad,inset=0):
    m=Image.new('L',(w*S,h*S),0); d=ImageDraw.Draw(m)
    d.rounded_rectangle([inset*S,inset*S,(w-inset)*S-1,(h-inset)*S-1],radius=rad*S,fill=255)
    return m
def shaded(w,h,rad,lip=10,name=None):
    m=rr_mask(w,h,rad)
    W,H=w*S,h*S
    y=np.linspace(0,1,H)[:,None]*np.ones((1,W))
    v=1.0-0.13*y
    # alt dudak (3B taban): mask'in asagi kaydirilmis farki
    top=rr_mask(w,h-lip,rad)
    topa=np.zeros((H,W),np.float32); topa[:(h-lip)*S]=np.asarray(top,np.float32)[:,:]/255
    full=np.asarray(m,np.float32)/255
    lipzone=np.clip(full-topa,0,1)
    v=v*(1-lipzone*0.30)
    # ust ic parlama cizgisi
    hl=rr_mask(w,h-lip,rad,inset=3); hl2=rr_mask(w,h-lip,rad,inset=6)
    hz=np.zeros((H,W),np.float32); hz[:(h-lip)*S]=(np.asarray(hl,np.float32)-np.asarray(hl2,np.float32))[:,:]/255
    hz*= (np.linspace(1,0,H)[:,None]**2.5)
    v=np.clip(v+hz*0.25,0,1)
    rgb=(v*255).astype(np.uint8)
    img=np.dstack([rgb,rgb,rgb,(full*255).astype(np.uint8)])
    im=Image.fromarray(img,'RGBA').resize((w,h),Image.LANCZOS)
    im.save(f'{OUT}/{name}'); print(name,im.size)
def ring(size,width,name):
    W=size*S; m=Image.new('L',(W,W),0); d=ImageDraw.Draw(m)
    d.ellipse([0,0,W-1,W-1],fill=255); d.ellipse([width*S,width*S,W-width*S-1,W-width*S-1],fill=0)
    im=Image.new('RGBA',(W,W),(255,255,255,0)); im.putalpha(m); im.resize((size,size),Image.LANCZOS).save(f'{OUT}/{name}'); print(name)
def rr_stroke(w,h,rad,width,inset,name):
    a=np.asarray(rr_mask(w,h,rad-inset,inset),np.float32)-np.asarray(rr_mask(w,h,rad-inset-width,inset+width),np.float32)
    m=Image.fromarray(np.clip(a,0,255).astype(np.uint8))
    im=Image.new('RGBA',(w*S,h*S),(255,255,255,0)); im.putalpha(m); im.resize((w,h),Image.LANCZOS).save(f'{OUT}/{name}'); print(name)
def card(w,h,rad,name):
    m=np.asarray(rr_mask(w,h,rad),np.float32)/255
    H,W=m.shape; y=np.linspace(0,1,H)[:,None]*np.ones((1,W)); v=1.0-0.05*y
    rgb=(v*255).astype(np.uint8)
    Image.fromarray(np.dstack([rgb,rgb,rgb,(m*255).astype(np.uint8)]),'RGBA').resize((w,h),Image.LANCZOS).save(f'{OUT}/{name}'); print(name)
shaded(256,128,64,lip=12,name='ui_btn.png')
shaded(256,256,128,lip=14,name='ui_btn_circle.png')
ring(256,9,'ui_ring.png')
card(256,256,64,'ui_card.png')
rr_stroke(256,256,64,4,12,'ui_card_border.png')
rr_stroke(256,128,64,4,0,'ui_pill_border.png')
