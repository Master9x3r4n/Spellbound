using UnityEngine;

public class SpawnProjectile : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectilePosition;
    [SerializeField] private Camera playerCamera;

    [Header("Aim Settings")]
    [SerializeField] private LayerMask aimLayerMask = ~0; 
    [SerializeField] private float maxAimDistance = 100f;
    [SerializeField] private float minAimDistance = 2f;

    public void OnEnable()
    {
        PlayerInputHandler.OnAttackPressInput += OnFire;
    }

    public void OnDisable()
    {
        PlayerInputHandler.OnAttackPressInput -= OnFire;
    }
    
    public void OnFire()
    {
        if (projectilePrefab == null || projectilePosition == null || playerCamera == null) return;
        
        Ray aimRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint;

        if (Physics.Raycast(aimRay, out RaycastHit hit, maxAimDistance, aimLayerMask, QueryTriggerInteraction.Ignore))
        {
            targetPoint = hit.distance < minAimDistance 
                ? aimRay.GetPoint(minAimDistance) 
                : hit.point;
        }
        else
        {
            targetPoint = aimRay.GetPoint(maxAimDistance);
        }

        // orient projectile
        Vector3 shootDirection = (targetPoint - projectilePosition.position).normalized;
        Quaternion spawnRotation = Quaternion.LookRotation(shootDirection);

        Instantiate(projectilePrefab, projectilePosition.position, spawnRotation);
    }
}