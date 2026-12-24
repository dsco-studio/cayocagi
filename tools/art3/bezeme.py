# cam bezemesi: bir demet lale (yatayda 3 kez doner), beyaz maske; altin/kazima rengi golgelendiricide
import cairocffi as cairo, numpy as np, cv2, math
from desen import lale,yaprak,al,tuval
W,H=512,512; s,c=tuval(W,H); c.scale(W,H); c.set_source_rgba(1,1,1,1)
def sap(P,w=.016): c.set_line_width(w); c.set_line_cap(cairo.LINE_CAP_ROUND); c.move_to(*P[0]); c.curve_to(*P[1],*P[2],*P[3]); c.stroke()
sap([(.5,.93),(.5,.75),(.5,.60),(.5,.46)]); sap([(.5,.88),(.44,.74),(.32,.72),(.27,.60)]); sap([(.5,.88),(.56,.74),(.68,.72),(.73,.60)]); sap([(.5,.80),(.42,.66),(.38,.52),(.33,.34)],.012); sap([(.5,.80),(.58,.66),(.62,.52),(.67,.34)],.012)
lale(c,.5,.47,.225,0); lale(c,.27,.61,.150,-.42); lale(c,.73,.61,.150,.42); lale(c,.33,.355,.110,-.20); lale(c,.67,.355,.110,.20)
for x,y,q,a in ((.49,.90,.22,-1.15),(.51,.90,.22,1.15),(.49,.80,.17,-.75),(.51,.80,.17,.75),(.36,.70,.10,-1.9),(.64,.70,.10,1.9)): yaprak(c,x,y,q,a)
for x,y,r in ((.12,.44,.018),(.88,.44,.018),(.17,.36,.013),(.83,.36,.013),(.10,.72,.018),(.90,.72,.018),(.0,.56,.030),(1.0,.56,.030),(.0,.47,.014),(1.0,.47,.014),(.0,.65,.014),(1.0,.65,.014)): c.arc(x,y,r,0,7); c.fill()
c.rectangle(0,.035,1,.014); c.fill(); c.rectangle(0,.968,1,.014); c.fill()
for i in range(12): x=(i+.5)/12; c.arc(x,.075,.012,0,7); c.fill()
m=al(s); c2=cv2.GaussianBlur(m,(0,0),1.2); o=np.dstack([np.full((H,W,3),255,np.uint8),(m*255).astype(np.uint8)]); cv2.imwrite('dok/bezeme.png',o); cv2.imwrite('cik/bezeme.jpg',(m*255).astype(np.uint8))
