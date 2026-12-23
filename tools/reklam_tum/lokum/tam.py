"""temiz_<dil>.avi (0-14,6 sn) + 21,6-25,1 sn arasi (yazisiz solen sahnesi) tek dosyada, zaman ayni; ayrica muzigi cikarilmis efekt izi (efekt_<dil>.npy, 48 kHz stereo)."""
import cv2,numpy as np,subprocess,sys
SR=48000; MZ='/home/claude/lokumustasi/LokumUstasi/Assets/LokumUstasi/Resources/Audio/muzik_oyun.ogg'
def oku(f): return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-f','f32le','-ac','2','-ar',str(SR),'-'],capture_output=True).stdout,np.float32).reshape(-1,2)
for l in ('tr','en'):
    V=f'/tmp/yt/lokum_{l}_dikey.mp4'; a=cv2.VideoCapture(f'temiz_{l}.avi'); b=cv2.VideoCapture(V); w=cv2.VideoWriter(f'sessiz_{l}.avi',cv2.VideoWriter_fourcc(*'MJPG'),30,(886,1920)); w.set(cv2.VIDEOWRITER_PROP_QUALITY,96)
    for i in range(754):
        ok,f=b.read(); 
        if i<438: ok2,t=a.read(); w.write(t)
        else: w.write(f[:,97:983])
    w.release(); v=oku(V); m=oku(MZ)[:len(v)]
    # kazanc: 1 sn'lik pencerelerin en az kalan veren degeri; yavas degisen seviye icin duzgunlestir
    g=[]; n=SR
    for s in range(0,len(v)-n,n//2): x,y=v[s:s+n],m[s:s+n]; g.append(float((x*y).sum()/((y*y).sum()+1e-9)))
    g=np.array(g); g0=float(np.median(g)); e=v-g0*m; print(l,'kazanc',round(g0,3),'aralik',np.round(np.percentile(g,[5,50,95]),3),'kalan/tum',round(float(np.sqrt((e**2).mean()/(v**2).mean())),3))
    # sessiz anda (efekt yokken) kalan gurultu
    q=[float(np.sqrt((e[s:s+2400]**2).mean())) for s in range(0,len(e)-2400,2400)]; print('  en sessiz %5:',round(np.percentile(q,5),4),' orta:',round(np.median(q),4),' muzik rms:',round(float(np.sqrt((m**2).mean()))*g0,4))
    np.save(f'efekt_{l}.npy',e.astype(np.float32))
