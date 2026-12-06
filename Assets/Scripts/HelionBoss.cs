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
    bool awake;           // true once the fight has started
    float lastX;          // these two notice when a charge is blocked
    float lastMoveTime;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<PlayerController>().transform;

        // Helion and Icarus pass through each other (no pushing or sticking).
        // InChildren matters: Icarus's GroundCheck has its own solid box.
        // The charge still hurts: see the check in Update.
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

            // safety net: something is blocking him, so end the charge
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

        // standing: face Icarus (the art faces left, so flipX = true means facing right)
        rb.velocity = new Vector2(0, rb.velocity.y);
        float toPlayer = player.position.x - transform.position.x;
        float distance = Mathf.Abs(toPlayer);
        if (distance > 0.3f) sr.flipX = toPlayer > 0;   // no flickering when Icarus is inside him

        // wake up when Icarus comes close, rest only when he is far away (he died and respawned)
        if (!awake && distance < wakeUpRange)
        {
            awake = true;
            AudioManager.BossFight(true);    // boss music
        }
        if (awake && distance > 30f)
        {
            awake = false;
            AudioManager.BossFight(false);   // back to the level music
        }
        if (!awake)
        {
            chargeAt = 0;
            return;
        }

        // too close: spear sweep
        float above = player.position.y - transform.position.y;
        if (distance < sweepRange && above < 1.5f && Time.time >= nextSweep)
        {
            anim.Play("HelionSweep", 0, 0f);
            AudioManager.Play("sfx_sword_slash");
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
            chargeDir = -1;
            if (sr.flipX) chargeDir = 1;
            lastX = rb.position.x;
            lastMoveTime = Time.time;
            anim.Play("HelionCharge");
            AudioManager.Play("sfx_dash");
        }
    }

    // Stay (not Enter) so it also works when he is already touching the pillar
    void OnCollisionStay2D(Collision2D other)
    {
        if (dead || !charging || other.gameObject.tag != "Pillar") return;

        // only a pillar in front of him counts, not the one he is running away from
        float toPillar = other.transform.position.x - transform.position.x;
        if (toPillar * chargeDir > 0) GetStunned();
    }

    void GetStunned()
    {
        charging = false;
        chargeAt = 0;
        stunnedUntil = Time.time + stunTime;
        nextSweep = stunnedUntil + 0.5f;   // gives Icarus time to back away
        rb.velocity = Vector2.zero;
        anim.Play("HelionStunned");
        AudioManager.Play("sfx_crash");
        CancelInvoke("BackToIdle");        // an old sweep must not end the stun animation
        Invoke("BackToIdle", stunTime);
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
            AudioManager.BossFight(false);
            rb.velocity = Vector2.zero;
            anim.Play("HelionDefeated");
            AudioManager.Play("sfx_enemy_defeated");
            if (wingPiecePrefab != null)
            {
                Instantiate(wingPiecePrefab, wingPieceSpawn.position, Quaternion.identity);
            }
            CityGate gate = FindObjectOfType<CityGate>();
            if (gate != null) gate.Open();   // castle opens + victory note
            Destroy(gameObject, 1.5f);
        }
    }

    void StopFlash()
    {
        sr.color = Color.white;
    }
}
