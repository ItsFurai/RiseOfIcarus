using UnityEngine;

// Captain Helion, Level 2 boss (GDD):
//   freezes 0.7 s (warning) -> charges at Icarus -> hits a pillar -> stunned 2.5 s
//   he only takes damage while stunned, 5 hits beat him
//   standing right in front of him (not stunned) gets you a spear sweep
//   when beaten he drops wing piece 2
public class HelionBoss : MonoBehaviour
{
    public int health = 5;
    public float wakeUpRange = 12f;     // starts the fight when Icarus is this close
    public float freezeTime = 0.7f;     // warning before each charge
    public float chargeSpeed = 9f;
    public float stunTime = 2.5f;
    public float sweepRange = 1.8f;     // spear sweep reach
    public float sweepCooldown = 1.5f;
    public GameObject wingPiecePrefab;
    public Transform wingPieceSpawn;    // empty object where the wing piece appears

    SpriteRenderer sr;
    Animator anim;
    Rigidbody2D rb;
    Transform player;

    bool charging;
    bool dead;
    float chargeDir;
    float chargeAt;       // when the next charge starts (0 = not counting yet)
    float stunnedUntil;
    float nextSweep;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<PlayerController>().transform;

        // Helion and Icarus pass through each other (no pushing or sticking).
        // The charge still hurts: see the check in Update.
        foreach (Collider2D mine in GetComponents<Collider2D>())
        {
            foreach (Collider2D his in player.GetComponents<Collider2D>())
            {
                Physics2D.IgnoreCollision(mine, his);
            }
        }
    }

    void Update()
    {
        if (dead || player == null) return;

        // stunned: stand still and wait
        if (Time.time < stunnedUntil)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        // charging: keep running until he hits a pillar
        if (charging)
        {
            rb.velocity = new Vector2(chargeDir * chargeSpeed, rb.velocity.y);

            // ran into Icarus (he didn't jump over): 1 damage
            if (Mathf.Abs(player.position.x - transform.position.x) < 0.8f &&
                player.position.y - transform.position.y < 1.5f)
            {
                FindObjectOfType<PlayerStats>().TakeDamage(1);
            }
            return;
        }

        // standing: face Icarus (the art faces left, so flipX = true means facing right)
        rb.velocity = new Vector2(0, rb.velocity.y);
        float toPlayer = player.position.x - transform.position.x;
        sr.flipX = toPlayer > 0;
        if (Mathf.Abs(toPlayer) > wakeUpRange) return;

        // too close: spear sweep
        if (Mathf.Abs(toPlayer) < sweepRange && Time.time >= nextSweep)
        {
            anim.Play("HelionSweep", 0, 0f);
            FindObjectOfType<PlayerStats>().TakeDamage(1);
            nextSweep = Time.time + sweepCooldown;
            Invoke("BackToIdle", 0.4f);
        }

        // freeze for a moment (the warning), then charge
        if (chargeAt == 0)
        {
            chargeAt = Time.time + freezeTime;
        }
        else if (Time.time >= chargeAt)
        {
            charging = true;
            chargeDir = sr.flipX ? 1 : -1;
            anim.Play("HelionCharge");
        }
    }

    // Stay (not Enter) so it also works when he is already touching the pillar
    // and charges into it again
    void OnCollisionStay2D(Collision2D other)
    {
        if (dead) return;

        // ran into a pillar: stunned
        if (charging && other.gameObject.tag == "Pillar")
        {
            charging = false;
            chargeAt = 0;
            stunnedUntil = Time.time + stunTime;
            rb.velocity = Vector2.zero;
            anim.Play("HelionStunned");
            Invoke("BackToIdle", stunTime);
        }
        // ran into Icarus
        else if (charging && other.gameObject.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(1);
        }
    }

    void BackToIdle()
    {
        if (!dead && !charging) anim.Play("HelionIdle");
    }

    // called by Icarus's sword: only counts while he is stunned
    public void TakeHit()
    {
        if (dead || Time.time >= stunnedUntil) return;

        health -= 1;
        sr.color = Color.red;
        Invoke("StopFlash", 0.1f);

        if (health <= 0)
        {
            dead = true;
            rb.velocity = Vector2.zero;
            anim.Play("HelionDefeated");
            if (wingPiecePrefab != null)
            {
                Instantiate(wingPiecePrefab, wingPieceSpawn.position, Quaternion.identity);
            }
            Destroy(gameObject, 1.5f);
        }
    }

    void StopFlash()
    {
        sr.color = Color.white;
    }
}
