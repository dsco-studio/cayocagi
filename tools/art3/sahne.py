import json,math,sys
YOL='/K/home/claude/c3/model'
RENK={1:'F5C542',2:'C8341C',3:'4A2412',4:'F58FB0',5:'B5D63A',6:'4FA86A',7:'C21E6E',8:'F4E7CF',9:'2F7BE6',10:'8A3FC4',11:'F5831F',12:'BFE6F5',13:'F8F3E8'}
hx=lambda h:[int(h[i:i+2],16)/255 for i in (0,2,4)]
LB,LT,RY=-1.76,1.612,2.02; UH=(LT-LB)/4
# gorunum: ahsap tonu, panel (3 renk, olcek, ahsap mi), arka plan, isik
DEKOR={
 'garden':dict(ah='94623C',p=('4F7F7A','D8C08A','C9713A'),bg='bg_garden',tip=0),
 'walnut':dict(ah='6B4530',p=('6A4A33','9A6A42','B98A4A'),bg='bg_walnut',tip=1),
 'mosaic':dict(ah='9C744E',p=('9DB7B8','2C6FA8','C7492F'),bg='bg_mosaic',tip=0),
 'kilim':dict(ah='7E5136',p=('7C2F22','A8552C','D8A24A'),bg='bg_kilim',tip=1),
 'spring':dict(ah='CBA377',p=('A9BE98','F1D3D3','E9A3AE'),bg='bg_spring',tip=0),
 'winter':dict(ah='8C6647',p=('8A5A3A','A8744A','D9B98A'),bg='bg_winter',tip=1),
 'yayla':dict(ah='6E4A33',p=('7E9A78','4F7358','C9B27A'),bg='bg_yayla',tip=1),
 'bogaz':dict(ah='B78D5A',p=('6F93B8','EDE3CC','E2A24A'),bg='bg_bogaz',tip=0)}
def n(m,x,y,z,r=0,s=1,**k): d=dict(m=m,p=[x,y,z],r=r,s=s); d.update(k); return d
def ic_r(y):
    import dukkan; return dukkan.ic_r(y)
def bardak(L,x,y,s,kat,z=0,tip='klasik',tabak='tabak',sec=False,rz=0,met=0,dal=0.0,kapak=None):
    """x,y: bardak merkezi (COGlass.Home)"""
    by=y-2.11*s; L.append(n('tabak',x,by,z,g='tabak',s=s,u=dict(uTab=[met,.10 if kat else 0,0,0]),ton=RENK[kat[-1]] if kat else 'FFFFFF',doku=dict(tTabak=[f'dok/{tabak}.png',1,0])))
    p=dict(rz=rz); cy=y+(.38*s if sec else 0); cz=z-(2.2 if sec else 0)
    cam=dict(uCam=[0,1 if tip=='buz' else 0,1 if tip in('gold','etched') else 0,1 if tip=='etched' else 0]); bz=dict(tBezeme=["dok/bezeme.png",1,2])
    L.append(n('bardak_dis',x,cy,cz,g='cam',say=1,on=1,yuz='arka',s=s,u=cam,doku=bz,**p))
    if kat:
        K=[[*hx(RENK[k&63]),(1 if k&64 else 2 if k==13 else 0)] for k in kat]; S=[LB+i*UH for i in range(len(kat)+1)]; S[0]-=.1
        u=dict(uYuk=[0,1,0,1/s],uMrk=[x,cy,cz,0],uDal=[dal,ic_r(S[-1]),1,0],uCayT=[0,len(kat),S[-1],0],uSin0=(S+[9]*8)[:4],uSin1=(S+[9]*8)[4:8]); K6=[*K,*[[0,0,0,0]]*(6-len(K))]
        L.append(n('bardak_ic',x,cy,cz,g='cayust',say=1,on=1,yuz='arka',s=s,u=dict(u,uKat0=K[-1]),**p)); L.append(n('bardak_ic',x,cy,cz,g='cay',say=1,on=1,s=s,u=dict(u,**{f'uKat{i}':a for i,a in enumerate(K6)}),**p))
    L.append(n('bardak_taban',x,cy,cz,g='cam',say=1,on=1,s=s,u=dict(cam,uCam=[1,0,0,0]),**p))
    L.append(n('bardak_dis',x,cy,cz,g='cam',say=1,on=1,s=s,u=dict(cam,uCam=[1,*cam['uCam'][1:]]),doku=bz,**p)); L.append(n('bardak_agiz',x,cy,cz,s=s,golgesiz=1,**p))
    if kapak: L.append(n('kapak',x,cy+(RY+.0)*s,cz,s=s)); L.append(n('boncuk',x,cy+(RY+.98)*s,cz,s=s,ton=RENK[kapak]))
