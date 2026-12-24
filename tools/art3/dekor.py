# Cay Ocagi 3.0 modelleri 3: tezgah susleri (koleksiyon), dolap esyalari, tepsi, seker kasesi
import sys; from kit import *
import dukkan
CIK=sys.argv[1] if len(sys.argv)>1 else 'model'
def lale3(c,s,renk,egim=(0,0),yap='3F7A3C',sap=1.0):
    x,y,z=c; L=[tup_(egri([(x*.25,y*.25,z-sap),(x*.7,y*.7,z-sap*.45),(x,y,z)],10),.022*s*2,m=7,renk=yap,mal=YAPRAK,par=.2)]
    for i in range(3): q=i*2*np.pi/3; L.append(kure_((x+np.cos(q)*.045*s*2,y+np.sin(q)*.045*s*2,z+.13*s*2),(.075*s*2,.075*s*2,.15*s*2),12,9,renk=renk,mal=YAPRAK,par=.35))
    for i in range(3): q=i*2*np.pi/3+1.05; L.append(kure_((x+np.cos(q)*.05*s*2,y+np.sin(q)*.05*s*2,z+.145*s*2),(.06*s*2,.06*s*2,.155*s*2),12,9,renk=renk,mal=YAPRAK,par=.35))
    return L
def sekerlik():
    p=[(.0,0),(.42,0),(.46,.03),(.42,.08),(.52,.16),(.74,.38),(.80,.60),(.74,.82),(.60,.94),(.58,.98),(.64,1.02),(.60,1.05),(.0,1.05)]; L=[donel_(p,n=40,sert=45,renk='FBF6EA',mal=CINI,par=.8)]
    L.append(donel_([(.60,1.05),(.62,1.08),(.50,1.20),(.28,1.30),(.14,1.34),(.10,1.40),(.17,1.48),(.17,1.56),(.09,1.62),(.0,1.63)],n=36,sert=50,renk='FBF6EA',mal=CINI,par=.8))
    for z,r in ((1.035,.635),(.10,.44),(1.20,.505)): L.append(simit_((0,0,z),r,.014,n=40,m=6,renk='D9A441',mal=METAL,par=.85))
    def yer(a,z): r=np.interp(z,[q[1] for q in p[:-1]],[q[0] for q in p[:-1]]); return np.array([np.sin(a)*r,-np.cos(a)*r,z])
    for a,z,s in ((0,.62,1.0),(-.62,.56,.8),(.62,.56,.8),(2.1,.6,.9),(-2.1,.6,.9),(3.14,.6,1.0)):
        for d,k in ((0,1),(-.055,.8),(.055,.8)): c=yer(a+d*s,z+.03); L.append(kure_(c,(.075*s,.05*s,.12*s*k+.02),10,8,renk='D6392F',mal=DUZ,par=.6))
        for d in (-.16,.16): c=yer(a+d*s,z-.17*s); L.append(kure_(c,(.05*s,.04*s,.13*s),9,7,don=rot('y',d*220),renk='3F8A48',mal=DUZ,par=.5))
        L.append(tup_([yer(a,z-.34*s),yer(a,z-.18*s),yer(a,z-.04)],.016,m=6,renk='3F8A48',mal=DUZ,par=.5))
    yaz('ds_sekerlik',birles(L),CIK,zemin=0,uzak=.5)
