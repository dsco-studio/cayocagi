uniform vec4 uTon; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  int m=int(vE.w*255.0+0.5); vec3 alb=kare(vC.rgb)*mix(vec3(1.0,1.0,1.0),kareT(uTon.rgb),vC.a); float ao=vE.x, par=vE.z; vec3 an=abs(vNo); vec2 uv; vec3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=vM.xz; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=vM.zy; T1=vec3(0.0,0.0,1.0); T2=vec3(0.0,1.0,0.0); } else { uv=vM.xy; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,1.0,0.0); }
  vec3 N=normalize(vN), V=normalize(uGoz-vW); float met=0.0, bmp=0.0, sar=0.30, kad=0.0, isi=0.0; vec4 g=vec4(0.5,0.5,0.5,0.5), h=g; vec3 ten=vec3(0.0,0.0,0.0);
  if(m==1){ g=texture(tGur,uv*0.9); h=texture(tGur,uv*2.9+0.2); alb*=0.86+0.16*g.r+0.12*h.g; bmp=0.35; }
  else if(m==2||m==3||m==13){ vec2 q=m==2?vec2(vM.x,vM.y+vM.z):m==3?vec2(vM.y,vM.x+vM.z):vec2(vM.z,vM.x+vM.y); g=texture(tGur,q*vec2(0.045,0.62)); h=texture(tGur,q*vec2(0.13,2.6)+0.3); float dm=texture(tGur,q*vec2(0.02,0.21)+0.6).b; float dl=0.34+0.62*g.r+0.34*h.g+0.42*dm; alb*=dl; alb=mix(alb*vec3(0.92,0.86,0.80),alb*vec3(1.08,1.02,0.92),smoothstep(0.7,1.2,dl)); bmp=0.20; }
  else if(m==5){ g=texture(tGur,uv*0.6); alb*=0.94+0.10*g.r; bmp=0.015; }
  else if(m==6){ met=1.0; g=texture(tGur,uv*1.1); alb*=0.86+0.26*g.r; bmp=0.05; sar=0.0; }
  else if(m==7){ g=texture(tGur,uv*vec2(2.6,2.6)); float a=sin(vM.x*62.0)*sin((vM.y+vM.z)*62.0); alb*=0.82+0.16*a+0.12*g.r; kad=0.40; sar=0.45; bmp=0.25; }
  else if(m==8){ g=texture(tGur,uv*1.6); alb*=0.80+0.36*g.g; sar=0.55; }
  else if(m==10){ isi=1.0; }
  else if(m==12){ g=texture(tGur,vec2(vM.x*3.0+vM.z*3.0,vM.y*0.35)); h=g; alb*=0.70+0.50*g.a; kad=0.35; sar=0.45; bmp=0.5; }
  else if(m==14){ g=texture(tGur,uv*0.9); alb*=0.97+0.06*g.r; sar=0.50; kad=0.28; ten=vec3(0.36,0.075,0.03); }
  else if(m==15){ g=texture(tGur,uv*vec2(3.4,3.4)); alb*=0.88+0.20*g.r; kad=0.30; sar=0.40; bmp=0.22; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  vec3 L=uGunY; float nl=dot(N,L); float gol=golge(vW,normalize(vN)); float d=doy((nl+sar)/(1.0+sar))*mix(gol,1.0,m==14?0.12:0.0); float nv=max(dot(N,V),0.0); float f=1.0-nv;
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*mix(0.30,1.0,ao); vec3 c=alb*(uGun*d+ort)*(1.0-met*0.80); c+=ten*alb*uGun*smoothstep(0.0,0.45,d)*(1.0-smoothstep(0.35,0.85,d))*0.9;
  vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*pow(nh,mix(10.0,420.0,par*par))*mix(0.02,1.3,par*par)*max(nl,0.0)*gol*mix(vec3(1.0,1.0,1.0),alb*1.5,met);
  float fr=mix(0.04,1.0,pow(f,5.0)); vec3 Rr=reflect(-V,N); vec3 o=ortam(Rr,mix(0.75,0.0,par)); c+=o*mix(vec3(fr,fr,fr)*par*1.15,alb*(0.85+0.6*fr),met)*mix(0.40,1.0,ao);
  c+=alb*f*f*kad*(uGok+uGun*0.35)*ao*1.2; c=mix(c,alb*2.4,isi); if(m==16){ c=alb*(uGok*0.80+uGun*0.58)+pow(alb,vec3(0.72,0.72,0.72))*uGun*(0.16+0.42*f*f)+uGun*pow(nh,260.0)*0.9; } cikti=vec4(c,1.0);
}
