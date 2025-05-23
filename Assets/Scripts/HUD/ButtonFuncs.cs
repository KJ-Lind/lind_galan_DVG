using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonFuncs : MonoBehaviour
{
    public Text score;

    public PlayerStats playerStats;

    private void Update()
    {
        score.text = "" + playerStats.Score();
    }

    public void ToMainMenu()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void RestartGame()
    {
        SceneManager.LoadSceneAsync(2);
    }
}