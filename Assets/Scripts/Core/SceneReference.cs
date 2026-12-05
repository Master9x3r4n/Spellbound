using UnityEngine;

[CreateAssetMenu(fileName = "New Scene Reference", menuName = "ScriptableObjects/Data/Scene Reference")]
public class SceneReference : ScriptableObject
{
    [SerializeField] private string sceneName;

    public string SceneName
    {
        get => sceneName;
    }
}