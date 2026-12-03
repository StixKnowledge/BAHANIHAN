using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 0.75f;
        [Range(0.1f, 3f)] public float pitch = 1f;
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private float lastDialogueTime;

    [Header("Sound Library")]
    public List<Sound> sounds = new List<Sound>();

    private Dictionary<string, Sound> soundDictionary;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Force both sources to 2D (Equal volume regardless of position)
        musicSource.spatialBlend = 0f;
        sfxSource.spatialBlend = 0f;

        soundDictionary = new Dictionary<string, Sound>();
        foreach (Sound s in sounds)
        {
            if (!soundDictionary.ContainsKey(s.name))
            {
                soundDictionary.Add(s.name, s);
            }
        }
    }

    /// <summary>
    /// Plays a sound effect at a fixed volume everywhere in the scene.
    /// </summary>
    public void PlaySFX(string soundName)
    {
        if (soundDictionary.TryGetValue(soundName, out Sound s))
        {
            sfxSource.pitch = s.pitch;
            sfxSource.PlayOneShot(s.clip, s.volume);
        }
        else
        {
            Debug.LogWarning($"AudioManager: Sound '{soundName}' not found!");
        }
    }

    /// <summary>
    /// Plays background music at a fixed volume everywhere in the scene.
    /// </summary>
    public void PlayMusic(string soundName, bool loop = true)
    {
        if (soundDictionary.TryGetValue(soundName, out Sound s))
        {
            musicSource.resource = null; // Clears dynamic audio generators
            musicSource.clip = s.clip;
            musicSource.volume = s.volume;
            musicSource.pitch = s.pitch;
            musicSource.loop = loop;
            musicSource.Play();
        }
        else
        {
            Debug.LogWarning($"AudioManager: Track '{soundName}' not found!");
        }
    }

    /// <summary>
    /// Plays dialogue blips without overlapping. Cuts off any currently playing blip immediately.
    /// </summary>
    public void PlayDialogueBlip(string soundName, float minPitch = 0.85f, float maxPitch = 1.15f)
    {
        if (soundDictionary.TryGetValue(soundName, out Sound s))
        {
            sfxSource.Stop(); // Cut off current blip immediately
            sfxSource.clip = s.clip;
            sfxSource.volume = s.volume;
            sfxSource.pitch = Random.Range(minPitch, maxPitch);
            sfxSource.Play(); // Play cleanly without stacking
        }
    }

    /// <summary>
    /// Stops all currently playing sound effects immediately.
    /// </summary>
    public void StopSFX()
    {
        if (sfxSource != null)
        {
            sfxSource.Stop();
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = Mathf.Clamp01(volume);
        }
    }

    /// <summary>
    /// Adjusts the SFX volume directly (accepts values from 0.0 to 1.0).
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = Mathf.Clamp01(volume);
        }
    }
}