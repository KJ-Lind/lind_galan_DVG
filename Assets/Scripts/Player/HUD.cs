using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
  [SerializeField] PlayerStats playerStats;
  [SerializeField] Text score;

    // Start is called before the first frame update
    void Start()
    {
      playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
    }

    // Update is called once per frame
    void Update()
    {
      int plscore = (int)playerStats.Score();
      score.text = "" + plscore;
    }
}
