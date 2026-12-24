using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // 3.0: gercek cam cay bardagi. Dis cam + ic hacim (cay) ayri orguler; cayin katmanlari golgelendiricide dunya yukseklik cizgileriyle kesilir,
    // boylece bardak egilince cay yatay kalir, tasinirken calkalanir. Olculer (yerel birim, olcek 1): bardak 1.94 x 4.1, merkez ortada.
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

        public const float LiquidBottom = -1.76f;
        public const float LiquidTop = 1.612f;
        public static float UnitH => (LiquidTop - LiquidBottom) / CORules.Cap;
        public static readonly Vector2 LipRight = new Vector2(0.95f, 2.0f);
        public const float RimY = 2.02f;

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

        public int Index;
        public Vector3 Home;          // dunya konumu (tabak uzerinde)
        public float Scale = 1f;
        public bool Done { get; private set; }
        public bool Servis;           // musteriye gitti: rafta gorunmez, hamle disi
        public int Busy;              // devam eden animasyon sayisi
        public bool Selected { get; private set; }

        Transform body, isaret, saucer, lidRoot, kasik;
        MeshRenderer arkaR, yuzR, onR, tabanR, camR, agizR, tabakR, boncukR;
        Material cayArka, cayOn, tabakM, boncukM;
        SpriteRenderer knobSym, boncukZ; TextMesh knobNum;      // demlenen bardak: kalan hamle
        readonly List<SpriteRenderer> soru = new List<SpriteRenderer>(), symbols = new List<SpriteRenderer>(); readonly List<Transform> kupler = new List<Transform>();
        public int LidKey { get; private set; }        // 0 = kapak yok / acik
        bool demlendi;                                  // acilan kapak demlenme kapagi mi (sesi ayri)
        int sortBase; float wispTimer, liftAmount, egim, egimX; bool tilted; Coroutine liftCo;
        static readonly int iSin0 = Shader.PropertyToID("uSin0"), iSin1 = Shader.PropertyToID("uSin1"), iYuk = Shader.PropertyToID("uYuk"), iMrk = Shader.PropertyToID("uMrk"), iDal = Shader.PropertyToID("uDal"), iCayT = Shader.PropertyToID("uCayT"), iCam = Shader.PropertyToID("uCam"), iTab = Shader.PropertyToID("uTab"), iTon = Shader.PropertyToID("uTon");
        static readonly int[] iKat = { Shader.PropertyToID("uKat0"), Shader.PropertyToID("uKat1"), Shader.PropertyToID("uKat2"), Shader.PropertyToID("uKat3"), Shader.PropertyToID("uKat4"), Shader.PropertyToID("uKat5") };

        // ---------------- ortak malzemeler (cam turu ve tabak koleksiyondan) ----------------
        static Material mArka, mOn, mTaban, mSade, mSadeArka; static string mTur, tTur; static Texture2D tabakD; static bool tabakMetal;
        static Material CamYap(bool on) { var m = new Material(COModel.Golgelendirici("COCam")) { renderQueue = 3000 }; m.SetFloat(COModel.iCull, on ? 2 : 1); m.SetVector(iCam, new Vector4(on ? 1 : 0, 0, 0, 0)); m.SetTexture("tBezeme", COModel.Doku("bezeme")); return m; }
        public static Material CamMalzeme(bool on, bool sade) { if (mSade == null) { mSade = CamYap(true); mSadeArka = CamYap(false); } if (sade) return on ? mSade : mSadeArka; Turler(); return on ? mOn : mArka; }
        static void Turler()
        {
            if (mOn == null) { mOn = CamYap(true); mArka = CamYap(false); mTaban = CamYap(true); }
            string g = COCollection.GlassSprite, t = COCollection.SaucerSprite;
            if (g != mTur) { mTur = g; float buz = g == "glass_frost" ? 1 : 0, bz = g == "glass_gold" || g == "glass_etched" ? 1 : 0, kz = g == "glass_etched" ? 1 : 0; mOn.SetVector(iCam, new Vector4(1, buz, bz, kz)); mArka.SetVector(iCam, new Vector4(0, buz, bz, kz)); }
            if (t != tTur || tabakD == null) { tTur = t; tabakMetal = t == "saucer_silver"; tabakD = COModel.Doku(t == "saucer_navy" ? "tabak_navy" : t == "saucer_iznik" ? "tabak_iznik" : t == "saucer_silver" ? "tabak_silver" : "tabak"); }
        }

        public static COGlass Create(Transform parent, int index)
        {
            var go = new GameObject("Bardak" + index); go.transform.SetParent(parent, false); var g = go.AddComponent<COGlass>(); g.Index = index; g.Build(); return g;
        }

        void Build()
        {
            Turler();
            // tabak ayri durur: bardak kalkinca tabak rafta kalir
            saucer = new GameObject("Tabak").transform; saucer.SetParent(transform.parent, false); tabakM = new Material(COModel.Golgelendirici("COTabak")); tabakR = COModel.Koy(saucer, "tabak", Vector3.zero, 0, 1, tabakM);
            body = new GameObject("Govde").transform; body.SetParent(transform, false);
            cayArka = new Material(COModel.Golgelendirici("COCayUst")) { renderQueue = 3000 }; cayArka.SetFloat(COModel.iCull, 1); cayOn = new Material(COModel.Golgelendirici("COCay")) { renderQueue = 3000 }; cayOn.SetFloat(COModel.iCull, 2);
            arkaR = COModel.Koy(body, "bardak_dis", Vector3.zero, 0, 1, mArka, false); yuzR = COModel.Koy(body, "bardak_ic", Vector3.zero, 0, 1, cayArka, false); onR = COModel.Koy(body, "bardak_ic", Vector3.zero, 0, 1, cayOn, true); tabanR = COModel.Koy(body, "bardak_taban", Vector3.zero, 0, 1, mTaban, false); camR = COModel.Koy(body, "bardak_dis", Vector3.zero, 0, 1, mOn, false); agizR = COModel.Koy(body, "bardak_agiz", Vector3.zero, 0, 1, null, false);
            isaret = new GameObject("Isaretler").transform; isaret.SetParent(body, false);
            for (int i = 0; i < CORules.Cap + 2; i++) { soru.Add(MakeSr(isaret, "Soru" + i, COArt.Icon("question"))); symbols.Add(MakeSr(isaret, "Simge" + i, COArt.Icon("sym1"))); }
            // kapak: pirinc kubbe + anahtar renkte cam boncuk (+ renk korlugu simgesi / kalan hamle)
            lidRoot = new GameObject("Kapak").transform; lidRoot.SetParent(body, false); lidRoot.localPosition = new Vector3(0, RimY, 0); var kb = COModel.Koy(lidRoot, "kapak", Vector3.zero); kb.transform.localScale = new Vector3(1, .80f, 1); boncukM = COModel.Ozel(Color.white); boncukR = COModel.Koy(lidRoot, "boncuk", new Vector3(0, .36f, -.90f), 0, 1, boncukM); boncukR.transform.localScale = BoncukBoy; boncukZ = MakeSr(lidRoot, "BoncukZemin", COArt.Circle); boncukZ.enabled = true; boncukZ.color = COColors.Hex("FFF3DA"); boncukZ.transform.localPosition = new Vector3(0, .36f, -1.0f); boncukZ.transform.localScale = Vector3.one * (1.02f / COArt.Circle.bounds.size.x);     // renk, kapagin on yuzundeki dugmede: ustteki rafa ya da beze girmez
            knobSym = MakeSr(lidRoot, "Simge", COArt.Icon("sym1")); knobSym.transform.localPosition = new Vector3(0, .36f, -1.14f); knobSym.transform.localScale = Vector3.one * .33f;
            var numGo = new GameObject("Sayac"); numGo.transform.SetParent(lidRoot, false); numGo.transform.localPosition = new Vector3(0, .37f, -1.14f); knobNum = numGo.AddComponent<TextMesh>(); knobNum.font = COArt.BoldFont; numGo.GetComponent<MeshRenderer>().sharedMaterial = COArt.BoldFont.material; knobNum.fontSize = 96; knobNum.characterSize = 0.056f; knobNum.anchor = TextAnchor.MiddleCenter; knobNum.alignment = TextAlignment.Center; knobNum.color = new Color(0.25f, 0.12f, 0.04f); knobNum.text = "";
            lidRoot.gameObject.SetActive(false); SetSort(10 + Index * 10); ApplySkin();
        }
        static readonly Vector3 BoncukBoy = new Vector3(1.50f, 1.50f, .72f);
        static SpriteRenderer MakeSr(Transform parent, string name, Sprite s) { var go = new GameObject(name); go.transform.SetParent(parent, false); var sr = go.AddComponent<SpriteRenderer>(); sr.sharedMaterial = COArt.SpriteMat; sr.sprite = s; sr.enabled = false; return sr; }

        // ---------------- kapak ----------------
        public void SetLid(int key, bool animateOpen)
        {
            int was = LidKey; LidKey = key;
            if (key != 0)
            {
                StopCoroutine(nameof(OpenLidRoutine)); lidRoot.gameObject.SetActive(true); lidRoot.localPosition = new Vector3(0, RimY, 0); lidRoot.localRotation = Quaternion.identity; lidRoot.localScale = Vector3.one;
                bool sayac = CORules.IsTimer(key); knobNum.gameObject.SetActive(sayac);
                if (sayac) { boncukM.SetColor(COModel.iTon, new Color(1f, 0.86f, 0.45f)); knobSym.enabled = false; knobNum.text = (key - CORules.Timer).ToString(); return; }
                boncukM.SetColor(COModel.iTon, Liquid.ColorOf(key)); knobSym.enabled = COSave.colorblind; knobSym.sprite = COArt.Icon("sym" + key); knobSym.color = new Color(1, 1, 1, 0.95f); return;
            }
            demlendi = CORules.IsTimer(was);
            if (was != 0 && animateOpen && gameObject.activeInHierarchy) StartCoroutine(nameof(OpenLidRoutine)); else lidRoot.gameObject.SetActive(false);
        }

        // sayac bir azaldi: sayi guncellenir, boncuk kisa bir ziplar
        public void TickTimer(int key)
        {
            if (!lidRoot.gameObject.activeSelf) return; LidKey = key; knobNum.text = (key - CORules.Timer).ToString();
            if (gameObject.activeInHierarchy && !COSave.reduceMotion) { StartCoroutine(COAnim.Punch(boncukR.transform, 0.25f, 0.25f)); StartCoroutine(COAnim.Punch(knobNum.transform, 0.35f, 0.3f)); }
        }

        // kapak acilir: hafif sicrar, one dogru donerek firlar, kucularak kaybolur
        IEnumerator OpenLidRoutine()
        {
            COAudio.Play(demlendi ? "sfx_kettle" : "sfx_lid", 0.85f, 0.03f); COHaptics.Play(COHaptics.Kind.Medium);
            if (COFx.I != null) { COFx.I.Sparkles(RimWorld + Vector3.up * 0.2f * Scale, COColors.Gold, 14, 0.9f); COFx.I.SteamPuff(RimWorld, WidthWorld * 0.8f, 8, 1f); }
            float yon = Index % 2 == 0 ? 1 : -1; knobNum.gameObject.SetActive(false); knobSym.enabled = false;
            yield return COAnim.Run(0.62f, t =>
            {
                float yuk = Mathf.Sin(Mathf.Min(1, t * 1.15f) * Mathf.PI) * 1.5f; float e = COAnim.InCubic(t); lidRoot.localPosition = new Vector3(yon * (.5f * t + 1.6f * e), RimY + yuk - 1.2f * e, -(2.2f * t + 1.4f * e)); lidRoot.localRotation = Quaternion.Euler(-150f * t, 0, -yon * 65f * t); lidRoot.localScale = Vector3.one * (1f - Mathf.Clamp01((t - .62f) / .38f));
            });
            lidRoot.gameObject.SetActive(false);
        }

        // kilitli bardaga dokunulunca kapak sallanir
        public IEnumerator LidWiggle()
        {
            if (LidKey == 0) yield break;
            yield return COAnim.Run(0.4f, t => { float a = Mathf.Sin(t * Mathf.PI * 4f) * (1f - t) * 8f; lidRoot.localRotation = Quaternion.Euler(a * .5f, 0, a); lidRoot.localPosition = new Vector3(0, RimY + Mathf.Abs(Mathf.Sin(t * Mathf.PI * 4f)) * 0.08f * (1f - t), 0); });
            lidRoot.localRotation = Quaternion.identity; lidRoot.localPosition = new Vector3(0, RimY, 0);
        }

        // koleksiyondan secilen bardak/tabak
        public void ApplySkin() { Turler(); tabakM.SetTexture("tTabak", tabakD); TabakIsik(); }
        Color sonRenk; bool dolu;
        void TabakIsik() { tabakM.SetVector(iTab, new Vector4(tabakMetal ? 1 : 0, dolu && !tilted ? .10f : 0, 0, 0)); tabakM.SetColor(iTon, sonRenk); }

        public void SetSort(int b)
        {
            sortBase = b; arkaR.sortingOrder = b; yuzR.sortingOrder = b + 1; onR.sortingOrder = b + 2; tabanR.sortingOrder = b + 3; camR.sortingOrder = b + 5; foreach (var s in soru) s.sortingOrder = b + 4; foreach (var s in symbols) s.sortingOrder = b + 4; boncukZ.sortingOrder = b + 6; knobSym.sortingOrder = b + 7; knobNum.GetComponent<MeshRenderer>().sortingOrder = b + 7;
        }
        public int AkintiSira => sortBase + 2;
        public void BringToFront(bool front) => SetSort(front ? 400 : 10 + Index * 10);

        public void Place(Vector3 home, float scale)
        {
            Home = home; Scale = scale; if (Servis) return; transform.position = LiftedPos; transform.localScale = Vector3.one * scale; transform.rotation = Quaternion.identity; saucer.position = home + new Vector3(0, -2.11f * scale, 0); saucer.localScale = Vector3.one * scale; saucer.rotation = Quaternion.identity;
        }
        public Transform SaucerTransform => saucer;
        public void SetVisible(bool v) { gameObject.SetActive(v && !Servis); saucer.gameObject.SetActive(v && !Servis); }
        void OnDestroy() { if (saucer != null) Destroy(saucer.gameObject); foreach (var m in new[] { tabakM, cayArka, cayOn, boncukM }) if (m != null) Destroy(m); }     // malzemeler bardaga ozel: birakilirsa bolum bolum birikir

        // ---------------- cay ----------------
        public int Renk => shown.Length > 0 ? CORules.Col(shown[0]) : 0; public bool Masada;      // servis edilen cayin rengi, tezgaha indi mi
        int[] shown = new int[0]; readonly Vector4[] kat = new Vector4[6]; int katN; float ustS, ustR = .6f;

        public void Render(IList<int> units)
        {
            shown = new int[units.Count]; units.CopyTo(shown, 0); var vis = new List<LayerVis>(units.Count);
            foreach (var u in units) vis.Add(new LayerVis { c = Liquid.ColorOf(u), h = 1f, hidden = CORules.IsHidden(u), steam = CORules.IsHidden(u) ? 1f : 0f, sym = CORules.Col(u) });
            RenderVis(vis);
        }

        public void RenderVis(List<LayerVis> vis)
        {
            float uh = UnitH, y = 0f; int n = 0; var sv = new float[8]; for (int i = 0; i < 8; i++) sv[i] = 9f; int kup = 0; for (int i = 0; i < soru.Count; i++) { soru[i].enabled = false; symbols[i].enabled = false; }
            float taban = tilted ? 0 : LiquidBottom; sonRenk = Color.black; dolu = false; if (tilted && rotPoly == null) SetTilt(egim);
            for (int i = 0; i < vis.Count && n < 6; i++)
            {
                if (vis[i].h <= 0.001f) continue; float h = vis[i].h * uh; float a = tilted ? LevelForArea(rotPoly, UprightArea(y)) : taban + y, b = tilted ? LevelForArea(rotPoly, UprightArea(y + h)) : taban + y + h; bool sugar = vis[i].sym == Liquid.Seker;
                if (n == 0) sv[0] = a - .25f; sv[n + 1] = b; var c = vis[i].c; float tur = sugar ? 2 : vis[i].steam > .5f ? 1 : 0; kat[n] = Dogrusal(c, tur);
                float orta = (a + b) * .5f, cx = 0, r = InnerRadius(tilted ? LiquidBottom + y + h * .5f : orta); if (tilted && SpanAt(rotPoly, orta, out float xa, out float xb)) { cx = (xa + xb) * .5f; r = Mathf.Min(1f, (xb - xa) * .5f); }
                if (vis[i].steam > .01f && i < soru.Count) { var s = soru[i]; s.enabled = true; float nb = .82f + .12f * Mathf.Sin(Time.time * 2.4f + i + Index), sz = Mathf.Min(.46f, (b - a) / 1.28f * .95f); s.transform.localPosition = new Vector3(cx, orta, -(r + .05f)); s.transform.localScale = new Vector3(sz, sz, 1); s.color = new Color(1, 1, 1, nb * vis[i].steam); }
                if (sugar) { while (kupler.Count <= kup) { var k = COModel.Koy(isaret, "kup", Vector3.zero); kupler.Add(k.transform); } var kt = kupler[kup++]; kt.gameObject.SetActive(true); kt.localPosition = new Vector3(cx, orta, 0); kt.localRotation = Quaternion.Euler(12, 32 + Index * 17 + i * 40, 7); kt.localScale = Vector3.one * Mathf.Min(1.18f, r * 1.75f) * Mathf.Clamp01(vis[i].h); }
                else if (COSave.colorblind && vis[i].steam <= .01f && vis[i].sym > 0 && i < symbols.Count) { var sy = symbols[i]; sy.enabled = true; sy.sprite = COArt.Icon("sym" + vis[i].sym); float lum = c.r * .3f + c.g * .59f + c.b * .11f; sy.color = lum > .62f ? new Color(.22f, .12f, .06f, .8f) : new Color(1, 1, 1, .92f); float ss = Mathf.Min(.46f, (b - a) * .55f) / 1.28f; sy.transform.localPosition = new Vector3(cx, orta, -(r + .05f)); sy.transform.localScale = new Vector3(ss, ss, 1); }
                y += h; n++; sonRenk = c; dolu = !sugar;
            }
            for (int i = kup; i < kupler.Count; i++) kupler[i].gameObject.SetActive(false);
            katN = n; ustS = n > 0 ? sv[n] : -9; ustR = tilted ? 2.4f : InnerRadius(ustS); 
            bool v = n > 0; yuzR.enabled = onR.enabled = v; if (v) { for (int i = 0; i < 6; i++) cayOn.SetVector(iKat[i], i < n ? kat[i] : kat[n - 1]); cayOn.SetVector(iSin0, new Vector4(sv[0], sv[1], sv[2], sv[3])); cayOn.SetVector(iSin1, new Vector4(sv[4], sv[5], sv[6], sv[7])); cayArka.SetVector(iKat[0], kat[n - 1]); } TabakIsik(); Uniformlar();
        }
        // golgelendirici sRGB bekler, doku gibi dogrusala cevrilmis renk alir
        static Vector4 Dogrusal(Color c, float w) { var l = c.linear; return new Vector4(l.r, l.g, l.b, w); }

        // ---------------- calkalanma ----------------
        Vector3 sonYer, sonHiz; Vector2 cal, calH; float dalga; bool ilk = true;
        public void Calkala(float g) { calH += new Vector2(Random.Range(-1f, 1f), Random.Range(-.6f, .6f)) * g; dalga = Mathf.Min(1.4f, dalga + g * .12f); }
        void LateUpdate()
        {
            float dt = Mathf.Clamp(COTime.Dt, .001f, .04f); var p = transform.position; if (ilk) { sonYer = p; ilk = false; } var hiz = (p - sonYer) / dt; var iv = (hiz - sonHiz) / dt; sonYer = p; sonHiz = hiz;
            if (!COSave.reduceMotion) { calH += new Vector2(Mathf.Clamp(-iv.x, -160, 160), Mathf.Clamp(-iv.z, -160, 160)) * dt * .030f; calH -= cal * 190f * dt; calH *= Mathf.Exp(-3.4f * dt); cal += calH * dt; cal = Vector2.ClampMagnitude(cal, .30f); dalga = Mathf.MoveTowards(Mathf.Lerp(dalga, 0, 1 - Mathf.Exp(-dt * 2.6f)), 0, dt * .02f); dalga = Mathf.Max(dalga, Mathf.Min(1.2f, calH.magnitude * .22f)); } else { cal = Vector2.zero; dalga = 0; }
            if (katN > 0) Uniformlar();
        }
        public Vector3 DalgaNokta; public void Dalgala(float g) => dalga = Mathf.Max(dalga, g);
        void Uniformlar()
        {
            var yk = new Vector3(cal.x, 1, cal.y).normalized; float s = Mathf.Max(.01f, transform.lossyScale.y); Vector4 y = new Vector4(yk.x, yk.y, yk.z, 1f / s), c = transform.position, d = new Vector4(dalga, ustR, tilted ? 0 : 1, 0), t = new Vector4(0, katN, ustS, 0); Yaz(cayArka); Yaz(cayOn);
            void Yaz(Material m) { m.SetVector(iYuk, y); m.SetVector(iMrk, c); m.SetVector(iDal, d); m.SetVector(iCayT, t); }
        }

        // ---------------- secim / kaldirma ----------------
        public void SetSelected(bool sel)
        {
            if (Selected == sel) return; Selected = sel; if (liftCo != null) StopCoroutine(liftCo); if (gameObject.activeInHierarchy) liftCo = StartCoroutine(LiftTo(sel ? 1f : 0f)); else liftAmount = sel ? 1 : 0;
        }
        IEnumerator LiftTo(float target)
        {
            float from = liftAmount; float dur = target > from ? 0.20f : 0.17f; if (target > 0) BringToFront(true);
            yield return COAnim.Run(dur, t => { liftAmount = Mathf.LerpUnclamped(from, target, target > from ? COAnim.OutBack(t, 2.0f) : COAnim.OutCubic(t)); if (Busy == 0 && !Servis) transform.position = LiftedPos; });
            liftCo = null; if (target <= 0 && Busy == 0) BringToFront(false);
        }
        public void ClearLift() { if (liftCo != null) StopCoroutine(liftCo); liftCo = null; Selected = false; liftAmount = 0f; }

        // kaldirilan bardak raftan one alinir: ekranda oldugu yerden biraz yukari, oyuncuya yakin
        public Vector3 LiftedPos { get { if (liftAmount == 0 || CODunya.I == null) return Home; var on = CODunya.I.IzdusB(Home + new Vector3(0, .46f * Scale, 0), CODunya.OnZ); return Vector3.LerpUnclamped(Home, on, liftAmount); } }

        // ---------------- yardimci dunya noktalari ----------------
        public Vector3 RimWorld => Home + new Vector3(0, RimY * Scale, 0);
        public Vector3 SurfaceWorld(int unitCount) => Home + new Vector3(0, (LiquidBottom + unitCount * UnitH) * Scale, 0);
        public float WidthWorld => 2.0f * Scale;

        // dokme sirasinda cay yatay kalir: katman yukseklikleri dik bardaktaki alaniyla esit alan kaplayacak sekilde hesaplanir
        public void SetTilt(float angleDeg)
        {
            egim = angleDeg; transform.rotation = Quaternion.Euler(0, 0, angleDeg); EgimHesap(angleDeg); isaret.localRotation = Quaternion.Euler(0, 0, -angleDeg);
        }
        // one-arkaya egim (icen musterinin elinde)
        public void SetTiltX(float angleDeg) { egim = angleDeg; transform.rotation = Quaternion.Euler(angleDeg, 0, 0); EgimHesap(angleDeg); isaret.localRotation = Quaternion.Euler(-angleDeg, 0, 0); }
        void EgimHesap(float angleDeg)
        {
            tilted = Mathf.Abs(angleDeg) > 2f; if (!tilted) return;
            var ip = InteriorPoly; if (rotPoly == null || rotPoly.Length != ip.Length) rotPoly = new Vector2[ip.Length]; float a = angleDeg * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a); for (int i = 0; i < ip.Length; i++) rotPoly[i] = new Vector2(ip[i].x * ca - ip[i].y * sa, ip[i].x * sa + ip[i].y * ca);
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
            if (Done == done) return; Done = done; if (done && animate && gameObject.activeInHierarchy) StartCoroutine(DoneAnim());
        }
        // cay tamam: bardak esner, icine kasik duser ve iki tur karistirir
        public bool KasikVar => kasik != null && kasik.gameObject.activeSelf;
        IEnumerator DoneAnim()
        {
            if (kasik == null) kasik = COModel.Koy(body, "kasik", Vector3.zero).transform; kasik.gameObject.SetActive(true); COAudio.Play("sfx_kasik", .7f, .05f);
            StartCoroutine(COAnim.Run(0.32f, t => { float s = 1f + 0.09f * Mathf.Sin(t * Mathf.PI) * (1f - t * 0.4f); body.localScale = new Vector3(1f / Mathf.Sqrt(s), s, 1f / Mathf.Sqrt(s)); }));
            yield return COAnim.Run(.95f, t => { float in_ = COAnim.OutCubic(Mathf.Min(1, t * 4)); float a = t * 12.6f; KasikKoy(a, (1 - in_) * 2.2f); if (t > .2f) { cal = new Vector2(Mathf.Cos(a + .8f), Mathf.Sin(a + .8f)) * .10f * (1 - t); dalga = .5f * (1 - t); } });
            KasikKoy(12.6f, 0); body.localScale = Vector3.one;
        }
        void KasikKoy(float a, float yuk) { var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var alt = new Vector3(-d.x * .22f, LiquidBottom + .12f, -d.z * .22f); var ust = new Vector3(d.x * .74f, RimY, d.z * .74f); var y = (ust - alt).normalized; kasik.localPosition = alt + Vector3.up * yuk; kasik.localRotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(-d, y), y); kasik.localScale = Vector3.one * 1.62f; }
        public void KasikYok() { if (kasik != null) kasik.gameObject.SetActive(false); }

        // sirasi gelmemis hazir cay: onunde istenme numarasi durur (0 = kaldir)
        Transform bekleT; TextMesh bekleY;
        public void Bekle(int no)
        {
            if (no <= 0) { if (bekleT != null) bekleT.gameObject.SetActive(false); return; }
            if (bekleT == null)
            {
                bekleT = new GameObject("Bekle").transform; bekleT.SetParent(body, false); bekleT.localPosition = new Vector3(0, .15f, -1.15f); SpriteRenderer S(Sprite sp, Color c, float en, int sr) { var r = MakeSr(bekleT, "Daire", sp); r.enabled = true; r.color = c; r.sortingOrder = sr; r.transform.localScale = Vector3.one * (en / sp.bounds.size.x); return r; }
                S(COArt.Circle, COColors.Gold, 1.16f, 380); S(COArt.Circle, COColors.Hex("FFF8EA"), 1.0f, 381); var o = new GameObject("No"); o.transform.SetParent(bekleT, false); o.transform.localPosition = new Vector3(0, .01f, -.02f); bekleY = o.AddComponent<TextMesh>(); bekleY.font = COArt.BoldFont; var mr = o.GetComponent<MeshRenderer>(); mr.sharedMaterial = COArt.BoldFont.material; mr.sortingOrder = 382; bekleY.fontSize = 96; bekleY.characterSize = .070f; bekleY.anchor = TextAnchor.MiddleCenter; bekleY.alignment = TextAlignment.Center; bekleY.color = COColors.Hex("5A0C16");
            }
            bekleY.text = no.ToString(); bekleT.gameObject.SetActive(true); bekleT.localScale = Vector3.one; if (gameObject.activeInHierarchy && !COSave.reduceMotion) StartCoroutine(COAnim.Pop(bekleT, .4f, .2f));
        }

        // ---------------- musteriye servis / geri alma ----------------
        public void ServisBasla() { Bekle(0); Servis = true; Masada = false; Busy = 0; ClearLift(); BringToFront(true); }
        public void ServisBitti() { gameObject.SetActive(false); saucer.gameObject.SetActive(false); }
        public void GeriGel(bool gorunur) { if (!Servis) { KasikYok(); return; } Servis = false; StopAllCoroutines(); KasikYok(); body.localScale = Vector3.one; SetTilt(0); BringToFront(false); gameObject.SetActive(gorunur); saucer.gameObject.SetActive(gorunur); Place(Home, Scale); }

        void Update()
        {
            // bugulu katmanlardaki soru isaretleri hafifce nefes alsin
            if (Busy == 0 && shown.Length > 0) for (int i = 0; i < soru.Count; i++) if (soru[i].enabled) { var c = soru[i].color; c.a = .82f + .14f * Mathf.Sin(Time.time * 2.4f + i + Index); soru[i].color = c; }
            if (Busy == 0 && !Servis && shown.Length > 0 && COFx.I != null)
            {
                wispTimer -= COTime.Dt; if (wispTimer <= 0f) { wispTimer = Done ? Random.Range(.35f, .7f) : Random.Range(1.6f, 3.6f); if (Done || !COSave.reduceMotion) COEfekt.Tel(CODunya.I.Izdus(transform.position + new Vector3(Random.Range(-.3f, .3f), Mathf.Lerp(ustS, RimY, .8f), 0) * Scale, -1.4f), (Done ? .52f : .36f) * Scale, 1.7f, Done ? .34f : .20f); }
            }
        }

        public IEnumerator Shake()
        {
            Vector3 p = transform.position; Calkala(1.2f); yield return COAnim.Run(0.28f, t => { float off = Mathf.Sin(t * Mathf.PI * 6f) * 0.08f * Scale * (1f - t); transform.position = p + new Vector3(off, 0, 0); }); transform.position = p;
        }
    }
}
