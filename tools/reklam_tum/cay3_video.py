"""Çay Ocağı 3.0 (3B) reklam videosu: kurgu.py + 3.0 ham kaydi.  python3 cay3_video.py <tr|en> <9x16|1x1|4x5> <cikis.mp4>"""
import sys, importlib.util
sp=importlib.util.spec_from_file_location('kurgu','/home/claude/gece/video/kurgu.py'); K=importlib.util.module_from_spec(sp); sp.loader.exec_module(K)
V='/home/claude/m3/k/'
c=dict(K.C['cay'])
# tam: oyun alani (musteriler + raflar), alt dugme seridi disarida. kartyer: (en, boy, x, y)
c.update(ham=lambda l:(V+f'cay-video-{l}/sessiz_{l}.mp4',V+f'cay-video-{l}/sesler_{l}.txt'), tam=(0,1648), kay={}, sonbul=1.4,
  kartyer={'9x16':(812,1510,134,390),'1x1':(452,840,314,226),'4x5':(588,1094,246,240)},
  # saniyeler ham kayittan (kare dokumu /tmp/cayk/t2.jpg): Bolum 4 0-8,4 / Afiyet olsun 8,5-11 / Sira Bende 12,5-16,3 / Bolum 126 16,9-20,8 / Yolculuk 21-23,2 / ana 25,5+
  seg=[(17.35,20.35,'k'),(.15,2.95,'a'),(3.05,7.35,'b'),(8.65,10.15,'w'),(12.95,16.05,'c'),(21.15,22.95,'d')],
  tr=dict(k='Hangi bardağa\ndökersin?',a='Dokun, dök,\nsırala!',b='Dolan bardak\nmüşteriye gider',w='Üç yıldızı\nkap!',c='Sıra Bende!\nHerkes sırayla ister',d="Rize'den İstanbul'a\nçay yolculuğu",s='Yüzlerce bölüm, ücretsiz',cta='HEMEN OYNA'),
  en=dict(k='Which glass\nwould you pick?',a='Tap, pour,\nsort!',b='Full glasses go\nto your guests',w='Grab\nthree stars!',c='My Turn!\nServe them in order',d='A tea journey\nacross Türkiye',s='Hundreds of levels, free',cta='PLAY NOW'))
K.C['cay3']=c
if __name__=='__main__': K.yap('cay3',sys.argv[1],sys.argv[2],sys.argv[3])
