using UnityEngine;

public class PlayerStatsManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private SpellsDataSO equippedSpells;

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    [Header("Defense Regen")]
    [SerializeField] private float defenseRegenInterval = 5f;
    [SerializeField] private int defenseRegenAmount = 1;

    private float _defenseRegenTimer;

    private void Awake()
    {
        // playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        equippedSpells.OnSpellsChanged += RecalculatePassives;
    }

    private void OnDisable()
    {
        equippedSpells.OnSpellsChanged -= RecalculatePassives;
    }

    private void Start()
    {
        playerStats.ResetAll();
        RecalculatePassives();
    }

    private void Update()
    {
        // passive defense regen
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

    // PAssive spells initial computations
    public void RecalculatePassives()
    {
        if (equippedSpells == null || playerStats == null) return;

        int bonusHp = 0;
        int bonusDef = 0;
        int bonusMana = 0;
        int extraJumps = 0;

        // Sum bonuses from both passive slots
        EvaluatePassive(equippedSpells.passiveSpell1, ref bonusHp, ref bonusDef, ref bonusMana, ref extraJumps);
        EvaluatePassive(equippedSpells.passiveSpell2, ref bonusHp, ref bonusDef, ref bonusMana, ref extraJumps);

        // Apply stat ceilings
        playerStats.ApplyPassiveBonuses(bonusHp, bonusDef, bonusMana);

        // Apply extra jumps to movement controller
        playerController.SetMaxAirJumps(extraJumps);
    }

    private void EvaluatePassive(PassiveSpell spell, ref int bonusHp, ref int bonusDef, ref int bonusMana, ref int extraJumps)
    {
        if (spell == null) return;

        switch (spell.Type)
        {
            case PassiveType.MaxHealth:
                bonusHp += spell.Value;
                break;
            case PassiveType.MaxDefense:
                bonusDef += spell.Value;
                break;
            case PassiveType.MaxMana:
                bonusMana += spell.Value;
                break;
            case PassiveType.ExtraJumps:
                extraJumps += spell.Value;
                break;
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