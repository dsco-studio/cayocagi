"""Çay Ocağı 3.0 (3B) reklam gorselleri: ham kareler m3/ham/cay (3.0 magaza kareleri, yazisiz).  python3 cay3.py [tr,en] [fikir,..]"""
import sys,os
GG='/home/claude/gece/gorsel/'
src=open(GG+'reklam.py',encoding='utf-8').read().split("if __name__=='__main__':")[0]
exec(src)
M='/home/claude/m3/ham/cay/'
def mg(l,ad): return Image.open(f'{M}ios69_{l}_{ad}.jpg').convert('RGB').resize((1080,2340),Image.LANCZOS)
def hm(l,ad): return Image.open(f'{M}ios69_{l}_{ad}.jpg').convert('RGB')
C['cay3']=dict(C['cay'])
O['cay3']=dict(O['cay'])
O['cay3'].update(dikey=.50,ik4x5=(560,862,1016),k191=(410,566),z191=(410,566),ky191=.572,zy191=.572,
  kanca=lambda l:(mg(l,'dok'),.5,.578,.93), zor=lambda l:(mg(l,'kapak'),.5,.578,.93),
  ikili=lambda l:((mg(l,'servis3'),.33,.615,.66),(hm(l,'servis2'),.165,.2625,.30)),
  coklu=lambda l:(mg(l,'yolculuk'),mg(l,'ev'),mg(l,'koleksiyon')),
  yazi=dict(tr=dict(O['cay']['yazi']['tr'],ikili='Çayı hazırla,\nmüşterini güldür!',etiket=('HAZIRLA','SUN'),musteri='Müşterilerin\nçayını bekliyor!',sira='Sıra kimde?\nÇayını yetiştir!',siraserit='SIRA BENDE!'),
            en=dict(O['cay']['yazi']['en'],ikili='Pour the tea,\nmake them smile!',etiket=('POUR','SERVE'),musteri='Your guests want\ntheir tea!',sira="Whose turn is it?\nServe in order!",siraserit='MY TURN!')))
def _degis(o,f,l,b,**k):
    """fikri baska ekran ve yaziyla ciz, sonra eski haline dondur"""
    g=O[o]; eski={a:g.get(a) for a in k if a!='yazi'}; ey=dict(g['yazi'][l]); yz=k.pop('yazi',{})
    g.update(k); g['yazi'][l].update(yz); z=f(o,l,b); [g.pop(a,None) if v is None else g.__setitem__(a,v) for a,v in eski.items()]; g['yazi'][l]=ey; return z
def musteri(o,l,b): T=O[o]['yazi'][l]; return _degis(o,kanca,l,b,kanca=lambda l_:(mg(l_,'servis1'),.5,.382,1.0),ky191=.375,maskot2=O[o]['maskot'],yazi=dict(kanca=T['musteri']))
def sira(o,l,b): T=O[o]['yazi'][l]; return _degis(o,zor,l,b,zor=lambda l_:(mg(l_,'sira'),.5,.47,1.0),oran=.60,z191=(340,566),zy191=.47,yazi=dict(zor=T['sira'],serit=T['siraserit']))
FIKIR['musteri']=musteri; FIKIR['sira']=sira; FIKIR.pop('karakter',None)
if __name__=='__main__':
    dl=sys.argv[1].split(',') if len(sys.argv)>1 else ['tr']; fk=sys.argv[2].split(',') if len(sys.argv)>2 else None
    hepsi('cay3',dl,fk,['191','1x1','4x5'])
    for l in dl:
        sat=[]
        for b in ('1x1','4x5','191'):
            ims=[Image.open(f'{CIK}cay3/cay3_{l}_{f}_{b}.jpg') for f in FIKIR if not fk or f in fk]; h={'1x1':420,'4x5':520,'191':220}[b]
            ims=[i.resize((round(i.width*h/i.height),h),Image.LANCZOS) for i in ims]; s=Image.new('RGB',(sum(i.width+8 for i in ims),h+8),(30,30,30)); x=0
            for i in ims: s.paste(i,(x,0)); x+=i.width+8
            sat.append(s)
        t=Image.new('RGB',(max(s.width for s in sat),sum(s.height for s in sat)),(30,30,30)); y=0
        for s in sat: t.paste(s,(0,y)); y+=s.height
        t.save(f'/tmp/cay3_{l}.jpg',quality=88); print(t.size)
