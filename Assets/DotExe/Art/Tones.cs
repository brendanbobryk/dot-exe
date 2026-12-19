using System;

namespace DotExe
{
    // Short synthesized cues keep the app offline and the mix consistent.
    public static class Tones
    {
        public const int SampleRate = 44100;

        public static float[] Make(Cue cue)
        {
            float length = cue == Cue.Finish ? .68f : cue == Cue.Crash ? .38f : .16f;
            var samples = new float[(int)(SampleRate * length)];
            var random = new Random(42);
            double phase = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                double p = (double)i / samples.Length;
                double noise = random.NextDouble() * 2 - 1;
                double envelope = Math.Min(1, p * 65) * Math.Pow(1 - p, 2);
                double frequency, hiss = 0;
                switch (cue)
                {
                    case Cue.Jump: frequency = 360 + 650 * p; break;
                    case Cue.Strike: frequency = 950 - 820 * p; hiss = .65; break;
                    case Cue.Hit: frequency = 200 - 110 * p; hiss = .77; break;
                    case Cue.Damage: frequency = 170 - 80 * p; hiss = .20; break;
                    case Cue.Crash: frequency = 215 - 184 * p; hiss = .12; break;
                    case Cue.Finish:
                        frequency = p < .15 ? 523.25 : p < .30 ? 659.25 : p < .45 ? 784 : 1046.5;
                        envelope = Math.Min(1, p * 65) * Math.Min(1, (1 - p) * 2);
                        break;
                    default: throw new ArgumentException("Expected a single sound cue.");
                }
                phase += Math.PI * 2 * frequency / SampleRate;
                double tone = Math.Sin(phase) + .22 * Math.Sin(phase * 3);
                samples[i] = (float)((tone * (1 - hiss) + hiss * noise) * envelope * .19);
            }
            return samples;
        }
    }
}
