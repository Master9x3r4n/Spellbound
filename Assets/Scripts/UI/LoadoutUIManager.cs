using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct StatsBar
{
    public TMP_Text statsName;
    public TMP_Text statsText;
    public Slider slider;
}

public class LoadoutUIManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private SpellsDataSO equippedSpells;

    [Header("Sliders")]
    [SerializeField] private StatsBar healthBar;
    [SerializeField] private StatsBar toughnessBar;
    [SerializeField] private StatsBar manaBar;

    [Header("Slots")]
    [SerializeField] private GameObject attackSlot1;
    [SerializeField] private GameObject attackSlot2;
    [SerializeField] private GameObject passiveSlot1;
    [SerializeField] private GameObject passiveSlot2;

    private SlotArea _attackSlotArea1;
    private SlotArea _attackSlotArea2;
    private SlotArea _passiveSlotArea1;
    private SlotArea _passiveSlotArea2;
    private bool _slotsBound;

    private void Awake()
    {
        ResolveSlots();
    }

    private void OnEnable()
    {
        ResolveSlots();
        BindSlotEvents();
        
        playerStats.OnStatsChanged += RefreshStats;
        
        InitializeStats();
        RefreshStats();
        RefreshEquippedSpells();
    }

    private void OnDisable()
    {
        UnbindSlotEvents();
        playerStats.OnStatsChanged -= RefreshStats;
    }

    private void ResolveSlots()
    {
        if (_slotsBound) return;

        _attackSlotArea1 = GetSlotArea(attackSlot1, SlotFilterMode.AttackSpell);
        _attackSlotArea2 = GetSlotArea(attackSlot2, SlotFilterMode.AttackSpell);
        _passiveSlotArea1 = GetSlotArea(passiveSlot1, SlotFilterMode.PassiveSpell);
        _passiveSlotArea2 = GetSlotArea(passiveSlot2, SlotFilterMode.PassiveSpell);
        _slotsBound = true;
    }

    private static SlotArea GetSlotArea(GameObject slotObject, SlotFilterMode mode)
    {
        if (slotObject == null) return null;

        SlotArea slotArea = slotObject.GetComponentInChildren<SlotArea>(true);
        if (slotArea != null)
            slotArea.Configure(mode);
        else
            Debug.LogWarning($"No SlotArea found on or under {slotObject.name}", slotObject);

        return slotArea;
    }

    private void BindSlotEvents()
    {
        _attackSlotArea1.OnSlotChanged += HandleLoadoutSlotChanged;
        _attackSlotArea2.OnSlotChanged += HandleLoadoutSlotChanged;
        _passiveSlotArea1.OnSlotChanged += HandleLoadoutSlotChanged;
        _passiveSlotArea2.OnSlotChanged += HandleLoadoutSlotChanged;
    }

    private void UnbindSlotEvents()
    {
        _attackSlotArea1.OnSlotChanged -= HandleLoadoutSlotChanged;
        _attackSlotArea2.OnSlotChanged -= HandleLoadoutSlotChanged;
        _passiveSlotArea1.OnSlotChanged -= HandleLoadoutSlotChanged;
        _passiveSlotArea2.OnSlotChanged -= HandleLoadoutSlotChanged;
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
        _attackSlotArea1?.SetItem(equippedSpells.primarySpell, notify: false);
        _attackSlotArea2?.SetItem(equippedSpells.secondarySpell, notify: false);
        _passiveSlotArea1?.SetItem(equippedSpells.passiveSpell1, notify: false);
        _passiveSlotArea2?.SetItem(equippedSpells.passiveSpell2, notify: false);
    }

    private void HandleLoadoutSlotChanged(SlotArea _)
    {
        equippedSpells.primarySpell = _attackSlotArea1 != null ? _attackSlotArea1.CurrentItem as AttackSpell : null;
        equippedSpells.secondarySpell = _attackSlotArea2 != null ? _attackSlotArea2.CurrentItem as AttackSpell : null;
        equippedSpells.passiveSpell1 = _passiveSlotArea1 != null ? _passiveSlotArea1.CurrentItem as PassiveSpell : null;
        equippedSpells.passiveSpell2 = _passiveSlotArea2 != null ? _passiveSlotArea2.CurrentItem as PassiveSpell : null;

        equippedSpells.NotifySpellsChanged();
    }
}