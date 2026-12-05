using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Camera))]
public class PlayerUICamera : MonoBehaviour
{
    [SerializeField] private SceneReference mainGameScene;
    
    private void Awake()
    {
        if (SceneManager.GetSceneByName(mainGameScene.SceneName).isLoaded)
        {
            gameObject.SetActive(false);
        }
    }
}