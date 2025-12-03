using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5;
    public Rigidbody2D rb;
    public Animator anim;

    private Vector2 movement;
    private Vector2 lastMovement;
    private Weapon currentWeapon;
    private PlayerShoot playerShoot;
    private bool isAttacking = false;

    void Start()
    {
        // Initialize lastMovement to face down by default
        lastMovement = new Vector2(0, -1);
        playerShoot = GetComponent<PlayerShoot>();
    }

    void Update()
    {
        // Movement input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        movement = new Vector2(horizontal, vertical);

        if (movement.magnitude > 0)
        {
            lastMovement = movement.normalized;
        }

        // Update animator for movement
        anim.SetFloat("moveX", lastMovement.x);
        anim.SetFloat("MoveY", lastMovement.y);
        anim.SetFloat("speed", movement.magnitude);

        bool isWalking = movement.magnitude > 0;
        anim.SetBool("isWalking", isWalking);

        // Check if we picked up a weapon
        if (currentWeapon == null)
        {
            currentWeapon = GetComponentInChildren<Weapon>();
        }

        // Attack animation trigger
        if (Input.GetKeyDown(KeyCode.Space) && currentWeapon != null && !isAttacking)
        {
            PlayAttackAnimation();
        }
    }

    void PlayAttackAnimation()
    {
        isAttacking = true;

        // Set blend tree parameters for attack direction
        anim.SetFloat("moveX", lastMovement.x);
        anim.SetFloat("MoveY", lastMovement.y);

        // Trigger the attack animation
        anim.SetBool("isAttack", true);

        // Delay the shooting to sync with animation
        Invoke("PerformShoot", 0.2f); // Adjust this delay based on your animation

        // Stop attacking after animation duration
        Invoke("StopAttacking", 0.5f);
    }

    void PerformShoot()
    {
        if (playerShoot != null)
        {
            playerShoot.Shoot();
        }
    }

    void StopAttacking()
    {
        isAttacking = false;
        anim.SetBool("isAttack", false);
    }

    void FixedUpdate()
    {
        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);
    }

    // Public method to get the last movement direction
    public Vector2 GetLastMovement()
    {
        return lastMovement;
    }
}