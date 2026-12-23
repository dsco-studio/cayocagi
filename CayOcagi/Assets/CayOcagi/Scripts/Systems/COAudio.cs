using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // Ses efektleri (havuzlu) ve bahce ambiyansi.
    public class COAudio : MonoBehaviour
    {
        static COAudio I;
        readonly List<AudioSource> pool = new List<AudioSource>();
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource amb;
        // muzik: parcalar sirayla (her biri Loops kez), aralarinda capraz gecis
        readonly AudioSource[] mus = new AudioSource[2];
        readonly float[] musW = { 1f, 0f };
        static readonly string[] Tracks = { "mus_cayocagi", "mus_rast", "mus_ussak" };   // sirayla calar
        const int Loops = 2;
        const float XFade = 3f;
        int cur;                           // calan kaynak (0-1)
        readonly int[] parca = { 0, 1 };   // kaynaklara yuklu parcalar
        float curTime, musVol;
        bool xfading;
        float duck = 1f;          // kazanma muzigi calarken muzik kisilir
        int next;

        public static void Create(Transform parent)
        {
            var go = new GameObject("Ses");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<COAudio>();
            for (int i = 0; i < 10; i++)
            {
                var s = go.AddComponent<AudioSource>();
                s.playOnAwake = false;
                I.pool.Add(s);
            }
            I.amb = go.AddComponent<AudioSource>();
            I.amb.loop = true;
            I.amb.playOnAwake = false;
            I.amb.volume = 0f;
            // v1.2: bahce ambiyansi kaldirildi (kullanici istegi) -> amb kaynagi bos kalir
            for (int i = 0; i < 2; i++)
            {
                var m = go.AddComponent<AudioSource>();
                m.loop = true;
                m.playOnAwake = false;
                m.volume = 0f;
                m.clip = Resources.Load<AudioClip>("Audio/" + Tracks[i]);
                I.mus[i] = m;
            }
            ApplyAmbience();
        }

        AudioClip Clip(string name)
        {
            if (!clips.TryGetValue(name, out var c))
            {
                c = Resources.Load<AudioClip>("Audio/" + name);
                clips[name] = c;
            }
            return c;
        }

        public static void Play(string name, float volume = 1f, float pitchJitter = 0.04f, float pitch = 1f)
        {
            if (I == null || !COSave.sfx) return;
            var c = I.Clip(name);
            if (c == null) return;
            if (CODebugTour.VideoMode) Debug.Log("VSES|" + name + "|" + volume.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|" + pitch.ToString(System.Globalization.CultureInfo.InvariantCulture));
            var s = I.pool[I.next];
            I.next = (I.next + 1) % I.pool.Count;
            s.pitch = pitch * (1f + Random.Range(-pitchJitter, pitchJitter));
            s.volume = volume;
            s.clip = c;
            s.Play();
        }

        public static void ApplyAmbience()
        {
            if (I == null) return;
            if (I.amb.clip != null && COSave.ambience && !I.amb.isPlaying) I.amb.Play();
            var m = I.mus[I.cur];
            if (m.clip != null && COSave.music && !m.isPlaying) m.Play();
        }

        // gelistirme: siradaki parcaya gecisi hemen baslat
        public static void DebugNextTrack()
        {
            if (I == null || I.mus[I.cur].clip == null) return;
            I.curTime = I.mus[I.cur].clip.length * Tekrar(I.mus[I.cur].clip);
        }

        public static string NowPlaying => I == null ? "" : Tracks[I.parca[I.cur]] + (I.xfading ? " -> " + Tracks[I.parca[1 - I.cur]] : "");

        public static void Duck(float seconds)
        {
            if (I != null) I.duckTimer = seconds;
        }
        float duckTimer;
        // kisa parca daha cok kez doner: her parca en az ~2,5 dakika calar
        static int Tekrar(AudioClip c) => Mathf.Max(Loops, Mathf.RoundToInt(150f / Mathf.Max(1f, c.length)));

        void Update()
        {
            if (amb == null) return;
            // muzik: kazanma sesinde kisa sureligine kisilir
            duckTimer -= COTime.Dt;
            duck = Mathf.MoveTowards(duck, duckTimer > 0 ? 0.25f : 1f, COTime.Dt * 1.5f);
            float dt = COTime.Dt;
            float mt = COSave.music ? 0.30f * duck : 0f;
            musVol = Mathf.MoveTowards(musVol, mt, dt * 0.4f);
            var a = mus[cur];
            int nx = 1 - cur;
            if (COSave.music && a.clip != null)
            {
                if (!a.isPlaying) a.Play();
                if (xfading && !mus[nx].isPlaying) mus[nx].Play();
                curTime += dt;
                // parca Loops kez calinca digerine yumusak gecis
                if (!xfading && mus[nx].clip != null && curTime >= a.clip.length * Tekrar(a.clip) - XFade)
                {
                    xfading = true;
                    mus[nx].time = 0f;
                    mus[nx].Play();
                }
                if (xfading)
                {
                    musW[cur] = Mathf.Max(0f, musW[cur] - dt / XFade);
                    musW[nx] = Mathf.Min(1f, musW[nx] + dt / XFade);
                    if (musW[cur] <= 0f)
                    {
                        a.Stop();
                        cur = nx;
                        curTime = XFade;
                        xfading = false;
                        // bosalan kaynaga siradaki parca yuklenir
                        int sira = (parca[cur] + 1) % Tracks.Length, bos = 1 - cur;
                        var k = Resources.Load<AudioClip>("Audio/" + Tracks[sira]);
                        if (k != null) { parca[bos] = sira; mus[bos].clip = k; }
                    }
                }
            }
            for (int i = 0; i < 2; i++)
            {
                mus[i].volume = musVol * musW[i];
                if (musVol <= 0.001f && !COSave.music && mus[i].isPlaying) mus[i].Pause();
            }
            float target = COSave.ambience ? (COSave.music ? 0.22f : 0.5f) : 0f;
            amb.volume = Mathf.MoveTowards(amb.volume, target, COTime.Dt * 0.5f);
            if (amb.volume <= 0.001f && !COSave.ambience && amb.isPlaying) amb.Pause();
            if (COSave.ambience && !amb.isPlaying && amb.clip != null) amb.Play();
        }

        // kisa yollar
        public static void Tap() => Play("sfx_tap", 0.6f);
        public static void Select() => Play("sfx_select", 0.55f);
        public static void Drop() => Play("sfx_drop", 0.55f);
        public static void Error() => Play("sfx_error", 0.6f, 0f);
        public static void PourSound(int amount) => Play(amount >= 3 ? "sfx_pour" : "sfx_pour_short", 0.8f, 0.06f);
        public static void Complete(int combo) => Play("sfx_complete", 0.85f, 0f, 1f + 0.06f * Mathf.Min(combo, 4));
        public static void Win() { Duck(3.5f); Play("sfx_win", 0.9f, 0f); }
        public static void Mix() => Play("sfx_mix", 0.8f);
        public static void Reveal() => Play("sfx_reveal", 0.7f);
        public static void Coin() => Play("sfx_coin", 0.6f, 0.08f);
    }
}
