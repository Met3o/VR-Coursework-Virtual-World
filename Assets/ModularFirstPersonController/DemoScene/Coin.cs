using System.Collections;
using UnityEngine;

public class EquipCoin : MonoBehaviour
{
    public Transform coinParent; // Parent for holding the coin
    private Rigidbody coinRb;
    private bool isHoldingCoin = false; // Track if coin is being held

    private Rigidbody playerRb;
    private bool playerIsStationary = false; // Track if player movement is restricted

    [SerializeField] private float throwForce = 500f; // Force for throwing the coin

    void Start()
    {
        coinRb = GetComponent<Rigidbody>();
        coinRb.isKinematic = true; // Coin starts in a stationary state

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
        if (isHoldingCoin)
        {
            // Drop the coin gently with the right mouse button
            if (Input.GetMouseButtonDown(1))
            {
                DropCoin();
            }
            // Throw the coin with 'Z'
            else if (Input.GetKeyDown(KeyCode.Z))
            {
                ThrowCoin();
            }
        }
    }

    private void OnMouseDown()
    {
        if (!isHoldingCoin)
        {
            Equip();
        }
    }

    void Equip()
    {
        coinRb.isKinematic = true;
        transform.position = coinParent.position;
        transform.rotation = coinParent.rotation;
        transform.SetParent(coinParent);

        // Restrict player movement while holding the coin
        if (playerRb != null)
        {
            playerRb.constraints = RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            playerIsStationary = true;
        }

        isHoldingCoin = true;
    }

    void DropCoin()
    {
        transform.SetParent(null);
        coinRb.isKinematic = false;

        if (playerRb != null)
        {
            // Re-enable player movement while keeping rotation unfrozen
            playerRb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            playerIsStationary = false;
        }

        isHoldingCoin = false;
    }

    void ThrowCoin()
    {
        transform.SetParent(null);
        coinRb.isKinematic = false;
        coinRb.AddForce(coinParent.forward * throwForce);

        if (playerRb != null)
        {
            playerRb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            playerIsStationary = false;
        }

        isHoldingCoin = false;
    }
}
