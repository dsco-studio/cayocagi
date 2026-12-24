# "Sira Bende!" kipinin dekoru: ayni cay ocaginin aksami (bg_garden'dan isik ayariyla), kareli kirmizi ortu, bordo-altin yildizli cini
import numpy as np, cv2, math, cairocffi as cairo
from desen import tuval, al, serit, hx, dik, lale, yaprak, W, H
A='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/'
lin=lambda c: np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
srgb=lambda c: np.where(c<=.0031308,c*12.92,1.055*np.maximum(c,1e-9)**(1/2.4)-.055)
yum=lambda a,b,x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def aksam(cik='ui/bg_sira.png'):
    im=cv2.imread(A+'bg_garden.png').astype(np.float32)/255; im=im[...,::-1]; h,w=im.shape[:2]; c=lin(im); hsv=cv2.cvtColor(im.astype(np.float32),cv2.COLOR_RGB2HSV); hu,sa,va=hsv[...,0],hsv[...,1],hsv[...,2]; yy,xx=np.mgrid[0:h,0:w].astype(np.float32); u,v=xx/w,yy/h
    ust=((v<.215)&((u<.42)|(u>.84)|(v<.14))); fen=((u>.78)&(u<.95)&(v>.45)&(v<.60)); lm=((hu>14)&(hu<56)&(sa>.42)&(va>.70)&(ust|fen)).astype(np.float32); lm=cv2.GaussianBlur(cv2.morphologyEx(lm,cv2.MORPH_OPEN,np.ones((5,5),np.uint8)),(0,0),3.0)
    # gun isigini duzle: genis olcekli parlaklik bolunur, geriye yuzeyin kendi rengi kalir
    L=(c*np.array([.30,.55,.15])).sum(-1); Lb=cv2.GaussianBlur(L,(0,0),58); duz=c/(np.maximum(Lb,.02)**.80)[...,None]*.30; gri=duz.mean(-1,keepdims=True); duz=duz*.62+gri*.38
    # gece loslugu (lacivert) + tavandan inen sicak lamba isigi
    k=lm.copy(); hl=np.zeros_like(k)
    for s_,q in ((14,.7),(50,1.2),(140,1.9)): hl+=cv2.GaussianBlur(k,(0,0),s_)*q
    hl=np.clip(hl,0,2.2)[...,None]; tav=(np.exp(-((v-.10)/.15)**2)*.62+np.exp(-((v-.50)/.30)**2)*.10)[...,None]
    o=duz*np.array([.150,.165,.42])*.56+duz*np.array([1.30,.60,.22])*(hl*.72+tav*.50)+hl*np.array([.10,.040,.010])*.42
    o=o*(1-lm[...,None])+(c*np.array([1.30,1.02,.66])*1.4)*lm[...,None]
    # pencere camlari: alacakaranlik gokyuzu, uzakta isikli evler
    cam=np.zeros((h,w),np.uint8); cv2.fillPoly(cam,[np.array([(948,388),(1068,372),(1068,806),(956,806)])],255); cv2.fillPoly(cam,[np.array([(1024,140),(1080,126),(1080,346),(1006,356),(1012,300),(1024,250)])],255); pm=(cv2.GaussianBlur(cam,(0,0),2.2).astype(np.float32)/255); yes=((hu>62)&(hu<150)&(va<.62)).astype(np.float32); pm=pm*(1-.75*cv2.GaussianBlur(yes,(0,0),2.0)); pm=pm[...,None]
    t=yum(.10,.42,v)[...,None]; gk=np.array([.020,.026,.115])*(1-t)+np.array([.36,.105,.20])*t; r=np.random.RandomState(3); ev=np.zeros((h,w,3),np.float32)
    for i in range(16): x,y,R=r.uniform(955,1075),r.uniform(560,790),r.uniform(5,12); d=np.hypot(xx-x,yy-y); ev+=(np.clip((R-d)/3+.5,0,1)*r.uniform(.25,.8))[...,None]*np.array([1.0,.55,.22])
    o=o*(1-pm)+(gk*.95+ev*.55+c*.03)*pm
    amp=np.zeros((h,w,3),np.float32)
    for (x0,y0,x1,y1,sar,n) in ((-.02,.060,1.02,.034,.072,11),(-.02,.158,1.02,.120,.056,9)):
        # kablo
        q=xx/w; yk=(y0+(y1-y0)*(q-x0)/(x1-x0)+sar*4*((q-x0)/(x1-x0))*(1-(q-x0)/(x1-x0)))*h; o=o*(1-.62*np.exp(-((yy-yk+15)/2.4)**2))[...,None]
        for i in range(n):
            t_=(i+.5)/n; x=x0+(x1-x0)*t_; y=y0+(y1-y0)*t_+sar*4*t_*(1-t_); R=(11+r.rand()*4); d=np.hypot((xx-x*w),(yy-y*h)); amp+=(np.clip((R-d)/3+.5,0,1)*.90+np.exp(-(d/(R*2.2))**2)*.24+np.exp(-(d/(R*6))**2)*.022)[...,None]*np.array([1.0,.62,.27])
    o=o+amp*1.1; o=o*(1-.30*np.clip(((u-.5)*1.5)**2,0,1))[...,None]
    m=o.max(-1,keepdims=True); o=o*np.where(m>.75,(.75+(1-np.exp(-(m-.75)/.35))*.25)/np.maximum(m,1e-6),1)
    cv2.imwrite(cik,(np.clip(srgb(np.clip(o,0,1)),0,1)[...,::-1]*255+.5).astype(np.uint8))
