// URETILDI: tools/art3/cevir_cay.py
Shader "CO/Cam"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uCam ("on, buz, bezeme, kazima", Vector) = (1,0,0,0) tBezeme ("Bezeme", 2D) = "black" {} _Cull ("Yuz", Float) = 2 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uCam; CBUFFER_END
        TEXTURE2D(tBezeme); SAMPLER(sampler_tBezeme);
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
  float3 V=normalize(uGoz-gir.vW); float3 N=normalize(gir.vN); float on=uCam.x; N=on>0.5?N:-N; float nv=abs(dot(N,V)); float f=gpow(1.0-nv,2.6); float3 R=reflect(-V,N);
  float3 o=ortam(R,0.02+0.5*uCam.y); float ken=smoothstep(0.46,0.04,nv); float al=lerp(0.015,0.46,ken)*lerp(0.50,1.0,on); float3 c=float3(0.26,0.22,0.19)*al*lerp(0.35,0.75,smoothstep(0.75,1.0,ken));
  c+=max(o-float3(0.55,0.45,0.35),float3(0.0,0.0,0.0))*lerp(0.10,0.50,f)*lerp(0.30,1.0,on)+o*f*0.42*lerp(0.5,1.0,on); float3 H=normalize(uGunY+V); c+=uGun*gpow(max(dot(N,H),0.0),500.0)*2.2*on;
  float kn=(nv-0.25)/0.060; c+=float3(1.0,0.94,0.84)*exp(-kn*kn)*0.13*lerp(0.35,1.0,on); al=max(al,0.34*smoothstep(0.13,0.03,nv)*on);     
  float taban=smoothstep(-1.70,-1.84,gir.vM.y); c+=o*0.20*taban+float3(0.55,0.47,0.38)*taban*0.10*(0.5+0.5*sin(gir.vM.y*46.0)); al=max(al,taban*0.22);
  float buz=uCam.y; if(buz>0.0){ float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vM.xy*1.7); float k=buz*(0.24+0.08*g.r+0.40*ken)*lerp(0.45,1.0,on)*smoothstep(-1.95,-1.70,gir.vM.y); c=lerp(c,float3(0.86,0.85,0.84)*(uGok+uGun*0.42*(0.4+0.6*doy(dot(N,uGunY))))*k+c*0.6,k); al=max(al,k*0.72); }
  if(uCam.z>0.0){ float a=SAMPLE_TEXTURE2D_LOD(tBezeme, sampler_tBezeme, float2(atan2(gir.vM.x,-gir.vM.z)*0.47746483+0.5,(gir.vM.y+0.92)/1.90),1.0).a*step(-0.90,gir.vM.y)*step(gir.vM.y,0.96)*uCam.z*(on>0.5?smoothstep(0.02,0.25,nv):0.35); float3 bc=lerp(float3(1.0,0.66,0.22)*(uGok*0.7+uGun*0.55*(0.35+0.65*doy(dot(N,uGunY))))+o*float3(1.0,0.72,0.34)*0.75,float3(0.93,0.95,0.98)*(uGok*0.95+uGun*0.45),uCam.w); float ba=a*lerp(0.95,0.80,uCam.w); c=c*(1.0-ba*0.85)+bc*ba; al=al+(1.0-al)*ba; }
  cikti=float4(c,al);
 return float4(bitir(cikti.rgb),cikti.a); }
            ENDHLSL
        }
    }
}