def satir(ns): return {1:[.655],2:[.545,.835],3:[.478,.664,.85],4:[.433,.572,.711,.85]}[ns]
def bolum(dur,skin='garden',w=1080,h=2340,cik='cik/s.png',tip='klasik',tabak='tabak',sec=-1,kapak={},**k):
    H=10.8*h/w; T=H/2; D=60; yc=T-.7; d=DEKOR[skin]; L=[]; N=len(dur)
    def olc(ns):
        pr=math.ceil(N/ns); bo=min(2.9,10.1/max(1,pr)); s=min(1.3 if ns==1 else 1.12,bo*.78/2.2); b=satir(ns); gap=.30 if ns==1 else b[1]-b[0]; s=min(s,gap*H/5.0); return s
    ns=1; s=olc(1)
    for r in (2,3,4):
        if N>3 and olc(r)>s*1.04: s=olc(r); ns=r
    pr=math.ceil(N/ns); bo=min(2.9,10.1/max(1,pr)); B=[T-f*H for f in satir(ns)]
    ct=T-.250*H   # tezgah ustu
    dk=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',1,2]]
    # arka plan
    zA=16; oA=(D+zA)/D; gA=10.8*oA*1.12; hA=gA*1920/1080; yA=yc+(T-yc)*oA
    L.append(n('duzlem',0,yA-hA+.6,zA,s=[gA,hA,1],g='arka',golgesiz=1,u=dict(uUv=[1,1,0,0]),doku=dict(tArka=[f"/K/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/Resources/Art/{d['bg']}.png",1,0])))
    # tezgah + bez
    L.append(n('tezgah',0,ct,0,ton=d['ah'])); L.append(n('duzlem',0,ct-1.12,-2.16,s=[18,.86,1],g='bez',golgesiz=1,u=dict(uBez=[3.4,18,0,0]),doku=dict(tBez=[f'dok/bez_{skin}.png',1,1])))
    # raflar, paneller, dikmeler
    ust=ct-.5
    for i,b in enumerate(B):
        L.append(n('raf',0,b,0,ton=d['ah'])); hp=ust-b; L.append(n('duzlem',0,b,1.70,s=[12.6,hp,1],g='panel',golgesiz=0,u=dict(uPan=[.42,hp,d['tip'],0],uP1=[*hx(d['p'][0]),.42],uP2=[*hx(d['p'][1]),1],uP3=[*hx(d['p'][2]),1]),doku=dict(tDesen=['dok/cini.png',1,1]))); ust=b-.22
    for x in (-5.75,5.75): L.append(n('dikme',x,B[-1]-.2,0,s=[1,(ct-.4-B[-1])/10.2,1],ton=d['ah']))
    L.append(n('dolap',0,B[-1]-.22,0,ton=d['ah']))
    # semaver
    ms=min(1,(.165*H)/3.9)*.92; L+= [n('semaver',4.05,ct,.9,-14,ms),n('demlik',4.05,ct+2.90*ms,.9,-14,ms*.92),n('demlik_kapak',4.05,ct+(2.90+.755*.92)*ms,.9,-14,ms*.92)]
    if k.pop('kisi',True):
        from kisi_sahne import kisi,TIP; km=k.pop('km',('dede','ogrenci','balikci')); so=min(1,(.165*H)/3.9)*1.02
        for i,a in enumerate(km): kisi(L,(-3.55,-1.05,1.45)[i]*1.02,ct-.55,4.6,TIP[a],s=so,r=(10,0,-8)[i],goz='goz_k' if i==1 else 'goz_a',agiz=('agiz_g','agiz_a','agiz_g')[i],bk=(8,-4,14)[i])
    ix=0
    for r in range(ns):
        kal=N-ix; c=max(1,min(kal,min(pr,math.ceil(kal/(ns-r)))))
        for j in range(c): x=(j-(c-1)*.5)*bo; bardak(L,x,B[r]+2.11*s,s,dur[ix],tip=tip,tabak=tabak,met=1 if 'silver' in tabak else 0,sec=ix==sec,kapak=kapak.get(ix)); ix+=1
    o=dict(w=w,h=h,D=D,yc=yc,H=H,gun=[-.46,.62,-.70],gunR=[1.52,1.27,.98],gok=[.42,.39,.40],yer=[.27,.19,.14],zaman=2.0,yol=YOL,nesneler=L,dokular=dk,gOrta=[0,0,0],gBoy=H/2+2.5,cik=cik); o.update(k); return o
if __name__=='__main__':
    A=[[1,2,3,2],[3,1,2,2],[2,3,1,3],[],[1,1]]; B=[[4,9,6,4],[1,7,1,5],[6,2,4,8],[11,9,6],[8,1,8,11],[4,2,4],[7,5,6,2],[1|64,10,10],[12,12,12],[]]
    C=[[1,2,9,4],[5,6,7,8],[2,2,2,2],[10,11],[3,13,1,2],[4|64,4|64,9],[8,8,8],[7,7],[6,11,10,1],[12,3,5],[],[1,1,1,1],[9,4],[]]
    json.dump([bolum(A,cik='cik/c1.png'),bolum(B,cik='cik/c2.png',sec=3,kapak={5:7},km=('teyze','delikanli','usta')),bolum(C,cik='cik/c3.png',km=('hanim','gezgin','dede'))],open('a.json','w'))

    json.dump([bolum(A,cik=f'cik/k{i}.png',skin=k,tip=t,tabak=b,w=720,h=1560) for i,(k,t,b) in enumerate([('garden','gold','tabak'),('walnut','etched','tabak_navy'),('mosaic','buz','tabak_iznik'),('kilim','klasik','tabak_silver'),('spring','gold','tabak'),('winter','klasik','tabak_navy'),('yayla','etched','tabak'),('bogaz','klasik','tabak_iznik')])],open('k.json','w'))
