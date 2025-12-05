using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    public string weaponName = "Gun";
    public GameObject pickupUI;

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
        if (other.CompareTag("Player") && !isPickedUp)
    {
      PickUp(other.transform);
    }
    }

    void PickUp(Transform playerTransform)
    {
        isPickedUp = true;
        player = playerTransform;
        
    transform.SetParent(player);
        transform.localPosition = new Vector3(0.5f, 0, 0);

        if (spriteRenderer != null)
        {
        spriteRenderer.enabled = false;
        }

    GetComponent<Collider2D>().enabled = false;

        ShowPickupMessage();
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

            Invoke("HidePickupMessage", 2f);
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
