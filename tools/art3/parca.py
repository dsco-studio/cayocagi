# Cay Ocagi parcacik atlasi 4x4 (her goz 128): 0 nokta 1 halka 2 kabarcik 3 damla 4 buhar teli 5 pirilti 6 buhar 7 cay yapragi 8 kup seker 9 toz 10 konfeti 11 nota 12 kalp 13 cizgi 14 yildiz 15 genis isik
import numpy as np, cv2, cairocffi as cairo, math
n=128; yy,xx=(np.mgrid[0:n,0:n]+.5)/n*2-1; r_=np.hypot(xx,yy); G=[]
def s(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def fbm(N,f,o,g,t):
    r=np.random.RandomState(t); a=np.zeros((N,N)); k=1; top=0
    for i in range(o): q=r.rand(f+3,f+3).astype(np.float32); a+=k*cv2.resize(q,(N,N),interpolation=cv2.INTER_CUBIC); top+=k; k*=g; f*=2
    a/=top; return (a-a.min())/(a.max()-a.min())
def goz(rgb,a): G.append(np.dstack([np.broadcast_to(np.asarray(c,float),(n,n)) for c in rgb]+[np.clip(a,0,1)]))
def kai(f,ss=4):
    S=cairo.ImageSurface(cairo.FORMAT_ARGB32,n*ss,n*ss); c=cairo.Context(S); c.scale(n*ss/2,n*ss/2); c.translate(1,1); f(c); a=np.frombuffer(bytes(S.get_data()),np.uint8).reshape(n*ss,n*ss,4).astype(np.float32)/255; a=cv2.resize(a,(n,n),interpolation=cv2.INTER_AREA); al=a[...,3]; rgb=a[...,[2,1,0]]/np.maximum(al,1e-4)[...,None]; goz((rgb[...,0],rgb[...,1],rgb[...,2]),al)
goz((1,1,1),np.exp(-(r_/.42)**2)*s(1,.75,r_))
goz((1,1,1),np.exp(-((r_-.76)/.075)**2))
f=np.clip(r_/.84,0,1); par=np.exp(-(((xx+.34)/.20)**2+((yy+.40)/.13)**2)*1.4)+.5*np.exp(-(((xx-.36)/.10)**2+((yy-.42)/.07)**2)*1.5); goz((1,.97,.92),np.where(r_<.84,.08+.58*f**4,0)*s(.86,.82,r_)+par*.95)
d=np.where(yy<.18,np.hypot(xx/np.maximum(.46*np.clip((yy+.88)/1.06,0,1)**.8,.001),0),np.hypot(xx/.46,(yy-.18)/.52)); a=s(1.05,.88,d)*(yy>-.88); par=np.exp(-(((xx+.15)/.10)**2+((yy-.10)/.20)**2)*1.6); goz([np.clip(.80+.4*par,0,1)]*3,a*(.80+.2*s(.4,1,d))+par*.5)
# ince buhar teli: dikey, dalgali
o=.22*np.sin(yy*3.1+.6)+.08*np.sin(yy*7.3); w=.16+.16*(1-(yy+1)/2); f1=cv2.resize(fbm(256,3,4,.5,5),(n,n)); goz((1,1,1),np.exp(-((xx-o)/w)**2)*s(-1,-.35,yy)*s(1,.55,yy)*(.45+.75*f1))
a=np.clip(np.exp(-np.abs(xx)*17)*np.exp(-(yy/.40)**2)+np.exp(-np.abs(yy)*17)*np.exp(-(xx/.40)**2)+np.exp(-(r_/.13)**2),0,1)*s(1,.7,r_); goz((1,1,1),a)
f0=cv2.resize(fbm(256,4,5,.55,9),(n,n)); goz((1,1,1),np.clip(np.exp(-(r_/.55)**2)*(.35+1.1*f0)-.10,0,1)*s(1,.7,r_)*.9)
def yap(c):
    c.rotate(.5); g=cairo.LinearGradient(-.4,0,.4,0); g.add_color_stop_rgb(0,.33,.62,.27); g.add_color_stop_rgb(.5,.55,.80,.35); g.add_color_stop_rgb(.52,.38,.68,.30); g.add_color_stop_rgb(1,.28,.55,.24); c.set_source(g); c.move_to(0,.86); c.curve_to(-.62,.42,-.48,-.40,0,-.90); c.curve_to(.48,-.40,.62,.42,0,.86); c.close_path(); c.fill(); c.set_source_rgba(.88,.96,.66,.75); c.set_line_width(.045); c.move_to(0,.92); c.line_to(0,-.72); c.stroke(); c.set_line_width(.025)
    for i in range(5): y=.55-i*.26; c.move_to(0,y); c.line_to(.30-.03*i,y-.24); c.move_to(0,y); c.line_to(-.30+.03*i,y-.24); c.stroke()
kai(yap)
def kup(c):
    c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_width(.12)
    for P,k in (([(0,-.62),(.62,-.32),(0,-.02),(-.62,-.32)],(1,1,.99)),([(-.62,-.32),(0,-.02),(0,.70),(-.62,.38)],(.95,.92,.86)),([(.62,-.32),(0,-.02),(0,.70),(.62,.38)],(.86,.81,.73))): c.set_source_rgb(*k); c.move_to(*P[0]); [c.line_to(*p) for p in P[1:]]; c.close_path(); c.fill_preserve(); c.stroke()
kai(kup)
f1=cv2.resize(fbm(256,8,5,.6,12),(n,n)); goz((1,1,1),s(.42,.62,f1+.35*(1-r_)-.20)*s(.95,.55,r_))
goz((1,1,1),((np.abs(xx)<.40)&(np.abs(yy)<.62)).astype(float)); G[-1][...,:3]*=(.86+.14*np.clip(-yy,0,1))[...,None]
def nota(c):
    c.set_source_rgb(1,1,1); c.save(); c.translate(-.30,.52); c.rotate(-.35); c.scale(.30,.21); c.arc(0,0,1,0,7); c.fill(); c.restore(); c.rectangle(-.06,-.72,.09,1.22); c.fill(); c.move_to(-.06,-.74); c.curve_to(.10,-.42,.52,-.36,.46,.12); c.curve_to(.40,-.18,.18,-.26,-.02,-.30); c.close_path(); c.fill()
kai(nota)
def kalp(c): c.set_source_rgb(1,1,1); c.move_to(0,.74); c.curve_to(-.95,.12,-.86,-.66,-.42,-.66); c.curve_to(-.16,-.66,-.04,-.48,0,-.34); c.curve_to(.04,-.48,.16,-.66,.42,-.66); c.curve_to(.86,-.66,.95,.12,0,.74); c.close_path(); c.fill()
kai(kalp)
goz((1,1,1),np.exp(-(xx/.10)**2)*s(1,.6,np.abs(yy)))
def yildiz(c):
    c.set_source_rgb(1,1,1); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_width(.16)
    for k in range(10): a=k*math.pi/5; r=.74 if k%2==0 else .36; (c.move_to if k==0 else c.line_to)(r*math.sin(a),-r*math.cos(a))
    c.close_path(); c.fill_preserve(); c.stroke()
kai(yildiz)
goz((1,1,1),np.clip(1-r_,0,1)**2)
A=np.vstack([np.hstack(G[i:i+4]) for i in range(0,16,4)]); assert A.shape==(512,512,4); cv2.imwrite('dok/parca.png',cv2.cvtColor((np.clip(A,0,1)*255+.5).astype(np.uint8),cv2.COLOR_RGBA2BGRA)); bg=np.full((512,512,3),(.35,.25,.18)); cv2.imwrite('cik/parca.png',cv2.cvtColor(((A[...,:3]*A[...,3:]+bg*(1-A[...,3:]))*255).clip(0,255).astype(np.uint8),cv2.COLOR_RGB2BGR))
