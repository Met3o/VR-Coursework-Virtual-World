using System.Collections;
using UnityEngine;

public class EquipCushion : MonoBehaviour
{
    public Transform cushionParent; // Parent for holding the cushion
    private Rigidbody cushionRb;
    private bool isHoldingCushion = false; // Track if cushion is being held

    private Rigidbody playerRb;
    private bool playerIsStationary = false; // Track if player movement is restricted

    [SerializeField] private float throwForce = 500f; // Force for throwing the cushion

    void Start()
    {
        cushionRb = GetComponent<Rigidbody>();
        cushionRb.isKinematic = true; // Cushion starts in a stationary state

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody>();
        }
        else
        {
            Debug.LogError("Player GameObject not found!");
        }
    }

    void Update()
    {
        if (isHoldingCushion)
        {
            // Drop the cushion gently with the right mouse button
            if (Input.GetMouseButtonDown(1))
            {
                DropCushion();
            }
            // Throw the cushion with 'Z'
            else if (Input.GetKeyDown(KeyCode.Z))
            {
                ThrowCushion();
            }
        }
    }

    private void OnMouseDown()
    {
        if (!isHoldingCushion)
        {
            Equip();
        }
    }

    void Equip()
    {
        cushionRb.isKinematic = true;
        transform.position = cushionParent.position;
        transform.rotation = cushionParent.rotation;
        transform.SetParent(cushionParent);

        // Restrict player movement while holding the cushion
        if (playerRb != null)
        {
            playerRb.constraints = RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            playerIsStationary = true;
        }

        isHoldingCushion = true;
    }

    void DropCushion()
    {
        transform.SetParent(null);
        cushionRb.isKinematic = false;

        if (playerRb != null)
        {
            // Re-enable player movement while keeping rotation unfrozen
            playerRb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            playerIsStationary = false;
        }

        isHoldingCushion = false;
    }

    void ThrowCushion()
    {
        transform.SetParent(null);
        cushionRb.isKinematic = false;
        cushionRb.AddForce(cushionParent.forward * throwForce);

        if (playerRb != null)
        {
            playerRb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            playerIsStationary = false;
        }

        isHoldingCushion = false;
    }
}
