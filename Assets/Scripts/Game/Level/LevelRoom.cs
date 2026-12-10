using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

[RequireComponent(typeof(NavMeshSurface))]
public class LevelRoom : MonoBehaviour
{
    [Header("Doorway Sockets")]
    [Tooltip("Socket at the entrance doorway of this room.")]
    [SerializeField] private Transform entranceSocket;
    [Tooltip("Socket at the exit doorway of this room.")]
    [SerializeField] private Transform exitSocket;

    [Header("Triggers")]
    [Tooltip("RoomTrigger component on the entrance doorway trigger child.")]
    [SerializeField] private RoomTrigger entranceTrigger;

    [Header("NavMesh")]
    [SerializeField] private NavMeshSurface navMeshSurface;

    [Header("Hierarchy Containers")]
    [SerializeField] private Transform enemyContainer;

    public Transform EntranceSocket => entranceSocket != null ? entranceSocket : transform;
    public Transform ExitSocket => exitSocket != null ? exitSocket : transform;
    public NavMeshSurface NavMeshSurface => navMeshSurface;

    public event Action OnPlayerEnteredRoom;
    public event Action OnAllEnemiesDefeated;

    private readonly List<Enemy> _trackedEnemies = new List<Enemy>();
    private int _remainingEnemiesCount;
    private bool _combatStarted;

    private void Awake()
    {
        if (navMeshSurface == null)
            navMeshSurface = GetComponent<NavMeshSurface>();

        CollectAndDisableEnemies();
    }

    private void OnEnable()
    {
        if (entranceTrigger != null)
            entranceTrigger.OnPlayerEntered += HandleTriggerEntered;
    }

    private void OnDisable()
    {
        if (entranceTrigger != null)
            entranceTrigger.OnPlayerEntered -= HandleTriggerEntered;
    }

    private void CollectAndDisableEnemies()
    {
        _trackedEnemies.Clear();

        Enemy[] enemies = enemyContainer != null 
            ? enemyContainer.GetComponentsInChildren<Enemy>(includeInactive: true)
            : GetComponentsInChildren<Enemy>(includeInactive: true);

        foreach (Enemy enemy in enemies)
        {
            _trackedEnemies.Add(enemy);

            // Force the Entity tag on the enemy and all its child collider objects
            enemy.gameObject.tag = "Entity";
            Collider[] colliders = enemy.GetComponentsInChildren<Collider>(includeInactive: true);
            foreach (Collider col in colliders)
            {
                col.gameObject.tag = "Entity";
            }

            enemy.gameObject.SetActive(false); // Sleep until player enters
        }

        _remainingEnemiesCount = _trackedEnemies.Count;
    }

    private void HandleTriggerEntered()
    {
        if (!_combatStarted)
        {
            OnPlayerEnteredRoom?.Invoke();
        }
    }

    public void ActivateCombat()
    {
        if (_combatStarted) return;
        _combatStarted = true;

        if (_trackedEnemies.Count == 0)
        {
            OnAllEnemiesDefeated?.Invoke();
            return;
        }

        foreach (Enemy enemy in _trackedEnemies)
        {
            if (enemy == null) continue;
            enemy.gameObject.SetActive(true);
            enemy.OnEnemyDeath += HandleEnemyDeath;
        }
    }

    private void HandleEnemyDeath()
    {
        _remainingEnemiesCount--;

        if (_remainingEnemiesCount <= 0)
        {
            OnAllEnemiesDefeated?.Invoke();
        }
    }

    private void OnDestroy()
    {
        foreach (Enemy enemy in _trackedEnemies)
        {
            if (enemy != null)
                enemy.OnEnemyDeath -= HandleEnemyDeath;
        }
    }
}