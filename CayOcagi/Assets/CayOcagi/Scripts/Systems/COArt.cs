using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Resources/Art altindaki PNG'lerden sprite uretir (ice aktarma ayarina bagli kalmadan).
    public static class COArt
    {
        public const float PPU = 100f;
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        static Font uiFont, boldFont;

        // name: "glass", "ui_round" ... border: 9 dilim kenari (piksel)
        public static Sprite Get(string name, float border = 0f, Vector2? pivot = null, float ppu = PPU)
        {
            string key = name + "|" + border + "|" + ppu + "|" + (pivot.HasValue ? pivot.Value.ToString() : "c");
            if (cache.TryGetValue(key, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>("Art/" + name);
            if (tex == null)
            {
                Debug.LogWarning("Cay Ocagi: gorsel bulunamadi: Art/" + name);
                tex = Texture2D.whiteTexture;
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var b = new Vector4(border, border, border, border);
            s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot ?? new Vector2(0.5f, 0.5f), ppu, 0,
                              SpriteMeshType.FullRect, b);
            s.name = name;
            cache[key] = s;
            return s;
        }

        // isiklandirmadan bagimsiz sprite malzemesi (2D isiklar oyunda kullanilmiyor)
        static Material spriteMat;
        public static Material SpriteMat
        {
            get
            {
                if (spriteMat == null)
                {
                    // Resources'taki malzeme (derlemede shader'in dahil olmasini garanti eder)
                    var m = Resources.Load<Material>("CO_SpriteUnlit");
                    if (m != null) spriteMat = m;
                    else
                    {
                        var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                        if (sh == null) sh = Shader.Find("Sprites/Default");
                        spriteMat = new Material(sh) { name = "CO_SpriteUnlit" };
                    }
                }
                return spriteMat;
            }
        }

        // sivi hacim golgesi: kenarlar koyu, sol ortada hafif parlaklik (koddan uretilir)
        static Sprite shade;
        public const int ShadeW = 64;
        // yumusak yuvarlak leke: masaya konan esyanin temas golgesi (basilarak elips yapilir)
        static Sprite leke;
        public static Sprite Leke
        {
            get
            {
                if (leke != null) return leke;
                const int N = 64;
                var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f, r = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                        t.SetPixel(x, y, new Color(1, 1, 1, r * r * (3f - 2f * r)));
                    }
                t.Apply();
                leke = Sprite.Create(t, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N, 0, SpriteMeshType.FullRect);
                return leke;
            }
        }

        public static Sprite LiquidShade
        {
            get
            {
                if (shade != null) return shade;
                var tex = new Texture2D(ShadeW, 1, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                for (int x = 0; x < ShadeW; x++)
                {
                    float u = x / (ShadeW - 1f) * 2f - 1f;
                    float dark = Mathf.Pow(Mathf.Abs(u), 2.2f) * 0.5f;
                    float hl = Mathf.Exp(-Mathf.Pow((u + 0.38f) / 0.16f, 2f)) * 0.26f;
                    // koyu ve parlak katmani tek renkte birlestir (once koyu, ustune beyaz)
                    float a = hl + dark * (1f - hl);
                    float v = a > 0.0001f ? hl / a : 0f;
                    tex.SetPixel(x, 0, new Color(v, v, v, a));
                }
                tex.Apply();
                shade = Sprite.Create(tex, new Rect(0, 0, ShadeW, 1), new Vector2(0.5f, 0f), ShadeW / 2.2f, 0, SpriteMeshType.FullRect);
                shade.name = "liquid_shade_rt";
                return shade;
            }
        }

        // sivi katmani isigi: yatay degrade, nx = -1.5..1.5 (bardak ic yaricapina gore).
        // Silindir govde, kenarlar koyu, sol tarafta parlama, sagda arkadan gelen isik. Opak.
        static Sprite band;
        public const int BandW = 256;
        public const float BandSpan = 3f;                 // nx araligi
        public static Sprite LiquidBand
        {
            get
            {
                if (band != null) return band;
                var tex = new Texture2D(BandW, 1, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                for (int x = 0; x < BandW; x++)
                {
                    float nx = ((x + 0.5f) / BandW - 0.5f) * BandSpan;
                    float a = Mathf.Min(1f, Mathf.Abs(nx));
                    float body = 0.50f + 0.42f * Mathf.Pow(Mathf.Sqrt(Mathf.Max(0f, 1f - a * a)), 0.8f);
                    body *= 1f - 0.50f * Mathf.Pow(Mathf.Clamp01((a - 0.70f) / 0.30f), 1.3f);   // v2.0: kenarlar daha koyu (silindir)
                    body += 0.10f * Mathf.Exp(-Mathf.Pow((nx - 0.55f) / 0.25f, 2f));
                    body += 0.20f * Mathf.Exp(-Mathf.Pow((nx + 0.42f) / 0.08f, 2f));
                    float v = Mathf.Min(1f, body);
                    tex.SetPixel(x, 0, new Color(v, v, v, 1f));
                }
                tex.Apply();
                // genislik 1 birim = 1 yaricap (olcek x = yaricap)
                band = Sprite.Create(tex, new Rect(0, 0, BandW, 1), new Vector2(0.5f, 0.5f), BandW / BandSpan, 0, SpriteMeshType.FullRect);
                band.name = "liquid_band_rt";
                return band;
            }
        }

        public static Sprite Round => Get("ui_round", 48f);
        public static Sprite Btn3D => Get("ui_btn", 60f);
        public static Sprite BtnCircle => Get("ui_btn_circle");
        public static Sprite Ring => Get("ui_ring");
        public static Sprite CardBg => Get("ui_card2", 60f);          // simetrik kart (eskisi ui_card yamuk 9 dilim veriyordu)
        public static Sprite CardBorder => Get("ui_card_border2", 60f);
        // 2.0 arayuz takimi 3 (yapay zeka): ceviz cerceveli parsomen pencere, seritler, harita dugumleri
        public static Sprite Panel => Get("ui_panel", 70f);
        public static Sprite RibbonRed => Get("ui_ribbon_red");
        public static Sprite RibbonGreen => Get("ui_ribbon_green");
        public static Sprite Divider => Get("ui_divider");
        public static Sprite Node(string kind) => Get("node_" + kind);
        public static Sprite PillBorder => Get("ui_pill_border", 60f);
        public static Sprite Pill => Get("ui_pill", 63f);
        public static Sprite Shadow => Get("ui_shadow", 60f);
        public static Sprite Circle => Get("ui_circle");
        public static Sprite Px => Get("px");
        public static Sprite Icon(string n) => Get("ic_" + n);

        // v2.0: yapay zeka ile cizilen renkli ikonlar (tools/art2/yerlestir.py). Bunlar renklendirilmez,
        // istenen rengin yalnizca saydamligi kullanilir. Listede olmayanlar eski beyaz (renklendirilen) simgelerdir.
        static readonly System.Collections.Generic.HashSet<string> colorIcons = new System.Collections.Generic.HashSet<string>
        {
            "undo", "strainer", "addglass", "hint", "settings", "sugar", "star", "lock", "map", "gift", "shop", "video", "music",
            "sound_on", "sound_off", "home", "moves", "close", "check", "restart", "share", "stats", "book", "collection", "daily",
            "globe", "vibrate", "eye", "help", "trophy", "purse", "tea", "leaf", "coin_base", "cloth", "pin", "samovar", "teapot", "emptyglass", "adfilm", "chest", "lantern", "key", "ice", "sparkle2", "sira",
        };
        public static bool IsColorIcon(string n) => colorIcons.Contains(n);

        public static Font UIFont
        {
            get
            {
                if (uiFont == null) uiFont = Resources.Load<Font>("Fonts/Baloo2-SemiBold") ?? Builtin();
                return uiFont;
            }
        }

        public static Font BoldFont
        {
            get
            {
                if (boldFont == null) boldFont = Resources.Load<Font>("Fonts/Baloo2-ExtraBold") ?? Builtin();
                return boldFont;
            }
        }

        static Font Builtin() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    // Renk paleti (arayuz)
    public static class COColors
    {
        public static readonly Color Cream = Hex("F7EEDC");
        public static readonly Color CreamDark = Hex("E8D9BC");
        public static readonly Color Ink = Hex("3B2416");
        public static readonly Color InkSoft = Hex("7A5A43");
        public static readonly Color Tea = Hex("B8341E");
        public static readonly Color TeaDark = Hex("7E1F12");
        public static readonly Color Gold = Hex("E9B44C");
        public static readonly Color GoldDark = Hex("B9822A");
        public static readonly Color Green = Hex("4E8F5A");
        public static readonly Color GreenDark = Hex("356A40");
        public static readonly Color Night = Hex("17302A");
        public static readonly Color NightPanel = Hex("23463D");
        public static readonly Color Wood = Hex("5A341F");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        public static Color A(Color c, float a) { c.a = a; return c; }
    }
}
