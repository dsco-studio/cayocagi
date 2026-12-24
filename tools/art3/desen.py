# Cini panel deseni (R: ana motif, G: ikinci motif, B: derz, A: kabarti) + bez/kilim seritleri
import numpy as np, cv2, math, cairocffi as cairo
def tuval(w,h): s=cairo.ImageSurface(cairo.FORMAT_A8 if False else cairo.FORMAT_ARGB32,w,h); return s,cairo.Context(s)
def al(s): return np.frombuffer(bytes(s.get_data()),np.uint8).reshape(s.get_height(),s.get_width(),4)[...,3].astype(np.float32)/255
def lale(c,x,y,s,a,yap=True):
    c.save(); c.translate(x,y); c.rotate(a); c.scale(s,s)
    c.move_to(0,0); c.curve_to(-.62,-.05,-.62,-.75,-.40,-1.25); c.curve_to(-.30,-.95,-.20,-.82,-.12,-.74); c.curve_to(-.10,-1.0,-.04,-1.25,0,-1.45); c.curve_to(.04,-1.25,.10,-1.0,.12,-.74); c.curve_to(.20,-.82,.30,-.95,.40,-1.25); c.curve_to(.62,-.75,.62,-.05,0,0); c.close_path(); c.fill(); c.restore()
def yaprak(c,x,y,s,a):
    c.save(); c.translate(x,y); c.rotate(a); c.scale(s,s); c.move_to(0,0); c.curve_to(-.34,-.45,-.22,-.95,0,-1.3); c.curve_to(.22,-.95,.34,-.45,0,0); c.close_path(); c.fill(); c.restore()
def cini(cik='dok/cini.png',N=512):
    k=N//2; R=np.zeros((k,k)); G=np.zeros((k,k))
    s1,c1=tuval(k,k); s2,c2=tuval(k,k)
    for c in (c1,c2): c.scale(k,k); c.set_source_rgba(1,1,1,1)
    # orta rozet: sekiz dilim
    for i in range(8): lale(c1,.5+.055*math.sin(i*math.pi/4),.5-.055*math.cos(i*math.pi/4),.115,i*math.pi/4)
    c2.arc(.5,.5,.052,0,7); c2.fill()
    for i in range(8): yaprak(c2,.5+.12*math.sin((i+.5)*math.pi/4),.5-.12*math.cos((i+.5)*math.pi/4),.105,(i+.5)*math.pi/4)
    # koselere bakan laleler ve ceyrek rozetler
    for a,(x,y) in ((-math.pi/4,(0,0)),(math.pi/4,(1,0)),(3*math.pi/4,(1,1)),(-3*math.pi/4,(0,1))):
        lale(c1,.5+.30*math.sin(a),.5-.30*math.cos(a),.095,a)
        for d in (-.62,.62): yaprak(c2,.5+.30*math.sin(a),.5-.30*math.cos(a),.13,a+d)
        for r,q in ((.155,c1),(.115,c2)): q.arc(x,y,r,0,7); q.fill()
        c1.save(); c1.set_operator(cairo.OPERATOR_CLEAR); c1.arc(x,y,.115,0,7); c1.fill(); c1.restore()
        c2.save(); c2.set_operator(cairo.OPERATOR_CLEAR); c2.arc(x,y,.07,0,7); c2.fill(); c2.restore(); c1.arc(x,y,.05,0,7); c1.fill()
    # ince kenar kivrimlari
    for (x,y,a) in ((.5,.02,math.pi),(.5,.98,0),(.02,.5,math.pi/2),(.98,.5,-math.pi/2)): yaprak(c2,x,y,.12,a); 
    R=al(s1); G=al(s2); g=np.arange(k)/k; d=np.minimum(np.minimum(g[None,:],1-g[None,:]),np.minimum(g[:,None],1-g[:,None])); derz=np.clip(1-(d-.006)/.006,0,1); kab=np.clip(d/.03,0,1); kab=np.clip(.5+.5*(R*.5+G*.35)*1.0,0,1)*np.where(d<.006,.0,1); 
    T=np.dstack([R,G,derz,.5+.0*kab]); T=np.tile(T,(2,2,1))[:N,:N]
    # kabarti: her karonun hafif egimi
    r=np.random.RandomState(3)
    for j in range(2):
        for i in range(2): T[j*k:(j+1)*k,i*k:(i+1)*k,3]=.5+(r.rand()-.5)*.5
    cv2.imwrite(cik,(T[...,[2,1,0,3]]*255).astype(np.uint8)); cv2.imwrite('cik/cini.png',np.clip((np.array([210,222,225])*(1-R[...,None])+np.array([140,95,30])*R[...,None])*(1-G[...,None])+np.array([120,140,40])*G[...,None],0,255).astype(np.uint8))
