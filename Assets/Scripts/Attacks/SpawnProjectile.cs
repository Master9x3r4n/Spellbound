using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class SpawnProjectile : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilePosition;
    [SerializeField] private Transform projectileRotation;

    public void OnEnable()
    {
        PlayerInputHandler.OnAttackPressInput += OnFire;
    }

    public void OnDisable()
    {
        PlayerInputHandler.OnAttackPressInput -=  OnFire;
    }
    
    public void OnFire()
    {
        if (projectilePrefab == null || projectilePosition == null || projectileRotation == null) return;
        Instantiate(projectilePrefab, projectilePosition.position, projectileRotation.rotation);
    }
}