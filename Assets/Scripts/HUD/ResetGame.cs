using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetGame : MonoBehaviour
{
    void Start()
    {
        SceneManager.LoadSceneAsync(1);
    }
    
}
