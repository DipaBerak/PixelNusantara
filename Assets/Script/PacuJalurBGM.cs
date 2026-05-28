using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacuJalurBGM : MonoBehaviour
{
    private AudioSource bgm;

    void Awake()
    {
        bgm = GetComponent<AudioSource>();
    }

    public void PauseBGM()
    {
        if (bgm.isPlaying)
            bgm.Pause();
    }

    public void ResumeBGM()
    {
        if (!bgm.isPlaying)
            bgm.UnPause();
    }
}

