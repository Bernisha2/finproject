using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public Transform healthBarFill;
    public Animator anim;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    public Vector3 healthBarScale;
    public bool isDead = false;
    public AudioSource audioSource;

    void Start()
    {
        currentHealth = maxHealth;
        healthBarScale = healthBarFill.localScale;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (hurtSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        float healthPercent = (float)currentHealth / (float)maxHealth;
        healthBarFill.localScale = new Vector3(healthPercent * healthBarScale.x, healthBarScale.y);
    }

    void Die()
    {
        isDead = true;

        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        anim.SetTrigger("Die");
        GetComponent<PlayerMovement>().enabled = false;

        Invoke("ShowGameOverScreen", 2f);
    }

    void ShowGameOverScreen()
    {
        FindFirstObjectByType<GameOverManager>().ShowGameOver();
    }
}
