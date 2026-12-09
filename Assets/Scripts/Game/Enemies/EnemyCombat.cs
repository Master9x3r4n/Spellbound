using UnityEngine;

/**
 * I asked AI to code the AI
 */

public class EnemyCombat : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private IntGameEvent playerDamagedEvent;

    private EnemyStatsSO _stats;
    private float _attackTimer;

    public void Initialize(EnemyStatsSO stats)
    {
        _stats = stats;
        _attackTimer = 0f; 
    }

    /// <summary>
    /// Checks horizontal distance and vertical (Y) elevation difference separately.
    /// </summary>
    public bool IsInAttackReach(Transform target, float buffer = 0f)
    {
        if (target == null || _stats == null) return false;

        // 1. Horizontal 2D distance (X and Z only)
        Vector2 enemyXZ = new Vector2(transform.position.x, transform.position.z);
        Vector2 targetXZ = new Vector2(target.position.x, target.position.z);
        float horizontalDistance = Vector2.Distance(enemyXZ, targetXZ);

        if (horizontalDistance > _stats.AttackRange + buffer) return false;

        // 2. Vertical elevation reach (Y difference)
        float verticalDistance = Mathf.Abs(target.position.y - transform.position.y);
        return verticalDistance <= _stats.ElevationReach;
    }

    /// <summary>
    /// Ticks the attack cooldown and executes attack when timer expires.
    /// </summary>
    public void TickAttack(Transform target)
    {
        if (target == null || _stats == null) return;

        _attackTimer -= Time.deltaTime;

        if (_attackTimer <= 0f)
        {
            ExecuteAttack();
            _attackTimer = _stats.AttackCooldown;
        }
    }

    private void ExecuteAttack()
    {
        Debug.Log($"[EnemyCombat] Attacked player for {_stats.AttackDamage} damage!");

        if (playerDamagedEvent != null)
        {
            playerDamagedEvent.Raise(_stats.AttackDamage);
        }
    }

    public void ResetCooldown()
    {
        _attackTimer = _stats != null ? _stats.AttackCooldown : 1.5f;
    }
}