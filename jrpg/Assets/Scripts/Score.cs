using System;

// Both hosts render the same sample-accurate loops. Pitch is MIDI, time is in eighth notes.
public static class Score
{
    public static float[] Render(string cue, int sampleRate)
    {
        if (sampleRate < 8000 || sampleRate > 192000) throw new ArgumentOutOfRangeException("sampleRate");
        if (cue == "tide") return Tide(sampleRate);
        if (cue == "battle") return BattleTheme(sampleRate);
        throw new ArgumentException("Unknown music cue", "cue");
    }

    // 미렌의 조수표 — a rocking 6/8, with a rising A–D–E call passed from piano to bells.
    static float[] Tide(int rate)
    {
        var song = new Track(rate, 84, 12 * 6);
        int[,] chords = {
            {38,53,57,62,64}, {34,53,58,62,69}, {41,53,57,60,64}, {36,52,55,60,62},
            {38,53,57,62,65}, {34,53,58,62,65}, {31,50,55,58,65}, {33,52,55,61,64},
            {34,53,57,62,65}, {33,52,57,60,67}, {31,50,55,58,65}, {33,52,55,61,64}
        };
        int[,] melody = {
            {69,74,76,77, 0,76}, {74, 0, 0,69, 0,70}, {72, 0,69,65, 0,67}, {64, 0, 0, 0, 0,69},
            {74, 0,76,77, 0,81}, {82, 0,81,77, 0,74}, {72,70,69,67, 0,65}, {64, 0, 0,73, 0,76},
            {77, 0, 0,81, 0,82}, {84, 0,81,79, 0,76}, {77,74,72,70, 0,67}, {69, 0, 0,64, 0,67}
        };
        int[] ripple = {1,2,3,4,3,2};
        for (int bar = 0; bar < 12; bar++)
        {
            int b = bar * 6;
            song.Note(Bass, chords[bar,0], b, 5.4, .40);
            for (int part = 1; part <= 3; part++)
                song.Note(Strings, chords[bar,part], b, 5.7, .105);
            for (int j = 0; j < 6; j++)
            {
                song.Note(Piano, chords[bar,ripple[j]], b+j+.035, 1.9, j%3 == 0 ? .19 : .115);
                int pitch = melody[bar,j];
                if (pitch == 0) continue;
                int len = Length(melody, bar, j);
                double accent = j%3 == 0 ? .49 : .36;
                song.Note(Piano, pitch, b+j, len, accent);
                if (bar >= 4 && bar < 11) song.Note(Strings, pitch, b+j, len-.12, .074);
                if (j == 0 && bar%2 == 0 || bar == 11 && j == 3)
                    song.Note(Bell, pitch + 12, b+j, 4, .085);
            }
            if (bar%4 == 3)
            {
                song.Note(Bell, 81, b+2, 3, .081);
                song.Note(Bell, 76, b+3.5, 2, .064);
            }
        }
        return song.Finish(.112);
    }

    // 초침의 반격 — the same call in brisk 4/4, answered by syncopated brass and low strings.
    static float[] BattleTheme(int rate)
    {
        var song = new Track(rate, 144, 16 * 8);
        int[,] chords = {
            {38,50,53,57}, {34,50,53,58}, {36,48,52,55}, {33,49,52,55},
            {38,50,53,57}, {34,50,53,58}, {31,50,55,58}, {33,49,52,57},
            {41,53,57,60}, {40,52,55,60}, {38,50,53,57}, {34,50,53,58},
            {31,50,55,58}, {38,50,53,57}, {40,52,55,58}, {33,49,52,57}
        };
        int[,] melody = {
            {69,74,76,77, 0,74,69, 0}, {70, 0,74,77, 0, 0,76,74},
            {72, 0, 0,67,72,74,76, 0}, {76, 0,73, 0,69, 0,67,69},
            {74, 0, 0,77,81, 0,79,77}, {82, 0, 0,81,77, 0,74, 0},
            {79, 0,77,74,70, 0,67,70}, {73, 0, 0,76,81, 0, 0, 0},
            {72, 0, 0, 0,69, 0, 0,72}, {76, 0, 0, 0,79, 0,76,72},
            {77, 0, 0,76,74, 0, 0,69}, {70, 0,74, 0,77, 0,81,82},
            {79, 0, 0,77,74, 0,70,72}, {74, 0,77,81, 0, 0,79,77},
            {76, 0,79,82, 0,79,76,74}, {73, 0, 0,76, 0,73,69,67}
        };
        int[] arp = {1,3,2,1,3,2,1,2};
        for (int bar = 0; bar < 16; bar++)
        {
            int b = bar * 8;
            bool bridge = bar >= 8 && bar <= 10;
            if (bar%4 == 0) song.Drum(b, 2, .29);
            for (int j = 0; j < 8; j++)
            {
                int t = b + j;
                int pitch = melody[bar,j];
                if (pitch > 0)
                {
                    int len = Length(melody, bar, j);
                    song.Note(bridge ? Piano : Brass, pitch, t, len-.18, bridge ? .58 : .35);
                    song.Note(Strings, pitch-12, t, len-.1, .21);
                }
                if (!bridge || j%2 == 0)
                {
                    song.Note(Bass, chords[bar,0]+(j==3 || j==7 ? 12 : 0), t, .78, .40);
                    song.Note(Pluck, chords[bar,arp[j]]+12, t, .70, .185);
                    if (j%2 != 0 && !bridge)
                        song.Note(Pluck, chords[bar,arp[7-j]]+12, t+.5, .44, .135);
                }
                if (j == 0 || j == 4 || (j == 3 && !bridge)) song.Drum(t,0,.56);
                if (j%4 == 2) song.Drum(t,1,bridge ? .23 : .36);
                if (bar%4 == 3 && j == 7)
                {
                    song.Drum(t,1,.25);
                    song.Drum(t+.5,1,.35);
                }
                song.Drum(t,3,j%2 == 1 ? .105 : .055);
            }
            for (int p = 1; p <= 3; p++)
                song.Note(Strings,chords[bar,p],b,7.6,bridge ? .15 : .10);
        }
        return song.Finish(.136);
    }

