using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace CayOcagi
{
    // Hafif dokunsal geri bildirim. iOS: UIImpactFeedbackGenerator (Plugins/iOS/COHaptics.mm).
    // Android: kisa titresim. Editor'de hicbir sey yapmaz.
    public static class COHaptics
    {
        public enum Kind { Light = 0, Medium = 1, Success = 2, Error = 3 }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void co_haptic(int kind);
#endif

        // Android: titresim izni (VIBRATE) manifeste, kodda Handheld.Vibrate referansi varsa eklenir.
        // Hicbir zaman calismaz; yalnizca izni tetikler (gercek titresim asagidaki kisa Vibrator cagrisiyla).
        static bool neverTrue;
#if UNITY_ANDROID || UNITY_IOS
        static void PermissionHint() { if (neverTrue) Handheld.Vibrate(); }
#else
        static void PermissionHint() { }   // WebGL/masaustu: Handheld yok
#endif

        public static void Play(Kind kind)
        {
            if (neverTrue) PermissionHint();
            if (!COSave.haptics) return;
#if UNITY_IOS && !UNITY_EDITOR
            co_haptic((int)kind);
#elif UNITY_ANDROID && !UNITY_EDITOR
            AndroidVibrate(kind == Kind.Light ? 12 : kind == Kind.Medium ? 22 : 35);
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject vibrator;

        static void AndroidVibrate(long ms)
        {
            try
            {
                if (vibrator == null)
                {
                    using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                        vibrator = act.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
                vibrator?.Call("vibrate", ms);
            }
            catch { }
        }
#endif
    }
}
