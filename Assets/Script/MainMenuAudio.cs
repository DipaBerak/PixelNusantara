using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuAudio : MonoBehaviour
{
   private AudioSource audioSource;

   void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
    }
}
