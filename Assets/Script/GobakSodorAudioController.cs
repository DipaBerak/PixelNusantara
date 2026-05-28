using UnityEngine;

public class GobakSodorAudioController : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip bgmClip;
    public AudioClip winClip;
    public AudioClip loseClip;

    void Awake()
    {
        // Pastikan BGM tidak auto play
        if (bgmSource != null)
            bgmSource.playOnAwake = false;
    }

    void Start()
    {
        bgmSource.Play();
    }

    public void PlayBGM()
    {
        if (bgmSource == null || bgmClip == null) return;

        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource == null) return;
        bgmSource.Stop();
    }

    public void PlayWin()
    {
        StopBGM();
        if (sfxSource != null && winClip != null)
            sfxSource.PlayOneShot(winClip);
    }

    public void PlayLose()
    {
        StopBGM();
        if (sfxSource != null && loseClip != null)
            sfxSource.PlayOneShot(loseClip);
    }
}
