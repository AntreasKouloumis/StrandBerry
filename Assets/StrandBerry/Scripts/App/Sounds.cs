using System.Collections.Generic;
using UnityEngine;

namespace StrandBerry
{
    /// <summary>Every sound is a few short tones, There are no sound files. Each one is calculated when it is first needed.</summary>
    public sealed class Sounds : MonoBehaviour
    {
        enum Wave { Triangle, Sine, Square, Saw, Noise }

        struct Tone
        {
            public float From, To, At, Length, Loud, Rise; public Wave Wave;
            public Tone(float from, float at, float length, Wave wave = Wave.Triangle, float to = 0, float loud = 1, float rise = 0) { Loud = loud; Rise = rise; From = from; To = to > 0 ? to : from; At = at; Length = length; Wave = wave; }
        }

        const int Rate = 44100;
        AudioSource source, bent;
        readonly Dictionary<string, Tone[]> tones = new Dictionary<string, Tone[]>();
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        public bool On = true;

        void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            bent = gameObject.AddComponent<AudioSource>();
            bent.playOnAwake = false;
            Make("pass", new Tone(420, 0, .08f), new Tone(630, .07f, .12f));
            Make("good", new Tone(520, 0, .09f), new Tone(780, .08f, .16f));
            Make("sly", new Tone(300, 0, .12f, Wave.Sine, 240));
            Make("bad", new Tone(240, 0, .3f, Wave.Saw, 70));
            Make("tick", new Tone(660, 0, .07f, Wave.Square));
            Make("point", new Tone(990, 0, .3f, Wave.Square, 880));
            Make("eat", new Tone(200, 0, .1f, Wave.Square, 120), new Tone(200, .16f, .1f, Wave.Square, 120), new Tone(90, .34f, .3f, Wave.Sine, 60));
            Make("bang", new Tone(170, 0, .4f, Wave.Saw, 30), new Tone(900, 0, .06f, Wave.Square, 100), new Tone(90, .02f, .5f, Wave.Sine, 35));
            Make("clang", new Tone(1250, 0, .5f, Wave.Triangle, 1180), new Tone(1870, 0, .35f, Wave.Sine), new Tone(170, 0, .12f, Wave.Saw, 40));
            Make("crack", new Tone(420, 0, .07f, Wave.Saw, 90), new Tone(150, .02f, .1f, Wave.Square, 60));
            Make("smash", new Tone(500, 0, .12f, Wave.Saw, 60), new Tone(260, .05f, .2f, Wave.Square, 40), new Tone(740, .1f, .1f, Wave.Saw, 120), new Tone(90, 0, .4f, Wave.Sine, 35), new Tone(780, .45f, .2f));
            Make("heart", new Tone(75, 0, .11f, Wave.Sine, 45), new Tone(62, .13f, .13f, Wave.Sine, 38));
            Make("rustle", new Tone(2100, 0, .05f, Wave.Saw, 900), new Tone(1700, .09f, .05f, Wave.Saw, 700), new Tone(2400, .2f, .06f, Wave.Saw, 1000));
            Make("hiss", new Tone(5200, 0, .8f, Wave.Saw, 3100), new Tone(980, 0, .5f, Wave.Saw, 300), new Tone(1240, 0, .45f, Wave.Square, 420), new Tone(150, 0, .6f, Wave.Saw, 40));
            Make("cast", new Tone(1500, 0, .24f, Wave.Sine, 420));
            Make("reel", new Tone(300, 0, .09f, Wave.Sine, 900), new Tone(500, .12f, .05f, Wave.Square), new Tone(590, .22f, .05f, Wave.Square), new Tone(700, .32f, .05f, Wave.Square), new Tone(830, .42f, .05f, Wave.Square), new Tone(990, .52f, .05f, Wave.Square));
            Make("drum1", new Tone(262, 0, .22f), new Tone(110, 0, .16f, Wave.Sine, 60));
            Make("drum2", new Tone(330, 0, .22f), new Tone(110, 0, .16f, Wave.Sine, 60));
            Make("drum3", new Tone(392, 0, .34f), new Tone(110, 0, .2f, Wave.Sine, 60));
            // Pressing and passing
            Make("plop", new Tone(260, 0, .1f, Wave.Sine, 760, 1.6f));
            Make("pick", new Tone(392, 0, .08f), new Tone(587, .06f, .08f), new Tone(784, .12f, .16f));
            Make("start", new Tone(392, 0, .12f), new Tone(523, .11f, .12f), new Tone(659, .22f, .12f), new Tone(784, .33f, .35f), Hush(6000, .33f, .3f, 0, .4f));
            Make("tada", new Tone(523, 0, .1f), new Tone(659, .09f, .45f), new Tone(784, .09f, .45f), new Tone(1046, .09f, .5f), Hush(7000, .09f, .4f, 0, .4f));
            Make("no", new Tone(330, 0, .14f, Wave.Square, 300, .7f), new Tone(247, .16f, .26f, Wave.Square, 220, .7f));
            Make("boxShut", new Tone(170, 0, .1f, Wave.Square, 70), Hush(1800, 0, .08f), new Tone(900, .14f, .05f, Wave.Triangle, 1200, .6f), new Tone(1200, .2f, .08f, Wave.Triangle, 1600, .6f));
            // Water, fishing and the bucket
            Make("splash", Hush(3800, 0, .5f, 600, 1.8f), new Tone(500, 0, .16f, Wave.Sine, 120, 1.2f), new Tone(700, .22f, .07f, Wave.Sine, 1300, .6f), new Tone(900, .32f, .06f, Wave.Sine, 1500, .4f));
            Make("slip", new Tone(900, 0, .22f, Wave.Sine, 260, 1.3f), new Tone(240, .22f, .12f, Wave.Sine, 620, 1.2f), Hush(2600, .22f, .25f, 700));
            Make("pour", Hush(1500, 0, .2f, 900, .5f, .04f), new Tone(420, .02f, .07f, Wave.Sine, 760, .5f));
            Make("paperFall", Hush(900, 0, .9f, 2600, .9f));
            Make("paperLand", new Tone(130, 0, .16f, Wave.Sine, 50, 1.6f), Hush(2600, 0, .14f, 500, 1.8f));
            Make("unfold", Hush(5200, 0, .12f, 1800, 1.3f), Hush(4300, .17f, .16f, 1500, 1.3f), Hush(6000, .38f, .1f, 2600, .9f));
            Make("spill", Hush(4200, 0, .8f, 400, 1.8f), new Tone(600, 0, .4f, Wave.Sine, 140));
            Make("giveWater", new Tone(500, 0, .08f, Wave.Sine, 900, 1.3f), new Tone(620, .1f, .08f, Wave.Sine, 1100, 1.3f), new Tone(760, .2f, .12f, Wave.Sine, 1400, 1.3f));
            Make("giveFood", new Tone(150, 0, .12f, Wave.Sine, 70, 1.8f), Hush(900, 0, .1f, 300), new Tone(180, .13f, .12f, Wave.Sine, 80, 1.3f), new Tone(660, .26f, .16f));
            // Wood and the raft
            Make("chop", Hush(2400, 0, .07f, 500, 1.6f), new Tone(210, 0, .12f, Wave.Triangle, 110, 1.6f), new Tone(523, .16f, .08f), new Tone(659, .23f, .14f));
            Make("giveWood", new Tone(330, 0, .09f, Wave.Triangle, 250, 1.6f), new Tone(262, .11f, .09f, Wave.Triangle, 200, 1.6f), new Tone(392, .24f, .12f, Wave.Triangle, 300, 1.6f), Hush(1800, 0, .06f, 500), Hush(1800, .11f, .06f, 500), Hush(1800, .24f, .06f, 500));
            Make("build", new Tone(700, 0, .07f, Wave.Square, 420), Hush(3000, 0, .05f), new Tone(700, .17f, .07f, Wave.Square, 420), Hush(3000, .17f, .05f), new Tone(760, .34f, .07f, Wave.Square, 460), Hush(3000, .34f, .05f), new Tone(523, .52f, .1f), new Tone(784, .61f, .3f));
            // The evening and the night
            Make("evening", new Tone(784, 0, .16f, Wave.Sine), new Tone(659, .15f, .16f, Wave.Sine), new Tone(523, .3f, .4f, Wave.Sine));
            Make("night", new Tone(4300, 0, .05f, Wave.Sine, 0, .4f), new Tone(4300, .07f, .05f, Wave.Sine, 0, .4f), new Tone(4300, .14f, .05f, Wave.Sine, 0, .4f), new Tone(4300, .5f, .05f, Wave.Sine, 0, .4f), new Tone(4300, .57f, .05f, Wave.Sine, 0, .4f), new Tone(4300, .64f, .05f, Wave.Sine, 0, .4f));
            Make("munch", Hush(2600, 0, .09f, 700, 1.4f), Hush(2300, .17f, .09f, 600, 1.4f), Hush(2600, .34f, .09f, 700, 1.4f), new Tone(120, .55f, .22f, Wave.Sine, 210, 1.4f));
            Make("growl", new Tone(75, 0, .5f, Wave.Saw, 52, 1.3f, .1f), new Tone(98, .28f, .5f, Wave.Saw, 58, 1.1f, .12f));
            Make("alarm", new Tone(880, 0, .13f, Wave.Square, 0, .7f), new Tone(660, .14f, .13f, Wave.Square, 0, .7f), new Tone(880, .28f, .13f, Wave.Square, 0, .7f), new Tone(660, .42f, .2f, Wave.Square, 0, .7f));
            Make("thunder", Hush(1600, 0, .25f, 300, 2.2f), Hush(420, .06f, 1.9f, 60, 2.6f), new Tone(62, .04f, 1.4f, Wave.Sine, 30, 1.6f));
            Make("wind", Hush(320, 0, 1.4f, 900, 1.6f, .5f), Hush(900, .7f, 1.6f, 260, 1.4f, .5f));
            Make("sail", Hush(700, 0, .9f, 1600, 1.1f, .2f), new Tone(392, .1f, .14f), new Tone(523, .24f, .14f), new Tone(659, .38f, .3f));
            // The pact
            Make("share", new Tone(523, .05f, .3f, Wave.Sine), new Tone(659, .05f, .3f, Wave.Sine), new Tone(784, .13f, .35f, Wave.Sine));
            Make("knife", new Tone(2600, 0, .4f, Wave.Triangle, 3300, .7f), Hush(7000, 0, .25f, 9000, .7f, .06f), new Tone(110, .12f, .4f, Wave.Saw, 98));
            Make("punch", new Tone(190, 0, .13f, Wave.Sine, 55, 2.2f), Hush(1500, 0, .07f, 300, 1.4f));
            Make("brawl", new Tone(190, 0, .13f, Wave.Sine, 55, 2.2f), Hush(1500, 0, .07f, 300, 1.4f), new Tone(210, .2f, .13f, Wave.Sine, 55, 2.2f), Hush(1700, .2f, .07f, 300, 1.4f), new Tone(170, .36f, .16f, Wave.Sine, 45, 2.2f), Hush(3600, .5f, .7f, 500, 1.5f));
            // Things
            Make("item_Tin", new Tone(1450, 0, .12f, Wave.Triangle, 1380), new Tone(2230, 0, .08f, Wave.Sine), Hush(5200, .16f, .16f, 2600, .9f), new Tone(520, .34f, .12f, Wave.Sine, 860));
            Make("item_Bottle", new Tone(300, 0, .06f, Wave.Sine, 1100, 1.8f), new Tone(420, .14f, .08f, Wave.Sine, 640), new Tone(470, .25f, .08f, Wave.Sine, 720), new Tone(540, .36f, .1f, Wave.Sine, 840));
            Make("item_Planks", new Tone(300, 0, .1f, Wave.Triangle, 190, 1.8f), Hush(1700, 0, .06f, 500), new Tone(240, .13f, .14f, Wave.Triangle, 150, 1.8f), Hush(1700, .13f, .06f, 500));
            Make("item_Crab", new Tone(1900, 0, .03f, Wave.Square), new Tone(2300, .07f, .03f, Wave.Square), new Tone(1900, .2f, .03f, Wave.Square), new Tone(2300, .27f, .03f, Wave.Square), new Tone(300, .38f, .16f, Wave.Square, 520, .6f));
            Make("item_Spy", new Tone(300, 0, .09f, Wave.Triangle, 420), new Tone(420, .1f, .09f, Wave.Triangle, 580), new Tone(580, .2f, .09f, Wave.Triangle, 800), new Tone(1600, .34f, .3f, Wave.Sine, 0, .7f));
            Make("item_Hook", Hush(1200, 0, .2f, 5200, .9f, .1f), new Tone(1700, .2f, .35f, Wave.Triangle, 1640), new Tone(2560, .2f, .22f, Wave.Sine));
            Make("item_Baro", new Tone(1200, 0, .03f, Wave.Square, 0, .7f), new Tone(900, .14f, .03f, Wave.Square, 0, .7f), new Tone(1200, .28f, .03f, Wave.Square, 0, .7f), new Tone(1760, .42f, .4f, Wave.Sine));
            Make("item_Jacket", Hush(2200, 0, .22f, 3600, .8f, .08f), Hush(2400, .26f, .22f, 4200, .9f, .08f), new Tone(700, .5f, .12f, Wave.Sine, 1100));
            Make("item_Bat", Hush(700, 0, .18f, 3200, 1.2f, .12f), new Tone(620, .19f, .1f, Wave.Triangle, 420, 2), Hush(3200, .19f, .06f, 900, 1.5f));
            Make("item_Gun", new Tone(1300, 0, .04f, Wave.Square, 700), Hush(4200, 0, .04f), new Tone(900, .16f, .06f, Wave.Square, 420), Hush(3600, .16f, .06f), new Tone(130, .3f, .5f, Wave.Saw, 98, .7f));
            Make("item_Bullet", new Tone(3100, 0, .16f, Wave.Sine), new Tone(3300, .15f, .12f, Wave.Sine), new Tone(3500, .26f, .09f, Wave.Sine), new Tone(3700, .34f, .07f, Wave.Sine));
            Make("item_Pan", new Tone(620, 0, .55f, Wave.Triangle, 600, 1.2f), new Tone(1490, 0, .4f, Wave.Sine), new Tone(2380, 0, .25f, Wave.Sine, 0, .6f));
            Make("item_Keys", new Tone(3000, 0, .06f), new Tone(3600, .06f, .06f), new Tone(2700, .13f, .06f), new Tone(3900, .19f, .07f), new Tone(3200, .27f, .1f));
            Make("item_Ticket", new Tone(784, 0, .09f), new Tone(988, .09f, .09f), new Tone(1175, .18f, .14f), new Tone(392, .42f, .35f, Wave.Saw, 180, .7f));
            Make("item_Brush", Hush(3600, 0, .1f, 2200), Hush(4400, .12f, .1f, 2600), Hush(3600, .24f, .1f, 2200), Hush(4400, .36f, .1f, 2600));
            Make("item_Pants", new Tone(210, 0, .3f, Wave.Sine, 520, 1.4f), new Tone(520, .28f, .2f, Wave.Sine, 260, 1.4f));
            Make("win", new Tone(523, 0, .14f), new Tone(659, .13f, .14f), new Tone(784, .26f, .14f), new Tone(1046, .39f, .4f));
        }

