using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // v1.2: Caycı Usta. Oyunun ozgun maskotu: biyikli, yelekli, elinde cay tepsisi olan guler yuzlu cayci.
    // Gorseller tools/art/usta.py ile koddan uretilir (Resources/Art/usta_<ruh hali>.png).
    public static class COUsta
    {
        public enum Mood { Smile, Talk, Wink, Proud, Think, Cheer }

        static string Key(Mood m)
        {
            switch (m)
            {
                case Mood.Talk: return "usta_talk";
                case Mood.Wink: return "usta_wink";
                case Mood.Proud: return "usta_proud";
                case Mood.Think: return "usta_think";
                case Mood.Cheer: return "usta_cheer";
                default: return "usta_smile";
            }
        }

        public static Sprite Sprite(Mood m) => COArt.Get(Key(m)) ?? COArt.Get("usta_smile");

        // yuvarlak cerceve icinde portre: koyu yesil zemin (daire maske) + yapay zeka altin halka.
        // Ustanin basi halkanin icinde kalsin diye gorsel ust/yan paylariyla yerlesir, govde alttan kesilir.
        public static RectTransform Portrait(Transform parent, Mood m, float size, bool frame = true)
        {
            var root = COUI.Rect(parent, "CayciUsta");
            root.sizeDelta = new Vector2(size, size);
            if (!frame)
            {
                var plain = COUI.Img(root, "Usta", Sprite(m), Color.white);
                plain.preserveAspect = true;
                COUI.Stretch(plain.rectTransform);
                return root;
            }
            // golge
            var sh = COUI.Img(root, "Golge", COArt.Circle, new Color(0.08f, 0.03f, 0.01f, 0.35f));
            COUI.Place(sh.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -size * 0.05f), new Vector2(size * 1.02f, size * 1.02f));
            // ic daire (maske)
            float d = size * 0.80f;
            var inner = COUI.Img(root, "Ic", COArt.Circle, COColors.Night);
            COUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(d, d));
            inner.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            // hafif ic isik: zemini duzluktan kurtarir
            var glow = COUI.Img(inner.transform, "Isik", COArt.Circle, new Color(0.30f, 0.55f, 0.40f, 0.45f));
            COUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, d * 0.12f), new Vector2(d * 0.85f, d * 0.85f));
            var img = COUI.Img(inner.transform, "Usta", Sprite(m), Color.white);
            img.preserveAspect = true;
            // gorsel: genislik ~ic dairenin %96'si, alt kenara oturur, bas ustte payli
            var irt = img.rectTransform;
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0f);
            irt.pivot = new Vector2(0.5f, 0f);
            irt.sizeDelta = new Vector2(d * 0.9f, d * 0.9f);
            irt.anchoredPosition = new Vector2(0, -d * 0.02f);
            var ring = COUI.Img(root, "Halka", COArt.Get("portrait_ring"), Color.white);
            ring.preserveAspect = true;
            COUI.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * 1.05f, size * 1.05f));
            return root;
        }

        public static void Set(RectTransform portrait, Mood m)
        {
            if (portrait == null) return;
            var t = portrait.Find("Ic/Usta") ?? portrait.Find("Usta");
            if (t != null) t.GetComponent<Image>().sprite = Sprite(m);
        }
    }
}
