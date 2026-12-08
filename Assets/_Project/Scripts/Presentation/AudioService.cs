using System;
using System.Collections.Generic;
using UnityEngine;

namespace FermGame.Presentation
{
    public sealed class AudioService : MonoBehaviour
    {
        private const int SampleRate = 44100;

        public static AudioService Instance { get; private set; }

        private AudioSource _source;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        private void Awake()
        {
            Instance = this;
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            _source.volume = 0.55f;

            _clips["click"] = MakeTone("click", 0.07f, 900f, 0.35f);
            _clips["plant"] = MakeTone("plant", 0.12f, 240f, 0.5f);
            _clips["harvest"] = MakeChime("harvest", 0.20f, 660f, 880f);
            _clips["feed"] = MakeTone("feed", 0.12f, 440f, 0.4f);
            _clips["collect"] = MakeChime("collect", 0.20f, 740f, 980f);
            _clips["craft"] = MakeChime("craft", 0.24f, 520f, 780f);
            _clips["coin"] = MakeChime("coin", 0.22f, 1200f, 1600f);
            _clips["levelup"] = MakeArpeggio("levelup", 0.55f);
            _clips["error"] = MakeTone("error", 0.18f, 150f, 0.45f);
        }

        public static void Play(string id)
        {
            if (Instance != null) Instance.PlayInternal(id);
        }

        public static void Click()
        {
            Play("click");
        }

        private void PlayInternal(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (!_clips.TryGetValue(id, out var clip)) return;
            _source.PlayOneShot(clip);
        }

        private static AudioClip MakeTone(string name, float duration, float frequency, float volume)
        {
            int samples = Mathf.Max(1, (int)(SampleRate * duration));
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float envelope = Mathf.Exp(-t * 12f);
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
            }
            return FromData(name, data);
        }

        private static AudioClip MakeChime(string name, float duration, float first, float second)
        {
            int samples = Mathf.Max(1, (int)(SampleRate * duration));
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float envelope = Mathf.Exp(-t * 9f);
                float a = Mathf.Sin(2f * Mathf.PI * first * t);
                float b = Mathf.Sin(2f * Mathf.PI * second * t) * Mathf.Clamp01(t * 8f);
                data[i] = (a * 0.35f + b * 0.30f) * envelope;
            }
            return FromData(name, data);
        }

        private static AudioClip MakeArpeggio(string name, float duration)
        {
            int samples = Mathf.Max(1, (int)(SampleRate * duration));
            var data = new float[samples];
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                int note = Mathf.Clamp((int)(t / (duration / notes.Length)), 0, notes.Length - 1);
                float local = t - note * (duration / notes.Length);
                float envelope = Mathf.Exp(-local * 8f) * Mathf.Exp(-t * 2f);
                data[i] = Mathf.Sin(2f * Mathf.PI * notes[note] * t) * envelope * 0.4f;
            }
            return FromData(name, data);
        }

        private static AudioClip FromData(string name, float[] data)
        {
            var clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