# --- seritler 1024x192, x tekrarli; ustte tezgah kenarindan sarkar, altta sacak (alfa) ---
W,H=1024,192
def serit(f,ad,sacak=(230,214,180),kuyruk=True):
    s,c=tuval(W,H); f(c); a=np.frombuffer(bytes(s.get_data()),np.uint8).reshape(H,W,4).copy(); im=a[...,:3].astype(np.float32); al=np.full((H,W),255,np.float32)
    # dokuma izi
    yy,xx=np.mgrid[0:H,0:W]; d=.93+.07*np.sin(xx*np.pi/2)*np.sin(yy*np.pi/2); r=np.random.RandomState(1); im*=d[...,None]*(.95+.1*cv2.resize(r.rand(H//4,W//4).astype(np.float32),(W,H))[...,None])
    if kuyruk:
        h0=H-34; im[h0:]=np.array(sacak[::-1])*(.75+.25*np.sin(xx[h0:]*2*np.pi/8)[...,None]); al[h0:]=np.where((xx[h0:]%8)<5.2,255,0)*(yy[h0:]-h0<30-6*np.abs(np.sin(xx[h0:]*.37)))
        im[h0-3:h0+2]=np.array(sacak[::-1])*.8; al[h0-3:h0+2]=255
    cv2.imwrite(f'dok/bez_{ad}.png',np.dstack([np.clip(im,0,255),al]).astype(np.uint8))
hx=lambda s:[int(s[i:i+2],16)/255 for i in (0,2,4)]
def dik(c,x,y,w,h,k): c.set_source_rgb(*hx(k)); c.rectangle(x,y,w,h); c.fill()
def poly(c,P,k): c.set_source_rgb(*hx(k)); c.move_to(*P[0]); [c.line_to(*p) for p in P[1:]]; c.close_path(); c.fill()
def basamak(c,cx,cy,r,n,k):   # basamakli eskenar dortgen (kilim)
    c.set_source_rgb(*hx(k))
    for i in range(n): a=r*(i+1)/n; b=r*(n-i)/n; c.rectangle(cx-a,cy-b,2*a,2*b); c.fill()
def kilim(z,a,b,d,e):
    def f(c):
        dik(c,0,0,W,H,z); dik(c,0,0,W,10,d); dik(c,0,10,W,5,e); dik(c,0,H-52,W,5,e); dik(c,0,H-47,W,13,d)
        for i in range(-1,9):
            x=64+i*128; basamak(c,x,80,54,6,a); basamak(c,x,80,38,5,e); basamak(c,x,80,26,4,b); basamak(c,x,80,11,2,e)
            for s in (-1,1): poly(c,[(x+64,80-s*8),(x+64-22,80-s*46),(x+64+22,80-s*46)],d); poly(c,[(x+64,80-s*18),(x+64-11,80-s*40),(x+64+11,80-s*40)],e)
        for i in range(64): poly(c,[(i*16,24),(i*16+8,15),(i*16+16,24)],b if i%2 else a); poly(c,[(i*16,H-61),(i*16+8,H-52),(i*16+16,H-61)],b if i%2 else a)
    return f
def ekose(a,b):
    def f(c):
        dik(c,0,0,W,H,a); c.set_source_rgba(*hx(b),.55)
        for i in range(0,W,64): c.rectangle(i,0,32,H); c.fill()
        for j in range(0,H,64): c.rectangle(0,j,W,32); c.fill()
    return f
def cizgili(renk):
    def f(c):
        x=0; i=0
        while x<W: k,w=renk[i%len(renk)]; dik(c,x,0,w,H,k); x+=w; i+=1
    return f
def cinibez(z,a,b,k):
    def f(c):
        dik(c,0,0,W,H,z); dik(c,0,0,W,9,a); dik(c,0,H-46,W,10,a); dik(c,0,13,W,3,k); dik(c,0,H-52,W,3,k)
        for i in range(16):
            x=32+i*64; c.set_source_rgb(*hx(a if i%2 else k)); lale(c,x,104,46,0); c.set_source_rgb(*hx(b)); yaprak(c,x-2,116,42,-.95); yaprak(c,x+2,116,42,.95); c.set_source_rgb(*hx(k if i%2 else a)); c.arc(x+32,60,9,0,7); c.fill(); c.set_source_rgb(*hx(z)); c.arc(x+32,60,4,0,7); c.fill()
    return f
def cicekli(z,a,b,y):
    def f(c):
        dik(c,0,0,W,H,z); dik(c,0,0,W,8,a); dik(c,0,H-44,W,8,a); r=np.random.RandomState(5)
        for i in range(32):
            x=16+i*32; q=52+(i%3)*30; s=13+r.rand()*5
            c.set_source_rgb(*hx(y)); yaprak(c,x,q,18,1.9+r.rand()); yaprak(c,x,q,18,-1.9-r.rand()); c.set_source_rgb(*hx(a if i%2 else b))
            for t in range(5): u=t*2*math.pi/5+r.rand()*.2; c.arc(x+math.cos(u)*s*.55,q+math.sin(u)*s*.55,s*.42,0,7); c.fill()
            c.set_source_rgb(*hx('F6D36B')); c.arc(x,q,s*.26,0,7); c.fill()
    return f
def orgu(z,a,b):      # kis: orgu desenli (kar tanesi, cam)
    def f(c):
        dik(c,0,0,W,H,z); p=8
        ps=['...a...a...','....a.a....','..a..a..a..','...a.a.a...','a...aaa...a','.aaaaaaaaa.','a...aaa...a','...a.a.a...','..a..a..a..','....a.a....','...a...a...']
        for i in range(0,W//p,16):
            for j,s in enumerate(ps):
                for k_,ch in enumerate(s):
                    if ch=='a': dik(c,(i+2+k_)*p,(j+3)*p+4,p,p,a)
        for i in range(0,W//p): dik(c,i*p,8 if i%2 else 0,p,p,b); dik(c,i*p,H-56+(8 if i%2 else 0),p,p,b)
    return f
if __name__=='__main__':
    cini()
    serit(kilim('A5281F','23406B','E0A63C','1E2A44','F0E2C0'),'garden'); serit(kilim('6B1F1A','2C2A3C','C98A34','2A1712','E8D3A4'),'walnut',(214,190,140)); serit(cinibez('F4F1E6','1F4E9C','1FA39A','C7352B'),'mosaic',(236,232,214)); serit(kilim('8E1E1A','E08A2C','1E3A4C','3B1410','F3DDB0'),'kilim')
    serit(cicekli('FBF4EC','E8849C','F2B7C4','6FA05A'),'spring',(248,238,226)); serit(orgu('B9322E','FFF6EC','F0E4D2'),'winter',(244,232,214)); serit(cizgili([('1B1716',40),('B3201C',56),('F0E4CC',8),('B3201C',8),('1B1716',30),('E9D7B4',6),('1B1716',30),('B3201C',22),('F0E4CC',5),('B3201C',22),('2B2523',29)]),'yayla',(178,34,28)); serit(ekose('F7F6F1','2B57A8'),'bogaz',(240,240,236))
    L=[cv2.imread(f'dok/bez_{a}.png',-1) for a in ('garden','walnut','mosaic','kilim','spring','winter','yayla','bogaz')]; L=[(x[...,:3]*(x[...,3:]/255.)+60*(1-x[...,3:]/255.)).astype(np.uint8) for x in L]; o=np.vstack([np.hstack([L[i],L[i+1]]) for i in range(0,8,2)]); cv2.imwrite('cik/bez.jpg',cv2.resize(o,(1400,int(o.shape[0]*1400/o.shape[1]))))
