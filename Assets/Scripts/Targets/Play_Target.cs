using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Play_Target : MonoBehaviour
{
  private void OnTriggerEnter(Collider other)
  {
    if (other.tag == "Bullet")
    {
      Debug.Log("START GAME");
      SceneManager.LoadSceneAsync(1);
      Destroy(other.gameObject);
    }
  }
}
