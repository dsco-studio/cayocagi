"""D&S Co. YouTube kanal afisi 2560x1440. Telefonda ortadaki 1546x423, bilgisayarda 2560x423 gorunur; tamami yalniz televizyonda.
Kredi harcamaz: oyunlarin kendi karakterleri + Istanbul panosu + kodla cizilen ahsap tezgah."""
from PIL import Image, ImageFilter, ImageDraw, ImageFont
import numpy as np
W,H=2560,1440; R='/home/claude/'; rng=np.random.default_rng(7)
z=Image.open(R+'cayocagi/magaza/v2/pano_b.png').convert('RGB').resize((W,H),Image.LANCZOS); 
z=z.filter(ImageFilter.GaussianBlur(4)); a=np.asarray(z).astype(np.float32); u=a[:210][::-1].copy(); u=np.asarray(Image.fromarray(u.clip(0,255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(26))).astype(np.float32)*np.linspace(.9,1,210)[:,None,None]; o=a[:60].copy(); a=np.concatenate([u,a[:H-210]],0); g=np.linspace(0,1,60)[:,None,None]; a[210:270]=np.asarray(Image.fromarray(a[180:300].clip(0,255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(14))).astype(np.float32)[30:90]*(1-g)+o*g; z=Image.fromarray(a.clip(0,255).astype(np.uint8)).convert('RGBA')
def ac(p): im=Image.open(p).convert('RGBA'); return im.crop(im.getbbox())
K=dict(hayri=('ucteuc/UcteUc/Assets/UcteUc/Resources/Art/pamuk_cheer.png',395,650,925),usta=('cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/usta_cheer.png',405,945,930),kaptan=('pati/PatiVapuru/Assets/Pati/Resources/Art/kap_mutlu.png',372,1690,928),
 lokum=('lokumustasi/LokumUstasi/Assets/LokumUstasi/Resources/Art/Cirak/yildiz.png',372,1222,935),pamuk=('dedemindeposu/PirilHali/Assets/PirilHali/Resources/Art/pamuk_cheer.png',372,1450,935),ari=('vizir/Vizir/Assets/Vizir/Resources/Art/ari_sevinc.png',300,1935,872))
def koy(ad):
    p,h,cx,alt=K[ad]; im=ac(R+p); im=im.resize((round(im.width*h/im.height),h),Image.LANCZOS); g=Image.new('RGBA',(im.width+120,im.height+120),(0,0,0,0)); m=Image.new('L',g.size,0); m.paste(im.getchannel('A').point(lambda v:v*110//255),(60,70)); m=m.filter(ImageFilter.GaussianBlur(15)); s=Image.new('RGBA',g.size,(30,14,6,255)); s.putalpha(m); g.alpha_composite(s); g.alpha_composite(im,(60,60)); z.alpha_composite(g,(round(cx-g.width/2),round(alt-h-60)))
for ad in ('hayri','usta','kaptan','lokum','pamuk','ari'): koy(ad)
def ahsap(w,h,ust,alt,s):
    y=np.linspace(0,1,h)[:,None]; t=np.zeros((h,w),np.float32)
    for sc,g in ((7,.5),(17,.3),(41,.2)):
        n=rng.standard_normal((max(2,h//4+2),w//(sc*8)+3)).astype(np.float32); t+=np.asarray(Image.fromarray(n).resize((w,h),Image.BICUBIC))*g
    c=(np.array(ust,np.float32)*(1-y[...,None])+np.array(alt,np.float32)*y[...,None]); return (c*(1+t[...,None]*s)).clip(0,255).astype(np.uint8)
T0,T1=890,944
on=ahsap(W,H-T1,(112,66,34),(66,36,18),.055).astype(np.float32); 
for x in range(0,W,320): on[:,x:x+5]*=.55; on[:,x+5:x+9]*=1.12
gl=np.clip(1-np.arange(H-T1)/70,0,1)[:,None,None]; on*=1-.45*gl; z.paste(Image.fromarray(on.clip(0,255).astype(np.uint8)),(0,T1))
us=ahsap(W,T1-T0,(206,146,84),(150,92,46),.05); z.paste(Image.fromarray(us),(0,T0)); d=ImageDraw.Draw(z); d.line([(0,T0+1),(W,T0+1)],fill=(246,204,146,255),width=4); d.line([(0,T1-2),(W,T1-2)],fill=(92,52,24,255),width=5)
e=ac(R+'logo/out/DSCo_amblem_1024.png'); e=e.resize((330,round(e.height*330/e.width)),Image.LANCZOS); z.alpha_composite(e,(W//2-165,1010))
f=ImageFont.truetype(R+'cayocagi/CayOcagi/Assets/CayOcagi/Resources/Fonts/Baloo2-ExtraBold.ttf',46); d.text((W/2,1385),'Sıcacık, özgün mobil oyunlar',font=f,fill=(255,232,190,255),anchor='mm',stroke_width=3,stroke_fill=(50,26,12,255))
z=z.convert('RGB'); z.save('banner.jpg',quality=93); z.crop((507,508,2053,931)).save('telefon.jpg',quality=90); z.crop((0,508,2560,931)).save('bilgisayar.jpg',quality=90)
b=Image.new('RGB',(1280,1300),(255,255,255)); b.paste(z.resize((1280,720),Image.LANCZOS),(0,0)); b.paste(z.crop((507,508,2053,931)).resize((1280,350),Image.LANCZOS),(0,730)); b.paste(z.crop((0,508,2560,931)).resize((1280,212),Image.LANCZOS),(0,1088)); b.save('bak.jpg',quality=88)
