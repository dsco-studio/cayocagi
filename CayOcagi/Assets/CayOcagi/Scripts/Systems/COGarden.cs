using UnityEngine;

namespace CayOcagi
{
    // Bahce canliligi: on ipteki lambalar ayri katmanda hafifce sallanip parildar, ara sira 1-2 yaprak
    // yavasca suzulur. Arka plana (masa sprite'i) baglidir; ana sayfada ve oyunda gorunur.
    // Lamba konumlari tools/art/lamps.py ciktisi (arka plan pikseli, 1080x1920; arka planlar on ip olmadan uretilir).
    public class COGarden : MonoBehaviour
    {
        // x, y (piksel), r (piksel), parlaklik
        static readonly Vector4[] Lamps =
        {
            new Vector4(25.0f, 162.1f, 22.84f, 0.73f),
            new Vector4(102.4f, 172.1f, 21.59f, 0.65f),
            new Vector4(174.2f, 182.2f, 24.16f, 0.81f),
            new Vector4(286.0f, 208.3f, 29.11f, 0.92f),
            new Vector4(346.2f, 209.6f, 21.56f, 0.76f),
            new Vector4(405.9f, 219.5f, 19.44f, 0.61f),
            new Vector4(500.1f, 223.0f, 22.10f, 0.75f),
            new Vector4(584.9f, 214.0f, 16.16f, 0.84f),
            new Vector4(656.9f, 221.8f, 21.82f, 0.91f),
            new Vector4(713.6f, 203.7f, 24.38f, 0.69f),
            new Vector4(792.7f, 196.0f, 21.25f, 0.73f),
            new Vector4(889.7f, 193.0f, 21.12f, 0.67f),
            new Vector4(967.4f, 164.6f, 21.39f, 0.73f),
            new Vector4(1036.9f, 151.6f, 23.76f, 0.85f),
        };
        const float PPU = 100f, RRef = 24f;
        static bool OldTable => COCollection.TableSprite != "bg_garden";

        SpriteRenderer[] lamps;
        Vector3[] basePos;
        float[] phase, speed, flickT, flick;
        Transform leafRoot;
        float leafTimer = 3f;
        int leaves;

        public static COGarden Create(Transform bg)
        {
            var g = new GameObject("BahceCanliligi").AddComponent<COGarden>();
            g.transform.SetParent(bg, false);
            g.Build();
            return g;
        }

        void Build()
        {
            var spr = COArt.Get("fx_lamp");
            int n = Lamps.Length;
            lamps = new SpriteRenderer[n];
            basePos = new Vector3[n];
            phase = new float[n]; speed = new float[n]; flickT = new float[n]; flick = new float[n];
            for (int i = 0; i < n; i++)
            {
                var L = Lamps[i];
                var sr = new GameObject("Lamba" + i).AddComponent<SpriteRenderer>();
                sr.transform.SetParent(transform, false);
                sr.sharedMaterial = COArt.SpriteMat;
                sr.sprite = spr;
                sr.sortingOrder = -99;
                basePos[i] = new Vector3((L.x - 540f) / PPU, (960f - L.y) / PPU, 0);
                sr.transform.localPosition = basePos[i];
                sr.transform.localScale = Vector3.one * (L.z / RRef);
                lamps[i] = sr;
                phase[i] = Random.Range(0f, 6.28f);
                speed[i] = Random.Range(1.1f, 2.3f);
                flickT[i] = Random.Range(2f, 12f);
            }
            leafRoot = new GameObject("Yapraklar").transform;
            leafRoot.SetParent(transform, false);
        }

