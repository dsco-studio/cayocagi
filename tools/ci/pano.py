import cv2,sys,glob,numpy as np,os
# pano.py <cikis.jpg> <sutun> <dosyalar...>
o,c=sys.argv[1],int(sys.argv[2]); fs=sys.argv[3:]; ims=[cv2.imread(f) for f in fs]; h=min(i.shape[0] for i in ims); ims=[cv2.resize(i,(int(i.shape[1]*h/i.shape[0]),h),interpolation=cv2.INTER_AREA) for i in ims]; w=max(i.shape[1] for i in ims); r=(len(ims)+c-1)//c; out=np.zeros((r*(h+22),c*(w+4),3),np.uint8)
for i,m in enumerate(ims):
    y,x=(i//c)*(h+22),(i%c)*(w+4); out[y+22:y+22+h,x:x+m.shape[1]]=m; cv2.putText(out,os.path.basename(fs[i])[:-4],(x+4,y+16),0,.5,(255,255,255),1,cv2.LINE_AA)
cv2.imwrite(o,out,[1,88]); print(out.shape)
