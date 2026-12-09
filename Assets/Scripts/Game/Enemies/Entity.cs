using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class Entity : MonoBehaviour
{
    public event Action OnDamaged;

    [SerializeField] protected EntityStatsSO stats;
    [Tooltip("0 means no reduction, 1 means complete reduction")]
    [Range(0, 1)] [SerializeField] protected float reductionMultiplier;

    public EntityStatsSO Stats => stats;

    [Header("UI References")] 
    public GameObject weaknessRow;
    public GameObject weaknessPrefab;
    public Slider healthSlider;
    public Slider toughnessSlider;
        
    protected int health;    
    protected int toughness;
    protected List<WeaknessType> weaknesses;

    private void Start()
    {
        ResetStats();
        InitializeSlider();
        InitializeWeakness();
    }

    public int TakeDamage(Damage damage)
    {
        var damageTaken = damage.ComputedTotal;
        
        if (!ReduceToughness(damage)) // check if toughness bar is still up
            damageTaken = Mathf.RoundToInt(damageTaken * (1 - reductionMultiplier));
        
        // take damage and death check
        health -= damageTaken;
        Debug.Log($"Health: {health}; Damage Taken: {damageTaken}; Base DMG: {damage.ComputedTotal}; Weaknesses: {stats.ListWeaknesses()}");
        
        UpdateSlider();

        if (health <= 0)
        {
            OnDeath();
        }
        else
        {
            OnDamaged?.Invoke();
        }
        
        return damageTaken;
    }

    protected void ResetStats()
    {
        ResetToughness();
        ResetHealth();
        UpdateSlider();
    }
    
    private void ResetHealth()
    {
        health = stats.MaxHealth;
    }

    private void ResetToughness()
    {
        toughness = stats.MaxToughness;
    }

    private void InitializeSlider()
    {
        healthSlider.maxValue = stats.MaxHealth;
        toughnessSlider.maxValue = stats.MaxToughness;
        UpdateSlider();
    }

    protected void UpdateSlider()
    {
        healthSlider.value = health;
        toughnessSlider.value = toughness;
    }
    
    protected void SpawnDrops()
    {
        if (stats.DropPool != null)
        {
            stats.DropPool.SpawnDrops(transform.position);
        }
    }

    private void InitializeWeakness()
    {
        weaknesses = stats.GetWeaknesses();
        for (int j = 0; j < weaknesses.Count; j++)
        {
            GameObject go = Instantiate(weaknessPrefab, weaknessRow.transform);
            Image img = go.GetComponent<Image>();
            switch (weaknesses[j])
            {
                case WeaknessType.Air:
                    img.color = Color.ghostWhite;
                    break;
                case WeaknessType.Flame:
                    img.color = Color.darkOrange;
                    break;
                case WeaknessType.Ground:
                    img.color = Color.darkOliveGreen;
                    break;
                case WeaknessType.Moist:
                    img.color = Color.aquamarine;
                    break;
            }
        }
    }
    
    public bool IsWeakToDamage(Damage damage)
    {
        foreach (WeaknessType weakness in weaknesses)
        {
            if (damage.CheckType(weakness)) return true;
        }
        return false;
    }
    
    protected abstract bool ReduceToughness(Damage damage);
    protected abstract void OnDeath();
}