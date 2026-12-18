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

        // yuvarlak cerceve icinde portre (arka plan: koyu yesil daire + altin halka)
        public static RectTransform Portrait(Transform parent, Mood m, float size, bool frame = true)
        {
            var root = COUI.Rect(parent, "CayciUsta");
            root.sizeDelta = new Vector2(size, size);
            if (frame)
            {
                var bg = COUI.Img(root, "Daire", COArt.Circle, COColors.Night);
                COUI.Stretch(bg.rectTransform);
            }
            var img = COUI.Img(root, "Usta", Sprite(m), Color.white);
            img.preserveAspect = true;
            COUI.Stretch(img.rectTransform);
            if (frame)
            {
                var ring = COUI.Img(root, "Halka", COArt.Ring, COColors.Gold);
                COUI.Stretch(ring.rectTransform);
                // portre dairenin icinde kalsin
                var mask = root.gameObject.AddComponent<Image>();
                mask.sprite = COArt.Circle; mask.color = Color.white;
                var mk = root.gameObject.AddComponent<Mask>();
                mk.showMaskGraphic = false;
            }
            return root;
        }

        public static void Set(RectTransform portrait, Mood m)
        {
            var t = portrait != null ? portrait.Find("Usta") : null;
            if (t != null) t.GetComponent<Image>().sprite = Sprite(m);
        }
    }
}
