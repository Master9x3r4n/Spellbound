using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Entity/EnemyStats")]
public class EnemyStatsSO : EntityStatsSO
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float turnSpeed = 10f;

    [Header("Ranges")]
    [SerializeField] private float aggroRange = 10f;
    [SerializeField] private float leashRange = 16f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float elevationReach = 1.5f;
    [SerializeField] private float aggroHeight = 3.5f; 

    [Header("Combat")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Performance")]
    [SerializeField] private float repathRate = 0.25f;

    public float MoveSpeed => moveSpeed;
    public float TurnSpeed => turnSpeed;
    public float AggroRange => aggroRange;
    public float LeashRange => leashRange;
    public float AttackRange => attackRange;
    public float ElevationReach => elevationReach;
    public float AggroHeight => aggroHeight;
    public int AttackDamage => attackDamage;
    public float AttackCooldown => attackCooldown;
    public float RepathRate => repathRate;
}