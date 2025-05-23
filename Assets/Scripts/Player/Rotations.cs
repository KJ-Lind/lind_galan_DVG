using System.Threading;
//using UnityEditor.PackageManager;
using UnityEngine;

public class Rotations : MonoBehaviour
{
    public float smoothspeed = 5.0f;
    private RoutFollow rout;
    private Quaternion newRot;
    private Quaternion originalDir;


    private void Start()
    {
        rout = GetComponent<RoutFollow>();
        newRot = transform.rotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "ReturnToPath")
        {
            newRot = originalDir;
            rout.FollowPathRot = true;
        }
        else if (other.tag == "TriggerEnterZone1")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f, -180f, 0f);
        }
        else if (other.tag == "TriggerRight")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (other.tag == "MountainTurn")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f, -45f, 0f);
        }
        else if (other.tag == "AfterMountainTurn")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f,90f, 0f);
        }
        else if (other.tag == "LakeToMountain")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f, 180f, 0f);
        }
        else if (other.tag == "PassMountain")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (other.tag == "LookBack")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f, -90f, 0f);
        }
        else if (other.tag == "LookRight")
        {
            rout.FollowPathRot = false;
            originalDir = transform.rotation;
            newRot = Quaternion.Euler(0f, 90f, 0f);
        }

    }

    private void Update()
    {
        Quaternion currRot = transform.rotation;
        if (!rout.FollowPathRot)
        {
            transform.rotation = Quaternion.Lerp(currRot,newRot,smoothspeed * Time.deltaTime);
        }

    }

}    
    
