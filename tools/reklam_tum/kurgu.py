"""D&S Co. reklam/tanitim videosu kurgusu: ham oyun kaydi (886x1920, 30 kare, sessiz + ses olaylari) -> kancali, yazili, sesli video.
python3 kurgu.py <oyun> <tr|en> <9x16|1x1|4x5|16x9|onizleme> <cikis.mp4>
Hicbir magaza adi gecmez (App Store, Google Play, YouTube, Meta ve TikTok'ta ayni dosya kullanilabilir). onizleme = App Store tanitim videosu (886x1920, yalniz oyun + yazi)."""
import sys, os, subprocess, math, numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter
H = '/home/claude/'; FPS = 30; SR = 48000; HAM = H + 'gece/ham/'
C = dict(
 cay=dict(kok=H+'cayocagi/CayOcagi/Assets/CayOcagi/Resources/', font='Baloo2-ExtraBold.ttf', ham=lambda l: (HAM+f'cay/sessiz_{l}.mp4', HAM+f'cay/sesler_{l}.txt'), muzik='mus_cayocagi', zemin=H+'cayocagi/magaza/v2/pano_a.png', zx=.12, logo=lambda l,k: k+'Art/home_title.png', maskot=lambda k: k+'Art/usta_cheer.png',
   r1=(255,246,226), r2=(255,206,104), kont=(60,24,8), dug=((74,150,92),(46,108,62)), kart=(196,150,78), orta=.50, ust=.10,
   tam=(412,1652), kay=dict(w=-122,d=-26),   # tam: tahtanin tamaminin gorundugu kaynak araligi (bardak kesilmez); kay: sahneye gore kaydirma
   seg=[(.5,3.3,'k'),(5.9,8.3,'a'),(10.95,13.5,'b'),(19.0,23.9,'c'),(24.7,26.0,'w'),(26.65,28.85,'d')], onpunto=74, onyer=dict(k=300,a=310,b=300,c=300,d=1748),
   tr=dict(k='Hangi bardağa\ndökersin?',a='Dokun, dök, sırala!',b='Buğu, kapak,\nkesme şeker',c='Her bardakta\ntek çay kalsın',w='Üç yıldızı kap!',d="Rize'den İstanbul'a\nçay yolculuğu",s='Yüzlerce bölüm, ücretsiz',cta='HEMEN OYNA'),
   en=dict(k='Which glass\nwould you pick?',a='Tap, pour, sort!',b='Steam, lids,\nsugar cubes',c='One kind of tea\nin every glass',w='Grab three stars!',d='A tea journey\nfrom Rize to Istanbul',s='Hundreds of levels, free',cta='PLAY NOW')),
 hali=dict(kok=H+'dedemindeposu/PirilHali/Assets/PirilHali/Resources/', font='Nunito-Black.ttf', ham=lambda l: (HAM+f'hali/sessiz_{l}.mp4', HAM+f'hali/sesler_{l}.txt'), muzik='mus_game', zemin=H+'dedemindeposu/magaza/v2/pano_a.jpg', zx=.10, logo=lambda l,k: k+f'Art/logo_{l}.png', maskot=lambda k: k+'Art/pamuk_cheer.png',
   r1=(255,255,255), r2=(255,226,120), kont=(8,58,66), dug=((44,190,166),(20,132,118)), kart=(34,174,151), orta=.50, ust=.118,
   seg=[(.4,3.2,'k'),(3.6,7.8,'a'),(10.0,11.8,'b'),(12.1,13.9,'w'),(17.75,20.6,'c'),(21.8,24.8,'e'),(28.6,30.3,'d')], onpunto=68, onyer=dict(k=366,a=366,b=366,c=366,e=372,d=1742),   # saniyeler ham/hali/konsol_*.txt VSAHNE isaretlerinden
   tr=dict(k='Bu halı\nkurtulur mu?',a='Fırçala, desen\nortaya çıksın',b='Pırıl pırıl!',w='',c='Kirin altında\nkayıp hazineler',e='Her halının\nbir hikâyesi var',d='Dükkânını süsle',s='Yüzlerce halı, ücretsiz',cta='HEMEN OYNA'),
   en=dict(k='Can this rug\nbe saved?',a='Scrub it and\nreveal the pattern',b='Spotless!',w='',c='Lost treasures\nunder the dirt',e='Every rug\nhas its own story',d='Decorate your shop',s='Hundreds of rugs, free',cta='PLAY NOW')),
 uu=dict(kok=H+'ucteuc/UcteUc/Assets/UcteUc/Resources/', font='Rowdies-Bold.ttf', ham=lambda l: (H+f'gece/ham_uu/sessiz_{l}.mp4', H+f'gece/ham_uu/sesler_{l}.txt'), muzik='mus_game', zemin=H+'ucteuc/UcteUc/Assets/UcteUc/Resources/Art/bg_home.png', zx=.5, logo=lambda l,k: k+f'Art/logo_{l}.png', maskot=lambda k: k+'Art/pamuk_cheer.png',
   r1=(255,250,236), r2=(255,212,96), kont=(18,34,74), dug=((52,168,108),(28,120,76)), kart=(214,164,74), orta=.47, ust=.06,
   seg=[(14.9,17.4,'k'),(3.4,7.4,'a'),(23.4,26.5,'b'),(29.4,32.3,'c'),(33.2,35.0,'d')], alt='', onpunto=60, onyer=dict(k=1680,a=1680,b=1680,c=1680,d=1700),
   tr=dict(segon=[(14.4,17.4,'k'),(2.4,7.4,'a'),(22.7,26.5,'b'),(28.9,32.3,'c'),(33.2,35.0,'d')],k='Üçüncüsünü\ngörebiliyor musun?',a='Üç aynısını bul,\nrafa gönder!',b='Zincir, çuval, ip:\nengelleri aç!',c='Yüzlerce zorlu\nbölüm',d='16 dükkânlık\nçarşıyı gez',s='Çarşıda bulmaca, ücretsiz',cta='HEMEN OYNA'),
   en=dict(segon=[(14.4,17.4,'k'),(2.4,7.4,'a'),(22.7,26.5,'b'),(28.9,32.3,'c'),(33.2,35.0,'d')],k='Can you spot\nthe third one?',a='Find three alike,\nshelf them!',b='Chains, sacks, ropes:\nuntangle them all!',c='Hundreds of\ntricky levels',d='Explore a bazaar\nof 16 shops',s='A bazaar puzzle, free',cta='PLAY NOW')),
 vz=dict(kok=H+'vizir/Vizir/Assets/Vizir/Resources/', font='Baloo2-ExtraBold.ttf', ham=lambda l: (H+f'gece/ham_vz/sessiz_{l}.mp4', H+f'gece/ham_vz/sesler_{l}.txt'), muzik='mus_game', zemin=H+'vizir/Vizir/Assets/Vizir/Resources/Art/bg_ev.jpg', zx=.5, logo=lambda l,k: k+f'Art/logo_{l}.png', maskot=lambda k: k+'Art/ari_sevinc.png',
   r1=(255,255,255), r2=(255,214,74), kont=(74,38,8), dug=((108,186,62),(66,134,30)), kart=(240,168,40), orta=.52, ust=.0,
   seg=[(2.2,4.8,'k'),(4.8,7.9,'a'),(33.5,36.8,'b'),(17.3,20.6,'c'),(47.1,49.0,'d')], alt='', kisa=dict(b=440), onpunto=64, onyer=dict(k=440,a=440,c=436,b=514,d=1772),
   tr=dict(segon=[(2.2,4.8,'k'),(4.8,8.9,'a'),(33.5,37.0,'b'),(17.3,21.0,'c'),(47.0,49.0,'d')],k='Saklı kelimeyi\nbulabilir misin?',a='Harften harfe uç!',b='Günün mektubundaki\ngizli kelimeyi çöz',c='Yüzlerce bölüm,\n25 çiçekli çayır',d='Kendi arı\nköyünü kur',s='Arılı kelime oyunu, ücretsiz',cta='HEMEN OYNA'),
   en=dict(seg=[(2.2,4.8,'k'),(4.8,7.6,'a'),(30.3,33.7,'b'),(17.3,20.6,'c'),(46.4,48.2,'d')],segon=[(2.2,4.8,'k'),(4.8,8.6,'a'),(30.2,34.1,'b'),(17.3,21.0,'c'),(46.35,48.25,'d')],k='Can you spot\nthe hidden word?',a='Fly from letter\nto letter!',b='Crack the secret\nword of the day',c='Hundreds of levels,\n25 meadows',d='Build your own\nbee village',s='A word game with a bee, free',cta='PLAY NOW')),
 lokum=dict(kok=H+'lokumustasi/LokumUstasi/Assets/LokumUstasi/Resources/', font='SansitaSwashed-ExtraBold.ttf', ham=lambda l: (H+f'gece/ham_lk/sessiz_{l}.avi', None), efekt=lambda l: H+f'gece/ham_lk/efekt_{l}.npy', muzik='muzik_oyun', zemin=H+'lokumustasi/LokumUstasi/Assets/LokumUstasi/Resources/Art/Backgrounds/arka_ev.png', zx=.5, logo=lambda l,k: H+f'gece/ham_lk/logo_{l}.png', maskot=lambda k: k+'Art/Cirak/yildiz.png',
   r1=(255,248,236), r2=(255,206,92), kont=(22,24,72), dug=((22,160,160),(10,104,116)), kart=(214,160,74), orta=.508, ust=.235, sonbul=1.2,
   seg=[(6.05,9.6,'k'),(.15,3.2,'a'),(3.25,5.9,'b'),(10.15,14.35,'c'),(22.95,25.05,'d')],
   tr=dict(k='Tepsiyi çevirsen\nne olur?',a='Tatlıları eşleştir,\npatlat!',b='Güçlü tatlıları\nbirleştir!',c='Yüzlerce bölüm,\nhepsinde sürpriz',d='Son hamlede\ntatlı şöleni!',s='Lokum tadında bulmaca, ücretsiz',cta='Hemen Oyna'),
   en=dict(k='What if you turn\nthe tray?',a='Match the sweets,\npop them all!',b='Combine power\nsweets!',c='Hundreds of levels,\nfull of surprises',d='Finish with a\nsweet feast!',s='A sweet match-3 puzzle, free',cta='Play Now')),
 pati=dict(kok=H+'pati/PatiVapuru/Assets/Pati/Resources/', font='PaytoneOne-Regular.ttf', ham=lambda l: (HAM+f'pati/sessiz_{l}.mp4', HAM+f'pati/sesler_{l}.txt'), muzik='mus_game', zemin=H+'pati/PatiVapuru/Assets/Pati/Resources/Art/acilis_tam.png', zx=.5, logo=lambda l,k: H+f'pati/tools/art/cikti/logo_{l}.png', maskot=lambda k: k+'Art/kap_mutlu.png',
   r1=(255,255,255), r2=(255,220,104), kont=(16,44,96), dug=((240,86,76),(196,48,44)), kart=(30,74,150), orta=.47, ust=.0, sonbul=1.6,
   seg=[(2.2,5.2,'k'),(5.2,10.6,'a'),(20.4,27.2,'b'),(46.0,50.0,'c'),(63.4,66.2,'d')],
   tr=dict(k='Önce hangi\nvapuru gönderirsin?',a='Vapur kendi rengindeki\nkedileri alır',b='Dolan vapur\nyola çıkar!',c='Yüzlerce bölüm',d="Kedi Sahili'ni kur",s='Kedi bulmacası, ücretsiz',cta='HEMEN OYNA'),
   en=dict(k='Which ferry\ngoes first?',a='Each ferry picks up\nits own color',b='Full ferries\nsail away!',c='Hundreds of levels',d='Build Cat Cove',s='A cat puzzle, free',cta='PLAY NOW')),
)
# ikinci fikir: "bunu cozebilir misin" (16 sn). Ayni ham kayit, baska sahneler ve yazilar.
C['cay2']=dict(C['cay'],zemin=H+'cayocagi/magaza/v2/pano_b.png',zx=.50,seg=[(10.75,13.55,'k'),(3.3,5.3,'a'),(14.35,17.05,'b'),(21.2,23.9,'c'),(24.7,26.0,'w'),(31.3,32.75,'d')],kay=dict(w=-122,d=14),
   tr=dict(k='Bunu çözebilir\nmisin?',a='Bir yanlış dökme\nher şeyi bozar!',b='Önce düşün,\nsonra dök!',c='Her bardakta\ntek çay!',w='Üç yıldızı kap!',d="Rize'den İstanbul'a\nyola çık",s='Zorlu bölümler, ücretsiz',cta='HEMEN OYNA'),
   en=dict(k='Can you solve\nthis one?',a='One wrong pour\nruins it all!',b='Think first,\nthen pour!',c='One tea\nper glass!',w='Grab three stars!',d='Travel from Rize\nto Istanbul',s='Tricky levels, free',cta='PLAY NOW'))
