using System.Collections.Generic;
using UnityEngine;

namespace StrandBerry
{
    /// <summary>Every sound is a few short tones, calculated at the start. There are no sound files.</summary>
    public sealed class Sounds : MonoBehaviour
    {
        enum Wave { Triangle, Sine, Square, Saw }

        struct Tone
        {
            public float From, To, At, Length; public Wave Wave;
            public Tone(float from, float at, float length, Wave wave = Wave.Triangle, float to = 0) { From = from; To = to > 0 ? to : from; At = at; Length = length; Wave = wave; }
        }

        const int Rate = 44100;
        AudioSource source;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        public bool On = true;

        void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Make("pass", new Tone(420, 0, .08f), new Tone(630, .07f, .12f));
            Make("good", new Tone(520, 0, .09f), new Tone(780, .08f, .16f));
            Make("sly", new Tone(300, 0, .12f, Wave.Sine, 240));
            Make("bad", new Tone(240, 0, .3f, Wave.Saw, 70));
            Make("tick", new Tone(660, 0, .07f, Wave.Square));
            Make("point", new Tone(990, 0, .3f, Wave.Square, 880));
            Make("eat", new Tone(200, 0, .1f, Wave.Square, 120), new Tone(200, .16f, .1f, Wave.Square, 120), new Tone(90, .34f, .3f, Wave.Sine, 60));
            Make("bang", new Tone(170, 0, .4f, Wave.Saw, 30), new Tone(900, 0, .06f, Wave.Square, 100), new Tone(90, .02f, .5f, Wave.Sine, 35));
            Make("clang", new Tone(1250, 0, .5f, Wave.Triangle, 1180), new Tone(1870, 0, .35f, Wave.Sine), new Tone(170, 0, .12f, Wave.Saw, 40));
            Make("win", new Tone(523, 0, .14f), new Tone(659, .13f, .14f), new Tone(784, .26f, .14f), new Tone(1046, .39f, .4f));
        }

        void Make(string name, params Tone[] tones)
        {
            float end = 0;
            foreach (var t in tones) end = Mathf.Max(end, t.At + t.Length);
            var data = new float[Mathf.CeilToInt(end * Rate) + 200];
            foreach (var t in tones)
            {
                double phase = 0; int first = (int)(t.At * Rate), n = (int)(t.Length * Rate);
                for (int i = 0; i < n; i++)
                {
                    float k = (float)i / n;
                    phase += t.From * Mathf.Pow(t.To / t.From, k) / Rate;
                    float p = (float)(phase - System.Math.Floor(phase));
                    float v = t.Wave == Wave.Sine ? Mathf.Sin(p * Mathf.PI * 2) : t.Wave == Wave.Square ? (p < .5f ? 1 : -1) : t.Wave == Wave.Saw ? 2 * p - 1 : 4 * Mathf.Abs(p - .5f) - 1;
                    // A short rise and a fall down to nothing, so no tone starts or ends with a click.
                    data[first + i] += v * .22f * Mathf.Min(1, i / 60f) * Mathf.Pow(.006f, k);
                }
            }
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            clips[name] = clip;
        }

        public void Play(string name) { if (On) source.PlayOneShot(clips[name]); }
    }
}
