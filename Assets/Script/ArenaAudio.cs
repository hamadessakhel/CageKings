using UnityEngine;

public class ArenaAudio : MonoBehaviour
{
    [Header("Audio Settings")]

    public bool playMusic = true;
    public bool playCrowd = true;

    [Range(0f, 1f)]
    public float musicVolume = 0.20f;

    [Range(0f, 1f)]
    public float crowdVolume = 0.25f;

    private AudioClip musicClip;
    private AudioClip crowdClip;

    private const int sampleRate = 22050;

    void Start()
    {
        if (playMusic)
        {
            musicClip = GenerateMusic();

            CreateAudioSource(
                "ChampionshipMusic",
                musicClip,
                musicVolume
            );
        }

        if (playCrowd)
        {
            crowdClip = GenerateCrowd();

            CreateAudioSource(
                "StadiumCrowd",
                crowdClip,
                crowdVolume
            );
        }
    }

    void CreateAudioSource(
        string objectName,
        AudioClip clip,
        float volume)
    {
        GameObject audioObject =
            new GameObject(objectName);

        audioObject.transform.SetParent(
            transform, false
        );

        AudioSource source =
            audioObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;

        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        source.Play();
    }

    AudioClip GenerateMusic()
    {
        int duration = 16;

        int samples = sampleRate * duration;

        float[] data = new float[samples];

        System.Random random =
            new System.Random(50);

        float[] bassNotes =
        {
            55f, 65.4f, 73.4f, 49f
        };

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;

            float beatTime = t % 0.5f;

            int beat = (int)(t / 0.5f);

            float noise =
                (float)random.NextDouble() * 2f - 1f;

            // Kick drum

            float kickPhase =
                45f * beatTime +
                35f * (1f - Mathf.Exp(
                    -18f * beatTime
                )) / 18f;

            float kick = Mathf.Sin(
                2f * Mathf.PI * kickPhase
            ) * Mathf.Exp(-14f * beatTime);

            // Snare drum

            float snare = 0f;

            if (beat % 2 == 1)
            {
                snare = noise *
                    Mathf.Exp(-24f * beatTime);
            }

            // Hi-hat

            float step = t % 0.25f;

            float hat = noise *
                Mathf.Exp(-65f * step);

            // Bass synthesizer

            int noteIndex =
                ((int)(t / 2f)) % bassNotes.Length;

            float frequency = bassNotes[noteIndex];

            float envelope =
                Mathf.Clamp01(step * 80f) *
                Mathf.Clamp01((0.25f - step) * 30f);

            float bass = Mathf.Sin(
                2f * Mathf.PI * frequency * t
            ) * envelope;

            data[i] = Mathf.Clamp(
                kick * 0.45f +
                snare * 0.20f +
                hat * 0.08f +
                bass * 0.25f,
                -1f,
                1f
            );
        }

        AudioClip clip = AudioClip.Create(
            "CageKingsMusic",
            samples,
            1,
            sampleRate,
            false
        );

        clip.SetData(data, 0);

        return clip;
    }

    AudioClip GenerateCrowd()
    {
        int duration = 12;

        int samples = duration * sampleRate;

        float[] data = new float[samples];

        System.Random random =
            new System.Random(100);

        float slowNoise = 0f;
        float mediumNoise = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;

            float noise =
                (float)random.NextDouble() * 2f - 1f;

            slowNoise =
                slowNoise * 0.985f +
                noise * 0.015f;

            mediumNoise =
                mediumNoise * 0.86f +
                noise * 0.14f;

            float crowdWave =
                0.75f + 0.2f *
                Mathf.Sin(
                    2f * Mathf.PI * t / 3f
                );

            float fade =
                Mathf.Clamp01(t * 15f) *
                Mathf.Clamp01(
                    (duration - t) * 15f
                );

            data[i] = Mathf.Clamp(
                (slowNoise * 1.6f +
                 mediumNoise * 0.55f +
                 noise * 0.12f)
                 * crowdWave * fade,
                -1f,
                1f
            );
        }

        AudioClip clip = AudioClip.Create(
            "StadiumAmbience",
            samples,
            1,
            sampleRate,
            false
        );

        clip.SetData(data, 0);

        return clip;
    }

    void OnDestroy()
    {
        if (musicClip != null)
            Destroy(musicClip);

        if (crowdClip != null)
            Destroy(crowdClip);
    }
}