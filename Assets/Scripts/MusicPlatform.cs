using UnityEngine;

public class MusicPlatform : MonoBehaviour
{
    public Sprite onSprite;
    public Sprite offSprite;
    public float onTime = 3f;
    public float offTime = 1.5f;
    public float startAt = 0f;
    public float hearRange = 5f;

    bool isOn = true;
    SpriteRenderer sr;
    Collider2D box;
    PlayerController player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        box = GetComponent<Collider2D>();
        player = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        float beat = (Time.timeSinceLevelLoad + startAt) % (onTime + offTime);
        bool shouldBeOn = beat < onTime;
        if (shouldBeOn == isOn) return;

        isOn = shouldBeOn;
        box.enabled = isOn;
        if (isOn)
        {
            sr.sprite = onSprite;
            sr.color = Color.white;
            if (player != null && Vector2.Distance(player.transform.position, transform.position) < hearRange)
            {
                AudioManager.Play("sfx_lyre_chord");
            }
        }
        else
        {
            sr.sprite = offSprite;
            sr.color = new Color(1, 1, 1, 0.4f);
        }
    }
}
