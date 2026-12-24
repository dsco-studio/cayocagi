uniform vec4 uTon; uniform vec4 uTab; uniform sampler2D tTabak; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  vec3 t=texture(tTabak,vec2(vM.x,vM.z)/2.60+0.5).rgb; vec3 alb=kareT(t); vec3 N=normalize(vN), V=normalize(uGoz-vW); float met=uTab.x; float ao=vE.x; if(vNo.y<-0.2) alb=mix(alb,vec3(0.75,0.72,0.66),1.0-met);
  float nl=dot(N,uGunY), gol=golge(vW,N), d=doy((nl+0.25)/1.25)*gol; float r=length(vM.xz); float tem=smoothstep(0.42,0.80,r);
  vec3 c=alb*(uGun*d+mix(uYer,uGok,N.y*0.5+0.5)*mix(0.35,1.0,ao))*mix(0.62,1.0,tem)*(1.0-met*0.55); float f=pow(1.0-max(dot(N,V),0.0),5.0); vec3 o=ortam(reflect(-V,N),0.10); c+=o*mix(vec3(1.0,1.0,1.0)*(0.05+0.75*f),alb*1.3,met)*mix(0.5,1.0,gol);
  vec3 H=normalize(uGunY+V); c+=uGun*pow(max(dot(N,H),0.0),260.0)*0.9*gol; c+=uTon.rgb*uTab.y*(1.0-smoothstep(0.25,1.10,r)); cikti=vec4(c,1.0);
}
