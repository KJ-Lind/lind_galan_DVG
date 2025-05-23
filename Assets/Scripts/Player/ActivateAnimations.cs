using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateAnimations : MonoBehaviour
{
    [SerializeField] private Animator myAnimationController;

    public RoutFollow routFollow;

    public GameObject HUD;
    public GameObject FinalScore;
    
    public GameObject tutscreen1;
    public GameObject tutscreen2;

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
            tutscreen1.SetActive(true);
            other.gameObject.SetActive(false);
        }
        
        if (other.CompareTag("TutorialTrigger2"))
        {
            routFollow.speedModifier = 0.0f;
            tutscreen2.SetActive(true);
            other.gameObject.SetActive(false); 
        }
        
        if (other.CompareTag("CloseTuto1"))
        {
            tutscreen1.SetActive(false);
        }
        
        if (other.CompareTag("CloseTuto2"))
        {
            tutscreen2.SetActive(false);
        }
        
        if (other.CompareTag("EndGame"))
        {
            routFollow.speedModifier = 0.0f;
            HUD.SetActive(false);
            FinalScore.SetActive(true);
        }
    }
}
