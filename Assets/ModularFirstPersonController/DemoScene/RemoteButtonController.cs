using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RemoteButtonController : MonoBehaviour
{
    [SerializeField] private bool isRemoteOn;
    [SerializeField] private UnityEvent remoteOnEvent;
    [SerializeField] private UnityEvent remoteOffEvent;

    public void InteractRemoteButton()
    {
        // Toggle the remote state
        isRemoteOn = !isRemoteOn;

        // Invoke the appropriate event based on the new state
        if (isRemoteOn)
        {
            remoteOnEvent.Invoke();
        }
        else
        {
            remoteOffEvent.Invoke();
        }
    }
}
