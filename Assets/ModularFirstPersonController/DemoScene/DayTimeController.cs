using UnityEngine;

public class SkyLampController : MonoBehaviour
{
    [SerializeField] private float rotationAmount = 36f; // Amount to rotate the lamp forwards on the X-axis
    [SerializeField] private float rotationAmountReversed = -36f; // Amount to rotate the lamp backwards on the X-axis

    void Update()
    {
        // Check if the 'C' key is pressed
        if (Input.GetKeyDown(KeyCode.C))
        {
            RotateSkyLamp();
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            RotateSkyLampBackwards();
        }
    }

    void RotateSkyLamp()
    {
        // Rotate the lamp by the specified amount on the X axis
        transform.Rotate(rotationAmount, 0, 0);
    }
    void RotateSkyLampBackwards()
    {
        // Rotate the lamp by the specified amount on the X axis
        transform.Rotate(rotationAmountReversed, 0, 0);
    }
}