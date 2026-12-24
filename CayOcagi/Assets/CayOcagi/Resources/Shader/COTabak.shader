// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Tabak"
{
    Properties { uTon ("Cay isigi", Color) = (1,1,1,1) uTab ("metal, isik", Vector) = (0,0,0,0) tTabak ("Ust", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uTab; CBUFFER_END
        TEXTURE2D(tTabak); SAMPLER(sampler_tTabak);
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
  float3 t=SAMPLE_TEXTURE2D(tTabak, sampler_tTabak, float2(gir.vM.x,gir.vM.z)/2.60+0.5).rgb; float3 alb=kareT(t); float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW); float met=uTab.x; float ao=gir.vE.x; if(gir.vNo.y<-0.2) alb=lerp(alb,float3(0.75,0.72,0.66),1.0-met);
  float nl=dot(N,uGunY), gol=golge(gir.vW,N), d=doy((nl+0.25)/1.25)*gol; float r=length(gir.vM.xz); float tem=smoothstep(0.42,0.80,r);
  float3 c=alb*(uGun*d+lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.35,1.0,ao))*lerp(0.62,1.0,tem)*(1.0-met*0.55); float f=gpow(1.0-max(dot(N,V),0.0),5.0); float3 o=ortam(reflect(-V,N),0.10); c+=o*lerp(float3(1.0,1.0,1.0)*(0.05+0.75*f),alb*1.3,met)*lerp(0.5,1.0,gol);
  float3 H=normalize(uGunY+V); c+=uGun*gpow(max(dot(N,H),0.0),260.0)*0.9*gol; c+=uTon.rgb*uTab.y*(1.0-smoothstep(0.25,1.10,r)); cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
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
