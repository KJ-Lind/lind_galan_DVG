using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Play_Target : MonoBehaviour
{
  private void OnTriggerEnter(Collider other)
  {
    if (other.tag == "Bullet")
    {
      Debug.Log("START GAME");
      Destroy(other.gameObject);
    }
  }
}
