using UnityEngine;

public class KeyController : MonoBehaviour
{
    private Rigidbody keyRb;
    private Collider keyCollider;
    private bool isHeld = false;

    public Transform keyHolder; // Where the key should be held by the player
    public Vector3 rotationOffset; // Rotation offset to adjust the key's orientation

    public Transform playerTransform;
    private void Start()
    {
        keyRb = GetComponent<Rigidbody>();
        keyCollider = GetComponent<Collider>();
        GameObject player = GameObject.FindGameObjectWithTag("CrosshairStamina");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            //Debug.LogError("Player GameObject not found! Ensure it has the 'Player' tag.");
        }
    }

    private void Update()
    {
        if (isHeld)
        {
            if (Input.GetMouseButtonDown(1)) // Drop with right mouse button
            {
                DropKey();
            }
        }
    }

    private void OnMouseDown()
    {
        if (!isHeld)
        {
            PickupKey();
        }
    }

    void PickupKey()
    {
        isHeld = true;
        keyCollider.enabled = false; // Disable hitbox when held
        keyRb.isKinematic = true;

        // Move key to the keyHolder position
        transform.position = keyHolder.position;
        //transform.rotation = keyHolder.rotation;

        // Rotate the key based on the player's position (adjust X, Y, Z individually)
        transform.rotation = Quaternion.Euler(playerTransform.eulerAngles.x + rotationOffset.x, playerTransform.eulerAngles.y + rotationOffset.y, playerTransform.eulerAngles.z + rotationOffset.z);

        transform.SetParent(keyHolder);
    }

    void DropKey()
    {
        isHeld = false;
        keyCollider.enabled = true; // Enable hitbox when dropped
        keyRb.isKinematic = false;
        transform.SetParent(null);
    }

    public bool IsHeld()
    {
        return isHeld;
    }
}

//         transform.rotation = Quaternion.Euler(playerTransform.eulerAngles.x - rotationOffset.x, playerTransform.eulerAngles.y - rotationOffset.y, playerTransform.eulerAngles.z - rotationOffset.z);
