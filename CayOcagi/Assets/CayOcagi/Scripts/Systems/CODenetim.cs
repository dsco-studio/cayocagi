using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Yalniz deneme turunda (?tasma=1) calisir. Bir yazinin ustune sonradan cizilen bir sekil biniyor mu, iki yazi
    // birbirine giriyor mu, yazi bir simgenin yarisini kapatiyor mu, yazi ekran kenarindan cikiyor mu?
    //   ORTU|dil|ekran|tur|yazinin yolu|oteki sekil|yuzde|metin
    public static class CODenetim
    {
        class Oge { public Graphic g; public Rect r; public bool yazi, simge; public int sira; public Transform kok; }
        static readonly Vector3[] k4 = new Vector3[4];

        static Rect Ekranda(RectTransform rt, Rect y)
        {
            Vector3 a = rt.TransformPoint(new Vector3(y.xMin, y.yMin)), b = rt.TransformPoint(new Vector3(y.xMax, y.yMax)), c = rt.TransformPoint(new Vector3(y.xMin, y.yMax)), d = rt.TransformPoint(new Vector3(y.xMax, y.yMin));
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x, Mathf.Min(c.x, d.x)), Mathf.Min(a.y, b.y, Mathf.Min(c.y, d.y)), Mathf.Max(a.x, b.x, Mathf.Max(c.x, d.x)), Mathf.Max(a.y, b.y, Mathf.Max(c.y, d.y)));
        }
        static Rect Kes(Rect a, Rect b) { float x0 = Mathf.Max(a.xMin, b.xMin), x1 = Mathf.Min(a.xMax, b.xMax), y0 = Mathf.Max(a.yMin, b.yMin), y1 = Mathf.Min(a.yMax, b.yMax); return x1 <= x0 || y1 <= y0 ? new Rect(0, 0, 0, 0) : Rect.MinMaxRect(x0, y0, x1, y1); }
        static float Alan(Rect r) => r.width * r.height;

        static float Gorunurluk(Graphic g)
        {
            float a = g.color.a * g.canvasRenderer.GetAlpha(); var t = g.transform;
            while (t != null) { var cg = t.GetComponent<CanvasGroup>(); if (cg != null) { a *= cg.alpha; if (cg.ignoreParentGroups) break; } t = t.parent; }
            return a;
        }
        // gorunen harflerin kutusu (yerel birimde)
        static bool Harfler(Text t, out Rect r)
        {
            r = default; var v = t.cachedTextGenerator.verts; float k = 1f / Mathf.Max(.0001f, t.pixelsPerUnit); float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; int n = 0;
            for (int i = 0; i + 3 < v.Count; i += 4) { if (Mathf.Abs(v[i].position.x - v[i + 1].position.x) < .01f) continue; for (int j = 0; j < 4; j++) { var p = v[i + j].position; x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); y0 = Mathf.Min(y0, p.y); y1 = Mathf.Max(y1, p.y); } n++; }
            if (n == 0) return false; r = Rect.MinMaxRect(x0 * k, y0 * k, x1 * k, y1 * k); return true;
        }
        static string Yol(Transform t) { string s = t.name; for (int i = 0; i < 3 && t.parent != null; i++) { t = t.parent; s = t.name + "/" + s; } return s; }

        public static int Bak(string dil, string ekran, Transform pencereler, HashSet<string> gorulen)
        {
            int n = 0; Transform ust = null; for (int i = pencereler.childCount - 1; i >= 0; i--) if (pencereler.GetChild(i).gameObject.activeInHierarchy && pencereler.GetChild(i).GetComponentInChildren<Text>() != null) { ust = pencereler.GetChild(i); break; }
            var L = new List<Oge>(); int sira = 0;
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!c.isRootCanvas) continue; foreach (var g in c.GetComponentsInChildren<Graphic>())
                {
                    sira++; if (!g.isActiveAndEnabled || g.canvasRenderer.cull || (ust != null && !g.transform.IsChildOf(ust))) continue; var m = g.GetComponent<Mask>(); if (m != null && !m.showMaskGraphic) continue; if (Gorunurluk(g) < .35f) continue;
                    var o = new Oge { g = g, sira = sira }; var tx = g as Text; var im = g as Image; string ad = g.name.ToLowerInvariant();
                    if (tx != null) { if (string.IsNullOrWhiteSpace(tx.text) || !Harfler(tx, out var hr)) continue; o.yazi = true; o.r = Ekranda(tx.rectTransform, hr); }
                    else
                    {
                        if (ad.Contains("isik") || ad.Contains("golge") || ad.Contains("glow") || ad.Contains("pari") || ad.Contains("karart") || ad.Contains("perde")) continue; var y = g.rectTransform.rect;
                        if (im != null && im.sprite != null)
                        {
                            string sn = im.sprite.name; if (sn.StartsWith("fx_")) continue; o.simge = im.type == Image.Type.Simple && sn != "px";
                            if (o.simge && im.preserveAspect) { float a = im.sprite.rect.width / Mathf.Max(1, im.sprite.rect.height); if (y.width > y.height * a) { float w = y.height * a; y = new Rect(y.center.x - w / 2, y.yMin, w, y.height); } else { float h = y.width / a; y = new Rect(y.xMin, y.center.y - h / 2, y.width, h); } }
                            if (im.type == Image.Type.Filled && im.fillMethod == Image.FillMethod.Horizontal) y.width *= im.fillAmount;
                        }
                        if (o.simge) { float px = y.width * .10f, py = y.height * .10f; y = new Rect(y.x + px, y.y + py, y.width - 2 * px, y.height - 2 * py); } o.r = Ekranda(g.rectTransform, y);
                    }
                    var mk = g.GetComponentInParent<RectMask2D>(); if (mk != null) o.r = Kes(o.r, Ekranda(mk.rectTransform, mk.rectTransform.rect)); if (o.r.width < 2 || o.r.height < 2) continue;
                    var kk = g.transform; while (kk.parent != null && kk.parent != c.transform && kk.parent != pencereler) kk = kk.parent; o.kok = kk; L.Add(o);
                }
            }
            void Yaz(string tur, Oge a, Oge b, float o)
            {
                string yb = b != null ? Yol(b.g.transform) + (b.g is Text t2 ? "=" + t2.text : b.g is Image i2 && i2.sprite != null ? "(" + i2.sprite.name + ")" : "") : "-", k = dil + "|" + tur + "|" + Yol(a.g.transform) + "|" + yb; if (!gorulen.Add(k)) return; n++;
                Debug.Log("ORTU|" + dil + "|" + ekran + "|" + tur + "|" + Yol(a.g.transform) + "|" + yb.Replace("\n", " ") + "|" + Mathf.RoundToInt(o * 100) + "%|" + ((Text)a.g).text.Replace("\n", " "));
            }
            int yz = 0; foreach (var a in L) if (a.yazi) yz++; Debug.Log("ORTU_SAY|" + dil + "|" + ekran + "|yazi " + yz + "|sekil " + (L.Count - yz) + "|" + (ust != null ? ust.name : "-"));
            float olc = Screen.width / 390f; foreach (var a in L)
            {
                if (!a.yazi) continue; float al = Mathf.Max(1, Alan(a.r)); var ek = new Rect(0, 0, Screen.width, Screen.height); float ic = Alan(Kes(a.r, ek)); if (ic < al * .985f && ic > 0) Yaz("KENAR", a, null, 1 - ic / al);
                foreach (var b in L)
                {
                    if (b == a || b.kok != a.kok) continue; if (b.g.transform.IsChildOf(a.g.transform) || a.g.transform.IsChildOf(b.g.transform)) continue; var k = Kes(a.r, b.r); if (k.width < 2.2f * olc || k.height < 2.2f * olc) continue; float o = Alan(k) / al;
                    if (b.yazi) { if (b.sira > a.sira && o > .04f) Yaz("YAZI", a, b, o); }
                    else if (b.sira > a.sira) { if (o > .06f) Yaz("USTTE", a, b, o); }
                    else if (b.simge && o > .08f && o < .90f && Alan(b.r) < 40 * al && Alan(k) / Mathf.Max(1, Alan(b.r)) > .06f && b.r.width < Screen.width * .5f) Yaz("SIMGE", a, b, o);
                }
            }
            return n;
        }
    }
}
