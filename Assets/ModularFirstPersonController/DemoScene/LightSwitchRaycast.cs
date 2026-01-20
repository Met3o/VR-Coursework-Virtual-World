using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LightSwitchRaycast : MonoBehaviour
{
    [SerializeField] private int rayLength = 5;
    private LightSwitchController interactiveObj;
    [SerializeField] private Image crosshair;

    // New serialized field to specify the tag of the remote
    [SerializeField] private string remoteTag = "Remote";

    private void Update()
    {
        Vector3 fwd = transform.TransformDirection(Vector3.forward);

        // Cast a ray forward from the player's position
        if (Physics.Raycast(transform.position, fwd, out RaycastHit hit, rayLength))
        {
            // Check if the hit object has the LightSwitchController script or is the remote
            var raycastObj = hit.collider.gameObject.GetComponent<LightSwitchController>();
            if (raycastObj != null)
            {
                interactiveObj = raycastObj;
                CrosshairChange(true); // Change crosshair when hitting a LightSwitchController object
            }
            else if (hit.collider.CompareTag(remoteTag)) // Check for the remote tag
            {
                CrosshairChange(true); // Change crosshair when hitting the remote
            }
            else
            {
                ClearInteraction(); // Clear interaction if hit object isn't interactive
            }

            // Interaction input logic with the detected object
            if (interactiveObj != null && Input.GetKeyDown(KeyCode.Mouse0))
            {
                interactiveObj.InteractSwitch();
            }
        }
        else
        {
            ClearInteraction(); // Clear interaction if no raycast hit
        }
    }

    private void ClearInteraction()
    {
        CrosshairChange(false); // Reset crosshair
        interactiveObj = null;
    }

    void CrosshairChange(bool on)
    {
        if (crosshair != null)
        {
            crosshair.color = on ? Color.red : Color.white;
        }
        else
        {
            Debug.LogWarning("Crosshair Image component not assigned!");
        }
    }
}
