# taslak: 3B zemin + yeni arayuz parcalari + oyunun yazi tipi (1080x2337). Olculer Unity'dekiyle ayni birimde (alttan/ustten piksel).
import cv2,numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter
R='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/'; A=R+'Art/'
F=lambda s,b=True: ImageFont.truetype(R+'Fonts/'+('Baloo2-ExtraBold.ttf' if b else 'Baloo2-SemiBold.ttf'),s)
hx=lambda s:tuple(int(s[i:i+2],16) for i in (0,2,4))
KREM=hx('F7EEDC'); MUR=hx('3B2416'); ALTIN=hx('E9B44C'); YESIL=hx('4E8F5A'); CAY=hx('B8341E'); GECE=hx('17302A')
W,H=1080,2337
def ac(p): return Image.open(p).convert('RGBA')
def dilim(im,w,h,b,q=1.0):     # 9 dilim; b=(sol,ust,sag,alt) kaynak pikseli, q: kaynak pikseli/birim
    im=im.resize((max(1,round(im.width/q)),max(1,round(im.height/q))),Image.LANCZOS) if q!=1 else im; l,t,r,bt=[round(v/q) for v in b]; o=Image.new('RGBA',(w,h)); sx=[0,l,im.width-r,im.width]; sy=[0,t,im.height-bt,im.height]; dx=[0,l,w-r,w]; dy=[0,t,h-bt,h]
    for i in range(3):
        for j in range(3):
            if sx[i+1]>sx[i] and sy[j+1]>sy[j] and dx[i+1]>dx[i] and dy[j+1]>dy[j]: o.paste(im.crop((sx[i],sy[j],sx[i+1],sy[j+1])).resize((dx[i+1]-dx[i],dy[j+1]-dy[j]),Image.BILINEAR),(dx[i],dy[j]))
    return o
def renk(im,c,a=1.0): n=np.asarray(im).astype(np.float32); lin=lambda x:(x/255)**2.2; n[...,:3]=np.clip((lin(n[...,:3])*np.array([lin(v) for v in c]))**(1/2.2)*255,0,255); n[...,3]*=a; return Image.fromarray(n.astype(np.uint8))
class T:
    def __init__(s,p): s.im=ac(p).resize((W,H),Image.LANCZOS)
    def koy(s,im,cx,cy): s.im.alpha_composite(im,(int(round(cx-im.width/2)),int(round(cy-im.height/2)))) if cx-im.width/2>=0 and cy-im.height/2>=0 else s._kirp(im,cx,cy)
    def _kirp(s,im,cx,cy): x,y=int(round(cx-im.width/2)),int(round(cy-im.height/2)); q=im.crop((max(0,-x),max(0,-y),im.width,im.height)); s.im.alpha_composite(q,(max(0,x),max(0,y)))
    def ikon(s,ad,cx,cy,d,c=None,a=1.0): i=ac(A+'ic_'+ad+'.png'); i.thumbnail((d,d),Image.LANCZOS); k=d/max(i.size); i=i.resize((round(i.width*k),round(i.height*k)),Image.LANCZOS); i=renk(i,c,a) if c else (renk(i,(255,255,255),a) if a<1 else i); s.koy(i,cx,cy)
    def yazi(s,t,cx,cy,boy,c,b=True,dis=None,gol=None,en=None,hiza='m'):
        f=F(boy,b)
        while en and f.getlength(t)>en: boy-=1; f=F(boy,b)
        d=ImageDraw.Draw(s.im)
        if gol: d.text((cx+gol[0],cy+gol[1]),t,font=f,fill=gol[2],anchor=hiza+'m')
        d.text((cx,cy),t,font=f,fill=c,anchor=hiza+'m',**(dict(stroke_width=dis[0],stroke_fill=dis[1]) if dis else {}))
    def hap(s,cx,cy,w,h,c): p=ac(A+'ui_pill.png'); q=126/h; s.koy(renk(dilim(p,w,h,(63,63,63,63),q),c),cx,cy)
    def yuvarlak(s,ad,cx,cy,d,ik=.50): s.koy(renk(ac(A+'ui_btn_circle.png').resize((d,d),Image.LANCZOS),KREM),cx,cy); s.koy(renk(ac(A+'ui_ring.png').resize((d,d),Image.LANCZOS),ALTIN,.85),cx,cy); s.ikon(ad,cx,cy-d*.03,int(d*ik))
    def para(s,ad,cx,cy,w,h,t,ik): s.hap(cx,cy,w,h,KREM); s.koy(renk(dilim(ac(A+'ui_pill_border.png'),w,h,(60,60,60,60),120/h),ALTIN,.7),cx,cy); s.ikon(ad,cx-w/2+46,cy-2,ik); s.yazi(t,cx+34,cy,44,MUR)
