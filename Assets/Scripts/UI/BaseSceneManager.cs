using UnityEngine;

public class BaseSceneManager: MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] protected GameObject[] panels;

    public void OnDisplayPanel(int panelID)
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }
        panels[panelID].SetActive(true);
    }
}
