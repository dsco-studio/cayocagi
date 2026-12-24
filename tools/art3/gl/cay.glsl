uniform vec4 uTon; uniform vec4 uKat[6]; uniform vec4 uSin[2]; uniform vec4 uYuk, uMrk, uDal; uniform vec4 uCayT; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
float sinir(int i){ return i<=0?uSin[0].x:i==1?uSin[0].y:i==2?uSin[0].z:i==3?uSin[0].w:i==4?uSin[1].x:i==5?uSin[1].y:uSin[1].z; }
void main(){
  int n=int(uCayT.y+0.5); vec3 V=normalize(uGoz-vW); vec3 q=(vW-uMrk.xyz)*uYuk.w; float ust=sinir(n); vec3 yk=normalize(uYuk.xyz);
  float dal=(sin(q.x*7.0+uZaman*9.0)*0.5+sin(q.z*6.0-uZaman*7.4+q.x*3.0)*0.5)*uDal.x; float h=dot(q,yk)+dal*0.03;
  if(h>ust) discard;
  if(uCayT.x<0.5){                      // arka yuzden gorunen: cayin ust yuzeyi (isin-duzlem kesisimi)
    float t=(ust-dot(q,yk))/max(dot(V,yk),0.02); vec3 p=q+V*uYuk.w*t; float r=length(p-yk*dot(p,yk))/max(uDal.y,0.05); vec4 k=uKat[n-1]; vec3 b=kareT(k.rgb); vec4 g=texture(tGur,p.xz*0.55+uZaman*0.03);
    vec3 N=normalize(yk+vec3(g.r-0.5,0.0,g.g-0.5)*(0.10+0.5*uDal.x)+vec3(cos(p.x*9.0+uZaman*9.0),0.0,sin(p.z*8.0-uZaman*8.0))*0.10*uDal.x); float fr=0.05+0.95*pow(1.0-max(dot(N,V),0.0),4.0); vec3 o=ortam(reflect(-V,N),0.05);
    vec3 c=mix(mix(b,vec3(1.0,0.96,0.88),0.20),b*0.80,smoothstep(0.0,0.9,1.0-r))*(uGok*0.95+uGun*0.80); c+=o*fr*0.60; float ken=smoothstep(0.80,0.97,r); c=mix(c,b*1.6+vec3(0.10,0.08,0.05),ken*0.55);
    float kop=smoothstep(0.62,0.95,r+g.b*0.18)*smoothstep(0.35,0.62,texture(tGur,p.xz*2.6).g)*uDal.z; c=mix(c,mix(vec3(0.95,0.90,0.80),b,0.25)*(uGok+uGun*0.7),kop*0.8); if(k.w>0.5&&k.w<1.5) c=mix(vec3(0.42,0.46,0.53),vec3(0.70,0.73,0.78),g.r)*(uGok+uGun*0.5); cikti=vec4(c,1.0); return;
  }
  int i=0; for(int j=1;j<6;j++) if(j<n&&h>sinir(j)) i=j; vec4 k=uKat[i]; vec3 N=normalize(vN); float nv=max(dot(N,V),0.0); vec3 b=kareT(k.rgb); float al=0.985;
  float ya=h-sinir(i), yu=sinir(i+1)-h; float en=0.030; if(i+1<n&&yu<en){ vec4 k2=uKat[i+1]; if(abs(k2.w-k.w)<0.5) b=mix(b,kareT(k2.rgb),0.5-0.5*yu/en); } if(i>0&&ya<en){ vec4 k2=uKat[i-1]; if(abs(k2.w-k.w)<0.5) b=mix(b,kareT(k2.rgb),0.5-0.5*ya/en); }
  float lu=dot(b,vec3(0.3,0.59,0.11)); vec3 L=uGunY; float kal=nv; float kar=doy(dot(normalize(vec3(N.x,0.0,N.z)+vec3(0.0001,0.0,0.0)),normalize(vec3(-L.x,0.0,-L.z)))*0.5+0.5);
  vec4 g=texture(tGur,vec2(vM.x*0.5+uZaman*0.012,vM.y*0.35-uZaman*0.02)); vec3 koyu=b*mix(vec3(1.0,1.0,1.0),b/(lu+0.06)*0.9,0.55)*0.62, acik=b*1.34+pow(b,vec3(0.6,0.6,0.6))*0.17;
  vec3 c=mix(acik,koyu,smoothstep(0.22,0.99,kal))*(uGok*0.75+uGun*(0.42+0.22*g.r+0.16*smoothstep(1.4,-1.5,vM.y))); c+=pow(b,vec3(0.72,0.72,0.72))*uGun*pow(kar,2.5)*smoothstep(0.92,0.30,nv)*0.62; c*=mix(0.45,1.0,smoothstep(0.02,0.24,nv)); c+=pow(b,vec3(0.75,0.75,0.75))*uGun*0.28*exp(-pow((vM.x+L.x*-0.35)*3.2,2.0))*smoothstep(-1.0,-1.76,vM.y);
 // karsidan gelen isik camda toplanir: sagda parlak, doygun bir serit; her katin ustune dogru hafif aydinlanma
  float bx=(N.x-0.66)/0.15, sx=(N.x+0.05)/0.42; c+=(b*1.10+pow(b,vec3(0.70,0.70,0.70))*0.30)*uGun*exp(-bx*bx)*0.34*smoothstep(-1.80,-1.45,vM.y); c*=(0.96+0.13*smoothstep(0.62,0.04,yu))*(1.0-0.10*exp(-sx*sx));
  float cz=0.0; if(i+1<n) cz=max(cz,exp(-yu*yu/0.0006)*(distance(uKat[i].rgb,uKat[i+1].rgb)>0.02?1.0:0.38)); c*=1.0-0.30*cz; float ye=exp(-pow((ust-h)/0.030,2.0)); c+=(b*0.8+0.10)*ye*0.65;
  if(k.w>0.5&&k.w<1.5){ vec4 s=texture(tGur,vec2(vM.x*0.55+uZaman*0.05,vM.y*0.7-uZaman*0.035)); vec4 s2=texture(tGur,vec2(vM.x*1.2-uZaman*0.06,vM.y*1.3)); float z=doy(s.r*0.75+s2.g*0.45-0.12); c=mix(vec3(0.19,0.22,0.28),vec3(0.62,0.66,0.72),z)*(uGok*0.9+uGun*0.62)*mix(0.72,1.0,kal); c=mix(c,b*0.6,0.10); }
  if(k.w>1.5){ al=0.42; c=vec3(0.86,0.82,0.74)*(uGok+uGun*0.5)*0.75; }
   cikti=vec4(c*al,al);
}
