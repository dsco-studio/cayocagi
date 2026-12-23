"""D&S Co. reklam gorselleri: 6 oyun x 2 dil x 5 fikir x 4 boy (1080x1920, 1200x1200, 1200x1500, 1200x628) = oyun basina 40 gorsel.
python3 reklam.py <oyun|hepsi> [tr|en] ; cikis: cik/<oyun>/<oyun>_<dil>_<fikir>_<boy>.jpg
Oyun ici goruntuler gercek ekranlardir. Google kurallari geregi kare/yatay gorsellerde "indir/oyna" dugmesi YOK; yalniz 9:16 (Meta/TikTok) dugmeli."""
import sys, os, math, subprocess, importlib.util
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
H='/home/claude/'; G=H+'gece/'; CIK=G+'gorsel/cik/'
sp=importlib.util.spec_from_file_location('kurgu',G+'video/kurgu.py'); K=importlib.util.module_from_spec(sp); sp.loader.exec_module(K)
yazi,dugme=K.yazi,K.dugme
C={k:dict(v) for k,v in K.C.items()}
LK=H+'lokumustasi/LokumUstasi/Assets/LokumUstasi/Resources/'
C['lokum']=dict(kok=LK,font='SansitaSwashed-ExtraBold.ttf',logo=lambda l,k:k+f'Art/UI/logo_{l}.png',maskot=lambda k:k+'Art/Cirak/sunum.png',zemin=LK+'Art/Backgrounds/arka_ev.png',zx=.5,r1=(255,248,236),r2=(255,206,92),kont=(22,24,72),dug=((22,160,160),(10,104,116)),kart=(214,160,74),tr=dict(cta='HEMEN OYNA'),en=dict(cta='PLAY NOW'))
BOY={'9x16':(1080,1920),'1x1':(1200,1200),'4x5':(1200,1500),'191':(1200,628)}
_v={}
def video(oyun,l,t):
    """ham oyun kaydindan t saniyesindeki kare"""
    yol=K.C[oyun]['ham'](l)[0]; a=(yol,t)
    if a not in _v:
        r=subprocess.run(['ffmpeg','-v','error','-ss',f'{t:.2f}','-i',yol,'-frames:v','1','-f','rawvideo','-pix_fmt','rgb24','-'],capture_output=True).stdout
        _v[a]=Image.frombytes('RGB',(886,1920),r).resize((1080,2340),Image.LANCZOS)
    return _v[a].copy()
def ekran(kls,l,ad): return Image.open(f'{G}{kls}/{l}_{ad}.jpg').convert('RGB')
def kirp(im,w,h,mx=.5,my=.5,olcek=1.0):
    """im icinden (mx,my) merkezli, w:h oraninda, olcek=1 tam genislik; cikis w x h"""
    cw=im.width*olcek; ch=cw*h/w
    if ch>im.height: ch=im.height; cw=ch*w/h
    x=min(max(im.width*mx-cw/2,0),im.width-cw); y=min(max(im.height*my-ch/2,0),im.height-ch)
    return im.crop((round(x),round(y),round(x+cw),round(y+ch))).resize((round(w),round(h)),Image.LANCZOS)
def yuvar(im,r):
    m=Image.new('L',(im.width*2,im.height*2),0); ImageDraw.Draw(m).rounded_rectangle([0,0,im.width*2-1,im.height*2-1],r*2,fill=255); im=im.convert('RGBA'); im.putalpha(m.resize(im.size,Image.LANCZOS)); return im
