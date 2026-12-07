using UnityEngine;
using UnityEngine.SceneManagement;

public class CityGate : MonoBehaviour
{
    public Sprite openSprite;
    public float fadeTime = 1.5f;

    bool open;
    bool leaving;
    float fade;

    public void Open()
    {
        open = true;
        GetComponent<SpriteRenderer>().sprite = openSprite;
        AudioManager.Play("sfx_victory");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.musicSource.Stop();
            AudioManager.Instance.musicSource.PlayDelayed(3f);
        }
    }

    void Update()
    {
        if (!open) return;

        if (!leaving)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null && Mathf.Abs(player.transform.position.x - transform.position.x) < 0.5f)
            {
                leaving = true;
                player.enabled = false;
                player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                player.GetComponent<Animator>().SetFloat("Speed", 0);
            }
            return;
        }

        if (fade >= 1) return;
        fade += Time.deltaTime / fadeTime;
        if (fade >= 1)
        {
            int next = SceneManager.GetActiveScene().buildIndex + 1;
            if (next < SceneManager.sceneCountInBuildSettings) SceneManager.LoadScene(next);
        }
    }

    void OnGUI()
    {
        if (!leaving) return;
        GUI.color = new Color(0, 0, 0, fade);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
    }
}
