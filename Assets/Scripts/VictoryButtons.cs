using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class VictoryButtons : MonoBehaviour
{
    // Start is called before the first frame update
   public void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Update is called once per frame
    public void QuitButton()
    {
        Application.Quit();
    }
}
