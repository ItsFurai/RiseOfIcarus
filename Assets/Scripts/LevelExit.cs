using UnityEngine;

public class LevelExit : MonoBehaviour
{
    bool leaving;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag != "Player" || leaving) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player.hasGlide)
        {
            leaving = true;
            AudioManager.Play("sfx_victory");
            gameObject.AddComponent<FadeOut>();
        }
    }
}
