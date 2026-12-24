uniform vec4 uTon; uniform vec4 uKat0; uniform vec4 uYuk, uMrk, uDal; uniform vec4 uCayT; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
// Cayin ust yuzeyi: bardagin arka yuzunden isin-duzlem kesisimiyle cizilir. uKat0: en ustteki kat. DIZI, DONGU, DISCARD KULLANMA (bkz. cay.glsl)
void main(){
  float ust=uCayT.z; vec3 V=normalize(uGoz-vW); vec3 q=(vW-uMrk.xyz)*uYuk.w; vec3 yk=normalize(uYuk.xyz);
  float dal=(sin(q.x*7.0+uZaman*9.0)*0.5+sin(q.z*6.0-uZaman*7.4+q.x*3.0)*0.5)*uDal.x; float h=dot(q,yk)+dal*0.03; float gor=step(h,ust);
  float t=(ust-dot(q,yk))/max(dot(V,yk),0.02); vec3 p=q+V*uYuk.w*t; float r=length(p-yk*dot(p,yk))/max(uDal.y,0.05); vec4 k=uKat0; vec3 b=kareT(k.rgb); vec4 g=texture(tGur,p.xz*0.55+uZaman*0.03);
  vec3 N=normalize(yk+vec3(g.r-0.5,0.0,g.g-0.5)*(0.10+0.5*uDal.x)+vec3(cos(p.x*9.0+uZaman*9.0),0.0,sin(p.z*8.0-uZaman*8.0))*0.10*uDal.x); float fr=0.05+0.95*pow(1.0-max(dot(N,V),0.0),4.0); vec3 o=ortam(reflect(-V,N),0.05);
  vec3 c=mix(mix(b,vec3(1.0,0.96,0.88),0.20),b*0.80,smoothstep(0.0,0.9,1.0-r))*(uGok*0.95+uGun*0.80); c+=o*fr*0.60; float ken=smoothstep(0.80,0.97,r); c=mix(c,b*1.6+vec3(0.10,0.08,0.05),ken*0.55);
  float kop=smoothstep(0.62,0.95,r+g.b*0.18)*smoothstep(0.35,0.62,texture(tGur,p.xz*2.6).g)*uDal.z; c=mix(c,mix(vec3(0.95,0.90,0.80),b,0.25)*(uGok+uGun*0.7),kop*0.8); if(k.w>0.5&&k.w<1.5) c=mix(vec3(0.42,0.46,0.53),vec3(0.70,0.73,0.78),g.r)*(uGok+uGun*0.5); cikti=vec4(c*gor,gor);
}
