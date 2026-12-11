using UnityEngine;

public class GameEndScreenManager : BaseSceneManager
{
    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnReturnToMainMenu()
    {
        SceneController.Instance?.LoadMainMenu();
    }

    public void OnPlayAgain()
    {
        SceneController.Instance?.StartGame();
    }

    public void OnQuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}