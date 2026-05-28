using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacuJalurAudioController : MonoBehaviour
{
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    public AudioClip winClip;
    public AudioClip loseClip;

    private bool finished = false;
    void Start()
    {
        bgmSource.Play();
    }



    public void PlayWin()
    {
        if (finished) return;
        finished = true;

        bgmSource.Stop();
        sfxSource.PlayOneShot(winClip);
    }

    public void PlayLose()
    {
        if (finished) return;
        finished = true;

        bgmSource.Stop();
        sfxSource.PlayOneShot(loseClip);
    }
}

