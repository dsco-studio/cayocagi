using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Hafif, havuzlu sprite parcaciklari: buhar, kivilcim, konfeti, kabarcik.
    public class COFx : MonoBehaviour
    {
        public static COFx I { get; private set; }

        class P
        {
            public SpriteRenderer sr;
            public Vector3 vel;
            public float life, age, size0, size1, spin, gravity, drag;
            public Color c0, c1;
            public bool active;
        }

        readonly List<P> pool = new List<P>();
        Sprite soft, sparkle, px, steam;

        public static void Create(Transform parent)
        {
            var go = new GameObject("Efektler");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<COFx>();
            I.soft = COArt.Get("fx_soft");
            I.sparkle = COArt.Get("fx_sparkle");
            I.px = COArt.Px;
            I.steam = COArt.Get("fx_steam");
        }

        P Spawn(Sprite s, int order)
        {
            P p = null;
            foreach (var x in pool) if (!x.active) { p = x; break; }
            if (p == null)
            {
                var go = new GameObject("p");
                go.transform.SetParent(transform, false);
                p = new P { sr = go.AddComponent<SpriteRenderer>() };
                pool.Add(p);
            }
            p.active = true;
            p.age = 0f;
            p.sr.gameObject.SetActive(true);
            p.sr.sprite = s;
            p.sr.sortingOrder = order;
            p.sr.transform.rotation = Quaternion.identity;
            return p;
        }

        // Tamamlanan bardaktan yukselen cay buhari
        public void SteamPuff(Vector3 pos, float width, int count = 7, float strength = 1f)
        {
            for (int i = 0; i < count; i++)
            {
                var p = Spawn(soft, 700);
                p.sr.transform.position = pos + new Vector3(Random.Range(-width, width) * 0.5f, Random.Range(-0.05f, 0.1f), 0);
                p.vel = new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(0.6f, 1.1f) * strength, 0);
                p.life = Random.Range(1.2f, 2.0f);
                p.size0 = Random.Range(0.35f, 0.55f);
                p.size1 = p.size0 * Random.Range(2.0f, 2.8f);
                p.c0 = new Color(1, 1, 1, 0.32f * strength);
                p.c1 = new Color(1, 1, 1, 0f);
                p.spin = 0; p.gravity = 0; p.drag = 0.6f;
            }
        }

        // Tek bir ince buhar teli (tamam bardaklar icin surekli)
        public void SteamWisp(Vector3 pos, float width)
        {
            var p = Spawn(soft, 690);
            p.sr.transform.position = pos + new Vector3(Random.Range(-width, width) * 0.4f, 0, 0);
            p.vel = new Vector3(Random.Range(-0.08f, 0.08f), Random.Range(0.35f, 0.6f), 0);
            p.life = Random.Range(1.6f, 2.4f);
            p.size0 = Random.Range(0.18f, 0.28f);
            p.size1 = p.size0 * 3f;
            p.c0 = new Color(1, 1, 1, 0.16f);
            p.c1 = new Color(1, 1, 1, 0f);
            p.spin = 0; p.gravity = 0; p.drag = 0.3f;
        }

        public void Sparkles(Vector3 pos, Color tint, int count = 10, float radius = 0.6f)
        {
            for (int i = 0; i < count; i++)
            {
                var p = Spawn(sparkle, 720);
                float a = Random.Range(0f, Mathf.PI * 2f);
                float sp = Random.Range(1.2f, 3.0f);
                p.sr.transform.position = pos + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * Random.Range(0f, radius * 0.4f);
                p.vel = new Vector3(Mathf.Cos(a), Mathf.Sin(a) + 0.4f, 0) * sp;
                p.life = Random.Range(0.45f, 0.8f);
                p.size0 = Random.Range(0.18f, 0.32f);
                p.size1 = 0f;
                p.c0 = Color.Lerp(tint, Color.white, 0.55f);
                p.c1 = new Color(tint.r, tint.g, tint.b, 0f);
                p.spin = Random.Range(-360f, 360f); p.gravity = -2.5f; p.drag = 2.2f;
            }
        }

        // dokme sirasinda akintinin dustugu yerde kucuk sicrama damlalari
        public void Splash(Vector3 pos, Color tint, int count = 3, float scale = 1f)
        {
            for (int i = 0; i < count; i++)
            {
                var p = Spawn(soft, 390);
                p.sr.transform.position = pos + new Vector3(Random.Range(-0.08f, 0.08f) * scale, 0.02f, 0);
                float a = Random.Range(25f, 155f) * Mathf.Deg2Rad;
                float sp = Random.Range(0.9f, 1.8f) * scale;
                p.vel = new Vector3(Mathf.Cos(a) * sp, Mathf.Sin(a) * sp, 0);
                p.life = Random.Range(0.22f, 0.36f);
                p.size0 = Random.Range(0.05f, 0.09f) * scale;
                p.size1 = p.size0 * 0.5f;
                p.c0 = Color.Lerp(tint, Color.white, 0.25f); p.c0.a = 1f;
                p.c1 = new Color(tint.r, tint.g, tint.b, 0f);
                p.spin = 0; p.gravity = -9f; p.drag = 0.5f;
            }
        }

        public void Bubbles(Vector3 pos, float width, Color tint, int count = 8)
        {
            for (int i = 0; i < count; i++)
            {
                var p = Spawn(soft, 260);
                p.sr.transform.position = pos + new Vector3(Random.Range(-width, width) * 0.5f, Random.Range(-0.2f, 0.1f), 0);
                p.vel = new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(0.5f, 1.0f), 0);
                p.life = Random.Range(0.4f, 0.7f);
                p.size0 = Random.Range(0.08f, 0.14f);
                p.size1 = p.size0 * 1.4f;
                p.c0 = Color.Lerp(tint, Color.white, 0.7f); p.c0.a = 0.85f;
                p.c1 = new Color(1, 1, 1, 0f);
                p.spin = 0; p.gravity = 0; p.drag = 1f;
            }
        }

        public void Confetti(Vector3 center, float width, int count = 70)
        {
            if (COSave.reduceMotion) count = Mathf.Max(8, count / 4);     // hareketi azalt: az ve sakin
            Color[] cols = { Liquid.ColorOf(Liquid.Tavsan), Liquid.ColorOf(Liquid.Acik), Liquid.ColorOf(Liquid.Adacayi),
                             Liquid.ColorOf(Liquid.Elma), COColors.Cream, Liquid.ColorOf(Liquid.Mavi) };
            for (int i = 0; i < count; i++)
            {
                var p = Spawn(px, 800);
                p.sr.transform.position = center + new Vector3(Random.Range(-width, width) * 0.5f, Random.Range(-0.3f, 0.3f), 0);
                float a = Random.Range(60f, 120f) * Mathf.Deg2Rad;
                float sp = Random.Range(6f, 11f);
                p.vel = new Vector3(Mathf.Cos(a) * sp * 0.6f, Mathf.Sin(a) * sp, 0);
                p.life = Random.Range(1.6f, 2.6f);
                p.size0 = p.size1 = Random.Range(0.10f, 0.17f);
                var c = cols[Random.Range(0, cols.Length)];
                p.c0 = c; p.c1 = new Color(c.r, c.g, c.b, 0f);
                p.spin = Random.Range(-720f, 720f); p.gravity = -9f; p.drag = 1.1f;
                p.sr.transform.localScale = new Vector3(1f, 0.55f, 1f);
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            foreach (var p in pool)
            {
                if (!p.active) continue;
                p.age += dt;
                if (p.age >= p.life)
                {
                    p.active = false;
                    p.sr.gameObject.SetActive(false);
                    p.sr.transform.localScale = Vector3.one;
                    continue;
                }
                float t = p.age / p.life;
                p.vel.y += p.gravity * dt;
                p.vel *= 1f / (1f + p.drag * dt);
                var tr = p.sr.transform;
                tr.position += p.vel * dt;
                if (p.spin != 0) tr.Rotate(0, 0, p.spin * dt);
                float s = Mathf.Lerp(p.size0, p.size1, t);
                // px sprite 8 piksel = 0.08 birim; digerleri 128 piksel = 1.28 birim
                float baseSize = p.sr.sprite == px ? 0.08f : 1.28f;
                var ls = tr.localScale;
                float aspect = ls.x != 0 ? ls.y / ls.x : 1f;
                float k = s / baseSize;
                tr.localScale = new Vector3(k, k * (p.sr.sprite == px ? 0.55f : 1f), 1f);
                p.sr.color = Color.Lerp(p.c0, p.c1, t * t);
            }
        }
    }
}
