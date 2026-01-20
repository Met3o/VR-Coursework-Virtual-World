using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RemoteButtonRaycast : MonoBehaviour
{
    [SerializeField] private int rayLength = 5;
    [SerializeField] private Image crosshair;

    private RemoteButtonController interactiveRemote;

    private void Update()
    {
        Vector3 fwd = transform.TransformDirection(Vector3.forward);

        // Cast a ray forward from the player's position
        if (Physics.Raycast(transform.position, fwd, out RaycastHit hit, rayLength))
        {
            // Check if the hit object has the "RemoteButton" tag
            if (hit.collider.CompareTag("RemoteButton"))
            {
                interactiveRemote = hit.collider.gameObject.GetComponent<RemoteButtonController>();
                // Debug.Log("Raycast hit the RemoteButton");
                if (interactiveRemote != null)
                {
                    CrosshairChange(true); // Change crosshair when hitting the remote button

                    // Trigger interaction if the player presses the left mouse button
                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Debug.Log("Interacting with remote button!"); // Debug message for confirmation
                        interactiveRemote.InteractRemoteButton();
                    }
                }
            }
            else
            {
                ClearInteraction(); // Clear interaction if hit object isn't the remote button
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
        interactiveRemote = null;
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
