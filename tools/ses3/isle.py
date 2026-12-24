# Cay Ocagi 3.0 sesleri: ham ElevenLabs kayitlarini kirpar, esitler, dongu yapar -> Resources/Audio/*.ogg
import numpy as np, subprocess, sys
SR=44100; C='/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Audio/'; H='/home/claude/c3/ses/ad/'
def oku(f,ch=1):
    r=subprocess.run(['ffmpeg','-v','error','-i',H+f+'.mp3','-ac',str(ch),'-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout
    x=np.frombuffer(r,np.float32).copy(); return x if ch==1 else x.reshape(-1,ch)
def yaz(x,ad,q=5):
    ch=1 if x.ndim==1 else x.shape[1]
    subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac',str(ch),'-i','-','-c:a','libvorbis','-q:a',str(q),C+ad+'.ogg'],input=x.astype(np.float32).tobytes(),check=True)
    print(ad,round(len(x)/SR,2),'sn','rms %.3f'%np.sqrt((x**2).mean()),'tepe %.2f'%np.abs(x).max())
def suz(x,lo=0,hi=0):
    ax=0; S=np.fft.rfft(x,axis=0); fr=np.fft.rfftfreq(len(x),1/SR); g=np.ones_like(fr)
    if lo: g*=(fr/lo)**3/np.sqrt(1+(fr/lo)**6)
    if hi: g/=np.sqrt(1+(fr/hi)**6)
    return np.fft.irfft(S*(g if x.ndim==1 else g[:,None]),len(x),axis=0)
def kirp(x,esik=.03,on=.004,son=.05):
    m=np.abs(x).max(); w=np.where(np.abs(x)>m*esik)[0]; a=max(0,w[0]-int(on*SR)); b=min(len(x),w[-1]+int(son*SR)); y=x[a:b].copy()
    n=min(len(y),int(.003*SR)); y[:n]*=np.linspace(0,1,n); n=min(len(y),int(son*SR)); y[-n:]*=np.linspace(1,0,n)**1.5; return y
def yuksek(x,rms=.16,tepe=.92,pen=.12):
    h=int(pen*SR); k=np.convolve(x**2,np.ones(h)/h,'same') if len(x)>h else np.array([(x**2).mean()]); x=x*(rms/np.sqrt(k.max()+1e-12)); return np.tanh(x/tepe)*tepe
def zarf(x,pen):
    h=int(pen*SR)|1; w=np.hanning(h); w/=w.sum(); n=len(x); e=np.fft.irfft(np.fft.rfft(x*x,n)*np.fft.rfft(np.roll(np.pad(w,(0,n-h)),-(h//2)),n),n); return np.sqrt(np.maximum(e,1e-12))
def duz(x,pen=.09,taban=.25):      # zarfi duzlestirir: ritmi oyundaki parmak hizi versin
    e=zarf(x,pen); return x/np.maximum(e,e.max()*taban)
def dongu(x,gec=.5):               # bas ile son esit guclu capraz gecis -> kusursuz dongu
    n=int(gec*SR); w=np.linspace(0,1,n); w=w if x.ndim==1 else w[:,None]; y=x[:len(x)-n].copy(); y[:n]=x[:n]*np.sqrt(w)+x[-n:]*np.sqrt(1-w); return y
def esit(x,rms): x=x*(rms/np.sqrt((x**2).mean())); return np.tanh(x/.85)*.85
# --- dongu: dokulen cay ---
a=duz(suz(oku('dok1')[300:-300],140,9500),.10,.35); b=duz(suz(oku('dok2')[300:-300],140,9500),.10,.35); n=min(len(a),len(b)); yaz(dongu(esit(a[:n]*.7+np.roll(b[:n],7000)*.45,.15),.5),'loop_dok',4)
av=suz(oku('ocak',2)[400:-400],110,8500); yaz(dongu(esit(av,.075),2.0),'amb_ocak',3)
# --- tek vuruslar ---
yaz(yuksek(kirp(suz(oku('kasik1'),300,12000),.04,son=.12),.13),'sfx_kasik')
yaz(yuksek(kirp(suz(oku('tabak3'),250),.03,son=.12),.13),'sfx_tabak')
yaz(yuksek(kirp(suz(oku('kalk1'),300),.03,son=.08),.12),'sfx_kalk')
y=suz(oku('yudum2'),180,9000); yaz(yuksek(kirp(y[int(.38*SR):],.05,son=.06),.13),'sfx_hop')
yaz(yuksek(kirp(suz(oku('ohe2'),90,9500),.03,son=.15),.13),'sfx_ohhe'); yaz(yuksek(kirp(suz(oku('ohk2'),150,9500),.03,son=.15),.12),'sfx_ohhk')
yaz(yuksek(kirp(suz(oku('mutlu2'),90),.02,son=.2),.14),'sfx_mutlu'); yaz(yuksek(kirp(suz(oku('zil2'),400),.02,son=.2),.09),'sfx_zil')
