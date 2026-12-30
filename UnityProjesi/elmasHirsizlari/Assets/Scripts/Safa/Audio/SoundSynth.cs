using UnityEngine;

public static class SoundSynth
{
    const int Rate = 22050;

    delegate float Wave(float time);

    public static AudioClip Create(Sound sound)
    {
        switch (sound)
        {
            case Sound.Step: return Make("Adım", 0.09f, t => (Noise() * 0.5f + Sine(90f, t)) * Decay(t, 45f) * 0.5f);
            case Sound.Click: return Make("Tık", 0.06f, t => Triangle(900f, t) * Decay(t, 60f) * 0.4f);
            case Sound.Talk: return Make("Konuşma", 0.22f, t => Triangle(t < 0.08f ? 420f : t < 0.15f ? 520f : 470f, t) * Fade(t, 0.22f) * 0.25f);
            case Sound.Door: return Make("Kapı", 0.6f, t => (Smooth(0.08f) * 1.6f + Sine(55f + 20f * t, t) * 0.5f) * Fade(t, 0.6f) * 0.7f);
            case Sound.Pickup: return Notes("Al", 0.07f, 0.45f, 784f, 988f, 1319f);
            case Sound.Suspicious: return Notes("Şüphe", 0.13f, 0.4f, 330f, 392f);
            case Sound.Alert: return Make("Gördü", 0.45f, t => (Square(620f, t) + Square(780f, t)) * 0.18f * Decay(t, 6f));
            case Sound.Catch: return Notes("Yakalandı", 0.16f, 0.5f, 392f, 311f, 233f);
            case Sound.Glass: return Make("Cam", 0.7f, t => (Noise() * Decay(t, 25f) + (Sine(2900f, t) + Sine(4100f, t) + Sine(3500f, t)) * 0.2f * Decay(t, 7f)) * 0.5f);
            case Sound.Chime: return Make("Çıngırak", 0.7f, t => (Sine(1568f, t) + 0.5f * Sine(3136f, t)) * Decay(t, 7f) * 0.25f);
            case Sound.Siren: return Make("Siren", 2.4f, t => Triangle(Phase(t)) * 0.35f * Fade(t, 2.4f));
            case Sound.QuestDone: return Notes("Bölüm bitti", 0.12f, 0.45f, 523f, 659f, 784f, 1047f);
            case Sound.Win: return Notes("Kazandın", 0.17f, 0.5f, 523f, 659f, 784f, 659f, 784f, 1047f, 1319f);
            default: return Make("Sessiz", 0.05f, t => 0f);
        }
    }

    public static AudioClip CreateMusic()
    {
        const float beat = 0.52f;
        const int beats = 32;
        float[] bass =
        {
            73.4f, 87.3f, 98f, 103.8f, 110f, 103.8f, 98f, 87.3f,
            73.4f, 82.4f, 87.3f, 92.5f, 98f, 110f, 116.5f, 110f,
            98f, 116.5f, 130.8f, 116.5f, 110f, 98f, 87.3f, 82.4f,
            73.4f, 87.3f, 110f, 87.3f, 110f, 103.8f, 98f, 69.3f,
        };
        (float at, float hz)[] vibes =
        {
            (1.5f, 440f), (2f, 523.3f), (6.5f, 415.3f), (10.5f, 440f), (11f, 587.3f), (14.5f, 554.4f),
            (18.5f, 466.2f), (19f, 587.3f), (22.5f, 440f), (26.5f, 523.3f), (27f, 698.5f), (30.5f, 554.4f),
        };

        var samples = new float[(int)(beat * beats * Rate)];
        for (int i = 0; i < beats; i++)
        {
            float hz = bass[i];
            Add(samples, i * beat, 0.5f, t => (Sine(hz, t) + 0.35f * Triangle(hz * 2f, t)) * Decay(t, 5f) * 0.42f);
            if (i % 2 == 1) Add(samples, i * beat, 0.05f, t => Noise() * Decay(t, 90f) * 0.22f);
            Add(samples, (i + 0.66f) * beat, 0.04f, t => Noise() * Decay(t, 140f) * 0.06f);
        }
        foreach (var (at, hz) in vibes)
            Add(samples, at * beat, 1.6f, t => (Sine(hz, t) + 0.3f * Sine(hz * 4f, t)) * Decay(t, 3f) * (1f + 0.25f * Sine(5.5f, t)) * 0.13f);

        return ToClip("Müzik", samples);
    }

    static AudioClip Make(string name, float length, Wave wave)
    {
        var samples = new float[(int)(length * Rate)];
        Add(samples, 0f, length, wave);
        return ToClip(name, samples);
    }

    static AudioClip Notes(string name, float noteLength, float volume, params float[] frequencies)
    {
        var samples = new float[(int)((frequencies.Length * noteLength + 0.35f) * Rate)];
        for (int i = 0; i < frequencies.Length; i++)
        {
            float hz = frequencies[i];
            Add(samples, i * noteLength, 0.4f, t => (Triangle(hz, t) + 0.4f * Sine(hz * 2f, t)) * Decay(t, 9f) * volume * 0.6f);
        }
        return ToClip(name, samples);
    }

    static void Add(float[] samples, float start, float length, Wave wave)
    {
        int first = (int)(start * Rate), count = (int)(length * Rate);
        for (int i = 0; i < count; i++)
        {
            float attack = Mathf.Min(1f, i / 60f);
            samples[(first + i) % samples.Length] += wave(i / (float)Rate) * attack;
        }
    }

    static AudioClip ToClip(string name, float[] samples)
    {
        for (int i = 0; i < samples.Length; i++) samples[i] = Mathf.Clamp(samples[i], -0.95f, 0.95f);
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    static float Sine(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);
    static float Square(float hz, float t) => Sine(hz, t) >= 0f ? 1f : -1f;
    static float Triangle(float hz, float t) => Triangle(hz * t);
    static float Triangle(float cycles) => 4f * Mathf.Abs(Mathf.Repeat(cycles, 1f) - 0.5f) - 1f;
    static float Decay(float t, float speed) => Mathf.Exp(-t * speed);
    static float Fade(float t, float length) => Mathf.Clamp01((length - t) / (length * 0.4f));
    static float Noise() => Random.Range(-1f, 1f);

    static float Phase(float t) => 750f * t - 200f / (2f * Mathf.PI * 0.85f) * Mathf.Cos(2f * Mathf.PI * 0.85f * t);

    static float smooth;
    static float Smooth(float amount)
    {
        smooth += (Noise() - smooth) * amount;
        return smooth;
    }
}
