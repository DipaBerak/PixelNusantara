using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenuController : MonoBehaviour
{
    
    public SceneFader fader;

    public void LoadGobakSodor()
    {
        fader.FadeToScene("GobakSodor_Game");
    }

    public void LoadPacuJalur()
    {
        fader.FadeToScene("PacuJalur");
    }

    public void BackToMainMenu()
    {
        fader.FadeToScene("MainMenu");
    }
     void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            BackToMainMenu();
        }
    }
}


   


