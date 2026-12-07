using UnityEngine;

public class PauseScreenManager : BaseSceneManager
{
    [SerializeField] private UISceneManager uiSceneManager;

    public void OnReturnToMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneController.Instance.LoadMainMenu();
    }

    public void OnExitMenu()
    {
        if (uiSceneManager != null)
            uiSceneManager.ClosePauseMenu();
        else
            panels[0].SetActive(false);
    }
}