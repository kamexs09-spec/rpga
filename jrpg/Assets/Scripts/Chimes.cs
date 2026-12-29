using System;

// Mono, signed PCM. Each render owns its phases and noise seed.
public static class Chimes
{
    public static float[] Render(string cue, int sampleRate)
    {
        if (sampleRate < 8000 || sampleRate > 192000)
            throw new ArgumentOutOfRangeException("sampleRate");

        Synth s;
        switch (cue)
        {
            case "select":
                s = new Synth(sampleRate, .12);
                s.Bell(0, .08, 81, .55);
                s.Bell(.028, .092, 86, .48);
                return s.Finish(.145);
            case "travel":
                s = new Synth(sampleRate, 1.24);
                s.Wind(0, 1.19, .65, .6);
                s.Sweep(0, .85, 73, 587, .35, .62, .5);
                int[] gate = { 50, 57, 62, 64, 65, 69, 74, 76, 77, 81, 86 };
                // The clock accelerates, then locks back onto the tonic.
                for (int i = 0; i < gate.Length; i++)
                    s.Bell(.116 * i - .004 * i * i, .39, gate[i], .22 + i * .026);
                s.Sweep(.81, .43, 294, 73, .7);
                s.Bell(.82, .42, 74, .52);
                break;
            case "slash":
                s = new Synth(sampleRate, .34);
                s.Cut(0, 1);
                break;
            case "magic":
                s = new Synth(sampleRate, .72);
                s.Sweep(0, .38, 147, 1175, .48, .27, .8);
                for (int i = 0; i < 5; i++)
                    s.Bell(.057 * i, .26, 65 + 3 * i, .36);
                s.Wind(.16, .47, .74, .12);
                s.Sweep(.29, .39, 587, 73, .85);
                s.Bell(.31, .41, 86, .43);
                break;
            case "heal":
                s = new Synth(sampleRate, .82);
                int[] spring = { 62, 69, 74, 76, 81, 86 };
                for (int i = 0; i < spring.Length; i++)
                    s.Bell(.079 * i, .42, spring[i], .5);
                s.Sweep(.02, .8, 293, 294, .26, .19, 1.6);
                s.Sweep(.06, .76, 440, 441, .19, .19, 1.6);
                break;
            case "guard":
                s = new Synth(sampleRate, .40);
                s.Wind(0, .11, .6, .006);
                s.Sweep(.01, .18, 160, 72, .82);
                s.Sweep(.01, .38, 588, 587, .51);
                s.Sweep(.01, .31, 925, 918, .32);
                s.Sweep(.01, .25, 1480, 1476, .32);
                break;
            case "combo":
                s = new Synth(sampleRate, 1.08);
                for (int i = 0; i < 3; i++)
                {
                    s.Cut(.154 * i, .61 + .1 * i);
                    s.Bell(.154 * i + .04, .35, 62 + 7 * i, .46);
                }
                s.Sweep(.06, .49, 73, 880, .32, .42, .4);
                s.Wind(.44, .54, 1, .085);
                s.Sweep(.53, .55, 181, 48, 1.05);
                s.Bell(.53, .54, 74, .54);
                s.Bell(.56, .50, 81, .40);
                return s.Finish(.215);
            case "victory":
                s = new Synth(sampleRate, 1.48);
                int[] fanfare = { 69, 74, 77, 81, 79, 81, 86 };
                for (int i = 0; i < fanfare.Length; i++)
                    s.Bell(i * .11, i == 6 ? .80 : .29, fanfare[i], .68);
                s.Bell(0, .59, 50, .68);
                s.Bell(.33, .41, 57, .56);
                foreach (int note in new[] { 50, 57, 62, 66, 69 })
                    s.Bell(.66, .82, note, .34);
                break;
            case "defeat":
                s = new Synth(sampleRate, 1.52);
                s.Bell(0, .69, 65, .66);
                s.Bell(.33, .69, 64, .65);
                s.Bell(.68, .84, 62, .63);
                s.Sweep(0, 1.52, 147, 145, .32, .09, 1.8);
                s.Sweep(.68, .84, 110, 109, .41, .04, 2.7);
                s.Sweep(.68, .84, 175, 173, .32, .04, 2.7);
                break;
            default:
                throw new ArgumentException("Unknown sound cue: " + cue, "cue");
        }
        return s.Finish(.19);
    }

    sealed class Synth
    {
        readonly float[] mix;
        readonly int rate;
        uint seed = 2026;

        public Synth(int rate, double duration)
        {
            this.rate = rate;
            mix = new float[(int)Math.Round(rate * duration)];
        }

        public void Bell(double at, double duration, int midi, double gain)
        {
            double hz = 440 * Math.Pow(2, (midi - 69) / 12.0);
            Sweep(at, duration, hz, hz, gain, .006, 3.6);
            Sweep(at, duration * .72, hz * 2.005, hz * 2, gain * .28);
            Sweep(at, duration * .42, hz * 3.04, hz * 3.02, gain * .13);
        }

        public void Sweep(double at, double duration, double start, double end,
                          double gain, double attack = .003, double decay = 4)
        {
            if (Math.Max(start, end) >= rate * .48) return;
            int offset = (int)(at * rate);
            int count = Math.Min(mix.Length - offset, (int)(duration * rate));
            double phase = 0, step = 2 * Math.PI * start / rate;
            double slide = Math.Pow(end / start, 1.0 / count);
            double fade = Math.Exp(-decay / count);
            for (int i = 0; i < count; i++)
            {
                double env = Math.Min(1, i / (rate * attack));
                env *= Math.Min(1, (count - 1 - i) / (.028 * rate));
                mix[offset + i] += (float)(gain * env * Math.Sin(phase));
                phase += step;
                step *= slide;
                gain *= fade;
            }
        }

        public void Wind(double at, double duration, double gain, double attack)
        {
            int offset = (int)(at * rate);
            int count = Math.Min(mix.Length - offset, (int)(duration * rate));
            double low = 0, high = 0;
            for (int i = 0; i < count; i++)
            {
                seed = unchecked(seed * 1664525u + 1013904223u);
                double hiss = (seed >> 8) / 8388608.0 - 1;
                double t = i / (double)rate;
                double env = t < attack ? t / attack : (duration - t) / (duration - attack);
                low += Math.Min(.9, (4500 + 14000 * env) / rate) * (hiss - low);
                high += 1800.0 / rate * (low - high);
                mix[offset + i] += (float)((low - high) * gain * env * env);
            }
        }

        public void Cut(double at, double gain)
        {
            Wind(at, .23, gain * .87, .095);
            Sweep(at, .16, 840, 110, gain * .22, .074, .9);
            Sweep(at + .095, .21, 221, 54, gain * .72);
            Sweep(at + .096, .24, 1338, 1220, gain * .31);
        }

        public float[] Finish(double target)
        {
            double energy = 0;
            int echo = (int)(rate * .043);
            for (int i = 0; i < mix.Length; i++)
            {
                if (i >= echo) mix[i] += mix[i - echo] * .13f;
                mix[i] *= Math.Min(1f, (mix.Length - 1 - i) / (.015f * rate));
                energy += mix[i] * mix[i];
            }
            double gain = target / Math.Sqrt(energy / mix.Length);
            for (int i = 0; i < mix.Length; i++)
            {
                double v = mix[i] * gain;
                mix[i] = (float)(v / Math.Sqrt(1 + v * v));
            }
            return mix;
        }
    }
}
