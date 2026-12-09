using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UISceneManager : BaseSceneManager
{
    public static event Action<bool> OnMenuStateChanged; // true = UI has control, false = gameplay has control

    [Header("Panel IDs")]
    [SerializeField] private int playerMenuId;
    [SerializeField] private int pauseMenuId;
    [SerializeField] private int playerHUDId;

    [Header("Debug")]
    [SerializeField] private bool displayPlayerMenu = false;

    private bool _playerMenuOn = false;
    private bool _pauseMenuOn = false;

    public bool IsAnyMenuOpen => _playerMenuOn || _pauseMenuOn;

    private void Start()
    {
        ResetPanels();
        UpdateControlState();
        
        if (displayPlayerMenu && SceneManager.sceneCount <= 2) 
            TogglePlayerMenu();
    }

    private void ResetPanels()
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null)
                panel.SetActive(false);
        }

        _playerMenuOn = false;
        _pauseMenuOn = false;
    }

    private void OnEnable()
    {
        PlayerInputHandler.OnTogglePlayerMenu += TogglePlayerMenu;
        PlayerInputHandler.OnTogglePauseMenu += TogglePauseMenu;
    }

    private void OnDisable()
    {
        PlayerInputHandler.OnTogglePlayerMenu -= TogglePlayerMenu;
        PlayerInputHandler.OnTogglePauseMenu -= TogglePauseMenu;
        
        Time.timeScale = 1f;
        OnMenuStateChanged?.Invoke(false);
    }

    private void TogglePlayerMenu()
    {
        if (_pauseMenuOn) return;

        _playerMenuOn = !_playerMenuOn;
        if (playerMenuId >= 0 && playerMenuId < panels.Length && panels[playerMenuId] != null)
        {
            panels[playerMenuId].SetActive(_playerMenuOn);
        }

        UpdateControlState();
    }

    private void TogglePauseMenu()
    {
        if (_playerMenuOn)
        {
            _playerMenuOn = false;
            if (playerMenuId >= 0 && playerMenuId < panels.Length && panels[playerMenuId] != null)
            {
                panels[playerMenuId].SetActive(false);
            }

            UpdateControlState();
            return;
        }

        _pauseMenuOn = !_pauseMenuOn;
        if (pauseMenuId >= 0 && pauseMenuId < panels.Length && panels[pauseMenuId] != null)
        {
            panels[pauseMenuId].SetActive(_pauseMenuOn);
        }

        UpdateControlState();
    }

    public void ClosePauseMenu()
    {
        if (!_pauseMenuOn) return;

        _pauseMenuOn = false;
        if (pauseMenuId >= 0 && pauseMenuId < panels.Length && panels[pauseMenuId] != null)
        {
            panels[pauseMenuId].SetActive(false);
        }

        UpdateControlState();
    }

    private void UpdateControlState()
    {
        // Pause game time on pause menu
        Time.timeScale = _pauseMenuOn ? 0f : 1f; 
        
        if (panels[playerHUDId] != null)
        {
            panels[playerHUDId].SetActive(!IsAnyMenuOpen);
        }

        OnMenuStateChanged?.Invoke(IsAnyMenuOpen);
    }
}