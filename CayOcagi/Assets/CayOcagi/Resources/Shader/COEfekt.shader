// Parcaciklar: renk x atlas gozu, on carpimli saydamlik (a dusukse isik gibi eklenir)
Shader "CO/Efekt"
{
    Properties { _Atlas ("Atlas", 2D) = "white" {} _Ekle ("Isik gibi ekle", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
            CBUFFER_START(UnityPerMaterial) float4 _Atlas_ST; float _Ekle; CBUFFER_END
            struct V2F { float4 h : SV_POSITION; float2 u : TEXCOORD0; half4 c : COLOR0; };
            V2F vert(float3 p : POSITION, float2 u : TEXCOORD0, half4 c : COLOR) { V2F o; o.h=TransformObjectToHClip(p); o.u=u; o.c=half4(c.rgb*(c.rgb*(c.rgb*0.305306h+0.682171h)+0.0125228h),c.a); return o; }
            half4 frag(V2F i) : SV_Target { half4 t=SAMPLE_TEXTURE2D(_Atlas,sampler_Atlas,i.u); half a=t.a*i.c.a; return half4(t.rgb*i.c.rgb*a,a*(1-_Ekle)); }
            ENDHLSL
        }
    }
}
