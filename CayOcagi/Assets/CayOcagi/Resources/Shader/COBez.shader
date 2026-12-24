// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Bez"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uBez ("tekrar, en", Vector) = (3.4,18,0,0) tBez ("Bez", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uBez; CBUFFER_END
        TEXTURE2D(tBez); SAMPLER(sampler_tBez);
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
  float4 t=SAMPLE_TEXTURE2D(tBez, sampler_tBez, float2(gir.vM.x*uBez.x,1.0-(1.0-gir.vM.y))); if(t.a<0.5) discard; float x=gir.vM.x*uBez.y; float dl=cos(x*2.3)*0.5+cos(x*5.1+1.0)*0.25; float n=(-sin(x*2.3)*1.15-sin(x*5.1+1.0)*1.27)*0.16*(1.0-gir.vM.y*0.6);
  float3 N=normalize(float3(-n,0.05,-1.0)); float gol=golge(gir.vW,float3(0.0,0.0,-1.0)); float d=doy((dot(N,uGunY)+0.3)/1.3)*gol; float3 c=kareT(t.rgb)*(uGun*d+lerp(uYer,uGok,0.5)*(0.80+0.20*dl))*(0.70+0.30*smoothstep(1.0,0.86,gir.vM.y)); cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
