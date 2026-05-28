using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Audio")]
    public GobakSodorAudioController audioCtrl;

    [Header("Timer")]
    public float timeLimit = 30f;
    private float currentTime;
    private bool gameRunning = true;

    [Header("UI")]
    public TMP_Text timerText;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Animator")]
    public Animator winAnimator;
    public Animator loseAnimator;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        currentTime = timeLimit;

        if (audioCtrl != null)
            audioCtrl.PlayBGM();
    }

    void Update()
    {
        if (!gameRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            Lose();
        }

        if (timerText != null)
            timerText.text = "Time: " + Mathf.CeilToInt(currentTime);
    }

    public void Win()
    {
        if (!gameRunning) return;

        gameRunning = false;

        if (audioCtrl != null)
            audioCtrl.PlayWin();

        winPanel.SetActive(true);
        Time.timeScale = 0f;

        if (winAnimator != null)
            winAnimator.SetTrigger("Show");
    }

    public void Lose()
    {
        if (!gameRunning) return;

        gameRunning = false;

        if (audioCtrl != null)
            audioCtrl.PlayLose();

        losePanel.SetActive(true);
        Time.timeScale = 0f;

        if (loseAnimator != null)
            loseAnimator.SetTrigger("Show");
    }
}
