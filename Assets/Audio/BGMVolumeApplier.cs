using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMVolumeApplier : MonoBehaviour
{
    void Start()
    {
        AudioSource bgm = GetComponent<AudioSource>();
        bgm.volume = PlayerPrefs.GetFloat("BGM_VOLUME", 1f);
        bgm.Play();
    }
}

