using UnityEngine;

namespace SpacePatrol
{
    public static class SoundMaker
    {
        public const int Rate = 22050;

        static readonly Vector2[] Vowels =
        {
            new Vector2(730, 1090), new Vector2(530, 1840), new Vector2(390, 1990), new Vector2(570, 840), new Vector2(440, 1020), new Vector2(300, 870)
        };

        struct Filter
        {
            float y1, y2;

            public float Step(float x, float frequency, float width)
            {
                float r = Mathf.Exp(-Mathf.PI * width / Rate);
                float y = (1 - r) * x + 2 * r * Mathf.Cos(2 * Mathf.PI * frequency / Rate) * y1 - r * r * y2;
                y2 = y1;
                y1 = y;
                return y;
            }
        }

        public static float[] Voice(float seconds, float pitch, bool alien, int seed)
        {
            var random = new System.Random(seed);
            float Next(float a, float b) => a + (float)random.NextDouble() * (b - a);
            int total = (int)((seconds + (alien ? 0.7f : 0.12f)) * Rate), spoken = (int)(seconds * Rate);
            var samples = new float[total];
            Filter first = default, second = default;
            float phase = 0, phaseLow = 0, soft = 0, tone = 1;
            Vector2 vowel = Vowels[0], from = vowel;
            int start = 0, length = 1, rest = 0;
            for (int i = 0; i < spoken; i++)
            {
                if (i >= start + length + rest)
                {
                    start = i;
                    length = (int)(Next(0.10f, 0.19f) * Rate);
                    rest = (int)((random.NextDouble() < 0.16 ? Next(0.12f, 0.24f) : Next(0.01f, 0.04f)) * Rate);
                    from = vowel;
                    vowel = Vowels[random.Next(Vowels.Length)];
                    tone = Next(0.9f, 1.14f) * (1.06f - 0.14f * i / spoken);
                }
                float t = Mathf.Clamp01((i - start) / (float)length);
                float envelope = i < start + length ? Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.7f)) : 0;
                float f = pitch * tone * (1 + 0.02f * Mathf.Sin(i * 34f / Rate)) * (alien ? 0.52f : 1);
                phase = (phase + f / Rate) % 1;
                phaseLow = (phaseLow + f * 0.707f / Rate) % 1;
                float source = 1 - 2 * phase;
                if (alien) source = 0.6f * source + 0.6f * (1 - 2 * phaseLow) + Next(-0.25f, 0.25f);
                source *= envelope;
                Vector2 shape = Vector2.Lerp(from, vowel, Mathf.Clamp01(t * 3)) * (alien ? 0.82f : 1);
                float sound = 4 * first.Step(source, shape.x, 90) + 2.6f * second.Step(source, shape.y, 130);
                if (alien) sound = (float)System.Math.Tanh(sound * (1 + 0.6f * Mathf.Sin(i * 2 * Mathf.PI * 41 / Rate)) * 2.2f);
                soft += (sound - soft) * (alien ? 0.35f : 0.28f);
                samples[i] = soft;
            }
            if (alien)
            {
                int echo = (int)(0.13f * Rate);
                for (int i = echo; i < total; i++) samples[i] += samples[i - echo] * 0.45f;
            }
            return Level(samples, 0.8f);
        }

        public static float[] Alarm(float seconds)
        {
            var samples = new float[(int)(seconds * Rate)];
            float phase = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)Rate, cycle = t % 0.8f / 0.8f;
                phase += Mathf.Lerp(420, 620, Mathf.Clamp01(cycle * 1.6f)) / Rate;
                float wave = Mathf.Sin(2 * Mathf.PI * phase) + 0.35f * Mathf.Sin(6 * Mathf.PI * phase);
                samples[i] = wave * Mathf.Clamp01(cycle * 20) * Mathf.Clamp01((0.75f - cycle) * 12) * Mathf.Clamp01((seconds - t) * 1.2f);
            }
            return Level(samples, 0.6f);
        }

        public static float[] PowerDown()
        {
            var samples = new float[(int)(1.7f * Rate)];
            float phase = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)samples.Length;
                phase += Mathf.Lerp(160, 28, Mathf.Sqrt(t)) / Rate;
                float wave = Mathf.Sin(2 * Mathf.PI * phase) + 0.5f * Mathf.Sin(4 * Mathf.PI * phase) + 0.25f * Mathf.Sin(10 * Mathf.PI * phase);
                samples[i] = wave * (1 - t) * (1 - t) * Mathf.Clamp01(t * 60);
            }
            return Level(samples, 0.8f);
        }

        public static float[] Click()
        {
            var samples = new float[(int)(0.12f * Rate)];
            var random = new System.Random(7);
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)Rate;
                float snap = ((float)random.NextDouble() * 2 - 1) * Mathf.Exp(-t * 420);
                float thud = Mathf.Sin(2 * Mathf.PI * 130 * t) * Mathf.Exp(-t * 60);
                samples[i] = snap * 0.6f + thud;
            }
            return Level(samples, 0.8f);
        }

        static float[] Level(float[] samples, float peak)
        {
            float max = 0.0001f;
            foreach (float s in samples) max = Mathf.Max(max, Mathf.Abs(s));
            for (int i = 0; i < samples.Length; i++) samples[i] *= peak / max;
            return samples;
        }
    }

    public class SoundBox : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] float voiceVolume = 0.16f;
        [SerializeField, Range(0, 1)] float alienVolume = 0.5f;
        [SerializeField, Range(0, 1)] float effectVolume = 0.3f;

        AudioSource voice, effects, clicks;

        void Awake()
        {
            voice = gameObject.AddComponent<AudioSource>();
            effects = gameObject.AddComponent<AudioSource>();
            clicks = gameObject.AddComponent<AudioSource>();
            foreach (var source in new[] { voice, effects, clicks })
            {
                source.playOnAwake = false;
                source.spatialBlend = 0;
            }
        }

        public void Speak(float seconds, float pitch, bool alien)
        {
            Play(voice, SoundMaker.Voice(Mathf.Clamp(seconds, 0.4f, 8), pitch, alien, Random.Range(0, 100000)), alien ? alienVolume : voiceVolume);
        }

        public void Alarm(float seconds) => Play(effects, SoundMaker.Alarm(seconds), effectVolume);
        public void PowerDown() => Play(effects, SoundMaker.PowerDown(), effectVolume);

        public void Click() => Play(clicks, SoundMaker.Click(), effectVolume);

        public void Silence()
        {
            Drop(voice);
            Drop(effects);
        }

        static void Play(AudioSource source, float[] samples, float volume)
        {
            Drop(source);
            var clip = AudioClip.Create("Ses", samples.Length, 1, SoundMaker.Rate, false);
            clip.SetData(samples, 0);
            source.clip = clip;
            source.volume = volume;
            source.Play();
        }

        static void Drop(AudioSource source)
        {
            source.Stop();
            if (source.clip) Destroy(source.clip);
            source.clip = null;
        }

        void OnDestroy()
        {
            Silence();
            Drop(clicks);
        }
    }
}
