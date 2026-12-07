using System.Collections;
using UnityEngine;

public class GildedSentinel : MonoBehaviour
{
    public int health = 3;
    public float walkSpeed = 1.2f;
    public float range = 5f;
    public float slamRange = 2f;
    public float turnTime = 1.2f;

    bool busy;
    bool dead;
    SpriteRenderer sr;
    Animator anim;
    Rigidbody2D rb;
    Transform player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<PlayerController>().transform;

        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), his);
        }
    }

    void Update()
    {
        if (dead || busy || player == null) return;

        float toPlayer = player.position.x - transform.position.x;
        float distance = Mathf.Abs(toPlayer);
        float above = player.position.y - transform.position.y;

        if (distance > range || above > 2.5f)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            anim.Play("SentinelIdle");
        }
        else if (!InFront(player.position))
        {
            StartCoroutine(TurnAround());
        }
        else if (distance < slamRange)
        {
            StartCoroutine(Slam());
        }
        else
        {
            float dir = -1;
            if (sr.flipX) dir = 1;
            rb.velocity = new Vector2(dir * walkSpeed, rb.velocity.y);
            anim.Play("SentinelWalk");
        }
    }

    bool InFront(Vector2 point)
    {
        return (point.x > transform.position.x) == sr.flipX;
    }

    IEnumerator TurnAround()
    {
        busy = true;
        rb.velocity = new Vector2(0, rb.velocity.y);
        anim.Play("SentinelIdle");
        yield return new WaitForSeconds(turnTime);
        sr.flipX = !sr.flipX;
        busy = false;
    }

    IEnumerator Slam()
    {
        busy = true;
        rb.velocity = new Vector2(0, rb.velocity.y);
        anim.Play("SentinelSlam", 0, 0f);
        yield return new WaitForSeconds(0.6f);

        AudioManager.Play("sfx_crash");
        if (player != null && InFront(player.position) &&
            Mathf.Abs(player.position.x - transform.position.x) < slamRange &&
            player.position.y - transform.position.y < 1.5f)
        {
            player.GetComponent<PlayerStats>().TakeDamage(1);
        }
        yield return new WaitForSeconds(0.6f);
        busy = false;
    }

    public void TakeHit(Vector2 hitFrom)
    {
        if (dead || InFront(hitFrom)) return;

        health -= 1;
        sr.color = Color.red;
        Invoke("StopFlash", 0.1f);

        if (health <= 0)
        {
            dead = true;
            StopAllCoroutines();
            rb.velocity = Vector2.zero;
            anim.Play("SentinelDeath");
            AudioManager.Play("sfx_enemy_defeated");
            Destroy(gameObject, 1.5f);
        }
    }

    void StopFlash()
    {
        sr.color = Color.white;
    }
}
