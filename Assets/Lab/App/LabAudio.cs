using System.Collections.Generic;
using UnityEngine;

namespace Lab.App
{
    public enum Sfx { Click, Back, Select, Scan, Denied, Stomp, Settle, Stranded, Rev, Clash, Boss, Haul }

    /// <summary>
    /// The lab's sound: every effect is synthesised at start-up from oscillators and noise (no samples), played
    /// through a small pool of voices. Also carries the scene's one AudioListener, since the camera is built in code.
    /// </summary>
    public sealed class LabAudio : MonoBehaviour
    {
        private const int Rate = 22050;
        private static LabAudio I;

        private readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();
        private readonly Dictionary<Sfx, float> lastPlayed = new Dictionary<Sfx, float>();
        private AudioSource[] voices;
        private int next;

        public static void Install(GameObject host)
        {
            if (I != null) return;
            I = host.AddComponent<LabAudio>();
            host.AddComponent<AudioListener>();
        }

        public static void Play(Sfx s, float volume = 1f, float pitch = 1f)
        {
            if (I == null || !I.clips.TryGetValue(s, out var c)) return;
            float now = Time.unscaledTime;
            if (I.lastPlayed.TryGetValue(s, out float t) && now - t < 0.04f) return;
            I.lastPlayed[s] = now;
            var v = I.voices[I.next];
            I.next = (I.next + 1) % I.voices.Length;
            v.clip = c;
            v.volume = volume;
            v.pitch = pitch * Random.Range(0.97f, 1.03f);
            v.Play();
        }

        private void Awake()
        {
            voices = new AudioSource[8];
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = gameObject.AddComponent<AudioSource>();
                voices[i].playOnAwake = false;
            }
            Build();
        }

        private static float[] Buffer(float seconds) => new float[Mathf.CeilToInt(seconds * Rate)];

        private static AudioClip Clip(string name, float[] data)
        {
            var c = AudioClip.Create(name, data.Length, 1, Rate, false);
            c.SetData(data, 0);
            return c;
        }

        private static float Square(float phase) => (phase % 1f) < 0.5f ? 1f : -1f;
        private static float Tri(float phase) { float p = phase % 1f; return 4f * Mathf.Abs(p - 0.5f) - 1f; }

        private void Build()
        {
            var rng = new System.Random(11);
            float Noise() => (float)rng.NextDouble() * 2f - 1f;

            // Click: a short soft tick for any button.
            float[] b = Buffer(0.04f); float ph = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                ph += 1800f / Rate;
                b[i] = Tri(ph) * (1f - t) * (1f - t) * 0.25f;
            }
            clips[Sfx.Click] = Clip("click", b);

            clips[Sfx.Back] = Clip("back", Arp(new[] { 7, 0 }, 0.05f, 523.25f, 0.10f));
            clips[Sfx.Select] = Clip("select", Arp(new[] { 0, 7 }, 0.04f, 659.25f, 0.09f));
            clips[Sfx.Denied] = Clip("denied", Arp(new[] { 0, 0 }, 0.09f, 155.56f, 0.12f));
            clips[Sfx.Haul] = Clip("haul", Arp(new[] { 0, 4, 7, 12, 16 }, 0.07f, 523.25f, 0.10f));

            // Scan: a radar ping that rings out and pitches down a touch.
            b = Buffer(0.9f); ph = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                ph += Mathf.Lerp(1400f, 1250f, t) / Rate;
                b[i] = Mathf.Sin(ph * Mathf.PI * 2f) * Mathf.Exp(-t * 5f) * 0.3f;
            }
            clips[Sfx.Scan] = Clip("scan", b);

            // Stomp: a giant leg landing, a low sine thump under a short burst of dull noise.
            b = Buffer(0.45f); ph = 0; float lp = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                ph += Mathf.Lerp(70f, 38f, t) / Rate;
                lp += (Noise() - lp) * 0.08f;
                b[i] = (Mathf.Sin(ph * Mathf.PI * 2f) * 0.8f + lp * 0.9f * Mathf.Exp(-t * 14f)) * Mathf.Exp(-t * 6f) * 0.55f;
            }
            clips[Sfx.Stomp] = Clip("stomp", b);

            // Settle: a long low groan of the town lowering onto its legs.
            b = Buffer(1.0f); ph = 0; lp = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                ph += Mathf.Lerp(90f, 55f, t) / Rate;
                lp += (Noise() - lp) * 0.03f;
                b[i] = (Square(ph) * 0.25f + lp * 1.2f) * Mathf.Sin(t * Mathf.PI) * 0.3f;
            }
            clips[Sfx.Settle] = Clip("settle", b);

            // Stranded: a slow two-tone alarm.
            b = Buffer(1.2f); ph = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                ph += (((int)(t / 0.3f) % 2 == 0) ? 392f : 294f) / Rate;
                b[i] = Square(ph) * 0.09f * Mathf.Min(1f, (1.2f - t) * 4f);
            }
            clips[Sfx.Stranded] = Clip("stranded", b);

            // Rev: the bike's engine winding up and pulling away.
            b = Buffer(0.8f); ph = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                ph += (Mathf.Lerp(60f, 160f, Mathf.Sqrt(t)) + Mathf.Sin(t * 90f) * 6f) / Rate;
                float saw = 2f * (ph % 1f) - 1f;
                b[i] = (saw * 0.6f + Noise() * 0.15f) * Mathf.Min(1f, t * 12f) * (1f - t) * 0.3f;
            }
            clips[Sfx.Rev] = Clip("rev", b);

            clips[Sfx.Clash] = Clip("clash", Hit(0.22f, 2400f, 0.35f, rng));
            clips[Sfx.Boss] = Clip("boss", Hit(0.7f, 600f, 0.5f, rng));
        }

        private static float[] Hit(float seconds, float ring, float vol, System.Random rng)
        {
            float[] b = Buffer(seconds);
            float ph = 0, lp = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                ph += ring / Rate;
                lp += ((float)rng.NextDouble() * 2f - 1f - lp) * Mathf.Lerp(0.7f, 0.1f, t);
                b[i] = (lp * 0.7f + Mathf.Sin(ph * Mathf.PI * 2f) * 0.4f) * Mathf.Exp(-t * 7f) * vol;
            }
            return b;
        }

        private static float[] Arp(int[] semis, float step, float root, float vol)
        {
            float[] b = Buffer(step * semis.Length + 0.08f);
            float ph = 0;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                int n = Mathf.Min(semis.Length - 1, (int)(t / step));
                ph += root * Mathf.Pow(2f, semis[n] / 12f) / Rate;
                float local = Mathf.Clamp01((t - n * step) / step);
                float env = (1f - local * 0.5f) * Mathf.Clamp01((b.Length / (float)Rate - t) * 12f);
                b[i] = Square(ph) * vol * env;
            }
            return b;
        }
    }
}
