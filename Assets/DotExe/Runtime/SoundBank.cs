using System;
using System.Collections.Generic;
using UnityEngine;

namespace DotExe
{
    internal sealed class SoundBank : IDisposable
    {
        private readonly Dictionary<Cue, AudioClip> clips = new Dictionary<Cue, AudioClip>();
        private readonly AudioSource source;

        public SoundBank(AudioSource source)
        {
            this.source = source;
            foreach (Cue cue in Enum.GetValues(typeof(Cue)))
            {
                if (cue == Cue.None) continue;
                float[] data = Tones.Make(cue);
                var clip = AudioClip.Create(cue.ToString(), data.Length, 1, Tones.SampleRate, false);
                clip.SetData(data, 0);
                clips.Add(cue, clip);
            }
        }

        public void Play(Cue cues)
        {
            foreach (var pair in clips)
                if ((cues & pair.Key) != 0) source.PlayOneShot(pair.Value);
        }

        public void Dispose()
        {
            foreach (AudioClip clip in clips.Values) UnityEngine.Object.Destroy(clip);
        }
    }
}
