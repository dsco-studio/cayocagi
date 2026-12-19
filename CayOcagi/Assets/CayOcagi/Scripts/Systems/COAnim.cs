using System;
using System.Collections;
using UnityEngine;

namespace CayOcagi
{
    // Yumusatma egrileri ve kisa animasyon yardimcilari.
    public static class COAnim
    {
        public static float OutCubic(float t) { t = Mathf.Clamp01(t); return 1f - Mathf.Pow(1f - t, 3f); }
        public static float InCubic(float t) { t = Mathf.Clamp01(t); return t * t * t; }
        public static float InOutCubic(float t)
        {
            t = Mathf.Clamp01(t);
            return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
        }
        public static float OutBack(float t, float s = 1.70158f)
        {
            t = Mathf.Clamp01(t) - 1f;
            return t * t * ((s + 1f) * t + s) + 1f;
        }
        public static float OutElastic(float t)
        {
            t = Mathf.Clamp01(t);
            if (t == 0f || t == 1f) return t;
            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * (2f * Mathf.PI / 3f)) + 1f;
        }

        // 0..1 arasi ilerleme ile her karede cagrilir
        public static IEnumerator Run(float duration, Action<float> step, bool unscaled = true)
        {
            if (duration <= 0f) { step(1f); yield break; }
            float e = 0f;
            while (e < duration)
            {
                step(e / duration);
                yield return null;
                e += unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
            }
            step(1f);
        }

        public static IEnumerator Fade(CanvasGroup g, float to, float duration)
        {
            float from = g.alpha;
            yield return Run(duration, t => g.alpha = Mathf.Lerp(from, to, OutCubic(t)));
        }

        public static IEnumerator Pop(Transform tr, float duration = 0.35f, float from = 0.6f)
        {
            yield return Run(duration, t => tr.localScale = Vector3.one * Mathf.LerpUnclamped(from, 1f, OutBack(t)));
        }

        // ayni nesneye ust uste vurgu gelirse olcek birikmesin: dinlenme olcegi ilk vurguda saklanir
        static readonly System.Collections.Generic.Dictionary<Transform, Vector3> restScale = new System.Collections.Generic.Dictionary<Transform, Vector3>();
        static readonly System.Collections.Generic.Dictionary<Transform, int> punchCount = new System.Collections.Generic.Dictionary<Transform, int>();

        public static IEnumerator Punch(Transform tr, float amount = 0.12f, float duration = 0.3f)
        {
            if (tr == null) yield break;
            if (!restScale.TryGetValue(tr, out var b)) { b = tr.localScale; restScale[tr] = b; }
            punchCount.TryGetValue(tr, out int c); punchCount[tr] = c + 1;
            yield return Run(duration, t => { if (tr != null) tr.localScale = b * (1f + amount * Mathf.Sin(t * Mathf.PI) * (1f - t)); });
            if (tr != null) tr.localScale = b;
            punchCount[tr] = punchCount[tr] - 1;
            if (punchCount[tr] <= 0) { punchCount.Remove(tr); restScale.Remove(tr); }
        }

        public static IEnumerator Delay(float seconds, Action a)
        {
            yield return new WaitForSecondsRealtime(seconds);
            a?.Invoke();
        }
    }

    // yavas donus (kutlama isinlari)
    public class COSpin : MonoBehaviour
    {
        public float Speed = 12f;
        void Update() { transform.Rotate(0, 0, -Speed * Time.unscaledDeltaTime); }
    }
}
