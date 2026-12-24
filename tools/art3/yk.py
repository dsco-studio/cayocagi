import json,sys
from sahne import *
A=[[1,2,3,2],[3,1,2,2],[8,9,12,11],[4,7,5,6],[10,1,9,4],[2,2,2,2],[],[8,6]]
o=bolum(A,cik=sys.argv[1],w=1170,h=2532)
json.dump([o],open('yk.json','w'))
