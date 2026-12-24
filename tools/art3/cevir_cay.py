# GLSL ilk ornekleri (gl/*.glsl) -> Unity HLSL (Resources/Shader/CO*.shader). Kullanim: python3 cevir_cay.py <cikis klasoru>
import re,sys,os
CIK=sys.argv[1]; KAY=os.path.join(os.path.dirname(os.path.abspath(__file__)),'gl/'); os.makedirs(CIK,exist_ok=True)
def tex(s):
    out='';i=0
    while True:
        m=re.search(r'texture(Lod)?\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; out+=s[i:j]
        while d: d+={'(':1,')':-1}.get(s[k],0); k+=1
        ic=s[bas:k-1]; v=ic.index(','); ad=ic[:v].strip(); ek='_LOD' if m.group(1) else ''; out+=f'SAMPLE_TEXTURE2D{ek}({ad}, sampler_{ad}, {tex(ic[v+1:].strip())})'; i=k
def guvenli(s):   # pow(x,2.0) -> kare(x); diger pow -> gpow: Apple ekran kartlarinda pow(eksi, ..) NaN (siyah nokta) verir
    out='';i=0
    while True:
        m=re.search(r'\bpow\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; v=-1; out+=s[i:j]
        while d:
            if s[k]==',' and d==1: v=k
            d+={'(':1,')':-1}.get(s[k],0); k+=1
        a,b=s[bas:v],s[v+1:k-1]; out+=(f'kare({guvenli(a)})' if re.fullmatch(r'\s*2\.0*\s*',b) else f'gpow({guvenli(a)},{guvenli(b)})'); i=k
def cev(s):
    s=re.sub(r'//[^\n]*','',s); s=tex(s)
    for a,b in (('vec2','float2'),('vec3','float3'),('vec4','float4'),('mix','lerp'),('fract','frac'),('atan','atan2')): s=re.sub(rf'\b{a}\b',b,s)
    return guvenli(s)
def oku(ad):
    s=open(KAY+ad+'.glsl').read(); s=re.sub(r'uniform[^;]*;','',s); s=re.sub(r'\bin (vec\d|float) [^;]*;','',s).replace('out vec4 cikti;',''); return cev(s)
o=oku('ortak'); o=re.sub(r'float golge\(.*?\n','',o,count=1); o=re.sub(r'float3 kareT\(.*?\}','float3 kareT(float3 c){ return c; }',o)
ORT='''// URETILDI: tools/art3/cevir_cay.py (kaynak: tools/art3/gl/*.glsl). Elle duzenleme.
#ifndef CO_ORTAK
#define CO_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 uGunY, uGun, uGok, uYer; float uZaman;
#define uGoz _WorldSpaceCameraPos
TEXTURE2D(tGur); SAMPLER(sampler_tGur); TEXTURE2D(tOrtam); SAMPLER(sampler_tOrtam);
float golge(float3 w, float3 n){ return MainLightRealtimeShadow(TransformWorldToShadowCoord(w)); }
float3 bitir(float3 c){ c=max(c,0.0); float m=max(c.r,max(c.g,c.b)); float k=m>0.70?(0.70+(1.0-exp(-(m-0.70)/0.36))*0.30)/m:1.0; return lerp(c*k,min(m,1.0).xxx,smoothstep(1.0,2.6,m)*0.45); }
float3 _LightDirection;
float4 golgeYer(float3 w, float3 n){ float4 h=TransformWorldToHClip(ApplyShadowBias(w,n,_LightDirection));
#if UNITY_REVERSED_Z
  h.z=min(h.z,UNITY_NEAR_CLIP_VALUE);
#else
  h.z=max(h.z,UNITY_NEAR_CLIP_VALUE);
#endif
  return h; }
float kare(float x){ return x*x; }
float gpow(float a, float b){ return pow(max(abs(a),1e-6),b); }
float3 gpow(float3 a, float3 b){ return pow(max(abs(a),1e-6),b); }
struct Giris { float3 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float3 vNo : TEXCOORD3; float4 vC : COLOR0; float4 vE : TEXCOORD4; };
V2F koseler(Giris i, float3 w){ V2F o; o.vW=w; o.h=TransformWorldToHClip(w); o.vN=TransformObjectToWorldNormal(i.n); o.vM=i.p; o.vNo=i.n; o.vC=i.c; o.vE=i.e; return o; }
'''
open(f'{CIK}/COOrtak.hlsl','w').write(ORT+o+'\n#endif\n')
LMB='''#pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH'''
def ana(ad,son):
    s=oku(ad); i=s.index('void main()'); on,g=s[:i].strip(),s[i:]; g=re.sub(r'void main\(\)\s*\{','{ float4 cikti;',g,count=1).rstrip(); assert g.endswith('}'); g=g[:-1]
    g=re.sub(r'\breturn;',lambda m: son,g); g=g+' '+son+' }'
    for v in ('vW','vN','vM','vNo','vC','vE'): g=re.sub(rf'\b{v}\b','gir.'+v,g)
    return on,g
SAB='''// URETILDI: tools/art3/cevir_cay.py
Shader "CO/%(AD)s"
{
    Properties { %(PR)s }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="%(RT)s" "Queue"="%(Q)s" }
        HLSLINCLUDE
        #include "COOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) %(CB)s CBUFFER_END
        %(TX)s
        float3 Yer(Giris i) { %(YER)s }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } %(DUR)s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            %(LMB)s
            #pragma multi_compile_instancing
            %(ON)s
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,Yer(i)); }
            float4 frag(V2F gir) : SV_Target %(F)s
            ENDHLSL
        }
%(GP)s    }
}
'''
GOL='''        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull %(C)s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION; %(EK)s };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 w=Yer(i); o.h=golgeYer(w,TransformObjectToWorldNormal(i.n)); %(V)s return o; }
            half4 frag(G2 i) : SV_Target { %(F)s return 0; }
            ENDHLSL
        }
'''
DUZY='return TransformObjectToWorld(i.p);'
def yaz(AD,src,PR,CB,TX='',RT='Opaque',Q='Geometry',DUR='Cull [_Cull]',YER=DUZY,GP='',say=False,sonek=''):
    son=sonek+(' return float4(bitir(cikti.rgb),cikti.a);' if say else ' return float4(bitir(cikti.rgb),1.0);'); on,f=ana(src,son.strip()); tx=' '.join(f'TEXTURE2D({t}); SAMPLER(sampler_{t});' for t in TX.split())
    open(f'{CIK}/CO{AD}.shader','w').write(SAB%dict(AD=AD,PR=PR,RT=RT,Q=Q,CB=CB,TX=tx,YER=YER,DUR=DUR,LMB=LMB,ON=on,F=f,GP=GP))
G0=GOL%dict(C='[_Cull]',EK='',V='',F='')
yaz('Nesne','nesne','uTon ("Ton", Color) = (1,1,1,1) _Isi ("Vurgu", Float) = 0 _Cull ("Yuz", Float) = 2','float4 uTon; float _Isi;',GP=G0,sonek='cikti.rgb+=cikti.rgb*_Isi; ')
yaz('Tabak','tabak','uTon ("Cay isigi", Color) = (1,1,1,1) uTab ("metal, isik", Vector) = (0,0,0,0) tTabak ("Ust", 2D) = "white" {}','float4 uTon; float4 uTab;','tTabak',GP=G0,DUR='Cull Back',) 
yaz('Panel','panel','uTon ("Ton", Color) = (1,1,1,1) uPan ("olcek, boy, ahsap, kayma", Vector) = (0.42,5,0,0) uP1 ("Zemin", Vector) = (1,1,1,1) uP2 ("Motif", Vector) = (1,1,1,1) uP3 ("Motif 2", Vector) = (1,1,1,1) tDesen ("Desen", 2D) = "black" {}','float4 uTon; float4 uPan; float4 uP1; float4 uP2; float4 uP3;','tDesen',DUR='Cull Back')
yaz('Bez','bez','uTon ("Ton", Color) = (1,1,1,1) uBez ("tekrar, en", Vector) = (3.4,18,0,0) tBez ("Bez", 2D) = "white" {}','float4 uTon; float4 uBez;','tBez',Q='AlphaTest',RT='TransparentCutout',DUR='Cull Back')
yaz('Arka','arka','uTon ("Ton", Color) = (1,1,1,1) uUv ("uv", Vector) = (1,1,0,0) tArka ("Resim", 2D) = "gray" {}','float4 uTon; float4 uUv;','tArka',DUR='Cull Back')
SY='Blend One OneMinusSrcAlpha ZWrite Off Cull [_Cull]'
yaz('Cam','cam','uTon ("Ton", Color) = (1,1,1,1) uCam ("on, buz, bezeme, kazima", Vector) = (1,0,0,0) tBezeme ("Bezeme", 2D) = "black" {} _Cull ("Yuz", Float) = 2','float4 uTon; float4 uCam;','tBezeme',RT='Transparent',Q='Transparent',DUR=SY,say=True)
KAT=' '.join(f'uKat{i} ("Kat {i}", Vector) = (0,0,0,0)' for i in range(6))
CO='uTon ("Ton", Color) = (1,1,1,1) uCayT ("-, kat, ust", Vector) = (0,0,-9,0) uYuk ("yukari, 1/olcek", Vector) = (0,1,0,1) uMrk ("merkez", Vector) = (0,0,0,0) uDal ("dalga, yaricap, kopuk", Vector) = (0,0.6,1,0) uSin0 ("Sinir 0-3", Vector) = (-9,9,9,9) uSin1 ("Sinir 4-7", Vector) = (9,9,9,9) '+KAT
CC=' '.join('float4 '+a+';' for a in ('uTon uKat0 uKat1 uKat2 uKat3 uKat4 uKat5 uSin0 uSin1 uYuk uMrk uDal uCayT').split())
# Cayin golgesi: ust seviyenin uzerinde kalan noktalar yuzeye (ve yuzeyin yaricapina) indirilir; parca atma (clip) yok.
CG=GOL%dict(C='Off',EK='',V='',F='')
CG=CG.replace('float3 w=Yer(i);','float3 w=Yer(i); float3 yk=normalize(uYuk.xyz), q=(w-uMrk.xyz)*uYuk.w; float a=dot(q,yk); float3 r=q-yk*a; r*=a>uCayT.z?min(1.0,uDal.y/max(length(r),1e-3)):1.0; w=uMrk.xyz+(yk*min(a,uCayT.z)+r)/max(uYuk.w,1e-4);'); assert 'yk*min' in CG
yaz('Cay','cay',CO+' _Cull ("Yuz", Float) = 2',CC,RT='Transparent',Q='Transparent',DUR=SY,say=True,GP=CG)
yaz('CayUst','cayust',CO+' _Cull ("Yuz", Float) = 1',CC,RT='Transparent',Q='Transparent',DUR=SY,say=True)
# iPhone guvencesi: uretilen hicbir golgelendiricide dizi, dongu ya da discard olmasin
for f in os.listdir(CIK):
    if f.startswith('CO') and f.endswith(('.shader','.hlsl')):
        t=re.sub(r'//[^\n]*','',open(f'{CIK}/{f}').read()); assert not re.search(r'\b(for|while)\s*\(',t), f+': dongu var'; assert not re.search(r'float[234]?\s+\w+\[',t), f+': dizi var'
        if f!='COBez.shader': assert not re.search(r'\b(discard|clip)\b',t), f+': parca atma var'
print(sorted(os.listdir(CIK)))
