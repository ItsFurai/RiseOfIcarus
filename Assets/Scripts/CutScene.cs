using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CutScene : MonoBehaviour
{
    public Image picture;
    public Sprite[] pictures;
    public float pictureTime = 4f;

    int current;
    float timer;

    void Start()
    {
        picture.sprite = pictures[0];
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            NextScene();
        }
        else if (Input.GetKeyDown(KeyCode.Space) || timer >= pictureTime)
        {
            timer = 0;
            current += 1;
            if (current < pictures.Length) picture.sprite = pictures[current];
            else NextScene();
        }
    }

    void NextScene()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings) next = 0;
        SceneManager.LoadScene(next);
    }
}