# ---------------- ses ----------------
def wav(yol):
    """ogg/wav -> 48k stereo float"""
    r = subprocess.run(['ffmpeg','-v','error','-i',yol,'-f','f32le','-ac','2','-ar',str(SR),'-'],capture_output=True).stdout
    return np.frombuffer(r,np.float32).reshape(-1,2)
def bul(k, ad):
    for u in ('.wav','.ogg','.mp3'):
        if os.path.exists(k+'Audio/'+ad+u): return k+'Audio/'+ad+u
def ses(c, l, sure, seg, son):
    k=c['kok']; N=int(sure*SR); top=np.zeros((N,2),np.float32); olay=[x.split() for x in open(c['ham'](l)[1]) if x.strip()] if c['ham'](l)[1] else []; cep={}; t=0
    iz=np.load(c['efekt'](l)) if 'efekt' in c else None      # hazir videodan ayrilmis efekt izi (muzigi cikarilmis)
    for a,b,_ in seg:
        if iz is not None:
            p=iz[int(a*SR):int(b*SR)].copy(); f=int(.03*SR); p[:f]*=np.linspace(0,1,f)[:,None]; f=int(.10*SR); p[-f:]*=np.linspace(1,0,f)[:,None]; i=int(t*SR); top[i:i+len(p)]+=p[:N-i]*1.05
        for o in olay:
            s=int(o[0])/FPS
            if not (a<=s<b): continue
            ad=o[1]; v=float(o[2]) if len(o)>2 else .8; p=float(o[3]) if len(o)>3 else 1.; key=(ad,round(p,2))
            if key not in cep:
                y=bul(k,ad); x=wav(y) if y else None
                if x is not None and abs(p-1)>.01: i=np.arange(0,len(x)-1,p); x=np.stack([np.interp(i,np.arange(len(x)),x[:,q]) for q in (0,1)],1).astype(np.float32)
                cep[key]=x
            x=cep[key]
            if x is None: continue
            i=int((t+s-a)*SR); n=min(len(x),N-i)
            if n>0: top[i:i+n]+=x[:n]*v
        t+=b-a
    m=wav(bul(k,c['muzik'])); m=np.tile(m,(N//len(m)+1,1))[:N].copy(); g=np.ones(N,np.float32); f=int(.9*SR); g[-f:]=np.linspace(1,0,f); m*=(g*.55)[:,None]
    if son:
        y=bul(k,'sfx_win') or bul(k,'sfx_kazan') or bul(k,'sfx_odul')
        if y: x=wav(y); i=int((sure-son)*SR); n=min(len(x),N-i); top[i:i+n]+=x[:n]*.5
    return top*.9+m
# ---------------- yazi ----------------
_f={}
def font(c,p): return _f.setdefault((c['font'],p),ImageFont.truetype(c['kok']+'Fonts/'+c['font'],p))
def yazi(c, s, p, enEn, kontur=None, renk2=True):
    """cok satirli, konturlu, golgeli yazi; son satir vurgu renginde"""
    L=s.split('\n'); 
    while True:
        f=font(c,p); k=kontur or max(4,round(p*.085)); w=max(f.getbbox(x,stroke_width=k)[2]-f.getbbox(x,stroke_width=k)[0] for x in L)
        if w<=enEn or p<24: break
        p-=2
    asc,des=f.getmetrics(); lh=round((asc+des)*.86); W=w+60; Hh=lh*len(L)+k*2+50; im=Image.new('RGBA',(W,Hh),(0,0,0,0)); g=Image.new('L',(W,Hh),0); dg=ImageDraw.Draw(g); d=ImageDraw.Draw(im)
    for i,x in enumerate(L): dg.text((W/2,20+k+i*lh+lh/2),x,font=f,fill=255,anchor='mm',stroke_width=k+2)
    g=g.filter(ImageFilter.GaussianBlur(max(3,p*.07))).point(lambda v:v*.62); sh=Image.new('RGBA',(W,Hh),(0,0,0,255)); sh.putalpha(g); im.alpha_composite(sh,(0,round(p*.07)))
    for i,x in enumerate(L): d.text((W/2,20+k+i*lh+lh/2),x,font=f,fill=(c['r2'] if renk2 and i==len(L)-1 else c['r1'])+(255,),anchor='mm',stroke_width=k,stroke_fill=c['kont']+(255,))
    b=im.getbbox(); return im.crop(b)
def dugme(c, s, w, h):
    S=2; im=Image.new('RGBA',(w*S+40,h*S+60),(0,0,0,0)); m=Image.new('L',(w*S,h*S),0); ImageDraw.Draw(m).rounded_rectangle([0,0,w*S-1,h*S-1],h*S*.36,fill=255)
    a,b=c['dug']; gr=np.linspace(0,1,h*S)[:,None,None]; kr=(np.array(a)*(1-gr)+np.array(b)*gr).repeat(w*S,1).astype(np.uint8); yz=Image.fromarray(kr); 
    al=Image.new('RGBA',(w*S,h*S),tuple(int(x*.62) for x in b)+(255,)); al.putalpha(m); im.alpha_composite(al,(20,20+int(h*S*.09))); y2=yz.convert('RGBA'); y2.putalpha(m); im.alpha_composite(y2,(20,20)); d=ImageDraw.Draw(im); d.rounded_rectangle([24,24,20+w*S-5,20+h*S-5],h*S*.33,outline=(255,255,255,120),width=4)
    t=yazi(c,s,int(h*S*.46),w*S*.84,renk2=False); im.alpha_composite(t,(20+(w*S-t.width)//2,20+(h*S-t.height)//2-2)); return im.resize((im.width//S,im.height//S),Image.LANCZOS)
def cv(im): return cv2.cvtColor(np.array(im),cv2.COLOR_RGBA2BGRA)
def bindir(kare, im, x, y, al=1.0):
    """BGRA parcayi kareye bindir (merkez x,y)"""
    h,w=im.shape[:2]; x0=int(round(x-w/2)); y0=int(round(y-h/2)); X0,Y0=max(0,x0),max(0,y0); X1,Y1=min(kare.shape[1],x0+w),min(kare.shape[0],y0+h)
    if X1<=X0 or Y1<=Y0: return
    p=im[Y0-y0:Y1-y0,X0-x0:X1-x0]; a=(p[...,3:4].astype(np.uint16)*int(al*256)>>8).astype(np.uint16); r=kare[Y0:Y1,X0:X1]; r[:]=((p[...,:3].astype(np.uint16)*a+r.astype(np.uint16)*(255-a)+127)//255).astype(np.uint8)
def olcek(im,k): return cv2.resize(im,(max(2,int(im.shape[1]*k)),max(2,int(im.shape[0]*k))),interpolation=cv2.INTER_LINEAR)
def kapla(yol,W,Hh,x=.5,y=.5,bul_=0,koyu=1.0):
    im=Image.open(yol).convert('RGB'); r=max(W/im.width,Hh/im.height); im=im.resize((math.ceil(im.width*r),math.ceil(im.height*r)),Image.LANCZOS); l=int((im.width-W)*x); t=int((im.height-Hh)*y); im=im.crop((l,t,l+W,t+Hh))
    if bul_: im=im.resize((W//6,Hh//6),Image.BILINEAR).filter(ImageFilter.GaussianBlur(bul_)).resize((W,Hh),Image.BICUBIC)
    a=np.array(im).astype(np.float32)*koyu; return cv2.cvtColor(a.clip(0,255).astype(np.uint8),cv2.COLOR_RGB2BGR)
def pop(t,s=.28):
    if t>=s: return 1.
    x=t/s; return .7+.3*(1+2.2*(x-1)**3+1.2*(x-1)**2)
def okuyucu(yol,a,b,w,h,cx=0,cy=0,cw=886,ch=1920):
    return subprocess.Popen(['ffmpeg','-v','error','-ss',f'{a:.3f}','-i',yol,'-t',f'{b-a:.3f}','-vf',f'crop={cw}:{ch}:{cx}:{cy},scale={w}:{h}:flags=bicubic','-f','rawvideo','-pix_fmt','bgr24','-'],stdout=subprocess.PIPE)

def yap(oyun, l, bicim, cikis):
    c=C[oyun]; k=c['kok']; T=c[l]; onz=bicim=='onizleme'; seg=(onz and T.get('segon')) or T.get('seg') or c['seg']; W,Hh={'9x16':(1080,1920),'1x1':(1080,1080),'4x5':(1080,1350),'16x9':(1920,1080),'onizleme':(886,1920)}[bicim]; son=0 if onz else 3.0; top=sum(b-a for a,b,_ in seg)+son
    yol=c['ham'](l)[0]
    # yerlesim: oyun alani (x,y,w,h) ve kaynak kirpma
    if onz: ox,oy,ow,oh=0,0,W,Hh; kir=(0,0,886,1920)
    elif bicim=='9x16': ox,oy,ow,oh=0,0,W,Hh; ch=round(1920*886/1080); kir=(0,0,886,ch)
    elif bicim=='16x9': u=int(1920*c['ust']); oh=984; ow=round(oh*886/(1920-u)/2)*2; ox,oy=1540-ow//2,48; kir=(0,u,886,1920-u)
    else:
        ow=800 if bicim=='4x5' else 640; oh=980 if bicim=='4x5' else 800; ox=(W-ow)//2; oy=Hh-oh-(44 if bicim=='4x5' else 36); ch=round(886*oh/ow); cy=int(np.clip(1920*c['orta']-ch/2,0,1920-ch)); kir=(0,cy,886,ch)
    tam=None if onz else c.get('tam')
    if tam:   # oyun tahtasinin tamami kartin icinde: hicbir bardak kesilmez
        ch=tam[1]-tam[0]
        if bicim=='9x16': ow=900; oh=round(ch*ow/886/2)*2; ox,oy=(W-ow)//2,428
        elif bicim=='1x1': oh=852; ow=round(886*oh/ch/2)*2; ox,oy=(W-ow)//2,Hh-852-24
        elif bicim=='4x5': oh=1064; ow=round(886*oh/ch/2)*2; ox,oy=(W-ow)//2,Hh-1064-34
        else: oh=992; ow=round(886*oh/ch/2)*2; ox,oy=W-ow-64,44
        kir=(0,tam[0],886,ch)
        if bicim in c.get('kartyer',{}): ow,oh,ox,oy=c['kartyer'][bicim]   # istege bagli: karta elle yer
    kart=bicim in ('1x1','4x5','16x9') or bool(tam); zem=None
    if kart:
        zem=kapla(c['zemin'],W,Hh,c['zx'],.5,2.2 if bicim!='16x9' else 1.2,.74); m=np.zeros((Hh,W),np.uint8); r=44; b=10
        def yuv(im,x,y,w,h,rr,v): cv2.rectangle(im,(x+rr,y),(x+w-rr,y+h),v,-1); cv2.rectangle(im,(x,y+rr),(x+w,y+h-rr),v,-1); [cv2.circle(im,(q,z),rr,v,-1,cv2.LINE_AA) for q in (x+rr,x+w-rr) for z in (y+rr,y+h-rr)]
        yuv(m,ox-b,oy-b+14,ow+2*b,oh+2*b,r+b,255); m=cv2.GaussianBlur(m,(0,0),22); zem=(zem*(1-(m[...,None]/255.)*.5)).astype(np.uint8); yuv(zem,ox-b,oy-b,ow+2*b,oh+2*b,r+b,tuple(int(q) for q in c['kart'][::-1])); mk=np.zeros((oh,ow),np.uint8); yuv(mk,0,0,ow-1,oh-1,r,255); mk=(mk[...,None].astype(np.uint16))
    lg=Image.open(c['logo'](l,k)).convert('RGBA'); lg=lg.crop(lg.getbbox()); mas=Image.open(c['maskot'](k)).convert('RGBA'); mas=mas.crop(mas.getbbox())
    def ol(im,w=None,h=None): r=min((w or 9e9)/im.width,(h or 9e9)/im.height); return im.resize((round(im.width*r),round(im.height*r)),Image.LANCZOS)
    if bicim=='16x9' and tam: sol=(ox-10)//2; L=cv(ol(lg,600,330)); bindir(zem,L,sol,215); M=cv(ol(mas,430,410)); bindir(zem,M,236,Hh-M.shape[0]//2+6)
    elif bicim=='16x9': L=cv(ol(lg,620,360)); bindir(zem,L,645,250); M=cv(ol(mas,400,390)); bindir(zem,M,250,Hh-M.shape[0]//2+6)
    elif bicim=='9x16' and tam and 'kartyer' not in c: L=cv(ol(lg,420,168)); bindir(zem,L,W//2,(oy+oh+Hh)//2+4)
    # yazilar
    if bicim=='16x9' and tam: yz=lambda s,h: cv(yazi(c,s,112 if h else 100,980)); yer=((ox-10)//2,545)
    elif bicim=='9x16' and tam: yz=lambda s,h: cv(yazi(c,s,124 if h else 112,1000)); yer=(W//2,(oy-10)//2+10)
    elif bicim=='1x1' and tam: yz=lambda s,h: cv(yazi(c,s,72 if h else 68,980)); yer=(W//2,(oy-10)//2+5)
    elif bicim=='4x5' and tam: yz=lambda s,h: cv(yazi(c,s,90 if h else 84,980)); yer=(W//2,(oy-10)//2+6)
    elif bicim=='16x9': yz=lambda s,h: cv(yazi(c,s,104 if h else 88,920)); yer=(735,575)
    elif bicim=='1x1': yz=lambda s,h: cv(yazi(c,s,84 if h else 74,980)); yer=(W//2,(oy-10)//2+4)
    elif bicim=='4x5': yz=lambda s,h: cv(yazi(c,s,108 if h else 92,1000)); yer=(W//2,(oy-10)//2+8)
    elif onz: yz=lambda s,h: cv(yazi(c,s,c.get('onpunto',78),800)); yer=(W//2,330)
    else: yz=lambda s,h: cv(yazi(c,s,128 if h else 104,980)); yer=(W//2,290)
    Y={a:yz(T[a],a=='k') if T[a] else np.zeros((2,2,4),np.uint8) for _,_,a in seg}
    # son kart
    if son:
        S=kapla(c['zemin'],W,Hh,c['zx'],.4,c.get('sonbul',0),.92); yat=W>Hh; lw={'9x16':900,'1x1':620,'4x5':760,'16x9':800}[bicim]; lh={'9x16':620,'1x1':400,'4x5':520,'16x9':470}[bicim]; SL=cv(ol(lg,lw,lh)); mh={'9x16':720,'1x1':430,'4x5':560,'16x9':780}[bicim]; SM=cv(ol(mas,mh*1.25,mh)); SY=cv(yazi(c,T['s'],{'9x16':70,'1x1':50,'4x5':58,'16x9':66}[bicim],W*.86 if not yat else 1000,renk2=False)); SD=cv(dugme(c,T['cta'],{'9x16':640,'1x1':440,'4x5':520,'16x9':560}[bicim],{'9x16':168,'1x1':112,'4x5':134,'16x9':148}[bicim]))
        yk=np.linspace(0,1,Hh)[:,None,None]; S=(S*(1-.42*np.abs(yk-.45)*1.4)).astype(np.uint8)
        if yat: P=dict(l=(590,300),y=(590,610),d=(590,790),m=(1470,Hh-SM.shape[0]//2+10))
        elif bicim=='9x16': P=dict(l=(W//2,430),y=(W//2,860),d=(W//2,1040),m=(W//2,Hh-SM.shape[0]//2+30))
        elif bicim=='4x5': P=dict(l=(W//2,290),y=(W//2,600),d=(W//2,725),m=(W//2,Hh-SM.shape[0]//2+30))
        else: P=dict(l=(W//2,220),y=(W//2,470),d=(W//2,570),m=(W//2,Hh-SM.shape[0]//2+24))
        for q in ('l','y'): pass
    au='/tmp/kurgu_%d.wav'%os.getpid(); s=ses(c,l,top,seg,son); import wave
    with wave.open(au,'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(s,-1,1)*32767).astype(np.int16).tobytes())
    en=subprocess.Popen(['ffmpeg','-v','error','-y','-f','rawvideo','-pix_fmt','bgr24','-s',f'{W}x{Hh}','-r',str(FPS),'-i','-','-i',au,'-af','loudnorm=I=-15:TP=-1.5:LRA=9','-ar','48000','-c:v','libx264','-preset','veryfast','-crf','19','-profile:v','high','-level','4.2','-pix_fmt','yuv420p','-c:a','aac','-b:a','192k','-ac','2','-movflags','+faststart','-shortest',cikis],stdin=subprocess.PIPE)
    gec=None
    if bicim=='9x16' and not tam:   # ustte marka renginde gecis: oyun ust cubugu geri planda kalir, yazi okunur
        def gecis(gy): y_=np.arange(gy)/gy; k_=np.clip((1-y_)/.40,0,1); al_=(k_*k_*(3-2*k_)*.93*255).astype(np.uint16)[:,None,None]; gr_=np.array(c['kont'][::-1],np.uint16)[None,None,:]; return (gy,al_,gr_)
        gec=gecis(580)
    son_k=None
    for si,(a,b,ad) in enumerate(seg):
        rd=okuyucu(yol,a,b,ow,oh,kir[0],kir[1]+(c.get('kay',{}).get(ad,0) if tam else 0),kir[2],kir[3]); n=round((b-a)*FPS); yy=Y[ad]; gh=c.get('kisa',{}).get(ad,580); yk_=c['onyer'].get(ad,yer[1]) if onz and 'onyer' in c else yer[1]-(round((580-gh)*.42) if bicim=='9x16' and not tam else 0)
        if gec is not None: gec=gecis(gh)   # 'kisa': oyunun ust bilgisi gorunsun diye alcak gecis
        for i in range(n):
            q=rd.stdout.read(ow*oh*3)
            if len(q)<ow*oh*3: ham=son_h
            else: ham=np.frombuffer(q,np.uint8).reshape(oh,ow,3); son_h=ham
            if kart: kare=zem.copy(); r=kare[oy:oy+oh,ox:ox+ow]; r[:]=((ham.astype(np.uint16)*mk+r.astype(np.uint16)*(255-mk))//255).astype(np.uint8)
            else: kare=ham.copy()
            altta=(ad in c.get('alt','') or not T[ad]) and bicim=='9x16' and not tam
            if gec is not None and not altta: u_=kare[:gec[0]].astype(np.uint16); kare[:gec[0]]=((u_*(255-gec[1])+gec[2]*gec[1])//255).astype(np.uint8)
            t=i/FPS; kal=(n-i)/FPS; al=min(1,t/.12,1 if si==len(seg)-1 and onz else kal/.12)
            p=pop(t); im=yy if p>=.999 else olcek(yy,p)
            if ad=='k' and p>=.999: im=olcek(yy,1+.018*math.sin((t-.28)*5.2))
            bindir(kare,im,yer[0],1610 if altta else yk_,al)
            if si>0 and i<3 and son_k is not None: kare=cv2.addWeighted(kare,(i+1)/4,son_k,1-(i+1)/4,0)
            en.stdin.write(kare.tobytes())
        son_k=kare; rd.stdout.close(); rd.wait()
    for i in range(round(son*FPS)):
        t=i/FPS; kare=S.copy(); bindir(kare,SM if t>.35 else olcek(SM,pop(t,.35)),P['m'][0],P['m'][1]+6*math.sin(t*3.2),min(1,t/.15)); bindir(kare,SL if t>.3 else olcek(SL,pop(t,.3)),*P['l'],min(1,t/.12)); bindir(kare,SY,*P['y'],min(1,max(0,t-.25)/.2))
        if t>.4: bindir(kare,olcek(SD,(pop(t-.4)*(1+.035*math.sin((t-.7)*6.5)) if t>.7 else pop(t-.4))),*P['d'],min(1,(t-.4)/.12))
        if i<4 and son_k is not None: kare=cv2.addWeighted(kare,(i+1)/5,son_k,1-(i+1)/5,0)
        en.stdin.write(kare.tobytes())
    en.stdin.close(); en.wait(); os.remove(au); print(cikis,f'{top:.1f} sn')
if __name__=='__main__': yap(*sys.argv[1:5])
