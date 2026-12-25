using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // 3.0: tezgahin oteki yanindaki musteriler. Uc tabure vardir; biten cay raftan tezgaha gider, musteri alir, icer, sevinir ve yerini sonrakine birakir.
    // SIPARIS KURALI (25 Ara 2026): siradan bolumde kimse onceden siparis vermez; cay hazir olunca siradaki musteri el kaldirir, balonunda TAM O cay gorunur ve onu icer.
    // Onceden istenen cay yalniz "Sira Bende!" bolumlerindedir (numarali fis). Balon ile icilen cay hicbir zaman farkli olmaz.
    // Her musteri canak canak parcalardan kurulur (tools/art3/kisi.py): govde, bas, sac/sapka, yuz, iki kemikli kollar.
    public class COMusteri : MonoBehaviour
    {
        public static COMusteri I; const float Z = 5.35f, Bz = 1.62f, L1 = .74f, L2 = .82f; Transform tezgah;

        public class Tip { public string ad, gv, bas, sac, sapka, biyik, sakal, gozluk, ten, gvt, kolt, sact, sapkat, gozlukt, atki, ponpon; public string[] giysi; }
        static readonly Tip[] tipler =
        {
            new Tip { ad = "dede", ten = "F0C09C", gv = "gv_yelek", gvt = "6B4A34", kolt = "F6F0E4", bas = "bas_e", sac = "sac_kel", sact = "F2EEE6", sapka = "kasket", sapkat = "7D7466", biyik = "biyik", giysi = new[] { "6B4A34", "3E5A4C", "4A4E66" } },
            new Tip { ad = "teyze", ten = "F2C8A6", gv = "gv_hirka", gvt = "7E5BA6", bas = "bas_k", sact = "6E5A4C", sapka = "yazma", sapkat = "A03A5E", gozluk = "gozluk", gozlukt = "B8893A", giysi = new[] { "7E5BA6", "3F7F78", "B5653A" } },
            new Tip { ad = "balikci", ten = "DDA57C", gv = "gv_kazak", gvt = "27456B", bas = "bas_e", sac = "sac_kel", sact = "4A3527", sapka = "bere", sapkat = "D8602C", ponpon = "F6E7C8", sakal = "sakal", biyik = "biyik", giysi = new[] { "27456B", "5B6B3A", "6E3030" } },
            new Tip { ad = "ogrenci", ten = "F6D0B0", gv = "gv_kazak", gvt = "C8403A", bas = "bas_k", sac = "sac_uzun", sact = "6A3B22", atki = "F0B93C", giysi = new[] { "C8403A", "3C7FB0", "4E8F5A" } },
            new Tip { ad = "delikanli", ten = "E2AE86", gv = "gv_hirka", gvt = "3F7A5A", bas = "bas_e", sac = "sac_kivir", sact = "2B1C16", gozluk = "gozluk", gozlukt = "22222A", giysi = new[] { "3F7A5A", "8A5A3A", "46618C" } },
            new Tip { ad = "usta", ten = "E6B48E", gv = "gv_yelek", gvt = "2F6E73", kolt = "EFE6D4", bas = "bas_e", sac = "sac_kisa", sact = "33241C", biyik = "biyik", giysi = new[] { "2F6E73", "7A3B3B", "4C4438" } },
            new Tip { ad = "gezgin", ten = "F7D6BC", gv = "gv_yelek", gvt = "C9A24E", kolt = "8FB7D9", bas = "bas_k", sac = "sac_uzun_s", sact = "E0B35A", sapka = "hasir", sapkat = "D8574A", giysi = new[] { "C9A24E", "6FA38C", "D98A9A" } },
            new Tip { ad = "hanim", ten = "EFC09A", gv = "gv_hirka", gvt = "D9713F", bas = "bas_k", sac = "sac_topuz", sact = "241814", giysi = new[] { "D9713F", "B0456B", "3B6EA5" } },
        };

        class Kisi
        {
            public Tip t; public Transform kok, bas; public readonly Transform[] ust = new Transform[2], alt = new Transform[2]; public GameObject gozA, gozK, agizG, agizA, agizO; public Transform kas;
            public Vector3[] el = new Vector3[2], elH = new Vector3[2]; public float[] avuc = new float[2]; public float yaw, pit, yawH, pitH, rol, kirp = 2, kirpS, bakT, ziplaT = -1, sevinc, faz, donus; public float ortaX, x, z, y; public int koltuk = -1; public bool mesgul, gidiyor, agzAcik; public Vector3? bak;
            public GameObject balon; public float balonT; public int istek, sira = -1; public Transform halka; public bool evde;
        }
        readonly Kisi[] koltuk = new Kisi[3]; readonly List<COGlass>[] sira = { new List<COGlass>(), new List<COGlass>(), new List<COGlass>() }; readonly List<Kisi> hepsi = new List<Kisi>(); int sonTip = -1; float KS => CODunya.I.KK * 1.13f * CODunya.I.KisiK;     // sirali bolumde kisa ekranda biraz kuculurler: siparis seridi yuzlerine binmez
        public Vector3? Ilgi;                                  // herkesin baktigi yer (dokulen bardak)

        public static void Kur(Transform tezgah) { var g = new GameObject("Musteriler"); g.transform.SetParent(tezgah, false); I = g.AddComponent<COMusteri>(); I.tezgah = tezgah; }

        // "Sira Bende!": semaver yok, uc musteri tezgaha yayilir ve her birinin saginda buyuk numarali sira fisi durur
        float KoltukX(int i) { if (CODunya.I.Sira) return (i - 1) * 3.74f - .60f * KS; float kk = CODunya.I.KK; bool sus = CODunya.I.SusVar; float sag = 5.4f - 2.72f * kk, sol = -5.4f + (sus ? 1.85f * kk : .05f), en = (sag - sol) / 3f; return sol + en * (i + .5f); }
        public void Yerles() { for (int i = 0; i < 3; i++) if (koltuk[i] != null) { koltuk[i].ortaX = KoltukX(i); if (!koltuk[i].mesgul) koltuk[i].x = koltuk[i].ortaX; koltuk[i].kok.localScale = Vector3.one * KS; } for (int i = 0; i < 3; i++) if (!evEl[i]) EvKoy(i); }

        // ---------------- kurulum ----------------
        static Material M(string h) => COModel.Malzeme(COColors.Hex(h));
        Kisi Yap(int ti)
        {
            var t = tipler[ti]; var k = new Kisi { t = t, faz = Random.value * 9 }; var g = new GameObject("Musteri_" + t.ad); g.transform.SetParent(transform, false); k.kok = g.transform; k.kok.localScale = Vector3.one * KS; string gs = t.giysi[Random.Range(0, t.giysi.Length)], kol = t.kolt ?? gs;
            COModel.Koy(k.kok, t.gv, Vector3.zero, 0, 1, M(gs)); if (t.atki != null) COModel.Koy(k.kok, "atki", Vector3.zero, 0, 1, M(t.atki)); var b = new GameObject("Bas").transform; b.SetParent(k.kok, false); b.localPosition = new Vector3(0, Bz, 0); k.bas = b;
            COModel.Koy(b, t.bas, Vector3.zero, 0, 1, M(t.ten)); k.gozA = Kucuk(b, "goz_a", "FFFFFF"); k.gozK = Kucuk(b, "goz_k", "FFFFFF"); k.kas = Kucuk(b, "kas", t.ad == "dede" ? "D9D2C6" : t.ad == "gezgin" ? "B98A40" : t.sact).transform; k.agizG = Kucuk(b, "agiz_g", "FFFFFF"); k.agizA = Kucuk(b, "agiz_a", "FFFFFF"); k.agizO = Kucuk(b, "agiz_o", "FFFFFF");
            if (t.sac != null) COModel.Koy(b, t.sac, Vector3.zero, 0, 1, M(t.sact)); if (t.sapka != null) COModel.Koy(b, t.sapka, Vector3.zero, 0, 1, M(t.sapkat)); if (t.ponpon != null) COModel.Koy(b, "ponpon", Vector3.zero, 0, 1, M(t.ponpon)); if (t.biyik != null) Kucuk(b, t.biyik, t.sact); if (t.sakal != null) COModel.Koy(b, t.sakal, Vector3.zero, 0, 1, M(t.sact), false); if (t.gozluk != null) Kucuk(b, t.gozluk, t.gozlukt);
            for (int i = 0; i < 2; i++) { k.ust[i] = COModel.Koy(k.kok, "kol_ust", Vector3.zero, 0, 1, M(kol)).transform; k.alt[i] = COModel.Koy(k.kok, "kol_alt", Vector3.zero, 0, 1, M(kol)).transform; COModel.Koy(k.alt[i], "el", Vector3.zero, 0, 1, M(t.ten)); k.el[i] = k.elH[i] = Dur(i); }
            Yuz(k, true, 0); hepsi.Add(k); return k;
        }
        static GameObject Kucuk(Transform b, string m, string renk) => COModel.Koy(b, m, Vector3.zero, 0, 1, M(renk), false).gameObject;
        static Vector3 Dur(int i) => new Vector3(i == 0 ? -.48f : .48f, .66f, -.74f);     // eller tezgahin kenarinda
        static void Yuz(Kisi k, bool acik, int agiz) { k.gozA.SetActive(acik); k.gozK.SetActive(!acik); k.agizG.SetActive(agiz == 0); k.agizA.SetActive(agiz == 1); k.agizO.SetActive(agiz == 2); }

        // ---------------- bolum akisi ----------------
        // yeni bolum: koltuklar dolar, herkes bir cay ister
        List<int> renkler = new List<int>(); int servisN;
        int[] siraR; int siraVerilen; bool kutla; float kutT;
        public void BolumBasla(List<int> istekler, int[] sira_ = null) { renkler = new List<int>(istekler); siraR = sira_; CODunya.I.SiraKipi(sira_ != null); siraVerilen = 0; kutla = false; sonKoltuk = -1; StopAllCoroutines(); foreach (var k in hepsi) if (k.evde) { Birak(k); k.evde = false; } servisN = 0; for (int i = 0; i < 3; i++) { sira[i].Clear(); calisan[i] = false; } foreach (var k in hepsi.ToArray()) if (k.koltuk < 0 || k.gidiyor || k.mesgul) Sil(k); for (int i = 0; i < 3; i++) { if (koltuk[i] == null) Gelsin(i, .15f * i, true); else { var k = koltuk[i]; k.sira = -1; k.mesgul = false; k.sevinc = 0; k.elH[0] = Dur(0); k.elH[1] = Dur(1); } } for (int i = 0; i < 3; i++) IstekKoy(koltuk[i]); }
        // ana sayfada istek balonu yok; bolume girince belirir
        public void Istekler(bool v) { Ev(!v); siraVerilen = 0; for (int i = 0; i < 3; i++) if (koltuk[i] != null && v) { koltuk[i].istek = 0; koltuk[i].sira = -1; } foreach (var k in v ? Soldan() : hepsi.ToArray()) { if (!v) { if (k.balon != null) Destroy(k.balon); k.balon = null; k.istek = 0; } else if (k.istek == 0 && !k.mesgul && k.koltuk >= 0) IstekKoy(k); } }
        void Sil(Kisi k) { hepsi.Remove(k); for (int i = 0; i < 3; i++) if (koltuk[i] == k) koltuk[i] = null; if (k.kok != null) Destroy(k.kok.gameObject); if (k.balon != null) Destroy(k.balon); }
        void Gelsin(int i, float bekle, bool hizli)
        {
            int ti; int deneme = 0; do { ti = Random.Range(0, tipler.Length); deneme++; } while (deneme < 40 && (ti == sonTip || hepsi.Exists(q => q.t == tipler[ti]))); sonTip = ti; var k = Yap(ti); koltuk[i] = k; k.koltuk = i; k.ortaX = KoltukX(i); bool sol = i == 0 || (i == 1 && Random.value < .5f); k.x = sol ? -9.5f : 9.5f; k.z = Z + 2.2f; if (hizli && CODunya.I.Simdi == CODunya.Bakis.Ev) { k.x = k.ortaX; k.z = Z; return; } StartCoroutine(Yurusun(k, bekle, k.ortaX, false));
        }
        IEnumerator Yurusun(Kisi k, float bekle, float hx, bool git)
        {
            k.mesgul = true; if (bekle > 0) yield return COTime.Wait(bekle); if (k.kok == null) yield break; float x0 = k.x, z0 = k.z, sure = Mathf.Clamp(Mathf.Abs(hx - x0) / 7.5f, .5f, 1.5f), yon = Mathf.Sign(hx - x0);
            if (COSave.reduceMotion) { k.x = hx; k.z = git ? Z + 2.2f : Z; k.mesgul = false; if (git) Sil(k); yield break; }
            if (git) yield return COAnim.Run(.22f, t => { k.z = Mathf.Lerp(z0, Z + 2.2f, t); k.donus = yon * 55 * t; });
            yield return COAnim.Run(sure, t => { k.x = Mathf.Lerp(x0, hx, git ? COAnim.InCubic(t) * .5f + t * .5f : COAnim.OutCubic(t) * .5f + t * .5f); k.donus = yon * 55 * (git ? 1 : 1 - Mathf.SmoothStep(0, 1, (t - .75f) / .25f)); k.y = Mathf.Abs(Mathf.Sin(t * sure * 9)) * .16f; });
            k.y = 0; if (git) { Sil(k); yield break; } yield return COAnim.Run(.22f, t => { k.z = Mathf.Lerp(Z + 2.2f, Z, COAnim.OutCubic(t)); }); k.donus = 0; k.mesgul = false; if (CODunya.I.Simdi == CODunya.Bakis.Bolum) COAudio.Play("sfx_zil", .28f, .08f); Merhaba(k); IstekKoy(k);
        }
        void Merhaba(Kisi k) { if (Random.value < .6f) StartCoroutine(Salla(k)); }
        IEnumerator Salla(Kisi k) { yield return COAnim.Run(1.0f, t => { if (k.mesgul) return; float a = Mathf.Sin(Mathf.Clamp01(t * 1.2f) * Mathf.PI); k.elH[1] = Vector3.Lerp(Dur(1), new Vector3(.98f + Mathf.Sin(t * 22) * .16f, 1.98f, -.42f), a); k.avuc[1] = a; k.agzAcik = a > .3f; }); k.elH[1] = Dur(1); k.avuc[1] = 0; k.agzAcik = false; }

        // ---------------- istek balonu: canla istenen cay ----------------
        void IstekKoy(Kisi k)
        {
            if (k == null) return; if (k.balon != null) Destroy(k.balon); k.balon = null; k.istek = 0; int eski = k.sira; k.sira = -1; if (CODunya.I.Simdi == CODunya.Bakis.Ev) return;
            if (siraR != null) { siraVerilen = Mathf.Max(siraVerilen, COBoard.I.SiraN); if (eski >= COBoard.I.SiraN) k.sira = eski; else { if (siraVerilen >= siraR.Length) return; k.sira = siraVerilen++; } k.istek = siraR[k.sira]; k.balon = BalonYap(k.istek, k.sira + 1, k); return; }
            int i = k.koltuk; if (i >= 0 && sira[i].Count > 0 && sira[i][0] != null) Benim(k, sira[i][0].Renk);      // onune cay gelmis (ya da geliyor)
        }
        // siradan bolum: hazir olan cayin sahibi. Balonda o cay belirir, musteri el kaldirip cagirir
        void Benim(Kisi k, int renk)
        {
            if (k.istek == renk && k.balon != null) return; if (k.balon != null) Destroy(k.balon); k.istek = renk; k.balonT = COTime.T; k.balon = BalonYap(renk, 0, k); if (!COSave.reduceMotion) StartCoroutine(Cagir(k));
        }
        IEnumerator Cagir(Kisi k) { yield return COAnim.Run(.75f, t => { if (k.mesgul || k.kok == null) return; float a = Mathf.Sin(Mathf.Clamp01(t * 1.1f) * Mathf.PI); k.elH[1] = Vector3.Lerp(Dur(1), new Vector3(.86f + Mathf.Sin(t * 20) * .10f, 2.12f, -.42f), Mathf.Clamp01(a * 1.5f)); k.avuc[1] = a; k.agzAcik = a > .3f; }); if (k.kok == null || k.mesgul) yield break; k.elH[1] = Dur(1); k.avuc[1] = 0; k.agzAcik = false; }
        // bos beklerken: parmaklariyla tezgahi tikirdatir
        IEnumerator Tikirdat(Kisi k) { yield return COAnim.Run(1.3f, t => { if (k.mesgul || k.kok == null) return; k.elH[0] = Dur(0) + new Vector3(0, Mathf.Abs(Mathf.Sin(t * 26)) * .10f * Mathf.Clamp01(t * 5) * Mathf.Clamp01((1 - t) * 5), 0); }); if (k.kok != null && !k.mesgul) k.elH[0] = Dur(0); }
        // soldan saga oturanlar (sirali kipte 1, 2, 3 soldan dagitilir)
        Kisi[] Soldan() { var l = new List<Kisi>(); for (int i = 0; i < 3; i++) if (koltuk[i] != null) l.Add(koltuk[i]); return l.ToArray(); }
        // sira fisi: ustu bordo ve buyuk numara, alti krem ve istenen cay; sirasi gelenin arkasinda altin isik yanar
        GameObject FisYap(int renk, int no, Kisi k)
        {
            var g = new GameObject("Fis"); g.transform.SetParent(tezgah, false); SpriteRenderer S(string ad, Sprite s, Color c, Vector3 p, float en, int sr) { var o = new GameObject(ad); o.transform.SetParent(g.transform, false); var r = o.AddComponent<SpriteRenderer>(); r.sharedMaterial = COArt.SpriteMat; r.sprite = s; r.color = c; r.sortingOrder = sr; o.transform.localPosition = p; o.transform.localScale = Vector3.one * (en / s.bounds.size.x); return r; }
            k.halka = S("Isik", COArt.Get("sira_isik"), Color.white, new Vector3(0, 0, .03f), 2.39f, 479).transform; S("Zemin", COArt.Get("sira_fis"), Color.white, Vector3.zero, 1.62f, 482); S("Cay", COArt.Get("glass_mask"), Liquid.ColorOf(renk), new Vector3(0, -.54f, -.01f), .52f, 483); S("Cam", COArt.Get("glass"), Color.white, new Vector3(0, -.51f, -.02f), .52f, 484); if (COSave.colorblind) S("Simge", COArt.Icon("sym" + renk), Color.white, new Vector3(0, -.54f, -.03f), .30f, 485);
            for (int i = 0; i < 2; i++) { var o = new GameObject("No"); o.transform.SetParent(g.transform, false); o.transform.localPosition = new Vector3(0, i == 0 ? .575f : .62f, -.04f - .01f * i); var tm = o.AddComponent<TextMesh>(); tm.font = COArt.BoldFont; var mr = o.GetComponent<MeshRenderer>(); mr.sharedMaterial = COArt.BoldFont.material; mr.sortingOrder = 486 + i; tm.fontSize = 120; tm.characterSize = .078f; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center; tm.color = i == 0 ? COColors.Hex("46080F") : COColors.Hex("FFF1D6"); tm.text = no.ToString(); }
            g.transform.localScale = Vector3.zero; return g;
        }
        GameObject BalonYap(int renk, int no, Kisi k)
        {
            if (no > 0) return FisYap(renk, no, k);
            var g = new GameObject("Istek"); g.transform.SetParent(tezgah, false); SpriteRenderer S(string ad, Sprite s, Color c, Vector3 p, float en, int sr) { var o = new GameObject(ad); o.transform.SetParent(g.transform, false); var r = o.AddComponent<SpriteRenderer>(); r.sharedMaterial = COArt.SpriteMat; r.sprite = s; r.color = c; r.sortingOrder = sr; o.transform.localPosition = p; o.transform.localScale = Vector3.one * (en / s.bounds.size.x); return r; }
            var krem = COColors.Hex("FFF8EA"); S("Golge", COArt.Get("fx_soft"), new Color(.1f, .04f, .01f, .42f), new Vector3(.03f, -.07f, .02f), 1.62f, 480); S("Kuyruk2", COArt.Circle, krem, new Vector3(-.60f, -.52f, 0), .15f, 482); S("Kuyruk1", COArt.Circle, krem, new Vector3(-.44f, -.38f, 0), .26f, 482); S("Zemin", COArt.Circle, krem, Vector3.zero, 1.10f, 482);
            var c = Liquid.ColorOf(renk); S("Cay", COArt.Get("glass_mask"), c, new Vector3(0, -.03f, -.01f), .42f, 483); var cam = S("Cam", COArt.Get("glass"), Color.white, new Vector3(0, 0, -.02f), .42f, 484); if (COSave.colorblind) S("Simge", COArt.Icon("sym" + renk), Color.white, new Vector3(0, -.02f, -.03f), .24f, 485);
            g.transform.localScale = Vector3.zero; return g;
        }

        // ---------------- servis ----------------
        public Vector3 TezgahYeri(int i) => new Vector3(KoltukX(i) + .02f, CODunya.I.TezY, 3.75f);
        public float ServisOlcek => .335f * KS;

        // biten cay: sirali bolumde isteyene, siradan bolumde siradaki musteriye gider (soldan saga doner; bos oturan once)
        int sonKoltuk = -1;
        public void Al(COGlass g, int renk)
        {
            renkler.Remove(renk); int en = -1; float puan = -99;
            for (int i = 0; i < 3; i++)
            {
                var k = koltuk[i]; float p = -sira[i].Count * 5; if (k == null || k.mesgul) p -= 3;
                if (siraR != null) { if (k != null && k.istek == renk && !k.mesgul) p += 20 - k.sira * .2f; p -= Mathf.Abs(KoltukX(i) - g.Home.x) * .05f; } else p -= (i - sonKoltuk - 1 + 6) % 3 * .5f;
                if (p > puan) { puan = p; en = i; }
            }
            sonKoltuk = en; sira[en].Add(g); var m = koltuk[en]; if (siraR == null && m != null && !m.mesgul && sira[en].Count == 1) Benim(m, renk); StartCoroutine(Getir(g, en, renk));
        }
        public bool Bekleyen { get { foreach (var s in sira) if (s.Count > 0) return true; return false; } }

        IEnumerator Getir(COGlass g, int i, int renk)
        {
            yield return COTime.Wait(.78f); if (g == null || !g.Done) { sira[i].Remove(g); yield break; } g.ServisBasla(); servisN++;
            var D = CODunya.I; Vector3 a = g.transform.position, h = TezgahYeri(i) + new Vector3(0, 2.11f * ServisOlcek, 0); if (sira[i].Count > 1) h.x += .62f * KS; float s0 = g.Scale, s1 = ServisOlcek; var tb = g.SaucerTransform; var on = D.IzdusB(a + new Vector3(0, .7f * s0, 0), -4.2f); var ust = D.IzdusB(new Vector3(Mathf.Lerp(a.x, h.x, .75f), D.TezY + 3.4f * D.K, 0), -3.6f); COAudio.Play("sfx_kalk", .5f, .05f);
            yield return COAnim.Run(COSave.reduceMotion ? .3f : .62f, t =>
            {
                if (g == null) return; float e = COAnim.InOutCubic(t); Vector3 p = Bezier(a, on, ust, h, e); float s = Mathf.Lerp(s0, s1, COAnim.OutCubic(Mathf.Clamp01(t * 1.15f))); g.transform.position = p; g.transform.localScale = Vector3.one * s; tb.position = p - new Vector3(0, 2.11f * s, 0); tb.localScale = Vector3.one * s;
            });
            if (g == null) yield break; COAudio.Play("sfx_tabak", .6f, .06f); g.Calkala(1.6f); COEfekt.Halka(h - new Vector3(0, 2.0f * s1, .5f), 1.5f, new Color(1, .95f, .82f, .5f), .4f); g.Masada = true; if (!calisan[i]) StartCoroutine(Sirala(i));
        }
        static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t) { float u = 1 - t; return u * u * u * a + 3 * u * u * t * b + 3 * u * t * t * c + t * t * t * d; }

        // koltugun sirasi: tezgaha inen caylar teker teker icilir
        readonly bool[] calisan = new bool[3];
        IEnumerator Sirala(int i)
        {
            calisan[i] = true; while (sira[i].Count > 0) { var g = sira[i][0]; if (g == null) { sira[i].RemoveAt(0); continue; } if (!g.Masada) { yield return null; continue; } yield return Icsin(i, g, g.Renk); sira[i].Remove(g); } calisan[i] = false;
        }

        IEnumerator Icsin(int i, COGlass g, int renk)
        {
            float bekle = 0; while ((koltuk[i] == null || koltuk[i].mesgul) && bekle < 6) { bekle += COTime.Dt; yield return null; } var k = koltuk[i]; if (k == null || g == null) { sira[i].Remove(g); yield break; }
            if (siraR == null) { Benim(k, renk); float yas = COTime.T - k.balonT; if (yas < .6f) yield return COTime.Wait(.6f - yas); if (k.kok == null || g == null || !g.Servis) { sira[i].Remove(g); yield break; } }      // balon ile cay ayni: once gorunsun
            k.mesgul = true; bool istedi = k.istek == renk; if (k.balon != null) { COEfekt.Pirilti(k.balon.transform.position + Vector3.back, istedi ? COColors.Gold : COColors.Cream, istedi ? 12 : 4, .8f); Destroy(k.balon); k.balon = null; } k.istek = 0; k.sevinc = 1; k.ziplaT = 0; if (istedi) { COEfekt.Kalp(Bas(k) + new Vector3(.5f, .6f, -1), 3, KS); COAudio.Play("sfx_mutlu", .55f, .08f); }
            float s = ServisOlcek; var tb = g.SaucerTransform; Vector3 yer = TezgahYeri(i), g0 = g.transform.position, gh = yer + new Vector3(0, 2.11f * s, 0); int el = 1; k.bak = null;
            Vector3 Tut(Vector3 c) => k.kok.InverseTransformPoint(c + new Vector3(.60f * s, -.15f * s, .04f));
            // el uzanir
            yield return COAnim.Run(.34f, t => { if (g == null) return; g.transform.position = Vector3.Lerp(g0, gh, t); tb.position = g.transform.position - new Vector3(0, 2.11f * s, 0); k.elH[el] = Vector3.Lerp(Dur(el), Tut(g.transform.position), COAnim.OutCubic(t)); k.avuc[el] = t; k.pitH = 10 * t; });
            if (g == null) { Birak(k); yield break; } g.KasikYok(); var agizY = k.kok.TransformPoint(new Vector3(0, Bz + .29f, -.80f)); int birim = 4; COAudio.Play("sfx_kalk", .3f, .05f);
            Vector3 Merkez(float aci) { float r = aci * Mathf.Deg2Rad; return agizY - new Vector3(0, Mathf.Cos(r), Mathf.Sin(r)) * 2.02f * s; }
            // agza goturur
            yield return COAnim.Run(.46f, t => { if (g == null) return; float e = COAnim.InOutCubic(t), aci = 30 * e; var p = Vector3.Lerp(gh, Merkez(aci), e) + new Vector3(0, Mathf.Sin(e * Mathf.PI) * .12f, 0); g.transform.position = p; g.SetTiltX(aci); Cay(g, renk, birim); k.elH[el] = Tut(p); k.pitH = Mathf.Lerp(10, -6, e); k.agzAcik = false; });
            if (g == null) { Birak(k); yield break; } Yuz(k, false, 2); k.kirpS = 99; COAudio.Play("sfx_hop", .55f, .06f);
            yield return COAnim.Run(1.15f, t => { if (g == null) return; float aci = Mathf.Lerp(30, 84, COAnim.InOutCubic(t)); var p = Merkez(aci); g.transform.position = p; g.SetTiltX(aci); Cay(g, renk, Mathf.Lerp(4, .12f, t)); k.elH[el] = Tut(p); k.pitH = Mathf.Lerp(-6, -20, t); });
            if (g == null) { Birak(k); yield break; } g.RenderVis(new List<COGlass.LayerVis>()); yield return COAnim.Run(.40f, t => { if (g == null) return; float e = COAnim.InOutCubic(t), aci = 84 * (1 - e); var p = Vector3.Lerp(Merkez(aci), gh, e); g.transform.position = p; g.SetTiltX(aci); k.elH[el] = Tut(p); k.pitH = Mathf.Lerp(-20, 2, e); });
            if (g == null) { Birak(k); yield break; } g.SetTiltX(0); COAudio.Play("sfx_tabak", .45f, .08f, 1.15f); k.elH[el] = Dur(el); k.avuc[el] = 0; k.pitH = 0; Yuz(k, false, 1); k.sevinc = 1; k.ziplaT = 0; COEfekt.Buhar(agizY + new Vector3(0, 0, -.4f), 3, .3f, .4f * KS, .8f); COEfekt.Kalp(Bas(k) + new Vector3(0, .8f, -1), istedi ? 4 : 2, KS); COAudio.Play("sfx_ohh" + (k.t.bas == "bas_k" ? "k" : "e"), .5f, .06f);
            yield return COTime.Wait(.55f); if (g != null) { COEfekt.Pirilti(gh + Vector3.back, COColors.Gold, 7, .6f); COEfekt.Seker(gh + Vector3.back, 2, KS); var g_ = g; yield return COAnim.Run(.18f, t => { if (g_ == null) return; g_.transform.localScale = Vector3.one * s * (1 - t); tb.localScale = Vector3.one * s * (1 - t); }); if (g != null && g.Servis) g.ServisBitti(); }
            sira[i].Remove(g); k.sevinc = 0; Yuz(k, true, 0); k.kirpS = 0;
            // sonraki musteri: bekleyen cay ya da bitmemis renk varsa yer degisir
            bool gerek = sira[i].Count > 0 || renkler.Count > 0; if (gerek && !COBoard.I.Won) { koltuk[i] = null; k.koltuk = -1; k.gidiyor = true; StartCoroutine(Yurusun(k, .1f, i == 0 ? -9.8f : i == 2 ? 9.8f : (Random.value < .5f ? -9.8f : 9.8f), true)); Gelsin(i, .35f, false); } else { k.mesgul = false; IstekKoy(k); }
        }
        static readonly Color evRenk = COColors.Hex("962C11");      // ana sayfada gercek cay rengi: koyu kizil, kenarda turuncu isik (bolumdeki kirmizi, ayirt edilsin diye daha parlak)
        static void EvCayi(COGlass g, float birim) => g.RenderVis(new List<COGlass.LayerVis> { new COGlass.LayerVis { c = evRenk, h = birim, sym = Liquid.Tavsan } });
        static void Cay(COGlass g, int renk, float birim) => g.RenderVis(new List<COGlass.LayerVis> { new COGlass.LayerVis { c = Liquid.ColorOf(renk), h = birim, sym = renk } });
        void Birak(Kisi k) { k.mesgul = false; k.sevinc = 0; k.elH[0] = Dur(0); k.elH[1] = Dur(1); k.avuc[0] = k.avuc[1] = 0; k.pitH = 0; k.kirpS = 0; Yuz(k, true, 0); }
        Vector3 Bas(Kisi k) => k.bas.position + new Vector3(0, .55f * KS, 0);

        // ---------------- ana sayfa: herkesin onunde bir cay durur, arada bir yudumlarlar, bitince Usta tazeler ----------------
        readonly COGlass[] evCay = new COGlass[3]; readonly float[] evDolu = { 3.7f, 2.9f, 3.4f }, evTel = new float[3]; readonly bool[] evEl = new bool[3]; float evT = 2; bool ev;
        void Ev(bool v)
        {
            if (v == ev && (!v || evCay[0] != null)) return; ev = v; if (v && siraR != null) { siraR = null; CODunya.I.SiraKipi(false); } for (int i = 0; i < 3; i++) { if (evCay[i] != null) StartCoroutine(EvKaldir(evCay[i])); evCay[i] = null; evEl[i] = false; } if (!v) return;
            evT = 1.8f; for (int i = 0; i < 3; i++) { var g = COGlass.Create(transform, 30 + i); g.Servis = g.Masada = true; g.SetSort(300 + i * 10); evCay[i] = g; if (evDolu[i] < 1.2f) evDolu[i] = 3.7f; EvKoy(i); }
        }
        IEnumerator EvKaldir(COGlass g) { float s = g.transform.localScale.x; yield return COAnim.Run(.18f, t => { if (g == null) return; g.transform.localScale = g.SaucerTransform.localScale = Vector3.one * s * (1 - t); }); if (g != null) Destroy(g.gameObject); }
        Vector3 EvYer(int i) => TezgahYeri(i) + new Vector3(.88f * KS, 2.11f * ServisOlcek, -.15f);
        void EvKoy(int i) { var g = evCay[i]; if (g == null) return; float s = ServisOlcek; var h = EvYer(i); g.transform.position = h; g.transform.localScale = g.SaucerTransform.localScale = Vector3.one * s; g.SaucerTransform.position = h - new Vector3(0, 2.11f * s, 0); g.SetTiltX(0); EvCayi(g, evDolu[i]); }
        void EvGuncelle(float dt, bool sakin)
        {
            if (!ev) return; for (int i = 0; i < 3; i++) if (evCay[i] != null && !evEl[i] && evDolu[i] > .8f) { evTel[i] -= dt; if (evTel[i] <= 0) { evTel[i] = Random.Range(.5f, 1.1f); COEfekt.Tel(EvYer(i) + new Vector3(Random.Range(-.1f, .1f), (COGlass.LiquidBottom + evDolu[i] * COGlass.UnitH + .5f) * ServisOlcek, -.3f), .40f * KS, 1.5f, .30f); } }
            if (sakin) return; evT -= dt; if (evT > 0) return; evT = Random.Range(2.0f, 4.2f); int j = Random.Range(0, 3); var k = koltuk[j]; if (k != null && !k.mesgul && !k.gidiyor && evCay[j] != null && !evEl[j]) StartCoroutine(EvYudum(j, k, evCay[j]));
        }
        IEnumerator EvYudum(int i, Kisi k, COGlass g)
        {
            k.mesgul = k.evde = evEl[i] = true; k.bak = null; int el = 1; float s = ServisOlcek; Vector3 gh = EvYer(i); bool Yok() => !ev || g == null || k.kok == null; Vector3 Tut(Vector3 c) => k.kok.InverseTransformPoint(c + new Vector3(.60f * s, -.15f * s, .04f));
            yield return COAnim.Run(.46f, t => { if (Yok()) return; k.elH[el] = Vector3.Lerp(Dur(el), Tut(gh), COAnim.InOutCubic(t)); k.avuc[el] = t; k.pitH = 9 * t; k.yawH = -14 * t; }); if (Yok()) yield break;
            Vector3 agizY = k.kok.TransformPoint(new Vector3(0, Bz + .29f, -.80f)); Vector3 Merkez(float aci) { float r = aci * Mathf.Deg2Rad; return agizY - new Vector3(0, Mathf.Cos(r), Mathf.Sin(r)) * 2.02f * s; } float d0 = evDolu[i], d1 = Mathf.Max(.35f, d0 - Random.Range(.9f, 1.4f)), a0 = 26 + (4 - d0) * 9, a1 = 30 + (4 - d1) * 12;
            yield return COAnim.Run(.62f, t => { if (Yok()) return; float e = COAnim.InOutCubic(t), aci = a0 * e; var p = Vector3.Lerp(gh, Merkez(aci), e) + new Vector3(0, Mathf.Sin(e * Mathf.PI) * .12f, 0); g.transform.position = p; g.SetTiltX(aci); EvCayi(g, d0); k.elH[el] = Tut(p); k.pitH = Mathf.Lerp(9, -5, e); k.yawH = -14 * (1 - e); }); if (Yok()) yield break;
            Yuz(k, false, 2); k.kirpS = 99; yield return COAnim.Run(.95f, t => { if (Yok()) return; float aci = Mathf.Lerp(a0, a1, COAnim.InOutCubic(t)); var p = Merkez(aci); g.transform.position = p; g.SetTiltX(aci); EvCayi(g, Mathf.Lerp(d0, d1, t)); k.elH[el] = Tut(p); k.pitH = Mathf.Lerp(-5, -12, t); }); if (Yok()) yield break;
            evDolu[i] = d1; Yuz(k, false, 0); yield return COAnim.Run(.60f, t => { if (Yok()) return; float e = COAnim.InOutCubic(t), aci = a1 * (1 - e); var p = Vector3.Lerp(Merkez(aci), gh, e); g.transform.position = p; g.SetTiltX(aci); EvCayi(g, d1); k.elH[el] = Tut(p); k.pitH = Mathf.Lerp(-12, 3, e); }); if (Yok()) yield break;
            EvKoy(i); g.Calkala(.9f); COEfekt.Buhar(agizY + new Vector3(0, 0, -.4f), 2, .25f, .32f * KS, .6f); k.elH[el] = Dur(el); k.avuc[el] = 0; Yuz(k, false, 1); yield return COTime.Wait(.7f); if (k.kok == null) yield break; k.evde = false; Birak(k); evEl[i] = false;
            if (!Yok() && evDolu[i] < 1.2f) { evEl[i] = true; yield return COTime.Wait(.8f); if (Yok()) yield break; float b0 = evDolu[i]; COEfekt.Buhar(gh + new Vector3(0, 1.6f * s, -.3f), 5, .3f, .5f * KS, .8f); yield return COAnim.Run(.9f, t => { if (Yok()) return; evDolu[i] = Mathf.Lerp(b0, 3.8f, COAnim.InOutCubic(t)); g.Dalgala(.6f); EvCayi(g, evDolu[i]); }); evEl[i] = false; }
        }

        // geri alinan (artik tamam olmayan) bardak servisten cekilir
        public void Vazgec(COGlass g, int renk) { for (int i = 0; i < 3; i++) if (sira[i].Remove(g) && siraR == null) { var k = koltuk[i]; if (k != null && !k.mesgul) IstekKoy(k); } if (!renkler.Contains(renk)) renkler.Add(renk); }

        // bolum bitti: herkes kollarini kaldirir
        public void Kutla() { kutla = true; kutT = 2.7f; foreach (var k in hepsi) if (!k.gidiyor) StartCoroutine(Sevin(k, Random.Range(0, .25f))); }
        IEnumerator Sevin(Kisi k, float b)
        {
            yield return COTime.Wait(b); if (k.kok == null) yield break; if (k.balon != null) { Destroy(k.balon); k.balon = null; } k.sevinc = 1; Yuz(k, false, 1); k.kirpS = 99;
            yield return COAnim.Run(2.6f, t => { if (k.kok == null) return; if (k.ziplaT < 0 && !COSave.reduceMotion) k.ziplaT = 0; float a = Mathf.Clamp01(t * 6) * Mathf.Clamp01((1 - t) * 6), w = Mathf.Sin(t * 30 + k.faz) * .12f; if (k.mesgul) return; k.elH[0] = Vector3.Lerp(Dur(0), new Vector3(-.95f + w, 2.15f, -.2f), a); k.elH[1] = Vector3.Lerp(Dur(1), new Vector3(.95f + w, 2.15f, -.2f), a); k.avuc[0] = k.avuc[1] = a; }); if (k.kok == null) yield break; k.sevinc = 0; k.kirpS = 0; if (!k.mesgul) Yuz(k, true, 0);
        }
        // sirali kipte geri alma: balonlar kalan siraya gore yeniden dagitilir
        public void SiraYenile() { if (siraR == null) return; siraVerilen = COBoard.I.SiraN; foreach (var k in Soldan()) if (!k.mesgul && !k.gidiyor) { k.sira = -1; IstekKoy(k); } }
        // sirasi gelmeyen cay hazirlandi: siradaki musteri basini iki yana sallar
        public void SiraDegil() { foreach (var k in hepsi) if (k.sira == COBoard.I.SiraN && !k.mesgul) StartCoroutine(Hayir(k)); }
        IEnumerator Hayir(Kisi k) { yield return COAnim.Run(.9f, t => { k.yawH = Mathf.Sin(t * 20) * 24 * (1 - t); k.pitH = 4; k.bakT = .5f; k.kas.localPosition = new Vector3(0, -.05f * (1 - t), 0); }); }
        // hamle bitti / cikmaz: uzgun bakis
        public void Uzul() { foreach (var k in hepsi) if (!k.mesgul && !k.gidiyor) { k.pitH = 12; k.rol = Random.Range(-6f, 6f); } }

        // ---------------- her kare ----------------
        float nota, tikT = 3;
        void Update()
        {
            float dt = Mathf.Min(COTime.Dt, .05f), T = COTime.T; bool sakin = COSave.reduceMotion; float ks = KS;
            for (int q = hepsi.Count - 1; q >= 0; q--)
            {
                var k = hepsi[q]; if (k.kok == null) { hepsi.RemoveAt(q); continue; } if (!k.mesgul && k.koltuk >= 0) { k.x = Mathf.MoveTowards(k.x, k.ortaX, dt * 6); k.z = Mathf.MoveTowards(k.z, Z, dt * 6); }
                float zip = 0; if (k.ziplaT >= 0) { k.ziplaT += dt / .42f; if (k.ziplaT >= 1) k.ziplaT = -1; else if (!sakin) zip = Mathf.Sin(k.ziplaT * Mathf.PI) * .26f; } float nef = sakin ? 0 : Mathf.Sin(T * 2.1f + k.faz) * .010f; k.kok.localPosition = new Vector3(k.x, -.62f * ks + (k.y + zip) * ks, k.z); k.kok.localScale = new Vector3(ks * (1 - nef * .5f), ks * (1 + nef), ks * (1 - nef * .5f)); k.kok.localRotation = Quaternion.Euler(0, k.donus, sakin ? 0 : Mathf.Sin(T * .9f + k.faz) * .8f);
                // bakis: once dokulen bardak, yoksa arada bir baska yere
                Vector3? hedef = k.bak ?? (k.mesgul ? null : Ilgi); if (hedef.HasValue) { var d = hedef.Value - k.bas.position; k.yawH = Mathf.Clamp(Mathf.Atan2(d.x, -d.z) * Mathf.Rad2Deg * -1, -38, 38); k.pitH = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg * .55f, -10, 24); k.bakT = .8f; }
                else if (!k.mesgul) { k.bakT -= dt; if (k.bakT <= 0) { k.bakT = Random.Range(1.4f, 4.0f); k.yawH = Random.value < .35f ? 0 : Random.Range(-26f, 26f); k.pitH = Random.Range(-3f, 9f); k.rol = Random.Range(-5f, 5f); } } else if (k.koltuk >= 0) k.yawH = 0;
                float yk = 1 - Mathf.Exp(-dt * 7); k.yaw = Mathf.Lerp(k.yaw, k.yawH, yk); k.pit = Mathf.Lerp(k.pit, k.pitH, yk); k.bas.localRotation = Quaternion.Euler(k.pit, -k.yaw, k.rol * .6f);
                // goz kirpma ve agiz
                if (k.kirpS < 50) { k.kirp -= dt; if (k.kirp <= 0) { k.kirp = Random.Range(1.8f, 4.6f); k.kirpS = .12f; } if (k.kirpS > 0) { k.kirpS -= dt; k.gozA.transform.localScale = new Vector3(1, 1, 1); bool kap = k.kirpS > 0; if (k.sevinc < .5f) { k.gozA.SetActive(!kap); k.gozK.SetActive(kap); } } if (k.sevinc < .5f && !k.mesgul) { k.agizG.SetActive(!k.agzAcik); k.agizA.SetActive(k.agzAcik); k.agizO.SetActive(false); } }
                k.kas.localPosition = new Vector3(0, Mathf.Lerp(k.kas.localPosition.y, k.sevinc > .5f ? .055f : 0, yk), 0);
                for (int i = 0; i < 2; i++) { k.el[i] = k.mesgul && i == 1 ? k.elH[i] : Vector3.Lerp(k.el[i], k.elH[i], 1 - Mathf.Exp(-dt * 13)); Kol(k, i); }
                if (k.balon != null) { float o = KS * .98f; if (k.sira >= 0) { bool simdi = k.sira == COBoard.I.SiraN; o *= simdi ? 1.10f + (sakin ? 0 : .03f * Mathf.Sin(T * 4.2f)) : .94f; if (k.halka != null && k.halka.gameObject.activeSelf != simdi) k.halka.gameObject.SetActive(simdi); } k.balon.transform.localPosition = k.kok.localPosition + (k.sira >= 0 ? new Vector3(1.46f * ks, 2.02f * ks + (sakin ? 0 : Mathf.Sin(T * 1.7f + k.faz) * .03f), -.9f) : new Vector3(1.03f * ks, (2.62f - (CODunya.I.H < 20f ? .34f : 0)) * ks + (sakin ? 0 : Mathf.Sin(T * 1.7f + k.faz) * .05f), -.9f)); k.balon.transform.localScale = Vector3.one * Mathf.MoveTowards(k.balon.transform.localScale.x, o, dt * 5); }
            }
            if (kutla && !sakin) { kutT -= dt; if (kutT <= 0) { kutT = Random.Range(1.0f, 2.0f); if (hepsi.Count > 0) { var k = hepsi[Random.Range(0, hepsi.Count)]; if (!k.mesgul && !k.gidiyor && k.sevinc < .5f) StartCoroutine(Sevin(k, 0)); } } }
            if (!sakin && !kutla && CODunya.I.Simdi == CODunya.Bakis.Bolum) { tikT -= dt; if (tikT <= 0) { tikT = Random.Range(3.5f, 7f); var k = koltuk[Random.Range(0, 3)]; if (k != null && !k.mesgul && k.balon == null) StartCoroutine(Tikirdat(k)); } }
            EvGuncelle(dt, sakin);
            nota -= dt; if (nota <= 0) { nota = Random.Range(2.8f, 6f); if (!sakin && COSave.music && hepsi.Count > 0) { var k = hepsi[Random.Range(0, hepsi.Count)]; if (!k.mesgul) COEfekt.Nota(Bas(k) + new Vector3(-.8f, .1f, -1) * ks, ks); } }
        }
        // iki kemikli kol: omuz sabit, el hedefe, dirsek asagi-disa
        void Kol(Kisi k, int i)
        {
            float yan = i == 0 ? -1 : 1; Vector3 S = new Vector3(yan * .80f, 1.02f, .02f), d = k.el[i] - S; float D = Mathf.Clamp(d.magnitude, .30f, (L1 + L2) * .995f); d.Normalize(); float a = (L1 * L1 - L2 * L2 + D * D) / (2 * D), h = Mathf.Sqrt(Mathf.Max(L1 * L1 - a * a, 0)); var kt = Vector3.ProjectOnPlane(new Vector3(yan * .62f, -1, .1f), d).normalized; var E = S + d * a + kt * h; var H = S + d * D;
            k.ust[i].localPosition = S; k.ust[i].localRotation = Quaternion.FromToRotation(Vector3.up, (E - S).normalized); var y = (H - E).normalized; var av = Vector3.Lerp(new Vector3(-yan * .25f, -1, .1f), new Vector3(-yan, .05f, -.15f), k.avuc[i]); k.alt[i].localPosition = E; k.alt[i].localRotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(-av, y).normalized, y);
        }
    }
}
