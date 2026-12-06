using UnityEngine;
using UnityEngine.SceneManagement;

// The castle at the end of the level. Helion's defeat opens it,
// then walking into the doorway fades to black and loads the next scene.
public class CityGate : MonoBehaviour
{
    public Sprite openSprite;       // prop_city_gate_open
    public float fadeTime = 1.5f;   // seconds to go fully black

    bool open;
    bool leaving;
    float fade;                     // 0 = clear, 1 = black

    // called by HelionBoss when he is defeated
    public void Open()
    {
        open = true;
        GetComponent<SpriteRenderer>().sprite = openSprite;
        AudioManager.Play("sfx_victory");

        // quiet while the victory note plays, then the level music comes back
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
            // Icarus is in the doorway: stop him and start the fade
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
            // next scene in File > Build Settings
            int next = SceneManager.GetActiveScene().buildIndex + 1;
            if (next < SceneManager.sceneCountInBuildSettings) SceneManager.LoadScene(next);
            else Debug.Log("Level finished! Add the next level in File > Build Settings.");
        }
    }

    // draws the black screen on top of everything
    void OnGUI()
    {
        if (!leaving) return;
        GUI.color = new Color(0, 0, 0, fade);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
    }
}
