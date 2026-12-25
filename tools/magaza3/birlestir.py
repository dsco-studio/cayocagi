# python3 birlestir.py <hali|cay> <boylar> [diller] : ham/<oyun> -> set/<oyun>; ozet: /tmp/_set_<oyun>_<boy>.jpg
import sys; sys.path.insert(0,'/home/claude/cayocagi/tools/magaza3')
import magaza3 as m, cv2, numpy as np
from concurrent.futures import ProcessPoolExecutor
oyun=sys.argv[1]; boylar=sys.argv[2].split(','); diller=sys.argv[3].split(',') if len(sys.argv)>3 else m.DIL; H='/home/claude/m3/ham/'+oyun; C='/home/claude/m3/set/'+oyun
isl=[(oyun,H,C,b,d,n) for b in boylar for d in diller for n in range(8)]
with ProcessPoolExecutor(2) as h: S=[x for x in h.map(m.kare,isl) if x]
print('eksik',len(S),S[:6])
import os
for b in boylar:
    R=[]
    for d in diller:
        r=[]
        for n in range(8):
            f=f'{C}/{b}_{d}_{n+1}.jpg'; i=cv2.imread(f) if os.path.exists(f) else None; w,hh=m.BOY[b]; y=int(sys.argv[4]) if len(sys.argv)>4 else 330; x=int(w*y/hh)
            r.append(cv2.resize(i,(x,y),interpolation=cv2.INTER_AREA) if i is not None else np.zeros((y,x,3),np.uint8))
        R.append(np.hstack(r))
    cv2.imwrite(f'/tmp/_set_{oyun}_{b}.jpg',np.vstack(R),[1,86])
