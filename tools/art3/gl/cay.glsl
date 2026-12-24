uniform vec4 uTon; uniform vec4 uKat0, uKat1, uKat2, uKat3, uKat4, uKat5; uniform vec4 uSin0, uSin1; uniform vec4 uYuk, uMrk, uDal; uniform vec4 uCayT; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
// Bardagin on yuzunden gorunen cay. DIZI, DONGU, DISCARD KULLANMA: Apple ekran karti dizi disi okumayi affetmez, oyun acilista donar (24 Ara, gpuEvent: BIF0 page fault).
// uKat0..5: katlar alttan uste (rgb dogrusal, w: 0 cay, 1 buzlu, 2 seker), uSin0/1: kat sinirlari, uCayT.y: kat sayisi, uCayT.z: cayin ust seviyesi
void main(){
  float n=uCayT.y, ust=uCayT.z; vec3 V=normalize(uGoz-vW); vec3 q=(vW-uMrk.xyz)*uYuk.w; vec3 yk=normalize(uYuk.xyz);
  float dal=(sin(q.x*7.0+uZaman*9.0)*0.5+sin(q.z*6.0-uZaman*7.4+q.x*3.0)*0.5)*uDal.x; float h=dot(q,yk)+dal*0.03; float gor=step(h,ust);
  vec4 k=uKat0, ka=uKat0, ku=uKat1; float alt=uSin0.x, usk=uSin0.y, sira=0.0;      // bulunulan kat, altindaki, ustundeki
  if(n>1.5&&h>uSin0.y){ ka=uKat0; k=uKat1; ku=uKat2; alt=uSin0.y; usk=uSin0.z; sira=1.0; }
  if(n>2.5&&h>uSin0.z){ ka=uKat1; k=uKat2; ku=uKat3; alt=uSin0.z; usk=uSin0.w; sira=2.0; }
  if(n>3.5&&h>uSin0.w){ ka=uKat2; k=uKat3; ku=uKat4; alt=uSin0.w; usk=uSin1.x; sira=3.0; }
  if(n>4.5&&h>uSin1.x){ ka=uKat3; k=uKat4; ku=uKat5; alt=uSin1.x; usk=uSin1.y; sira=4.0; }
  if(n>5.5&&h>uSin1.y){ ka=uKat4; k=uKat5; ku=uKat5; alt=uSin1.y; usk=uSin1.z; sira=5.0; }
  float ustVar=step(sira+1.5,n), altVar=step(0.5,sira); vec3 N=normalize(vN); float nv=max(dot(N,V),0.0); vec3 b=kareT(k.rgb); float al=0.985;
  float ya=h-alt, yu=usk-h; float en=0.030; b=mix(b,kareT(ku.rgb),ustVar*step(yu,en)*step(abs(ku.w-k.w),0.5)*doy(0.5-0.5*yu/en)); b=mix(b,kareT(ka.rgb),altVar*step(ya,en)*step(abs(ka.w-k.w),0.5)*doy(0.5-0.5*ya/en));
  float lu=dot(b,vec3(0.3,0.59,0.11)); vec3 L=uGunY; float kal=nv; float kar=doy(dot(normalize(vec3(N.x,0.0,N.z)+vec3(0.0001,0.0,0.0)),normalize(vec3(-L.x,0.0,-L.z)))*0.5+0.5);
  vec4 g=texture(tGur,vec2(vM.x*0.5+uZaman*0.012,vM.y*0.35-uZaman*0.02)); vec3 koyu=b*mix(vec3(1.0,1.0,1.0),b/(lu+0.06)*0.9,0.55)*0.62, acik=b*1.34+pow(b,vec3(0.6,0.6,0.6))*0.17;
  vec3 c=mix(acik,koyu,smoothstep(0.22,0.99,kal))*(uGok*0.75+uGun*(0.42+0.22*g.r+0.16*smoothstep(1.4,-1.5,vM.y))); c+=pow(b,vec3(0.72,0.72,0.72))*uGun*pow(kar,2.5)*smoothstep(0.92,0.30,nv)*0.62; c*=mix(0.45,1.0,smoothstep(0.02,0.24,nv)); c+=pow(b,vec3(0.75,0.75,0.75))*uGun*0.28*exp(-pow((vM.x+L.x*-0.35)*3.2,2.0))*smoothstep(-1.0,-1.76,vM.y);
 // karsidan gelen isik camda toplanir: sagda parlak, doygun bir serit; her katin ustune dogru hafif aydinlanma
  float bx=(N.x-0.66)/0.15, sx=(N.x+0.05)/0.42; c+=(b*1.10+pow(b,vec3(0.70,0.70,0.70))*0.30)*uGun*exp(-bx*bx)*0.34*smoothstep(-1.80,-1.45,vM.y); c*=(0.96+0.13*smoothstep(0.62,0.04,yu))*(1.0-0.10*exp(-sx*sx));
  float cz=ustVar*exp(-yu*yu/0.0006)*mix(0.38,1.0,step(0.02,distance(k.rgb,ku.rgb))); c*=1.0-0.30*cz; float ye=exp(-pow((ust-h)/0.030,2.0)); c+=(b*0.8+0.10)*ye*0.65;
  if(k.w>0.5&&k.w<1.5){ vec4 s=textureLod(tGur,vec2(vM.x*0.55+uZaman*0.05,vM.y*0.7-uZaman*0.035),1.0); vec4 s2=textureLod(tGur,vec2(vM.x*1.2-uZaman*0.06,vM.y*1.3),2.0); float z=doy(s.r*0.75+s2.g*0.45-0.12); c=mix(vec3(0.19,0.22,0.28),vec3(0.62,0.66,0.72),z)*(uGok*0.9+uGun*0.62)*mix(0.72,1.0,kal); c=mix(c,b*0.6,0.10); }
  if(k.w>1.5){ al=0.42; c=vec3(0.86,0.82,0.74)*(uGok+uGun*0.5)*0.75; }
  al*=gor; cikti=vec4(c*al,al);
}