        void Update()
        {
            float t = Time.unscaledTime;
            float dt = Time.unscaledDeltaTime;
            // ip ruzgarda yavasca sallanir: ortadaki lambalar daha cok, uclar az (ip uclari sabit)
            float wind = Mathf.Sin(t * 0.55f) * 0.6f + Mathf.Sin(t * 0.23f + 1.3f) * 0.4f;
            if (COSave.reduceMotion) wind = 0f;          // hareketi azalt: lambalar sabit, yaprak yok
            for (int i = 0; i < lamps.Length; i++)
            {
                float u = Lamps[i].x / 1080f;
                float sag = Mathf.Sin(u * Mathf.PI);
                var p = basePos[i];
                p.x += wind * 0.045f * sag;
                p.y += Mathf.Abs(wind) * -0.012f * sag + Mathf.Sin(t * 0.9f + u * 4f) * 0.008f;
                lamps[i].transform.localPosition = p;
                // parilti: yavas nefes + ara sira kisa titreme
                flickT[i] -= dt;
                if (flickT[i] <= 0f) { flickT[i] = Random.Range(4f, 14f); flick[i] = 1f; }
                flick[i] = Mathf.Max(0f, flick[i] - dt * 5f);
                float k = 0.86f + 0.14f * Mathf.Sin(t * speed[i] + phase[i]) - 0.25f * flick[i] * Mathf.Abs(Mathf.Sin(t * 40f));
                // v2.0: yeni varsayilan masa (bg_garden) kendi fenerleriyle cizildi; eski ip lambalari yalniz eski masalarda
                lamps[i].color = new Color(1f, 1f, 1f, OldTable ? Mathf.Clamp01(Lamps[i].w * k) : 0f);
            }
            // yapraklar: 6-12 sn'de bir, en fazla 2 tane
            leafTimer -= dt;
            if (leafTimer <= 0f)
            {
                leafTimer = Random.Range(6f, 12f);
                if (leaves < 2 && !COSave.reduceMotion) StartCoroutine(Leaf());
            }
        }

        System.Collections.IEnumerator Leaf()
        {
            leaves++;
            var sr = new GameObject("Yaprak").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(leafRoot, false);
            sr.sharedMaterial = COArt.SpriteMat;
            sr.sprite = COArt.Get(Random.value < 0.5f ? "fx_leaf1" : "fx_leaf2");
            sr.sortingOrder = -60;                         // masanin ustunde, bardak ve tabaklarin altinda
            // arka plan koordinati (birim, olcek oncesi): ust kenardan masaya dogru
            float x0 = Random.Range(-4.2f, 4.2f);
            float y0 = 9.9f, y1 = Random.Range(-1.5f, 1.2f);    // masa kenari ~ y=2.7 (1920*0.36)
            float dur = Random.Range(9f, 13f);
            float sway = Random.Range(0.5f, 0.9f) * (Random.value < 0.5f ? -1 : 1);
            float drift = Random.Range(-1.2f, 1.2f);
            float spin = Random.Range(0.7f, 1.3f);
            float sc = Random.Range(1.0f, 1.35f);          // v1.2: daha buyuk (kucukken leke gibi duruyordu)
            float t = 0f;
            while (t < dur && sr != null)
            {
                t += Time.unscaledDeltaTime;
                float u = t / dur;
                float x = x0 + drift * u + Mathf.Sin(t * spin * 1.3f) * sway;
                float y = Mathf.Lerp(y0, y1, u);
                sr.transform.localPosition = new Vector3(x, y, 0);
                // sallanirken yan doner (yaprak sallanmasi): x olcegi kosinusle
                float flip = Mathf.Cos(t * spin * 1.3f);
                sr.transform.localScale = new Vector3(sc * (0.35f + 0.65f * Mathf.Abs(flip)), sc, 1f);
                sr.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * spin * 1.3f) * 35f + 20f * u);
                float a = Mathf.Clamp01(u / 0.08f) * Mathf.Clamp01((1f - u) / 0.15f) * 0.9f;
                sr.color = new Color(1f, 1f, 1f, a);
                yield return null;
            }
            if (sr != null) Destroy(sr.gameObject);
            leaves--;
        }
    }
}