        /// <summary>A soft noise, like water or wind. from and to are how bright it is.</summary>
        static Tone Hush(float from, float at, float length, float to = 0, float loud = 1, float rise = .005f) { return new Tone(from, at, length, Wave.Noise, to, loud, rise); }

        void Make(string name, params Tone[] all) { tones[name] = all; }

        AudioClip Clip(string name)
        {
            if (clips.TryGetValue(name, out var ready)) return ready;
            if (!tones.TryGetValue(name, out var tones_)) { Debug.LogError("StrandBerry: sound is missing: " + name); return clips[name] = null; }
            float end = 0;
            foreach (var t in tones_) end = Mathf.Max(end, t.At + t.Length);
            var data = new float[Mathf.CeilToInt(end * Rate) + 200];
            foreach (var t in tones_)
            {
                double phase = 0; float soft = 0, softer = 0; uint seed = 2463534242; int first = (int)(t.At * Rate), n = (int)(t.Length * Rate);
                for (int i = 0; i < n; i++)
                {
                    float k = (float)i / n;
                    float shape = (t.Rise > 0 ? Mathf.Min(1, i / (t.Rise * Rate)) : Mathf.Min(1, i / 60f)) * Mathf.Pow(.006f, k) * .22f * t.Loud;
                    if (t.Wave == Wave.Noise)
                    {
                        seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
                        float open = 1 - Mathf.Exp(-2 * Mathf.PI * t.From * Mathf.Pow(t.To / t.From, k) / Rate);
                        soft += open * (seed / 2147483648f - 1 - soft); softer += open * (soft - softer);
                        data[first + i] += softer * shape * 2.4f / Mathf.Sqrt(open);
                        continue;
                    }
                    phase += t.From * Mathf.Pow(t.To / t.From, k) / Rate;
                    float p = (float)(phase - System.Math.Floor(phase));
                    float v = t.Wave == Wave.Sine ? Mathf.Sin(p * Mathf.PI * 2) : t.Wave == Wave.Square ? (p < .5f ? 1 : -1) : t.Wave == Wave.Saw ? 2 * p - 1 : 4 * Mathf.Abs(p - .5f) - 1;
                    // A short rise and a fall down to nothing, so no tone starts or ends with a click.
                    data[first + i] += v * shape;
                }
            }
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clips[name] = clip;
        }

        public void Play(string name)
        {
            if (!On) return;
            var clip = Clip(name);
            if (clip) source.PlayOneShot(clip);
        }

        /// <summary>The same sound, higher or lower. 1 is as it was made.</summary>
        public void Play(string name, float pitch)
        {
            if (!On) return;
            var clip = Clip(name);
            if (!clip) return;
            bent.pitch = pitch;
            bent.PlayOneShot(clip);
        }
    }
}
