using UnityEngine;

public abstract class Collectible : MonoBehaviour
{
    [Header("Item Movement")]
    [SerializeField] private int rotateSpeed = 100;
    [SerializeField] private float speed = 1.0f;  
    [SerializeField] private float height = 0.2f;

    [Header("Magnet Settings")]
    [SerializeField] private float magnetRadius = 1.4f;
    [SerializeField] private float magnetSpeed = 4.0f;
    
    private Vector3 startPos;
    private int rotateDirection;
    private Transform targetPlayer;

    void Start()
    {
        InitializeTransform();
    }
    
    void Update()
    {
        if (targetPlayer != null)
        {
            MoveTowardsPlayer();
        }
        else
        {
            RotateItem();
            DetectPlayer();
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RaiseCollectEvent();
            Destroy(gameObject);
        }
    }

    private void InitializeTransform()
    {
        startPos = transform.position;
        rotateDirection = Random.Range(0, 2) * 2 - 1;
    }

    private void RotateItem()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * speed) * height;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
        
        transform.Rotate(Vector3.up * rotateDirection * rotateSpeed * Time.deltaTime);
    }

    private void DetectPlayer()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, magnetRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                targetPlayer = hit.transform;
                break;
            }
        }
    }

    private void MoveTowardsPlayer()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, 
            targetPlayer.position, 
            magnetSpeed * Time.deltaTime
        );
    }
    
    protected abstract void RaiseCollectEvent();

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}