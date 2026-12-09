using UnityEngine;
using UnityEngine.AI;

/**
 * I asked ai to code the ai
 */

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMotor : MonoBehaviour
{
    private NavMeshAgent _agent;
    private NavMeshPath _pathQuery;
    private float _repathTimer;
    private EnemyStatsSO _stats;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _pathQuery = new NavMeshPath();
    }

    public void Initialize(EnemyStatsSO stats)
    {
        _stats = stats;
        if (_stats != null && _agent != null)
        {
            _agent.speed = _stats.MoveSpeed;
        }
    }

    /// <summary>
    /// Checks if a complete (non-partial, non-blocked) path exists to the target.
    /// Returns false if the player is on a disconnected platform or unreachable area.
    /// </summary>
    public bool HasCompletePath(Vector3 targetPosition)
    {
        if (!_agent.isOnNavMesh) return false;

        if (_agent.CalculatePath(targetPosition, _pathQuery))
        {
            return _pathQuery.status == NavMeshPathStatus.PathComplete;
        }

        return false;
    }

    /// <summary>
    /// Moves toward the target on a staggered repath interval.
    /// </summary>
    public void Follow(Transform target)
    {
        if (!_agent.isOnNavMesh || target == null) return;

        _agent.isStopped = false;

        _repathTimer -= Time.deltaTime;
        if (_repathTimer <= 0f)
        {
            _agent.SetDestination(target.position);
            _repathTimer = _stats != null ? _stats.RepathRate : 0.25f;
        }
    }

    public void Stop()
    {
        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }
    }

    /// <summary>
    /// Smoothly rotates the root body toward the target on the horizontal plane.
    /// </summary>
    public void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f; // Keep rotation level to avoid weird tilting

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            float turnSpeed = _stats != null ? _stats.TurnSpeed : 10f;
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    public void DisableAgent()
    {
        if (_agent != null)
            _agent.enabled = false;
    }

    public void EnableAgent()
    {
        if (_agent != null)
            _agent.enabled = true;
    }
}