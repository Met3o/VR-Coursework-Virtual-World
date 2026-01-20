using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LightSwitchController : MonoBehaviour
{
    [SerializeField] private bool isLightOn;
    [SerializeField] private UnityEvent lightOnEvent;
    [SerializeField] private UnityEvent lightOffEvent;

    public void InteractSwitch()
    {
        // Toggle the light state
        isLightOn = !isLightOn;

        // Invoke the appropriate event based on the new state
        if (isLightOn)
        {
            lightOnEvent.Invoke();
        }
        else
        {
            lightOffEvent.Invoke();
        }
    }
}
