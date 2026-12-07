using System.Collections;
using UnityEngine;

public class EmberHarpy : MonoBehaviour
{
    public float range = 6f;
    public float diveSpeed = 7f;
    public float flyBackSpeed = 4f;
    public float restTime = 2f;

    bool diving;
    bool dead;
    float nextDive;
    Vector2 home;
    SpriteRenderer sr;
    Animator anim;
    Collider2D box;
    PlayerController player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        box = GetComponent<Collider2D>();
        player = FindObjectOfType<PlayerController>();
        home = transform.position;
        nextDive = Time.time + 1;

        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(box, his);
        }
    }

    void Update()
    {
        if (dead || player == null) return;

        if (box.bounds.Intersects(player.GetComponent<Collider2D>().bounds))
        {
            player.GetComponent<PlayerStats>().TakeDamage(1);
        }

        if (diving) return;

        sr.flipX = player.transform.position.x > transform.position.x;
        float distance = Vector2.Distance(player.transform.position, transform.position);
        if (distance > range)
        {
            nextDive = Time.time + 1;
        }
        else if (Time.time >= nextDive)
        {
            StartCoroutine(Dive());
        }
    }

    IEnumerator Dive()
    {
        diving = true;
        anim.Play("HarpyDive");
        yield return new WaitForSeconds(0.4f);
        if (player != null)
        {
            yield return FlyTo(player.transform.position + Vector3.up * 0.7f, diveSpeed);
        }
        anim.Play("HarpyHover");
        yield return FlyTo(home, flyBackSpeed);
        nextDive = Time.time + restTime;
        diving = false;
    }

    IEnumerator FlyTo(Vector2 target, float speed)
    {
        while ((Vector2)transform.position != target)
        {
            transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
            yield return null;
        }
    }

    public void TakeHit()
    {
        if (dead) return;
        dead = true;
        StopAllCoroutines();
        anim.Play("HarpyDeath");
        AudioManager.Play("sfx_enemy_defeated");
        Destroy(gameObject, 0.6f);
    }
}
