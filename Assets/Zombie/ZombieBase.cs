using UnityEngine;

public class ZombieBase : MonoBehaviour
{
    public float patrolSpeed = 2f;
    public float chaseSpeed = 5f;
    public float chaseDistance = 5f;
    public float patrolDistance = 3f;
    public float attackRange = 1f;
    public float attackCooldown = 1.5f;
    public int damageAmount = 15;
    public int maxHealth = 100;

    public AudioClip attackSound;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    public Rigidbody2D rb;
    public Animator anim;

    private Transform player;
    private Vector2 startPosition;
    private Vector2 movement;
    private Vector2 lastMovement;
    private bool movingRight = true;
    private float lastAttackTime;
    private bool isAttacking = false;
    private bool isDead = false;
    private int currentHealth;
    private AudioSource audioSource;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        startPosition = transform.position;
        lastMovement = Vector2.right;
        currentHealth = maxHealth;

        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (isDead) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < attackRange && Time.time > lastAttackTime + attackCooldown)
        {
            AttackPlayer();
            return;
        }

        if (distanceToPlayer < chaseDistance)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            movement = direction;
            isAttacking = false;
        }
        else
        {
            isAttacking = false;
            if (movingRight)
            {
                movement = Vector2.right;
                if (transform.position.x > startPosition.x + patrolDistance)
                    movingRight = false;
            }
            else
            {
                movement = Vector2.left;
                if (transform.position.x < startPosition.x - patrolDistance)
                    movingRight = true;
            }
        }

        if (movement.magnitude > 0 && !isAttacking)
        {
            lastMovement = movement;
        }

        anim.SetFloat("moveX", lastMovement.x);
        anim.SetFloat("MoveY", lastMovement.y);

        if (isAttacking)
        {
            anim.SetFloat("speed", 0);
        }
        else
        {
            anim.SetFloat("speed", movement.magnitude);
        }

        bool isWalking = movement.magnitude > 0 && !isAttacking;
        anim.SetBool("isWalking", isWalking);
    }

    void AttackPlayer()
    {
        if (isDead) return;

        isAttacking = true;
        movement = Vector2.zero;
        lastAttackTime = Time.time;

        anim.SetBool("isAttacking", true);

        if (attackSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackSound);
        }

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
        }

        Invoke("StopAttacking", 0.5f);
    }

    void StopAttacking()
    {
        if (isDead) return;

        isAttacking = false;
        anim.SetBool("isAttacking", false);
    }

    void FixedUpdate()
    {
        if (isAttacking || isDead)
        {
            return;
        }

        float currentSpeed;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < chaseDistance)
        {
            currentSpeed = chaseSpeed;
        }
        else
        {
            currentSpeed = patrolSpeed;
        }

        rb.MovePosition(rb.position + movement.normalized * currentSpeed * Time.fixedDeltaTime);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (hurtSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        GetComponent<Collider2D>().enabled = false;

        this.enabled = false;

        rb.linearVelocity = Vector2.zero;

        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        if (anim != null)
        {
            anim.SetBool("isDead", true);
        }

        Destroy(gameObject, 4f);
    }

    System.Collections.IEnumerator FlashRed()
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sprite.color = Color.white;
        }
    }
}