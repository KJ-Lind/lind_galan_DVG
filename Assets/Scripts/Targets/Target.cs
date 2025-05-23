using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
  [SerializeField] float score = 20.0f;
  [SerializeField] PlayerStats plr;
  
  public bool isATutorial = false;
  public RoutFollow routFollow;

  private void Start()
  {
    plr = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
    routFollow = FindObjectOfType<RoutFollow>();

  }

  private void OnTriggerEnter(Collider other)
  {
    if(other.tag == "Bullet" && isATutorial == false)
    {
      plr.AddScore(score);
      Destroy(gameObject);
      Destroy(other.gameObject);
    }else if (other.tag == "Bullet" && isATutorial == true)
    {
      plr.AddScore(score);
      Destroy(gameObject);
      Destroy(other.gameObject);
      routFollow.speedModifier = 0.05f;
    }
  }

}
