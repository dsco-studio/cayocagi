using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Oyun tahtasi: bardaklarin yerlesimi, dokunma, dokme animasyonu, geri alma, kazanma.
    // Model (state) hamle aninda guncellenir; gorunum animasyonla yetisir. Boylece hizli oyuncu
    // bir dokme surerken baska bardaklarla oynamaya devam edebilir.
    public class COBoard : MonoBehaviour
    {
        public static COBoard I { get; private set; }

        public LevelDef Def { get; private set; }
        public int LevelNumber { get; private set; }
        public int Moves { get; private set; }
        // v2.0: hamle siniri (0 = sinirsiz). Hamle bitince MovesRanOut bir kez tetiklenir; +hamle eklenince yeniden kurulur.
        public int MoveLimit { get; private set; }
        public int MovesLeft => MoveLimit > 0 ? Mathf.Max(0, MoveLimit - Moves) : 999;
        public bool OutOfMoves => MoveLimit > 0 && Moves >= MoveLimit && !Won;
        public int ExtraMovesBought { get; private set; }     // bu denemede alinan +5 hamle paketi sayisi
        public int ExtraMovesByAd { get; private set; }
        public event Action MovesRanOut;
        bool outFired;

        // bolum oncesi guclendirici: ucretsiz hamle (fiyat sayacini etkilemez)
        public void AddMovesFree(int n)
        {
            if (MoveLimit <= 0) return;
            MoveLimit += n;
            outFired = false;
            Changed?.Invoke();
        }

        public void AddMoves(int n, bool byAd)
        {
            MoveLimit += n;
            if (byAd) ExtraMovesByAd++; else ExtraMovesBought++;
            outFired = false;
            InputLocked = false;
            Changed?.Invoke();
        }
        public int UndosLeft { get; private set; }
        public bool UsedUndo { get; private set; }
        public bool ExtraGlassUsed { get; private set; }
        public bool UsedHint { get; private set; }
        // yardim alindi mi (geri al / ipucu / +bardak): en fazla 2 yildiz
        public bool Assisted => UsedUndo || ExtraGlassUsed || UsedHint;
        public bool Won { get; private set; }
        public bool InputLocked;                   // ekran ustu paneller acikken
        public Func<int, bool> TapFilter;          // ogretici: yalnizca belirli bardaklara izin

        public event Action Changed;               // hamle, geri alma vb. (HUD yenilensin)
        public event Action<int, int> GlassCompleted;  // bardak, renk
        public event Action Brewed;
        public event Action LevelWon;
        public event Action StuckChanged;
        public event Action<int, int> Poured;      // kaynak, hedef (ogretici icin)
        public event Action<int, Vector3> ComboHit;
        public event Action LoopDetected;
        public event Action<int> SugarMelted;       // eriyen kup sayisi
        public event Action LidOpened;           // ayni durum tekrar tekrar (oyuncu donuyor)
        readonly Dictionary<string, int> visits = new Dictionary<string, int>();
        bool loopNudged;

        string StateKey()
        {
            var parts = new List<string>(state.Count);
            for (int i = 0; i < state.Count; i++)
                parts.Add((i < lids.Length && lids[i] != 0 ? "L" + lids[i] + ":" : "") + string.Join(",", state[i]));
            parts.Sort(StringComparer.Ordinal);
            return string.Join("|", parts);
        } // ardisik tamamlama (1 = ikinci), bardak agzi

        public bool IsStuck { get; private set; }
        public int GlassCount => glasses.Count;

        Camera cam;
        readonly List<COGlass> glasses = new List<COGlass>();
        List<List<int>> state = new List<List<int>>();
        readonly Stack<List<List<int>>> history = new Stack<List<List<int>>>();
        readonly Stack<int[]> lidHistory = new Stack<int[]>();
        int[] lids = new int[0];                   // kapakli bardaklar: 0 = yok/acik, aksi halde anahtar renk
        public bool HasClosedLid { get { foreach (var k in lids) if (k != 0) return true; return false; } }
        int selected = -1;
        int completeCombo;
        float lastCompleteTime;

        // ---- 3.0 "Sira Bende": caylar musterilerin istedigi sirayla tamamlanir; sirasi gelmeyen cay rafta bekler, bir yildiz gider ----
        public int[] Sira { get; private set; }                          // istenen renkler (null = siradan bolum)
        public int SiraN { get; private set; }                           // siradaki istegin sirasi
        public int Sabir { get; private set; } = 3;                      // kalan yildiz
        public event Action SiraDegisti; public event Action<int> SiraYanlis;   // yanlis tamamlanan renk
        class SiraAni { public int n, sabir; public bool[] servis; } readonly Stack<SiraAni> siraGecmis = new Stack<SiraAni>();
        SiraAni AniAl() { var a = new SiraAni { n = SiraN, sabir = Sabir, servis = new bool[glasses.Count] }; for (int i = 0; i < glasses.Count; i++) a.servis[i] = glasses[i].Servis; return a; }

        public const int UndosPerLevel = 1;            // v2.0: bolum basina 1 ucretsiz, sonrasi stok / seker

        public static COBoard Create(Transform parent, Camera cam)
        {
            var go = new GameObject("Tahta");
            go.transform.SetParent(parent, false);
            var b = go.AddComponent<COBoard>();
            b.cam = cam;
            I = b;
            return b;
        }

        // ---------------- kamera ve arka plan ----------------

        // v3.0: sahne CODunya'da (tezgah, raflar, musteriler); tahta z = 0 duzleminde durur, genislik hep 10.8 birim
        public float ViewH => CODunya.I.H;
        public float ViewW => 10.8f;
        public float ViewTop => ViewH * 0.5f;
        static Vector3 Onde(Vector3 p) => CODunya.I.IzdusB(p, -4.6f);      // bardaklarin onunde gorunmesi gereken isaretler
        static Vector3 Arkada(Vector3 p) => CODunya.I.IzdusB(p, 1.25f);    // bardagin arkasindaki isik

        // koleksiyondan secilen masa / bardak / tabak / sus
        public void ApplySkin() { CODunya.I.Gorunum(); foreach (var g in glasses) if (g != null) g.ApplySkin(); }

        int lastW, lastH; float lastTez;
        void Update()
        {
            if (Screen.width != lastW || Screen.height != lastH || CODunya.TezF != lastTez) { bool ilk = lastW == 0; lastW = Screen.width; lastH = Screen.height; lastTez = CODunya.TezF; if (!ilk && glasses.Count > 0) Layout(false); }
            if (COMusteri.I != null) COMusteri.I.Ilgi = ilgi;
        }
        Vector3? ilgi;                                                      // musterilerin izledigi dokme

        // ---------------- bolum ----------------

        public void LoadLevel(int number) => LoadDef(number, COLevels.Get(number));

        // bolum gecisi (<= 1 sn): bardaklar sirayla buhar cikararak kalkip kaybolur, ustten bir cay
        // akintisi masaya dokulur, yeni bolumun bardaklari hizlica duserek gelir.
        public void NextLevel(int number, Action done)
        {
            StopAllCoroutines();
            ClearHint();
            StartCoroutine(Transition(number, done));
        }

        IEnumerator Transition(int number, Action done)
        {
            Won = true;                       // gecis boyunca dokunma yok
            Deselect();
            int n = glasses.Count;
            const float lift = 0.26f, stagger = 0.015f;
            var p0 = new Vector3[n];
            var s0 = new float[n];
            for (int i = 0; i < n; i++)
            {
                p0[i] = glasses[i].transform.position;
                s0[i] = glasses[i].transform.localScale.x;
                glasses[i].Busy++;
            }
            // v1.2: ustten dokulen kirmizi akinti kaldirildi (kullanici istegi); PourFx artik cagrilmiyor
            float outT = lift + stagger * n;
            var puffed = new bool[n];
            yield return COAnim.Run(outT, t =>
            {
                float now = t * outT;
                for (int i = 0; i < n; i++)
                {
                    var g = glasses[i];
                    if (g.Servis) { if (g.gameObject.activeSelf) g.ServisBitti(); continue; }
                    float u = Mathf.Clamp01((now - stagger * i) / lift);
                    if (u > 0f && !puffed[i])
                    {
                        puffed[i] = true;
                        if (state[i].Count > 0) COFx.I.SteamPuff(g.RimWorld, g.WidthWorld * 0.5f, 3, 0.7f);
                    }
                    float e = COAnim.InCubic(u);
                    g.transform.position = p0[i] + new Vector3(0, 0.5f, -3f) * ((COSave.reduceMotion ? 0f : 1f) * e * g.Scale);
                    g.transform.localScale = Vector3.one * s0[i] * (1f - e);
                    g.SaucerTransform.localScale = Vector3.one * g.Scale * (1f - COAnim.OutCubic(u));
                }
            });
            introFast = true;
            LoadDef(number, COLevels.Get(number));
            introFast = false;
            done?.Invoke();
        }

        bool introFast;
        public void LoadDaily(LevelDef d) => LoadDef(0, d);
        public void LoadSira(LevelDef d) => LoadDef(0, d);

        // magaza gorseli (ekran turu): bolumun cozulmus hali; her bardakta tek cay, kazandin penceresinin arkasinda durur
        public void DebugCozulmus(int n, int kalanHamle)
        {
            var d = COLevels.Get(n); var say = new SortedDictionary<int, int>();
            foreach (var b in d.g) foreach (var x in b.Split(',')) if (int.TryParse(x, out int c)) { say.TryGetValue(c, out int k); say[c] = k + 1; }
            var g = new List<string>();
            foreach (var r in say) if (r.Key != Liquid.Seker) for (int k = 0; k + 4 <= r.Value; k += 4) g.Add(r.Key + "," + r.Key + "," + r.Key + "," + r.Key);
            while (g.Count < d.g.Length) g.Add("");
            LoadDef(n, new LevelDef { n = n, g = g.ToArray(), h = new int[0], tag = "", par = d.par, m = kalanHamle });
        }
        public bool IsDaily => COLevels.IsDaily(Def);

        void LoadDef(int number, LevelDef def)
        {
            StopAllCoroutines();
            ClearHint();
            foreach (var g in glasses) if (g != null) Destroy(g.gameObject);
            foreach (Transform c in transform) if (c.name == "Akinti") Destroy(c.gameObject);
            ClearCoach();
            glasses.Clear();
            history.Clear();
            lidHistory.Clear(); siraGecmis.Clear(); Sira = def.s != null && def.s.Length > 0 ? def.s : null; SiraN = 0; Sabir = 3; COEfekt.Temizle(); CODunya.I.SiraKipi(Sira != null);
            bool evden = CODunya.I.Simdi == CODunya.Bakis.Ev;
            selected = -1;
            Moves = 0;
            MoveLimit = COLevels.MoveLimit(def);
            ExtraMovesBought = 0; ExtraMovesByAd = 0;
            outFired = false;
            UsedUndo = false;
            ExtraGlassUsed = false;
            UsedHint = false;
            Won = false; gidecek.Clear();
            IsStuck = false;
            UndosLeft = UndosPerLevel;
            LevelNumber = number;
            Def = def;
            state = COLevels.BuildState(Def);
            lids = COLevels.BuildLids(Def, state.Count); kapakVar = false; foreach (int k in lids) if (k != 0) kapakVar = true;
            for (int i = 0; i < state.Count; i++) glasses.Add(COGlass.Create(transform, i));
            visits.Clear();
            loopNudged = false;
            Layout(false);
            for (int i = 0; i < glasses.Count; i++)
            {
                glasses[i].Render(state[i]);
                glasses[i].SetDone(CORules.IsGlassDone(state[i]), false);
                glasses[i].SetLid(lids[i], false);
            }
            COMusteri.I.BolumBasla(Istekler(), Sira); ilgi = null;
            StartCoroutine(IntroDrop(introFast, evden && !COSave.reduceMotion ? .40f : 0f)); SiraDegisti?.Invoke();
            Changed?.Invoke();
            StuckChanged?.Invoke();
        }

        // bu bolumde hazirlanacak caylar (demli + su karisimi tavsan kani olur; seker cay degildir)
        List<int> Istekler()
        {
            var say = new int[Liquid.Count]; foreach (var b in state) foreach (var u in b) { int c = CORules.Col(u); if (c > 0 && c < say.Length) say[c]++; }
            int k = Mathf.Min(say[Liquid.Demli], say[Liquid.Su]); if (k > 0 && (say[Liquid.Demli] % 4 != 0 || say[Liquid.Su] % 4 != 0 || say[Liquid.Tavsan] % 4 != 0)) { say[Liquid.Demli] -= k; say[Liquid.Su] -= k; say[Liquid.Tavsan] += 2 * k; }
            var r = new List<int>(); for (int c = 1; c < say.Length; c++) if (c != Liquid.Seker) for (int n = 0; n + 4 <= say[c]; n += 4) r.Add(c); return r;
        }

        IEnumerator IntroDrop(bool fast = false, float bekle = 0f)
        {
            float d0 = fast ? 0.32f : 0.42f, st = fast ? 0.02f : 0.045f;
            for (int i = 0; i < glasses.Count; i++) glasses[i].Busy++;
            var starts = new Vector3[glasses.Count];
            bool calm = COSave.reduceMotion;
            for (int i = 0; i < glasses.Count; i++)
            {
                starts[i] = glasses[i].Home + (calm ? Vector3.zero : new Vector3(0, 0.75f * glasses[i].Scale, -2.6f));
                glasses[i].transform.position = starts[i];
                glasses[i].transform.localScale = Vector3.zero; glasses[i].SaucerTransform.localScale = Vector3.zero;
            }
            if (bekle > 0) yield return COTime.Wait(bekle);          // raflar yukselirken
            float total = d0 + st * glasses.Count;
            yield return COAnim.Run(total, t =>
            {
                for (int i = 0; i < glasses.Count; i++)
                {
                    float d = st * i / total;
                    float u = Mathf.Clamp01((t - d) / (d0 / total));
                    var g = glasses[i];
                    g.transform.position = Vector3.LerpUnclamped(starts[i], g.Home, calm ? COAnim.OutCubic(u) : COAnim.OutBack(u, 1.4f));
                    g.transform.localScale = Vector3.one * g.Scale * Mathf.Clamp01(COAnim.OutCubic(u * 1.6f));
                    g.SaucerTransform.localScale = Vector3.one * g.Scale * Mathf.Clamp01(COAnim.OutCubic(u * 2f));
                }
            });
            for (int i = 0; i < glasses.Count; i++)
            {
                glasses[i].Busy--;
                glasses[i].Place(glasses[i].Home, glasses[i].Scale);
            }
        }

        // satir duzeni: 5'e kadar tek satir, 10'a kadar iki, fazlasi uc satir
        // satir duzeni (v1.2): 1-4 satir arasindan bardaklari EN BUYUK gosteren secilir.
        // Satir tabanlari masanin uzerinde kalir (ust satir tabani masa kenarinin hemen altinda),
        // genislik ve satir araligi birlikte sinirlar. Esitlikte az satir tercih edilir.
        static float[] RowBases(int rows)
        {
            var b = RafYer(rows); float k = (.85f - CODunya.TezF) / .60f; if (k < .999f) for (int i = 0; i < b.Length; i++) b[i] = .85f - (.85f - b[i]) * k; return b;     // tezgah indiyse (centikli telefon) raflar kalan yere dagilir
        }
        static float[] RafYer(int rows)
        {
            switch (rows)
            {
                case 1: return new[] { 0.655f };
                case 2: return new[] { 0.545f, 0.835f };
                case 3: return new[] { 0.478f, 0.664f, 0.850f };
                default: return new[] { 0.433f, 0.572f, 0.711f, 0.850f };
            }
        }

        bool kapakVar;                                             // kapakli bolumde bardaklar biraz kuculur: kapak ust rafa carpmasin
        float ScaleFor(int n, int rows)
        {
            int perRow = Mathf.CeilToInt(n / (float)rows);
            float usableW = ViewW - 0.7f;
            float spacing = Mathf.Min(2.9f, usableW / Mathf.Max(1, perRow));
            float s = Mathf.Min(rows == 1 ? 1.3f : 1.12f, spacing * 0.78f / 2.2f);
            var bf = RowBases(rows);
            float gap = rows == 1 ? 0.30f : bf[1] - bf[0];
            s = Mathf.Min(s, gap * ViewH / (kapakVar ? 5.7f : 5.0f));                       // ust rafin on kenari alttaki bardagin agzini ortmesin
            s = Mathf.Min(s, ((bf[0] - CODunya.TezF) * ViewH - 1.30f * CODunya.I.K) / (kapakVar ? 4.92f : 4.13f));   // ust satir tezgahin sarkan bezine degmesin
            return s;
        }

        void Layout(bool animate)
        {
            lastTez = CODunya.TezF; int n = glasses.Count;
            int rows = 1;
            float scale = ScaleFor(n, 1);
            for (int r = 2; r <= 4 && n > 3; r++)
            {
                float sc = ScaleFor(n, r);
                if (sc > scale * 1.04f) { scale = sc; rows = r; }
            }
            int perRow = Mathf.CeilToInt(n / (float)rows);
            float usableW = ViewW - 0.7f;
            float spacing = Mathf.Min(2.9f, usableW / Mathf.Max(1, perRow));
            float[] baseFrac = RowBases(rows);
            float top = ViewTop;
            int idx = 0;
            var rafY = new List<float>(); foreach (var f in baseFrac) rafY.Add(top - f * ViewH); if (rows == 1) rafY.Add(top - 0.862f * ViewH); CODunya.I.Raflar(rafY.ToArray(), rows == 1, animate);
            for (int r = 0; r < rows; r++)
            {
                // fazlalik ust satirlara: 10 -> 4,3,3 ; 7 -> 4,3 ; 5 -> 3,2
                int left = n - idx;
                int count = Mathf.CeilToInt(left / (float)(rows - r));
                count = Mathf.Clamp(Mathf.Min(count, perRow), 1, left);
                float baseY = top - baseFrac[r] * ViewH;
                for (int k = 0; k < count; k++, idx++)
                {
                    float x = (k - (count - 1) * 0.5f) * spacing;
                    var home = new Vector3(x, baseY + 2.11f * scale, 0);
                    var g = glasses[idx];
                    if (animate && !g.Servis) StartCoroutine(MoveHome(g, home, scale));
                    else g.Place(home, scale);
                }
            }
        }

        IEnumerator MoveHome(COGlass g, Vector3 home, float scale)
        {
            g.Busy++;
            Vector3 p0 = g.transform.position;
            float s0 = g.transform.localScale.x;
            g.Home = home;
            g.Scale = scale;
            yield return COAnim.Run(0.35f, t =>
            {
                float e = COAnim.InOutCubic(t);
                g.transform.position = Vector3.Lerp(p0, home, e);
                g.transform.localScale = Vector3.one * Mathf.Lerp(s0, scale, e);
                g.SaucerTransform.position = g.transform.position - new Vector3(0, 2.11f * g.transform.localScale.x, 0); g.SaucerTransform.localScale = g.transform.localScale;
            });
            g.Busy--;
            g.Place(home, scale);
        }

        // ---------------- dokunma ----------------

        public void OnTap(Vector2 screenPos)
        {
            if (InputLocked || Won || OutOfMoves) return;
            ClearHint();
            Vector3 w = CODunya.I.Duzlem(screenPos);
            int hit = HitTest(w);
            if (hit < 0)
            {
                Deselect();
                return;
            }
            if (TapFilter != null && !TapFilter(hit)) return;
            if (lids[hit] != 0) { LockedTap(hit); return; }

            var g = glasses[hit];
            if (selected < 0)
            {
                TrySelect(hit);
                return;
            }
            if (hit == selected)
            {
                Deselect();
                COAudio.Drop();
                return;
            }
            var src = state[selected];
            var dst = state[hit];
            if (CORules.CanPourAt(state, lids, selected, hit))
            {
                if (g.Busy == 0) DoPour(selected, hit);   // hedef hala dolarken bekle (secim kalir)
                return;
            }
            // gecersiz hedef: kaynak "hayir" der gibi hedefe dogru egilip geri doner,
            // hedef sallanir, arkasinda kirmizi isik ve ustunde carpi belirir, kisa ipucu gosterilir.
            InvalidPour(selected, hit);
        }

        float lastHintTime = -100f;
        float lastLockToast = -100f;

        // kapali bardak: kapak sallanir, bardak titrer, hangi rengin acacagi soylenir
        void LockedTap(int i)
        {
            var g = glasses[i];
            Deselect();
            COAudio.Error();
            COHaptics.Play(COHaptics.Kind.Error);
            StartCoroutine(g.LidWiggle());
            if (g.Busy == 0) StartCoroutine(g.Shake());
            if (COTime.T - lastLockToast > 2.5f)
            {
                lastLockToast = COTime.T;
                if (CORules.IsTimer(lids[i])) COToast.Show(COLoc.F("timer.locked", lids[i] - CORules.Timer), 2.2f);
                else COToast.Show(COLoc.F("lid.locked", COLoc.Lower(COLoc.T(Liquid.NameKey(lids[i])))), 2.2f);
            }
        }

        void InvalidPour(int from, int to)
        {
            var src = glasses[from];
            var dst = glasses[to];
            COAudio.Error();
            COHaptics.Play(COHaptics.Kind.Error);
            selected = -1;
            if (src.Busy == 0) StartCoroutine(Nope(src, dst.Home.x > src.Home.x ? -1f : 1f));
            else src.SetSelected(false);
            if (dst.Busy == 0) StartCoroutine(dst.Shake());
            StartCoroutine(RedFlash(dst));
            StartCoroutine(Cross(dst.RimWorld + Vector3.up * 0.55f * dst.Scale, dst.Scale));
            if (COTime.T - lastHintTime > 5f)
            {
                lastHintTime = COTime.T;
                bool full = state[to].Count >= CORules.Cap;
                COToast.Show(COLoc.T(full ? "err.full" : "err.color"), 1.4f);
            }
        }

        // secili bardak hedefe dogru hafifce egilir, iki kez "hayir" sallar ve yerine iner
        IEnumerator Nope(COGlass g, float dir)
        {
            g.Busy++;
            Vector3 lifted = g.LiftedPos;
            yield return COAnim.Run(0.42f, t =>
            {
                float a = Mathf.Sin(t * Mathf.PI * 3f) * (1f - t) * (COSave.reduceMotion ? 4f : 11f) * dir;
                g.transform.rotation = Quaternion.Euler(0, 0, a);
                g.transform.position = Vector3.Lerp(lifted, g.Home, COAnim.InCubic(Mathf.Clamp01((t - 0.55f) / 0.45f)));
            });
            g.transform.rotation = Quaternion.identity;
            g.ClearLift();
            g.Busy--;
            g.Place(g.Home, g.Scale);
        }

        IEnumerator RedFlash(COGlass g)
        {
            var sr = new GameObject("HataIsik").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = COArt.Get("fx_glow");
            sr.sortingOrder = 5;
            sr.transform.position = Arkada(g.Home + Vector3.up * 0.1f * g.Scale);
            float sz = 4.2f * g.Scale / (sr.sprite.bounds.size.y);
            var c = new Color(0.95f, 0.22f, 0.15f, 0f);
            yield return COAnim.Run(0.5f, t =>
            {
                if (sr == null) return;
                c.a = Mathf.Sin(t * Mathf.PI) * 0.8f;
                sr.color = c;
                sr.transform.localScale = new Vector3(sz * 0.75f, sz * (0.95f + 0.1f * t), 1f);
            });
            if (sr != null) Destroy(sr.gameObject);
        }

        IEnumerator Cross(Vector3 pos, float scale)
        {
            var root = new GameObject("Carpi").transform;
            root.SetParent(transform, false);
            root.position = Onde(pos);
            var bg = root.gameObject.AddComponent<SpriteRenderer>();
            bg.sprite = COArt.Circle;
            bg.color = new Color(1f, 0.95f, 0.86f, 1f);        // v2.0: renkli kirmizi X ikonu krem daire uzerinde
            bg.sortingOrder = 450;
            var ic = new GameObject("Ikon").AddComponent<SpriteRenderer>();
            ic.transform.SetParent(root, false);
            ic.sprite = COArt.Icon("close");
            ic.color = Color.white;
            ic.sortingOrder = 451;
            ic.transform.localScale = Vector3.one * 0.55f * (bg.sprite.bounds.size.x / ic.sprite.bounds.size.x);
            float d = 0.95f * Mathf.Max(0.8f, scale) / bg.sprite.bounds.size.x;
            yield return COAnim.Run(0.75f, t =>
            {
                if (root == null) return;
                float s = t < 0.3f ? COAnim.OutBack(t / 0.3f, 3f) : 1f;
                root.localScale = Vector3.one * d * s;
                root.position = Onde(pos + Vector3.up * 0.25f * scale * COAnim.OutCubic(t));
                float a = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
                bg.color = new Color(0.78f, 0.17f, 0.12f, a);
                ic.color = new Color(1, 1, 1, a);
            });
            if (root != null) Destroy(root.gameObject);
        }

        void TrySelect(int i)
        {
            var g = glasses[i];
            if (g.Busy > 0) return;
            if (state[i].Count > 0 && CORules.IsSugar(state[i][state[i].Count - 1]))
            {
                COAudio.Error();
                StartCoroutine(g.Shake());
                if (COTime.T - lastLockToast > 2.5f) { lastLockToast = COTime.T; COToast.Show(COLoc.T("sugar.top"), 2f); }
                return;
            }
            if (state[i].Count == 0 || g.Done)
            {
                COAudio.Error();
                StartCoroutine(g.Shake());
                return;
            }
            selected = i;
            g.SetSelected(true);
            COAudio.Select();
            COHaptics.Play(COHaptics.Kind.Light);
        }

        public void Deselect()
        {
            if (selected >= 0 && selected < glasses.Count) glasses[selected].SetSelected(false);
            selected = -1;
        }

        int HitTest(Vector3 w)
        {
            int best = -1;
            float bestD = float.MaxValue;
            for (int i = 0; i < glasses.Count; i++)
            {
                var g = glasses[i];
                if (g.Servis) continue;                                    // cayi musteri aldi: yeri bos
                float halfW = 1.15f * g.Scale;
                float yMin = g.Home.y - 2.4f * g.Scale;
                float yMax = g.Home.y + 2.7f * g.Scale;
                if (w.y < yMin || w.y > yMax) continue;
                float dx = Mathf.Abs(w.x - g.Home.x);
                if (dx > halfW) continue;
                if (dx < bestD) { bestD = dx; best = i; }
            }
            return best;
        }

        // ---------------- dokme ----------------

        void DoPour(int from, int to)
        {
            history.Push(Clone(state));
            lidHistory.Push((int[])lids.Clone()); if (Sira != null) siraGecmis.Push(AniAl());
            var r = CORules.Pour(state[from], state[to]);
            r.from = from; r.to = to;
            r.openedLids = CORules.OpenLids(state[to], lids);
            // v1.2 demlenen bardak: her hamlede sayac azalir (acilanlar dokme bitince animasyonla acilir)
            if (CORules.AnyTimer(lids))
            {
                r.openedLids.AddRange(CORules.TickTimers(lids));
                for (int k = 0; k < lids.Length && k < glasses.Count; k++)
                    if (CORules.IsTimer(lids[k])) glasses[k].TickTimer(lids[k]);
            }
            // ayni duruma 3. kez gelindiyse oyuncu donuyor: bir kez ipucu oner
            string key = StateKey();
            visits.TryGetValue(key, out int seenN);
            visits[key] = seenN + 1;
            if (seenN + 1 >= 3 && !loopNudged) { loopNudged = true; LoopDetected?.Invoke(); }
            Moves++;
            COSave.stPours++;
            selected = -1;
            StartCoroutine(PourRoutine(r));
            Poured?.Invoke(from, to);
            Changed?.Invoke();
        }

        IEnumerator PourRoutine(PourResult r)
        {
            var src = glasses[r.from];
            var dst = glasses[r.to];
            src.Busy++; dst.Busy++;
            Vector3 startPos = src.LiftedPos;
            src.ClearLift();
            src.BringToFront(true);

            bool right = src.Home.x <= dst.Home.x;
            // v1.2: buyuk bardaklarda ekran disina tasmasin -> yer yoksa hedefin obur tarafindan dok
            float reach = 3.9f * src.Scale, half = ViewW * 0.5f;     // egik bardagin govdesi agizdan ~4 birim tasar
            if (!right && dst.Home.x + reach > half) right = true;
            else if (right && dst.Home.x - reach < -half) right = false;
            float sign = right ? -1f : 1f;
            // fiziksel egim: sivi agiz kenarina tam ulasacak aci (+ akis icin birkac derece)
            float areaBefore = COGlass.UprightArea(r.srcBefore.Length * COGlass.UnitH);
            float areaAfter = COGlass.UprightArea(r.srcAfter.Length * COGlass.UnitH);
            float angStart = Mathf.Clamp(COGlass.PourAngle(areaBefore) + 4f, 30f, 118f);
            float angEnd = Mathf.Clamp(COGlass.PourAngle(Mathf.Max(0.0001f, areaAfter)) + 6f, angStart, 122f);
            float tilt = angStart * sign;
            float sc = src.Scale;
            Vector3 lipLocal = new Vector3(right ? COGlass.LipRight.x : -COGlass.LipRight.x, COGlass.LipRight.y, 0) * sc;
            Vector3 aim = dst.RimWorld + new Vector3(right ? -0.18f : 0.18f, 0.32f, 0) * dst.Scale;
            // 1) kalk ve dokme konumuna git (bardak one alinmis derinlikte tutulur, konum oyun duzleminden izdusurulur)
            float ka = CODunya.D / (CODunya.D + CODunya.OnZ);
            Vector3 KonumOn(float ac) => CODunya.I.IzdusB(aim - Quaternion.Euler(0, 0, ac) * lipLocal * ka, CODunya.OnZ);
            float preTilt = tilt * 0.55f;
            Vector3 pourPos = KonumOn(preTilt);
            float curTilt = preTilt;
            ilgi = pourPos;
            yield return COAnim.Run(0.26f, t =>
            {
                float e = COAnim.InOutCubic(t);
                src.transform.position = Vector3.Lerp(startPos, pourPos, e) + new Vector3(0, Mathf.Sin(e * Mathf.PI) * 0.25f * sc, 0);
                src.SetTilt(Mathf.Lerp(0f, preTilt, e));
                src.RenderVis(SrcVis(r, 0f));
            });

            // 2) dok
            var stream = COAkinti.Yap(transform, Liquid.ColorOf(r.color));
            float flow = 0.30f + 0.15f * r.amount;
            bool mixFx = false;
            float splashT = 0f;
            Color streamCol = Liquid.ColorOf(r.color);
            COAudio.PourSound(r.amount, r.dstBefore.Length / 4f, r.dstAfter.Length / 4f, flow);
            COHaptics.Play(COHaptics.Kind.Light);
            const float on = 0.09f, son = 0.10f; float top_ = flow + on + son;      // akinti once iner, sonunda ustten kesilir
            yield return COAnim.Run(top_, t =>
            {
                float sn = t * top_, p = Mathf.Clamp01((sn - on) / flow);
                float ang = Mathf.Lerp(angStart, angEnd, COAnim.InOutCubic(p)) * sign;
                curTilt = Mathf.Lerp(preTilt, ang, COAnim.OutCubic(Mathf.Clamp01(sn / 0.10f)));
                src.SetTilt(curTilt);
                src.transform.position = KonumOn(curTilt);
                src.RenderVis(SrcVis(r, p));
                dst.RenderVis(DstVis(r, p));
                float level = r.dstBefore.Length + (r.dstAfter.Length - r.dstBefore.Length) * p;
                Vector3 dudak = aim + new Vector3(0, -0.02f, 0), surf = dst.Home + new Vector3(right ? -0.05f : 0.05f, (COGlass.LiquidBottom + level * COGlass.UnitH - 0.06f) * dst.Scale, 0);
                float w = (0.070f + 0.016f * r.amount) * sc * Mathf.Clamp01(sn * 14f);
                stream.Ayar(dudak, surf, w, Mathf.Clamp01((sn - on - flow) / son), Mathf.Clamp01(sn / on));
                dst.Dalgala(p > 0.02f && p < 0.98f ? 0.85f : 0.3f); ilgi = src.transform.position;
                splashT -= COTime.Dt;
                if (p > 0.03f && p < 0.96f && splashT <= 0f)
                {
                    splashT = 0.055f;
                    COFx.I.Splash(surf, streamCol, 2, dst.Scale);
                    if (UnityEngine.Random.value < 0.6f) COFx.I.Bubbles(surf + Vector3.down * 0.25f * dst.Scale, dst.WidthWorld * 0.35f, streamCol, 1);
                }
                if (r.melted > 0 && !mixFx && p > 0.08f)
                {
                    mixFx = true;
                    COAudio.Play("sfx_sugar", 0.85f, 0.05f);
                    COFx.I.Bubbles(surf, dst.WidthWorld * 0.5f, new Color(1f, 0.98f, 0.92f), 14);
                }
                if (r.mixPairs > 0 && !mixFx && p > 0.25f)
                {
                    mixFx = true;
                    COAudio.Mix();
                    COFx.I.Bubbles(surf, dst.WidthWorld * 0.5f, Liquid.ColorOf(Liquid.Tavsan), 12);
                }
            });
            Destroy(stream.gameObject); dst.Calkala(0.9f);

            // 3) don: once kendi rafinin onune, sonra yerine
            Vector3 back = src.Home;
            Vector3 endPos = src.transform.position, onu = CODunya.I.IzdusB(back + new Vector3(0, 0.30f * sc, 0), CODunya.OnZ);
            float endTilt = curTilt;
            yield return COAnim.Run(0.34f, t =>
            {
                float e = COAnim.InOutCubic(t), k = Mathf.Clamp01((t - 0.55f) / 0.45f);
                src.transform.position = Vector3.Lerp(Vector3.Lerp(endPos, onu, COAnim.InOutCubic(Mathf.Clamp01(t / 0.72f))), back, COAnim.InOutCubic(k));
                src.SetTilt(Mathf.Lerp(endTilt, 0f, COAnim.OutCubic(Mathf.Clamp01(t * 1.25f))));
                src.RenderVis(SrcVis(r, 1f));
            });
            src.SetTilt(0f);
            src.Place(src.Home, src.Scale);
            src.BringToFront(false); src.Calkala(0.8f); ilgi = null;
            COAudio.Drop();

            // kaynak: gizli birim acildiysa bugu dagilir
            if (r.revealed)
            {
                StartCoroutine(RevealTop(src, r.from));
            }
            else src.Render(state[r.from]);
            dst.Render(state[r.to]);

            src.Busy--; dst.Busy--;

            if (r.mixPairs > 0) { COSave.stBrews++; Brewed?.Invoke(); }
            if (CORules.IsGlassDone(state[r.to]) && !dst.Done) OnGlassDone(r.to);
            if (r.openedLids != null)
                foreach (int k in r.openedLids)
                    if (k < glasses.Count && lids[k] == 0) { glasses[k].SetLid(0, true); LidOpened?.Invoke(); }
            if (r.melted > 0) SugarMelted?.Invoke(r.melted);
            CheckEnd();
        }

        List<COGlass.LayerVis> SrcVis(PourResult r, float p)
        {
            var v = new List<COGlass.LayerVis>();
            int keep = r.srcBefore.Length - r.amount;
            float removed = p * r.amount;
            for (int i = 0; i < r.srcBefore.Length; i++)
            {
                int u = r.srcBefore[i];
                float h = 1f;
                if (i >= keep)
                {
                    int fromTop = r.srcBefore.Length - 1 - i;
                    h = Mathf.Clamp01(1f - (removed - fromTop));
                }
                v.Add(new COGlass.LayerVis { c = Liquid.ColorOf(u), h = h, hidden = CORules.IsHidden(u), steam = CORules.IsHidden(u) ? 1f : 0f, sym = CORules.Col(u) });
            }
            return v;
        }

        List<COGlass.LayerVis> DstVis(PourResult r, float p)
        {
            var v = new List<COGlass.LayerVis>();
            var b = r.dstBefore;
            var a = r.dstAfter;
            if (r.melted > 0)
            {
                // seker: alttakiler sabit, kupler hizla erir (kuculur), cay ustlerine dolar
                int baseN = b.Length - r.melted;
                float melt = COAnim.OutCubic(Mathf.Clamp01(p * 2.5f));
                for (int i = 0; i < baseN; i++)
                    v.Add(new COGlass.LayerVis { c = Liquid.ColorOf(b[i]), h = 1f, hidden = CORules.IsHidden(b[i]), steam = CORules.IsHidden(b[i]) ? 1f : 0f, sym = CORules.Col(b[i]) });
                for (int i = 0; i < r.melted; i++)
                    v.Add(new COGlass.LayerVis { c = Liquid.ColorOf(Liquid.Seker), h = 1f - melt, sym = Liquid.Seker });
                float addedM = p * (a.Length - baseN);
                for (int i = baseN; i < a.Length; i++)
                    v.Add(new COGlass.LayerVis { c = Liquid.ColorOf(a[i]), h = Mathf.Clamp01(addedM - (i - baseN)), sym = CORules.Col(a[i]) });
                return v;
            }
            int k = 0;
            while (k < b.Length && k < a.Length && b[k] == a[k]) k++;
            float added = p * (a.Length - b.Length);
            for (int i = 0; i < a.Length; i++)
            {
                if (i < k)
                {
                    v.Add(new COGlass.LayerVis { c = Liquid.ColorOf(a[i]), h = 1f, hidden = CORules.IsHidden(a[i]), steam = CORules.IsHidden(a[i]) ? 1f : 0f, sym = CORules.Col(a[i]) });
                }
                else if (i < b.Length)
                {
                    // demleme: renk yavasca tavsan kanina doner
                    var c = Color.Lerp(Liquid.ColorOf(b[i]), Liquid.ColorOf(a[i]), COAnim.InOutCubic(p));
                    v.Add(new COGlass.LayerVis { c = c, h = 1f, sym = CORules.Col(p < 0.5f ? b[i] : a[i]) });
                }
                else
                {
                    float h = Mathf.Clamp01(added - (i - b.Length));
                    var c = r.mixPairs > 0 ? Color.Lerp(Liquid.ColorOf(r.color), Liquid.ColorOf(a[i]), COAnim.InOutCubic(p)) : Liquid.ColorOf(a[i]);
                    v.Add(new COGlass.LayerVis { c = c, h = h, sym = CORules.Col(a[i]) });
                }
            }
            return v;
        }

        IEnumerator RevealTop(COGlass g, int index)
        {
            g.Busy++;
            COAudio.Reveal();
            var units = state[index];
            Vector3 topPos = g.SurfaceWorld(units.Count) + Vector3.down * COGlass.UnitH * 0.5f * g.Scale;
            COFx.I.SteamPuff(topPos, g.WidthWorld * 0.7f, 6, 0.8f);
            yield return COAnim.Run(0.5f, t =>
            {
                var v = new List<COGlass.LayerVis>();
                for (int i = 0; i < units.Count; i++)
                {
                    int u = units[i];
                    bool isTop = i == units.Count - 1;
                    bool hid = CORules.IsHidden(u) || isTop;
                    float steam = CORules.IsHidden(u) ? 1f : (isTop ? 1f - COAnim.OutCubic(t) : 0f);
                    v.Add(new COGlass.LayerVis { c = Liquid.ColorOf(u), h = 1f, hidden = hid, steam = steam, sym = CORules.Col(u) });
                }
                g.RenderVis(v);
            });
            g.Render(state[index]);
            g.Busy--;
        }

        void OnGlassDone(int index)
        {
            var g = glasses[index];
            g.SetDone(true, true);
            COSave.stGlasses++;
            completeCombo = Time.time - lastCompleteTime < 4f ? completeCombo + 1 : 0;
            lastCompleteTime = Time.time;
            COAudio.Complete(completeCombo);
            COHaptics.Play(COHaptics.Kind.Medium);
            int col = CORules.Col(state[index][0]);
            COFx.I.Sparkles(g.RimWorld, Liquid.ColorOf(col), 12, 0.8f);
            COFx.I.SteamPuff(g.RimWorld + Vector3.up * 0.1f * g.Scale, g.WidthWorld * 0.7f, 8, 1f);
            if (completeCombo >= 1)
            {
                ComboHit?.Invoke(completeCombo, g.RimWorld);
                if (completeCombo >= 3)
                {
                    // ustalik: buhar patlamasi + hafif ekran sarsintisi
                    COFx.I.SteamPuff(g.RimWorld + Vector3.up * 0.3f * g.Scale, g.WidthWorld * 1.6f, 16, 1.5f);
                    COFx.I.Sparkles(g.RimWorld + Vector3.up * 0.4f * g.Scale, COColors.Gold, 18, 1.4f);
                    COHaptics.Play(COHaptics.Kind.Success);
                    StartCoroutine(CamShake(0.32f, 0.09f));
                }
            }
            if (Sira == null) COMusteri.I.Al(g, col); else SiraTamam(index, col);      // cay musteriye gider
            GlassCompleted?.Invoke(index, col);
        }

        void SiraTamam(int index, int col)
        {
            if (SiraN < Sira.Length && Sira[SiraN] == col)
            {
                SiraN++; COMusteri.I.Al(glasses[index], col);
                // rafta bekleyen caylardan sirasi gelenler de pesinden gider
                while (SiraN < Sira.Length)
                {
                    int j = -1; for (int i = 0; i < glasses.Count && j < 0; i++) if (i != index && glasses[i].Done && !glasses[i].Servis && !gidecek.Contains(i) && CORules.IsGlassDone(state[i]) && CORules.Col(state[i][0]) == Sira[SiraN]) j = i;
                    if (j < 0) break; gidecek.Add(j); SiraN++; glasses[j].Bekle(0); COMusteri.I.Al(glasses[j], CORules.Col(state[j][0]));
                }
            }
            else
            {
                Sabir = Mathf.Max(1, Sabir - 1); int no = 0; for (int i = SiraN; i < Sira.Length && no == 0; i++) if (Sira[i] == col) no = i + 1; glasses[index].Bekle(no); COAudio.Error(); COMusteri.I.SiraDegil(); SiraYanlis?.Invoke(col);
            }
            SiraDegisti?.Invoke();
        }
        readonly HashSet<int> gidecek = new HashSet<int>();                       // servise cagrilmis ama henuz kalkmamis bardaklar

        IEnumerator CamShake(float dur, float amp) { CODunya.I.Sars(amp * 1.6f, dur); yield break; }

        // ---------------- yonlendirme (yeni mekanik ilk kez) ----------------

        readonly List<GameObject> coachObjs = new List<GameObject>();

        void ClearCoach()
        {
            foreach (var o in coachObjs) if (o != null) Destroy(o);
            coachObjs.Clear();
        }

        // seker: sekerli bardagi, kapak: kilitli bardagi gosterir; mekanik kullanilinca ya da 10 sn sonra kaybolur
        public void Coach(int kind)
        {
            int target = -1;
            for (int i = 0; i < state.Count && target < 0; i++)
            {
                if (kind == COIntroCard.Sugar && state[i].Contains(Liquid.Seker)) target = i;
                if (kind == COIntroCard.Lid && lids[i] != 0 && !CORules.IsTimer(lids[i])) target = i;
                if (kind == COIntroCard.Timer && CORules.IsTimer(lids[i])) target = i;
            }
            if (target < 0) return;
            string msg = kind == COIntroCard.Sugar ? COLoc.T("coach.sugar")
                       : kind == COIntroCard.Timer ? COLoc.F("coach.timer", lids[target] - CORules.Timer)
                                                   : COLoc.F("coach.lid", COLoc.Lower(COLoc.T(Liquid.NameKey(lids[target]))));
            COToast.Show(msg, 5f);
            StartCoroutine(CoachFx(target, kind));
        }

        IEnumerator CoachFx(int i, int kind)
        {
            ClearCoach();
            var g = glasses[i];
            var glow = HintGlow(g); hintObjs.Remove(glow.gameObject); coachObjs.Add(glow.gameObject);
            var arrow = HintArrow(g, false); hintObjs.Remove(arrow.gameObject); coachObjs.Add(arrow.gameObject);
            float t = 0f;
            while (t < 10f)
            {
                t += COTime.Dt;
                bool used = kind == COIntroCard.Sugar ? !state[i].Contains(Liquid.Seker) : lids[i] == 0;
                if (used || Won || glow == null) break;
                float k = 0.5f + 0.5f * Mathf.Sin(t * 5f);
                float fade = Mathf.Clamp01(t / 0.3f) * Mathf.Clamp01((10f - t) / 0.6f);
                glow.color = new Color(1f, 0.80f, 0.35f, (0.35f + 0.35f * k) * fade);
                arrow.color = new Color(1, 1, 1, fade);
                float lidUp = kind == COIntroCard.Lid || kind == COIntroCard.Timer ? 0.55f : 0f;
                arrow.transform.position = Onde(g.RimWorld + Vector3.up * (0.75f + lidUp + 0.2f * k) * g.Scale);
                yield return null;
            }
            ClearCoach();
        }

        // ---------------- bitis kontrolu ----------------

        public bool AnyBusy()
        {
            foreach (var g in glasses) if (g.Busy > 0) return true;
            return false;
        }

        void CheckEnd()
        {
            if (Won) return;
            if (CORules.IsSolved(state))
            {
                if (AnyBusy()) return;   // son animasyon bitince tekrar cagrilir
                Won = true;
                Deselect();
                StartCoroutine(WinSequence());
                return;
            }
            bool stuck = !CORules.HasUsefulMove(state, lids);
            if (stuck != IsStuck)
            {
                IsStuck = stuck;
                StuckChanged?.Invoke();
            }
            // v2.0: hamle bitti (son dokme animasyonu da bittikten sonra)
            if (OutOfMoves && !outFired && !AnyBusy())
            {
                outFired = true;
                Deselect(); COMusteri.I.Uzul();
                MovesRanOut?.Invoke();
            }
        }

        // son cay da musteriye ulassin, sonra kutlama
        IEnumerator WinSequence()
        {
            yield return new WaitForSeconds(0.45f);
            COAudio.Win();
            COHaptics.Play(COHaptics.Kind.Success);
            COMusteri.I.Kutla();
            COFx.I.Confetti(new Vector3(0, ViewTop - ViewH * 0.95f, 0), ViewW, 90);
            yield return new WaitForSeconds(1.25f);
            LevelWon?.Invoke();
        }

        // ---------------- geri al / bastan / bardak ekle ----------------

        // tamamlanan bardaklarin renkleri (Haftanin Siparisi kazaninca sayar)
        public List<int> BitenRenkler()
        {
            var r = new List<int>();
            foreach (var g in state) if (g.Count > 0 && CORules.IsGlassDone(g)) r.Add(CORules.Col(g[0]));
            return r;
        }

        public bool CanUndo => history.Count > 0 && !Won;

        public bool Undo()
        {
            if (!CanUndo || AnyBusy() || UndosLeft <= 0) return false;
            var prev = history.Pop();
            var prevLids = lidHistory.Count > 0 ? lidHistory.Pop() : new int[0]; var an = siraGecmis.Count > 0 ? siraGecmis.Pop() : null;
            UndosLeft--;
            UsedUndo = true;
            COSave.stUndos++;
            // v2.0: hamle sinirli bolumde geri alma hamleyi iade etmez (hata duzeltir, hamle kazandirmaz)
            if (MoveLimit <= 0) Moves = Mathf.Max(0, Moves - 1);
            DurumuKoy(prev, prevLids, an);
            return true;
        }

        // onceki bir durumu tahtaya koyar (geri alma ve ipucunun geri sarmasi)
        void DurumuKoy(List<List<int>> prev, int[] prevLids, SiraAni an = null)
        {
            // eklenen bos bardak geri alinmaz
            while (prev.Count < glasses.Count) prev.Add(new List<int>());
            state = prev;
            lids = new int[glasses.Count];
            for (int k = 0; k < prevLids.Length && k < lids.Length; k++) lids[k] = prevLids[k];
            if (!OutOfMoves) outFired = false;
            Deselect(); gidecek.Clear();
            if (Sira != null && an != null)
            {
                SiraN = an.n; Sabir = an.sabir;                               // sirasiyla giden caylar rafa geri doner
                for (int i = 0; i < glasses.Count; i++) if ((i >= an.servis.Length || !an.servis[i]) && glasses[i].Done && CORules.IsGlassDone(state[i])) { COMusteri.I.Vazgec(glasses[i], glasses[i].Renk); glasses[i].GeriGel(true); int no = 0; for (int q = SiraN; q < Sira.Length && no == 0; q++) if (Sira[q] == CORules.Col(state[i][0])) no = q + 1; glasses[i].Bekle(no); }
            }
            for (int i = 0; i < glasses.Count; i++)
            {
                bool tamam = CORules.IsGlassDone(state[i]); if (!tamam) glasses[i].Bekle(0);
                if (glasses[i].Done && !tamam) { COMusteri.I.Vazgec(glasses[i], glasses[i].Renk); glasses[i].GeriGel(true); }
                if (glasses[i].Servis) continue;                           // cayini icen musteride: dokunma
                glasses[i].Render(state[i]);
                glasses[i].SetDone(tamam, false);
                glasses[i].SetLid(lids[i], false);
                StartCoroutine(COAnim.Punch(glasses[i].transform, 0.04f, 0.2f));
            }
            COAudio.Play("sfx_select", 0.6f, 0f, 0.85f);
            IsStuck = false; if (Sira != null) { COMusteri.I.SiraYenile(); SiraDegisti?.Invoke(); }
            CheckEnd();
            StuckChanged?.Invoke();
            Changed?.Invoke();
        }

        // v2.0 Suzgec: tum bugulu (gizli) katmanlari acar
        public bool HasHidden
        {
            get { foreach (var g in state) foreach (var u in g) if (CORules.IsHidden(u)) return true; return false; }
        }

        public bool RevealHidden()
        {
            if (Won || AnyBusy() || !HasHidden) return false;
            Deselect();
            for (int i = 0; i < state.Count; i++)
            {
                bool any = false;
                for (int k = 0; k < state[i].Count; k++)
                    if (CORules.IsHidden(state[i][k])) { state[i][k] = CORules.Col(state[i][k]); any = true; }
                if (!any) continue;
                glasses[i].Render(state[i]);
                StartCoroutine(COAnim.Punch(glasses[i].transform, 0.08f, 0.3f));
                COFx.I.Sparkles(glasses[i].RimWorld, COColors.Gold, 6, 0.6f);
            }
            COAudio.Play("sfx_reveal", 0.8f);
            UsedHint = true;
            IsStuck = false;
            CheckEnd();
            StuckChanged?.Invoke();
            Changed?.Invoke();
            return true;
        }

        public void AddUndos(int n)
        {
            UndosLeft += n;
            Changed?.Invoke();
        }

        // bolum oncesi guclendirici: +1 Bardak hakkini harcamadan bos bardak
        public bool AddStartGlass()
        {
            if (Won || AnyBusy() || Moves > 0) return false;
            bool used = ExtraGlassUsed;
            ExtraGlassUsed = false;
            bool ok = AddEmptyGlass();
            ExtraGlassUsed = used;
            Changed?.Invoke();
            return ok;
        }

        public bool AddEmptyGlass()
        {
            if (ExtraGlassUsed || Won || AnyBusy()) return false;
            ExtraGlassUsed = true;
            Deselect();
            state.Add(new List<int>());
            System.Array.Resize(ref lids, state.Count);
            var g = COGlass.Create(transform, glasses.Count);
            glasses.Add(g);
            g.Render(state[state.Count - 1]);
            Layout(true);
            g.transform.localScale = Vector3.zero;
            StartCoroutine(PopIn(g));
            IsStuck = false;
            CheckEnd();
            StuckChanged?.Invoke();
            Changed?.Invoke();
            return true;
        }

        IEnumerator PopIn(COGlass g)
        {
            yield return new WaitForSeconds(0.3f);
            g.Busy++;
            g.transform.position = g.Home;
            yield return COAnim.Run(0.4f, t => g.transform.localScale = Vector3.one * g.Scale * COAnim.OutBack(t, 2f));
            g.Busy--;
            g.Place(g.Home, g.Scale);
            COAudio.Play("sfx_drop", 0.6f);
            COFx.I.Sparkles(g.RimWorld, COColors.Gold, 8, 0.6f);
        }

        public void Restart() => LoadDef(LevelNumber, IsDaily || Sira != null ? Def : COLevels.Get(LevelNumber));

        // ayar degisince (renk korlugu modu) bardaklari yeniden ciz
        public void RefreshAll()
        {
            for (int i = 0; i < glasses.Count; i++)
            {
                if (glasses[i].Servis) continue;
                if (glasses[i].Busy == 0) glasses[i].Render(state[i]);
                if (lids[i] != 0) glasses[i].SetLid(lids[i], false);
            }
        }

        // ---------------- ipucu ----------------

        readonly List<GameObject> hintObjs = new List<GameObject>();
        Coroutine hintCo;

        // ipucu: cozucu arka iş parçacığında calisir (zor bolumlerde ana donguyu dondurmasin)
        public bool HintPending { get; private set; }
        // son ipucu cikmazdan kac hamle geri sardi (0 = sarmaya gerek yoktu)
        public int HintRewound { get; private set; }

        struct IpucuYolu { public bool var; public int from, to, geri; }

        public void RequestHint(Action<bool> done)
        {
            if (Won || AnyBusy() || HintPending) { done?.Invoke(false); return; }
            HintPending = true;
            var snap = Clone(state);
            var lsnap = (int[])lids.Clone();
            var gecmis = new List<List<List<int>>>();
            foreach (var h in history) gecmis.Add(Clone(h));                 // en yeniden en eskiye
            var gecmisKapak = new List<int[]>();
            foreach (var l in lidHistory) gecmisKapak.Add((int[])l.Clone());
            int movesAt = Moves; var sr = Sira;
#if UNITY_WEBGL && !UNITY_EDITOR
            // WebGL'de is parcacigi yok: Task.Run hic bitmiyordu (ipucu calismiyordu) -> ayni karede coz
            var task = System.Threading.Tasks.Task.FromResult(IpucuBul(snap, lsnap, gecmis, gecmisKapak, Sira));
#else
            var task = System.Threading.Tasks.Task.Run(() => IpucuBul(snap, lsnap, gecmis, gecmisKapak, sr));
#endif
            StartCoroutine(WaitHint(task, movesAt, done));
        }

        // Bulunulan durumdan cozum varsa ilk hamlesi. Yoksa (cikmaz) gecmiste cozumu olan EN YAKIN ana donulur ve oradan
        // ilk hamle verilir: "buradan cikis yok" deyip oyuncuyu yalniz birakmak yerine ipucu gercekten kurtarir.
        static IpucuYolu IpucuBul(List<List<int>> st, int[] ld, List<List<List<int>>> gecmis, List<int[]> gecmisKapak, int[] sira = null)
        {
            var y = new IpucuYolu();
            if (COSolver.Coz(st, ld, out y.from, out y.to, out _, COSolver.DugumSiniri, sira) == COSolver.Sonuc.Var) { y.var = true; return y; }
            int n = st.Count;
            for (int k = 0; k < gecmis.Count; k++)
            {
                var g = gecmis[k];
                while (g.Count < n) g.Add(new List<int>());                 // sonradan eklenen bos bardak durur
                var l = new int[n];
                if (k < gecmisKapak.Count) for (int i = 0; i < n && i < gecmisKapak[k].Length; i++) l[i] = gecmisKapak[k][i];
                if (COSolver.Coz(g, l, out y.from, out y.to, out _, 80000, sira) != COSolver.Sonuc.Var) continue;
                y.var = true; y.geri = k + 1;
                return y;
            }
            if (sira != null && COSolver.Coz(st, ld, out y.from, out y.to, out _) == COSolver.Sonuc.Var) y.var = true;     // sirayla olmuyorsa sirasiz da olsa bitir
            return y;
        }

        IEnumerator WaitHint(System.Threading.Tasks.Task<IpucuYolu> task, int movesAt, Action<bool> done)
        {
            while (!task.IsCompleted) yield return null;
            HintPending = false;
            bool ok = !task.IsFaulted && task.Result.var && Moves == movesAt && !Won && !AnyBusy();
            HintRewound = 0;
            if (ok)
            {
                var y = task.Result;
                ClearHint();
                Deselect();
                UsedHint = true;
                COSave.stHints++;
                if (y.geri > 0) GeriSar(y.geri);
                hintCo = StartCoroutine(HintFx(y.from, y.to, y.geri > 0 ? 0.35f : 0f));
            }
            done?.Invoke(ok);
        }

        // cikmazdan son cozulebilir ana don; cikmaza giren hamleler iade edilir (ipucu ucretli bir yardim)
        void GeriSar(int adim)
        {
            List<List<int>> prev = null; var pl = new int[0]; int n = 0; SiraAni an = null;
            for (; n < adim && history.Count > 0; n++)
            {
                prev = history.Pop();
                pl = lidHistory.Count > 0 ? lidHistory.Pop() : new int[0]; an = siraGecmis.Count > 0 ? siraGecmis.Pop() : null;
            }
            if (prev == null) return;
            HintRewound = n;
            Moves = Mathf.Max(0, Moves - n);
            DurumuKoy(prev, pl, an);
        }

        // cozume giden yolun ilk hamlesini bul; varsa goster ve true don
        public bool ShowHint()
        {
            if (Won || AnyBusy()) return false;
            if (!COSolver.FirstMove(state, lids, out int from, out int to)) return false;
            ClearHint();
            Deselect();
            UsedHint = true;
            COSave.stHints++;
            hintCo = StartCoroutine(HintFx(from, to));
            return true;
        }

        void ClearHint()
        {
            if (hintCo != null) StopCoroutine(hintCo);
            hintCo = null;
            foreach (var o in hintObjs) if (o != null) Destroy(o);
            hintObjs.Clear();
        }

        // ipucu: kaynak bardak kendiliginden secilip kalkar, kaynaktan hedefe akan altin noktalardan
        // bir yay cizilir, hedefin ustunde asagi bakan ok ziplar. Oyuncu sadece hedefe dokunur.
        IEnumerator HintFx(int from, int to, float bekle = 0f)
        {
            if (bekle > 0f) yield return COTime.Wait(bekle);
            var src = glasses[from];
            var dst = glasses[to];
            selected = from;
            src.SetSelected(true);
            var glowB = HintGlow(dst);
            var arrowB = HintArrow(dst, false);
            const int nDots = 12;
            var dots = new SpriteRenderer[nDots];
            for (int k = 0; k < nDots; k++)
            {
                var d = new GameObject("IpucuNokta").AddComponent<SpriteRenderer>();
                d.transform.SetParent(transform, false);
                d.sprite = COArt.Circle;
                d.sortingOrder = 451;
                d.color = new Color(1, 0.82f, 0.38f, 0);
                hintObjs.Add(d.gameObject);
                dots[k] = d;
            }
            COAudio.Play("sfx_reveal", 0.5f, 0f, 1.15f);
            float tt = 0f;
            float dotSize = 0.30f * Mathf.Max(0.8f, dst.Scale) / COArt.Circle.bounds.size.x;
            while (tt < 5f)
            {
                tt += COTime.Dt;
                float fade = Mathf.Clamp01((5f - tt) / 0.5f) * Mathf.Clamp01(tt / 0.25f);
                float k = 0.5f + 0.5f * Mathf.Sin(tt * 6f);
                // yay: kaynagin agzindan hedefin agzina, ustten kavis
                Vector3 a = src.RimWorld + Vector3.up * (0.46f * src.Scale + 0.25f);
                Vector3 c = dst.RimWorld + Vector3.up * 0.25f * dst.Scale;
                float lift = 1.2f + 0.25f * Mathf.Abs(c.x - a.x);
                Vector3 m = (a + c) * 0.5f + Vector3.up * lift;
                for (int i = 0; i < nDots; i++)
                {
                    float u = Mathf.Repeat(i / (float)nDots + tt * 0.55f, 1f);
                    Vector3 p = (1 - u) * (1 - u) * a + 2 * (1 - u) * u * m + u * u * c;
                    dots[i].transform.position = Onde(p);
                    float sz = dotSize * (0.7f + 0.6f * Mathf.Sin(u * Mathf.PI));
                    dots[i].transform.localScale = new Vector3(sz, sz, 1);
                    dots[i].color = new Color(1, 0.82f, 0.38f, fade * Mathf.Sin(u * Mathf.PI) * 0.95f);
                }
                if (glowB) glowB.color = new Color(1f, 0.80f, 0.35f, (0.35f + 0.35f * k) * fade);
                if (arrowB) { arrowB.color = new Color(1, 1, 1, fade); arrowB.transform.position = Onde(dst.RimWorld + Vector3.up * (0.75f + 0.2f * k) * dst.Scale); }
                yield return null;
            }
            foreach (var o in hintObjs) if (o != null) Destroy(o);
            hintObjs.Clear();
            hintCo = null;
        }

        SpriteRenderer HintGlow(COGlass g)
        {
            var sr = new GameObject("IpucuIsik").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = COArt.Get("fx_glow");
            sr.sortingOrder = 5;
            float sz = 4.6f * g.Scale / sr.sprite.bounds.size.y;
            sr.transform.position = Arkada(g.Home + Vector3.up * 0.1f * g.Scale);
            sr.transform.localScale = new Vector3(sz * 0.75f, sz, 1f);
            sr.color = new Color(1, 0.8f, 0.35f, 0);
            hintObjs.Add(sr.gameObject);
            return sr;
        }

        // kaynakta yukari bakan (al), hedefte asagi bakan (dok) altin ok
        SpriteRenderer HintArrow(COGlass g, bool up)
        {
            var sr = new GameObject("IpucuOk").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = COArt.Get("ic_hintarrow");
            sr.sortingOrder = 452;
            float sz = 1.15f * Mathf.Max(0.75f, g.Scale) / sr.sprite.bounds.size.y;
            sr.transform.localScale = new Vector3(sz, sz, 1f);
            sr.transform.rotation = Quaternion.Euler(0, 0, up ? 180f : 0f);
            sr.color = new Color(1, 1, 1, 0);
            hintObjs.Add(sr.gameObject);
            return sr;
        }

        // ana sayfa: kamera tezgaha cikar (raflar altta kalir); oyun: raflara iner
        public void SetGlassesVisible(bool v) { foreach (var g in glasses) g.SetVisible(v); CODunya.I.Git(v ? CODunya.Bakis.Bolum : CODunya.Bakis.Ev, ilkBakis ? 0f : 0.75f); ilkBakis = false; COMusteri.I.Istekler(v); }
        bool ilkBakis = true;

        // v2.0 tanitim videosu (?video=1): cozucuyle hamle yap, once bardak secilir sonra dokulur
        // ekran turu: rastgele gecerli hamlelerle cikmaza girer, sonra ipucu ister; sonucu konsola yazar (IPUCU_TEST)
        public IEnumerator DebugCikmazIpucu(Action istek)
        {
            // rastgele oynayis bazen bolumu KAZANIYOR (cikmaz olmaz): cikmaza girene kadar baska tohumla yeniden
            int tohum = LevelNumber * 31 + 5;
            for (int dene = 0; dene < 8; dene++, tohum += 977)
            {
                if (dene > 0) { Restart(); yield return new WaitForSeconds(1.2f); }
                yield return RastgeleOyna(tohum);
                if (!Won) break;
            }
            while (AnyBusy()) yield return null;
            var once = COSolver.Coz(state, lids, out _, out _, out _);
            Debug.Log("IPUCU_TEST|bolum=" + LevelNumber + "|once=" + once + "|gecmis=" + history.Count + "|hamle=" + Moves + "|kazandi=" + Won);
            istek();
            yield return new WaitForSeconds(1.6f);
            Debug.Log("IPUCU_TEST|bolum=" + LevelNumber + "|geri=" + HintRewound + "|gecmis=" + history.Count + "|hamle=" + Moves + "|sonra=" + COSolver.Coz(state, lids, out _, out _, out _) + "|secili=" + selected);
        }

        IEnumerator RastgeleOyna(int tohum)
        {
            var rng = new System.Random(tohum);
            for (int k = 0; k < 90 && !Won; k++)
            {
                while (AnyBusy()) yield return null;
                if (Won || OutOfMoves || COSolver.Coz(state, lids, out _, out _, out _) == COSolver.Sonuc.Yok) break;
                var ham = new List<int>();
                for (int i = 0; i < state.Count; i++)
                    for (int j = 0; j < state.Count; j++)
                        if (i != j && lids[i] == 0 && lids[j] == 0 && state[i].Count > 0 && !CORules.IsGlassDone(state[i]) && CORules.CanPour(state[i], state[j])) ham.Add(i * 64 + j);
                if (ham.Count == 0) break;
                int h = ham[rng.Next(ham.Count)];
                Deselect();
                DoPour(h / 64, h % 64);
                yield return new WaitForSeconds(0.15f);
            }
            while (AnyBusy()) yield return null;
        }

        // sinama: dogrudan hamle / durum dokumu
        public void DebugDok(int f, int t) { if (f < state.Count && t < state.Count && CORules.CanPourAt(state, lids, f, t) && glasses[f].Busy == 0 && glasses[t].Busy == 0) { Deselect(); DoPour(f, t); } else Debug.Log("DOK_OLMADI|" + f + "," + t); }
        public string DebugDurum() { var l = new List<string>(); for (int i = 0; i < state.Count; i++) l.Add(i + ":" + string.Join(",", state[i]) + (glasses[i].Done ? "*" : "") + (glasses[i].Servis ? "s" : "") + (lids[i] != 0 ? "L" + lids[i] : "")); return string.Join(" | ", l) + " hamle " + Moves + "/" + MoveLimit + (Sira != null ? " sira " + SiraN + " [" + string.Join(",", Sira) + "] sabir " + Sabir : "") + " kazandi " + Won; }

        public IEnumerator VideoPlay(int maxMoves, float gap)
        {
            for (int m = 0; m < maxMoves && !Won; m++)
            {
                while (AnyBusy()) yield return null;
                if (Won) yield break; if (COSolver.Coz(state, lids, out int f, out int t, out _, COSolver.DugumSiniri, Sira) != COSolver.Sonuc.Var && !COSolver.FirstMove(state, lids, out f, out t)) yield break;
                Deselect();
                TrySelect(f);
                yield return new WaitForSeconds(0.32f);
                while (glasses[t].Busy > 0) yield return null;
                if (selected == f) DoPour(f, t);
                yield return new WaitForSeconds(gap);
            }
        }

#if UNITY_EDITOR
        // gelistirme: hamle kalmamis bir durum yukle ("hamle kalmadi" kartini denemek icin)
        public void DebugStuck()
        {
            var d = new LevelDef { n = LevelNumber, g = new[] { "1,2,1,2", "2,1,2,1", "4,5,4,5" }, h = new int[0], tag = "", par = 0 };
            LoadDef(LevelNumber, d);
            CheckEnd();
        }

        // gelistirme: cozucuyle bolumu kendiliginden oyna (seker/kapak/demleme mekaniklerini uctan uca denemek icin)
        public void DebugAutoSolve() { StopCoroutine(nameof(AutoSolve)); StartCoroutine(nameof(AutoSolve)); }

        IEnumerator AutoSolve()
        {
            while (!Won)
            {
                while (AnyBusy()) yield return null;
                if (Won || !COSolver.FirstMove(state, lids, out int f, out int t)) yield break;
                Deselect();
                DoPour(f, t);
                yield return new WaitForSeconds(0.25f);
            }
        }

        // gelistirme: kombo yazilari (1, 2, 3) sirayla
        int debugCombo;
        public void DebugCombo()
        {
            debugCombo = debugCombo % 3 + 1;
            var g = glasses[Mathf.Min(debugCombo, glasses.Count - 1)];
            ComboHit?.Invoke(debugCombo, g.RimWorld);
            if (debugCombo >= 3)
            {
                COFx.I.SteamPuff(g.RimWorld + Vector3.up * 0.3f * g.Scale, g.WidthWorld * 1.6f, 16, 1.5f);
                COFx.I.Sparkles(g.RimWorld + Vector3.up * 0.4f * g.Scale, COColors.Gold, 18, 1.4f);
                StartCoroutine(CamShake(0.32f, 0.09f));
            }
            COAudio.Complete(debugCombo);
        }

        // gelistirme: bolumu aninda kazan (kazanma penceresini denemek icin)
        public void DebugWin()
        {
            if (Won) return;
            Won = true;
            Deselect();
            StartCoroutine(WinSequence());
        }
#endif

        // ---------------- ogretici yardimcilari ----------------

        public Vector3 GlassTopWorld(int i) => glasses[i].RimWorld;
        public Vector3 GlassCenterWorld(int i) => glasses[i].Home;

        // basit ipucu: once tamamlayan, sonra ayni renge, sonra bos bardaga dokme
        public bool FindHint(out int from, out int to)
        {
            from = to = -1;
            int bestScore = int.MaxValue;
            for (int i = 0; i < state.Count; i++)
            {
                if (state[i].Count == 0 || CORules.IsGlassDone(state[i])) continue;
                CORules.TopRun(state[i], out int sc, out int sn);
                bool uniform = sn == state[i].Count;
                for (int j = 0; j < state.Count; j++)
                {
                    if (i == j || !CORules.CanPour(state[i], state[j])) continue;
                    int score;
                    if (state[j].Count == 0) { if (uniform) continue; score = 3; }
                    else
                    {
                        CORules.TopRun(state[j], out int dc, out int dn);
                        score = dc == sc ? (dn + sn >= CORules.Cap ? 0 : 1) : 2;
                    }
                    if (score < bestScore) { bestScore = score; from = i; to = j; }
                }
            }
            return from >= 0;
        }

        static List<List<int>> Clone(List<List<int>> s)
        {
            var c = new List<List<int>>(s.Count);
            foreach (var g in s) c.Add(new List<int>(g));
            return c;
        }
    }
}