    static int Length(int[,] line, int bar, int pos)
    {
        int end = pos+1;
        while (end < line.GetLength(1) && line[bar,end] == 0) end++;
        return end-pos;
    }

    // Each voice has a sustained spectrum and an independently fading bright attack.
    const int Cycle = 4096;
    static readonly float[] Wave = new float[Cycle];
    sealed class Voice
    {
        public readonly double Attack, Release, Decay, Spread;
        public readonly float[] Harmonics = new float[Cycle];
        public Voice(double attack, double release, double decay, double spread, params double[] overtones)
        {
            Attack = attack; Release = release; Decay = decay; Spread = spread;
            for (int i=0; i<Cycle; ++i)
                for (int n=0; n<overtones.Length; ++n)
                    Harmonics[i] += (float)(overtones[n]*Math.Sin(2*Math.PI*i*(n+2)/Cycle));
        }
    }
    static Score()
    {
        for (int i=0; i<Cycle; ++i) Wave[i] = (float)Math.Sin(2*Math.PI*i/Cycle);
    }
    static readonly Voice Piano = new Voice(.005,.39,2.9,.0013,.57,.28,.14,.05,.12);
    static readonly Voice Bell = new Voice(.003,.65,1.85,.0032,.25,.04,.32,.025);
    static readonly Voice Strings = new Voice(.14,.34,.09,.006,.57,.36,.27,.16,.12,.09,.07);
    static readonly Voice Bass = new Voice(.009,.085,.7,.0003,.4,.17,.105,.03);
    static readonly Voice Brass = new Voice(.024,.093,.65,.003,.71,.45,.35,.19,.16,.1);
    static readonly Voice Pluck = new Voice(.009,.06,3.5,.004,.7,.5,.33,.22,.17);

    sealed class Track
    {
        readonly int rate;
        readonly double step;
        readonly float[] mix;
        uint noise = 731;

        public Track(int sampleRate, int bpm, int steps)
        {
            rate = sampleRate;
            step = rate * 30.0 / bpm;
            mix = new float[(int)Math.Round(steps * step)];
        }

        public void Note(Voice voice, int midi, double start, double length, double gain)
        {
            double hz = 440 * Math.Pow(2, (midi-69)/12.0);
            double delta = hz * Cycle / rate;
            double phase = 0, detune = 0;
            int index = (int)(start*step);
            int hold = (int)(length*step);
            int full = hold + (int)(voice.Release*rate);
            int attack = Math.Max(1, Math.Min(hold/2, (int)(voice.Attack*rate)));
            double attenuation = Math.Exp(-voice.Decay/rate);
            double tone = 1;
            for (int i=0; i<full; ++i)
            {
                double env = i < attack ? (double)i/attack : i > hold ? (double)(full-i)/(full-hold) : 1;
                int p = (int)phase & (Cycle-1), q = (int)detune & (Cycle-1);
                float steady = .66f*Wave[p] + .34f*Wave[q];
                double shimmer = (.72*voice.Harmonics[p]+.28*voice.Harmonics[q])*tone;
                if (index==mix.Length) index=0;
                mix[index++] += (float)((steady+shimmer)*gain*env*tone);
                phase += delta; detune += delta*(1+voice.Spread);
                tone *= attenuation;
            }
        }

        // Kick, snare, cymbal and closed hat. The seeded noise keeps repeated renders identical.
        public void Drum(double start, int instrument, double gain)
        {
            double duration = instrument == 2 ? .88 : instrument == 3 ? .075 : .245;
            int index = (int)(start*step), count=(int)(duration*rate);
            double fall = Math.Exp(-6.0/count), sweepFall = Math.Exp(-55.0/rate);
            double phase=0, sweep=1, previous=0;
            for (int i=0; i<count; i++)
            {
                noise = unchecked(1664525u*noise+1013904223u);
                double n = (noise>>8)/8388608.0-1;
                double s = Wave[(int)phase & (Cycle-1)];
                double sample = instrument==0 ? s :
                    instrument==1 ? .87*n + s*sweep : (n-previous)*.62;
                if (index==mix.Length) index=0;
                mix[index++] += (float)(sample*gain);
                previous=n;
                phase += (instrument==0 ? 51 + 149*sweep : 178 + 96*sweep)*Cycle/rate;
                gain *= fall;
                sweep *= sweepFall;
            }
        }

        public float[] Finish(double rms)
        {
            // Wrap note releases and early reflections across the loop boundary.
            double energy=0;
            float[] dry=(float[])mix.Clone();
            int a=(int)(rate*.079), b=(int)(rate*.137), c=(int)(step*1.5);
            for (int i=0; i<mix.Length; i++)
            {
                mix[i] += .105f*dry[i<a ? i-a+mix.Length : i-a]
                        + .073f*dry[i<b ? i-b+mix.Length : i-b]
                        + .092f*dry[i<c ? i-c+mix.Length : i-c];
                energy+=mix[i]*mix[i];
            }
            double gain=rms/Math.Sqrt(energy/mix.Length);
            for (int i=0; i<mix.Length; i++) mix[i]=(float)Math.Tanh(gain*mix[i]);
            return mix;
        }
    }
}
