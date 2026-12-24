uniform vec4 uTon; uniform vec4 uCam; uniform sampler2D tBezeme; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  vec3 V=normalize(uGoz-vW); vec3 N=normalize(vN); float on=uCam.x; N=on>0.5?N:-N; float nv=abs(dot(N,V)); float f=pow(1.0-nv,2.6); vec3 R=reflect(-V,N);
  vec3 o=ortam(R,0.02+0.5*uCam.y); float ken=smoothstep(0.46,0.04,nv); float al=mix(0.015,0.46,ken)*mix(0.50,1.0,on); vec3 c=vec3(0.26,0.22,0.19)*al*mix(0.35,0.75,smoothstep(0.75,1.0,ken));
  c+=max(o-vec3(0.55,0.45,0.35),vec3(0.0,0.0,0.0))*mix(0.10,0.50,f)*mix(0.30,1.0,on)+o*f*0.42*mix(0.5,1.0,on); vec3 H=normalize(uGunY+V); c+=uGun*pow(max(dot(N,H),0.0),500.0)*2.2*on;
  float kn=(nv-0.25)/0.060; c+=vec3(1.0,0.94,0.84)*exp(-kn*kn)*0.13*mix(0.35,1.0,on); al=max(al,0.34*smoothstep(0.13,0.03,nv)*on);     // camin kenari: ic parlak cizgi, dis koyu kontur
  float taban=smoothstep(-1.70,-1.84,vM.y); c+=o*0.20*taban+vec3(0.55,0.47,0.38)*taban*0.10*(0.5+0.5*sin(vM.y*46.0)); al=max(al,taban*0.22);
  float buz=uCam.y; if(buz>0.0){ vec4 g=texture(tGur,vM.xy*1.7); float k=buz*(0.24+0.08*g.r+0.40*ken)*mix(0.45,1.0,on)*smoothstep(-1.95,-1.70,vM.y); c=mix(c,vec3(0.86,0.85,0.84)*(uGok+uGun*0.42*(0.4+0.6*doy(dot(N,uGunY))))*k+c*0.6,k); al=max(al,k*0.72); }
  if(uCam.z>0.0){ float a=textureLod(tBezeme,vec2(atan(vM.x,-vM.z)*0.47746483+0.5,(vM.y+0.92)/1.90),1.0).a*step(-0.90,vM.y)*step(vM.y,0.96)*uCam.z*(on>0.5?smoothstep(0.02,0.25,nv):0.35); vec3 bc=mix(vec3(1.0,0.66,0.22)*(uGok*0.7+uGun*0.55*(0.35+0.65*doy(dot(N,uGunY))))+o*vec3(1.0,0.72,0.34)*0.75,vec3(0.93,0.95,0.98)*(uGok*0.95+uGun*0.45),uCam.w); float ba=a*mix(0.95,0.80,uCam.w); c=c*(1.0-ba*0.85)+bc*ba; al=al+(1.0-al)*ba; }
  cikti=vec4(c,al);
}
