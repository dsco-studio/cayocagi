using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CayOcagi
{
    // 3.0: Modeller tools/art3/*.py ciktisi (Resources/Model/*.bytes, PVM1). Uc nokta duzeni dogrudan GPU'ya yuklenir.
    public static class COModel
    {
        static readonly Dictionary<string, Mesh> cep = new Dictionary<string, Mesh>();
        static readonly VertexAttributeDescriptor[] duzen =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
        };
        public static Mesh Al(string ad)
        {
            if (cep.TryGetValue(ad, out var m) && m != null) return m;
            var ta = Resources.Load<TextAsset>("Model/" + ad); if (ta == null) { Debug.LogError("COModel yok: " + ad); return cep[ad] = null; }
            var b = ta.bytes; int n = BitConverter.ToInt32(b, 4), t = BitConverter.ToInt32(b, 8); const int bas = 12, adim = 24; bool kisa = n < 65535; int ib = t * (kisa ? 2 : 4); const MeshUpdateFlags F = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
            m = new Mesh { name = ad }; m.SetVertexBufferParams(n, duzen); m.SetVertexBufferData(b, bas, 0, n * adim, 0, F); m.SetIndexBufferParams(t, kisa ? IndexFormat.UInt16 : IndexFormat.UInt32); m.SetIndexBufferData(b, bas + n * adim, 0, ib, F);
            Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int i = 0; i < n; i++) { int o = bas + i * adim; var p = new Vector3(BitConverter.ToSingle(b, o), BitConverter.ToSingle(b, o + 4), BitConverter.ToSingle(b, o + 8)); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); }
            var sm = new SubMeshDescriptor(0, t) { bounds = new Bounds((lo + hi) / 2, hi - lo + Vector3.one * .3f), firstVertex = 0, vertexCount = n }; m.subMeshCount = 1; m.SetSubMesh(0, sm, F); m.bounds = sm.bounds; m.UploadMeshData(true); Resources.UnloadAsset(ta); return cep[ad] = m;
        }

        static readonly Dictionary<string, Material> mal = new Dictionary<string, Material>(); static Shader golg;
        public static Shader Golgelendirici(string ad) { var s = Resources.Load<Shader>("Shader/" + ad); if (s == null) Debug.LogError("Shader yok: " + ad); return s; }
        public static readonly int iTon = Shader.PropertyToID("uTon"), iIsi = Shader.PropertyToID("_Isi"), iCull = Shader.PropertyToID("_Cull");
        // ayni gorunum = ayni malzeme (SRP toplu cizim)
        public static Material Malzeme(Color ton, float isi = 0)
        {
            string k = ColorUtility.ToHtmlStringRGB(ton) + "|" + isi.ToString("0.00"); if (mal.TryGetValue(k, out var m) && m != null) return m; return mal[k] = Ozel(ton, isi);
        }
        public static Material Ozel(Color ton, float isi = 0) { if (golg == null) golg = Golgelendirici("CONesne"); var m = new Material(golg) { enableInstancing = true }; m.SetColor(iTon, ton); m.SetFloat(iIsi, isi); return m; }
        public static Texture2D Doku(string ad) { var t = Resources.Load<Texture2D>("Doku/" + ad); if (t == null) Debug.LogError("Doku yok: " + ad); return t; }

        public static MeshRenderer Koy(Transform ust, string model, Vector3 yer, float aci = 0, float olcek = 1, Material m = null, bool golge = true) => KoyDon(ust, model, yer, Quaternion.Euler(0, aci, 0), olcek, m, golge);
        public static MeshRenderer KoyDon(Transform ust, string model, Vector3 yer, Quaternion don, float olcek = 1, Material m = null, bool golge = true)
        {
            var g = new GameObject(model); var t = g.transform; t.SetParent(ust, false); t.localPosition = yer; t.localRotation = don; t.localScale = Vector3.one * olcek; g.AddComponent<MeshFilter>().sharedMesh = Al(model); var r = g.AddComponent<MeshRenderer>(); Ayar(r, m != null ? m : Malzeme(Color.white), golge); return r;
        }
        public static void Ayar(MeshRenderer r, Material m, bool golge) { r.sharedMaterial = m; r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveShadows = true; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; }
        public static Color H(string h) => COColors.Hex(h);
    }
}
