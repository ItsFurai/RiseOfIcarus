using UnityEngine;

public class HelionBoss : MonoBehaviour
{
    public int health = 5;
    public float wakeUpRange = 12f;
    public float freezeTime = 0.7f;
    public float chargeSpeed = 9f;
    public float stunTime = 2.5f;
    public float sweepRange = 1.8f;
    public float sweepCooldown = 1.5f;
    public GameObject wingPiecePrefab;
    public Transform wingPieceSpawn;

    SpriteRenderer sr;
    Animator anim;
    Rigidbody2D rb;
    Transform player;

    bool charging;
    bool dead;
    float chargeDir;
    float chargeAt;
    float stunnedUntil;
    float nextSweep;
    bool awake;
    float lastX;
    float lastMoveTime;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<PlayerController>().transform;

        foreach (Collider2D mine in GetComponents<Collider2D>())
        {
            foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
            {
                Physics2D.IgnoreCollision(mine, his);
            }
        }
    }

    void Update()
    {
        if (dead || player == null) return;

        if (Time.time < stunnedUntil)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        if (charging)
        {
            rb.velocity = new Vector2(chargeDir * chargeSpeed, rb.velocity.y);

            if (Mathf.Abs(player.position.x - transform.position.x) < 0.8f &&
                player.position.y - transform.position.y < 1.5f)
            {
                FindObjectOfType<PlayerStats>().TakeDamage(1);
            }

            if (Mathf.Abs(rb.position.x - lastX) > 0.5f)
            {
                lastX = rb.position.x;
                lastMoveTime = Time.time;
            }
            else if (Time.time - lastMoveTime > 0.3f)
            {
                GetStunned();
            }
            return;
        }

        rb.velocity = new Vector2(0, rb.velocity.y);
        float toPlayer = player.position.x - transform.position.x;
        float distance = Mathf.Abs(toPlayer);
        if (distance > 0.3f) sr.flipX = toPlayer > 0;

        if (!awake && distance < wakeUpRange)
        {
            awake = true;
            AudioManager.BossFight(true);
        }
        if (awake && distance > 30f)
        {
            awake = false;
            AudioManager.BossFight(false);
        }
        if (!awake)
        {
            chargeAt = 0;
            return;
        }

        float above = player.position.y - transform.position.y;
        if (distance < sweepRange && above < 1.5f && Time.time >= nextSweep)
        {
            anim.Play("HelionSweep", 0, 0f);
            AudioManager.Play("sfx_sword_slash");
            FindObjectOfType<PlayerStats>().TakeDamage(1);
            nextSweep = Time.time + sweepCooldown;
            Invoke("BackToIdle", 0.4f);
        }

        if (chargeAt == 0)
        {
            chargeAt = Time.time + freezeTime;
        }
        else if (Time.time >= chargeAt)
        {
            charging = true;
            chargeDir = -1;
            if (sr.flipX) chargeDir = 1;
            lastX = rb.position.x;
            lastMoveTime = Time.time;
            anim.Play("HelionCharge");
            AudioManager.Play("sfx_dash");
        }
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if (dead || !charging || other.gameObject.tag != "Pillar") return;

        float toPillar = other.transform.position.x - transform.position.x;
        if (toPillar * chargeDir > 0) GetStunned();
    }

    void GetStunned()
    {
        charging = false;
        chargeAt = 0;
        stunnedUntil = Time.time + stunTime;
        nextSweep = stunnedUntil + 0.5f;
        rb.velocity = Vector2.zero;
        anim.Play("HelionStunned");
        AudioManager.Play("sfx_crash");
        CancelInvoke("BackToIdle");
        Invoke("BackToIdle", stunTime);
    }

    void BackToIdle()
    {
        if (!dead && !charging) anim.Play("HelionIdle");
    }

    public void TakeHit()
    {
        if (dead || Time.time >= stunnedUntil) return;

        health -= 1;
        sr.color = Color.red;
        Invoke("StopFlash", 0.1f);

        if (health <= 0)
        {
            dead = true;
            AudioManager.BossFight(false);
            rb.velocity = Vector2.zero;
            anim.Play("HelionDefeated");
            AudioManager.Play("sfx_enemy_defeated");
            if (wingPiecePrefab != null)
            {
                Instantiate(wingPiecePrefab, wingPieceSpawn.position, Quaternion.identity);
            }
            CityGate gate = FindObjectOfType<CityGate>();
            if (gate != null) gate.Open();
            Destroy(gameObject, 1.5f);
        }
    }

    void StopFlash()
    {
        sr.color = Color.white;
    }
}