def caydanlik():
    k='D3D7DB'; k2='B9BFC5'
    def tek(z0,s): 
        p=[(.0,0),(.62,0),(.70,.04),(.76,.16),(.78,.40),(.70,.66),(.52,.80),(.50,.83),(.52,.86),(.0,.86)]; L=[donel_([(r*s,z*s+z0) for r,z in p],n=42,sert=42,renk=k,mal=METAL,par=.92)]
        L.append(tup_(egri([(.66*s,0,.30*s+z0),(.98*s,0,.42*s+z0),(1.12*s,0,.72*s+z0),(1.30*s,0,.84*s+z0)],16),np.linspace(.14*s,.060*s,16),m=11,renk=k,mal=METAL,par=.92))
        L.append(tup_(egri([(-.66*s,0,.66*s+z0),(-1.02*s,0,.78*s+z0),(-1.14*s,0,.46*s+z0),(-1.10*s,0,.18*s+z0)],16),np.linspace(.055*s,.085*s,16),m=9,renk='26211F',mal=DUZ,par=.55)); return L
    L=tek(0,1.18)+tek(1.02,.86)+[donel_([(.44,1.76),(.46,1.79),(.30,1.90),(.12,1.95),(.06,1.97),(.06,2.02),(.0,2.02)],n=34,sert=50,renk=k,mal=METAL,par=.92),kure_((0,0,2.08),(.11,.11,.10),14,10,renk='26211F',mal=DUZ,par=.6),simit_((0,0,1.02),.60,.03,n=36,m=6,renk=k2,mal=METAL,par=.9)]
    yaz('ds_caydanlik',birles(L),CIK,zemin=0,uzak=.6)
def bakir_semaver():
    import types; src=open('dukkan.py').read(); i=src.index('def semaver():'); j=src.index("    yaz('semaver'"); g=src[i:j].replace('def semaver():','def _s():').replace("k='E0A24A'; k2='C98232'","k='D9814F'; k2='B35F36'").replace("'F4CE7E'","'F2B48A'").replace("'EEBB62'","'E89A6C'")+'    return L\n'
    ns=dict(vars(dukkan)); exec(g,ns); L=ns['_s'](); L.append(donel_([(.40,2.90),(.42,2.94),(.30,3.02),(.28,3.10),(.36,3.30),(.38,3.36),(.30,3.38),(.0,3.38)],n=30,sert=45,renk='D9814F',mal=METAL,par=.9)); M=birles(L); yaz('ds_semaver',tasi(M,(0,0,0),None,.78),CIK,zemin=0,uzak=.6)
def simitler():
    L=[donel_([(.0,.02),(.98,.02),(1.02,.04),(1.10,.22),(1.13,.24),(1.10,.26),(1.04,.24),(.98,.08),(.0,.08)],n=44,sert=45,renk='C9713F',mal=METAL,par=.85)]; r=np.random.RandomState(3)
    for k in range(3):
        z=.29+k*.36; ox,oy=(r.rand(2)-.5)*.08; R0=.58; n=60; V=[]
        for t in range(2):   # burgulu iki serit
            q=np.linspace(0,2*np.pi,n); pts=np.stack([(R0+.085*np.cos(q*6+t*np.pi))*np.cos(q)+ox,(R0+.085*np.cos(q*6+t*np.pi))*np.sin(q)+oy,z+.075*np.sin(q*6+t*np.pi)],1); L.append(tup_(pts,.155,m=10,kap=False,renk='B9682B',mal=TOPRAK,par=.35))
        for _ in range(70):
            q=r.rand()*2*np.pi; b=r.rand()*np.pi*1.3-.2*np.pi; rr=.215; c=(( R0+rr*np.cos(b))*np.cos(q)+ox,(R0+rr*np.cos(b))*np.sin(q)+oy,z+rr*np.sin(b)*.98); L.append(kure_(c,(.030,.020,.016),6,4,don=rot('z',np.degrees(q)+r.rand()*180),renk='F3DDAE',mal=DUZ,par=.3))
    yaz('ds_simit',birles(L),CIK,zemin=0,uzak=.4)
