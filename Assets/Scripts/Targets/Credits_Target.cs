using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Credits_Target : MonoBehaviour
{
  private void OnTriggerEnter(Collider other)
  {
    if(other.tag == "Bullet")
    {
      Debug.Log("GO TO CREDITS");
      Destroy(other.gameObject);
    }
  }
}
