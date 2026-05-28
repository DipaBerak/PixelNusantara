using UnityEngine;

public class GameManagerPacu : MonoBehaviour
{
    public static GameManagerPacu Instance;

    public PacuJalurAudioController audioCtrl;

    public GameObject winPanel;
    public GameObject losePanel;

    private bool raceEnded = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Win()
    {
        if (raceEnded) return;
        raceEnded = true;

        audioCtrl.PlayWin();   // 🔥 AUDIO DULU
        Time.timeScale = 0f;

        winPanel.SetActive(true);
    }

    public void Lose()
    {
        if (raceEnded) return;
        raceEnded = true;

        audioCtrl.PlayLose();  // 🔥 AUDIO DULU
        Time.timeScale = 0f;

        losePanel.SetActive(true);
    }
}
