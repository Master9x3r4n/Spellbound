using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    [Header("Scene Names")]
    [SerializeField] private SceneReference mainMenuScene;
    [SerializeField] private SceneReference uiScene;
    
    [SerializeField] private SceneReference mainGameScene;
    [SerializeField] private SceneReference testGameScene;
    [SerializeField] private bool useTestScene;

    private void Awake()
    {
        if (Instance != null && Instance != this) // singletons!
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void Start()
    {
        if (useTestScene) mainGameScene = testGameScene; //swap reference
        if (SceneManager.sceneCount == 1)
        {
            LoadMainMenu();
            return;
        }
        
        if (SceneManager.GetSceneByName(mainGameScene.SceneName).isLoaded)
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainGameScene.SceneName));
            if (!SceneManager.GetSceneByName(uiScene.SceneName).isLoaded) // ui scene and game scene next to each other
            {
                SceneManager.LoadSceneAsync(uiScene.SceneName, LoadSceneMode.Additive);
            }
        }
    }

    public void LoadMainMenu()
    {
        StartCoroutine(SwitchToMainMenuRoutine());
    }

    public void StartGame()
    {
        StartCoroutine(StartGameRoutine());
    }

    private IEnumerator SwitchToMainMenuRoutine()
    {
        // unload gameplay and UI scenes if they are currently loaded
        if (SceneManager.GetSceneByName(mainGameScene.SceneName).isLoaded)
            yield return SceneManager.UnloadSceneAsync(mainGameScene.SceneName);

        if (SceneManager.GetSceneByName(uiScene.SceneName).isLoaded)
            yield return SceneManager.UnloadSceneAsync(uiScene.SceneName);

        // load Main Menu additively
        if (!SceneManager.GetSceneByName(mainMenuScene.SceneName).isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(mainMenuScene.SceneName, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainMenuScene.SceneName));
        }
    }

    private IEnumerator StartGameRoutine()
    {
        // unload main menu
        if (SceneManager.GetSceneByName(mainMenuScene.SceneName).isLoaded)
            yield return SceneManager.UnloadSceneAsync(mainMenuScene.SceneName);

        // additively load game and ui scenes
        AsyncOperation loadGame = SceneManager.LoadSceneAsync(mainGameScene.SceneName, LoadSceneMode.Additive);
        AsyncOperation loadUI = SceneManager.LoadSceneAsync(uiScene.SceneName, LoadSceneMode.Additive);

        while (!loadGame.isDone || !loadUI.isDone)
            yield return null;

        // Set MainGameScene as Active so lighting, skybox, and spawns belong to it - John Gemini
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainGameScene.SceneName));
    }
    
    public void LoadCustomScene(SceneReference targetScene)
    {
        if (targetScene == null) return;
        StartCoroutine(SwitchToCustomSceneRoutine(targetScene.SceneName));
    }

    private IEnumerator SwitchToCustomSceneRoutine(string sceneName)
    {
        if (SceneManager.GetSceneByName(mainGameScene.SceneName).isLoaded)
            yield return SceneManager.UnloadSceneAsync(mainGameScene.SceneName);

        if (SceneManager.GetSceneByName(uiScene.SceneName).isLoaded)
            yield return SceneManager.UnloadSceneAsync(uiScene.SceneName);

        if (!SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}