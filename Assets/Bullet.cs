using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 25;
    public float lifetime = 3f;

    private Vector2 direction;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifetime);
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if hit a zombie
        ZombieBase zombie = collision.GetComponent<ZombieBase>();
        if (zombie != null)
        {
            zombie.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
    }
}