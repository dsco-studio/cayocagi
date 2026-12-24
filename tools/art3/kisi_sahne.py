import math,json,numpy as np
from sahne import n,YOL
BZ=1.62; L1,L2=.74,.82
def don(r,v): q=math.radians(r); x,y,z=v; return np.array([x*math.cos(q)+z*math.sin(q),y,-x*math.sin(q)+z*math.cos(q)])
def yonel(d): d=d/np.linalg.norm(d); return dict(rx=math.degrees(math.acos(max(-1,min(1,d[1])))),r=math.degrees(math.atan2(d[0],d[2])))
def kol(L,P,r,s,yan,el,t,tw=0,dirsek=(.6,-1,.1)):
    S=np.array([yan*.80,1.02,.02]); H=np.array(el,float); d=H-S; D=min(np.linalg.norm(d),(L1+L2)*.995); d/=np.linalg.norm(d); a=(L1*L1-L2*L2+D*D)/(2*D); h=math.sqrt(max(L1*L1-a*a,0)); k=np.array([yan*dirsek[0],dirsek[1],dirsek[2]],float); k-=d*(k@d); k/=np.linalg.norm(k); E=S+d*a+k*h; H=S+d*D
    f=lambda v: [float(x) for x in P+don(r,v)*s]
    u=yonel(don(r,E-S)); o=yonel(don(r,H-E)); L.append(n('kol_ust',*f(S),s=s,ton=t['kolt'],**u)); L.append(n('kol_alt',*f(E),s=s,ton=t['kolt'],tw=tw,**o)); L.append(n('el',*f(E),s=s,ton=t['ten'],tw=tw,**o)); return H
def kisi(L,x,y,z,t,s=1,r=0,bk=0,bx=0,bz=0,goz='goz_a',agiz='agiz_g',eller=((-.46,.16,-.62),(.46,.16,-.62)),tw=(0,0),kas=0):
    P=np.array([x,y,z],float); g=lambda m,ton,**k: L.append(n(m,x,y,z,r=r,s=s,ton=ton,**k)); g(t['gv'],t['gvt'])
    if t.get('atki'): g('atki',t['atki'])
    B=P+don(r,(0,BZ,0))*s; b=lambda m,ton='FFFFFF',dy=0: L.append(n(m,*[float(v) for v in B+don(r,(0,dy,0))*s],r=r+bk,rx=bx,rz=bz,s=s,ton=ton))
    b(t['bas'],t['ten']); b(goz); b('kas',t.get('kast',t['sact']),kas); b(agiz)
    for k in ('sac','sapka','biyik','sakal','gozluk','ek'):
        if t.get(k): b(t[k],t.get(k+'t',t['sact']))
    for i,yan in enumerate((-1,1)): kol(L,P,r,s,yan,eller[i],t,tw[i])
TEN=['F2C6A0','E8B48C','D9A077','C48A60','F6D2B2','B97C54']
TIP=dict(
 dede=dict(ten='F0C09C',gv='gv_yelek',gvt='6B4A34',kolt='F6F0E4',bas='bas_e',sac='sac_kel',sact='F2EEE6',sapka='kasket',sapkat='7D7466',biyik='biyik'),
 teyze=dict(ten='F2C8A6',gv='gv_hirka',gvt='7E5BA6',kolt='7E5BA6',bas='bas_k',sact='6E5A4C',sapka='yazma',sapkat='A03A5E',gozluk='gozluk',gozlukt='B8893A'),
 balikci=dict(ten='DDA57C',gv='gv_kazak',gvt='27456B',kolt='27456B',bas='bas_e',sac='sac_kel',sact='4A3527',sapka='bere',sapkat='D8602C',sakal='sakal',biyik='biyik'),
 ogrenci=dict(ten='F6D0B0',gv='gv_kazak',gvt='C8403A',kolt='C8403A',bas='bas_k',sac='sac_uzun',sact='6A3B22',atki='F0B93C'),
 delikanli=dict(ten='E2AE86',gv='gv_hirka',gvt='3F7A5A',kolt='3F7A5A',bas='bas_e',sac='sac_kivir',sact='2B1C16',gozluk='gozluk',gozlukt='22222A'),
 usta=dict(ten='E6B48E',gv='gv_yelek',gvt='2F6E73',kolt='EFE6D4',bas='bas_e',sac='sac_kisa',sact='33241C',biyik='biyik'),
 gezgin=dict(ten='F7D6BC',gv='gv_yelek',gvt='C9A24E',kolt='8FB7D9',bas='bas_k',sac='sac_uzun_s',sact='E0B35A',sapka='hasir',sapkat='D8574A'),
 hanim=dict(ten='EFC09A',gv='gv_hirka',gvt='D9713F',kolt='D9713F',bas='bas_k',sac='sac_topuz',sact='241814',gozluk=None))
if __name__=='__main__':
    L=[]; ad=list(TIP)
    for i,a in enumerate(ad): x=(i%4)*2.5-3.75; y=(1.2 if i<4 else -2.75); kisi(L,x,y,0,TIP[a],goz='goz_k' if i in (3,6) else 'goz_a',agiz=['agiz_g','agiz_g','agiz_a','agiz_a','agiz_g','agiz_o','agiz_a','agiz_g'][i],bk=[0,12,-14,0,10,0,-8,14][i],bx=[0,0,0,-4,4,0,0,0][i])
    L.append(n('duzlem',0,-3.6,3,s=[14,9,1],g='nesne',ton='8FA7A0')); 
    o=dict(w=1500,h=1200,D=40,yc=2,H=8.8,gun=[-.46,.62,-.70],gunR=[1.52,1.27,.98],gok=[.42,.39,.40],yer=[.27,.19,.14],zaman=2.0,yol=YOL,nesneler=L,dokular=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',0,2]],gOrta=[0,0,0],gBoy=6,cik='cik/kisi.png'); json.dump(o,open('kisi.json','w'))
