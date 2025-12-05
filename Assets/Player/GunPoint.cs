using UnityEngine;

public class GunPoint : MonoBehaviour
{
    public Transform player;
    public float barrelDistance = 0.5f; 

    private PlayerMovement playerMovement;

    void Start()
    {
        if (player == null)
        {
        player = transform.parent;
        }

        playerMovement = player.GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (playerMovement != null)
        {
          
        Vector2 facing = playerMovement.GetLastMovement();
        if (facing.magnitude > 0)
            {
            Vector3 offset = new Vector3(facing.x, facing.y, 0) * barrelDistance;
                transform.localPosition = offset;
         }
        }
    }

        public Vector3 GetBarrelPosition()
    {
     return transform.position;
    }
}