def vazo():
    p=[(.0,0),(.30,0),(.33,.03),(.27,.10),(.40,.24),(.56,.50),(.58,.72),(.46,.98),(.30,1.14),(.25,1.26),(.30,1.36),(.34,1.39),(.30,1.41),(.22,1.36),(.0,1.30)]; L=[donel_(p,n=40,sert=48,renk='F4F6F2',mal=CINI,par=.85)]
    yr=lambda z: np.interp(z,[q[1] for q in p[:12]],[q[0] for q in p[:12]])
    for z,k,w in ((.06,'1F4E9C',.018),(1.30,'1F4E9C',.018),(1.10,'2C9AA0',.012),(.20,'2C9AA0',.012)): L.append(simit_((0,0,z),yr(z)+.004,w,n=40,m=6,renk=k,mal=CINI,par=.7))
    for i in range(6):
        a=i*np.pi/3; f=lambda d,z: np.array([np.sin(a+d)*yr(z),-np.cos(a+d)*yr(z),z])
        for d in (-.10,0,.10): L.append(kure_(f(d,.72+(.03 if d==0 else 0)),(.055,.045,.15),9,7,don=rot('y',d*160),renk='2456A8',mal=CINI,par=.7))
        for d in (-.26,.26): L.append(kure_(f(d,.48),(.04,.035,.13),8,6,don=rot('y',d*150),renk='2C9AA0',mal=CINI,par=.6))
        L.append(kure_(f(np.pi/6,.86),(.05,.04,.05),8,6,renk='C7392F',mal=CINI,par=.6))
    r=np.random.RandomState(8)
    for x,y,z,k in ((0,-.05,2.25,'D9281F'),(-.42,.02,2.02,'C81E1A'),(.40,-.02,2.06,'E23A28'),(-.20,.24,2.36,'B81A18'),(.24,.22,2.30,'D9281F'),(.62,.10,1.80,'C81E1A'),(-.66,.12,1.76,'E23A28')): L+=lale3((x,y,z),.72,k,sap=z-1.30)
    for a,h in ((-.9,.9),(.9,1.0),(2.4,.8),(-2.4,.85),(0.1,.7)): L.append(tasi(P(*kure_((0,0,0),(1,1,1),8,8)[:3],renk='4B8A3E',mal=YAPRAK,par=.25),(np.sin(a)*.42,-np.cos(a)*.30,1.62),rot('y',np.sin(a)*34)@rot('x',np.cos(a)*26),(.085,.025,.42*h)))
    yaz('ds_vazo',birles(L),CIK,zemin=0,uzak=.5)
def gazlamba():
    a='C9973E'; L=[donel_([(.0,0),(.46,0),(.50,.04),(.46,.10),(.30,.18),(.20,.28),(.22,.36),(.40,.46),(.56,.62),(.58,.78),(.48,.94),(.28,1.02),(.24,1.06),(.24,1.14),(.32,1.16),(.34,1.20),(.32,1.24),(.0,1.24)],n=40,sert=40,renk=a,mal=METAL,par=.9)]
    for z,r in ((.10,.47),(.70,.585),(1.20,.345)): L.append(simit_((0,0,z),r,.022,n=40,m=6,renk='EFC870',mal=METAL,par=.92))
    for i in range(10): q=i*2*np.pi/10; L.append(kure_((np.cos(q)*.555,np.sin(q)*.555,.70),(.05,.05,.10),8,6,renk='E2B456',mal=METAL,par=.9)); L.append(kure_((np.cos(q)*.33,np.sin(q)*.33,1.28),(.035,.035,.07),7,5,renk=a,mal=METAL,par=.85))
    L.append(tup_([(.30,0,1.14),(.52,0,1.14)],.03,m=8,renk=a,mal=METAL,par=.85)); L.append(kure_((.58,0,1.14),(.05,.11,.11),12,8,renk='EFC870',mal=METAL,par=.9))
    L.append(kure_((0,0,1.50),(.085,.085,.22),14,11,renk='FFD27A',mal=10,par=.2)); L.append(kure_((0,0,1.44),(.055,.055,.13),12,9,renk='FFF3CF',mal=10,par=.2)); yaz('ds_lamba',birles(L),CIK,zemin=0,uzak=.5)
    yaz('ds_lamba_cam',donel_([(.27,1.24),(.36,1.40),(.42,1.60),(.38,1.86),(.26,2.10),(.19,2.34),(.18,2.70),(.19,2.74)],n=34,sert=70,renk='FFFFFF',mal=CAM,par=.9),CIK,aoyok=True)
