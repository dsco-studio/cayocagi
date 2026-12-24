using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Dokulen cay: egik bardagin agzindan hedefin yuzeyine inen, akarken titresen ince sutun. Yol oyun duzleminde (z = 0) tanimlanir,
    // bas tarafi one alinmis bardagin derinligine izdusurulur; boylece akinti hem dudaktan cikar hem agzin icine girer.
    public class COAkinti : MonoBehaviour
    {
        const int N = 9, S = 16; Mesh m; readonly Vector3[] v = new Vector3[N * (S + 1)], n = new Vector3[N * (S + 1)]; Material mal; MeshRenderer r; static int[] tri; static Color32[] ren; static List<Vector4> ek;
        public static COAkinti Yap(Transform ust, Color c)
        {
            var g = new GameObject("Akinti"); g.transform.SetParent(ust, false); var a = g.AddComponent<COAkinti>(); a.m = new Mesh { name = "Akinti" }; a.m.MarkDynamic();
            if (tri == null)
            {
                var t = new List<int>(); for (int j = 0; j < S; j++) for (int i = 0; i < N; i++) { int p = j * N + i, q = j * N + (i + 1) % N; t.Add(p); t.Add(q + N); t.Add(p + N); t.Add(p); t.Add(q); t.Add(q + N); } tri = t.ToArray(); ren = new Color32[N * (S + 1)]; ek = new List<Vector4>(); for (int i = 0; i < ren.Length; i++) { ren[i] = new Color32(255, 255, 255, 255); ek.Add(new Vector4(1, 0, .92f, 16 / 255f)); }
            }
            a.mal = COModel.Ozel(c); a.m.vertices = a.v; a.m.normals = a.n; a.m.colors32 = ren; a.m.SetUVs(0, ek); a.m.triangles = tri; g.AddComponent<MeshFilter>().sharedMesh = a.m; a.r = g.AddComponent<MeshRenderer>(); COModel.Ayar(a.r, a.mal, false); a.r.enabled = false; return a;
        }
        void OnDestroy() { if (m != null) Destroy(m); if (mal != null) Destroy(mal); }

        // a: dudagin oyun duzlemindeki izdusumu, b: cay yuzeyi (z = 0), kal: yaricap, bas..son: akintinin gorunen araligi (0 dudak, 1 yuzey)
        public void Ayar(Vector3 a, Vector3 b, float kal, float bas, float son)
        {
            bool g = kal > .002f && son > bas + .01f; r.enabled = g; if (!g) return; var D = CODunya.I; float zaman = COTime.T; Vector3 onceki = default;
            for (int j = 0; j <= S; j++)
            {
                float t = Mathf.Lerp(bas, son, j / (float)S), q = 1 - (1 - t) * (1 - t); float z = CODunya.OnZ * (1 - Mathf.SmoothStep(0, 1, t / .26f)); var p = D.IzdusB(new Vector3(Mathf.Lerp(a.x, b.x, q), Mathf.Lerp(a.y, b.y, t), 0), z); var son_ = p; var yon = j == 0 ? Vector3.down : (p - onceki).normalized; onceki = son_;
                var x = Vector3.Cross(yon, Vector3.forward).normalized; if (x.sqrMagnitude < .1f) x = Vector3.right; var y = Vector3.Cross(yon, x); float uc = Mathf.Min(1, Mathf.Min((t - bas) * 14 + (bas <= .001f ? 1 : .25f), (son - t) * 14 + (son >= .999f ? 1 : .15f))); float yr = kal * (1.20f - .50f * t) * (1 + .10f * Mathf.Sin(t * 21 - zaman * 27) + .05f * Mathf.Sin(t * 47 - zaman * 41)) * uc;
                for (int i = 0; i < N; i++) { float w = i * 6.2831853f / N; var k = x * Mathf.Cos(w) + y * Mathf.Sin(w); v[j * N + i] = p + k * yr; n[j * N + i] = k; }
            }
            m.vertices = v; m.normals = n; m.bounds = new Bounds((a + b) * .5f, Vector3.one * 30);
        }
    }
}
