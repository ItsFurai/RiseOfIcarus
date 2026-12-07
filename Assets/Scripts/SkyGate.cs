using UnityEngine;

public class SkyGate : MonoBehaviour
{
    public Sprite openSprite;
    bool open;

    public void Open()
    {
        open = true;
        GetComponent<SpriteRenderer>().sprite = openSprite;
        AudioManager.Play("sfx_victory");
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player" && open)
        {
            open = false;
            gameObject.AddComponent<FadeOut>();
        }
    }
}
