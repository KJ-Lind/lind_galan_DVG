using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySounds : MonoBehaviour
{

  public AudioSource source;
  public AudioClip[] audioClip;

  private void Start()
  {

  }


  public void PlaySound(int clip)
    {
      source.PlayOneShot(audioClip[clip]);
    }

}
