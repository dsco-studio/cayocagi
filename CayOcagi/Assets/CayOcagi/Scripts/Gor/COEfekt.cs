using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // 3.0 parcaciklari: tek dinamik orgu, atlas Resources/Doku/parca (tools/art3/parca.py). Hareketi Azalt acikken yari yariya.
    public class COEfekt : MonoBehaviour
    {
        public static COEfekt I;
        public enum Goz { Nokta, Halka, Kabarcik, Damla, Tel, Pirilti, Buhar, Yaprak, Kup, Toz, Konfeti, Nota, Kalp, Cizgi, Yildiz, Isik }
        struct P { public Vector3 p, v; public float t, omur, boy, boy2, aci, don, yer, sur, sal; public Color c; public byte goz; public bool uzan; }
        readonly List<P> l = new List<P>(600); Mesh m; Camera cam;
        readonly List<Vector3> v1 = new List<Vector3>(); readonly List<Color32> c1 = new List<Color32>(); readonly List<Vector2> u1 = new List<Vector2>(); readonly List<int> i1 = new List<int>();
        const int Cok = 800;

        public static void Kur(Transform ust, Camera k)
        {
            var g = new GameObject("Efekt3"); g.transform.SetParent(ust, false); I = g.AddComponent<COEfekt>(); I.cam = k; I.m = new Mesh { name = "Parca" }; I.m.MarkDynamic(); g.AddComponent<MeshFilter>().sharedMesh = I.m;
            var mal = new Material(COModel.Golgelendirici("COEfekt")) { renderQueue = 3100 }; mal.SetTexture("_Atlas", COModel.Doku("parca")); var r = g.AddComponent<MeshRenderer>(); COModel.Ayar(r, mal, false); r.receiveShadows = false; r.sortingOrder = 700;
        }
        public static float R(float a, float b) => Random.Range(a, b);
        static bool Az => COSave.reduceMotion;
        public static void Temizle() { if (I != null) I.l.Clear(); }
        public static void At(Vector3 p, Vector3 v, Goz g, float boy, float boy2, float omur, Color c, float yer = 0, float don = 0, float sur = 0, float sal = 0, bool uzan = false, float aci = -999)
        {
            if (I == null || I.l.Count >= Cok) return; I.l.Add(new P { p = p, v = v, goz = (byte)g, boy = boy, boy2 = boy2, omur = omur, c = c, yer = yer, don = don, sur = sur, sal = sal, uzan = uzan, aci = aci > -900 ? aci : don != 0 ? R(0, 360) : 0 });
        }
        // yumusak buhar bulutu
        public static void Buhar(Vector3 p, int n, float en, float boy, float guc = 1) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) At(p + new Vector3(R(-en, en) * .5f, R(-.05f, .1f), R(-.1f, .1f)), new Vector3(R(-.18f, .18f), R(.7f, 1.3f) * guc, 0), Goz.Buhar, boy * R(.6f, .9f), boy * R(1.7f, 2.4f), R(1.0f, 1.8f), new Color(1, .985f, .95f, .30f * guc), 0, R(-22, 22), .5f); }
        // ince buhar teli
        public static void Tel(Vector3 p, float boy, float omur = 1.8f, float opak = .30f) => At(p + new Vector3(R(-.06f, .06f), 0, 0), new Vector3(R(-.05f, .09f), R(.42f, .70f), 0), Goz.Tel, boy * R(.7f, 1f), boy * R(2.1f, 2.9f), omur * R(.85f, 1.2f), new Color(1, .985f, .95f, opak), 0, 0, .12f, .25f, false, Random.value < .5f ? R(-10, 10) : 180 + R(-10, 10));
        public static void Pirilti(Vector3 p, Color c, int n, float yay) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) { float a = R(0, 6.283f), h = R(1.1f, 2.8f); var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0); At(p + d * R(0, yay * .4f), (d + Vector3.up * .4f) * h, Goz.Pirilti, R(.30f, .55f), .02f, R(.45f, .85f), Color.Lerp(c, Color.white, .55f), .22f, R(-160, 160), 2.2f); } }
        public static void Sicra(Vector3 p, Color c, int n, float o) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) { float a = R(25, 155) * Mathf.Deg2Rad, h = R(1.0f, 2.1f) * o; At(p + new Vector3(R(-.08f, .08f) * o, .02f, 0), new Vector3(Mathf.Cos(a) * h, Mathf.Sin(a) * h, R(-.3f, .1f)), Goz.Damla, R(.09f, .15f) * o, .04f * o, R(.24f, .40f), Color.Lerp(c, Color.white, .15f), .85f, 0, .4f, 0, true); } }
        public static void Kabarcik(Vector3 p, float en, Color c, int n) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) At(p + new Vector3(R(-en, en) * .5f, R(-.25f, .1f), -.1f), new Vector3(R(-.1f, .1f), R(.45f, .95f), 0), Goz.Kabarcik, R(.10f, .18f), R(.15f, .26f), R(.4f, .8f), Color.Lerp(c, Color.white, .6f), 0, 0, 1); }
        public static void Kalp(Vector3 p, int n, float o) { if (Az) n = 1; for (int i = 0; i < n; i++) At(p + new Vector3(R(-.4f, .4f), R(0, .3f), 0) * o, new Vector3(R(-.3f, .3f), R(.8f, 1.4f), 0) * o, Goz.Kalp, .20f * o, R(.34f, .50f) * o, R(.8f, 1.3f), COColors.Hex("E8455A"), 0, 0, .6f, .8f, false, R(-14, 14)); }
        public static void Nota(Vector3 p, float o) => At(p, new Vector3(R(-.35f, .35f), R(.55f, .9f), 0) * o, Goz.Nota, .22f * o, .42f * o, R(1.2f, 1.8f), new Color(1, .93f, .75f, .95f), 0, 0, .4f, 1.1f, false, R(-16, 16));
        public static void Seker(Vector3 p, int n, float o) { for (int i = 0; i < n; i++) { float a = R(55, 125) * Mathf.Deg2Rad, h = R(2.6f, 4.0f) * o; At(p, new Vector3(Mathf.Cos(a) * h, Mathf.Sin(a) * h, -.4f), Goz.Kup, .34f * o, .30f * o, R(.6f, .9f), Color.white, .75f, R(-300, 300), .2f); } }
        static readonly Color[] KR = { COColors.Hex("C8341C"), COColors.Hex("F5C542"), COColors.Hex("4FA86A"), COColors.Hex("F58FB0"), COColors.Hex("F7EEDC"), COColors.Hex("2F7BE6") };
        public static void Konfeti(Vector3 p, float en, int n) { if (Az) n = Mathf.Max(8, n / 4); for (int i = 0; i < n; i++) { float a = R(60, 120) * Mathf.Deg2Rad, h = R(8.5f, 16f); At(p + new Vector3(R(-en, en) * .5f, R(-.3f, .3f), 0), new Vector3(Mathf.Cos(a) * h * .6f, Mathf.Sin(a) * h, 0), i % 7 == 0 ? Goz.Yaprak : i % 9 == 0 ? Goz.Yildiz : Goz.Konfeti, R(.26f, .44f), .24f, R(1.7f, 2.8f), i % 7 == 0 ? Color.white : KR[Random.Range(0, KR.Length)], .85f, R(-460, 460), 1.1f); } }
        public static void Isik(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Isik, boy * .6f, boy, omur, c);
        public static void Halka(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Halka, boy * .3f, boy, omur, c);

        void LateUpdate()
        {
            float dt = Mathf.Min(COTime.Dt, .05f); v1.Clear(); c1.Clear(); u1.Clear(); i1.Clear();
            for (int i = l.Count - 1; i >= 0; i--)
            {
                var p = l[i]; p.t += dt; if (p.t >= p.omur) { l[i] = l[l.Count - 1]; l.RemoveAt(l.Count - 1); continue; }
                float k = p.t / p.omur; if (p.yer != 0) p.v += new Vector3(0, -12, 0) * dt * p.yer; if (p.sur > 0) p.v *= Mathf.Max(0, 1 - p.sur * dt); p.p += p.v * dt; if (p.sal > 0) p.p.x += Mathf.Sin(p.t * 3.1f + i * 1.7f) * p.sal * dt; p.aci += p.don * dt; l[i] = p;
                bool isik = p.goz == (byte)Goz.Isik || p.goz == (byte)Goz.Halka; float b = Mathf.Lerp(p.boy, p.boy2, isik ? 1 - (1 - k) * (1 - k) : k); var c = p.c; c.a *= isik ? 1 - k : Mathf.Clamp01((1 - k) * (p.goz == (byte)Goz.Tel || p.goz == (byte)Goz.Buhar ? 1.6f : 3)) * Mathf.Clamp01(k * (p.goz == (byte)Goz.Tel || p.goz == (byte)Goz.Buhar ? 5 : 14) + .05f);
                Vector3 x, y; if (p.uzan && p.v.sqrMagnitude > .01f) { y = new Vector3(p.v.x, p.v.y, 0).normalized; x = new Vector3(y.y, -y.x, 0) * .72f; y *= 1 + Mathf.Min(p.v.magnitude * .14f, .9f); } else { float a = p.aci * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a); x = new Vector3(cs, sn, 0); y = new Vector3(-sn, cs, 0); if (p.goz == (byte)Goz.Konfeti) y *= Mathf.Abs(Mathf.Cos(p.t * 8 + i)) * .85f + .15f; if (p.goz == (byte)Goz.Tel) y *= 1.7f; }
                x *= b * .5f; y *= b * .5f; int o = v1.Count; v1.Add(p.p - x - y); v1.Add(p.p + x - y); v1.Add(p.p + x + y); v1.Add(p.p - x + y); Color32 q = c; c1.Add(q); c1.Add(q); c1.Add(q); c1.Add(q);
                float ux = (p.goz % 4) / 4f, uy = 1 - (p.goz / 4 + 1) / 4f; const float e = .004f, w = .25f - 2 * e; u1.Add(new Vector2(ux + e, uy + e)); u1.Add(new Vector2(ux + e + w, uy + e)); u1.Add(new Vector2(ux + e + w, uy + e + w)); u1.Add(new Vector2(ux + e, uy + e + w)); i1.Add(o); i1.Add(o + 3); i1.Add(o + 2); i1.Add(o); i1.Add(o + 2); i1.Add(o + 1);
            }
            m.Clear(true); if (v1.Count > 0) { m.SetVertices(v1); m.SetColors(c1); m.SetUVs(0, u1); m.SetTriangles(i1, 0, false); } m.bounds = new Bounds(Vector3.zero, Vector3.one * 200);
        }
    }
}
