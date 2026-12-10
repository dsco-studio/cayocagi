from PIL import Image, ImageDraw, ImageFilter
import random
S=4; N=192*S
img=Image.new("RGBA",(N,N),(0,0,0,0)); d=ImageDraw.Draw(img)
def P(x,y): return (x*S,y*S)
cx=96
top=[P(cx,28),P(166,62),P(cx,96),P(26,62)]
left=[P(26,62),P(cx,96),P(cx,170),P(26,136)]
right=[P(cx,96),P(166,62),P(166,136),P(cx,170)]
outline=(110,62,36,255)
# golge
sh=Image.new("RGBA",(N,N),(0,0,0,0)); ImageDraw.Draw(sh).ellipse([P(30,150),P(162,184)],fill=(60,30,15,110))
sh=sh.filter(ImageFilter.GaussianBlur(6*S)); img.alpha_composite(sh); d=ImageDraw.Draw(img)
d.polygon(left,fill=(226,218,206,255)); d.polygon(right,fill=(200,190,178,255)); d.polygon(top,fill=(255,253,248,255))
random.seed(3)
for poly,base in ((top,(244,240,233)),(left,(214,207,197)),(right,(190,181,171))):
    m=Image.new("L",(N,N),0); ImageDraw.Draw(m).polygon(poly,fill=255)
    g=Image.new("RGBA",(N,N),(0,0,0,0)); gd=ImageDraw.Draw(g)
    for _ in range(120):
        x=random.randint(20,170)*S; y=random.randint(25,172)*S; r=random.choice([2,2,3])*S
        gd.ellipse([x-r,y-r,x+r,y+r],fill=base+(255,))
    img.paste(g,(0,0),Image.composite(g.split()[3],Image.new("L",(N,N),0),m))
d=ImageDraw.Draw(img)
for poly in (top,left,right): d.line(poly+[poly[0]],fill=outline,width=7*S,joint="curve")
# parilti
d.polygon([P(70,48),P(74,58),P(84,62),P(74,66),P(70,76),P(66,66),P(56,62),P(66,58)],fill=(255,255,255,255))
img=img.resize((192,192),Image.LANCZOS); img.save("out/ic_sugar.png")
