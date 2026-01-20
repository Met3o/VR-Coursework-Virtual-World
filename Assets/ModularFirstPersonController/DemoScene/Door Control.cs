using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator; // Animator component for door
    [SerializeField] private Image crosshair;
    [SerializeField] private string openAnimationName = "Open";
    [SerializeField] private string closeAnimationName = "Close";
    [SerializeField] private float interactDistance = 3.0f;

    [SerializeField] private AudioSource doorAudioSource; // AudioSource for door sounds
    [SerializeField] private AudioClip openSound; // Creak sound for opening
    [SerializeField] private AudioClip closeSound; // Slam sound for closing

    private bool isPlayerNearby = false;
    private bool isDoorOpen = false;

    private void Update()
    {
        // Toggle crosshair and door interaction when player is in range
        if (isPlayerNearby)
        {
            CrosshairChange(true);

            // Open or close the door on left mouse click
            if (Input.GetMouseButtonDown(0)) // Left mouse button
            {
                if (isDoorOpen)
                {
                    CloseDoor();
                }
                else
                {
                    OpenDoor();
                }
            }
        }
        else
        {
            CrosshairChange(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            CrosshairChange(false);
        }
    }

    private void OpenDoor()
    {
        if (doorAnimator != null)
        {
            doorAnimator.Play(openAnimationName);
            isDoorOpen = true;

            // Play open sound if available
            if (doorAudioSource != null && openSound != null)
            {
                doorAudioSource.PlayOneShot(openSound);
            }
        }
        else
        {
            Debug.LogWarning("Door Animator component is not assigned.");
        }
    }

    private void CloseDoor()
    {
        if (doorAnimator != null)
        {
            doorAnimator.Play(closeAnimationName);
            isDoorOpen = false;

            // Play close sound if available
            if (doorAudioSource != null && closeSound != null)
            {
                doorAudioSource.PlayOneShot(closeSound);
            }
        }
        else
        {
            Debug.LogWarning("Door Animator component is not assigned.");
        }
    }

    private void CrosshairChange(bool on)
    {
        if (crosshair != null)
        {
            crosshair.color = on ? Color.red : Color.white;
        }
        else
        {
            Debug.LogWarning("Crosshair Image component is not assigned!");
        }
    }
}
