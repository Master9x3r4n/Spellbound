using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class UISceneManager : BaseSceneManager
{
    [SerializeField] private int playerMenuID = 0;
    private bool _playerMenuOn = false;

    public void Start()
    {
        ResetPanels();
    }

    private void ResetPanels()
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        PlayerInputHandler.OnTogglePlayerMenu += TogglePlayerMenu;
    }

    private void OnDisable()
    {
        PlayerInputHandler.OnTogglePlayerMenu -= TogglePlayerMenu;
    }
    
    // input callback
    private void TogglePlayerMenu()
    {
        _playerMenuOn = !_playerMenuOn;
        panels[playerMenuID].SetActive(_playerMenuOn);
    }
}
