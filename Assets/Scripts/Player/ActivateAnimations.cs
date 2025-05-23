using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateAnimations : MonoBehaviour
{
    [SerializeField] private Animator myAnimationController;

    public RoutFollow routFollow;

    public GameObject HUD;
    public GameObject FinalScore;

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
            myAnimationController.SetBool("LookRight", false);
        }
        
        if (other.CompareTag("FirstTurn"))
        {
            myAnimationController.SetBool("LeftToDefault", false);
            myAnimationController.SetBool("BackToNothing", false);
            myAnimationController.SetBool("FirstTurn", true);
        }
        
        if (other.CompareTag("SecondTurn"))
        {
            myAnimationController.SetBool("FirstTurn", false);
            myAnimationController.SetBool("RightToDefault", false);
            myAnimationController.SetBool("SecondTurn", true);
        }
        
        if (other.CompareTag("MountainTurn"))
        {
            myAnimationController.SetBool("MountainTurn", true);
            myAnimationController.SetBool("SecondTurn", false);
        }
        
        if (other.CompareTag("AfterMountainTurn"))
        {
            myAnimationController.SetBool("AfterMountainTurn", true);
            myAnimationController.SetBool("MountainTurn", false);
        }
        
        if (other.CompareTag("LakeToMountain"))
        {
            myAnimationController.SetBool("LakeToMountain", true);
            myAnimationController.SetBool("AfterMountainTurn", false);
        }
        
        // TUTORIAL 
        
        if (other.CompareTag("TutorialTrigger1"))
        {
            routFollow.speedModifier = 0.0f;
            other.gameObject.SetActive(false);
        }
        
        if (other.CompareTag("TutorialTrigger2"))
        {
            routFollow.speedModifier = 0.0f;
            other.gameObject.SetActive(false); 
        }
        
        if (other.CompareTag("EndGame"))
        {
            routFollow.speedModifier = 0.0f;
            HUD.SetActive(false);
            FinalScore.SetActive(true);
        }
    }
}
