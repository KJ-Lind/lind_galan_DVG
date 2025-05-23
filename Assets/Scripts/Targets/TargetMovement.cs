using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetMovement : MonoBehaviour
{
        public GameObject Pivot1;
        public GameObject Pivot2;
    
        public float speed;
    
        public bool movingRight = true;
        public bool movingLeft = false;
    
        void Update()
        {
            if (movingRight)
            {
                transform.position = Vector3.MoveTowards(transform.position, Pivot1.transform.position, speed * Time.deltaTime);
            }
            
            if (movingLeft)
            {
                transform.position = Vector3.MoveTowards(transform.position, Pivot2.transform.position, speed * Time.deltaTime);
            }
        }
        
        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Pivot1"))
            {
                movingRight = false;
                movingLeft = true;
            }
    
            if (other.gameObject.CompareTag("Pivot2"))
            {
                movingLeft = false;
                movingRight = true;
            }
        }   
}
