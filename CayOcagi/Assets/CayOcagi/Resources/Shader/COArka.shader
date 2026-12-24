// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Arka"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uUv ("uv", Vector) = (1,1,0,0) tArka ("Resim", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uUv; CBUFFER_END
        TEXTURE2D(tArka); SAMPLER(sampler_tArka);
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
            float4 frag(V2F gir) : SV_Target { float4 cikti; float2 u=float2(gir.vM.x*uUv.x+0.5+uUv.z,1.0-(1.0-gir.vM.y)*uUv.y-uUv.w); cikti=float4(kareT(SAMPLE_TEXTURE2D(tArka, sampler_tArka, u).rgb)*uTon.rgb*1.15,1.0);  return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
