using UnityEngine;
using UnityEngine.SceneManagement;

// adding core scene when not loading it directly
public static class Bootstrapper
{
    private const string CoreSceneName = "Core";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (SceneManager.GetSceneByName(CoreSceneName).isLoaded || SceneManager.GetActiveScene().name == CoreSceneName)
        {
            return;
        }
        
        SceneManager.LoadScene(CoreSceneName, LoadSceneMode.Additive);
    }
}