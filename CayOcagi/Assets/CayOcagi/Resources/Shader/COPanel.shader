// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Panel"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uPan ("olcek, boy, ahsap, kayma", Vector) = (0.42,5,0,0) uP1 ("Zemin", Vector) = (1,1,1,1) uP2 ("Motif", Vector) = (1,1,1,1) uP3 ("Motif 2", Vector) = (1,1,1,1) tDesen ("Desen", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uPan; float4 uP1; float4 uP2; float4 uP3; CBUFFER_END
        TEXTURE2D(tDesen); SAMPLER(sampler_tDesen);
        float3 Yer(Giris i) { return TransformObjectToWorld(i.p); }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,Yer(i)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  float4 d=SAMPLE_TEXTURE2D(tDesen, sampler_tDesen, gir.vW.xy*uPan.x+float2(0.5,uPan.w)); float3 z0=kareT(uP1.rgb); float3 a=lerp(z0,kareT(uP2.rgb),d.r*uP1.w); a=lerp(a,kareT(uP3.rgb),d.g*uP1.w); float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xy*0.21); float4 g2=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xy*float2(0.05,0.9)); a*=0.84+0.22*g.r; a*=lerp(1.0,0.72+0.5*g2.r,uPan.z); a*=lerp(1.0,0.62,d.b); a*=0.80;
  float3 N=normalize(float3((d.a-0.5)*0.25,(g.g-0.5)*0.12,-1.0)); float3 V=normalize(uGoz-gir.vW); float gol=golge(gir.vW,float3(0.0,0.0,-1.0)); float ust=(1.0-gir.vM.y)*uPan.y; float x=gir.vM.x*2.0;
  float serit=exp(-ust*0.62)*1.05+exp(-ust*2.6)*0.75; float dip=smoothstep(0.0,0.9,gir.vM.y*uPan.y); float3 c=a*(uGun*doy(dot(N,uGunY)*0.7+0.15)*gol*0.75+lerp(uYer,uGok,0.5)*0.75*lerp(0.45,1.0,dip)+float3(1.0,0.66,0.36)*serit*1.10*(1.0-0.45*x*x));
  c+=ortam(reflect(-V,N),0.45)*0.05*(1.0-uPan.z); cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
