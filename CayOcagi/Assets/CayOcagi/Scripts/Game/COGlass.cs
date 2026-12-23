using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CayOcagi
{
    // Bir cay bardaginin gorunumu: cam, tabak, maskeli sivi katmanlari, bugu, buhar.
    // Sprite olculeri (yerel birim, olcek 1): bardak 2.2 x 4.4, merkez pivot.
    public class COGlass : MonoBehaviour
    {
        public struct LayerVis
        {
            public Color c;
            public float h;        // 0..1 birim yuksekligi
            public bool hidden;
            public float steam;    // 0..1 bugu ortusu
            public int sym;        // renk korlugu simgesi (sivi kimligi), 0 = yok
        }

        // bardak.png icinde sivi alani (yerel birim)
        // glass.png (440x880, 200 PPU) geometrisinden: kalin taban ustu ile agzin %90'i
        public const float LiquidBottom = -1.76f;
        public const float LiquidTop = 1.612f;
        public static float UnitH => (LiquidTop - LiquidBottom) / CORules.Cap;
        public static readonly Vector2 LipRight = new Vector2(0.98f, 2.0f);
        public const float RimY = 2.02f;
        public const float ArtPPU = 200f;

        // bardak profili (art2.py kubik spline'indan 65 ornek): yukseklik orani -> yaricap orani
        static readonly float[] Prof = { 0.6200f, 0.6450f, 0.6695f, 0.6925f, 0.7131f, 0.7308f, 0.7454f, 0.7572f, 0.7661f, 0.7723f, 0.7759f, 0.7769f, 0.7755f, 0.7717f, 0.7656f, 0.7573f, 0.7472f, 0.7354f, 0.7223f, 0.7081f, 0.6931f, 0.6776f, 0.6619f, 0.6462f, 0.6309f, 0.6163f, 0.6025f, 0.5900f, 0.5789f, 0.5696f, 0.5623f, 0.5573f, 0.5550f, 0.5555f, 0.5586f, 0.5643f, 0.5721f, 0.5821f, 0.5938f, 0.6072f, 0.6220f, 0.6381f, 0.6551f, 0.6728f, 0.6912f, 0.7099f, 0.7287f, 0.7475f, 0.7660f, 0.7840f, 0.8014f, 0.8178f, 0.8334f, 0.8482f, 0.8623f, 0.8756f, 0.8882f, 0.9002f, 0.9116f, 0.9225f, 0.9328f, 0.9427f, 0.9522f, 0.9613f, 0.9700f };

        // bardak yerel y'sindeki ic (sivi) yaricapi, birim
        public static float InnerRadius(float localY)
        {
            float ypx = 440f - localY * 200f;
            float t = Mathf.Clamp01((852f - ypx) / 816f) * (Prof.Length - 1);
            int i = Mathf.Min(Prof.Length - 2, Mathf.FloorToInt(t));
            float r = Mathf.Lerp(Prof[i], Prof[i + 1], t - i);
            return (r * 200f - 16f) / 200f;
        }
        const float LayerWidth = 6f;
        bool tilted;

        public int Index;
        public Vector3 Home;          // dunya konumu (tabak uzerinde)
        public float Scale = 1f;
        public bool Done { get; private set; }
        public int Busy;              // devam eden animasyon sayisi
        public bool Selected { get; private set; }

        SpriteRenderer glassSr, shadeSr, saucerSr, shadowSr, innerSr;
        readonly List<SpriteRenderer> mists = new List<SpriteRenderer>();
        SpriteMask mask;
        SortingGroup group;
        Transform body, liquidRoot, saucer, lidRoot;
        SpriteRenderer lidSr, knobSr, knobSym, knobRing;
        TextMesh knobNum;                              // v1.2 demlenen bardak: kalan hamle
        public int LidKey { get; private set; }     // 0 = kapak yok / acik
        bool demlendi;                              // acilan kapak demlenme kapagi mi (sesi ayri)
        readonly List<SpriteRenderer> layers = new List<SpriteRenderer>();
        readonly List<SpriteRenderer> edges = new List<SpriteRenderer>();
        SpriteRenderer surfaceSr;
        readonly List<SpriteRenderer> steams = new List<SpriteRenderer>();
        readonly List<SpriteRenderer> symbols = new List<SpriteRenderer>();   // renk korlugu simgeleri
        int sortBase;
        float wispTimer;
        float liftAmount;             // 0..1 secim kaldirma
        Coroutine liftCo;
        static readonly Color HiddenTint = new Color(0.56f, 0.60f, 0.66f, 1f);   // v1.2: daha acik, buharli gri-mavi

        public static COGlass Create(Transform parent, int index)
        {
            var go = new GameObject("Bardak" + index);
            go.transform.SetParent(parent, false);
            var g = go.AddComponent<COGlass>();
            g.Index = index;
            g.Build();
            return g;
        }

        void Build()
        {
            // tabak ayri durur: bardak kalkinca tabak yerinde kalir
            saucer = new GameObject("Tabak").transform;
            saucer.SetParent(transform.parent, false);
            shadowSr = MakeSr(saucer, "Golge", COArt.Get("fx_soft"), new Color(0, 0, 0, 0.18f));
            shadowSr.transform.localPosition = new Vector3(0, -0.1f, 0);
            shadowSr.transform.localScale = new Vector3(2.2f, 0.45f, 1f);
            saucerSr = MakeSr(saucer, "TabakGorsel", COArt.Get(COCollection.SaucerSprite, 0, null, ArtPPU), Color.white);

            // her bardak kendi siralama grubunda: maske yalnizca kendi sivisini keser
            group = gameObject.AddComponent<SortingGroup>();

            body = new GameObject("Govde").transform;
            body.SetParent(transform, false);

            mask = new GameObject("Maske").AddComponent<SpriteMask>();
            mask.transform.SetParent(body, false);
            mask.sprite = COArt.Get("glass_mask", 0, null, ArtPPU);
            mask.alphaCutoff = 0.5f;
            mask.isCustomRangeActive = true;

            // v1.2: bos bardagin ici masanin rengini almasin diye cok hafif acik bir ic isik (maskesiz, sivinin altinda)
            innerSr = MakeSr(body, "IcIsik", COArt.Get("glass_mask", 0, null, ArtPPU), new Color(1f, 0.97f, 0.90f, 0.05f));   // v2.0: 0.24 dogrusal renk uzayinda sutlu gosteriyordu

            liquidRoot = new GameObject("Sivi").transform;
            liquidRoot.SetParent(body, false);
            liquidRoot.localPosition = new Vector3(0, LiquidBottom, 0);

            for (int i = 0; i < CORules.Cap + 2; i++)
            {
                var l = MakeSr(liquidRoot, "Katman" + i, COArt.LiquidBand, Color.white);
                l.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                layers.Add(l);
                var e = MakeSr(liquidRoot, "Kenar" + i, COArt.Px, Color.white);
                e.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                edges.Add(e);
                // not: maske icindeki yari saydam sprite'lar opak ciziliyor; bugu maskesiz ve dar
                var s = MakeSr(liquidRoot, "Bugu" + i, COArt.Icon("question"), Color.white);
                steams.Add(s);
                // v1.2: buğulu katmanin ustunde yavasca gezinen yumusak bugu (maskesiz, dar)
                var mi = MakeSr(liquidRoot, "Sis" + i, COArt.Get("fx_soft"), Color.white);
                mi.enabled = false;
                mists.Add(mi);
                var sym = MakeSr(liquidRoot, "Simge" + i, COArt.Icon("sym1"), Color.white);
                sym.enabled = false;
                symbols.Add(sym);
            }
            // not: maske icindeki sprite'larda saydamlik yok sayiliyor; elips maskesiz cizilir
            surfaceSr = MakeSr(liquidRoot, "Yuzey", COArt.Circle, Color.white);
            shadeSr = MakeSr(liquidRoot, "Golgelendirme", COArt.LiquidShade, Color.white);
            shadeSr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            shadeSr.transform.localPosition = Vector3.zero;

            glassSr = MakeSr(body, "Cam", COArt.Get(COCollection.GlassSprite, 0, null, ArtPPU), Color.white);

            // kapak (kapakli bardak): pirinc kubbe + anahtar renkte boncuk (+ renk korlugu simgesi)
            lidRoot = new GameObject("Kapak").transform;
            lidRoot.SetParent(body, false);
            lidRoot.localPosition = new Vector3(0, RimY, 0);
            lidSr = MakeSr(lidRoot, "KapakGorsel", COArt.Get("lid", 0, new Vector2(0.5f, 0.1527f), ArtPPU)   /* v2.0: yapay zeka kapagi 440x262, agiz cizgisi alttan 40px */, Color.white);
            // boncuk: krem halka uzerinde buyuk renkli cam boncuk (anahtar renk pirincten ayrissin)
            knobRing = MakeSr(lidRoot, "BoncukHalka", COArt.Circle, COColors.Cream);
            knobRing.transform.localPosition = new Vector3(0, 0.85f, 0);   // v2.0: yeni kapagin yuvasi
            knobRing.transform.localScale = Vector3.one * (0.60f / COArt.Circle.bounds.size.x);
            knobSr = MakeSr(lidRoot, "Boncuk", COArt.Get("lid_knob"), Color.white);
            knobSr.transform.localPosition = new Vector3(0, 0.85f, 0);
            knobSr.transform.localScale = Vector3.one * 0.50f;
            knobSym = MakeSr(knobSr.transform, "Simge", COArt.Icon("sym1"), Color.white);
            knobSym.transform.localScale = Vector3.one * 0.5f;
            var numGo = new GameObject("Sayac");
            numGo.transform.SetParent(lidRoot, false);
            numGo.transform.localPosition = new Vector3(0, 0.86f, 0);
            knobNum = numGo.AddComponent<TextMesh>();
            knobNum.font = COArt.BoldFont;
            numGo.GetComponent<MeshRenderer>().sharedMaterial = COArt.BoldFont.material;
            knobNum.fontSize = 96;
            knobNum.characterSize = 0.042f;
            knobNum.anchor = TextAnchor.MiddleCenter;
            knobNum.alignment = TextAlignment.Center;
            knobNum.color = new Color(0.25f, 0.12f, 0.04f);
            knobNum.text = "";
            lidRoot.gameObject.SetActive(false);
            SetSort(10 + Index * 10);
        }

        // ---------------- kapak ----------------

        public void SetLid(int key, bool animateOpen)
        {
            int was = LidKey;
            LidKey = key;
            if (key != 0)
            {
                StopCoroutine(nameof(OpenLidRoutine));
                lidRoot.gameObject.SetActive(true);
                lidRoot.localPosition = new Vector3(0, RimY, 0);
                lidRoot.localRotation = Quaternion.identity;
                lidRoot.localScale = Vector3.one;
                lidSr.color = Color.white;
                knobRing.color = COColors.Cream;
                if (CORules.IsTimer(key))
                {
                    // demlenen bardak: altin boncuk uzerinde kalan hamle sayisi
                    knobSr.color = new Color(1f, 0.86f, 0.45f);
                    knobSym.enabled = false;
                    knobNum.gameObject.SetActive(true);
                    knobNum.text = (key - CORules.Timer).ToString();
                    return;
                }
                knobNum.gameObject.SetActive(false);
                knobSr.color = Liquid.ColorOf(key);
                knobSym.enabled = COSave.colorblind;
                knobSym.sprite = COArt.Icon("sym" + key);
                knobSym.color = new Color(1, 1, 1, 0.9f);
                return;
            }
            demlendi = CORules.IsTimer(was);
            if (was != 0 && animateOpen && gameObject.activeInHierarchy) StartCoroutine(nameof(OpenLidRoutine));
            else lidRoot.gameObject.SetActive(false);
        }

        // kapak acilir: hafif sicrar, donerek kalkar ve soner
        // sayac bir azaldi: sayi guncellenir, boncuk kisa bir zipler
        public void TickTimer(int key)
        {
            if (!lidRoot.gameObject.activeSelf) return;
            LidKey = key;
            knobNum.text = (key - CORules.Timer).ToString();
            if (gameObject.activeInHierarchy && !COSave.reduceMotion) StartCoroutine(COAnim.Punch(knobSr.transform, 0.25f, 0.25f));
        }

        IEnumerator OpenLidRoutine()
        {
            COAudio.Play(demlendi ? "sfx_kettle" : "sfx_lid", 0.85f, 0.03f);
            COHaptics.Play(COHaptics.Kind.Medium);
            if (COFx.I != null)
            {
                COFx.I.Sparkles(RimWorld + Vector3.up * 0.2f * Scale, COColors.Gold, 14, 0.9f);
                COFx.I.SteamPuff(RimWorld, WidthWorld * 0.6f, 6, 0.9f);
            }
            var kc = knobSr.color;
            yield return COAnim.Run(0.55f, t =>
            {
                float up = t < 0.2f ? COAnim.OutCubic(t / 0.2f) * 0.25f : 0.25f + COAnim.InCubic((t - 0.2f) / 0.8f) * 1.6f;
                lidRoot.localPosition = new Vector3(0.5f * COAnim.InCubic(t), RimY + up, 0);
                lidRoot.localRotation = Quaternion.Euler(0, 0, -28f * COAnim.InCubic(t));
                float a = 1f - Mathf.Clamp01((t - 0.45f) / 0.55f);
                lidSr.color = new Color(1, 1, 1, a);
                knobRing.color = COColors.A(COColors.Cream, a);
                knobSr.color = new Color(kc.r, kc.g, kc.b, a);
                knobSym.color = new Color(1, 1, 1, 0.9f * a);
            });
            lidRoot.gameObject.SetActive(false);
        }

        // kilitli bardaga dokunulunca kapak sallanir
        public IEnumerator LidWiggle()
        {
            if (LidKey == 0) yield break;
            yield return COAnim.Run(0.4f, t =>
            {
                float a = Mathf.Sin(t * Mathf.PI * 4f) * (1f - t) * 7f;
                lidRoot.localRotation = Quaternion.Euler(0, 0, a);
                lidRoot.localPosition = new Vector3(0, RimY + Mathf.Abs(Mathf.Sin(t * Mathf.PI * 4f)) * 0.06f * (1f - t), 0);
            });
            lidRoot.localRotation = Quaternion.identity;
            lidRoot.localPosition = new Vector3(0, RimY, 0);
        }

        // koleksiyondan secilen bardak/tabak
        public void ApplySkin()
        {
            glassSr.sprite = COArt.Get(COCollection.GlassSprite, 0, null, ArtPPU);
            saucerSr.sprite = COArt.Get(COCollection.SaucerSprite, 0, null, ArtPPU);
        }

        static SpriteRenderer MakeSr(Transform parent, string name, Sprite s, Color c)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sharedMaterial = COArt.SpriteMat;
            sr.sprite = s;
            sr.color = c;
            return sr;
        }

        public void SetSort(int b)
        {
            sortBase = b;
            group.sortingOrder = b;
            mask.backSortingOrder = 0;
            mask.frontSortingOrder = 4;
            foreach (var l in layers) l.sortingOrder = 1;
            foreach (var e in edges) e.sortingOrder = 2;
            surfaceSr.sortingOrder = 3;
            foreach (var s in steams) s.sortingOrder = 3;
            foreach (var m in mists) m.sortingOrder = 3;
            innerSr.sortingOrder = 0;
            foreach (var s in symbols) s.sortingOrder = 4;
            shadeSr.sortingOrder = 3;
            glassSr.sortingOrder = 5;
            lidSr.sortingOrder = 6;
            knobRing.sortingOrder = 7;
            knobSr.sortingOrder = 8;
            knobSym.sortingOrder = 9;
            if (knobNum != null) knobNum.GetComponent<MeshRenderer>().sortingOrder = 9;
            // tabak her zaman bardaklarin altinda (sabit sira)
            saucerSr.sortingOrder = -20;
            shadowSr.sortingOrder = -21;
        }

        public void BringToFront(bool front) => SetSort(front ? 400 : 10 + Index * 10);

        public void Place(Vector3 home, float scale)
        {
            Home = home;
            Scale = scale;
            transform.position = home + Vector3.up * liftAmount * 0.38f * scale;
            transform.localScale = Vector3.one * scale;
            transform.rotation = Quaternion.identity;
            saucer.position = home + new Vector3(0, -2.13f * scale, 0);
            saucer.localScale = Vector3.one * scale * 0.82f;
        }

        public Transform SaucerTransform => saucer;

        public void SetVisible(bool v)
        {
            gameObject.SetActive(v);
            saucer.gameObject.SetActive(v);
        }

        void OnDestroy()
        {
            if (saucer != null) Destroy(saucer.gameObject);
        }

        // ---------------- gorunum ----------------

        int[] shown = new int[0];

        public void Render(IList<int> units)
        {
            shown = new int[units.Count];
            units.CopyTo(shown, 0);
            var vis = new List<LayerVis>(units.Count);
            foreach (var u in units)
                vis.Add(new LayerVis { c = Liquid.ColorOf(u), h = 1f, hidden = CORules.IsHidden(u), steam = CORules.IsHidden(u) ? 1f : 0f, sym = CORules.Col(u) });
            RenderVis(vis);
        }

        public void RenderVis(List<LayerVis> vis)
        {
            float uh = UnitH;
            float y = 0f;
            int n = Mathf.Min(vis.Count, layers.Count);
            int topIdx = -1;
            for (int i = 0; i < n; i++) if (vis[i].h > 0.001f) topIdx = i;
            Color topColor = Color.clear;
            for (int i = 0; i < layers.Count; i++)
            {
                var l = layers[i];
                var e = edges[i];
                var s = steams[i];
                if (i >= n || vis[i].h <= 0.001f)
                {
                    l.enabled = e.enabled = s.enabled = false;
                    symbols[i].enabled = false;
                    mists[i].enabled = false;
                    continue;
                }
                float h = vis[i].h * uh;
                Color c = vis[i].hidden ? Color.Lerp(vis[i].c, HiddenTint, vis[i].steam) : vis[i].c;
                // dik: katman kendi yuksekliginde; egik: esit alanli yatay seviyeler (dunya hizali)
                float ly0 = y, ly1 = y + h, cxl = 0f, r;
                if (tilted && rotPoly != null)
                {
                    ly0 = LevelForArea(rotPoly, UprightArea(y));
                    ly1 = LevelForArea(rotPoly, UprightArea(y + h));
                    if (SpanAt(rotPoly, (ly0 + ly1) * 0.5f, out float xa, out float xb)) { cxl = (xa + xb) * 0.5f; r = (xb - xa) * 0.5f + 0.6f; }
                    else r = 2.2f;
                }
                else r = InnerRadius(LiquidBottom + y + h * 0.5f);
                float lh = Mathf.Max(0.001f, ly1 - ly0);
                l.enabled = true;
                l.color = c;
                l.transform.localPosition = new Vector3(cxl, (ly0 + ly1) * 0.5f, 0);
                l.transform.localScale = new Vector3(Mathf.Max(r, 0.05f), (lh + 0.004f) * COArt.BandW / COArt.BandSpan, 1f);
                bool top = i == topIdx;
                if (top) topColor = c;
                // katmanlar arasi ince koyu cizgi (en ustte yerine yuzey elipsi cizilir)
                if (!top)
                {
                    const float eh = 0.022f;
                    e.enabled = true;
                    var hc = Color.Lerp(c, Color.black, 0.25f);
                    hc.a = 1f;
                    e.color = hc;
                    e.transform.localPosition = new Vector3(cxl, ly1 - eh * 0.5f, 0);
                    e.transform.localScale = new Vector3(LayerWidth / 0.08f, eh / 0.08f, 1f);
                }
                else e.enabled = false;
                // gizli katman: koyu gri zemin + soru isareti (buharla birlikte kaybolur)
                if (vis[i].steam > 0.01f)
                {
                    s.enabled = true;
                    float pulse = 0.82f + 0.12f * Mathf.Sin(Time.time * 2.4f + i + Index);
                    s.transform.localPosition = new Vector3(cxl, (ly0 + ly1) * 0.5f, 0);
                    float sz = Mathf.Min(0.42f, lh / 1.28f * 0.9f);
                    s.transform.localScale = new Vector3(sz, sz, 1f);
                    s.color = new Color(1, 1, 1, pulse * vis[i].steam);
                    // sis: katman genisliginde, yavasca saga sola kayan beyazimsi bulut
                    var mi = mists[i];
                    mi.enabled = true;
                    float drift = COSave.reduceMotion ? 0f : Mathf.Sin(Time.time * 0.7f + i * 1.7f + Index) * 0.12f;
                    var mb = mi.sprite.bounds.size;
                    mi.transform.localPosition = new Vector3(cxl + drift, (ly0 + ly1) * 0.5f, 0);
                    mi.transform.localScale = new Vector3(r * 1.5f / Mathf.Max(0.01f, mb.x), lh * 1.1f / Mathf.Max(0.01f, mb.y), 1f);
                    mi.color = new Color(1f, 1f, 1f, 0.38f * vis[i].steam);
                }
                else { s.enabled = false; mists[i].enabled = false; }
                // renk korlugu modu: her cayin kendine ozgu simgesi (gizli katmanda gosterilmez)
                var sy = symbols[i];
                bool sugar = vis[i].sym == Liquid.Seker;
                if ((COSave.colorblind || sugar) && vis[i].steam <= 0.01f && vis[i].sym > 0)
                {
                    sy.enabled = true;
                    sy.sprite = sugar ? COArt.Icon("sugar") : COArt.Icon("sym" + vis[i].sym);
                    float lum = vis[i].c.r * 0.3f + vis[i].c.g * 0.59f + vis[i].c.b * 0.11f;
                    sy.color = sugar ? Color.white : lum > 0.62f ? new Color(0.22f, 0.12f, 0.06f, 0.75f) : new Color(1f, 1f, 1f, 0.88f);
                    float ss = sugar ? Mathf.Min(0.66f, lh * 0.86f) / 1.92f : Mathf.Min(0.46f, lh * 0.55f) / 1.28f;
                    sy.transform.localPosition = new Vector3(cxl, (ly0 + ly1) * 0.5f, 0);
                    sy.transform.localScale = new Vector3(ss, ss, 1f);
                }
                else sy.enabled = false;
                y += h;
            }
            // sivi yuzeyi: hafif yukaridan bakilan acik renkli elips
            if (topIdx >= 0 && !tilted && y > 0.05f)
            {
                float rt = InnerRadius(LiquidBottom + y);
                float sh = Mathf.Clamp(rt * 0.13f, 0.06f, 0.13f);
                surfaceSr.enabled = true;
                var sc = Color.Lerp(topColor, Color.white, 0.24f);
                sc.a = 1f;
                surfaceSr.color = sc;
                float d = surfaceSr.sprite.bounds.size.x;
                surfaceSr.transform.localPosition = new Vector3(0, y, 0);
                surfaceSr.transform.localScale = new Vector3(rt * 2f / d, sh * 2f / d, 1f);
            }
            else surfaceSr.enabled = false;
            shadeSr.enabled = false;
        }

        // ---------------- secim / kaldirma ----------------

        public void SetSelected(bool sel)
        {
            if (Selected == sel) return;
            Selected = sel;
            if (liftCo != null) StopCoroutine(liftCo);
            liftCo = StartCoroutine(LiftTo(sel ? 1f : 0f));
        }

        IEnumerator LiftTo(float target)
        {
            float from = liftAmount;
            float dur = target > from ? 0.16f : 0.14f;
            yield return COAnim.Run(dur, t =>
            {
                liftAmount = Mathf.LerpUnclamped(from, target, target > from ? COAnim.OutBack(t, 2.2f) : COAnim.OutCubic(t));
                if (Busy == 0) transform.position = Home + Vector3.up * liftAmount * 0.38f * Scale;
            });
            liftCo = null;
        }

        public void ClearLift()
        {
            if (liftCo != null) StopCoroutine(liftCo);
            liftCo = null;
            Selected = false;
            liftAmount = 0f;
        }

        public Vector3 LiftedPos => Home + Vector3.up * liftAmount * 0.38f * Scale;

        // ---------------- yardimci dunya noktalari ----------------

        public Vector3 RimWorld => Home + new Vector3(0, RimY * Scale, 0);
        public Vector3 SurfaceWorld(int unitCount) => Home + new Vector3(0, (LiquidBottom + unitCount * UnitH) * Scale, 0);
        public float WidthWorld => 2.0f * Scale;

        // dokme sirasinda sivi duz kalsin: sivi koku bardaga ters doner ve bardagin
        // en alcak ic noktasina yerlesir; yatay kesit genisledigi icin yukseklik kisalir.
        // dokme sirasinda sivi yatay kalir: sivi koku dunyaya hizalanir (bardak merkezinde),
        // her katmanin seviyesi dik bardaktaki alaniyla esit alan kaplayacak sekilde hesaplanir.
        public void SetTilt(float angleDeg)
        {
            transform.rotation = Quaternion.Euler(0, 0, angleDeg);
            tilted = Mathf.Abs(angleDeg) > 2f;
            if (!tilted)
            {
                liquidRoot.localRotation = Quaternion.identity;
                liquidRoot.localPosition = new Vector3(0, LiquidBottom, 0);
                return;
            }
            liquidRoot.localPosition = Vector3.zero;
            liquidRoot.localRotation = Quaternion.Euler(0, 0, -angleDeg);
            var ip = InteriorPoly;
            if (rotPoly == null || rotPoly.Length != ip.Length) rotPoly = new Vector2[ip.Length];
            float a = angleDeg * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
            for (int i = 0; i < ip.Length; i++)
                rotPoly[i] = new Vector2(ip[i].x * ca - ip[i].y * sa, ip[i].x * sa + ip[i].y * ca);
        }

        // ---------------- alan hesaplari (egik sivi) ----------------

        Vector2[] rotPoly;
        static Vector2[] interior;
        static readonly List<Vector2> clipBuf = new List<Vector2>(128);

        // bardak ic hacminin yerel kesiti (taban ustunden agiza kadar)
        static Vector2[] InteriorPoly
        {
            get
            {
                if (interior != null) return interior;
                const int n = 32;
                float y0 = LiquidBottom, y1 = RimY - 0.04f;
                interior = new Vector2[n * 2];
                for (int i = 0; i < n; i++)
                {
                    float y = Mathf.Lerp(y0, y1, i / (n - 1f));
                    float r = InnerRadius(y);
                    interior[i] = new Vector2(r, y);                    // sag, alttan uste
                    interior[2 * n - 1 - i] = new Vector2(-r, y);       // sol, ustten alta
                }
                return interior;
            }
        }

        // poligonun y <= level kismmin alani
        static float AreaBelow(Vector2[] poly, float level)
        {
            clipBuf.Clear();
            int n = poly.Length;
            for (int i = 0; i < n; i++)
            {
                Vector2 p = poly[i], q = poly[(i + 1) % n];
                bool pin = p.y <= level, qin = q.y <= level;
                if (pin) clipBuf.Add(p);
                if (pin != qin)
                {
                    float t = (level - p.y) / (q.y - p.y);
                    clipBuf.Add(new Vector2(p.x + (q.x - p.x) * t, level));
                }
            }
            float area = 0f;
            for (int i = 0; i < clipBuf.Count; i++)
            {
                var p = clipBuf[i];
                var q = clipBuf[(i + 1) % clipBuf.Count];
                area += p.x * q.y - q.x * p.y;
            }
            return Mathf.Abs(area) * 0.5f;
        }

        static float LevelForArea(Vector2[] poly, float target)
        {
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var p in poly) { lo = Mathf.Min(lo, p.y); hi = Mathf.Max(hi, p.y); }
            for (int k = 0; k < 22; k++)
            {
                float mid = (lo + hi) * 0.5f;
                if (AreaBelow(poly, mid) < target) lo = mid; else hi = mid;
            }
            return (lo + hi) * 0.5f;
        }

        // yatay cizginin poligonu kestigi aralik
        static bool SpanAt(Vector2[] poly, float y, out float xmin, out float xmax)
        {
            xmin = float.MaxValue; xmax = float.MinValue;
            int n = poly.Length;
            for (int i = 0; i < n; i++)
            {
                Vector2 p = poly[i], q = poly[(i + 1) % n];
                if ((p.y <= y) == (q.y <= y)) continue;
                float t = (y - p.y) / (q.y - p.y);
                float x = p.x + (q.x - p.x) * t;
                xmin = Mathf.Min(xmin, x); xmax = Mathf.Max(xmax, x);
            }
            return xmax > xmin;
        }

        // dik bardakta tabandan h yuksekligine kadar sivi alani
        public static float UprightArea(float h) => AreaBelow(InteriorPoly, LiquidBottom + h);

        static Vector2[] angleBuf;

        // sivinin agiz kenarina ulastigi egim (derece, isaretsiz). Dokerken bardak bu aciya yatar,
        // sivi azaldikca daha cok egilir. area: kalan sivinin dik bardaktaki alani.
        public static float PourAngle(float area)
        {
            var ip = InteriorPoly;
            if (angleBuf == null) angleBuf = new Vector2[ip.Length];
            var lip = new Vector2(InnerRadius(RimY - 0.04f), RimY - 0.04f);
            float lo = 15f, hi = 130f;
            for (int k = 0; k < 16; k++)
            {
                float mid = (lo + hi) * 0.5f;
                float a = -mid * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a);   // saga dokme
                for (int i = 0; i < ip.Length; i++)
                    angleBuf[i] = new Vector2(ip[i].x * ca - ip[i].y * sa, ip[i].x * sa + ip[i].y * ca);
                float lipY = lip.x * sa + lip.y * ca;
                float level = LevelForArea(angleBuf, area);
                if (level < lipY) lo = mid; else hi = mid;
            }
            return (lo + hi) * 0.5f;
        }

        public Vector3 LipWorld(bool right)
        {
            var lip = new Vector3(right ? LipRight.x : -LipRight.x, LipRight.y, 0);
            return transform.TransformPoint(lip);
        }

        // ---------------- tamamlanma ----------------

        public void SetDone(bool done, bool animate)
        {
            if (Done == done) return;
            Done = done;
            if (done && animate) StartCoroutine(DoneAnim());
        }

        IEnumerator DoneAnim()
        {
            var b = body;
            yield return COAnim.Run(0.32f, t =>
            {
                float s = 1f + 0.09f * Mathf.Sin(t * Mathf.PI) * (1f - t * 0.4f);
                b.localScale = new Vector3(1f / Mathf.Sqrt(s), s, 1f);
            });
            b.localScale = Vector3.one;
        }

        void Update()
        {
            // bugulu katmanlar hafifce dalgalansin
            if (Busy == 0 && shown.Length > 0)
            {
                bool hid = false;
                foreach (var u in shown) if (CORules.IsHidden(u)) { hid = true; break; }
                if (hid) Render((int[])shown.Clone());
            }
            if (Done && Busy == 0 && COFx.I != null)
            {
                wispTimer -= Time.deltaTime;
                if (wispTimer <= 0f)
                {
                    wispTimer = Random.Range(0.35f, 0.7f);
                    COFx.I.SteamWisp(RimWorld + Vector3.up * 0.05f * Scale, WidthWorld * 0.6f);
                }
            }
        }

        // bugu dalgalanmasi icin: gizli katman varsa her kare yeniden ciz
        public bool HasSteam
        {
            get
            {
                foreach (var s in steams) if (s.enabled) return true;
                return false;
            }
        }

        public IEnumerator Shake()
        {
            Vector3 p = transform.position;
            yield return COAnim.Run(0.28f, t =>
            {
                float off = Mathf.Sin(t * Mathf.PI * 6f) * 0.08f * Scale * (1f - t);
                transform.position = p + new Vector3(off, 0, 0);
            });
            transform.position = p;
        }
    }
}
