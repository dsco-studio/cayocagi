// URETILDI: tools/art3/cevir_cay.py
Shader "CO/CayUst"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uCayT ("-, kat, ust", Vector) = (0,0,-9,0) uYuk ("yukari, 1/olcek", Vector) = (0,1,0,1) uMrk ("merkez", Vector) = (0,0,0,0) uDal ("dalga, yaricap, kopuk", Vector) = (0,0.6,1,0) uSin0 ("Sinir 0-3", Vector) = (-9,9,9,9) uSin1 ("Sinir 4-7", Vector) = (9,9,9,9) uKat0 ("Kat 0", Vector) = (0,0,0,0) uKat1 ("Kat 1", Vector) = (0,0,0,0) uKat2 ("Kat 2", Vector) = (0,0,0,0) uKat3 ("Kat 3", Vector) = (0,0,0,0) uKat4 ("Kat 4", Vector) = (0,0,0,0) uKat5 ("Kat 5", Vector) = (0,0,0,0) _Cull ("Yuz", Float) = 1 }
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
  float ust=uCayT.z; float3 V=normalize(uGoz-gir.vW); float3 q=(gir.vW-uMrk.xyz)*uYuk.w; float3 yk=normalize(uYuk.xyz);
  float dal=(sin(q.x*7.0+uZaman*9.0)*0.5+sin(q.z*6.0-uZaman*7.4+q.x*3.0)*0.5)*uDal.x; float h=dot(q,yk)+dal*0.03; float gor=step(h,ust);
  float t=(ust-dot(q,yk))/max(dot(V,yk),0.02); float3 p=q+V*uYuk.w*t; float r=length(p-yk*dot(p,yk))/max(uDal.y,0.05); float4 k=uKat0; float3 b=kareT(k.rgb); float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, p.xz*0.55+uZaman*0.03);
  float3 N=normalize(yk+float3(g.r-0.5,0.0,g.g-0.5)*(0.10+0.5*uDal.x)+float3(cos(p.x*9.0+uZaman*9.0),0.0,sin(p.z*8.0-uZaman*8.0))*0.10*uDal.x); float fr=0.05+0.95*gpow(1.0-max(dot(N,V),0.0),4.0); float3 o=ortam(reflect(-V,N),0.05);
  float3 c=lerp(lerp(b,float3(1.0,0.96,0.88),0.20),b*0.80,smoothstep(0.0,0.9,1.0-r))*(uGok*0.95+uGun*0.80); c+=o*fr*0.60; float ken=smoothstep(0.80,0.97,r); c=lerp(c,b*1.6+float3(0.10,0.08,0.05),ken*0.55);
  float kop=smoothstep(0.62,0.95,r+g.b*0.18)*smoothstep(0.35,0.62,SAMPLE_TEXTURE2D(tGur, sampler_tGur, p.xz*2.6).g)*uDal.z; c=lerp(c,lerp(float3(0.95,0.90,0.80),b,0.25)*(uGok+uGun*0.7),kop*0.8); if(k.w>0.5&&k.w<1.5) c=lerp(float3(0.42,0.46,0.53),float3(0.70,0.73,0.78),g.r)*(uGok+uGun*0.5); cikti=float4(c*gor,gor);
 return float4(bitir(cikti.rgb),cikti.a); }
            ENDHLSL
        }
    }
}
