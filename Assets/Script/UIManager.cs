using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] public ScreenFader fader;

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void RetryWithFade()
    {
        Time.timeScale = 0f; // pastikan masih pause saat fade
        fader.FadeToScene(SceneManager.GetActiveScene().name);
    }

    public void HomeWithFade()
    {
        Time.timeScale = 0f;
        fader.FadeToScene("MainMenu");
    }
}
