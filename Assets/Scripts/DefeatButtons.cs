using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DefeatButtons : MonoBehaviour
{
    // Start is called before the first frame update
   public void RetryButton()
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitButton()
    {
        Application.Quit();
    }

}
