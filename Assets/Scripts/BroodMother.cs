using System.Collections;
using UnityEngine;

public class BroodMother : MonoBehaviour
{
    public int health = 6;
    public float range = 8f;
    public float lungeDistance = 3.5f;
    public float lungeSpeed = 10f;
    public float headDownTime = 1.5f;
    public Sprite idleSprite;
    public Sprite rearSprite;
    public Sprite lungeSprite;
    public Sprite headDownSprite;
    public Sprite defeatedSprite;
    public Collider2D body;
    public Collider2D bite;

    bool fighting;
    bool busy;
    bool lunging;
    bool canBeHit;
    bool dead;
    Vector3 home;
    SpriteRenderer sr;
    PlayerController player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        player = FindObjectOfType<PlayerController>();
        home = transform.position;

        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), his);
        }
    }

    void Update()
    {
        if (dead || player == null) return;

        Bounds icarus = player.GetComponent<Collider2D>().bounds;
        if (body.bounds.Intersects(icarus) || (lunging && bite.bounds.Intersects(icarus)))
        {
            player.GetComponent<PlayerStats>().TakeDamage(1);
        }

        float distance = Mathf.Abs(player.transform.position.x - home.x);
        bool near = distance < range && player.transform.position.y < home.y + 2.5f;

        if (near && !fighting)
        {
            fighting = true;
            AudioManager.BossFight(true);
        }
        if (fighting && distance > range + 4)
        {
            fighting = false;
            AudioManager.BossFight(false);
        }

        if (near && !busy) StartCoroutine(Lunge());
    }

    IEnumerator Lunge()
    {
        busy = true;
        sr.sprite = rearSprite;
        yield return new WaitForSeconds(0.7f);

        sr.sprite = lungeSprite;
        lunging = true;
        AudioManager.Play("sfx_dash");
        yield return MoveTo(home + Vector3.left * lungeDistance);
        sr.sprite = headDownSprite;
        yield return new WaitForSeconds(0.1f);
        lunging = false;

        canBeHit = true;
        yield return new WaitForSeconds(headDownTime);
        canBeHit = false;

        sr.sprite = idleSprite;
        yield return MoveTo(home);
        yield return new WaitForSeconds(0.8f);
        busy = false;
    }

    IEnumerator MoveTo(Vector3 target)
    {
        while (transform.position != target)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, lungeSpeed * Time.deltaTime);
            yield return null;
        }
    }

    public void TakeHit()
    {
        if (!canBeHit || dead) return;

        health -= 1;
        sr.color = Color.red;
        Invoke("StopFlash", 0.1f);

        if (health <= 0)
        {
            dead = true;
            StopAllCoroutines();
            sr.sprite = defeatedSprite;
            if (fighting) AudioManager.BossFight(false);
            AudioManager.Play("sfx_enemy_defeated");
        }
    }

    void StopFlash()
    {
        sr.color = Color.white;
    }
}