def radyo():
    L=[kutu_((0,0,.78),(2.30,.80,1.40),r=.20,seg=4,renk='7A3F22',mal=AHX,par=.65),kutu_((0,-.40,1.00),(1.96,.06,.72),r=.05,seg=2,renk='C7A56B',mal=METAL,par=.75),kutu_((0,-.425,1.00),(1.86,.05,.62),r=.03,seg=1,renk='E3CD9C',mal=YUN,par=.05),kutu_((0,-.40,.38),(1.96,.06,.40),r=.04,seg=2,renk='2E211A',mal=DUZ,par=.6)]
    for x in (-.74,.74): L.append(donel_([(.0,0),(.155,0),(.155,.07),(.11,.10),(.0,.10)],(x,-.42,.38),n=22,don=rot('x',90),renk='E2B862',mal=METAL,par=.9))
    for i in range(3): L.append(kutu_((0,-.435,.30+i*.08),(.92,.015,.018),r=.005,renk='E2B862',mal=METAL,par=.8))
    L.append(kutu_((.18,-.445,.38),(.022,.02,.24),r=.006,renk='E5502E',mal=10,par=.3))
    for x in (-.86,.86):
        for y in (-.22,.22): L.append(kure_((x,y,.07),(.10,.10,.08),10,7,renk='3A2418',mal=AHX,par=.4))
    yaz('ds_radyo',birles(L),CIK,zemin=0,uzak=.5)
def tepsi():
    L=[donel_([(.0,.0),(1.70,.0),(1.78,.03),(1.92,.20),(1.97,.22),(1.94,.26),(1.86,.24),(1.72,.07),(.0,.07)],n=64,sert=40,renk='D8DDE2',mal=METAL,par=.92),simit_((0,0,.235),1.945,.028,n=64,m=7,renk='E8C36A',mal=METAL,par=.9)]
    for i in range(24): q=i*2*np.pi/24; L.append(kure_((np.cos(q)*1.35,np.sin(q)*1.35,.075),(.10,.05,.012),8,5,don=rot('z',np.degrees(q)),renk='F0F3F6',mal=METAL,par=.9))
    yaz('tepsi',birles(L),CIK,zemin=0,uzak=.4)
