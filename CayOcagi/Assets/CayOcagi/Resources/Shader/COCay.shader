// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Cay"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uCayT ("-, kat, ust", Vector) = (0,0,-9,0) uYuk ("yukari, 1/olcek", Vector) = (0,1,0,1) uMrk ("merkez", Vector) = (0,0,0,0) uDal ("dalga, yaricap, kopuk", Vector) = (0,0.6,1,0) uSin0 ("Sinir 0-3", Vector) = (-9,9,9,9) uSin1 ("Sinir 4-7", Vector) = (9,9,9,9) uKat0 ("Kat 0", Vector) = (0,0,0,0) uKat1 ("Kat 1", Vector) = (0,0,0,0) uKat2 ("Kat 2", Vector) = (0,0,0,0) uKat3 ("Kat 3", Vector) = (0,0,0,0) uKat4 ("Kat 4", Vector) = (0,0,0,0) uKat5 ("Kat 5", Vector) = (0,0,0,0) _Cull ("Yuz", Float) = 2 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uKat0; float4 uKat1; float4 uKat2; float4 uKat3; float4 uKat4; float4 uKat5; float4 uSin0; float4 uSin1; float4 uYuk; float4 uMrk; float4 uDal; float4 uCayT; CBUFFER_END
        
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
            
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,Yer(i)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  float n=uCayT.y, ust=uCayT.z; float3 V=normalize(uGoz-gir.vW); float3 q=(gir.vW-uMrk.xyz)*uYuk.w; float3 yk=normalize(uYuk.xyz);
  float dal=(sin(q.x*7.0+uZaman*9.0)*0.5+sin(q.z*6.0-uZaman*7.4+q.x*3.0)*0.5)*uDal.x; float h=dot(q,yk)+dal*0.03; float gor=step(h,ust);
  float4 k=uKat0, ka=uKat0, ku=uKat1; float alt=uSin0.x, usk=uSin0.y, sira=0.0;      
  if(n>1.5&&h>uSin0.y){ ka=uKat0; k=uKat1; ku=uKat2; alt=uSin0.y; usk=uSin0.z; sira=1.0; }
  if(n>2.5&&h>uSin0.z){ ka=uKat1; k=uKat2; ku=uKat3; alt=uSin0.z; usk=uSin0.w; sira=2.0; }
  if(n>3.5&&h>uSin0.w){ ka=uKat2; k=uKat3; ku=uKat4; alt=uSin0.w; usk=uSin1.x; sira=3.0; }
  if(n>4.5&&h>uSin1.x){ ka=uKat3; k=uKat4; ku=uKat5; alt=uSin1.x; usk=uSin1.y; sira=4.0; }
  if(n>5.5&&h>uSin1.y){ ka=uKat4; k=uKat5; ku=uKat5; alt=uSin1.y; usk=uSin1.z; sira=5.0; }
  float ustVar=step(sira+1.5,n), altVar=step(0.5,sira); float3 N=normalize(gir.vN); float nv=max(dot(N,V),0.0); float3 b=kareT(k.rgb); float al=0.985;
  float ya=h-alt, yu=usk-h; float en=0.030; b=lerp(b,kareT(ku.rgb),ustVar*step(yu,en)*step(abs(ku.w-k.w),0.5)*doy(0.5-0.5*yu/en)); b=lerp(b,kareT(ka.rgb),altVar*step(ya,en)*step(abs(ka.w-k.w),0.5)*doy(0.5-0.5*ya/en));
  float lu=dot(b,float3(0.3,0.59,0.11)); float3 L=uGunY; float kal=nv; float kar=doy(dot(normalize(float3(N.x,0.0,N.z)+float3(0.0001,0.0,0.0)),normalize(float3(-L.x,0.0,-L.z)))*0.5+0.5);
  float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, float2(gir.vM.x*0.5+uZaman*0.012,gir.vM.y*0.35-uZaman*0.02)); float3 koyu=b*lerp(float3(1.0,1.0,1.0),b/(lu+0.06)*0.9,0.55)*0.62, acik=b*1.34+gpow(b,float3(0.6,0.6,0.6))*0.17;
  float3 c=lerp(acik,koyu,smoothstep(0.22,0.99,kal))*(uGok*0.75+uGun*(0.42+0.22*g.r+0.16*smoothstep(1.4,-1.5,gir.vM.y))); c+=gpow(b,float3(0.72,0.72,0.72))*uGun*gpow(kar,2.5)*smoothstep(0.92,0.30,nv)*0.62; c*=lerp(0.45,1.0,smoothstep(0.02,0.24,nv)); c+=gpow(b,float3(0.75,0.75,0.75))*uGun*0.28*exp(-kare((gir.vM.x+L.x*-0.35)*3.2))*smoothstep(-1.0,-1.76,gir.vM.y);
 
  float bx=(N.x-0.66)/0.15, sx=(N.x+0.05)/0.42; c+=(b*1.10+gpow(b,float3(0.70,0.70,0.70))*0.30)*uGun*exp(-bx*bx)*0.34*smoothstep(-1.80,-1.45,gir.vM.y); c*=(0.96+0.13*smoothstep(0.62,0.04,yu))*(1.0-0.10*exp(-sx*sx));
  float cz=ustVar*exp(-yu*yu/0.0006)*lerp(0.38,1.0,step(0.02,distance(k.rgb,ku.rgb))); c*=1.0-0.30*cz; float ye=exp(-kare((ust-h)/0.030)); c+=(b*0.8+0.10)*ye*0.65;
  if(k.w>0.5&&k.w<1.5){ float4 s=SAMPLE_TEXTURE2D_LOD(tGur, sampler_tGur, float2(gir.vM.x*0.55+uZaman*0.05,gir.vM.y*0.7-uZaman*0.035),1.0); float4 s2=SAMPLE_TEXTURE2D_LOD(tGur, sampler_tGur, float2(gir.vM.x*1.2-uZaman*0.06,gir.vM.y*1.3),2.0); float z=doy(s.r*0.75+s2.g*0.45-0.12); c=lerp(float3(0.19,0.22,0.28),float3(0.62,0.66,0.72),z)*(uGok*0.9+uGun*0.62)*lerp(0.72,1.0,kal); c=lerp(c,b*0.6,0.10); }
  if(k.w>1.5){ al=0.42; c=float3(0.86,0.82,0.74)*(uGok+uGun*0.5)*0.75; }
  al*=gor; cikti=float4(c*al,al);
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
            struct G2 { float4 h : SV_POSITION;  };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 w=Yer(i); float3 yk=normalize(uYuk.xyz), q=(w-uMrk.xyz)*uYuk.w; float a=dot(q,yk); float3 r=q-yk*a; r*=a>uCayT.z?min(1.0,uDal.y/max(length(r),1e-3)):1.0; w=uMrk.xyz+(yk*min(a,uCayT.z)+r)/max(uYuk.w,1e-4); o.h=golgeYer(w,TransformObjectToWorldNormal(i.n));  return o; }
            half4 frag(G2 i) : SV_Target {  return 0; }
            ENDHLSL
        }
    }
}
