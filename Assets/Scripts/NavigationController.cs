using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationController : MonoBehaviour
{
    public void onClickStart()
    {
        SceneManager.LoadScene(1);
    }

    public void onClickQuit()
    {
        Application.Quit();
    }
}
