using System.Collections;
using UnityEngine;

public class FadingCloud : MonoBehaviour
{
    public Sprite solidSprite;
    public Sprite fadingSprite;
    public Sprite almostGoneSprite;
    public float stepTime = 0.7f;
    public float comeBackTime = 3f;

    bool fading;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = solidSprite;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player" && !fading)
        {
            StartCoroutine(Fade());
        }
    }

    IEnumerator Fade()
    {
        fading = true;
        sr.sprite = fadingSprite;
        yield return new WaitForSeconds(stepTime);
        sr.sprite = almostGoneSprite;
        yield return new WaitForSeconds(stepTime);
        sr.enabled = false;
        GetComponent<Collider2D>().enabled = false;

        yield return new WaitForSeconds(comeBackTime);
        sr.sprite = solidSprite;
        sr.enabled = true;
        GetComponent<Collider2D>().enabled = true;
        fading = false;
    }
}
