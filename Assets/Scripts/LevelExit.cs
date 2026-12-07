using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public bool needsDoubleJump;
    public bool needsWindSlash;
    bool leaving;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag != "Player" || leaving) return;

        PlayerController player = other.GetComponent<PlayerController>();
        bool ready = player.hasGlide;
        if (needsDoubleJump) ready = player.hasDoubleJump;
        if (needsWindSlash) ready = player.hasWindSlash;
        if (ready)
        {
            leaving = true;
            AudioManager.Play("sfx_victory");
            gameObject.AddComponent<FadeOut>();
        }
    }
}
