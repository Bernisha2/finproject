using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    public string weaponName = "Gun";
    public GameObject pickupUI;
    public float uiDisplayTime = 2f;

    private bool isPickedUp = false;
    private Transform player;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (pickupUI != null)
        {
            pickupUI.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Weapon triggered by: " + other.gameObject.name);
        if (other.CompareTag("Player") && !isPickedUp)
        {
            Debug.Log("Picking up weapon!");
            PickUp(other.transform);
        }
    }

    void PickUp(Transform playerTransform)
    {
        isPickedUp = true;
        player = playerTransform;

        // Attach weapon to player (hidden)
        transform.SetParent(player);
        transform.localPosition = new Vector3(0.5f, 0, 0);

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        GetComponent<Collider2D>().enabled = false;

        ShowPickupMessage();

        Debug.Log(weaponName + " picked up!");
    }

    void ShowPickupMessage()
    {
        if (pickupUI != null)
        {
            pickupUI.SetActive(true);

            Text uiText = pickupUI.GetComponentInChildren<Text>();
            if (uiText != null)
            {
                uiText.text = "Equipped: " + weaponName;
            }

            Invoke("HidePickupMessage", uiDisplayTime);
        }
    }

    void HidePickupMessage()
    {
        if (pickupUI != null)
        {
            pickupUI.SetActive(false);
        }
    }

    public bool IsPickedUp()
    {
        return isPickedUp;
    }
}