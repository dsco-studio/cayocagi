using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CayOcagi
{
    // Uygulamanin giris noktasi. Sahne kurulumu gerektirmez: her sey koddan olusturulur.
    public class COApp : MonoBehaviour
    {
        public const string PrivacyUrl = "https://dsco-studio.github.io/cayocagi/privacy.html";
        public const int RewardBase = 10, RewardHard = 10, RewardNoUndo = 5;   // v1.x (artik kullanilmiyor)
        // v2.0 kazanma odulu: normal / zor / cok zor + kalan hamle basina 5 (en fazla 8 hamle)
        public static readonly int[] TierReward = { 35, 50, 70 };   // 19.12: hamle bonusu kisildi, temel odul biraz artti
        public const int PerMoveLeft = 2, MovesBonusCap = 10;   // 19.12: bonus fazlaydi (en cok 40 -> 20)
        public const int DailyBase = 25;
        // seri bonusu: gun sayisi x 5, en fazla +50
        public static int DailyBonus(int streak) => Mathf.Clamp(streak * 5, 0, 50);

        public static COApp I { get; private set; }

        public COBoard Board { get; private set; }
        public COHud Hud { get; private set; }
        public RectTransform ModalRoot { get; private set; }
        public bool HomeOpen => home != null && home.IsOpen;

        Camera cam;
        Canvas canvas;
        CanvasScaler scaler;
        RectTransform canvasRt, safe;
        COHome home;
        COTutorial tutorial;
        bool brewedToastShown;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I != null) return;
            if (CODebugTour.ShotDir != null) { QualitySettings.vSyncCount = 0; Debug.Log("EKRAN_TURU: basladi"); }   // sanal ekran 0 Hz: vsync beklemesin
            var go = new GameObject("CayOcagi");
            DontDestroyOnLoad(go);
            I = go.AddComponent<COApp>();
#if UNITY_ANDROID && !UNITY_EDITOR
            I.StartCoroutine(I.OnAcilis());
#else
            I.Init();
#endif
        }

        // acilis sureleri (cihaz gunlugunde "ACILIS|adim|sn"): yavas telefonda hangi adimin uzadigini gosterir
        static void Sure(string adim)
        {
#if UNITY_ANDROID || UNITY_IOS
            Debug.Log("ACILIS|" + adim + "|" + Time.realtimeSinceStartup.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
#endif
        }

        bool hazir;          // oyun kuruldu mu (Android'de once acilis resmi cizilir)
#if UNITY_ANDROID && !UNITY_EDITOR
        // Android: motor acilir acilmaz yalniz acilis resmi cizilir (sistemin duragan resmiyle ayni kare, bkz. COSplashSetup.AndroidResmi), oyun ondan sonra kurulur:
        // yukleme ve ilk golgelendirici derlemesi surerken ekranda bos/siyah kare kalmaz.
        System.Collections.IEnumerator OnAcilis()
        {
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset ra) ra.renderScale = .94f;      // ilk kare de ara dokudan cikar: renkler ilk andan dogru
            Sure("motor"); var k = Camera.main; if (k != null) k.cullingMask = 0;
            var spr = Resources.Load<Sprite>("Art/Acilis/acilis_tam"); GameObject g = null;
            if (spr != null)
            {
                g = new GameObject("OnAcilis", typeof(Canvas)); g.transform.SetParent(transform, false); var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 30000;
                var r = new GameObject("Resim", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); r.transform.SetParent(g.transform, false); r.raycastTarget = false; r.texture = spr.texture;
                var rt = r.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                float a = Screen.width / (float)Mathf.Max(1, Screen.height), ta = spr.texture.width / (float)spr.texture.height;
                r.uvRect = a < ta ? new Rect(.5f - a / ta * .5f, 0, a / ta, 1) : new Rect(0, .5f - ta / a * .5f, 1, ta / a);
            }
            float bas = Time.realtimeSinceStartup; for (int i = 0; i < 8 || Time.realtimeSinceStartup - bas < .25f; i++) yield return null;      // resim gercekten ekrana gelsin, agir isler sonra ekran kartina gitsin
            Sure("resim"); Init(); Sure("kurulum");
            for (int i = 0; i < 6; i++) yield return null;      // oyunun kendi acilis kapagi yerine otursun
            if (g != null) Destroy(g);
        }
