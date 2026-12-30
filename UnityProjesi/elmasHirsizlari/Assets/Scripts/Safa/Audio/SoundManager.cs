using System;
using System.Collections.Generic;
using UnityEngine;

public enum Sound { Step, Click, Talk, Door, Pickup, Suspicious, Alert, Catch, Glass, Chime, Siren, QuestDone, Win }

public class SoundManager : MonoBehaviour
{
    [Range(0f, 1f)] public float effectVolume = 0.8f;
    [Range(0f, 1f)] public float musicVolume = 0.35f;
    [Tooltip("Aynı anda çalabilen efekt sayısı")]
    public int voices = 12;
    [Tooltip("Efektin duyulduğu en uzak mesafe (m)")]
    public float hearingRange = 28f;

    static SoundManager instance;

    readonly Dictionary<Sound, AudioClip> clips = new();
    AudioSource[] sources;
    AudioSource music;
    int next;

    void Awake()
    {
        instance = this;
        foreach (Sound sound in Enum.GetValues(typeof(Sound))) clips[sound] = SoundSynth.Create(sound);

        sources = new AudioSource[voices];
        for (int i = 0; i < voices; i++) sources[i] = NewSource("Efekt " + i);

        music = NewSource("Müzik");
        music.clip = SoundSynth.CreateMusic();
        music.loop = true;
        music.Play();
    }

    void Update() => music.volume = musicVolume;

    AudioSource NewSource(string sourceName)
    {
        var child = new GameObject(sourceName);
        child.transform.SetParent(transform, false);
        AudioSource source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }

    public static void Play(Sound sound, Vector3 position, float volume = 1f)
    {
        if (instance == null) return;
        Transform listener = QuestManager.Instance.player.transform;
        Vector3 offset = position - listener.position;
        float nearness = 1f - Mathf.Clamp01(offset.magnitude / instance.hearingRange);
        if (nearness <= 0f) return;

        AudioSource source = instance.sources[instance.next];
        instance.next = (instance.next + 1) % instance.sources.Length;
        source.panStereo = Mathf.Clamp(offset.x / 12f, -0.7f, 0.7f);
        source.pitch = sound == Sound.Step ? UnityEngine.Random.Range(0.85f, 1.15f) : 1f;
        source.PlayOneShot(instance.clips[sound], volume * nearness * instance.effectVolume);
    }

    public static void PlayUI(Sound sound) => Play(sound, QuestManager.Instance.player.transform.position);
}
