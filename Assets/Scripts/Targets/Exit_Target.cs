using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exit_Target : MonoBehaviour
{
  private void OnTriggerEnter(Collider other)
  {
    if (other.tag == "Bullet")
    {
      Debug.Log("QUIT GAME");
      Destroy(other.gameObject);
    }
  }
}
