using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateAnimations : MonoBehaviour
{
    [SerializeField] private Animator myAnimationController;

    private void OnTriggerEnter(Collider other)
    { 
        if(other.CompareTag("TriggerEnterZone1"))
        {
            myAnimationController.SetBool("LookLeft", true);
        }

        if (other.CompareTag("TriggerLeaveZone1"))
        {
            myAnimationController.SetBool("LeftToDefault", true);
            myAnimationController.SetBool("BackToNothing", true);
            myAnimationController.SetBool("LookLeft", false);
        }

        if (other.CompareTag("TriggerRight"))
        {
            myAnimationController.SetBool("LookRight", true);
        }

        if (other.CompareTag("TriggerRightToDefault"))
        {
            myAnimationController.SetBool("RightToDefault", true);
            myAnimationController.SetBool("BackToNothing", true);
            myAnimationController.SetBool("LookRight", false);
        }
    }
}
