using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform gunPoint;
    public float fireRate = 0.5f;
    public AudioClip shootSound;
    public float shootVolume = 1.0f;

    private PlayerMovement playerMovement;
    private Weapon equippedWeapon;
    private float nextFireTime = 0f;
    private AudioSource audioSource;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();

        if (gunPoint == null)
        {
            gunPoint = transform.Find("GunPoint");
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (equippedWeapon == null)
        {
            equippedWeapon = GetComponentInChildren<Weapon>();
        }
    }

    public void Shoot()
    {
        if (Time.time < nextFireTime) return;

        if (bulletPrefab == null || gunPoint == null)
            return;

        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound, shootVolume);
        }

        Vector2 shootDirection = playerMovement.GetLastMovement();

        GameObject bullet = Instantiate(bulletPrefab, gunPoint.position, Quaternion.identity);

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.SetDirection(shootDirection);
        }

        nextFireTime = Time.time + fireRate;
    }
}