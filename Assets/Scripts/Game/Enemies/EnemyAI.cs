using UnityEngine;

/**
 * I asked AI to code AI
 */

public enum EnemyState
{
    Idling,
    Following,
    Attacking,
    Dead
}

[RequireComponent(typeof(EnemyMotor))]
[RequireComponent(typeof(EnemyCombat))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private EnemyState currentState = EnemyState.Idling;

    private EnemyMotor _motor;
    private EnemyCombat _combat;
    private Enemy _enemy;
    private EnemyStatsSO _stats;
    private float _idleCheckTimer;

    public EnemyState CurrentState => currentState;

    private void Awake()
    {
        _motor = GetComponent<EnemyMotor>();
        _combat = GetComponent<EnemyCombat>();
        _enemy = GetComponent<Enemy>();
    }

    private void Start()
    {
        if (_enemy != null && _enemy.Stats is EnemyStatsSO enemyStats)
        {
            _stats = enemyStats;
            _motor.Initialize(_stats);
            _combat.Initialize(_stats);
        }
        else
        {
            Debug.LogWarning($"[EnemyAI] {_enemy?.name} does not have an EnemyStatsSO assigned in its Enemy component!", this);
        }

        // Stagger the initial check slightly so multiple enemies don't tick on the same frame
        _idleCheckTimer = Random.Range(0f, 0.2f);
    }

    private void OnEnable()
    {
        _enemy.OnEnemyDeath += HandleDeath;
        _enemy.OnEnemyReset += HandleReset;
        _enemy.OnDamaged += HandleDamaged;
    }

    private void OnDisable()
    {
        _enemy.OnEnemyDeath -= HandleDeath;
        _enemy.OnEnemyReset -= HandleReset;
        _enemy.OnDamaged -= HandleDamaged;
    }

    private void Update()
    {
        if (currentState == EnemyState.Dead || _stats == null) return;

        Transform playerTransform = PlayerController.Instance != null ? PlayerController.Instance.transform : null;
        if (playerTransform == null)
        {
            if (currentState != EnemyState.Idling) TransitionTo(EnemyState.Idling);
            return;
        }

        switch (currentState)
        {
            case EnemyState.Idling:
                UpdateIdling(playerTransform);
                break;

            case EnemyState.Following:
                UpdateFollowing(playerTransform);
                break;

            case EnemyState.Attacking:
                UpdateAttacking(playerTransform);
                break;
        }
    }

    private void UpdateIdling(Transform player)
    {
        _motor.Stop();

        _idleCheckTimer -= Time.deltaTime;
        if (_idleCheckTimer > 0f) return;
        _idleCheckTimer = 0.25f;

        // Center matches the gizmo center
        Vector3 center = transform.position + Vector3.up * (_stats.AggroHeight * 0.5f);
        Vector3 diff = player.position - center;

        // Ellipsoid formula: (x/r)^2 + (y/h)^2 + (z/r)^2 <= 1    (I aplogize to the gallons of water wasted for this specific nitpick)
        Vector3 normalizedDiff = new Vector3(
            diff.x / _stats.AggroRange,
            diff.y / _stats.AggroHeight,
            diff.z / _stats.AggroRange
        );

        bool isInsideSquashedSphere = normalizedDiff.sqrMagnitude <= 1f;
        if (isInsideSquashedSphere && _motor.HasCompletePath(player.position)) // check if player is walkable to and viewable
        {
            TransitionTo(EnemyState.Following);
        }
    }

    private void UpdateFollowing(Transform player)
    {
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // Check leash distance or path lost
        if (distToPlayer > _stats.LeashRange || !_motor.HasCompletePath(player.position))
        {
            TransitionTo(EnemyState.Idling);
            return;
        }

        // Check if close enough to attack
        if (_combat.IsInAttackReach(player))
        {
            TransitionTo(EnemyState.Attacking);
            return;
        }

        _motor.Follow(player);
    }

    private void UpdateAttacking(Transform player)
    {
        _motor.Stop();
        _motor.FaceTarget(player.position);

        // 0.5m hysteresis buffer prevents rapid state flickering at the attack edge
        if (!_combat.IsInAttackReach(player, buffer: 0.5f))
        {
            TransitionTo(EnemyState.Following);
            return;
        }

        _combat.TickAttack(player);
    }

    private void TransitionTo(EnemyState newState)
    {
        currentState = newState;

        if (newState == EnemyState.Attacking)
        {
            _combat.ResetCooldown();
        }
    }
    
    private void HandleDamaged()
    {
        if (currentState != EnemyState.Idling || _stats == null) return;

        Transform player = PlayerController.Instance != null ? PlayerController.Instance.transform : null;
        if (player == null) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        if (distToPlayer <= _stats.LeashRange && _motor.HasCompletePath(player.position))
        {
            TransitionTo(EnemyState.Following);
        }
    }

    private void HandleDeath()
    {
        TransitionTo(EnemyState.Dead);
        _motor.Stop();
        _motor.DisableAgent();
    }

    private void HandleReset()
    {
        _motor.EnableAgent();
        TransitionTo(EnemyState.Idling);
    }
    
    private void OnDrawGizmosSelected()
    {
        // Try to get stats in Editor mode or Play mode
        EnemyStatsSO statsToDraw = _stats;
        if (statsToDraw == null)
        {
            Enemy enemyComponent = GetComponent<Enemy>();
            if (enemyComponent != null)
                statsToDraw = enemyComponent.Stats as EnemyStatsSO;
        }

        if (statsToDraw == null) return;

        float radius = statsToDraw.AggroRange;
        float height = statsToDraw.AggroHeight;

        // Center the detection volume slightly above feet (e.g. chest/waist level)
        Vector3 center = transform.position + Vector3.up * (height * 0.5f);

        // 1. Draw the squashed wireframe sphere (Ellipsoid)
        Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.6f); // Bright yellow
        Matrix4x4 oldMatrix = Gizmos.matrix;

        // Scale Y by (height / radius) to squash it vertically
        Gizmos.matrix = Matrix4x4.TRS(center, Quaternion.identity, new Vector3(radius, height, radius));
        Gizmos.DrawWireSphere(Vector3.zero, 1f);

        // Restore original matrix
        Gizmos.matrix = oldMatrix;

        // 2. Draw ground circle for clear 2D footprint reference
        Gizmos.color = new Color(1f, 0.6f, 0f, 0.4f); // Amber ring
        DrawGroundCircle(transform.position, radius, 32);
    }

    private void DrawGroundCircle(Vector3 center, float radius, int segments)
    {
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + new Vector3(radius, 0.05f, 0f);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle) * radius, 0.05f, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }
}