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
        lastMovement = new Vector2(0, -1);
        playerShoot = GetComponent<PlayerShoot>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        movement = new Vector2(horizontal, vertical);

        if (movement.magnitude > 0)
        {
            lastMovement = movement.normalized;
        }

        anim.SetFloat("moveX", lastMovement.x);
        anim.SetFloat("MoveY", lastMovement.y);
        anim.SetFloat("speed", movement.magnitude);

        bool isWalking = movement.magnitude > 0;
        anim.SetBool("isWalking", isWalking);


        if (currentWeapon == null)
        {
            currentWeapon = GetComponentInChildren<Weapon>();
        }
        
        if (Input.GetKeyDown(KeyCode.Space) && currentWeapon != null && !isAttacking)
        {
            PlayAttackAnimation();
        }
    }

    void PlayAttackAnimation()
    {
        isAttacking = true;

        anim.SetFloat("moveX", lastMovement.x);
        anim.SetFloat("MoveY", lastMovement.y);


        anim.SetBool("isAttack", true);

       
        Invoke("PerformShoot", 0.2f); 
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

    public Vector2 GetLastMovement()
    {
        return lastMovement;
    }
}
