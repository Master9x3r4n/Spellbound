using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    [Header("Scene References")]
    [SerializeField] private SceneReference mainMenuScene;
    [SerializeField] private SceneReference uiScene;
    [SerializeField] private SceneReference mainGameScene;
    [SerializeField] private SceneReference testGameScene;
    [SerializeField] private bool useTestScene;

    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    private string _currentCustomScene;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (useTestScene) 
            mainGameScene = testGameScene;
        
        if (SceneManager.sceneCount == 1)
        {
            LoadMainMenu();
            return;
        }

        // if booted with game scene already open in editor
        if (SceneManager.GetSceneByName(mainGameScene.SceneName).isLoaded)
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainGameScene.SceneName));
            if (!SceneManager.GetSceneByName(uiScene.SceneName).isLoaded)
            {
                SceneManager.LoadSceneAsync(uiScene.SceneName, LoadSceneMode.Additive);
            }
            
            StartCoroutine(FadeRoutine(1f, 0f));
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

    public void LoadCustomScene(SceneReference targetScene)
    {
        if (targetScene == null) return;
        StartCoroutine(SwitchToCustomSceneRoutine(targetScene.SceneName));
    }

    private IEnumerator SwitchToMainMenuRoutine()
    {
        yield return FadeRoutine(0f, 1f);
        yield return UnloadSceneIfLoaded(mainGameScene.SceneName);
        yield return UnloadSceneIfLoaded(uiScene.SceneName);
        
        if (!string.IsNullOrEmpty(_currentCustomScene))
        {
            yield return UnloadSceneIfLoaded(_currentCustomScene);
            _currentCustomScene = null;
        }
        
        if (!SceneManager.GetSceneByName(mainMenuScene.SceneName).isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(mainMenuScene.SceneName, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainMenuScene.SceneName));
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        yield return FadeRoutine(1f, 0f);
    }

    private IEnumerator StartGameRoutine()
    {
        yield return FadeRoutine(0f, 1f);
        yield return UnloadSceneIfLoaded(mainMenuScene.SceneName);
        
        if (!string.IsNullOrEmpty(_currentCustomScene))
        {
            yield return UnloadSceneIfLoaded(_currentCustomScene);
            _currentCustomScene = null;
        }

        // unload old game & UI scenes if already open
        yield return UnloadSceneIfLoaded(mainGameScene.SceneName);
        yield return UnloadSceneIfLoaded(uiScene.SceneName);

        // load Gameplay and UI scenes additively
        AsyncOperation loadGame = SceneManager.LoadSceneAsync(mainGameScene.SceneName, LoadSceneMode.Additive);
        AsyncOperation loadUI = SceneManager.LoadSceneAsync(uiScene.SceneName, LoadSceneMode.Additive);

        while (!loadGame.isDone || !loadUI.isDone)
            yield return null;

        SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainGameScene.SceneName));

        Time.timeScale = 1f;
        
        yield return FadeRoutine(1f, 0f);
    }

    private IEnumerator SwitchToCustomSceneRoutine(string sceneName)
    {
        yield return FadeRoutine(0f, 1f);
        yield return UnloadSceneIfLoaded(mainGameScene.SceneName);
        yield return UnloadSceneIfLoaded(uiScene.SceneName);
        
        if (!SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
        }

        _currentCustomScene = sceneName;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        yield return FadeRoutine(1f, 0f);
    }

    private IEnumerator UnloadSceneIfLoaded(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName) && SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            yield return SceneManager.UnloadSceneAsync(sceneName);
        }
    }
    
    private IEnumerator FadeRoutine(float startAlpha, float targetAlpha)
    {
        if (fadeCanvasGroup == null) yield break;

        fadeCanvasGroup.blocksRaycasts = true; 
        fadeCanvasGroup.alpha = startAlpha;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = targetAlpha;
        fadeCanvasGroup.blocksRaycasts = targetAlpha > 0.01f;
    }
}