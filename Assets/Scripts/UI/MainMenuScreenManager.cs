using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScreenManager : BaseSceneManager
{
    public void OnPlayGame()
    {
        SceneController.Instance.StartGame();
    }

    public void OnReturnToMenu()
    {
        SceneController.Instance.LoadMainMenu();
    }
    
    public void OnQuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