def karart(t):
    y=np.linspace(1,0,H); a=np.maximum(np.clip((.40-y)/.34,0,1)**1.4*.50,np.clip((y-.76)/.24,0,1)*.40)[:,None]; o=np.zeros((H,W,4),np.uint8); o[...,:3]=(18,9,4); o[...,3]=(a*255).astype(np.uint8); t.im.alpha_composite(Image.fromarray(o))
def tabela(ad,w,h,pay=14,bs=70): return dilim(ac(f'ui/{ad}.png'),w+2*pay,h+2*pay,(bs*1.5,bs*1.5,bs*1.5,bs*1.5),1.5)
def anasayfa():
    t=T('cik/yeni_ev.png'); karart(t); D=lambda y:H-y
    t.yuvarlak('settings',96,92,116); t.para('star',W-395,92,210,96,'97',62); t.para('sugar',W-150,92,230,96,'300',76)
    b=ac(A+'home_title.png'); b=b.resize((925,int(925*b.height/b.width)),Image.LANCZOS); t.koy(b,540,330)
    s=ac(A+'ui_ribbon_red.png').resize((620,150),Image.LANCZOS); t.koy(s,540,580); t.yazi('BARDAK  SIRALAMA',540,566,36,(255,242,209),dis=(2,(40,14,6)))
    # --- tabela ---
    ty=588+172
    for x in (540-330,540+330):
        z=ac('ui/ev_zincir.png'); z=z.resize((30,150),Image.LANCZOS); t.koy(z,x,D(ty+172+58)); k=ac('ui/ev_kanca.png').resize((58,58),Image.LANCZOS); t.koy(k,x,D(ty+172+128))
    t.koy(tabela('ev_tabela',960,344),540,D(ty))
    t.yazi('OYNA',540,D(ty+68),118,KREM,gol=(0,6,(8,48,28)),dis=None); t.yazi('Bölüm 37',540,D(ty-22),46,(255,226,160),gol=(0,3,(8,48,28)))
    for q,x in ((1,540-296),(-1,540+296)):
        su=ac('ui/ev_sus.png').resize((150,84),Image.LANCZOS); t.koy(su if q==1 else su.transpose(Image.FLIP_LEFT_RIGHT),x,D(ty+64))
    # yolculuk seridi
    y=D(ty-94); s=Image.new('RGBA',(W,H)); d=ImageDraw.Draw(s); d.rounded_rectangle((150,y-31,930,y+31),31,fill=(7,40,24,150)); d.line((175,y-30,905,y-30),fill=(0,0,0,90),width=3); t.im.alpha_composite(s)
    m=ac(A+'map_1.png'); m=m.crop((0,300,1080,1380)).resize((80,80),Image.LANCZOS); ms=Image.new('L',(80,80),0); ImageDraw.Draw(ms).ellipse((1,1,78,78),fill=255); m.putalpha(ms); t.koy(m,154,y); r=ac(A+'portrait_ring.png').resize((98,98),Image.LANCZOS); t.koy(r,154,y)
    t.yazi('Rize',222,y-1,38,KREM,hiza='l'); 
    d=ImageDraw.Draw(t.im); bx0,bx1=330,770; d.rounded_rectangle((bx0,y-14,bx1,y+14),14,fill=(6,28,18,255)); d.rounded_rectangle((bx0+3,y-11,bx0+3+(bx1-bx0-6)*.9,y+11),11,fill=(236,178,66,255)); d.rounded_rectangle((bx0+8,y-8,bx0-4+(bx1-bx0-6)*.9,y-2),3,fill=(255,222,140,200)); t.yazi('36/40',800,y-1,32,KREM,hiza='l')
    t.yuvarlak('map',936,y-6,112,.60); t.ikon('pin',966,y-52,56)
    # --- uc kara tahta ---
    ky=270+143; kw=304
    for i,(ik,ad,dr,tur) in enumerate((('daily','Günün Çayı','Hazır','altin'),('sira','Sıra Bende!','3 yeni','kirmizi'),('samovar','Haftanın Siparişi','12 / 30','cubuk'))):
        cx=60+kw/2+i*(kw+24); g=Image.new('RGBA',(kw+60,286+70)); ImageDraw.Draw(g).rounded_rectangle((30,38,kw+30,286+38),24,fill=(14,6,2,150)); t.koy(g.filter(ImageFilter.GaussianBlur(9)),cx,D(ky)+4)
        t.koy(dilim(ac('ui/ev_tahta.png'),kw,286,(70,70,70,70),1.75),cx,D(ky)); t.ikon(ik,cx,D(ky)-66,124)
        if ik=='sira': t.yazi(ad,cx,D(ky)+20,36,(255,222,150)); t.yazi('Özel bölümler',cx,D(ky)+52,24,(226,232,224),b=False)
        elif ik=='samovar': t.yazi('Haftanın',cx,D(ky)+17,33,KREM); t.yazi('Siparişi',cx,D(ky)+49,33,KREM)
        else: t.yazi('Günün',cx,D(ky)+17,33,KREM); t.yazi('Çayı',cx,D(ky)+49,33,KREM)
        y=D(ky)+93
        if tur=='altin': t.hap(cx,y,150,46,ALTIN); t.yazi(dr,cx,y,27,MUR)
        elif tur=='kirmizi': t.hap(cx,y,150,46,CAY); t.yazi(dr,cx,y,27,KREM)
        else: t.hap(cx,y,196,44,(28,16,10)); t.koy(renk(dilim(ac(A+'ui_pill.png'),84,38,(63,63,63,63),126/38),YESIL),cx-98+45,y); t.yazi(dr,cx,y,26,KREM,dis=(2,(26,10,3)))
    # --- cekmeceler ---
    ton=hx('94623C'); dl=ac('ui/ev_dolap.png').resize((216,250),Image.LANCZOS); dl=renk(dl,ton)
    for i in range(5): t.im.alpha_composite(dl,(i*216,H-256))
    ImageDraw.Draw(t.im).rectangle((0,H-10,W,H),fill=(60,36,20))
    for i,(ik,ad) in enumerate((('gift','Hediye'),('shop','Çarşı'),('collection','Koleksiyon'),('book','Defter'),('trophy','Rozetler'))):
        cx=108+i*216; t.ikon(ik,cx,H-184,122); c=ac('ui/ev_cekmece.png'); c=c.resize((232,140),Image.LANCZOS); t.koy(renk(c,ton),cx,H-82); e=ac('ui/ev_etiket.png').resize((182,64),Image.LANCZOS); t.koy(e,cx,H-82); t.yazi(ad,cx,H-83,29,MUR,en=146)
        if ik=='gift': t.hap(cx+58,H-228,40,40,CAY)
        if ik=='book': t.hap(cx+58,H-226,52,46,CAY); t.yazi('3',cx+58,H-227,28,KREM)
    return t.im

