using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUIManager : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private TMP_Text masterText;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private TMP_Text musicText;

    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text sfxText;

    [SerializeField] private Slider uiSlider;
    [SerializeField] private TMP_Text uiText;

    [Header("Gameplay Sliders")]
    [SerializeField] private Slider sensSlider;
    [SerializeField] private TMP_Text sensText;

    [SerializeField] private Slider fovSlider;
    [SerializeField] private TMP_Text fovText;

    [Header("Buttons")]
    [SerializeField] private Button resetButton;

    private bool _isUpdatingUI;

    private void OnEnable()
    {
        ConfigureSliders();
        RefreshUIValues();
        BindEvents();
    }

    private void OnDisable()
    {
        UnbindEvents();
        SettingsManager.Instance?.SaveSettings();
    }

    private void ConfigureSliders()
    {
        // Volumes: 0.0001 to 1.0
        SetupSlider(masterSlider, 0.0001f, 1f, false);
        SetupSlider(musicSlider, 0.0001f, 1f, false);
        SetupSlider(sfxSlider, 0.0001f, 1f, false);
        SetupSlider(uiSlider, 0.0001f, 1f, false);

        // Sensitivity: 0.01 to 1.0
        SetupSlider(sensSlider, 0.01f, 1f, false);

        // FOV: 60 to 110 (whole numbers)
        SetupSlider(fovSlider, 60f, 110f, true);
    }

    private static void SetupSlider(Slider slider, float min, float max, bool wholeNumbers)
    {
        if (slider == null) return;
        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = wholeNumbers;
    }

    private void BindEvents()
    {
        if (masterSlider != null) masterSlider.onValueChanged.AddListener(OnMasterChanged);
        if (musicSlider != null)  musicSlider.onValueChanged.AddListener(OnMusicChanged);
        if (sfxSlider != null)    sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        if (uiSlider != null)     uiSlider.onValueChanged.AddListener(OnUiChanged);
        if (sensSlider != null)   sensSlider.onValueChanged.AddListener(OnSensChanged);
        if (fovSlider != null)    fovSlider.onValueChanged.AddListener(OnFovChanged);

        if (resetButton != null)  resetButton.onClick.AddListener(OnResetClicked);
    }

    private void UnbindEvents()
    {
        if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
        if (musicSlider != null)  musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
        if (sfxSlider != null)    sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
        if (uiSlider != null)     uiSlider.onValueChanged.RemoveListener(OnUiChanged);
        if (sensSlider != null)   sensSlider.onValueChanged.RemoveListener(OnSensChanged);
        if (fovSlider != null)    fovSlider.onValueChanged.RemoveListener(OnFovChanged);

        if (resetButton != null)  resetButton.onClick.RemoveListener(OnResetClicked);
    }

    public void RefreshUIValues()
    {
        if (SettingsManager.Instance == null) return;

        _isUpdatingUI = true;

        SettingsManager s = SettingsManager.Instance;

        SetSliderAndText(masterSlider, masterText, s.MasterVolume, $"{Mathf.RoundToInt(s.MasterVolume * 100)}%");
        SetSliderAndText(musicSlider, musicText, s.MusicVolume, $"{Mathf.RoundToInt(s.MusicVolume * 100)}%");
        SetSliderAndText(sfxSlider, sfxText, s.SfxVolume, $"{Mathf.RoundToInt(s.SfxVolume * 100)}%");
        SetSliderAndText(uiSlider, uiText, s.UiVolume, $"{Mathf.RoundToInt(s.UiVolume * 100)}%");
        SetSliderAndText(sensSlider, sensText, s.Sensitivity, $"{s.Sensitivity:F2}");
        SetSliderAndText(fovSlider, fovText, s.FOV, $"{Mathf.RoundToInt(s.FOV)}");

        _isUpdatingUI = false;
    }

    private void SetSliderAndText(Slider slider, TMP_Text label, float val, string formattedStr)
    {
        if (slider != null) slider.value = val;
        if (label != null) label.text = formattedStr;
    }

    private void OnMasterChanged(float v)
    {
        if (_isUpdatingUI) return;
        SettingsManager.Instance?.SetMasterVolume(v);
        if (masterText != null) masterText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void OnMusicChanged(float v)
    {
        if (_isUpdatingUI) return;
        SettingsManager.Instance?.SetMusicVolume(v);
        if (musicText != null) musicText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void OnSfxChanged(float v)
    {
        if (_isUpdatingUI) return;
        SettingsManager.Instance?.SetSfxVolume(v);
        if (sfxText != null) sfxText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void OnUiChanged(float v)
    {
        if (_isUpdatingUI) return;
        SettingsManager.Instance?.SetUIVolume(v);
        if (uiText != null) uiText.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void OnSensChanged(float v)
    {
        if (_isUpdatingUI) return;
        SettingsManager.Instance?.SetSensitivity(v);
        if (sensText != null) sensText.text = $"{v:F2}";
    }

    private void OnFovChanged(float v)
    {
        if (_isUpdatingUI) return;
        SettingsManager.Instance?.SetFOV(v);
        if (fovText != null) fovText.text = $"{Mathf.RoundToInt(v)}";
    }

    private void OnResetClicked()
    {
        SettingsManager.Instance?.ResetToDefaults();
        RefreshUIValues();
    }
}