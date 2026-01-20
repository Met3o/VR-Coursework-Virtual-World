using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySwitchAnim : MonoBehaviour
{
    [SerializeField] private Animator mySwitch = null;
    [SerializeField] private string switchOn = "SwitchToOn";
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")){
            mySwitch.Play(switchOn, 0, 0.0f);
        }
    }
}
