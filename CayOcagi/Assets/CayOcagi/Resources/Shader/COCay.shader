// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Cay"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uCayT ("on, kat", Vector) = (1,0,0,0) uYuk ("yukari, 1/olcek", Vector) = (0,1,0,1) uMrk ("merkez", Vector) = (0,0,0,0) uDal ("dalga, yaricap, kopuk", Vector) = (0,0.6,1,0) _Cull ("Yuz", Float) = 2 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uKat[6]; float4 uSin[2]; float4 uYuk; float4 uMrk; float4 uDal; float4 uCayT; CBUFFER_END
        
        float3 Yer(Giris i) { return TransformObjectToWorld(i.p); }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            float sinir(int i){ return i<=0?uSin[0].x:i==1?uSin[0].y:i==2?uSin[0].z:i==3?uSin[0].w:i==4?uSin[1].x:i==5?uSin[1].y:uSin[1].z; }
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,Yer(i)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  int n=int(uCayT.y+0.5); float3 V=normalize(uGoz-gir.vW); float3 q=(gir.vW-uMrk.xyz)*uYuk.w; float ust=sinir(n); float3 yk=normalize(uYuk.xyz);
  float dal=(sin(q.x*7.0+uZaman*9.0)*0.5+sin(q.z*6.0-uZaman*7.4+q.x*3.0)*0.5)*uDal.x; float h=dot(q,yk)+dal*0.03;
  if(h>ust) discard;
  if(uCayT.x<0.5){                      
    float t=(ust-dot(q,yk))/max(dot(V,yk),0.02); float3 p=q+V*uYuk.w*t; float r=length(p-yk*dot(p,yk))/max(uDal.y,0.05); float4 k=uKat[n-1]; float3 b=kareT(k.rgb); float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p.xz*0.55+uZaman*0.03);
    float3 N=normalize(yk+float3(g.r-0.5,0.0,g.g-0.5)*(0.10+0.5*uDal.x)+float3(cos(p.x*9.0+uZaman*9.0),0.0,sin(p.z*8.0-uZaman*8.0))*0.10*uDal.x); float fr=0.05+0.95*gpow(1.0-max(dot(N,V),0.0),4.0); float3 o=ortam(reflect(-V,N),0.05);
    float3 c=lerp(lerp(b,float3(1.0,0.96,0.88),0.20),b*0.80,smoothstep(0.0,0.9,1.0-r))*(uGok*0.95+uGun*0.80); c+=o*fr*0.60; float ken=smoothstep(0.80,0.97,r); c=lerp(c,b*1.6+float3(0.10,0.08,0.05),ken*0.55);
    float kop=smoothstep(0.62,0.95,r+g.b*0.18)*smoothstep(0.35,0.62,SAMPLE_TEXTURE2D(tGur, sampler_tGur, p.xz*2.6).g)*uDal.z; c=lerp(c,lerp(float3(0.95,0.90,0.80),b,0.25)*(uGok+uGun*0.7),kop*0.8); if(k.w>0.5&&k.w<1.5) c=lerp(float3(0.42,0.46,0.53),float3(0.70,0.73,0.78),g.r)*(uGok+uGun*0.5); cikti=float4(c,1.0); return float4(bitir(cikti.rgb),cikti.a);
  }
  int i=0; for(int j=1;j<6;j++) if(j<n&&h>sinir(j)) i=j; float4 k=uKat[i]; float3 N=normalize(gir.vN); float nv=max(dot(N,V),0.0); float3 b=kareT(k.rgb); float al=0.985;
  float ya=h-sinir(i), yu=sinir(i+1)-h; float en=0.030; if(i+1<n&&yu<en){ float4 k2=uKat[i+1]; if(abs(k2.w-k.w)<0.5) b=lerp(b,kareT(k2.rgb),0.5-0.5*yu/en); } if(i>0&&ya<en){ float4 k2=uKat[i-1]; if(abs(k2.w-k.w)<0.5) b=lerp(b,kareT(k2.rgb),0.5-0.5*ya/en); }
  float lu=dot(b,float3(0.3,0.59,0.11)); float3 L=uGunY; float kal=nv; float kar=doy(dot(normalize(float3(N.x,0.0,N.z)+float3(0.0001,0.0,0.0)),normalize(float3(-L.x,0.0,-L.z)))*0.5+0.5);
  float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, float2(gir.vM.x*0.5+uZaman*0.012,gir.vM.y*0.35-uZaman*0.02)); float3 koyu=b*lerp(float3(1.0,1.0,1.0),b/(lu+0.06)*0.9,0.55)*0.62, acik=b*1.34+gpow(b,float3(0.6,0.6,0.6))*0.17;
  float3 c=lerp(acik,koyu,smoothstep(0.22,0.99,kal))*(uGok*0.75+uGun*(0.42+0.22*g.r+0.16*smoothstep(1.4,-1.5,gir.vM.y))); c+=gpow(b,float3(0.72,0.72,0.72))*uGun*gpow(kar,2.5)*smoothstep(0.92,0.30,nv)*0.62; c*=lerp(0.45,1.0,smoothstep(0.02,0.24,nv)); c+=gpow(b,float3(0.75,0.75,0.75))*uGun*0.28*exp(-kare((gir.vM.x+L.x*-0.35)*3.2))*smoothstep(-1.0,-1.76,gir.vM.y);
 
  float bx=(N.x-0.66)/0.15, sx=(N.x+0.05)/0.42; c+=(b*1.10+gpow(b,float3(0.70,0.70,0.70))*0.30)*uGun*exp(-bx*bx)*0.34*smoothstep(-1.80,-1.45,gir.vM.y); c*=(0.96+0.13*smoothstep(0.62,0.04,yu))*(1.0-0.10*exp(-sx*sx));
  float cz=0.0; if(i+1<n) cz=max(cz,exp(-yu*yu/0.0006)*(distance(uKat[i].rgb,uKat[i+1].rgb)>0.02?1.0:0.38)); c*=1.0-0.30*cz; float ye=exp(-kare((ust-h)/0.030)); c+=(b*0.8+0.10)*ye*0.65;
  if(k.w>0.5&&k.w<1.5){ float4 s=SAMPLE_TEXTURE2D(tGur, sampler_tGur, float2(gir.vM.x*0.55+uZaman*0.05,gir.vM.y*0.7-uZaman*0.035)); float4 s2=SAMPLE_TEXTURE2D(tGur, sampler_tGur, float2(gir.vM.x*1.2-uZaman*0.06,gir.vM.y*1.3)); float z=doy(s.r*0.75+s2.g*0.45-0.12); c=lerp(float3(0.19,0.22,0.28),float3(0.62,0.66,0.72),z)*(uGok*0.9+uGun*0.62)*lerp(0.72,1.0,kal); c=lerp(c,b*0.6,0.10); }
  if(k.w>1.5){ al=0.42; c=float3(0.86,0.82,0.74)*(uGok+uGun*0.5)*0.75; }
   cikti=float4(c*al,al);
 return float4(bitir(cikti.rgb),cikti.a); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION; float3 w : TEXCOORD0; };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 w=Yer(i); o.h=golgeYer(w,TransformObjectToWorldNormal(i.n)); o.w=w; return o; }
            half4 frag(G2 i) : SV_Target { int n=int(uCayT.y+0.5); float u=n<=1?uSin[0].y:n==2?uSin[0].z:n==3?uSin[0].w:n==4?uSin[1].x:n==5?uSin[1].y:uSin[1].z; clip(u-dot((i.w-uMrk.xyz)*uYuk.w,normalize(uYuk.xyz))); return 0; }
            ENDHLSL
        }
    }
}
