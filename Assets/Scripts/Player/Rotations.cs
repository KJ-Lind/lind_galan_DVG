using UnityEngine;

public class Rotations : MonoBehaviour
{
    public bool turn = false;
    public float smoothspeed = 50.0f;
    private void Update()
    {
        Quaternion currRot = transform.rotation;
        Quaternion newRot = Quaternion.Euler(0f,-180f,0f);

        if (turn)
        {
            transform.rotation = Quaternion.Lerp(currRot,newRot,smoothspeed * Time.deltaTime);
        }
    }

}    
    
