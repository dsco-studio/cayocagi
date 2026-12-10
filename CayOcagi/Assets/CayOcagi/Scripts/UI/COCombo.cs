using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Art arda bardak tamamlama geri bildirimi: "Guzel!" / "Harika!" / "Ustalik!"
    // Yazi tamamlanan bardagin ustunde buyuyerek belirir, yukari suzulup soner.
    public class COCombo : MonoBehaviour
    {
        static RectTransform root;
        static COCombo current;

        public static void Init(RectTransform canvasRoot)
        {
            root = COUI.Rect(canvasRoot, "Kombo");
            COUI.Stretch(root);
        }

        // combo: 1 = ikinci ardisik bardak
        public static void Show(int combo, Vector3 world, Camera cam)
        {
            if (root == null || combo < 1) return;
            if (current != null) Destroy(current.gameObject);
            int lvl = Mathf.Min(combo, 3);
            string key = lvl == 1 ? "combo.1" : lvl == 2 ? "combo.2" : "combo.3";

            var rt = COUI.Rect(root, "KomboYazi");
            var canvasRt = (RectTransform)root;
            Vector2 sp = cam.WorldToScreenPoint(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRt, sp, null, out var local);
            float half = canvasRt.rect.width * 0.5f - 260f;
            local.x = Mathf.Clamp(local.x, -half, half);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = local + new Vector2(0, 150);
            rt.sizeDelta = new Vector2(700, 200);

            var glow = COUI.Img(rt, "Isik", COArt.Get("fx_glow"), new Color(1f, 0.78f, 0.35f, 0f));
            COUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620, 300));

            int size = lvl == 1 ? 96 : lvl == 2 ? 112 : 128;
            var t = COUI.Txt(rt, COLoc.T(key), size, lvl == 3 ? new Color(1f, 0.86f, 0.42f) : COColors.Cream, true);
            COUI.Stretch(t.rectTransform);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = lvl == 3 ? COColors.TeaDark : new Color(0.24f, 0.12f, 0.05f, 0.95f);
            o.effectDistance = new Vector2(4, -4);
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.45f);
            sh.effectDistance = new Vector2(0, -10);

            current = rt.gameObject.AddComponent<COCombo>();
            current.StartCoroutine(current.Run(rt, glow, lvl));
        }

        IEnumerator Run(RectTransform rt, Image glow, int lvl)
        {
            var g = COUI.Group(rt.gameObject);
            Vector2 p0 = rt.anchoredPosition;
            rt.localRotation = Quaternion.Euler(0, 0, lvl == 3 ? -4f : -2f);
            // buyuyerek gel
            yield return COAnim.Run(0.32f, t =>
            {
                float s = Mathf.LerpUnclamped(0.3f, 1f, COAnim.OutBack(t, 2.6f));
                rt.localScale = Vector3.one * s;
                g.alpha = Mathf.Clamp01(t * 3f);
                glow.color = new Color(1f, 0.78f, 0.35f, 0.55f * t);
            });
            yield return new WaitForSecondsRealtime(lvl == 3 ? 0.55f : 0.35f);
            // yukari suzul ve son
            yield return COAnim.Run(0.45f, t =>
            {
                float e = COAnim.OutCubic(t);
                rt.anchoredPosition = p0 + new Vector2(0, 90f * e);
                rt.localScale = Vector3.one * (1f + 0.12f * e);
                g.alpha = 1f - COAnim.InCubic(t);
                glow.color = new Color(1f, 0.78f, 0.35f, 0.55f * (1f - t));
            });
            Destroy(gameObject);
            if (current == this) current = null;
        }
    }
}
