using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    private Damage _damage;
    private float _lifecycle = 1.5f;

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, _lifecycle);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[Bullet Hit] Hit: {collision.gameObject.name} | Tag: '{collision.gameObject.tag}' | Layer: {LayerMask.LayerToName(collision.gameObject.layer)}");

        if (collision.gameObject.CompareTag("Entity"))
        {
            Entity e = collision.gameObject.GetComponentInParent<Entity>();
            e.TakeDamage(_damage);
        }
        Destroy(gameObject);
    }

    public void Initialize(int dmg, WeaknessType dmgType)
    {
        _damage = InitializeDamage(dmg, dmgType);
    }

    private Damage InitializeDamage(int value, WeaknessType dmgType)
    {
        Damage dmg = new Damage(value);
        dmg.AddBonusDmg(dmgType, 5);
        return dmg;
    }
}