"""Pırıl Halı 3.0 (3B) reklam videosu: kurgu.py + 3.0 ham kaydi.  python3 hali3.py <tr|en> <9x16|1x1|4x5> <cikis.mp4>"""
import sys, importlib.util
sp=importlib.util.spec_from_file_location('kurgu','/home/claude/gece/video/kurgu.py'); K=importlib.util.module_from_spec(sp); sp.loader.exec_module(K)
V='/home/claude/m3/k/'
c=dict(K.C['hali'])
c.update(ham=lambda l:(V+f'hali-video-{l}/sessiz_{l}.mp4',V+f'hali-video-{l}/sesler_{l}.txt'), orta=.49,
  # saniyeler hali-video-*/konsol VSAHNE isaretlerinden: yika 0, bitti 5.70, camur 11.40, sakiz 15.33, hazine 18.87, hikaye 21.93, avlu 24.47, ana 26.83
  seg=[(.75,2.75,'k'),(2.75,5.45,'a'),(6.05,9.75,'b'),(9.98,11.36,'w'),(12.05,13.95,'m'),(15.90,18.60,'c'),(19.45,21.35,'h'),(22.35,24.15,'e'),(24.95,26.70,'d')],
  tr=dict(k='Bu halı\nkurtulur mu?',a='Fırçala, köpürt!',b='Durula, desen\nortaya çıksın!',w='Pırıl pırıl!',m='Çamuru\nhortumla ıslat',c='Her lekenin\nkendi aleti var',h='Kirin altında\nkayıp hazineler',e='Her halının\nbir hikâyesi var',d='Avlunu\ngönlünce süsle',s='Yüzlerce halı, ücretsiz',cta='HEMEN OYNA'),
  en=dict(k='Can this rug\nbe saved?',a='Scrub and foam!',b='Rinse it and reveal\nthe pattern!',w='Spotless!',m='Soak the mud\nwith a hose',c='Every stain has\nits own tool',h='Lost treasures\nunder the dirt',e='Every rug\nhas a story',d='Decorate\nyour courtyard',s='Hundreds of rugs, free',cta='PLAY NOW'))
K.C['hali3']=c
if __name__=='__main__': K.yap('hali3',sys.argv[1],sys.argv[2],sys.argv[3])
