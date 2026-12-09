using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct HUDBar
{
    public TMP_Text statsText;
    public Slider slider;
}

public class PlayerHUDManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private SpellsDataSO equippedSpells;

    [Header("Sliders")]
    [SerializeField] private HUDBar healthBar;
    [SerializeField] private HUDBar toughnessBar;
    [SerializeField] private HUDBar manaBar;

    [Header("Slots")]
    [SerializeField] private GameObject attackSlot1;
    [SerializeField] private GameObject attackSlot2;
    [SerializeField] private GameObject passiveSlot1;
    [SerializeField] private GameObject passiveSlot2;

    [Header("Highlights")]
    [SerializeField] private GameObject highlightSlot1;
    [SerializeField] private GameObject highlightSlot2;

    private bool _isPrimarySelected = true;

    private void OnEnable()
    {
        playerStats.OnStatsChanged += RefreshStats;
        equippedSpells.OnSpellsChanged += RefreshEquippedSpells;
        AttackManager.OnAttackSlotChanged += HandleAttackSlotSwapped;
        
        InitializeStats();
        RefreshStats();
        RefreshEquippedSpells();
        UpdateHighlight(AttackManager.IsPrimarySelected);
    }

    private void OnDisable()
    {
        playerStats.OnStatsChanged -= RefreshStats;
        equippedSpells.OnSpellsChanged -= RefreshEquippedSpells;
        AttackManager.OnAttackSlotChanged -= HandleAttackSlotSwapped;
    }

    private void InitializeStats()
    {
        healthBar.slider.maxValue = playerStats.maxHealth;
        toughnessBar.slider.maxValue = playerStats.maxDefense;
        manaBar.slider.maxValue = playerStats.maxMana;
    }

    private void RefreshStats()
    {
        healthBar.slider.value = playerStats.health;
        toughnessBar.slider.value = playerStats.defense;
        manaBar.slider.value = playerStats.mana;

        healthBar.statsText.text = $"{playerStats.health}/{playerStats.maxHealth}";
        toughnessBar.statsText.text = $"{playerStats.defense}/{playerStats.maxDefense}";
        manaBar.statsText.text = $"{playerStats.mana}/{playerStats.maxMana}";
    }

    private void RefreshEquippedSpells()
    {
        // set Attack Spell Icons
        SetSlotIcon(attackSlot1, equippedSpells.primarySpell);
        SetSlotIcon(attackSlot2, equippedSpells.secondarySpell);

        // set Passive Spell Icons
        SetSlotIcon(passiveSlot1, equippedSpells.passiveSpell1);
        SetSlotIcon(passiveSlot2, equippedSpells.passiveSpell2);
    }

    private void SetSlotIcon(GameObject slotObj, SpellItemSO spell)
    {
        if (slotObj == null) return;
        Image iconImage = slotObj.GetComponent<Image>();
        if (iconImage == null)
            iconImage = slotObj.GetComponentInChildren<Image>();

        if (iconImage == null) return;
        if (spell != null && spell.itemIcon != null)
        {
            iconImage.sprite = spell.itemIcon;
            iconImage.enabled = true;
        }
        else
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }
    }

    private void HandleAttackSlotSwapped(bool isPrimary)
    {
        _isPrimarySelected = isPrimary;
        UpdateHighlight(_isPrimarySelected);
    }

    private void UpdateHighlight(bool isPrimary)
    {
        highlightSlot1.SetActive(isPrimary);
        highlightSlot2.SetActive(!isPrimary);
    }
}