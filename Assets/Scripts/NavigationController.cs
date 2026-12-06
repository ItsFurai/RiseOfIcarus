using UnityEngine;
using UnityEngine.SceneManagement;

// Lab 8 (Exercise 24): on the Canvas of the title screen, called by the buttons
public class NavigationController : MonoBehaviour
{
    public void onClickStart()
    {
        SceneManager.LoadScene(1);   // first level in File > Build Settings
    }

    public void onClickQuit()
    {
        Application.Quit();          // only works in the built game, not in the editor
    }
}
