using UnityEngine;

public class PlayerStatsManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerStatsSO playerStats;

    [Header("Defense Regen")]
    [SerializeField] private float defenseRegenInterval = 5f;
    [SerializeField] private int defenseRegenAmount = 1;

    private float _defenseRegenTimer;

    private void Start()
    {
        playerStats.ResetAll();
    }

    private void Update()
    {
        if (playerStats.defense < playerStats.maxDefense)
        {
            _defenseRegenTimer += Time.deltaTime;
            if (_defenseRegenTimer >= defenseRegenInterval)
            {
                playerStats.RegenDefense(defenseRegenAmount);
                _defenseRegenTimer = 0f;
            }
        }
        else
        {
            _defenseRegenTimer = 0f;
        }
    }
    
    public void TakeDamage(int damage)
    {
        if (playerStats != null)
        {
            playerStats.TakeDamage(damage);
        }
    }
    
    public void ManaCollected(int amount)
    {
        if (playerStats != null)
        {
            playerStats.AddMana(amount);
        }
    }
}