def kavanoz():
    # cay tenekeleri, kavanozda kup seker, bakir cezve: bos dolap gozu icin
    def teneke(ad,z,k2,k3):
        L=[kutu_((0,0,.92),(1.25,1.05,1.84),r=.07,seg=2,renk=z,mal=DUZ,par=.55),kutu_((0,0,1.90),(1.29,1.09,.22),r=.06,seg=2,renk=k2,mal=METAL,par=.85),donel_([(.0,0),(.16,0),(.14,.06),(.06,.09),(.06,.13),(.10,.17),(.0,.20)],(0,0,2.0),n=20,renk=k2,mal=METAL,par=.85),kutu_((0,-.53,.95),(.92,.02,1.10),r=.008,renk=k3,mal=DUZ,par=.4)]
        L+=[kure_((0,-.545,1.12),(.10,.015,.17),12,9,renk='C8322A',mal=DUZ,par=.4),kure_((-.10,-.542,1.08),(.07,.012,.14),10,8,don=rot('y',-18),renk='C8322A',mal=DUZ,par=.4),kure_((.10,-.542,1.08),(.07,.012,.14),10,8,don=rot('y',18),renk='C8322A',mal=DUZ,par=.4)]
        for s in (-1,1): L.append(kure_((s*.16,-.542,.78),(.05,.012,.17),10,8,don=rot('y',s*42),renk='3F7A3C',mal=DUZ,par=.4))
        L.append(tup_([(0,-.545,.62),(0,-.545,1.0)],.014,m=6,renk='3F7A3C',mal=DUZ,par=.4)); yaz(ad,birles(L),CIK,zemin=0,uzak=.5)
    teneke('teneke1','2E6E68','D9A648','F6EBD2'); teneke('teneke2','B53A2E','D9A648','F6EBD2'); teneke('teneke3','2B4C7E','D9A648','F6EBD2')
    L=[donel_([(.0,0),(.62,0),(.66,.06),(.70,.40),(.62,.62),(.44,.74),(.40,.80),(.42,.86),(.0,.86)],n=40,sert=45,renk='D07A46',mal=METAL,par=.9),simit_((0,0,.86),.415,.03,n=36,m=7,renk='F0B283',mal=METAL,par=.9),tup_(egri([(.40,0,.80),(.62,0,.92),(1.70,0,1.22)],14),np.linspace(.06,.045,14),m=9,renk='5A2E18',mal=AHX,par=.5)]; yaz('cezve',birles(L),CIK,zemin=0,uzak=.5)
    r=np.random.RandomState(2); L=[]
    for i in range(46): q=r.rand()*6.28; rr=np.sqrt(r.rand())*.42; L.append(kutu_((np.cos(q)*rr,np.sin(q)*rr,.12+(i/46)*1.05),(.22,.22,.18),r=.03,don=rot('z',r.rand()*90)@rot('x',r.rand()*50-25),renk='FFFDF8',mal=TAS,par=.3))
    L.append(donel_([(.0,1.62),(.50,1.62),(.52,1.66),(.50,1.78),(.40,1.86),(.12,1.90),(.10,1.98),(.15,2.06),(.0,2.12)],n=34,sert=45,renk='D9A648',mal=METAL,par=.88)); yaz('kav_seker',birles(L),CIK,zemin=0,uzak=.4)
    yaz('kav_cam',donel_([(.0,.02),(.52,.02),(.60,.06),(.62,.14),(.62,1.30),(.56,1.46),(.48,1.54),(.48,1.62)],n=36,sert=60,renk='FFFFFF',mal=CAM,par=.9),CIK,aoyok=True)
if __name__=='__main__':
    sekerlik(); caydanlik(); bakir_semaver(); simitler(); vazo(); gazlamba(); radyo(); tepsi(); kavanoz()
    # sirgede goster
    import json; from sahne import n,YOL
    A=['ds_sekerlik','ds_caydanlik','ds_semaver','ds_simit','ds_vazo','ds_lamba','ds_radyo','tepsi','teneke1','teneke2','cezve','kav_seker']; L=[]
    for i,a in enumerate(A): L.append(n(a,(i%6)*2.7-6.75,(.4 if i<6 else -3.4),0,-12 if a!='tepsi' else 0))
    L.append(n('ds_lamba_cam',5*2.7-6.75,.4,0,say=1,on=1,yuz='iki',g='cam',u=dict(uCam=[1,0,0,0]))); L.append(n('kav_cam',5*2.7-6.75,-3.4,0,say=1,on=1,yuz='iki',g='cam',u=dict(uCam=[1,0,0,0])))
    L.append(n('raf',0,.4,.1,s=[1.6,1,1],ton='94623C')); L.append(n('raf',0,-3.4,.1,s=[1.6,1,1],ton='94623C')); L.append(n('duzlem',0,-4.5,3,s=[24,12,1],g='nesne',ton='4F7F7A'))
    json.dump(dict(w=1700,h=880,D=40,yc=6,H=8.4,gun=[-.46,.62,-.70],gunR=[1.52,1.27,.98],gok=[.42,.39,.40],yer=[.27,.19,.14],zaman=2.0,yol=YOL,nesneler=L,dokular=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ortam.png',0,2]],gOrta=[0,0,0],gBoy=10,cik='cik/dekor.png'),open('dekor.json','w'))
