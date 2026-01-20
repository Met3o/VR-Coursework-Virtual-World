using UnityEngine;
using UnityEngine.tvOS;
using UnityEngine.UI;

public class PickUpRemote : MonoBehaviour
{
    public GameObject Remote;
    public Transform RemoteParent;
    private bool isHoldingRemote = false; // Flag to track if remote is being held

    private Collider playerCollider;
    private Rigidbody playerRigidbody;

    public Transform playerTransform;
    [SerializeField] private Image crosshair;
    private bool isRemoteDetected = false;

    void Start()
    {
        Remote.GetComponent<Rigidbody>().isKinematic = true;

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

    void Update()
    {
        // Only allow dropping if holding the remote
        if (isHoldingRemote && Input.GetMouseButtonDown(1)) // Right mouse button to drop
        {
            Debug.Log("Dropping the remote.");
            Drop();
        }
    }

    void Drop()
    {
        Debug.Log("Dropped the remote.");
        Remote.transform.position = playerTransform.position + playerTransform.forward * 0.5f;

        RemoteParent.DetachChildren();
        Remote.GetComponent<Rigidbody>().isKinematic = false;
        Remote.GetComponent<MeshCollider>().enabled = true;

        if (playerCollider != null) playerCollider.enabled = true;
        if (playerRigidbody != null) playerRigidbody.constraints = RigidbodyConstraints.None;

        isHoldingRemote = false;
    }

    void Equip()
    {
        Debug.Log("Equipping the remote.");
        Remote.GetComponent<Rigidbody>().isKinematic = true;

        Remote.transform.position = new Vector3(RemoteParent.position.x, RemoteParent.position.y - 0.1f,RemoteParent.position.z + 0.2f);
        //Remote.transform.position = RemoteParent.position;
        Remote.transform.localScale = new Vector3(100f, 100f, 100f);
        Remote.transform.rotation = Quaternion.Euler(playerTransform.eulerAngles.x + 300f, playerTransform.eulerAngles.y, playerTransform.eulerAngles.z);
        Remote.transform.SetParent(RemoteParent);

        //if (playerCollider != null) playerCollider.enabled = false;
        if (playerRigidbody != null) playerRigidbody.constraints = RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotation;

        isHoldingRemote = true;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerCollider = other.GetComponent<Collider>();
            playerRigidbody = other.GetComponent<Rigidbody>();

            if (Input.GetMouseButtonDown(0) && !isHoldingRemote) Equip();
        }
    }
}
