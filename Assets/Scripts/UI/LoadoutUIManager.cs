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
        InitializeStats();
        RefreshStats();
        RefreshEquippedSpells();
    }

    private void OnDisable()
    {
        UnbindSlotEvents();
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
        if (_attackSlotArea1 != null) _attackSlotArea1.OnSlotChanged += HandleLoadoutSlotChanged;
        if (_attackSlotArea2 != null) _attackSlotArea2.OnSlotChanged += HandleLoadoutSlotChanged;
        if (_passiveSlotArea1 != null) _passiveSlotArea1.OnSlotChanged += HandleLoadoutSlotChanged;
        if (_passiveSlotArea2 != null) _passiveSlotArea2.OnSlotChanged += HandleLoadoutSlotChanged;
    }

    private void UnbindSlotEvents()
    {
        if (_attackSlotArea1 != null) _attackSlotArea1.OnSlotChanged -= HandleLoadoutSlotChanged;
        if (_attackSlotArea2 != null) _attackSlotArea2.OnSlotChanged -= HandleLoadoutSlotChanged;
        if (_passiveSlotArea1 != null) _passiveSlotArea1.OnSlotChanged -= HandleLoadoutSlotChanged;
        if (_passiveSlotArea2 != null) _passiveSlotArea2.OnSlotChanged -= HandleLoadoutSlotChanged;
    }

    private void InitializeStats()
    {
        if (playerStats == null) return;

        if (healthBar.slider != null) healthBar.slider.maxValue = playerStats.maxHealth;
        if (toughnessBar.slider != null) toughnessBar.slider.maxValue = playerStats.maxDefense;
        if (manaBar.slider != null) manaBar.slider.maxValue = playerStats.maxMana;
    }

    private void RefreshStats()
    {
        if (playerStats == null) return;

        if (healthBar.slider != null) healthBar.slider.value = playerStats.health;
        if (toughnessBar.slider != null) toughnessBar.slider.value = playerStats.defense;
        if (manaBar.slider != null) manaBar.slider.value = playerStats.mana;

        if (healthBar.statsText != null) healthBar.statsText.text = $"{playerStats.health}/{playerStats.maxHealth}";
        if (toughnessBar.statsText != null) toughnessBar.statsText.text = $"{playerStats.defense}/{playerStats.maxDefense}";
        if (manaBar.statsText != null) manaBar.statsText.text = $"{playerStats.mana}/{playerStats.maxMana}";
    }

    private void RefreshEquippedSpells()
    {
        if (equippedSpells == null)
        {
            Debug.LogWarning("Equipped Spells (SpellsDataSO) is not assigned on LoadoutUIManager.", this);
            return;
        }

        _attackSlotArea1?.SetItem(equippedSpells.primarySpell, notify: false);
        _attackSlotArea2?.SetItem(equippedSpells.secondarySpell, notify: false);
        _passiveSlotArea1?.SetItem(equippedSpells.passiveSpell1, notify: false);
        _passiveSlotArea2?.SetItem(equippedSpells.passiveSpell2, notify: false);
    }

    private void HandleLoadoutSlotChanged(SlotArea _)
    {
        if (equippedSpells == null) return;

        equippedSpells.primarySpell = _attackSlotArea1 != null ? _attackSlotArea1.CurrentItem as AttackSpell : null;
        equippedSpells.secondarySpell = _attackSlotArea2 != null ? _attackSlotArea2.CurrentItem as AttackSpell : null;
        equippedSpells.passiveSpell1 = _passiveSlotArea1 != null ? _passiveSlotArea1.CurrentItem as PassiveSpell : null;
        equippedSpells.passiveSpell2 = _passiveSlotArea2 != null ? _passiveSlotArea2.CurrentItem as PassiveSpell : null;

        equippedSpells.NotifySpellsChanged();
    }
}