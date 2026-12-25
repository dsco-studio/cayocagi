using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Oyun ici arayuz: ust cubuk (ayarlar, bolum, seker), alt cubuk (geri al, bastan, +bardak),
    // takildin uyarisi.
    public class COHud : MonoBehaviour
    {
        // v1.2 ekonomi: seker birikiyordu, yardimlar neredeyse bedavaydi -> fiyatlar artirildi
        public const int UndoPackPrice = 240;          // v2.0: 3 geri alma
        public const int GlassPrice = 400;             // v2.0 olcum: +1 bardak kazanma sansini 18-29 puan artirir (en guclu yardim)
        public const int HintPrice = 100;
        public const int StrainerPrice = 200;          // v2.0: Suzgec (bugulu katmanlari acar)

        COBoard board;
        RectTransform root;
        Text levelText, coinText, undoCount, glassPriceText, stuckTitle, stuckBody;
        Text undoLabel, restartLabel, glassLabel;
        Image hardBadge, undoBadge, glassBadge;
        Text hardText;
        Button undoBtn, restartBtn, glassBtn, hintBtn;
        Text hintPriceText, hintLabel;
        Button strainBtn; Image strainBadge; Text strainPriceText;     // v2.0
        RectTransform startBar; Button startMoves, startGlass; Text startMovesN, startGlassN; int startLevelKey = -1; bool startGlassUsedNow;
        Image hintBadge;
        RectTransform coinPill, stuckCard;
        CanvasGroup group, stuckGroup;
        Coroutine stuckCo, pulseCo;
        int shownCoins;
        Coroutine coinCo;

        public RectTransform CoinTarget => coinPill;

        GameObject plaka, levha; Text levhaAd, levhaNo;
        RectTransform moveRow;
        readonly Image[] moveStars = new Image[3];
        Text moveText;
        int lastMoves = -1, lastPar = -1, lastLimit = -1, lastLeftPunch = -1, lastSabir = -1; bool lastAssisted; COSiraSerit serit;

        // hamle / hedef: 3 yildiz icin <= ceil(par*1.2)+2, 2 yildiz icin <= ceil(par*1.6)
        void RefreshMoves()
        {
            var d = board.Def;
            if (d == null || moveText == null) return;
            int par = d.par, m = board.Moves, lim = board.MoveLimit;
            bool asst = board.Assisted; int sab = board.Sira != null ? board.Sabir : 0;
            if (m == lastMoves && par == lastPar && asst == lastAssisted && lim == lastLimit && sab == lastSabir) return;
            bool sabirV = sab > 0 && lastSabir > sab; lastSabir = sab;
            lastMoves = m; lastPar = par; lastAssisted = asst; lastLimit = lim;
            bool sr = board.Sira != null; moveRow.gameObject.SetActive(!sr && (par > 0 || lim > 0));
            if (sr) { int kalan = lim > 0 ? board.MovesLeft : m; serit.Hamle(kalan.ToString(), lim > 0 && kalan <= 5 ? new Color(1f, .62f, .50f) : COColors.Cream, sab, sabirV); if (lim > 0 && kalan <= 5 && kalan != lastLeftPunch) { lastLeftPunch = kalan; serit.Vur(); } return; }
            if (par <= 0 && lim <= 0) return;
            int stars = sab > 0 ? sab : par > 0 ? COLevels.StarsFor(par, m, asst) : 0;
            for (int i = 0; i < 3; i++)
                moveStars[i].color = i < stars ? Color.white : COColors.A(COColors.Cream, 0.25f);
            if (lim > 0)
            {
                // v2.0: kalan hamle (5 ve alti kirmizi)
                int left = board.MovesLeft;
                moveText.text = left.ToString();
                moveText.color = left <= 5 ? new Color(1f, 0.55f, 0.45f) : COColors.Cream;
                if (left <= 5 && left != lastLeftPunch && left < 999) { lastLeftPunch = left; StartCoroutine(COAnim.Punch(moveText.transform, 0.18f, 0.25f)); }
            }
            else
            {
                int t3 = Mathf.CeilToInt(par * 1.2f) + 2, t2 = Mathf.CeilToInt(par * 1.6f);
                int target = m <= t3 && !asst ? t3 : m <= t2 ? t2 : 0;
                moveText.text = target > 0 ? m + " / " + target : m.ToString();
                moveText.color = COColors.Cream;
            }
        }

        void Update() { RefreshMoves(); AltDiz(); }
        // alt dugmeler cekmecelerin onunde durur: genis ekranda (iPad) aralari cekmecelerle birlikte acilir
        // zor rozeti: uzun ekranda hamle satirinin altinda; centikli telefonda ayni satirda, saginda (musterilerin basina binmesin)
        void RozetYer()
        {
            bool yan = COKenar.Centik && hardBadge.gameObject.activeSelf; float w = hardBadge.rectTransform.sizeDelta.x, t = 340 + w; moveRow.anchoredPosition = new Vector2(yan ? 165 - t * .5f : 0, -172); hardBadge.rectTransform.anchoredPosition = yan ? new Vector2((t - w) * .5f, -172) : new Vector2(0, -232);
        }
        float altEn, altU = -1; void AltDiz()
        {
            float w = root.rect.width; if (w < 10 || (Mathf.Abs(w - altEn) < 1 && altU == COKenar.Ust)) return; altEn = w; altU = COKenar.Ust; RozetYer(); float g = 222 * Mathf.Clamp(w / 1080f, 1f, 1.4f);
            void X(Button b, float k) { var r = (RectTransform)b.transform; r.anchoredPosition = new Vector2(g * k, r.anchoredPosition.y); } X(undoBtn, -1.5f); X(strainBtn, -.5f); X(hintBtn, .5f); X(glassBtn, 1.5f);
        }

        public static COHud Create(RectTransform safe, COBoard board)
        {
            var rt = COUI.Rect(safe, "Hud");
            COUI.Stretch(rt);
            var h = rt.gameObject.AddComponent<COHud>();
            h.root = rt;
            h.board = board;
            h.Build();
            return h;
        }

        void Build()
        {
            group = COUI.Group(gameObject);

            // ---- ust cubuk ----
            COUI.RoundButton(root, "Ayarlar", "settings", 116, COColors.Cream, COColors.Ink, () => COApp.I.OpenSettings(true))
                .transform.SetAsLastSibling();
            COUI.Place((RectTransform)root.Find("Ayarlar"), new Vector2(0, 1), new Vector2(96, -92), new Vector2(116, 116));

            var plate = COUI.Img(root, "BolumPlakasi", COArt.Pill, COColors.A(COColors.Cream, 0.96f)); plaka = plate.gameObject;
            // "Sira Bende!": kendi bordo emaye levhasi
            var lv = COSiraUI.Levha(root, 500, 122, out levhaAd, out levhaNo); COUI.Place(lv, new Vector2(.5f, 1), new Vector2(3, -92), lv.sizeDelta); levha = lv.gameObject; levha.SetActive(false);
            COUI.Place(plate.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(380, 104));
            var plateSh = COUI.Img(plate.transform, "Golge", COArt.Pill, new Color(0, 0, 0, 0.18f));
            COUI.Stretch(plateSh.rectTransform, 0, -8, 0, 8);
            plateSh.transform.SetAsFirstSibling();
            var pb = COUI.Img(plate.transform, "Cerceve", COArt.PillBorder, COColors.A(COColors.Gold, 0.7f));
            COUI.Stretch(pb.rectTransform);
            levelText = COUI.Txt(plate.transform, "", 46, COColors.Ink, true);
            COUI.Stretch(levelText.rectTransform, 10, 2, 10, 0);

            // v1.2: hamle sayaci + yildiz hedefi (bolum plakasinin altinda)
            var mv = COUI.Img(root, "Hamle", COArt.Pill, COColors.A(COColors.Night, 0.72f));
            moveRow = mv.rectTransform;
            COUI.Place(moveRow, new Vector2(0.5f, 1), new Vector2(0, -172), new Vector2(330, 66));
            // v2.0: kum saati + kalan hamle (solda), yildiz hedefi (sagda)
            var hg = COUI.Icon(moveRow, "moves", new Vector2(52, 52), Color.white);
            COUI.Place(hg.rectTransform, new Vector2(0, 0.5f), new Vector2(38, 2), new Vector2(52, 52));
            moveText = COUI.Txt(moveRow, "", 38, COColors.Cream, true, TextAnchor.MiddleLeft);
            COUI.Place(moveText.rectTransform, new Vector2(0, 0.5f), new Vector2(70, 2), new Vector2(120, 56), new Vector2(0, 0.5f));
            for (int i = 0; i < 3; i++)
            {
                var st = COUI.Icon(moveRow, "star", new Vector2(40, 40), Color.white);
                COUI.Place(st.rectTransform, new Vector2(0, 0.5f), new Vector2(214 + i * 38, 2), new Vector2(40, 40));
                moveStars[i] = st;
            }

            hardBadge = COUI.Img(root, "ZorRozeti", COArt.Pill, COColors.Tea);
            COUI.Place(hardBadge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -232), new Vector2(150, 54));
            hardText = COUI.Txt(hardBadge.transform, COLoc.T("hud.hard"), 30, COColors.Cream, true);
            COUI.Stretch(hardText.rectTransform, 0, 1, 0, 0);
            hardText.horizontalOverflow = HorizontalWrapMode.Overflow; COUI.Fit(levelText, 28);
            serit = COSiraSerit.Kur(root, board);

            var coin = COUI.Img(root, "Seker", COArt.Pill, COColors.A(COColors.Cream, 0.96f));
            coinPill = coin.rectTransform;
            COUI.Place(coinPill, new Vector2(1, 1), new Vector2(-150, -92), new Vector2(230, 96));
            var cb = COUI.Img(coin.transform, "Cerceve", COArt.PillBorder, COColors.A(COColors.Gold, 0.7f));
            COUI.Stretch(cb.rectTransform);
            var coinIcon = COUI.Icon(coin.transform, "sugar", new Vector2(76, 76), Color.white);
            COUI.Place(coinIcon.rectTransform, new Vector2(0, 0.5f), new Vector2(46, 2), new Vector2(76, 76));
            coinText = COUI.Txt(coin.transform, "0", 44, COColors.Ink, true, TextAnchor.MiddleCenter);
            COUI.Stretch(coinText.rectTransform, 80, 2, 14, 0);

            // ---- alt cubuk ----
            float y = 150, d = 146, gap = 222;
            undoBtn = COUI.RoundButton(root, "GeriAl", "undo", d, COColors.Cream, COColors.TeaDark, OnUndo);
            COUI.Place((RectTransform)undoBtn.transform, new Vector2(0.5f, 0), new Vector2(-gap * 1.5f, y), new Vector2(d, d));
            undoCount = COUI.Badge(undoBtn.transform.Find("Yuz"), COColors.Tea, COColors.Cream, out undoBadge);

            // v2.0: Bastan ust cubukta (ayarlarin yaninda); alt cubukta Suzgec
            restartBtn = COUI.RoundButton(root, "Bastan", "restart", 100, COColors.Cream, COColors.TeaDark, OnRestart);
            COUI.Place((RectTransform)restartBtn.transform, new Vector2(0, 1), new Vector2(222, -92), new Vector2(100, 100)); COUI.Genislet(restartBtn, 14);
            strainBtn = COUI.RoundButton(root, "Suzgec", "strainer", d, COColors.Cream, COColors.TeaDark, OnStrainer);
            COUI.Place((RectTransform)strainBtn.transform, new Vector2(0.5f, 0), new Vector2(-gap * 0.5f, y), new Vector2(d, d));
            strainPriceText = COUI.Badge(strainBtn.transform.Find("Yuz"), COColors.Gold, COColors.Ink, out strainBadge);
            strainBadge.rectTransform.sizeDelta = new Vector2(96, 58);

            hintBtn = COUI.RoundButton(root, "Ipucu", "hint", d, COColors.Cream, COColors.TeaDark, OnHint);
            COUI.Place((RectTransform)hintBtn.transform, new Vector2(0.5f, 0), new Vector2(gap * 0.5f, y), new Vector2(d, d));
            hintPriceText = COUI.Badge(hintBtn.transform.Find("Yuz"), COColors.Gold, COColors.Ink, out hintBadge);
            hintBadge.rectTransform.sizeDelta = new Vector2(96, 58);

            glassBtn = COUI.RoundButton(root, "Bardak", "addglass", d, COColors.Cream, COColors.TeaDark, OnGlass);
            COUI.Place((RectTransform)glassBtn.transform, new Vector2(0.5f, 0), new Vector2(gap * 1.5f, y), new Vector2(d, d));
            glassPriceText = COUI.Badge(glassBtn.transform.Find("Yuz"), COColors.Gold, COColors.Ink, out glassBadge);
            glassBadge.rectTransform.sizeDelta = new Vector2(96, 58);

            undoLabel = SmallLabel(undoBtn.transform, COLoc.T("hud.undo"));
            restartLabel = SmallLabel(strainBtn.transform, COLoc2.T("hud.strainer"));
            glassLabel = SmallLabel(glassBtn.transform, COLoc.T("hud.glass"));
            hintLabel = SmallLabel(hintBtn.transform, COLoc.T("hud.hint"));

            // ---- v2.0: bolum oncesi guclendiriciler (ilk dokmeye kadar gorunur) ----
            startBar = COUI.Rect(root, "BaslangicGuclendirici");
            // bardaklarin ustune binmesin: ust cubugun altinda (zor rozetinin altinda) dursun
            COUI.Place(startBar, new Vector2(0.5f, 1), new Vector2(0, -622), new Vector2(640, 170));
            startMoves = StartChip("moves", COLoc2.T("b.moves3"), -130, out startMovesN, () =>
            {
                if (COSave.bMoves3 <= 0 || board.Moves > 0) return;
                COSave.bMoves3--; COSave.Save();
                board.AddMovesFree(3);
                COFx.I.Sparkles(CODunya.I.Duzlem(startMoves.transform.position), COColors.Gold, 8, 0.6f);
                Refresh();
            });
            startGlass = StartChip("emptyglass", COLoc2.T("b.startglass.s"), 130, out startGlassN, () =>
            {
                if (COSave.bStartGlass <= 0 || board.Moves > 0 || startGlassUsedNow) return;
                if (!board.AddStartGlass()) return;
                startGlassUsedNow = true;
                COSave.bStartGlass--; COSave.Save();
                Refresh();
            });

            // ---- takildin karti ----
            var sc = COUI.Card(root, "TakildinKarti", new Vector2(860, 200), COColors.A(COColors.Cream, 0.98f), 0.3f);
            stuckCard = (RectTransform)sc.transform.parent;
            COUI.Place(stuckCard, new Vector2(0.5f, 0), new Vector2(0, 390), new Vector2(860, 196));
            stuckTitle = COUI.Txt(sc.transform, "", 44, COColors.TeaDark, true);
            COUI.Place(stuckTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -52), new Vector2(800, 60));
            stuckBody = COUI.Txt(sc.transform, "", 32, COColors.InkSoft);
            COUI.Place(stuckBody.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 62), new Vector2(790, 90));
            stuckGroup = COUI.Group(stuckCard.gameObject);
            stuckGroup.alpha = 0;
            stuckGroup.blocksRaycasts = false;
            stuckCard.gameObject.SetActive(false);

            board.Changed += Refresh;
            board.LoopDetected += OnLoop;
            board.StuckChanged += OnStuckChanged;
            Refresh();
        }

        // bolum oncesi guclendirici: parlayan yuvarlak dugme + sayi rozeti + alt yazi (ust cubugun altinda)
        Button StartChip(string icon, string label, float x, out Text count, System.Action a)
        {
            var glow = COUI.Img(startBar, "Isik", COArt.Get("fx_glow"), new Color(1f, 0.82f, 0.4f, 0.55f));
            COUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 10), new Vector2(240, 240));
            var b = COUI.RoundButton(startBar, "Cip", icon, 116, COColors.Cream, COColors.TeaDark, a);
            COUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 10), new Vector2(116, 116));
            glow.transform.SetParent(b.transform, true);
            glow.transform.SetAsFirstSibling();
            b.gameObject.AddComponent<COMapPulse>();
            var face = b.transform.Find("Yuz");
            var badge = COUI.Img(face, "Sayi", COArt.Pill, COColors.Green);
            badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = new Vector2(0.86f, 0.86f);
            badge.rectTransform.sizeDelta = new Vector2(60, 54);
            count = COUI.Txt(badge.transform, "0", 30, COColors.Cream, true);
            COUI.Stretch(count.rectTransform, 0, 2, 0, 0);
            var t = COUI.Txt(b.transform, label, 28, COColors.Cream, true);
            t.name = "Yazi";
            COUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -28), new Vector2(250, 40));
            COUI.Fit(t, 16);
            COUI.Zeminle(t, 34, 42, .78f);      // kilimin sacagi ustunde okunsun
            return b;
        }

        Text SmallLabel(Transform parent, string s)
        {
            var t = COUI.Txt(parent, s, 30, COColors.Cream, true);
            COUI.Place(t.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -34), new Vector2(240, 44));
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.12f, 0.06f, 0.03f, 0.75f);
            o.effectDistance = new Vector2(2, -2);
            var s2 = t.gameObject.AddComponent<Shadow>();
            s2.effectColor = new Color(0, 0, 0, 0.45f);
            s2.effectDistance = new Vector2(0, -4);
            return t;
        }

        void OnDestroy()
        {
            if (board != null)
            {
                board.Changed -= Refresh;
                board.LoopDetected -= OnLoop;
                board.StuckChanged -= OnStuckChanged;
            }
        }

        public void RefreshTexts()
        {
            hardText.text = COLoc.T("hud.hard");
            undoLabel.text = COLoc.T("hud.undo");
            restartLabel.text = COLoc2.T("hud.strainer");
            glassLabel.text = COLoc.T("hud.glass");
            hintLabel.text = COLoc.T("hud.hint");
            if (serit != null) serit.Yenile();                       // "Simdi" etiketi eski dilde kaliyordu
            // v2.0: bolum oncesi cipler de dil degisince yenilensin
            var ml = startMoves != null ? startMoves.transform.Find("Yazi") : null;
            if (ml) ml.GetComponent<Text>().text = COLoc2.T("b.moves3");
            var gl = startGlass != null ? startGlass.transform.Find("Yazi") : null;
            if (gl) gl.GetComponent<Text>().text = COLoc2.T("b.startglass.s");
            Refresh();
        }

        public void Refresh()
        {
            if (board.Def == null) return;
            levelText.text = COLevels.Title(board.Def, board.LevelNumber);
            bool karma = COLevels.IsMixed(board.Def), sr = board.Sira != null; plaka.SetActive(!sr); levha.SetActive(sr); if (sr) { levhaAd.text = COLoc2.T("sira.t"); levhaNo.text = COSiraUI.No(board.Def.n); }
            hardBadge.gameObject.SetActive(!sr && (karma || COLevels.IsHard(board.Def)));
            hardText.text = karma ? COLoc.T("hud.mixed") : COLevels.IsVeryHard(board.Def) ? COLoc2.T("hud.vhard") : COLoc.T("hud.hard");
            hardBadge.color = karma ? COColors.Green : COLevels.IsVeryHard(board.Def) ? COColors.TeaDark : COColors.Tea;
            hardBadge.rectTransform.sizeDelta = new Vector2(Mathf.Max(150, hardText.preferredWidth + 44), 54); RozetYer();
            lastMoves = -1; RefreshMoves();
            // v2.0: ucretsiz hak + stok sayisi (yesil), yoksa fiyat (altin)
            int undoN = board.UndosLeft + COSave.bUndo;
            undoCount.text = undoN > 0 ? undoN.ToString() : "+";
            undoBadge.color = undoN > 0 ? COColors.Green : COColors.Gold;
            undoCount.color = undoN > 0 ? COColors.Cream : COColors.Ink;
            glassBadge.gameObject.SetActive(!board.ExtraGlassUsed);
            StockBadge(glassBadge, glassPriceText, COSave.bGlass, GlassPrice);
            StockBadge(hintBadge, hintPriceText, COSave.bHint, HintPrice);
            StockBadge(strainBadge, strainPriceText, COSave.bStrainer, StrainerPrice);
            SetDim(strainBtn, !board.HasHidden);
            // bolum oncesi guclendiriciler: yalniz hamle sinirli bolumde, ilk dokmeden once ve stok varsa
            int key = board.LevelNumber * 1000 + board.GlassCount;
            if (board.Moves == 0 && startLevelKey != board.LevelNumber) { startLevelKey = board.LevelNumber; startGlassUsedNow = false; }
            bool showStart = board.Moves == 0 && board.MoveLimit > 0 && !board.Won && board.TapFilter == null && (COSave.bMoves3 > 0 || (COSave.bStartGlass > 0 && !startGlassUsedNow));
            startBar.gameObject.SetActive(showStart); if (showStart) startBar.position = new Vector3(startBar.position.x, (0.5f + (CODunya.I.TezY - 0.62f * CODunya.I.K) / CODunya.I.H) * Screen.height, startBar.position.z);     // 3.0: tezgahin on yuzunde durur, musterileri ortmez
            if (showStart)
            {
                startMoves.gameObject.SetActive(COSave.bMoves3 > 0);
                startGlass.gameObject.SetActive(COSave.bStartGlass > 0 && !startGlassUsedNow);
                startMovesN.text = COSave.bMoves3.ToString();
                startGlassN.text = COSave.bStartGlass.ToString();
                // tek guclendirici varsa ortada dursun
                bool both = startMoves.gameObject.activeSelf && startGlass.gameObject.activeSelf;
                ((RectTransform)startMoves.transform).anchoredPosition = new Vector2(both ? -130 : 0, 10);
                ((RectTransform)startGlass.transform).anchoredPosition = new Vector2(both ? 130 : 0, 10);
            }
            SetDim(glassBtn, board.ExtraGlassUsed);
            SetDim(undoBtn, !board.CanUndo);
            if (coinCo == null) { shownCoins = COSave.coins; coinText.text = shownCoins.ToString(); }
        }

        static void StockBadge(Image badge, Text t, int stock, int price)
        {
            t.text = stock > 0 ? stock.ToString() : price.ToString();
            badge.color = stock > 0 ? COColors.Green : COColors.Gold;
            t.color = stock > 0 ? COColors.Cream : COColors.Ink;
            badge.rectTransform.sizeDelta = stock > 0 ? new Vector2(66, 58) : new Vector2(96, 58);
        }

        static void SetDim(Button b, bool dim)
        {
            var g = COUI.Group(b.gameObject);
            g.alpha = dim ? 0.55f : 1f;
        }

        // ---- butonlar ----

        void OnUndo()
        {
            if (board.Won) return;
            if (!board.CanUndo) { COToast.Show(COLoc.T("undo.nothing")); return; }
            if (board.UndosLeft <= 0 && COSave.bUndo > 0)
            {
                COSave.bUndo--; COSave.Save();
                board.AddUndos(1);
            }
            if (board.UndosLeft <= 0)
            {
                COConfirm.Show(COLoc2.T("undo.buy3"), COLoc2.T("undo.none3"), "undo", UndoPackPrice, () =>
                {
                    if (COApp.I.Spend(UndoPackPrice, "undo3")) { board.AddUndos(3); board.Undo(); }
                });
                return;
            }
            board.Undo();
        }

        void OnRestart()
        {
            if (board.Won) return;
            StartCoroutine(COAnim.Punch(restartBtn.transform, 0.1f, 0.25f));
            COApp.I.RestartLevel();
        }

        public void DebugHint() => OnHint();     // ekran turu

        void OnHint()
        {
            if (board.Won || board.TapFilter != null) return;   // ogretici sirasinda kapali
            if (board.HintPending) return;
            if (COSave.bHint > 0) { IpucuGoster(() => { COSave.bHint--; COSave.Save(); Refresh(); }, false); return; }
            if (COSave.coins < HintPrice)
            {
                // v1.3: seker yetmiyorsa kisa bir odullu reklamla ucretsiz ipucu
                if (!COAds.RewardedReady) { COApp.I.Spend(HintPrice); return; }   // yetmez: uyari + Carsi
                COAsk.Show(COLoc.T("buy.short"), COLoc.T("ad.hintB"), COLoc.T("ad.watch"), () =>
                    COAds.ShowRewarded(ok => { if (ok) IpucuGoster(null, true); }, "hint"));
                return;
            }
            IpucuGoster(() => COApp.I.Spend(HintPrice, "hint"), false);
        }

        // ipucu verilince "odendi" cagrilir (hak ya da seker duser). Cikmazdaysa tahta son cozulebilir ana geri sarilir.
        // Reklamla alinan ipucu gosterilemezse hak olarak saklanir: izlenen reklam bosa gitmez.
        void IpucuGoster(System.Action odendi, bool reklamla)
        {
            if (board.Won) { if (reklamla) IpucuSakla(); return; }
            board.RequestHint(ok =>
            {
                if (ok)
                {
                    odendi?.Invoke();
                    if (board.HintRewound > 0) COToast.Show(COLoc2.T("hint.rewind"), 3.2f);
                    return;
                }
                if (reklamla) IpucuSakla();
                else if (!board.Won) COToast.Show(COLoc.T("hint.none"), 2f);
            });
        }

        void IpucuSakla()
        {
            COSave.bHint++; COSave.Save(); Refresh();
            COToast.Show(COLoc2.T("hint.kept"), 2.4f);
        }

        void OnGlass()
        {
            if (board.Won) return;
            if (board.ExtraGlassUsed) { COToast.Show(COLoc.T("glass.used")); return; }
            if (COSave.bGlass > 0)
            {
                if (board.AddEmptyGlass()) { COSave.bGlass--; COSave.Save(); Refresh(); }
                return;
            }
            COConfirm.Show(COLoc.T("glass.buy"), "", "addglass", GlassPrice, () =>
            {
                if (COApp.I.Spend(GlassPrice, "glass")) board.AddEmptyGlass();
            },
            // v1.3: ya da odullu reklam izleyerek ucretsiz
            COAds.RewardedReady ? (System.Action)(() => COAds.ShowRewarded(ok => { if (ok && !board.Won) board.AddEmptyGlass(); }, "glass")) : null);
        }

        void OnStrainer()
        {
            if (board.Won || board.TapFilter != null) return;
            if (!board.HasHidden) { COToast.Show(COLoc2.T("strainer.none"), 1.8f); return; }
            if (COSave.bStrainer > 0)
            {
                if (board.RevealHidden()) { COSave.bStrainer--; COSave.Save(); Refresh(); }
                return;
            }
            COConfirm.Show(COLoc2.T("strainer.buy"), COLoc2.T("strainer.body"), "strainer", StrainerPrice, () =>
            {
                if (COApp.I.Spend(StrainerPrice, "strainer")) board.RevealHidden();
            },
            COAds.RewardedReady ? (System.Action)(() => COAds.ShowRewarded(ok => { if (ok && !board.Won) board.RevealHidden(); }, "strainer")) : null);
        }

        // ---- seker sayaci ----

        public void AnimateCoinsTo(int target, float delay = 0f)
        {
            if (coinCo != null) StopCoroutine(coinCo);
            coinCo = StartCoroutine(CoinRoutine(target, delay));
        }

        IEnumerator CoinRoutine(int target, float delay)
        {
            if (delay > 0) yield return COTime.Wait(delay);
            int from = shownCoins;
            float dur = Mathf.Clamp(Mathf.Abs(target - from) * 0.04f, 0.25f, 0.9f);
            int last = from;
            yield return COAnim.Run(dur, t =>
            {
                int v = Mathf.RoundToInt(Mathf.Lerp(from, target, COAnim.OutCubic(t)));
                if (v != last && target > from && (v % 2 == 0)) COAudio.Coin();
                last = v;
                coinText.text = v.ToString();
            });
            shownCoins = target;
            coinText.text = target.ToString();
            StartCoroutine(COAnim.Punch(coinPill, 0.15f, 0.3f));
            coinCo = null;
        }

        public void PunchCoins()
        {
            StartCoroutine(COAnim.Punch(coinPill, 0.2f, 0.35f));
        }

        // ---- donguye girdi: ipucu butonu nabiz atar ----
        void OnLoop()
        {
            COToast.Show(COLoc.T("loop.nudge"), 2.6f);
            StartCoroutine(HintPulse());
        }

        IEnumerator HintPulse()
        {
            for (int i = 0; i < 4; i++)
            {
                yield return COAnim.Punch(hintBtn.transform, 0.14f, 0.45f);
                yield return COTime.Wait(0.25f);
            }
        }

        // ---- takildin ----

        void OnStuckChanged()
        {
            if (stuckCo != null) StopCoroutine(stuckCo);
            if (pulseCo != null) { StopCoroutine(pulseCo); pulseCo = null; }
            stuckCo = StartCoroutine(StuckRoutine(board.IsStuck && !board.Won));
        }

        IEnumerator StuckRoutine(bool show)
        {
            if (show)
            {
                yield return COTime.Wait(0.7f);   // dokme animasyonu bitsin
                if (!board.IsStuck) yield break;
                stuckTitle.text = COLoc.T("stuck.title");
                stuckBody.text = COLoc.T("stuck.body");
                stuckCard.gameObject.SetActive(true);
                COAudio.Play("sfx_error", 0.4f, 0f, 0.8f);
                yield return COAnim.Run(0.35f, t =>
                {
                    stuckGroup.alpha = t;
                    stuckCard.anchoredPosition = new Vector2(0, Mathf.LerpUnclamped(330, 390, COAnim.OutBack(t)));
                });
                pulseCo = StartCoroutine(Pulse());
            }
            else if (stuckCard.gameObject.activeSelf)
            {
                yield return COAnim.Run(0.2f, t => stuckGroup.alpha = 1f - t);
                stuckCard.gameObject.SetActive(false);
            }
            stuckCo = null;
        }

        IEnumerator Pulse()
        {
            while (true)
            {
                yield return COAnim.Punch(undoBtn.transform, 0.08f, 0.4f);
                if (!board.ExtraGlassUsed) yield return COAnim.Punch(glassBtn.transform, 0.08f, 0.4f);
                yield return COTime.Wait(1.2f);
            }
        }

        public void SetVisible(bool v, bool animate = true)
        {
            StopCoroutine(nameof(FadeTo));
            if (!animate) { group.alpha = v ? 1 : 0; group.blocksRaycasts = v; return; }
            StartCoroutine(FadeTo(v ? 1f : 0f));
        }

        IEnumerator FadeTo(float a)
        {
            group.blocksRaycasts = a > 0.5f;
            float from = group.alpha;
            yield return COAnim.Run(0.25f, t => group.alpha = Mathf.Lerp(from, a, t));
        }
    }
}
