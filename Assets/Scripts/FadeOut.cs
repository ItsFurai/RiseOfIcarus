using UnityEngine;
using UnityEngine.SceneManagement;

// Fades to black, then loads the next scene in File > Build Settings.
// Does nothing if there is no next scene.
public class FadeOut : MonoBehaviour
{
    public float fadeTime = 1.5f;
    float fade;
    int next;

    void Start()
    {
        next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next == 0 || next >= SceneManager.sceneCountInBuildSettings) enabled = false;
    }

    void Update()
    {
        if (fade >= 1) return;
        fade += Time.deltaTime / fadeTime;
        if (fade >= 1) SceneManager.LoadScene(next);
    }

    void OnGUI()
    {
        GUI.color = new Color(0, 0, 0, fade);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
    }
}