RK={1:'F5C542',2:'C8341C',3:'4A2412',4:'F58FB0',5:'B5D63A',6:'4FA86A',7:'C21E6E',8:'F4E7CF',9:'2F7BE6',10:'8A3FC4',11:'F5831F',12:'BFE6F5',13:'F8F3E8'}
def bardak(k,h): m=ac(A+'glass_mask.png'); g=ac(A+'glass.png'); w=round(h*g.width/g.height); m=renk(m,hx(RK[k])).resize((w,h),Image.LANCZOS); m.paste((0,0,0,0),(0,0,w,int(h*.12))); m.alpha_composite(g.resize((w,h),Image.LANCZOS)); return m
def cay(t,k,cx,cy,d,a=1.0):
    o=Image.new('RGBA',(d*3,d*3)); ImageDraw.Draw(o).ellipse((0,0,d*3-1,d*3-1),fill=(255,248,234,255)); o=o.resize((d,d),Image.LANCZOS); b=bardak(k,int(d*.80)); o.alpha_composite(b,((d-b.width)//2,(d-b.height)//2)); 
    if a<1: n=np.asarray(o).copy(); n[...,3]=(n[...,3]*a).astype(np.uint8); o=Image.fromarray(n)
    t.koy(o,cx,cy)
def sira_ekrani(ist=(6,9,5,3,11,13),simdi=0,kisi=((1,6),(2,9),(3,5))):
    import taslak_sahne as S,json
    o=[x for x in json.load(open('taslak.json')) if x['cik'].endswith('yeni_sira.png')][0]; t=T('cik/yeni_sira.png'); Hd=o['H']; yc=o['_yc']; Tt=o['_T']; ek=lambda x,y,z:((x*60/(60+z)/10.8+.5)*W,(Tt-(yc+(y-yc)*60/(60+z)))/Hd*H)
    y=np.linspace(0,1,H); a=(np.clip((.11-y)/.11,0,1)*.42)[:,None]; k=np.zeros((H,W,4),np.uint8); k[...,:3]=(14,6,16); k[...,3]=(a*255).astype(np.uint8); t.im.alpha_composite(Image.fromarray(k))
    # fisler
    for i,((x,by,ks),(no,rk)) in enumerate(zip(o['_bas'],kisi)):
        X,Y=ek(x+1.36*ks,by+2.02*ks,4.45); s=(1.0 if i!=simdi else 1.12)*.98; f=ac('ui/sira_fis.png'); w,h=round(152*s),round(238*s)
        if i==simdi: g=ac(A+'fx_glow.png').resize((420,420),Image.LANCZOS); t.koy(renk(g,(255,200,90),.95),X,Y)
        t.koy(f.resize((w,h),Image.LANCZOS),X,Y); t.yazi(str(no),X,Y-58*s,round(88*s),KREM,gol=(0,3,(70,8,16))); b=bardak(rk,round(98*s)); t.koy(b,X,Y+50*s)
    t.yuvarlak('settings',96,92,116); t.yuvarlak('restart',222,92,100); t.para('sugar',W-150,92,230,96,'300',76)
    t.koy(tabela('sira_levha',500,122,bs=48),540,92); t.yazi('Sıra Bende!',540,76,46,(255,236,196),gol=(0,3,(60,6,14))); t.yazi('Özel 8 / 50',540,118,29,(248,205,120))
    sy=226; t.koy(tabela('sira_serit',1020,128,bs=40),540,sy); t.ikon('moves',92,sy,58); t.yazi('42',146,sy,42,KREM)
    for i in range(3): t.ikon('star',882+i*46,sy-2,46)
    n=len(ist); ar=min(100,610/n); x0=510-(n-1)*ar/2
    for i,q in enumerate(ist):
        x=x0+i*ar
        if i==simdi: g=Image.new('RGBA',(240,240)); ImageDraw.Draw(g).ellipse((4,4,235,235),fill=(243,190,78,255)); t.koy(g.resize((112,112),Image.LANCZOS),x,sy-6); cay(t,q,x,sy-6,96); t.hap(x,sy+54,104,38,ALTIN); t.yazi('Şimdi',x,sy+53,25,MUR)
        else: cay(t,q,x,sy,74)
        if i!=simdi: t.hap(x+24,sy-28,34,32,CAY); t.yazi(str(i+1),x+24,sy-29,22,KREM)
    # alt dugmeler (oyundaki gibi)
    for i,(ik,ad,sa) in enumerate((('undo','Geri al','4'),('strainer','Süzgeç','1'),('hint','İpucu','2'),('addglass','+1 Bardak','2'))):
        x=540+(i-1.5)*222; t.yuvarlak(ik,x,H-150,146); t.yazi(ad,x,H-46,30,KREM,dis=(3,(30,15,8))); t.hap(x+54,H-204,66,54,YESIL); t.yazi(sa,x+54,H-205,31,KREM)
    return t.im

if __name__=='__main__':
    a=anasayfa().convert('RGB'); b=sira_ekrani().convert('RGB'); a.save('cik/yeni_ana.png'); b.save('cik/yeni_sr.png')
    w,h=700,1515; bas=92; ara=26; O=Image.new('RGB',(ara*3+w*2,(h+bas)*2+ara),(34,20,13)); d=ImageDraw.Draw(O)
    e1=Image.open('/home/claude/hw/tc_y/tr_ana_sayfa.jpg').convert('RGB'); e2=Image.open('/home/claude/hw/tck/tr_sira_oyun.jpg').convert('RGB'); print(e1.size,e2.size)
    for j,(l,r,ad) in enumerate(((e1,a,'Ana sayfa'),(e2,b,'Sıra Bende! (özel bölüm)'))):
        y=j*(h+bas)
        for i,(im,k,c) in enumerate(((l,'ŞİMDİ',(214,190,160)),(r,'YENİ',(246,199,96)))):
            x=ara+i*(w+ara); hh=round(w*im.height/im.width); O.paste(im.resize((w,hh),Image.LANCZOS),(x,y+bas+max(0,(h-hh)//2))); d.text((x+w/2,y+bas/2+4),k+'  ·  '+ad,font=F(38),fill=c,anchor='mm')
    O.save('Cay_yeni_ana_sayfa.jpg',quality=90); print(O.size)
