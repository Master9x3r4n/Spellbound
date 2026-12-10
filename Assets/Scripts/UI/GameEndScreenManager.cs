using UnityEngine;
using UnityEngine.SceneManagement;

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
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        Scene currentScene = gameObject.scene;
        if (currentScene.isLoaded && currentScene.name != "Core")
        {
            SceneManager.UnloadSceneAsync(currentScene);
        }
        
        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadMainMenu();
        }
    }
    
    public void OnPlayAgain()
    {
        Time.timeScale = 1f;

        Scene currentScene = gameObject.scene;
        if (currentScene.isLoaded && currentScene.name != "Core")
        {
            SceneManager.UnloadSceneAsync(currentScene);
        }

        if (SceneController.Instance != null)
        {
            SceneController.Instance.StartGame();
        }
    }
    
    public void OnQuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}