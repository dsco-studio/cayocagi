uniform vec4 uTon, uPan, uP1, uP2, uP3; uniform sampler2D tDesen; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  vec4 d=texture(tDesen,vW.xy*uPan.x+vec2(0.5,uPan.w)); vec3 z0=kareT(uP1.rgb); vec3 a=mix(z0,kareT(uP2.rgb),d.r*uP1.w); a=mix(a,kareT(uP3.rgb),d.g*uP1.w); vec4 g=texture(tGur,vW.xy*0.21); vec4 g2=texture(tGur,vW.xy*vec2(0.05,0.9)); a*=0.84+0.22*g.r; a*=mix(1.0,0.72+0.5*g2.r,uPan.z); a*=mix(1.0,0.62,d.b); a*=0.80;
  vec3 N=normalize(vec3((d.a-0.5)*0.25,(g.g-0.5)*0.12,-1.0)); vec3 V=normalize(uGoz-vW); float gol=golge(vW,vec3(0.0,0.0,-1.0)); float ust=(1.0-vM.y)*uPan.y; float x=vM.x*2.0;
  float serit=exp(-ust*0.62)*1.05+exp(-ust*2.6)*0.75; float dip=smoothstep(0.0,0.9,vM.y*uPan.y); vec3 c=a*(uGun*doy(dot(N,uGunY)*0.7+0.15)*gol*0.75+mix(uYer,uGok,0.5)*0.75*mix(0.45,1.0,dip)+vec3(1.0,0.66,0.36)*serit*1.10*(1.0-0.45*x*x));
  c+=ortam(reflect(-V,N),0.45)*0.05*(1.0-uPan.z); cikti=vec4(c,1.0);
}
