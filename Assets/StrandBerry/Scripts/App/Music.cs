using UnityEngine;

namespace StrandBerry
{
    /// <summary>Background music. Every part of the game has its own loop, made by ArtSource/music.py. A new loop fades in while the old one fades out.</summary>
    public sealed class Music : MonoBehaviour
    {
        const float Loud = .5f, Fade = .7f;
        readonly AudioSource[] decks = new AudioSource[2];
        int now;
        public bool On = true;
        public string Track { get; private set; }

        void Awake()
        {
            for (int k = 0; k < 2; k++)
            {
                decks[k] = gameObject.AddComponent<AudioSource>();
                decks[k].playOnAwake = false; decks[k].loop = true; decks[k].volume = 0; decks[k].priority = 0;
            }
        }

        public void Play(string track) { Track = track; }

        void Update()
        {
            string wanted = On ? Track : null;
            var deck = decks[now];
            string has = deck.clip && deck.isPlaying ? deck.clip.name : null;
            if (wanted != null && has != wanted)
            {
                // The other deck may still hold the wanted loop when a page changes quickly there and back.
                now = 1 - now; deck = decks[now];
                if (!deck.clip || deck.clip.name != wanted || !deck.isPlaying)
                {
                    deck.clip = Resources.Load<AudioClip>("StrandBerry/Music/" + wanted);
                    if (!deck.clip) { Debug.LogError("StrandBerry: music is missing: " + wanted); Track = null; return; }
                    deck.volume = 0; deck.Play();
                }
            }
            for (int k = 0; k < 2; k++)
            {
                float goal = k == now && wanted != null ? Loud : 0;
                decks[k].volume = Mathf.MoveTowards(decks[k].volume, goal, Time.unscaledDeltaTime * Loud / Fade);
                if (goal == 0 && decks[k].volume <= 0 && decks[k].isPlaying) decks[k].Stop();
            }
        }
    }
}
