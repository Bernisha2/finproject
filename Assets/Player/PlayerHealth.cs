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
    private Vector3 healthBarScale;
    private bool isDead = false;
    private AudioSource audioSource;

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
        healthBarFill.localScale = new Vector3(healthPercent * healthBarScale.x, healthBarScale.y, healthBarScale.z);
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

        // Show game over screen after death animation
        Invoke("ShowGameOverScreen", 2f);
    }

    void ShowGameOverScreen()
    {
        FindFirstObjectByType<GameOverManager>().ShowGameOver();
    }
}