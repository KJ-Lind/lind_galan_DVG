using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
  [SerializeField] float score = 20.0f;
  [SerializeField] PlayerStats plr;

  private void Start()
  {
    plr = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
  }

  private void OnTriggerEnter(Collider other)
  {
    if(other.tag == "Bullet")
    {
      plr.AddScore(score);
      Destroy(gameObject);
      Destroy(other.gameObject);
    }
  }

}
