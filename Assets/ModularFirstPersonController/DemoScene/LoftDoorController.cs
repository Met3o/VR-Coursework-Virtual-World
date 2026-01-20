using UnityEngine;

public class LoftDoorController : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator; // Reference to door Animator
    [SerializeField] private string openAnimationTrigger = "Open"; // Name of open trigger in the Animator
    [SerializeField] private AudioSource doorAudioSource; // Reference to AudioSource for door sound
    [SerializeField] private AudioClip doorCreakSound; // The creak sound to play when opening

    [SerializeField] private GameObject treasure; // Reference to the hidden treasure object
    private void Start()
    {
        // Ensure the treasure is hidden at the start
        if (treasure != null)
        {
            treasure.SetActive(false);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        KeyController key = other.GetComponent<KeyController>();

        // Check if the player is holding the key
        if (key != null && key.IsHeld())
        {
            OpenDoor();
            EnableTreasure();
        }
    }

    void OpenDoor()
    {
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(openAnimationTrigger);

            // Play the creaking sound if it's assigned
            if (doorAudioSource != null && doorCreakSound != null)
            {
                doorAudioSource.PlayOneShot(doorCreakSound);
            }
            else
            {
                Debug.LogWarning("Door creak sound or AudioSource not assigned!");
            }
        }
        else
        {
            Debug.LogWarning("Door Animator not assigned!");
        }
    }

    void EnableTreasure()
    {
        if (treasure != null)
        {
            treasure.SetActive(true); // Enable the treasure object when the door opens
        }
        else
        {
            Debug.LogWarning("Treasure object not assigned!");
        }
    }
}
