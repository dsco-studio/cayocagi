// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Nesne"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) _Isi ("Vurgu", Float) = 0 _Cull ("Yuz", Float) = 2 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float _Isi; CBUFFER_END
        
        float3 Yer(Giris i) { return TransformObjectToWorld(i.p); }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,Yer(i)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  int m=int(gir.vE.w*255.0+0.5); float3 alb=kare(gir.vC.rgb)*lerp(float3(1.0,1.0,1.0),kareT(uTon.rgb),gir.vC.a); float ao=gir.vE.x, par=gir.vE.z; float3 an=abs(gir.vNo); float2 uv; float3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=gir.vM.xz; T1=float3(1.0,0.0,0.0); T2=float3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=gir.vM.zy; T1=float3(0.0,0.0,1.0); T2=float3(0.0,1.0,0.0); } else { uv=gir.vM.xy; T1=float3(1.0,0.0,0.0); T2=float3(0.0,1.0,0.0); }
  float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW); float met=0.0, bmp=0.0, sar=0.30, kad=0.0, isi=0.0; float4 g=float4(0.5,0.5,0.5,0.5), h=g; float3 ten=float3(0.0,0.0,0.0);
  if(m==1){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.9); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*2.9+0.2); alb*=0.86+0.16*g.r+0.12*h.g; bmp=0.35; }
  else if(m==2||m==3||m==13){ float2 q=m==2?float2(gir.vM.x,gir.vM.y+gir.vM.z):m==3?float2(gir.vM.y,gir.vM.x+gir.vM.z):float2(gir.vM.z,gir.vM.x+gir.vM.y); g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.045,0.62)); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.13,2.6)+0.3); float dm=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.02,0.21)+0.6).b; float dl=0.34+0.62*g.r+0.34*h.g+0.42*dm; alb*=dl; alb=lerp(alb*float3(0.92,0.86,0.80),alb*float3(1.08,1.02,0.92),smoothstep(0.7,1.2,dl)); bmp=0.20; }
  else if(m==5){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.6); alb*=0.94+0.10*g.r; bmp=0.015; }
  else if(m==6){ met=1.0; g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*1.1); alb*=0.86+0.26*g.r; bmp=0.05; sar=0.0; }
  else if(m==7){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*float2(2.6,2.6)); float a=sin(gir.vM.x*62.0)*sin((gir.vM.y+gir.vM.z)*62.0); alb*=0.82+0.16*a+0.12*g.r; kad=0.40; sar=0.45; bmp=0.25; }
  else if(m==8){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*1.6); alb*=0.80+0.36*g.g; sar=0.55; }
  else if(m==10){ isi=1.0; }
  else if(m==12){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, float2(gir.vM.x*3.0+gir.vM.z*3.0,gir.vM.y*0.35)); h=g; alb*=0.70+0.50*g.a; kad=0.35; sar=0.45; bmp=0.5; }
  else if(m==14){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.9); alb*=0.97+0.06*g.r; sar=0.50; kad=0.28; ten=float3(0.36,0.075,0.03); }
  else if(m==15){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*float2(3.4,3.4)); alb*=0.88+0.20*g.r; kad=0.30; sar=0.40; bmp=0.22; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  float3 L=uGunY; float nl=dot(N,L); float gol=golge(gir.vW,normalize(gir.vN)); float d=doy((nl+sar)/(1.0+sar))*lerp(gol,1.0,m==14?0.12:0.0); float nv=max(dot(N,V),0.0); float f=1.0-nv;
  float3 ort=lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.30,1.0,ao); float3 c=alb*(uGun*d+ort)*(1.0-met*0.80); c+=ten*alb*uGun*smoothstep(0.0,0.45,d)*(1.0-smoothstep(0.35,0.85,d))*0.9;
  float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*gpow(nh,lerp(10.0,420.0,par*par))*lerp(0.02,1.3,par*par)*max(nl,0.0)*gol*lerp(float3(1.0,1.0,1.0),alb*1.5,met);
  float fr=lerp(0.04,1.0,gpow(f,5.0)); float3 Rr=reflect(-V,N); float3 o=ortam(Rr,lerp(0.75,0.0,par)); c+=o*lerp(float3(fr,fr,fr)*par*1.15,alb*(0.85+0.6*fr),met)*lerp(0.40,1.0,ao);
  c+=alb*f*f*kad*(uGok+uGun*0.35)*ao*1.2; c=lerp(c,alb*2.4,isi); if(m==16){ c=alb*(uGok*0.80+uGun*0.58)+gpow(alb,float3(0.72,0.72,0.72))*uGun*(0.16+0.42*f*f)+uGun*gpow(nh,260.0)*0.9; } cikti=float4(c,1.0);
 cikti.rgb+=cikti.rgb*_Isi;  return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION;  };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 w=Yer(i); o.h=golgeYer(w,TransformObjectToWorldNormal(i.n));  return o; }
            half4 frag(G2 i) : SV_Target {  return 0; }
            ENDHLSL
        }
    }
}
