using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Credits_Target : MonoBehaviour
{
  public GameObject credits;
  public bool OpenClose = false;


  private void Update()
  {
    switch (OpenClose)
    {
      case true:
        credits.SetActive(true);
        break;
        
      case false:
        credits.SetActive(false);
        break;
    }
  }

  private void OnTriggerEnter(Collider other)
  {
    if(other.tag == "Bullet")
    {
      switch (OpenClose)
      {
        case true:
          OpenClose = false;

          break;
        
        case false:
          OpenClose = true;
          break;
      }
    
      Debug.Log("GO TO CREDITS");
      credits.SetActive(true);
      Destroy(other.gameObject);
    }
  }
}
