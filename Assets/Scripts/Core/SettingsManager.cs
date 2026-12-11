using System;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    // Live events for gameplay
    public static event Action<float> OnSensitivityChanged;
    public static event Action<float> OnFovChanged;

    // PlayerPrefs Keys
    private const string KeyMasterVol = "Settings_MasterVol";
    private const string KeyMusicVol  = "Settings_MusicVol";
    private const string KeySfxVol    = "Settings_SfxVol";
    private const string KeyUiVol     = "Settings_UiVol";
    private const string KeyMouseSens = "Settings_MouseSens";
    private const string KeyFov       = "Settings_FOV";

    // Defaults
    public const float DefaultMaster = 0.8f;
    public const float DefaultMusic  = 0.7f;
    public const float DefaultSfx    = 0.8f;
    public const float DefaultUi     = 0.8f;
    public const float DefaultSens   = 0.1f;
    public const float DefaultFov    = 80f;

    // Current Values
    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }
    public float UiVolume { get; private set; }
    public float Sensitivity { get; private set; }
    public float FOV { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        LoadSettings();
    }

    private void Start()
    {
        ApplyAllSettings();
    }

    public void LoadSettings()
    {
        MasterVolume = PlayerPrefs.GetFloat(KeyMasterVol, DefaultMaster);
        MusicVolume  = PlayerPrefs.GetFloat(KeyMusicVol, DefaultMusic);
        SfxVolume    = PlayerPrefs.GetFloat(KeySfxVol, DefaultSfx);
        UiVolume     = PlayerPrefs.GetFloat(KeyUiVol, DefaultUi);
        Sensitivity  = PlayerPrefs.GetFloat(KeyMouseSens, DefaultSens);
        FOV          = PlayerPrefs.GetFloat(KeyFov, DefaultFov);
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat(KeyMasterVol, MasterVolume);
        PlayerPrefs.SetFloat(KeyMusicVol, MusicVolume);
        PlayerPrefs.SetFloat(KeySfxVol, SfxVolume);
        PlayerPrefs.SetFloat(KeyUiVol, UiVolume);
        PlayerPrefs.SetFloat(KeyMouseSens, Sensitivity);
        PlayerPrefs.SetFloat(KeyFov, FOV);
        PlayerPrefs.Save();
    }

    public void ApplyAllSettings()
    {
        SetMasterVolume(MasterVolume);
        SetMusicVolume(MusicVolume);
        SetSfxVolume(SfxVolume);
        SetUIVolume(UiVolume);
        SetSensitivity(Sensitivity);
        SetFOV(FOV);
    }

    public void SetMasterVolume(float val)
    {
        MasterVolume = val;
        AudioManager.Instance?.SetMixerVolume("MasterVolume", MasterVolume);
    }

    public void SetMusicVolume(float val)
    {
        MusicVolume = val;
        AudioManager.Instance?.SetMixerVolume("MusicVolume", MusicVolume);
    }

    public void SetSfxVolume(float val)
    {
        SfxVolume = val;
        AudioManager.Instance?.SetMixerVolume("SFXVolume", SfxVolume);
    }

    public void SetUIVolume(float val)
    {
        UiVolume = val;
        AudioManager.Instance?.SetMixerVolume("UIVolume", UiVolume);
    }

    public void SetSensitivity(float val)
    {
        Sensitivity = val;
        OnSensitivityChanged?.Invoke(Sensitivity);
    }

    public void SetFOV(float val)
    {
        FOV = val;
        OnFovChanged?.Invoke(FOV);
    }

    public void ResetToDefaults()
    {
        SetMasterVolume(DefaultMaster);
        SetMusicVolume(DefaultMusic);
        SetSfxVolume(DefaultSfx);
        SetUIVolume(DefaultUi);
        SetSensitivity(DefaultSens);
        SetFOV(DefaultFov);
        SaveSettings();
    }
}