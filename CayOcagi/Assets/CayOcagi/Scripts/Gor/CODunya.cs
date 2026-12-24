using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CayOcagi
{
    // 3.0: cay ocaginin kendisi. Ocakcinin gozunden bakariz: ustte tezgah ve musteriler, altta bardaklarin durdugu raflar.
    // Oyun duzlemi z = 0 (genislik hep 10.8 birim). Kamera duz ileri bakar, merceji kaydirilir: dikeyler dik kalir, raf ustleri ve tabaklar gorunur.
    // Olculer tools/art3/sahne.py ile ayni.
    public class CODunya : MonoBehaviour
    {
        public static CODunya I; public Camera Kam; Light gunes; Transform gunesT, tezgahT, rafT, susT;
        public const float D = 60f, OnZ = -3.3f;                                // kamera uzakligi, "one alinan" bardagin derinligi
        public enum Bakis { Bolum, Ev } public Bakis Simdi { get; private set; } = Bakis.Ev;
        public float H => 10.8f / Mathf.Max(0.3f, COSutun.Oran);
        public float Ust => H * 0.5f;
        public float K => Mathf.Clamp(H / 23.4f, 0.60f, 1.12f);
        public float KK => Mathf.Min(1f, 0.165f * H / 3.9f);                     // tezgah ustundeki esya ve musteri olcegi
        public float TezY => Ust - TezF * H;
        public float Uzunluk => Mathf.InverseLerp(18.4f, 21.6f, H);              // 0 kisa/genis ekran (adres cubuklu telefon, iPad), 1 uzun telefon
        // Tezgah ustu ekranin ustunden oran. Centikli telefonda ust cubuk asagi iner; musterilerin yuzu acik kalsin diye tezgah da iner, raflar kalan yere sigar.
        // "Sira Bende!" bolumlerinde hamle satirinin altinda bir de siparis seridi var: tezgah biraz daha iner, musteriler gerekirse kuculur.
        public static float TezF => I != null ? I.tezF : .25f; float tezF = .25f, sonUst = -1;
        public bool Sira { get; private set; } public float KisiK { get; private set; } = 1; public float SeritO => Mathf.Lerp(.86f, 1f, Uzunluk) * (COKenar.Centik ? .94f : 1f);
        void TezHesap()
        {
            float u = COKenar.Ust, b = COSutun.Oran <= .6f ? .01f : H / 1920f, boy = 2.85f * KK, serit = (184 + 128 * SeritO) * b, f = u + (211 * b + boy) / H; if (Sira) f = Mathf.Max(f, u + (serit + boy * .85f) / H);
            tezF = Mathf.Clamp(f, .25f, .32f); KisiK = Sira ? Mathf.Clamp(((tezF - u) * H - serit) / boy, .70f, 1f) : 1f; sonUst = u;
        }
        // "Sira Bende!" kipine girince butun dekor degisir (siraG); semaver ve masa susu kalkar, musteriler tezgaha yayilir
        public void SiraKipi(bool v) { if (Sira == v) return; Sira = v; float y = TezY; semT.gameObject.SetActive(!v); susT.gameObject.SetActive(!v); Gorunum(); Yerles(); if (Simdi == Bakis.Ev || hareket != null) pen.x += TezY - y; Uygula(); }
        public void Yenile() { sonW = 0; }
        Vector2 pen; Coroutine hareket; int sonW, sonH; Vector3 sarsinti;         // pen: gorunen pencere (orta y, boy) z = 0 duzleminde
        static readonly int gY = Shader.PropertyToID("uGunY"), gG = Shader.PropertyToID("uGun"), gK = Shader.PropertyToID("uGok"), gYe = Shader.PropertyToID("uYer"), gZ = Shader.PropertyToID("uZaman");

        // ---------------- gorunumler (koleksiyondaki masalar) ----------------
        public class Gorunus { public string bez, bg, desen = "cini", ahsap, p1, p2, p3; public float motif = .42f, tahta, kay, parlak = 1; public Vector3 gun, gok, yer; }
        static readonly Dictionary<string, Gorunus> hepsi = new Dictionary<string, Gorunus>
        {
            ["bg_garden"] = new Gorunus { bez = "garden", ahsap = "94623C", p1 = "4F7F7A", p2 = "D8C08A", p3 = "C9713A", gun = new Vector3(1.52f, 1.27f, .98f), gok = new Vector3(.42f, .39f, .40f), yer = new Vector3(.27f, .19f, .14f) },
            ["bg_walnut"] = new Gorunus { bez = "walnut", ahsap = "6B4530", p1 = "6A4A33", p2 = "9A6A42", p3 = "B98A4A", tahta = 1, parlak = 1.25f, gun = new Vector3(1.50f, 1.20f, .88f), gok = new Vector3(.40f, .37f, .39f), yer = new Vector3(.26f, .18f, .13f) },
            ["bg_mosaic"] = new Gorunus { bez = "mosaic", ahsap = "9C744E", p1 = "9DB7B8", p2 = "2C6FA8", p3 = "C7492F", gun = new Vector3(1.46f, 1.36f, 1.16f), gok = new Vector3(.46f, .49f, .53f), yer = new Vector3(.31f, .27f, .21f) },
            ["bg_kilim"] = new Gorunus { bez = "kilim", ahsap = "7E5136", p1 = "7C2F22", p2 = "A8552C", p3 = "D8A24A", tahta = 1, kay = .13f, parlak = 1.7f, gun = new Vector3(1.54f, 1.16f, .80f), gok = new Vector3(.42f, .35f, .34f), yer = new Vector3(.28f, .18f, .12f) },
            ["bg_spring"] = new Gorunus { bez = "spring", ahsap = "CBA377", p1 = "A9BE98", p2 = "F1D3D3", p3 = "E9A3AE", gun = new Vector3(1.42f, 1.32f, 1.16f), gok = new Vector3(.48f, .48f, .51f), yer = new Vector3(.32f, .27f, .22f) },
            ["bg_winter"] = new Gorunus { bez = "winter", ahsap = "8C6647", p1 = "8A5A3A", p2 = "A8744A", p3 = "D9B98A", tahta = 1, parlak = 1.15f, gun = new Vector3(1.48f, 1.20f, .90f), gok = new Vector3(.40f, .43f, .50f), yer = new Vector3(.27f, .20f, .16f) },
            ["bg_yayla"] = new Gorunus { bez = "yayla", ahsap = "6E4A33", p1 = "7E9A78", p2 = "4F7358", p3 = "C9B27A", tahta = 1, gun = new Vector3(1.42f, 1.32f, 1.14f), gok = new Vector3(.45f, .49f, .54f), yer = new Vector3(.29f, .24f, .19f) },
            ["bg_bogaz"] = new Gorunus { bez = "bogaz", ahsap = "B78D5A", p1 = "6F93B8", p2 = "EDE3CC", p3 = "E2A24A", gun = new Vector3(1.54f, 1.18f, .88f), gok = new Vector3(.46f, .41f, .46f), yer = new Vector3(.30f, .21f, .17f) },
        };
        // "Sira Bende!" dekoru: ayni ocagin aksami (tools/art3/sira_dok.py): bordo-altin yildizli cini, kareli kirmizi ortu, koyu ceviz, lamba isigi
        static readonly Gorunus siraG = new Gorunus { bez = "sira", bg = "bg_sira", desen = "cini_sira", ahsap = "4E2C1E", p1 = "7A1826", p2 = "D9A447", p3 = "F1DDB0", motif = .30f, gun = new Vector3(1.50f, 1.08f, .72f), gok = new Vector3(.36f, .35f, .50f), yer = new Vector3(.27f, .17f, .13f) };
        public Gorunus G { get; private set; }
        static Vector4 Renk(string h, float w = 1) { var c = COColors.Hex(h).linear; return new Vector4(c.r, c.g, c.b, w); }

        Material arkaM, bezM, ahsapM, evM; readonly List<Material> panelM = new List<Material>(); Transform arkaT;

        public static CODunya Kur(Transform ust, Camera k) { var g = new GameObject("Dunya"); g.transform.SetParent(ust, false); I = g.AddComponent<CODunya>(); I.Kam = k; I.Hazirla(); return I; }

        void Hazirla()
        {
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false;
            Kam.clearFlags = CameraClearFlags.SolidColor; Kam.backgroundColor = COColors.Hex("2A160C"); Kam.cullingMask = ~0; Kam.orthographic = false; Kam.fieldOfView = 22; Kam.allowHDR = false; Kam.allowMSAA = true; Kam.useOcclusionCulling = false; Kam.nearClipPlane = 36; Kam.farClipPlane = 84; Kam.transform.rotation = Quaternion.identity;
            var ek = Kam.GetUniversalAdditionalCameraData(); if (ek != null) { ek.renderPostProcessing = false; ek.renderShadows = true; ek.antialiasing = AntialiasingMode.None; ek.requiresDepthOption = CameraOverrideOption.Off; ek.requiresColorOption = CameraOverrideOption.Off; }
            var gg = new GameObject("Gunes"); gg.transform.SetParent(transform, false); gunesT = gg.transform; gunes = gg.AddComponent<Light>(); gunes.type = LightType.Directional; gunes.shadows = LightShadows.Soft; gunes.shadowStrength = 1; gunes.shadowBias = .02f; gunes.shadowNormalBias = .25f; RenderSettings.sun = gunes;
            var y = new Vector3(-.46f, .62f, -.70f).normalized; Shader.SetGlobalVector(gY, y); gunesT.rotation = Quaternion.LookRotation(-y);
            Shader.SetGlobalTexture("tGur", COModel.Doku("gurultu")); Shader.SetGlobalTexture("tOrtam", COModel.Doku("ortam"));
            COEfekt.Kur(transform, Kam);
            // arka plan resmi, tezgah, bez
            arkaM = new Material(COModel.Golgelendirici("COArka")); var a = COModel.Koy(transform, "duzlem", Vector3.zero, 0, 1, arkaM, false); arkaT = a.transform;
            tezgahT = Bos("Tezgah", transform); rafT = Bos("Raflar", transform); ahsapM = COModel.Ozel(Color.white);
            tezR = COModel.Koy(tezgahT, "tezgah", Vector3.zero, 0, 1, ahsapM).transform; bezM = new Material(COModel.Golgelendirici("COBez")); bezR = COModel.Koy(tezgahT, "duzlem", Vector3.zero, 0, 1, bezM, false).transform;
            semT = Bos("Semaver", tezgahT); COModel.Koy(semT, "semaver", Vector3.zero); COModel.Koy(semT, "demlik", new Vector3(0, 2.90f, 0), 0, .92f); demKapak = COModel.Koy(semT, "demlik_kapak", new Vector3(0, 2.90f + .755f * .92f, 0), 0, .92f).transform;
            susT = Bos("Sus", tezgahT); dolapT = COModel.Koy(rafT, "dolap", Vector3.zero, 0, 1, ahsapM).transform; for (int i = 0; i < 2; i++) dikme[i] = COModel.Koy(rafT, "dikme", Vector3.zero, 0, 1, ahsapM).transform;
            evM = new Material(COModel.Golgelendirici("COPanel")); evM.SetTexture("tDesen", COModel.Doku("cini")); evT = COModel.Koy(transform, "duzlem", Vector3.zero, 0, 1, evM, false).transform; rafT.gameObject.SetActive(false); rafK = 0;
            EsyaKur(); COMusteri.Kur(tezgahT); Gorunum(); Yerles(); pen = Hesapla(Bakis.Ev); Uygula();
        }
        static Transform Bos(string ad, Transform ust) { var g = new GameObject(ad); g.transform.SetParent(ust, false); return g.transform; }
        Transform tezR, bezR, semT, demKapak, dolapT, evT; readonly Transform[] dikme = new Transform[2];

        // koleksiyondan secilen masa / sus
        public void Gorunum()
        {
            if (!hepsi.TryGetValue(COCollection.TableSprite, out var g)) g = hepsi["bg_garden"]; if (Sira) g = siraG; G = g;
            Shader.SetGlobalVector(gG, g.gun); Shader.SetGlobalVector(gK, g.gok); Shader.SetGlobalVector(gYe, g.yer); ahsapM.SetColor(COModel.iTon, COColors.Hex(g.ahsap)); bezM.SetTexture("tBez", COModel.Doku("bez_" + g.bez)); bezM.SetVector("uBez", new Vector4(3.4f, 18, 0, 0));
            var s = COArt.Get(g.bg ?? COCollection.TableSprite); if (s != null) arkaM.SetTexture("tArka", s.texture); arkaM.SetVector("uTon", Vector4.one * g.parlak); foreach (var m in panelM) PanelRenk(m); PanelRenk(evM); EvPano(); Sus();
        }
        void EvPano() { float hp = .60f * H; evT.position = new Vector3(0, TezY - .5f * K - hp, 1.76f); evT.localScale = new Vector3(12.6f, hp, 1); evM.SetVector("uPan", new Vector4(.42f, hp, G != null ? G.tahta : 0, 0)); }
        void PanelRenk(Material m) { m.SetTexture("tDesen", COModel.Doku(G.desen)); m.SetVector("uP1", Renk(G.p1, G.motif)); m.SetVector("uP2", Renk(G.p2)); m.SetVector("uP3", Renk(G.p3)); }

        // tezgah susu (koleksiyon): tezgahin sol ucunda durur, musteriler ona gore yer acar
        public bool SusVar { get; private set; }
        void Sus()
        {
            foreach (Transform c in susT) Destroy(c.gameObject); string d = COCollection.DecorSprite; string m = d switch { "decor_sugarbowl" => "ds_sekerlik", "decor_teapot" => "ds_caydanlik", "decor_samovar" => "ds_semaver", "decor_simit" => "ds_simit", "decor_vase" => "ds_vazo", "decor_lamp" => "ds_lamba", "decor_radio" => "ds_radyo", _ => null };
            SusVar = m != null; if (SusVar) { float o = m == "ds_vazo" ? .74f : m == "ds_semaver" ? .80f : m == "ds_lamba" ? .92f : m == "ds_radyo" ? .86f : m == "ds_simit" ? .84f : .98f; COModel.Koy(susT, m, Vector3.zero, m == "ds_radyo" ? 14 : m == "ds_caydanlik" ? 24 : 0, o); if (m == "ds_lamba") { var c = COModel.Koy(susT, "ds_lamba_cam", Vector3.zero, 0, o, COGlass.CamMalzeme(true, true), false); c.sortingOrder = -30; } }
            if (COMusteri.I != null) COMusteri.I.Yerles();
        }

        // ---------------- yerlesim ----------------
        void Yerles()
        {
            TezHesap(); float k = K, kk = KK; tezgahT.position = new Vector3(0, TezY, 0); tezR.localScale = new Vector3(1, k, k); bezR.localPosition = new Vector3(0, -1.12f * k, -2.16f * k); bezR.localScale = new Vector3(18, .86f * k, 1);
            semT.localPosition = new Vector3(5.4f - 1.36f * kk, 0, .9f); semT.localScale = Vector3.one * .92f * kk; semT.localRotation = Quaternion.Euler(0, -14, 0); susT.localPosition = new Vector3(-5.4f + .95f * kk, 0, .4f); susT.localScale = Vector3.one * kk; EvPano(); if (COMusteri.I != null) COMusteri.I.Yerles(); if (tabanH.Length > 0) RafYaz();
        }

        // raf ustleri (dunya y). Bos kalan alt goze ocagin esyalari dizilir.
        float[] tabanH = new float[0], tabanS = new float[0]; bool esyaVar; readonly List<Transform> raf = new List<Transform>(), panel = new List<Transform>(); Coroutine rafCo;
        public void Raflar(float[] y, bool esyaGozu, bool canli)
        {
            if (canli && tabanS.Length == y.Length) { bool ayni = true; for (int i = 0; i < y.Length; i++) if (Mathf.Abs(y[i] - tabanH[i]) > .01f) ayni = false; if (ayni) return; }
            tabanH = (float[])y.Clone(); esyaVar = esyaGozu; if (rafCo != null) StopCoroutine(rafCo); rafCo = null;
            if (!canli || tabanS.Length == 0) { tabanS = (float[])y.Clone(); RafYaz(); return; }
            var a = new float[y.Length]; for (int i = 0; i < y.Length; i++) a[i] = i < tabanS.Length ? tabanS[i] : tabanS[tabanS.Length - 1]; rafCo = StartCoroutine(RafYuru(a));
        }
        IEnumerator RafYuru(float[] a) { yield return COAnim.Run(.35f, t => { float e = COAnim.InOutCubic(t); tabanS = new float[a.Length]; for (int i = 0; i < a.Length; i++) tabanS[i] = Mathf.Lerp(a[i], tabanH[i], e); RafYaz(); }); rafCo = null; }
        void RafYaz()
        {
            int n = tabanS.Length; while (raf.Count < n)
            {
                raf.Add(COModel.Koy(rafT, "raf", Vector3.zero, 0, 1, ahsapM).transform); var m = new Material(COModel.Golgelendirici("COPanel")); m.SetTexture("tDesen", COModel.Doku("cini")); if (G != null) PanelRenk(m); panelM.Add(m); panel.Add(COModel.Koy(rafT, "duzlem", Vector3.zero, 0, 1, m, false).transform);
            }
            float ust = TezY - .5f * K; for (int i = 0; i < raf.Count; i++)
            {
                bool v = i < n; raf[i].gameObject.SetActive(v); panel[i].gameObject.SetActive(v); if (!v) continue; float b = tabanS[i], hp = Mathf.Max(.05f, ust - b); raf[i].localPosition = new Vector3(0, b, 0); panel[i].localPosition = new Vector3(0, b, 1.70f); panel[i].localScale = new Vector3(12.6f, hp, 1); panelM[i].SetVector("uPan", new Vector4(.42f, hp, G != null ? G.tahta : 0, 0)); ust = b - .22f;
            }
            float alt = tabanS[n - 1] - .22f; dolapT.localPosition = new Vector3(0, alt, 0); float boy = TezY - .4f * K - alt; for (int i = 0; i < 2; i++) { dikme[i].localPosition = new Vector3(i == 0 ? -5.75f : 5.75f, alt + .02f, 0); dikme[i].localScale = new Vector3(1, boy / 10.2f, 1); }
            esyaT.gameObject.SetActive(esyaVar && n > 1); if (esyaVar && n > 1) { float g = tabanS[n - 2] - .22f - tabanS[n - 1], o = Mathf.Min(1.5f, g / 3.0f); esyaT.localPosition = new Vector3(0, tabanS[n - 1], .35f); esyaT.localScale = new Vector3(1.0f, 1, 1) * o; }
        }
        Transform esyaT; void EsyaKur()
        {
            esyaT = Bos("Esyalar", rafT); COModel.Koy(esyaT, "teneke1", new Vector3(-2.75f, 0, .1f), 12); COModel.Koy(esyaT, "teneke2", new Vector3(-1.30f, 0, .25f), -6); COModel.Koy(esyaT, "kav_seker", new Vector3(.12f, 0, 0), 10); var c = COModel.Koy(esyaT, "kav_cam", new Vector3(.12f, 0, 0), 0, 1, COGlass.CamMalzeme(true, true), false); c.sortingOrder = -30; COModel.Koy(esyaT, "cezve", new Vector3(1.48f, 0, .1f), -24); COModel.Koy(esyaT, "teneke3", new Vector3(2.95f, 0, .1f), -12);
        }

        // ---------------- kamera ----------------
        const float EvBoy = .94f;      // ana sayfada biraz yaklasilir; soldaki musteri de sagdaki semaver de kadrajda kalir
        Vector2 Hesapla(Bakis b) { if (b == Bakis.Bolum) return new Vector2(0, H); float boy = H * EvBoy; return new Vector2(TezY + (.5f - evTez) * boy, boy); }
        float evTez = .442f; public float EvTez { set { if (Mathf.Abs(value - evTez) < .001f) return; evTez = value; if (Simdi != Bakis.Ev) return; if (hareket != null) { StopCoroutine(hareket); hareket = StartCoroutine(Yuru(Hesapla(Bakis.Ev), .35f)); } else { pen = Hesapla(Bakis.Ev); Uygula(); } } }     // ana sayfada tezgah ustunun ekrandaki yuksekligi (alttan oran)
        // ana sayfa olculeri, ekranin altindan oran. OnOran: tezgah ustunden y birim asagidaki, z derinligindeki noktanin ekrandaki yeri
        float OnOran(float tez, float y, float z) { float boy = H * EvBoy, f = D / (D + z), a = (.970f - tez) * boy; return tez - (a * (f - 1) + y * f) / boy; }
        // asili tabelanin ust kenari verilir; tezgah, ortusunun sacagi tam orada bitecek yukseklige gelir
        public void EvTabela(float ust) { float t = ust + .07f; for (int i = 0; i < 4; i++) t += ust - OnOran(t, 1.12f * K, -2.16f * K); EvTez = Mathf.Clamp(t, .30f, .70f); }
        public float EvOn(float y) => OnOran(evTez, y * K, -2.1f * K);          // tezgahin on kenarinda bir nokta (kancalar)
        public float EvBasUst => OnOran(evTez, -3.2f * KK, 5.35f);              // en uzun sapkanin tepesi (logo bunun ustunde kalir)
        void Uygula()
        {
            float boy = pen.y, ust = pen.x + boy * .5f, yc = ust - .7f * boy / 23.4f, en = boy * Screen.width / Mathf.Max(1f, Screen.height), n = Kam.nearClipPlane, k = n / D;
            Kam.transform.position = new Vector3(0, yc, -D) + sarsinti; Kam.projectionMatrix = Matrix4x4.Frustum(-en * .5f * k, en * .5f * k, (pen.x - boy * .5f - yc) * k, (ust - yc) * k, n, Kam.farClipPlane);
            float ev = Mathf.InverseLerp(H, H * EvBoy, boy); if (semT != null) { var sp = semT.localPosition; sp.x = 5.4f - 1.36f * KK - .24f * ev; semT.localPosition = sp; sp = susT.localPosition; sp.x = -5.4f + .95f * KK + .26f * ev; susT.localPosition = sp; }
            const float zA = 16; float oA = (D + zA) / D, g = boy * COSutun.Oran * oA * 1.10f, h = g * 1920f / 1080f, yu = yc + (ust - yc) * oA + .25f; float kay = G != null ? G.kay : 0; arkaT.position = new Vector3(0, yu - h, zA); arkaT.localScale = new Vector3(g, h, 1); arkaM.SetVector("uUv", new Vector4(1, 1, 0, kay));
        }
        public void Git(Bakis b, float sure)
        {
            Simdi = b; RafGit(b == Bakis.Bolum, sure); if (hareket != null) StopCoroutine(hareket); var h = Hesapla(b); if (sure <= 0 || COSave.reduceMotion) { pen = h; Uygula(); hareket = null; return; } hareket = StartCoroutine(Yuru(h, sure));
        }
        // bolume girerken raflar (dolapla birlikte) asagidan yukselir, eve donerken iner
        float rafK; Coroutine rafGel;
        void RafGit(bool gel, float sure) { if (rafGel != null) StopCoroutine(rafGel); rafGel = null; float h = gel ? 1 : 0; if (sure <= 0 || COSave.reduceMotion || rafK == h) { rafK = h; RafBitti(gel); return; } evT.gameObject.SetActive(true); rafT.gameObject.SetActive(true); rafT.localPosition = new Vector3(0, -(1 - rafK) * H * .80f, 0); rafGel = StartCoroutine(RafYol(h, gel, sure * .82f)); }
        IEnumerator RafYol(float h, bool gel, float sure) { float a = rafK; yield return COAnim.Run(sure, t => { rafK = Mathf.Lerp(a, h, gel ? COAnim.OutCubic(t) : COAnim.InOutCubic(t)); rafT.localPosition = new Vector3(0, -(1 - rafK) * H * .80f, 0); }); rafGel = null; RafBitti(gel); }
        void RafBitti(bool gel) { rafT.localPosition = Vector3.zero; rafT.gameObject.SetActive(gel); evT.gameObject.SetActive(!gel); }
        IEnumerator Yuru(Vector2 h, float sure) { var a = pen; yield return COAnim.Run(sure, t => { pen = Vector2.Lerp(a, h, COAnim.InOutCubic(t)); Uygula(); }); hareket = null; }

        float sars, sarsG, buharT, kapakT, kapakG; public void Sars(float guc, float sure = .3f) { if (COSave.reduceMotion) return; sars = sure; sarsG = guc; }
        void Update()
        {
            float dt = COTime.Dt; Shader.SetGlobalFloat(gZ, COTime.T % 3600f);
            if (Screen.width != sonW || Screen.height != sonH || COKenar.Ust != sonUst) { sonW = Screen.width; sonH = Screen.height; Yerles(); if (hareket == null) pen = Hesapla(Simdi); Uygula(); }
            if (sars > 0) { sars -= dt; sarsinti = (Vector3)Random.insideUnitCircle * sarsG * Mathf.Clamp01(sars * 4); if (sars <= 0) sarsinti = Vector3.zero; if (hareket == null) Uygula(); }
            // semaver kaynar: demligin kapagi tikirdar, emzikten ve kapaktan buhar cikar
            kapakT -= dt; if (kapakT <= 0) { kapakT = Random.Range(1.6f, 4.2f); kapakG = COSave.reduceMotion ? 0 : 1; }
            kapakG = Mathf.MoveTowards(kapakG, 0, dt * 1.5f); float q = kapakG > 0 ? Mathf.Abs(Mathf.Sin(COTime.T * 38)) * kapakG : 0; demKapak.localPosition = new Vector3(0, 2.90f + .755f * .92f + q * .075f, 0); demKapak.localRotation = Quaternion.Euler(q * 5, 0, Mathf.Sin(COTime.T * 31) * 4 * kapakG);
            buharT -= dt; if (buharT <= 0 && !Sira) { buharT = COSave.reduceMotion ? .5f : .20f; float s = semT.lossyScale.x; COEfekt.Tel(semT.TransformPoint(new Vector3(.94f, 3.62f, 0)), .52f * s * 1.3f, 1.2f); if (kapakG > 0) COEfekt.Buhar(semT.TransformPoint(new Vector3(0, 3.95f, 0)), 1, .2f, .5f * s, .5f); }
        }

        // ---------------- donusumler ----------------
        // ekran noktasi -> z = 0 duzlemi (oyun duzlemi); pencere dogrusal eslenir
        public Vector3 Duzlem(Vector2 s) { float en = pen.y * Screen.width / Mathf.Max(1f, Screen.height); return new Vector3((s.x / Mathf.Max(1, Screen.width) - .5f) * en, pen.x + (s.y / Mathf.Max(1, Screen.height) - .5f) * pen.y, 0); }
        // ayni ekran noktasina dusen, istenen derinlikteki nokta
        public Vector3 Izdus(Vector3 p, float z) { var c = new Vector3(0, Yc, -D); return c + (p - c) * ((D + z) / (D + p.z)); }
        public float Yc => pen.x + pen.y * .5f - .7f * pen.y / 23.4f;
        // bolum gorunumundeki kameraya gore (ev gorunumu ya da gecis sirasinda da ayni kalir)
        public Vector3 IzdusB(Vector3 p, float z) { var c = new Vector3(0, Ust - .7f * H / 23.4f, -D); return c + (p - c) * ((D + z) / (D + p.z)); }
    }
}
