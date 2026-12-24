using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CayOcagi
{
    // Kodla uGUI uretimi icin kucuk fabrika. Tasarim cozunurlugu 1080x1920.
    public static class COUI
    {
        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Stretch(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        // anchor: (0..1, 0..1) ekran icindeki nokta; pos: o noktaya gore piksel kayma
        public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Img(Transform parent, string name, Sprite s, Color c, bool raycast = false)
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = s;
            img.color = c;
            img.raycastTarget = raycast;
            if (s != null && s.border.sqrMagnitude > 0) img.type = UnityEngine.UI.Image.Type.Sliced;
            if (s != null && (s.name == "ui_pill" || s.name == "ui_pill_border")) rt.gameObject.AddComponent<COHap>();
            return img;
        }

        public static Text Txt(Transform parent, string str, int size, Color c, bool bold = false,
                                TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = Rect(parent, "Yazi");
            var tx = rt.gameObject.AddComponent<Text>();
            tx.font = bold ? COArt.BoldFont : COArt.UIFont;
            tx.text = str;
            tx.fontSize = size;
            tx.color = c;
            tx.alignment = align;
            tx.raycastTarget = false;
            tx.horizontalOverflow = HorizontalWrapMode.Wrap;
            tx.verticalOverflow = VerticalWrapMode.Overflow;
            tx.lineSpacing = 1.05f;
            if (size >= 14 && size <= 44) { rt.gameObject.AddComponent<COBuyuk>().taban = size; if (COSave.big) tx.fontSize = Mathf.RoundToInt(size * 1.16f); }
            return tx;
        }

        // yumusak golgeli kart
        public static Image Card(Transform parent, string name, Vector2 size, Color c, float shadow = 0.28f)
        {
            var root = Rect(parent, name);
            root.sizeDelta = size;
            var sh = Img(root, "Golge", COArt.Shadow, new Color(0.12f, 0.05f, 0.02f, shadow));
            Stretch(sh.rectTransform, -34, -46, -34, -22);
            var bg = Img(root, "Zemin", COArt.CardBg, c, true);
            Stretch(bg.rectTransform);
            // ince altin cerceve
            var br = Img(bg.transform, "Cerceve", COArt.CardBorder, COColors.A(COColors.GoldDark, 0.85f));
            Stretch(br.rectTransform);
            return bg;
        }

        // buyuk madalyonlar icin yapay zeka altin halka (ebeveyn dairenin ustune, biraz tasarak)
        public static Image GoldRing(Transform parent)
        {
            var r = Img(parent, "Halka", COArt.Get("portrait_ring"), Color.white);
            r.preserveAspect = true;
            var rt = r.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            float pad = ((RectTransform)parent).sizeDelta.x * 0.05f;
            rt.offsetMin = new Vector2(-pad, -pad); rt.offsetMax = new Vector2(pad, pad);
            return r;
        }

        // ikon + yazi grubunu bulundugu kutunun tam ortasina hizalar (yazi genisligi olculur)
        public static void CenterRow(Graphic icon, Text t, float gap = 10f, float maxW = 0f, float dy = 2f)
        {
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.alignment = TextAnchor.MiddleCenter;
            float tw = t.preferredWidth;
            if (maxW > 0 && tw > maxW)
            {
                t.fontSize = Mathf.Max(14, Mathf.FloorToInt(t.fontSize * maxW / tw));
                tw = t.preferredWidth;
            }
            float iw = icon.rectTransform.sizeDelta.x;
            float total = iw + gap + tw;
            var irt = icon.rectTransform;
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0.5f); irt.pivot = new Vector2(0.5f, 0.5f);
            irt.anchoredPosition = new Vector2(-total / 2f + iw / 2f, dy);
            var trt = t.rectTransform;
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f); trt.pivot = new Vector2(0.5f, 0.5f);
            trt.sizeDelta = new Vector2(tw + 6, Mathf.Max(trt.sizeDelta.y, t.fontSize * 1.6f));
            trt.anchoredPosition = new Vector2(-total / 2f + iw + gap + tw / 2f, dy);
        }

        // ikon ve kisa yazilardan olusan satir (yazi yerine gorsel): "@ikon" ikon, digerleri yazi; " " bosluk.
        // Hepsi olculup kutunun tam ortasina dizilir.
        public static RectTransform IconRow(Transform parent, float h, Color textColor, params string[] parts)
        {
            var row = Rect(parent, "IkonSatiri");
            row.anchorMin = row.anchorMax = new Vector2(0.5f, 0.5f);
            row.anchoredPosition = new Vector2(0, 4);
            var items = new System.Collections.Generic.List<RectTransform>();
            var widths = new System.Collections.Generic.List<float>();
            foreach (var p in parts)
            {
                if (p == " ") { items.Add(null); widths.Add(h * 0.45f); continue; }
                if (p.StartsWith("@"))
                {
                    var ic = Icon(row, p.Substring(1), new Vector2(h, h), COArt.IsColorIcon(p.Substring(1)) ? Color.white : textColor);
                    items.Add(ic.rectTransform); widths.Add(h);
                }
                else
                {
                    var t = Txt(row, p, Mathf.RoundToInt(h * 0.72f), textColor, true);
                    t.horizontalOverflow = HorizontalWrapMode.Overflow;
                    float w = t.preferredWidth + 4;
                    t.rectTransform.sizeDelta = new Vector2(w, h);
                    var o = t.gameObject.AddComponent<Shadow>();
                    o.effectColor = new Color(0, 0, 0, 0.25f); o.effectDistance = new Vector2(0, -2);
                    items.Add(t.rectTransform); widths.Add(w);
                }
            }
            const float gap = 6f;
            float total = 0; foreach (var w in widths) total += w; total += gap * (widths.Count - 1);
            float x = -total / 2f;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null)
                {
                    items[i].anchorMin = items[i].anchorMax = items[i].pivot = new Vector2(0.5f, 0.5f);
                    items[i].anchoredPosition = new Vector2(x + widths[i] / 2f, 0);
                }
                x += widths[i] + gap;
            }
            row.sizeDelta = new Vector2(total, h);
            return row;
        }

        // pencere zemini: ceviz cerceveli parsomen (9 dilim), altinda yumusak golge
        public static Image Panel(Transform parent, string name, Vector2 size)
        {
            var root = Rect(parent, name);
            root.sizeDelta = size;
            var sh = Img(root, "Golge", COArt.Shadow, new Color(0.10f, 0.04f, 0.01f, 0.40f));
            Stretch(sh.rectTransform, -40, -56, -40, -26);
            var bg = Img(root, "Zemin", COArt.Panel, Color.white, true);
            bg.pixelsPerUnitMultiplier = 1.3f;   // cerceve ~32 px: icerige yer kalsin
            Stretch(bg.rectTransform);
            return bg;
        }

        // basligin arkasina serit (kirmizi/yesil); yazinin genisligine gore uzar
        public static Image Ribbon(Transform parent, Text title, bool green = false)
        {
            var r = Img(parent, "Serit", green ? COArt.RibbonGreen : COArt.RibbonRed, Color.white);
            r.preserveAspect = false;
            var trt = title.rectTransform;
            r.rectTransform.anchorMin = trt.anchorMin; r.rectTransform.anchorMax = trt.anchorMax;
            r.rectTransform.pivot = trt.pivot;
            float w = Mathf.Clamp(title.preferredWidth + 260, 520, 820);
            r.rectTransform.sizeDelta = new Vector2(w, Mathf.Min(w * 0.27f, 150f));
            // seridin kumas bandi gorselin ust yarisinda (merkezi gorsel merkezinin %18 yukarisi): yazi bandin ortasina gelsin
            r.rectTransform.anchoredPosition = trt.anchoredPosition + new Vector2(0, -r.rectTransform.sizeDelta.y * 0.18f);
            r.transform.SetSiblingIndex(title.transform.GetSiblingIndex());
            title.color = COColors.Cream;
            var o = title.GetComponent<Outline>();
            if (o == null) o = title.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.25f, 0.05f, 0.02f, 0.7f);
            o.effectDistance = new Vector2(2, -2);
            return r;
        }

        public static Button Btn(Transform parent, string name, Vector2 size, Color c, Action onClick,
                                    Sprite sprite = null, bool shadow = true)
        {
            var rt = Rect(parent, name);
            rt.sizeDelta = size;
            if (shadow)
            {
                var sh = Img(rt, "Golge", sprite ?? COArt.Btn3D, new Color(0.10f, 0.04f, 0.01f, 0.28f));
                Stretch(sh.rectTransform, 2, -9, 2, 9);
            }
            var face = Img(rt, "Yuz", sprite ?? COArt.Btn3D, c, true);
            Stretch(face.rectTransform);
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = face;
            b.transition = Selectable.Transition.None;
            var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
            b.onClick.AddListener(() =>
            {
                COAudio.Tap();
                COHaptics.Play(COHaptics.Kind.Light);
                onClick?.Invoke();
            });
            rt.gameObject.AddComponent<COPress>().Target = face.rectTransform;
            return b;
        }

        // v2.0: tek/az satirlik etiket kutusuna sigmazsa yaziyi kucult (en az min punto). Kutu en az bir satir almali.
        // kucuk yazinin arkasina yaziya gore uzayan koyu zemin
        public static void Zeminle(Text t, float bosluk = 26, float boy = 40, float koyu = .66f) { var z = Img(t.transform.parent, "YaziZemini", COArt.Pill, COColors.A(COColors.Night, koyu)); z.transform.SetSiblingIndex(t.transform.GetSiblingIndex()); var e = z.gameObject.AddComponent<COYaziZemini>(); e.yazi = t; e.bosluk = bosluk; e.boy = boy; }

        public static Text Fit(Text t, int min)
        {
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Mathf.Min(min, t.fontSize);
            t.resizeTextMaxSize = t.fontSize;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        public static Text Label(Button b, string str, int size, Color c, bool bold = true)
        {
            var face = b.transform.Find("Yuz");
            var t = Txt(face, str, size, c, bold);
            Stretch(t.rectTransform, 24, 12, 24, 0);       // alt 3B dudak payi
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.22f);
            sh.effectDistance = new Vector2(0, -3);
            return t;
        }

        public static Image Icon(Transform parent, string icon, Vector2 size, Color c)
        {
            // renkli (v2.0) ikonlar boyanmaz: yalnizca saydamlik alinir; soluk istenmisse (a < 0.5) gri tonlanir
            if (COArt.IsColorIcon(icon)) c = c.a < 0.5f ? new Color(0.75f, 0.72f, 0.68f, Mathf.Max(c.a, 0.35f)) : new Color(1f, 1f, 1f, c.a);
            var img = Img(parent, "Ikon", COArt.Icon(icon), c);
            img.rectTransform.sizeDelta = size;
            img.preserveAspect = true;
            return img;
        }

        // yuvarlak ikon butonu (alt cubuk)
        public static Button RoundButton(Transform parent, string name, string icon, float d, Color c, Color iconColor, Action onClick)
        {
            var b = Btn(parent, name, new Vector2(d, d), c, onClick, COArt.BtnCircle);
            var face = b.transform.Find("Yuz");
            var ring = Img(face, "Halka", COArt.Ring, COColors.A(COColors.Gold, 0.85f));
            Stretch(ring.rectTransform);
            var ic = Icon(face, icon, new Vector2(d * 0.50f, d * 0.50f), iconColor);
            ic.rectTransform.anchoredPosition = new Vector2(0, d * 0.03f);
            return b;
        }

        // kucuk dugmelerin dokunma alani gorselden genis olsun (en az 44 pt)
        public static void Genislet(Button b, float px) { if (b.targetGraphic != null) b.targetGraphic.raycastPadding = Vector4.one * -px; }

        // sag ustte kucuk sayi rozeti
        public static Text Badge(Transform parent, Color bg, Color fg, out Image badge)
        {
            badge = Img(parent, "Rozet", COArt.Pill, bg);
            badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = new Vector2(0.86f, 0.86f);
            badge.rectTransform.sizeDelta = new Vector2(66, 58);
            var t = Txt(badge.transform, "0", 32, fg, true);
            Stretch(t.rectTransform, 0, 2, 0, 0);
            return t;
        }

        // Secili koleksiyonla cizilen cay: tabak + sivi + bardak (+ istege bagli buhar) katmanlari.
        // Oranlar tools/art/hero_layers.py ciktisi (x0, y0, x1, y1; sol-ust 0..1).
        public static readonly Vector4 HeroGlass = new Vector4(0.3172f, -0.0151f, 0.6816f, 0.8192f);
        public static readonly Vector4 HeroSaucer = new Vector4(-0.0069f, 0.6529f, 1.0052f, 1.0000f);
        public static readonly Vector4 WinGlass = new Vector4(0.3452f, 0.2100f, 0.6548f, 0.8296f);
        public static readonly Vector4 WinSaucer = new Vector4(0.0698f, 0.7061f, 0.9297f, 0.9639f);

        // cup: "hero_cup" ya da "win_cup" (sivi + bardak onceden birlestirilmis; dogrusal renk uzayinda
        // yari saydam cam sivinin ustunde fazla parlak gorundugu icin). Tabak ayri katman.
        public static RectTransform TeaCup(Transform parent, string cup, Vector4 saucerFr)
        {
            var root = Rect(parent, "Cay");
            Layer(root, "Tabak", COArt.Get(COCollection.SaucerSprite), saucerFr);
            Layer(root, "Fincan", COArt.Get(CupSprite(cup)), new Vector4(0, 0, 1, 1));
            root.gameObject.name = "Cay|" + cup;
            return root;
        }

        static string CupSprite(string cup) => cup + COCollection.GlassSprite.Substring("glass".Length);

        // secim degisince bardak ve tabak gorsellerini yenile
        public static void RefreshTeaCup(RectTransform cup)
        {
            if (cup == null) return;
            string prefix = cup.gameObject.name.Substring(4);
            var t = cup.Find("Tabak"); if (t) t.GetComponent<Image>().sprite = COArt.Get(COCollection.SaucerSprite);
            var g = cup.Find("Fincan"); if (g) g.GetComponent<Image>().sprite = COArt.Get(CupSprite(prefix));
        }

        static void Layer(RectTransform root, string name, Sprite s, Vector4 f)
        {
            var img = Img(root, name, s, Color.white);
            var rt = img.rectTransform;
            rt.anchorMin = new Vector2(f.x, 1f - f.w);
            rt.anchorMax = new Vector2(f.z, 1f - f.y);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static CanvasGroup Group(GameObject go)
        {
            var g = go.GetComponent<CanvasGroup>();
            if (g == null) g = go.AddComponent<CanvasGroup>();
            return g;
        }

        // tam ekran karartma + tiklamayi yutma
        // ustten asagi koyulasan perde: ust ~%22 acik (musteriler gorunur), %30'dan sonra tam koyu
        static Sprite gecis;
        public static Sprite Gecis { get { if (gecis != null) return gecis; const int n = 128; var t = new Texture2D(4, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var c = new Color32[4 * n]; for (int j = 0; j < n; j++) { float v = 1 - j / (n - 1f), a = Mathf.Lerp(.12f, 1, Mathf.SmoothStep(0, 1, (v - .20f) / .12f)); for (int i = 0; i < 4; i++) c[j * 4 + i] = new Color32(255, 255, 255, (byte)(a * 255)); } t.SetPixels32(c); t.Apply(); return gecis = Sprite.Create(t, new Rect(0, 0, 4, n), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect); } }

        public static Image Dim(Transform parent, float alpha = 0.55f, Action onClick = null)
        {
            var d = Img(parent, "Karartma", COArt.Px, new Color(0.06f, 0.03f, 0.02f, alpha), true);
            Stretch(d.rectTransform, -10, -10, -10, -10);
            if (onClick != null)
            {
                var b = d.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => onClick());
            }
            return d;
        }

        public static IEnumerator ShowModal(RectTransform card, CanvasGroup g)
        {
            g.alpha = 0f;
            // hareketi azalt: sicramasiz, yalnizca yumusak belirme
            bool calm = COSave.reduceMotion;
            float s0 = calm ? 0.98f : 0.85f;
            card.localScale = Vector3.one * s0;
            yield return COAnim.Run(calm ? 0.22f : 0.3f, t =>
            {
                g.alpha = COAnim.OutCubic(t * 1.6f);
                card.localScale = Vector3.one * Mathf.LerpUnclamped(s0, 1f, calm ? COAnim.OutCubic(t) : COAnim.OutBack(t, 1.8f));
            });
        }

        public static IEnumerator HideModal(RectTransform card, CanvasGroup g, Action done)
        {
            g.interactable = false;
            g.blocksRaycasts = false;
            yield return COAnim.Run(0.18f, t =>
            {
                g.alpha = 1f - t;
                card.localScale = Vector3.one * Mathf.Lerp(1f, 0.92f, t);
            });
            done?.Invoke();
        }
    }

    // Basma animasyonu: bas -> kucul, birak -> esneyerek geri gel
    public class COPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public RectTransform Target;
        float cur = 1f, goal = 1f, vel;

        public void OnPointerDown(PointerEventData e) => goal = 0.92f;
        public void OnPointerUp(PointerEventData e) => goal = 1f;
        public void OnPointerExit(PointerEventData e) => goal = 1f;

        void OnDisable() { cur = goal = 1f; vel = 0; if (Target) Target.localScale = Vector3.one; }

        void Update()
        {
            if (Target == null) return;
            // yay: hizli inis, sekerek donus
            float k = 520f, d = 22f;
            float dt = Mathf.Min(COTime.Dt, 0.033f);
            vel += ((goal - cur) * k - vel * d) * dt;
            cur += vel * dt;
            Target.localScale = new Vector3(cur, cur, 1f);
        }
    }

    // Cihazin guvenli alanina gore icerigi daraltir (centik, ev cubugu)
    public class COSafeArea : MonoBehaviour
    {
        RectTransform rt;
        Rect last;
        Vector2Int lastScreen;

        void Awake() { rt = (RectTransform)transform; Apply(); }
        void Update()
        {
            if (COKenar.Alan != last || lastScreen.x != Screen.width || lastScreen.y != Screen.height) Apply();
        }

        void Apply()
        {
            var sa = COKenar.Alan;
            last = sa;
            lastScreen = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width <= 0 || Screen.height <= 0) return;
            float x0 = COSutun.X0, w = Mathf.Max(1f, COSutun.W);                        // yatayda sutuna gore
            rt.anchorMin = new Vector2(Mathf.Clamp01((sa.xMin - x0) / w), sa.yMin / Screen.height);
            rt.anchorMax = new Vector2(Mathf.Clamp01((sa.xMax - x0) / w), sa.yMax / Screen.height);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }

    // Tahtaya dokunma: tum ekrani kaplayan seffaf alan
    public class COTapArea : Graphic, IPointerDownHandler
    {
        public Action<Vector2> OnTap;
        protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();
        public void OnPointerDown(PointerEventData e) => OnTap?.Invoke(e.position);
    }

    // Kisa bilgi mesaji (ustte belirip kaybolur)
    public class COToast : MonoBehaviour
    {
        static COToast inst;
        RectTransform card;
        Text text;
        CanvasGroup g;
        Coroutine co;

        public static void Create(Transform parent)
        {
            var rt = COUI.Rect(parent, "Bildirim");
            COUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, -262), new Vector2(760, 110), new Vector2(0.5f, 1f));
            inst = rt.gameObject.AddComponent<COToast>();
            inst.card = rt;
            var bg = COUI.Img(rt, "Zemin", COArt.Pill, COColors.A(COColors.Ink, 0.92f));
            COUI.Stretch(bg.rectTransform);
            inst.text = COUI.Txt(rt, "", 38, COColors.Cream, true);
            COUI.Stretch(inst.text.rectTransform, 30, 0, 30, 0);
            inst.g = COUI.Group(rt.gameObject);
            inst.g.alpha = 0;
            inst.g.blocksRaycasts = false;
        }

        public static void Show(string msg, float seconds = 1.8f)
        {
            if (inst == null) return;
            if (inst.co != null) inst.StopCoroutine(inst.co);
            inst.co = inst.StartCoroutine(inst.Run(msg, seconds));
        }

        IEnumerator Run(string msg, float seconds)
        {
            text.text = msg;
            float w = Mathf.Clamp(text.preferredWidth + 110, 360, 980);
            card.sizeDelta = new Vector2(w, 110);
            card.sizeDelta = new Vector2(w, Mathf.Max(110, text.preferredHeight + 44));      // iki satir da kutunun icinde kalsin
            // 3.0: oyunda tezgahin on yuzunde durur; musterileri ve bardaklari ortmez
            float y1 = CODunya.I != null && CODunya.I.Simdi == CODunya.Bakis.Bolum ? -((RectTransform)transform.parent).rect.height * (CODunya.TezF + .004f) : -262 - ((RectTransform)transform.parent).rect.height * COKenar.Ust;
            yield return COAnim.Run(0.25f, t =>
            {
                g.alpha = t;
                card.anchoredPosition = new Vector2(0, Mathf.Lerp(y1 + 50, y1, COAnim.OutBack(t)));
            });
            yield return COTime.Wait(seconds);
            yield return COAnim.Run(0.25f, t => g.alpha = 1f - t);
            co = null;
        }
    }

    // Buyuk yazi secenegi: kucuk yazilar %16 buyur; kutusu yetmezse eski boyuna kadar kuculur (tasma olmaz).
    // Ayar degisince acik ekrandaki yazilar da hemen yenilenir (Yenile).
    public class COBuyuk : MonoBehaviour
    {
        const float Kat = 1.16f;
        static readonly System.Collections.Generic.HashSet<COBuyuk> hepsi = new System.Collections.Generic.HashSet<COBuyuk>();
        public int taban; bool buyudu, sigdirdi; int asil;
        public static void Yenile() { foreach (var b in hepsi) if (b != null) b.enabled = true; }
        void Awake() { hepsi.Add(this); buyudu = COSave.big; }
        void OnDestroy() => hepsi.Remove(this);

        void LateUpdate()
        {
            enabled = false; var t = GetComponent<Text>(); if (t == null) return;
            if (buyudu != COSave.big)
            {
                buyudu = COSave.big; float k = buyudu ? Kat : 1f / Kat;
                if (asil > 0) { t.fontSize = asil; asil = 0; }
                if (sigdirdi) { t.resizeTextForBestFit = false; t.verticalOverflow = VerticalWrapMode.Overflow; sigdirdi = false; }
                if (t.resizeTextForBestFit) t.resizeTextMaxSize = Mathf.RoundToInt(t.resizeTextMaxSize * k); else t.fontSize = Mathf.RoundToInt(t.fontSize * k);
            }
            if (!buyudu || t.resizeTextForBestFit) return;
            var r = t.rectTransform.rect; if (r.width < 24 || r.height < 14) return; if (t.preferredWidth <= r.width && t.preferredHeight <= r.height + 6) return;
            int en = Mathf.Max(12, taban - 6); float satir = t.font == null ? 1.2f : t.font.lineHeight / (float)Mathf.Max(1, t.font.fontSize);
            if (en * satir * t.lineSpacing > r.height)
            {
                // kutu tek satirdan alcak (yazi bilerek dikeyde tasiyor): "sigdir" yazinin tamamini gizlerdi; yalniz enine sigdir
                if (t.preferredWidth > r.width) { asil = t.fontSize; t.fontSize = Mathf.Max(en, Mathf.FloorToInt(t.fontSize * r.width / t.preferredWidth)); }
                return;
            }
            t.resizeTextForBestFit = true; t.resizeTextMaxSize = t.fontSize; t.resizeTextMinSize = en;
            if (t.verticalOverflow == VerticalWrapMode.Overflow) { t.verticalOverflow = VerticalWrapMode.Truncate; sigdirdi = true; }
        }
    }

    // kucuk yazinin arkasindaki koyu zemin (COUI.Zeminle): yazi degisince boyu da degisir
    public class COYaziZemini : MonoBehaviour
    {
        public Text yazi; public float bosluk = 26, boy = 40; string son; float w; RectTransform r; Graphic g;
        void LateUpdate()
        {
            if (yazi == null) { Destroy(gameObject); return; } if (r == null) { r = (RectTransform)transform; g = GetComponent<Graphic>(); } var y = yazi.rectTransform;
            if (son != yazi.text || w != y.rect.width) { son = yazi.text; w = y.rect.width; g.enabled = !string.IsNullOrEmpty(son); float k = yazi.preferredWidth; r.anchorMin = y.anchorMin; r.anchorMax = y.anchorMax; r.pivot = y.pivot; r.sizeDelta = new Vector2(Mathf.Min(k, w) + bosluk, boy); }
            if (r.anchoredPosition != y.anchoredPosition) r.anchoredPosition = y.anchoredPosition; if (r.localScale != y.localScale) r.localScale = y.localScale;
        }
    }

    // Hap bicimli cubuk ve rozet: kose yaricapi her boyda yuksekligin yarisi olur.
    // (Dilimli gorselin kenari 63 px; daha alcak cubuklarda kose yalniz dikeyde ezilip elips gibi gorunuyordu.)
    public class COHap : MonoBehaviour
    {
        void Start() => Ayarla();
        void OnRectTransformDimensionsChange() => Ayarla();
        void Ayarla()
        {
            var i = GetComponent<Image>(); if (i == null || i.sprite == null) return;
            float h = ((RectTransform)transform).rect.height, b = i.sprite.border.y + i.sprite.border.w; if (h < 4f || b <= 0f) return;
            float m = b / (h * Mathf.Max(0.01f, i.pixelsPerUnit)); if (m > 1.001f && Mathf.Abs(m - i.pixelsPerUnitMultiplier) > 0.01f) i.pixelsPerUnitMultiplier = m;
        }
    }
}
