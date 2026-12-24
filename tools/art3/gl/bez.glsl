uniform vec4 uTon, uBez; uniform sampler2D tBez; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  vec4 t=texture(tBez,vec2(vM.x*uBez.x,1.0-(1.0-vM.y))); if(t.a<0.5) discard; float x=vM.x*uBez.y; float dl=cos(x*2.3)*0.5+cos(x*5.1+1.0)*0.25; float n=(-sin(x*2.3)*1.15-sin(x*5.1+1.0)*1.27)*0.16*(1.0-vM.y*0.6);
  vec3 N=normalize(vec3(-n,0.05,-1.0)); float gol=golge(vW,vec3(0.0,0.0,-1.0)); float d=doy((dot(N,uGunY)+0.3)/1.3)*gol; vec3 c=kareT(t.rgb)*(uGun*d+mix(uYer,uGok,0.5)*(0.80+0.20*dl))*(0.70+0.30*smoothstep(1.0,0.86,vM.y)); cikti=vec4(c,1.0);
}
