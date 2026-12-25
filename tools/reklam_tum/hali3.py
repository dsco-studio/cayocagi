"""Pırıl Halı 3.0 (3B) reklam gorselleri: ham kareler ham3/ (3.0 videosundan) + m3/ham/hali (3.0 magaza kareleri).  python3 hali3.py [tr,en] [fikir,..]"""
import sys,os
sys.argv=[sys.argv[0]]+sys.argv[1:]
GG='/home/claude/gece/gorsel/'
src=open(GG+'reklam.py',encoding='utf-8').read().split("if __name__=='__main__':")[0]
exec(src)
H3=GG+'ham3/'; M='/home/claude/m3/ham/hali/'
def h3(ad): return Image.open(f'{H3}{ad}.png').convert('RGB')
def mg(l,ad): return Image.open(f'{M}ios69_{l}_{ad}.jpg').convert('RGB').resize((1080,2340),Image.LANCZOS)
C['hali3']=dict(C['hali'])
O['hali3']=dict(O['hali'])
O['hali3'].update(dikey=.485,
  kanca=lambda l:(mg(l,'kopuk'),.5,.532,1.0), zor=lambda l:(h3('camur'),.5,.485,1.0),
  ikili=lambda l:((h3('once_t'),.5,.485,1.0),(h3('sonra_t'),.5,.485,1.0)),
  coklu=lambda l:(mg(l,'avlu'),mg(l,'hortum'),mg(l,'sakiz')),
  yazi=dict(tr=dict(O['hali']['yazi']['tr'],kopuk='Köpürt, durula,\nrahatla!',coklu='Halıları yıka,\navlunu süsle'),en=dict(O['hali']['yazi']['en'],kopuk='Foam, rinse,\nrelax!',coklu='Wash the rugs,\ndecorate your yard')))
def kopuk(o,l,b):
    """kopuklu hali + durulama: 3.0'in en rahatlatici ani"""
    g=O[o]; e=(g['kanca'],g['yazi'][l]['kanca'],g['maskot2']); g['kanca']=lambda l_:(h3('kopuk'),.5,.485,1.0); g['yazi'][l]['kanca']=g['yazi'][l]['kopuk']; g['maskot2']=g['maskot']
    z=kanca(o,l,b); g['kanca'],g['yazi'][l]['kanca'],g['maskot2']=e; return z
FIKIR['kopuk']=kopuk
if __name__=='__main__':
    dl=sys.argv[1].split(',') if len(sys.argv)>1 else ['tr']; fk=sys.argv[2].split(',') if len(sys.argv)>2 else None
    hepsi('hali3',dl,fk,['191','1x1','4x5'])
