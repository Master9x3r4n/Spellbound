using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public struct SoundEntry
{
    public SoundID id;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume;
    [Range(0f, 0.5f)] public float pitchVariation;
    public bool is3D;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Mixer & Groups")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup masterGroup;
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField] private AudioMixerGroup uiGroup;

    [Header("Sound Registry")]
    [SerializeField] private List<SoundEntry> soundList = new List<SoundEntry>();

    [Header("Pool Settings")]
    [SerializeField] private int sfxPoolSize = 16;

    private readonly Dictionary<SoundID, SoundEntry> _soundDictionary = new Dictionary<SoundID, SoundEntry>();
    private readonly List<AudioSource> _sfxPool = new List<AudioSource>();
    private AudioSource _musicSource;
    private AudioSource _uiSource;
    private Coroutine _musicCrossfadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        BuildSoundDictionary();
        InitializeAudioSources();
    }

    private void BuildSoundDictionary()
    {
        _soundDictionary.Clear();
        foreach (SoundEntry entry in soundList)
        {
            if (entry.id != SoundID.None && entry.clip != null)
            {
                _soundDictionary[entry.id] = entry;
            }
        }
    }

    private void InitializeAudioSources()
    {
        // 1. Music AudioSource
        GameObject musicObj = new GameObject("Music_Source");
        musicObj.transform.SetParent(transform);
        _musicSource = musicObj.AddComponent<AudioSource>();
        _musicSource.outputAudioMixerGroup = musicGroup;
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;

        // 2. Dedicated UI AudioSource (2D)
        GameObject uiObj = new GameObject("UI_Source");
        uiObj.transform.SetParent(transform);
        _uiSource = uiObj.AddComponent<AudioSource>();
        _uiSource.outputAudioMixerGroup = uiGroup;
        _uiSource.spatialBlend = 0f;
        _uiSource.playOnAwake = false;

        // 3. SFX AudioSource Pool (Supports 2D and 3D)
        for (int i = 0; i < sfxPoolSize; i++)
        {
            GameObject sfxObj = new GameObject($"SFX_Source_{i}");
            sfxObj.transform.SetParent(transform);
            AudioSource src = sfxObj.AddComponent<AudioSource>();
            src.outputAudioMixerGroup = sfxGroup;
            src.playOnAwake = false;
            _sfxPool.Add(src);
        }
    }

    private AudioSource GetAvailableSfxSource()
    {
        foreach (AudioSource source in _sfxPool)
        {
            if (!source.isPlaying)
                return source;
        }

        // Steal the oldest active source if all are busy
        return _sfxPool[0];
    }
    
    
    public void PlaySFX(SoundID id)
    {
        if (!_soundDictionary.TryGetValue(id, out SoundEntry entry)) return;
        PlaySFXInternal(entry.clip, entry.volume, entry.pitchVariation, Vector3.zero, false);
    }
    
    public void PlaySFX(SoundID id, Vector3 worldPosition)
    {
        if (!_soundDictionary.TryGetValue(id, out SoundEntry entry)) return;
        PlaySFXInternal(entry.clip, entry.volume, entry.pitchVariation, worldPosition, true);
    }
    
    public void PlaySFX(AudioClip clip, float volume = 1f, float pitchVariation = 0.05f)
    {
        if (clip == null) return;
        PlaySFXInternal(clip, volume, pitchVariation, Vector3.zero, false);
    }
    
    public void PlaySFX(AudioClip clip, Vector3 worldPosition, float volume = 1f, float pitchVariation = 0.05f)
    {
        if (clip == null) return;
        PlaySFXInternal(clip, volume, pitchVariation, worldPosition, true);
    }

    private void PlaySFXInternal(AudioClip clip, float volume, float pitchVariation, Vector3 position, bool is3D)
    {
        AudioSource src = GetAvailableSfxSource();
        src.clip = clip;
        src.volume = volume;
        src.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

        if (is3D)
        {
            src.spatialBlend = 1f; // 3D spatial
            src.transform.position = position;
            src.minDistance = 2f;
            src.maxDistance = 30f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
        }
        else
        {
            src.spatialBlend = 0f; // 2D (in-ear)
        }

        src.Play();
    }

    public void PlayUI(SoundID id)
    {
        if (_soundDictionary.TryGetValue(id, out SoundEntry entry))
        {
            _uiSource.PlayOneShot(entry.clip, entry.volume);
        }
    }

    public void PlayUI(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            _uiSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayMusic(AudioClip newMusic, float fadeDuration = 1.5f)
    {
        if (newMusic == null || _musicSource.clip == newMusic) return;

        if (_musicCrossfadeCoroutine != null)
            StopCoroutine(_musicCrossfadeCoroutine);

        _musicCrossfadeCoroutine = StartCoroutine(CrossfadeMusicRoutine(newMusic, fadeDuration));
    }

    private IEnumerator CrossfadeMusicRoutine(AudioClip newMusic, float fadeDuration)
    {
        float startVol = _musicSource.volume;

        // Fade out
        float elapsed = 0f;
        while (elapsed < fadeDuration * 0.5f)
        {
            elapsed += Time.unscaledDeltaTime;
            _musicSource.volume = Mathf.Lerp(startVol, 0f, elapsed / (fadeDuration * 0.5f));
            yield return null;
        }

        _musicSource.clip = newMusic;
        _musicSource.Play();

        // Fade in
        elapsed = 0f;
        while (elapsed < fadeDuration * 0.5f)
        {
            elapsed += Time.unscaledDeltaTime;
            _musicSource.volume = Mathf.Lerp(0f, 1f, elapsed / (fadeDuration * 0.5f));
            yield return null;
        }

        _musicSource.volume = 1f;
        _musicCrossfadeCoroutine = null;
    }
    
    public void SetMixerVolume(string exposedParamName, float linearVolume)
    {
        if (audioMixer == null) return;

        // Convert linear 0.0001..1 to decibels (-80dB .. 0dB)
        float clamped = Mathf.Clamp(linearVolume, 0.0001f, 1f);
        float dB = Mathf.Log10(clamped) * 20f;
        audioMixer.SetFloat(exposedParamName, dB);
    }
}