using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
  [SerializeField] float movSpeed_;
  [SerializeField] float score_;


  public void AddScore(float score)
  {
    score_ += score;
  }

  public void AddSpeed(float mul)
  {
    movSpeed_ *= mul;
  }

  public float Score()
  {
    return score_;
  }

  public float Speed()
  {
    return movSpeed_;
  }
}