def kart(im,renk,r=44,b=11):
    """yuvarlak koseli, cerceveli, golgeli kart"""
    w,h=im.size; P=54; o=Image.new('RGBA',(w+2*(b+P),h+2*(b+P)),(0,0,0,0)); g=Image.new('L',o.size,0); ImageDraw.Draw(g).rounded_rectangle([P,P+16,P+w+2*b,P+h+2*b+16],r+b,fill=150); g=g.filter(ImageFilter.GaussianBlur(20)); s=Image.new('RGBA',o.size,(0,0,0,255)); s.putalpha(g); o.alpha_composite(s)
    c=Image.new('RGBA',(w+2*b,h+2*b),tuple(renk)+(255,)); ac=tuple(min(255,int(v+(255-v)*.45)) for v in renk); d=ImageDraw.Draw(c); d.rectangle([0,0,c.width,c.height],fill=tuple(renk)+(255,)); c=yuvar(c,r+b); d=ImageDraw.Draw(c); d.rounded_rectangle([3,3,c.width-4,c.height-4],r+b-3,outline=ac+(255,),width=3); o.alpha_composite(c,(P,P)); o.alpha_composite(yuvar(im,r),(P+b,P+b)); return o
def koy(z,im,x,y): z.alpha_composite(im,(round(x-im.width/2),round(y-im.height/2))) if x-im.width/2>=0 and y-im.height/2>=0 else yapis(z,im,x,y)
def yapis(z,im,x,y):
    l,t=round(x-im.width/2),round(y-im.height/2); s=im.crop((max(0,-l),max(0,-t),min(im.width,z.width-l),min(im.height,z.height-t))); z.alpha_composite(s,(max(0,l),max(0,t)))
def sig(im,w=9e9,h=9e9): r=min(w/im.width,h/im.height); return im.resize((max(1,round(im.width*r)),max(1,round(im.height*r))),Image.LANCZOS)
def ac(yol): im=Image.open(yol).convert('RGBA'); return im.crop(im.getbbox())
def logoAc(c,l):
    im=ac(c['logo'](l,c['kok']))
    if c.get('zincir'):   # asili tabela: uzun zinciri kes, tabela kalsin
        a=np.asarray(im.getchannel('A'))>40; g=a.sum(1); y=int(np.argmax(g>im.width*.35)); im=im.crop((0,max(0,y-int(im.width*.10)),im.width,im.height))
    return im
