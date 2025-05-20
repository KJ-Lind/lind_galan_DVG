using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySounds : MonoBehaviour
{

  public AudioSource source;
  public AudioClip[] audioClip;

  private void Start()
  {
    PlaySound(0);
  }


  public void PlaySound(int clip)
    {
      source.PlayOneShot(audioClip[clip]);
    }

}
