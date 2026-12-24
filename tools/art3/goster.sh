#!/bin/bash
# kullanim: goster.sh <json> ; tum ciktilari yan yana koyar
cd /home/claude/c3; node sah.js "$1" 2>&1 | grep -v "agent-proxy\|accounts.google"; python3 - "$1" <<'P'
import json,cv2,numpy as np,sys
L=json.load(open(sys.argv[1])); L=L if isinstance(L,list) else [L]; I=[cv2.imread(o['cik']) for o in L]; h=1404; I=[cv2.resize(i,(int(i.shape[1]*h/i.shape[0]),h),interpolation=cv2.INTER_AREA) for i in I if i is not None]; cv2.imwrite('cik/hep.jpg',np.hstack(I),[1,90])
P
