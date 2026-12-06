using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TempBullet : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 2;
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
        if (collision.gameObject.CompareTag("Entity"))
        {
            Entity e = collision.gameObject.GetComponentInParent<Entity>();
            e.TakeDamage(InitializeDamage());
        }
        Destroy(gameObject);
    }

    private Damage InitializeDamage()
    {
        Damage dmg = new Damage(damage);
        dmg.AddBonusDmg(WeaknessType.Air, 5);
        return dmg;
    }
}