def kareli(koyu='B01E2A',ac='F8EEDC',d=32):
    def f(c):
        dik(c,0,0,W,H,ac); c.set_source_rgba(*hx(koyu),.62)
        for i in range(0,W,2*d): c.rectangle(i,0,d,H); c.fill()
        for j in range(0,H,2*d): c.rectangle(0,j,W,d); c.fill()
        # orgu catkisi: kareler icinde ince cizgi
        c.set_source_rgba(*hx('FFFFFF'),.10)
        for i in range(0,W,8): c.rectangle(i,0,2,H); c.fill()
        dik(c,0,H-44,W,4,'E2AE4A'); dik(c,0,H-38,W,2,'7A1420')
    return f
def yildizcini(cik='ui/cini_sira.png',N=512):
    """sekiz kollu Selcuklu yildizi + hac karolar: cini.png ile ayni kanallar (R ana motif, G ikinci, B derz, A kabarti)"""
    k=N//2; s1,c1=tuval(k,k); s2,c2=tuval(k,k); s3,c3=tuval(k,k)
    for c in (c1,c2,c3): c.scale(k,k); c.set_source_rgba(1,1,1,1)
    def yil(c,x,y,r,ic,n=8,a0=0,yap=True):
        for i in range(2*n): q=a0+i*math.pi/n; R=r if i%2==0 else r*ic; (c.move_to if i==0 else c.line_to)(x+R*math.sin(q),y-R*math.cos(q))
        c.close_path(); c.fill() if yap else None
    # derz: yildizin dis cizgisi (B), dolgu motifi R, orta gobek G
    c3.set_line_width(.022)
    for (x,y) in ((.5,.5),(0,0),(1,0),(0,1),(1,1)):
        yil(c3,x,y,.500,.765,8,0,False); c3.close_path(); c3.stroke()
        yil(c1,x,y,.40,.765); c1.save(); c1.set_operator(cairo.OPERATOR_CLEAR); yil(c1,x,y,.335,.765); c1.restore()
        for i in range(8): lale(c1,x+.055*math.sin(i*math.pi/4),y-.055*math.cos(i*math.pi/4),.125,i*math.pi/4)
        yil(c2,x,y,.085,.55); 
        for i in range(8): yaprak(c2,x+.17*math.sin((i+.5)*math.pi/4),y-.17*math.cos((i+.5)*math.pi/4),.072,(i+.5)*math.pi/4)
    R=al(s1); G=al(s2); B=al(s3); T=np.dstack([R,G,B*.9,np.full_like(R,.5)]); T=np.tile(T,(2,2,1))[:N,:N]; r=np.random.RandomState(3)
    for j in range(2):
        for i in range(2): T[j*k:(j+1)*k,i*k:(i+1)*k,3]=.5+(r.rand()-.5)*.4
    cv2.imwrite(cik,(T[...,[2,1,0,3]]*255).astype(np.uint8))
if __name__=='__main__':
    aksam(); serit(kareli(),'sira',(240,226,196)); import shutil; yildizcini()
    b=cv2.imread('ui/bg_sira.png'); g=cv2.imread(A+'bg_garden.png'); z=cv2.imread('dok/bez_sira.png',-1); t=cv2.imread('ui/cini_sira.png',-1).astype(np.float32)/255
    P=[np.array(hx(q))[::-1] for q in ('6E1522','D9A447','F1DDB0')]; ci=(P[0]*(1-t[...,2:3]*.7)+P[1]*t[...,2:3]*.7); ci=ci*(1-t[...,1:2]*.7)+P[2]*t[...,1:2]*.7; ci=ci*(1-.4*t[...,0:1]); ci=(ci*255).astype(np.uint8)
    p=np.hstack([g[:1000],b[:1000]]); zz=(z[...,:3]*(z[...,3:]/255.)+40*(1-z[...,3:]/255.)).astype(np.uint8); alt=np.full((520,p.shape[1],3),40,np.uint8); alt[:192,:1024]=zz; alt[:512,1100:1100+512]=ci; cv2.imwrite('cik/sd.jpg',cv2.resize(np.vstack([p,alt]),None,fx=.6,fy=.6,interpolation=cv2.INTER_AREA))