#endif

        void Init()
        {
            hazir = true;
            Application.targetFrameRate = CODebugTour.ShotDir != null ? 20 : 60;
            if (CODebugTour.VideoMode) { Application.targetFrameRate = -1; Time.captureFramerate = 30; }   // v2.0 tanitim videosu: sabit 30 kare/sn, rAF ile
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            COSave.Load();

            if (CODebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init kayit");
            SetupCamera();
            EnsureEventSystem();
            COAudio.Create(transform);
            COFx.Create(transform);

            if (CODebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ses_fx");
            Board = COBoard.Create(transform, cam);
            BuildCanvas();

            if (CODebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init tahta_arayuz");
            Board.LevelWon += OnLevelWon;
            Board.MovesRanOut += () => COOutOfMoves.Show();          // v2.0: hamle siniri
            Board.Brewed += OnBrewed;
            Board.ComboHit += (c, p) =>
            {
                COCombo.Show(c, p, cam);
                if (c >= 3) { COSave.combo3++; COSave.Save(); COAchievements.Check(); }
            };
            Board.SugarMelted += k => { COSave.sugarMelted += k; COSave.Save(); COAchievements.Check(); };
            Board.SiraYanlis += c => { int q = Board.Sira[Mathf.Min(Board.SiraN, Board.Sira.Length - 1)]; COToast.Show(COLoc2.F("sira.wrong", COLoc.Lower(COLoc.T(Liquid.NameKey(q)))), 2.4f); };
            Board.LidOpened += () => { COSave.lidsOpened++; COSave.Save(); COAchievements.Check(); };

            Board.LoadLevel(COSave.level);
            Board.SetGlassesVisible(false);
            Board.InputLocked = true;
            if (CODebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init bolum");
            Hud.SetVisible(false, false);
            home.Show(true);
            COAudio.ApplyAmbience();
            StartCoroutine(COAnim.Delay(1.5f, () => COAchievements.Check()));   // onceki ilerlemeye gore kazanilmis rozetler
            StartCoroutine(COGameCenter.Authenticate());                          // v1.2: Game Center (yalnizca iOS)
            if (CODebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ana_sayfa");
            COStore.Init();                                                       // v1.3: "Reklamlari kaldir" satin almasi
            StartCoroutine(COAnim.Delay(2.5f, () => COAds.Init()));              // v1.3: onay penceresi acilis animasyonundan sonra
            Wake();
            StartCoroutine(Acilis());
            if (CODebugTour.ShotDir != null) { Debug.Log("EKRAN_TURU: init bitti"); StartCoroutine(CODebugTour.Heartbeat()); }
            if (CODebugTour.Wanted) StartCoroutine(CODebugTour.Run());
            COTest.Kur(); COAkici.Kur(gameObject); if (CODebugTour.VideoMode) StartCoroutine(CODebugTour.VideoRun());       // v2.0: ?video=1 tanitim videosu            // v2.0 test: ?tasma=1 yazi tasmasi turu
        }

        // ACILIS (butun oyunlarimizda ayni duzen, tools/art3/acilis.py): sistemin acilis resmiyle ayni 3B kare; oyunun logosu ust ortada belirir, kisa bir an durur,
        // sonra resim hafifce yaklasarak solarken logo ana sayfadaki yerine suzulur. Hareketi Azalt aciksa yalniz solma. Genis pencerede (iPad yatay) yatay resim butun pencereyi kaplar.
        System.Collections.IEnumerator Acilis()
        {
            bool genis = COSutun.Var; var spr = genis ? Resources.Load<Sprite>("Art/Acilis/acilis_yatay") : null; if (spr == null) { genis = false; spr = Resources.Load<Sprite>("Art/Acilis/acilis_tam"); } if (spr == null) yield break;
            bool sakin = COSave.reduceMotion; var kok = COUI.Rect(genis ? canvasRt.parent : canvasRt, "AcilisKapak"); COUI.Stretch(kok); kok.SetAsLastSibling(); var rr = COUI.Rect(kok, "Resim"); COUI.Stretch(rr); var img = rr.gameObject.AddComponent<RawImage>(); img.texture = spr.texture; img.raycastTarget = true; var gr = rr.gameObject.AddComponent<CanvasGroup>(); home.LogoGoster(false);
            // tuval olcegi ilk karelerde yerine oturur: kirpma ve logo yeri/boyu HER KAREDE yeniden okunur; kirpma ilk yield'den once de verilir (ilk kare basik gorunmesin)
            void Kirp() { float a = kok.rect.width / Mathf.Max(1f, kok.rect.height), ta = (float)spr.texture.width / spr.texture.height; img.uvRect = a < ta ? new Rect(.5f - a / ta * .5f, 0, a / ta, 1) : new Rect(0, .5f - ta / a * .5f, 1, ta / a); }
            float Adim() => Mathf.Min(COTime.Dt, 1f / 30f);                      // yukleme takilsa da gecis atlanmaz
            int maske = cam.cullingMask; cam.cullingMask = 0;                      // ilk iki kare yalniz bu resim: 3B ocagin golgelendiricileri ilk kez derlenirken (Android) ekranda resim durur
            Kirp(); yield return null; Kirp(); yield return null; Kirp(); Sure("kapak"); cam.cullingMask = maske; yield return null; Kirp(); yield return null; Kirp(); Sure("sahne");
            var lo = COUI.Img(kok, "Logo", COArt.Get("home_title"), new Color(1, 1, 1, 0)); lo.preserveAspect = true; var lr = lo.rectTransform; COUI.Place(lr, new Vector2(.5f, .5f), Vector2.zero, new Vector2(940, 420)); var ev = home.Logo;
            Vector2 Ust() => new Vector2(0, kok.rect.height * .33f); Vector2 Ev() => kok.InverseTransformPoint(ev.TransformPoint(ev.rect.center)); float Olc() => Mathf.Max(.0001f, kok.lossyScale.x);
            float Boy() => .66f * Mathf.Min(canvasRt.rect.width * canvasRt.lossyScale.x / Olc(), kok.rect.height * .5625f) / 925f; float BoyEv() => ev.lossyScale.x / Olc();     // acilista ekranin ~%66'si; gorselin kendi eni 925
            for (float t = 0; t < .45f; t += Adim()) { float u = t / .45f; Kirp(); lr.anchoredPosition = Ust(); lr.localScale = Vector3.one * Boy() * (sakin ? 1 : Mathf.LerpUnclamped(.55f, 1f, COAnim.OutBack(u, 1.6f))); lo.color = new Color(1, 1, 1, Mathf.Clamp01(u * (sakin ? 1 : 3))); yield return null; }
            lo.color = Color.white; for (float t = 0; t < .5f; t += Adim()) { Kirp(); lr.anchoredPosition = Ust(); lr.localScale = Vector3.one * Boy(); yield return null; }
            if (HomeOpen) home.Show(true); if (sakin) home.LogoGoster(true); img.raycastTarget = false;                                                                    // tabela ve tahtalar resim solarken yerlerine gelir
            for (float t = 0; t < .45f; t += Adim())
            {
                float u = t / .45f, e = COAnim.InOutCubic(u); Kirp(); gr.alpha = 1 - Mathf.SmoothStep(0, 1, u); if (sakin) lo.color = new Color(1, 1, 1, gr.alpha); else { rr.localScale = Vector3.one * (1 + .05f * u); lr.anchoredPosition = Vector2.Lerp(Ust(), Ev(), e); lr.localScale = Vector3.one * Mathf.Lerp(Boy(), BoyEv(), e); } yield return null;
            }
            home.LogoGoster(true); Destroy(kok.gameObject);
            Sure("ana sayfa");
        }

        void SetupCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
            }
            CODunya.Kur(transform, cam);                                          // v3.0: 3B cay ocagi (kamera, isik, tezgah, raflar, musteriler)
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
            DontDestroyOnLoad(go);
        }

        void BuildCanvas()
        {
            COSutun.Yonler();                                         // iPad: dort yon
            var go = new GameObject("Arayuz", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            UpdateScalerMatch();
            go.AddComponent<GraphicRaycaster>();
            canvasRt = COSutun.Kur((RectTransform)go.transform);      // genis pencerede butun arayuz ortadaki sutunda kalir

            // tahtaya dokunma alani (en altta: butonlar onu ezer)
            var tapRt = COUI.Rect(canvasRt, "DokunmaAlani");
            COUI.Stretch(tapRt);
            tapRt.gameObject.AddComponent<CanvasRenderer>();
            var tap = tapRt.gameObject.AddComponent<COTapArea>();
            tap.color = new Color(0, 0, 0, 0);
            tap.OnTap = p => Board.OnTap(p);

            safe = COUI.Rect(canvasRt, "GuvenliAlan");
            COUI.Stretch(safe);
            safe.gameObject.AddComponent<COSafeArea>();

            Hud = COHud.Create(safe, Board);
            home = COHome.Create(canvasRt, safe);

            COCombo.Init(canvasRt);
            ModalRoot = COUI.Rect(canvasRt, "Pencereler");
            COUI.Stretch(ModalRoot);
            COToast.Create(canvasRt);
            COAchBanner.Create(canvasRt);
        }

        void UpdateScalerMatch()
        {
            // uzun telefonlarda genislige, tablet gibi genis ekranlarda yukseklige uy
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            scaler.matchWidthOrHeight = aspect > 0.6f ? 1f : 0f;
        }

        int lastW, lastH;

        // ---------------- v1.2: pil / kare hizi ----------------
        // Oyunda dokunmadan 30 sn (menude 20 sn) gecince 30 fps'e iner, dokununca hemen 60'a doner.
        // 90 sn hic dokunulmazsa ekranin kendiliginden kararmasina izin verilir.
        static float lastActive;
        static bool VideoRec => CODebugTour.VideoMode;
        int curFps = -1, curSleep = -99;
        float playAcc;
        public static void Wake() => lastActive = COTime.T;

        void PowerTick()
        {
            var ptr = UnityEngine.InputSystem.Pointer.current;
            if (ptr != null && ptr.press.isPressed) lastActive = COTime.T;
            float idle = COTime.T - lastActive;
            bool menu = HomeOpen || ModalCount() > 0;
            int fps = idle < (menu ? 20f : 30f) ? 60 : 30;        // 3.0: ana sayfa da canli (3B), hemen yavaslamasin
            // video kaydinda kare hizina dokunma: targetFrameRate>0 olunca WebGL dongusu setTimeout'a gecip rAF disinda da kare uretir
            // (video 2 kat hizli gorunuyordu)
            if (fps != curFps && !VideoRec) { curFps = fps; Application.targetFrameRate = fps == 60 && Application.platform == RuntimePlatform.WebGLPlayer ? -1 : fps; }     // tarayicida 60 = rAF (setTimeout titretiyordu)
            int sleep = idle > 90f ? SleepTimeout.SystemSetting : SleepTimeout.NeverSleep;
            if (sleep != curSleep) { curSleep = sleep; Screen.sleepTimeout = sleep; }
            // istatistik: oyunda gecen sure (ana sayfa haric, bosta 60 sn'den fazlasi sayilmaz)
            if (!HomeOpen && idle < 60f)
            {
                playAcc += COTime.Dt;
                if (playAcc >= 1f) { int s = (int)playAcc; COSave.stSeconds += s; playAcc -= s; }
            }
        }

        void Update()
        {
            if (!hazir) return;
            PowerTick();
#if UNITY_ANDROID && !UNITY_EDITOR
            // Android geri tusu: acik pencere varsa kapat, oyundaysan ana sayfa, ana sayfadaysan uygulamayi arka plana al
            if (COGeriTusu.Al()) OnBack();
#endif
            if (Screen.width != lastW || Screen.height != lastH)
            {
                lastW = Screen.width; lastH = Screen.height;
                UpdateScalerMatch();
            }
#if UNITY_EDITOR
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f8Key.wasPressedThisFrame) DumpScene();
            if (kb != null && kb.f2Key.wasPressedThisFrame && !HomeOpen) Board.DebugWin();
            // C: yonlendirmeyi (seker/kapak) yeniden goster
            if (kb != null && kb.cKey.wasPressedThisFrame && !HomeOpen)
                Board.Coach(COLevels.HasTimers(Board.Def) ? COIntroCard.Timer : COLevels.HasLids(Board.Def) ? COIntroCard.Lid : COIntroCard.Sugar);
            // Home: siradaki muzik parcasina gec
            if (kb != null && kb.homeKey.wasPressedThisFrame) { COAudio.DebugNextTrack(); Debug.Log("Cay Ocagi muzik: " + COAudio.NowPlaying); }
            // End: cozucu bolumu kendisi oynar (mekanikleri uctan uca denemek icin)
            if (kb != null && kb.endKey.wasPressedThisFrame && !HomeOpen) Board.DebugAutoSolve();
            // F1: +100 seker (ozellikleri denemek icin)
            if (kb != null && kb.f1Key.wasPressedThisFrame)
            {
                COSave.coins += 100; COSave.Save();
                Hud.AnimateCoinsTo(COSave.coins);
                home.Refresh();
                COToast.Show("+100 şeker (test)", 1f);
            }
            // gelistirme kisayollari: F5 sonraki bolum, F6 bolum 16, F7 bolum 31, F4 bolum 100
            int jump = 0;
            if (kb != null && kb.tKey.wasPressedThisFrame) jump = 126;
            // Y (gecici): 7 Ara 21:50'de editorde silinen test kaydinin bilinen kismini geri yukler
            if (kb != null && kb.yKey.wasPressedThisFrame)
            {
                COSave.level = 107; COSave.coins = 900; COSave.owned = "g_gold,s_iznik,d_teapot";
                COSave.selGlass = "g_gold"; COSave.selSaucer = "s_iznik"; COSave.selDecor = "d_teapot";
                COSave.tutorialDone = 31; COSave.dailyLast = COSave.Today; COSave.dailyStreak = 1; COSave.dailyBest = Mathf.Max(1, COSave.dailyBest);
                COSave.bookSeen = 1; COSave.stars = "";
                COSave.Save();
                COToast.Show("Test kaydı geri yüklendi (Bölüm 107)", 2f);
                ShowHome();
                COAchievements.Check();
            }   // v1.2: T = Bolum 126 (demlenen bardak tanitimi)
            if (kb != null && kb.f5Key.wasPressedThisFrame) jump = Board.LevelNumber + 1;
            if (kb != null && kb.f6Key.wasPressedThisFrame) jump = 16;
            if (kb != null && kb.f7Key.wasPressedThisFrame) jump = 31;
            if (kb != null && kb.pageUpKey.wasPressedThisFrame) jump = 61;       // seker kupu
            if (kb != null && kb.pageDownKey.wasPressedThisFrame) jump = 101;    // kapakli bardak
            if (kb != null && kb.f4Key.wasPressedThisFrame) jump = 100;
            if (kb != null && kb.f3Key.wasPressedThisFrame) jump = 151;              // usta modu
            if (kb != null && kb.f9Key.wasPressedThisFrame && !HomeOpen) Board.DebugStuck();
            // N: "Reklamlari kaldir" satin alimini ac/kapat (yalnizca test)
            if (kb != null && kb.nKey.wasPressedThisFrame)
            {
                COSave.noAds = !COSave.noAds;
                COSave.Save();
                COToast.Show("noAds = " + COSave.noAds, 1.5f);
            }
            // F12: kombo yazilarini dene (Guzel / Harika / Ustalik)
            if (kb != null && kb.f12Key.wasPressedThisFrame && !HomeOpen) Board.DebugCombo();
            // F10: gunun cayini yeniden oynanabilir yap · F11: dunu oynamis gibi 6 gunluk seri
            if (kb != null && kb.f10Key.wasPressedThisFrame)
            {
                if (COSave.dailyLast == COSave.Today) { COSave.dailyLast = COSave.Yesterday; COSave.dailyStreak = Mathf.Max(0, COSave.dailyStreak - 1); }
                COSave.Save(); home.Refresh(); COToast.Show("Günün çayı sıfırlandı (test)", 1f);
            }
            if (kb != null && kb.f11Key.wasPressedThisFrame)
            {
                COSave.dailyLast = COSave.Yesterday; COSave.dailyStreak = 6; COSave.dailyBest = Mathf.Max(COSave.dailyBest, 6);
                COSave.Save(); home.Refresh(); COToast.Show("Seri: dün, 6 gün (test)", 1f);
            }
            if (jump > 0)
            {
                COSave.level = jump; COSave.Save();
                if (tutorial != null) { Board.TapFilter = null; Destroy(tutorial.gameObject); }
                foreach (var m in ModalRoot.GetComponentsInChildren<COModal>()) Destroy(m.gameObject);
                if (HomeOpen) home.Hide();
                Hud.SetVisible(true);
                Board.LoadLevel(jump);
                Board.SetGlassesVisible(true);
                Board.InputLocked = false;
                OnLevelStarted();
            }
#endif
        }

#if UNITY_EDITOR
        // gelistirme: sahnedeki sprite'larin durumunu dosyaya yazar
        void DumpScene()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var sr in Board.GetComponentsInChildren<SpriteRenderer>(true))
            {
                var t = sr.transform;
                string path = t.name;
                for (var p = t.parent; p != null && p != Board.transform; p = p.parent) path = p.name + "/" + path;
                var sg = sr.GetComponentInParent<UnityEngine.Rendering.SortingGroup>();
                sb.AppendLine(path + " en=" + sr.enabled + "/" + sr.gameObject.activeInHierarchy + " spr=" + (sr.sprite ? sr.sprite.name : "-") +
                              " col=" + sr.color + " ord=" + sr.sortingOrder + " grp=" + (sg ? sg.sortingOrder.ToString() : "-") +
                              " mask=" + sr.maskInteraction + " pos=" + t.position + " lscale=" + t.lossyScale + " mat=" + (sr.sharedMaterial ? sr.sharedMaterial.name : "-"));
            }
            System.IO.Directory.CreateDirectory("Screenshots");
            System.IO.File.WriteAllText("Screenshots/dump.txt", sb.ToString());
            Debug.Log("Cay Ocagi: dump yazildi");
        }
#endif

#if UNITY_ANDROID || UNITY_EDITOR
        float geriZamani = -9f;      // ana sayfada geri tusuna son basis
#endif
        void OnBack()
        {
            var modals = ModalRoot.GetComponentsInChildren<COModal>();
            if (modals.Length > 0)
            {
                var top = modals[modals.Length - 1];
                if (top.BackClosable) top.Close(); else if (top.Geri != null) { var g = top.Geri; top.Geri = null; top.Close(g); }
                return;
            }
            if (!HomeOpen) { ShowHome(); return; }
#if UNITY_ANDROID || UNITY_EDITOR
            // yanlislikla cikilmasin: ilk basista sorar, 2,5 sn icinde ikinci basista oyun arkaya gecer
            if (Time.unscaledTime - geriZamani > 2.5f) { geriZamani = Time.unscaledTime; COToast.Show(COLoc2.T("back.again"), 2f); return; }
            geriZamani = -9f;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                    act.Call<bool>("moveTaskToBack", true);
            }
            catch (System.Exception) { }
#endif
        }

        public int ModalCount() => ModalRoot == null ? 0 : ModalRoot.GetComponentsInChildren<COModal>().Length;

        // ---------------- akis ----------------

        public void Play()
        {
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(COSave.level);       // bardaklar dusme animasyonuyla gelir
            Board.SetGlassesVisible(true);
            Board.InputLocked = false;
            OnLevelStarted();
        }

        // gunun cayi: ilerlemeyi (COSave.level) degistirmez
        public void PlayDaily()
        {
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadDaily(COLevels.GetDaily(COSave.Today));
            Board.SetGlassesVisible(true);
            Board.InputLocked = false;
            OnLevelStarted();
        }

        // ozel bolumden cikinca: ana sayfa + ozel bolumlerin listesi
        public void SiraListe() { ShowHome(); StartCoroutine(COAnim.Delay(.75f, () => { if (HomeOpen && ModalCount() == 0) COSiraPanel.Show(); })); }
        public void ShowHome() { if (CODunya.I.Sira && !HomeOpen) COSiraGecis.Ac(null, null, EveDon); else EveDon(); }
        void EveDon()
        {
            COOlay.BolumBitti(false, Board.Moves, 0, Board.Assisted, Board.OutOfMoves ? "moves" : Board.IsStuck ? "stuck" : "quit");
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.Deselect();
            Board.InputLocked = true;
            Hud.SetVisible(false);
            Board.LoadLevel(COSave.level);
            Board.SetGlassesVisible(false);
            Board.InputLocked = true;
            home.Show(true);
            Wake();
        }

        public void RestartLevel()
        {
            COOlay.BolumBitti(false, Board.Moves, 0, Board.Assisted, Board.OutOfMoves ? "moves" : Board.IsStuck ? "stuck" : "restart");
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.Restart();
            Board.InputLocked = false;
            OnLevelStarted();
        }

        void OnLevelStarted()
        {
            // ogretici yalniz 1. bolumde: baska bolum acilirsa (ornegin haritadan) kalinti balon/isaretci kalmasin
            if (tutorial != null && (Board.LevelNumber != 1 || Board.IsDaily)) { Board.TapFilter = null; Destroy(tutorial.gameObject); tutorial = null; }
            brewedToastShown = false;
            var d = Board.Def;
            COOlay.BolumBasla(Board.LevelNumber, Board.Sira != null ? "sira" : Board.IsDaily ? "daily" : Board.LevelNumber > COLevels.Count ? "master" : Board.LevelNumber < COSave.level ? "replay" : "normal");
            if (Board.LevelNumber == 1 && (COSave.tutorialDone & 1) == 0)
            {
                tutorial = COTutorial.Run(safe, Board, cam);
                return;
            }
            bool hasHidden = d.h != null && d.h.Length > 0;
            if (hasHidden && (COSave.tutorialDone & 2) == 0)
            {
                COIntroCard.Show(false, () => { COSave.tutorialDone |= 2; COSave.Save(); });
                return;
            }
            if (COLevels.HasMix(d) && (COSave.tutorialDone & 4) == 0)
            {
                COIntroCard.Show(true, () => { COSave.tutorialDone |= 4; COSave.Save(); });
                return;
            }
            if (COLevels.HasSugar(d) && (COSave.tutorialDone & 8) == 0)
            {
                COIntroCard.Show(COIntroCard.Sugar, () => { COSave.tutorialDone |= 8; COSave.Save(); Board.Coach(COIntroCard.Sugar); });
                return;
            }
            if (COLevels.HasLids(d) && (COSave.tutorialDone & 16) == 0)
            {
                COIntroCard.Show(COIntroCard.Lid, () => { COSave.tutorialDone |= 16; COSave.Save(); Board.Coach(COIntroCard.Lid); });
                return;
            }
            // v2.0: hamle siniri ilk kez (ogreticiden sonraki ilk sinirli bolum): kisa aciklama
            if (Board.MoveLimit > 0 && Board.LevelNumber >= 2 && (COSave.tutorialDone & 64) == 0)
            {
                COAsk.Show(COLoc2.T("tip.moves.t"), COLoc2.F("tip.moves.b", PerMoveLeft), COLoc2.T("tip.ok"), () => { }, true);
                COSave.tutorialDone |= 64; COSave.Save();
                return;
            }
            // v1.2: demlenen bardak (sayacli kapak)
            if (COLevels.HasTimers(d) && (COSave.tutorialDone & 32) == 0)
            {
                COIntroCard.Show(COIntroCard.Timer, () => { COSave.tutorialDone |= 32; COSave.Save(); Board.Coach(COIntroCard.Timer); });
                return;
            }
            // 2.1.1: ilk karisik siparis (Bolum 154)
            if (COLevels.IsMixed(d) && (COSave.tutorialDone & 128) == 0)
                COIntroCard.Show(COIntroCard.Karma, () => { COSave.tutorialDone |= 128; COSave.Save(); });
        }

        void OnBrewed()
        {
            if (brewedToastShown) return;
            brewedToastShown = true;
            COToast.Show(COLoc.T("toast.brewed"), 1.4f);
        }

        void OnLevelWon()
        {
            if (COOrder.OnWin(Board.BitenRenkler())) COToast.Show(COLoc2.T("ord.ready"), 2.4f);
            if (Board.IsDaily) { OnDailyWon(); return; }
            if (Board.Sira != null) { OnSiraWon(); return; }
            int n = Board.LevelNumber;
            bool replay = n < COSave.level && n <= COLevels.Count;
            bool hard = COLevels.IsHard(Board.Def);
            int stars = COLevels.StarsFor(Board.Def.par, Board.Moves, Board.Assisted);
            COOlay.BolumBitti(true, Board.Moves, stars, Board.Assisted);
            int reward, bonus;
            if (replay)
            {
                // tekrar oynama: ilerleme degismez, yalnizca kazanilan yeni yildiz basina 5 seker
                int gained = Mathf.Max(0, stars - COSave.StarsOf(n));
                reward = gained * 5;
                bonus = 0;
            }
            else
            {
                // v2.0: zorluk odulu + kalan hamle bonusu; "temiz seri" yine yardimsiz bitirmeyle
                reward = TierReward[COLevels.IsMixed(Board.Def) ? 1 : COLevels.TierOf(Board.Def)];   // karisik siparis zor bolum kadar kazandirir
                bonus = Board.MoveLimit > 0 ? PerMoveLeft * Mathf.Min(Board.MovesLeft, MovesBonusCap) : 0;
                if (!Board.Assisted) { COSave.streak++; COSave.bestStreak = Mathf.Max(COSave.bestStreak, COSave.streak); }
                else COSave.streak = 0;
                COSave.level = Mathf.Max(COSave.level, n + 1);
            }
            COSave.coins += reward + bonus;
            // v2.0: her 10 bolumde kucuk seker kesesi
            int purse = !replay && n % COJourney.PurseEvery == 0 ? COJourney.PurseCoins : 0;
            COSave.coins += purse;
            COSave.SetStars(n, stars);
            COSave.levelsPlayed++;
            COSave.Save();
            COGameCenter.Sync();
            Wake();
            if (tutorial != null) Destroy(tutorial.gameObject);
            var unlocked = replay ? null : COCollection.UnlockedAt(n);
            int mile = !replay && (n == 50 || n == 100 || n == COLevels.Count) && (COSave.milestones & MileBit(n)) == 0 ? n : 0;
            int next = replay && n + 1 < COSave.level ? n + 1 : COSave.level;
            COWin.Show(n, hard, reward, bonus, COSave.streak, stars, () =>
            {
                System.Action go1 = () => Board.NextLevel(next, () =>
                {
                    Board.InputLocked = false;
                    Hud.Refresh();
                    OnLevelStarted();
                    if (unlocked != null) COToast.Show(COLoc.F("col.unlocked", COLoc.T(unlocked.NameKey)), 2.4f);
                    COAchievements.Check();
                    MaybeAskReview(n, replay);
                });
                // v3.0: her 10 bolumde bir "Sira Bende" daveti (istege bagli; sonra da ana sayfadan oynanir)
                int ozel = !replay && n % 10 == 0 && n / 10 <= COLevels.SiraSayisi && COSave.SiraYildiz(n / 10) == 0 ? n / 10 : 0;
                System.Action go0 = ozel > 0 ? () => COSiraKart.Show(ozel, () => PlaySira(ozel), go1) : go1;
                // v1.3: 10. bolumden sonra en az 3 bolumde bir gecis reklami (reklamsiz satin alindiysa hic)
                System.Action go = () => COAds.AfterLevel(n, go0);
                // v1.2: her 10 bolumde Cay Defteri'ne yeni sayfa
                int page = replay ? -1 : COTeaBook.PageForLevel(n);
                System.Action withBook0 = page >= 0 ? () => COBookCard.Show(page, go) : go;
                // v2.0: duraga varildiysa once durak kutlamasi (odul ClaimReached icinde verilir)
                int stop = replay ? -1 : COJourney.ClaimReached();
                System.Action withBook = stop >= 0 ? () => COStopCard.Show(stop, () => { Hud.AnimateCoinsTo(COSave.coins); withBook0(); }) : withBook0;
                if (purse > 0) COToast.Show(COLoc2.F("purse", purse), 1.8f);
                if (mile > 0) COMilestone.Show(mile, withBook);
                else withBook();
            }, null, mile > 0 ? (System.Action)null : () => { ShowHome(); COAchievements.Check(); });
        }

        public static int MileBit(int n) => n == 50 ? 1 : n == 100 ? 2 : n == 150 ? 4 : 8;   // 8 = v2.0 son bolum (500)
        public static int MileReward(int n) => n == 50 ? 300 : n == 100 ? 600 : 2000;   // v2.0 ekonomisi (x3)

        // magaza puan istegi: 8., 25. ve 80. bolumden sonra birer kez (2.0.2: eskiden 20/60; cogu oyuncu 20'ye gelmeden birakiyordu).
        // Apple yilda en fazla 3 kez gosterir; veri toplanmaz.
        void MaybeAskReview(int n, bool replay)
        {
            if (replay) return;
            int bit = n == 8 ? 4 : n == 25 ? 8 : n == 80 ? 16 : 0;
            if (bit == 0 || (COSave.rated & bit) != 0) return;
            COSave.rated |= bit;
            COSave.Save();
            StartCoroutine(COAnim.Delay(1.2f, () => COOlay.PuanIste(n)));   // iOS: StoreKit, Android: Google Play penceresi
        }

        // bolum haritasindan secilen bolum (bitmis bolum = tekrar oynama)
        public void PlayLevel(int n)
        {
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(n);
            Board.SetGlassesVisible(true);
            Board.InputLocked = false;
            OnLevelStarted();
        }

        // v3.0 "Sira Bende" ozel bolumu (ana ilerleme degismez)
        public void PlaySira(int k)
        {
            var d = COLevels.GetSira(k); if (d == null) return; System.Action git = () => { if (HomeOpen) home.Hide(); Hud.SetVisible(true); Board.LoadSira(d); Board.SetGlassesVisible(true); Board.InputLocked = false; OnLevelStarted(); };
            if (CODunya.I.Sira && !HomeOpen) git(); else { Board.InputLocked = true; COSiraGecis.Ac(COLoc2.T("sira.t"), COSiraUI.No(k), git); }     // baska bir yere gidildigi belli olsun: bordo perde kapanir, dekor degisir, perde acilir
        }
        void OnSiraWon()
        {
            int k = Board.Def.n, y = Board.Sabir, eski = COSave.SiraYildiz(k); COOlay.BolumBitti(true, Board.Moves, y, Board.Assisted);
            int odul = eski == 0 ? 40 + 20 * y : Mathf.Max(0, y - eski) * 20; bool ipucu = y == 3 && eski < 3; COSave.SiraKoy(k, y); COSave.coins += odul; if (ipucu) COSave.bHint++; COSave.levelsPlayed++; COSave.Save(); COGameCenter.Sync(); Wake();
            COSiraWin.Show(k, odul, y, ipucu, PlaySira, SiraListe, ShowHome);      // ana yola donmez: siradaki ozel bolum, ozel bolumlerin listesi ya da ana sayfa
        }

        public void OpenMap()
        {
            if (ModalCount() > 0) return;
            COJourneyMap.Show();            // v2.0: cay yolculugu (duraga dokununca bolumleri acilir)
        }

        public void OpenBook()
        {
            if (ModalCount() > 0) return;
            COBookPanel.Show();
        }

        public void OpenAchievements()
        {
            if (ModalCount() > 0) return;
            COAchPanel.Show();
        }

        void OnDailyWon()
        {
            COOlay.BolumBitti(true, Board.Moves, 0, Board.Assisted);
            int reward = 0, bonus = 0;
            int today = COSave.Today;
            if (COSave.dailyLast != today)          // gunde bir kez odul
            {
                COSave.dailyStreak = COSave.dailyLast == COSave.Yesterday ? COSave.dailyStreak + 1 : 1;
                COSave.dailyLast = today;
                COSave.dailyBest = Mathf.Max(COSave.dailyBest, COSave.dailyStreak);
                reward = DailyBase;
                bonus = DailyBonus(COSave.dailyStreak);
                COSave.coins += reward + bonus;
                COSave.stDaily++;
            }
            COSave.levelsPlayed++;
            COSave.Save();
            COGameCenter.Sync();
            Wake();
            COPush.Reschedule();
            CODailyWin.Show(reward, bonus, COSave.dailyStreak, () => { ShowHome(); COAchievements.Check(); COPush.AskOnce(); });
        }

        // ne: neye harcandi (olay kaydi icin)
        public bool Spend(int price, string ne = "")
        {
            if (COSave.coins < price)
            {
                COToast.Show(COLoc.T("buy.short"));
                COAudio.Error();
                if (FindAnyObjectByType<COShop>() == null) COShop.Show();   // v2.0: seker yetmezse Carsi acilir (Lokum gibi)
                return false;
            }
            COSave.coins -= price;
            COSave.Save();
            COOlay.Harcadi(price, ne);
            Hud.AnimateCoinsTo(COSave.coins);
            home.Refresh();
            return true;
        }

        public void OpenCollection()
        {
            if (ModalCount() > 0) return;
            COCollectionPanel.Show();
        }

        public void RefreshHome() => home.Refresh();

        // "Reklamlari kaldir" teklifi (her 4. gecis reklamindan sonra ve Ayarlar'dan)
        // acik pencere kapanirken cagrilabilir (ayarlar, kazanma karti): once kapanmasini bekle
        public void OfferNoAds() => StartCoroutine(OfferNoAdsCo());

        System.Collections.IEnumerator OfferNoAdsCo()
        {
            float t = 0;
            while (ModalCount() > 0 && t < 2f) { t += COTime.Dt; yield return null; }
            if (COSave.noAds || ModalCount() > 0) yield break;
            string price = COStore.NoAdsPrice;
            string body = COLoc.T("iap.noadsB") + (string.IsNullOrEmpty(price) ? "" : "\n" + price);
            COAsk.Show(COLoc.T("iap.noads"), body, COLoc.T("iap.buy"), () => COStore.BuyNoAds(ok => { Hud.Refresh(); home.Refresh(); }));
        }

        public void OpenSettings(bool fromGame)
        {
            if (ModalCount() > 0) return;
            Board.Deselect();
            COSettings.Show(fromGame);
        }

        public void OnLanguageChanged()
        {
            var tut = FindAnyObjectByType<COTutorial>();
            if (tut != null) tut.RefreshLanguage();
            Hud.RefreshTexts();
            home.Refresh();
        }

        public void ResetProgress()
        {
            COSave.ResetProgress();
            COSave.Load(false);
            ShowHome();
            Hud.Refresh();
            home.Refresh();
            COAudio.ApplyAmbience();
        }

        void OnApplicationPause(bool paused)
        {
            if (!hazir) return;                        // kayit daha okunmadi: uzerine yazma
            AudioListener.pause = paused;              // arka planda ses tamamen durur
            if (!paused) { Wake(); return; }
            COSave.Save();
            COSave.PushCloud();
            COPush.Reschedule();
        }

        void OnApplicationQuit()
        {
            if (!hazir) return;
            COSave.Save();
            COSave.PushCloud();
            COPush.Reschedule();
        }
    }
}