def golgeli(im,g=16,a=120):
    P=40; o=Image.new('RGBA',(im.width+2*P,im.height+2*P),(0,0,0,0)); m=Image.new('L',o.size,0); m.paste(im.getchannel('A').point(lambda v:v*a//255),(P,P+g//2)); m=m.filter(ImageFilter.GaussianBlur(g)); s=Image.new('RGBA',o.size,(0,0,0,255)); s.putalpha(m); o.alpha_composite(s); o.alpha_composite(im,(P,P)); return o
def zemin(c,W,Hh,bul=0,koyu=1.0,y=.5,yol=None,x=None):
    im=Image.open(yol or c['zemin']).convert('RGB'); r=max(W/im.width,Hh/im.height)*(c.get('zbuyut',1) if Hh>W else 1); y=c.get('zy',y) if Hh>W else y; im=im.resize((math.ceil(im.width*r),math.ceil(im.height*r)),Image.LANCZOS); l=int((im.width-W)*(c['zx'] if x is None else x)); t=int((im.height-Hh)*y); im=im.crop((l,t,l+W,t+Hh))
    if bul: im=im.resize((max(8,W//5),max(8,Hh//5)),Image.BILINEAR).filter(ImageFilter.GaussianBlur(bul)).resize((W,Hh),Image.BICUBIC)
    a=np.asarray(im).astype(np.float32)*koyu; return Image.fromarray(a.clip(0,255).astype(np.uint8)).convert('RGBA')
def perde(z,c,ust=0,alt=0,g=.92):
    """ust/alt marka rengi gecisi"""
    W,Hh=z.size; a=np.zeros((Hh,W),np.float32); y=np.arange(Hh)
    if ust: t=np.clip((1-y/ust)/.55,0,1); a=np.maximum(a,(t*t*(3-2*t)*g)[:,None])
    if alt: t=np.clip((1-(Hh-1-y)/alt)/.55,0,1); a=np.maximum(a,(t*t*(3-2*t)*g)[:,None])
    p=Image.new('RGBA',z.size,tuple(c['kont'])+(255,)); p.putalpha(Image.fromarray((a*255).astype(np.uint8))); z.alpha_composite(p)
def etiket(c,s,h,renk=None):
    """kucuk hap etiket"""
    f=ImageFont.truetype(c['kok']+'Fonts/'+c['font'],round(h*.56)); w=round(f.getlength(s))+round(h*.9); S=2; im=Image.new('RGBA',(w*S,h*S),(0,0,0,0)); d=ImageDraw.Draw(im); a,b=renk or c['dug']; d.rounded_rectangle([0,0,w*S-1,h*S-1],h*S/2,fill=tuple(b)+(255,)); d.rounded_rectangle([0,0,w*S-1,h*S*.9],h*S*.45,fill=tuple(a)+(255,)); im=im.resize((w,h),Image.LANCZOS); d=ImageDraw.Draw(im); d.text((w/2,h*.46),s,font=f,fill=(255,255,255,255),anchor='mm',stroke_width=max(1,h//26),stroke_fill=tuple(int(v*.6) for v in b)+(255,)); return golgeli(im,10,110)
def serit(c,s,h):
    """capraz 'zor bolum' seridi"""
    f=ImageFont.truetype(c['kok']+'Fonts/'+c['font'],round(h*.58)); w=round(f.getlength(s))+round(h*1.6); im=Image.new('RGBA',(w*2,h*2),(0,0,0,0)); d=ImageDraw.Draw(im); k=h*.45; d.polygon([(0,0),(w*2,0),(w*2-k,h),(w*2,h*2),(0,h*2),(k,h)],fill=(214,44,44,255)); d.line([(k*.6,h*.16),(w*2-k*.6,h*.16)],fill=(255,150,130,255),width=5); d.line([(k*.6,h*1.84),(w*2-k*.6,h*1.84)],fill=(150,20,24,255),width=5); im=im.resize((w,h),Image.LANCZOS); d=ImageDraw.Draw(im); d.text((w/2,h*.48),s,font=f,fill=(255,255,255,255),anchor='mm',stroke_width=max(2,h//24),stroke_fill=(120,14,20,255)); return golgeli(im,12,130)
def ok(c,h):
    S=2; im=Image.new('RGBA',(h*S,h*S),(0,0,0,0)); d=ImageDraw.Draw(im); d.ellipse([0,0,h*S-1,h*S-1],fill=(255,255,255,255)); d.ellipse([10,10,h*S-11,h*S-11],fill=tuple(c['dug'][0])+(255,)); u=h*S; d.polygon([(u*.36,u*.26),(u*.74,u*.5),(u*.36,u*.74)],fill=(255,255,255,255)); return golgeli(im.resize((h,h),Image.LANCZOS),10,120)

# ---------------- oyun ayarlari ----------------
exec(open(G+'gorsel/oyunlar.py',encoding='utf-8').read())

# ---------------- bes fikir ----------------
def kanca(o,l,b):
    c=C[o]; g=O[o]; W,Hh=BOY[b]; T=g['yazi'][l]; im,mx,my,ol=g['kanca'](l)
    if b=='9x16':
        z=kirp(im,W,Hh,.5,g.get('dikey',.52)).convert('RGBA'); perde(z,c,620,430); koy(z,yazi(c,T['kanca'],122,960),W/2,250); koy(z,dugme(c,c[l]['cta'],620,150),W/2,1700); lg=golgeli(sig(logoAc(c,l),330,150),8,120); return z
    if b=='191':
        z=zemin(c,W,Hh,2.4,.72); kw,kh=g.get('k191',(470,548)); koy(z,kart(kirp(im,kw,kh,mx,g.get('ky191',my),ol),c['kart'],38,9),W-kw/2-(44 if kw>440 else 74),Hh/2); sol=(W-kw-88)/2+6; koy(z,golgeli(sig(logoAc(c,l),430,190),10,120),sol,128); koy(z,yazi(c,T['kanca'],78,590),sol,398); return z
    z=zemin(c,W,Hh,2.4,.74); kh=852 if b=='1x1' else 1100; kw=round(kh*g.get('oran',.74)); ky=Hh-kh/2-46; kx=kw/2+58 if b=='1x1' else kw/2+66; y=yazi(c,T['kanca'],108 if b=='1x1' else 124,1100); koy(z,y,W/2,(ky-kh/2)/2+4); koy(z,kart(kirp(im,kw,kh,mx,my,ol),c['kart']),kx,ky)
    bw=W-(kx+kw/2); m=golgeli(sig(ac(g['maskot2']),bw+(120 if b=='1x1' else g.get('mfaz',170)),560 if b=='1x1' else 600),12,130); koy(z,m,W-m.width/2+52,Hh-m.height/2+44); return z
def karakter(o,l,b):
    c=C[o]; g=O[o]; W,Hh=BOY[b]; T=g['yazi'][l]; z=zemin(c,W,Hh,g.get('kbul',0),.96,g.get('ky',.5),g.get('kzemin'),g.get('kx')); lg=logoAc(c,l); ms=ac(g['maskot'])
    if b=='191':
        gx=np.clip((np.arange(W)-300)/620,0,1); gx=gx*gx*(3-2*gx)*g.get('kperde',.55); q=Image.new('RGBA',z.size,tuple(c['kont'])+(255,)); q.putalpha(Image.fromarray(np.repeat((gx*255).astype(np.uint8)[None,:],Hh,0))); z.alpha_composite(q); m=golgeli(sig(ms,560,560),14,130); koy(z,m,300,Hh-m.height/2+34); koy(z,golgeli(sig(lg,560,270),14,140),W-330,182); koy(z,yazi(c,T['karakter'],72,600),W-330,452); return z
    lh={'9x16':520,'1x1':350,'4x5':430}[b]; lw={'9x16':900,'1x1':760,'4x5':880}[b]; mh=g.get('mh',{'9x16':860,'1x1':620,'4x5':800})[b]; pt={'9x16':108,'1x1':88,'4x5':104}[b]
    perde(z,c,0,{'9x16':760,'1x1':470,'4x5':560}[b],.86); L=golgeli(sig(lg,lw,lh),16,140); koy(z,L,W/2,{'9x16':330,'1x1':205,'4x5':260}[b]); m=golgeli(sig(ms,mh*1.2,mh),16,130); alt={'9x16':1330,'1x1':985,'4x5':1240}[b]; koy(z,m,W/2,alt-m.height/2+40); koy(z,yazi(c,T['karakter'],pt,W-90),W/2,{'9x16':1450,'1x1':1070,'4x5':1345}[b])
    if b=='9x16': koy(z,dugme(c,c[l]['cta'],620,150),W/2,1710)
    return z
def ikili(o,l,b):
    c=C[o]; g=O[o]; W,Hh=BOY[b]; T=g['yazi'][l]; (a1,x1,y1,o1),(a2,x2,y2,o2)=g['ikili'](l); z=zemin(c,W,Hh,2.4,.74); e1,e2=T['etiket']
    if b=='191': kw,kh,ky,kx=376,440,Hh-440/2-30,226; pt,yy,eh=62,66,58
    elif b=='1x1': kw,kh,ky,kx=520,800,Hh-800/2-44,287; pt,yy,eh=100,172,84
    elif b=='4x5': kw,kh,ky,kx=524,1060,Hh-1060/2-44,288; pt,yy,eh=118,192,90
    else: kw,kh,ky,kx=478,1130,945,260; pt,yy,eh=118,190,84
    if b=='4x5' and 'ik4x5' in g: kw,kh,ky=g['ik4x5']; kx=kw/2+26; pt,yy,eh=132,258,96
    t=T['ikili'].replace('\n',' ') if b=='191' else T['ikili']; koy(z,yazi(c,t,pt,W-70),W/2,yy)
    koy(z,kart(kirp(a1,kw,kh,x1,y1,o1),(150,150,156),36,9),W/2-kx,ky); koy(z,kart(kirp(a2,kw,kh,x2,y2,o2),c['kart'],36,9),W/2+kx,ky)
    for s,x,r in ((e1,W/2-kx,((120,124,136),(84,88,100))),(e2,W/2+kx,c['dug'])): koy(z,etiket(c,s,eh,r),x,ky-kh/2+4)
    koy(z,ok(c,round(eh*1.35)),W/2,ky)
    if b=='9x16': koy(z,dugme(c,c[l]['cta'],620,150),W/2,1690)
    return z
def zor(o,l,b):
    c=C[o]; g=O[o]; W,Hh=BOY[b]; T=g['yazi'][l]; im,mx,my,ol=g['zor'](l); ms=ac(g['maskot3'])
    if b=='191':
        z=zemin(c,W,Hh,2.4,.6); zw,zh=g.get('z191',(500,600)); k=kart(kirp(im,zw,zh,mx,g.get('zy191',my),ol),c['kart'],38,9).rotate(-4,Image.BICUBIC,expand=True); koy(z,k,W-300,Hh/2+4); m=golgeli(sig(ms,250,250),10,130); koy(z,m,m.width/2-14,Hh-m.height/2+30); koy(z,serit(c,T['serit'],70).rotate(4,Image.BICUBIC,expand=True),310,92); koy(z,yazi(c,T['zor'],74,600),322,290); return z
    if b!='9x16':
        z=zemin(c,W,Hh,3,.52,yol=g.get('zorzemin')); perde(z,c,520,260,.8); kh=776 if b=='1x1' else 1026; kw=round(kh*g.get('oran',.74)); k=kart(kirp(im,kw,kh,mx,my,ol),c['kart']).rotate(-3.5,Image.BICUBIC,expand=True); koy(z,k,W-kw/2-78,Hh-kh/2-50); eh=78 if b=='1x1' else 88
        koy(z,serit(c,T['serit'],eh).rotate(2.5,Image.BICUBIC,expand=True),W/2,eh*.5+26); koy(z,yazi(c,T['zor'],100 if b=='1x1' else 120,W-90),W/2,226 if b=='1x1' else 268); bw=W-kw-78; m=golgeli(sig(ms,bw+(130 if b=='1x1' else 230),560 if b=='1x1' else 620),12,130); koy(z,m,m.width/2-50,Hh-m.height/2+44); return z
    z=kirp(im,W,Hh,mx if b!='9x16' else .5,my if b!='9x16' else g.get('dikey',.52),1.0).convert('RGBA'); u={'9x16':700,'1x1':440,'4x5':520}[b]; perde(z,c,u,{'9x16':520,'1x1':250,'4x5':300}[b]); pt={'9x16':118,'1x1':100,'4x5':116}[b]
    y=yazi(c,T['zor'],pt,W-90); koy(z,serit(c,T['serit'],{'9x16':92,'1x1':74,'4x5':84}[b]).rotate(2.5,Image.BICUBIC,expand=True),W/2,{'9x16':150,'1x1':66,'4x5':82}[b]); koy(z,y,W/2,{'9x16':362,'1x1':216,'4x5':258}[b])
    m=golgeli(sig(ms,{'9x16':400,'1x1':320,'4x5':380}[b],{'9x16':400,'1x1':320,'4x5':380}[b]),12,130); koy(z,m,m.width/2-16,(Hh-m.height/2+24) if b!='9x16' else 1560)
    if b=='9x16': koy(z,dugme(c,c[l]['cta'],620,150),W/2,1770)
    else: lg=golgeli(sig(logoAc(c,l),360,170),10,130); koy(z,lg,W-lg.width/2+6,Hh-lg.height/2+14)
    return z
def coklu(o,l,b):
    c=C[o]; g=O[o]; W,Hh=BOY[b]; T=g['yazi'][l]; E=g['coklu'](l); z=zemin(c,W,Hh,2.4,.72); r=1080/2100
    def tel(im,h,ac_): w=round(h*r); return kart(kirp(im,w,h,.5,.5),c['kart'],round(h*.045),max(6,round(h*.009))).rotate(ac_,Image.BICUBIC,expand=True)
    if b=='191':
        koy(z,golgeli(sig(logoAc(c,l),430,200),10,120),262,140); koy(z,yazi(c,T['coklu'],70,500),262,400); x=835; koy(z,tel(E[1],470,7),x-185,Hh/2+18); koy(z,tel(E[2],470,-7),x+185,Hh/2+18); koy(z,tel(E[0],560,0),x,Hh/2+2); return z
    h={'9x16':1180,'1x1':850,'4x5':1120}[b]; y={'9x16':1010,'1x1':742,'4x5':905}[b]; dx={'9x16':300,'1x1':350,'4x5':345}[b]; koy(z,yazi(c,T['coklu'],{'9x16':116,'1x1':98,'4x5':116}[b],W-70),W/2,{'9x16':200,'1x1':155,'4x5':175}[b]); koy(z,tel(E[1],h*.84,8),W/2-dx,y+30); koy(z,tel(E[2],h*.84,-8),W/2+dx,y+30); koy(z,tel(E[0],h,0),W/2,y)
    if b=='9x16': koy(z,dugme(c,c[l]['cta'],620,150),W/2,1755)
    return z
FIKIR=dict(kanca=kanca,karakter=karakter,ikili=ikili,zor=zor,coklu=coklu)
def hepsi(o,diller=('tr','en'),fik=None,boy=None):
    os.makedirs(CIK+o,exist_ok=True)
    for l in diller:
        for f,fn in FIKIR.items():
            if fik and f not in fik: continue
            for b in (boy or BOY):
                z=fn(o,l,b).convert('RGB'); y=f'{CIK}{o}/{o}_{l}_{f}_{b}.jpg'; q=92
                while True:
                    z.save(y,quality=q,subsampling=0 if q>88 else 2)
                    if os.path.getsize(y)<4_900_000 or q<70: break
                    q-=4
    print(o,len(os.listdir(CIK+o)))
def pafta(o,l,yol,h=420):
    sat=[]
    for b in ('9x16','1x1','4x5','191'):
        ims=[]
        for f in FIKIR:
            im=Image.open(f'{CIK}{o}/{o}_{l}_{f}_{b}.jpg'); hh={'9x16':620,'1x1':400,'4x5':480,'191':210}[b]; ims.append(im.resize((round(im.width*hh/im.height),hh),Image.LANCZOS))
        s=Image.new('RGB',(sum(i.width+10 for i in ims),ims[0].height+10),(30,30,30)); x=0
        for i in ims: s.paste(i,(x,0)); x+=i.width+10
        sat.append(s)
    o2=Image.new('RGB',(max(s.width for s in sat),sum(s.height for s in sat)),(30,30,30)); y=0
    for s in sat: o2.paste(s,(0,y)); y+=s.height
    o2.save(yol,quality=90); print(yol,o2.size)
if __name__=='__main__':
    os_=list(O) if sys.argv[1]=='hepsi' else sys.argv[1].split(','); dl=sys.argv[2].split(',') if len(sys.argv)>2 else ['tr','en']; fk=sys.argv[3].split(',') if len(sys.argv)>3 else None
    for o in os_:
        hepsi(o,dl,fk)
        for l in dl: pafta(o,l,f'/tmp/rk_{o}_{l}.jpg')
