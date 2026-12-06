using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HopliteEnemy : EnemyController
{
    public float attackRange = 2.2f;     // how close Icarus must be (reaches past his spear tip)
    public float attackCooldown = 1.5f;  // seconds between thrusts
    public int health = 2;               // GDD: 2 hits
    float nextAttack;
    float attackingUntil;

    // called by Icarus's sword (any side counts)
    public void TakeHit(Vector2 hitFrom)
    {
        health -= 1;
        StartCoroutine(FlashRed());
        if (health <= 0)
        {
            AudioManager.Play("sfx_enemy_defeated");
            Destroy(gameObject);
        }
    }

    IEnumerator FlashRed()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = false;

        // let Icarus and the Hoplite walk through each other (no shoving, no jerky jumps).
        // Only the solid bodies are ignored: the spear trigger still hurts Icarus.
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            foreach (Collider2D mine in GetComponents<Collider2D>())
            {
                if (mine.isTrigger) continue;
                foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
                {
                    Physics2D.IgnoreCollision(mine, his);
                }
            }
        }
    }

    void FixedUpdate()
    {
        // stand still while thrusting
        if (Time.time < attackingUntil)
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(0, GetComponent<Rigidbody2D>().velocity.y);
            return;
        }
        // the art faces left, so flipX = true means he walks right
        if (sr.flipX == true)
        {
            this.GetComponent<Rigidbody2D>().velocity = new Vector2(maxSpeed, this.GetComponent<Rigidbody2D>().velocity.y);
        }
        else
        {
            this.GetComponent<Rigidbody2D>().velocity = new Vector2(-maxSpeed, this.GetComponent<Rigidbody2D>().velocity.y);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // keep the spear box on the side he is facing (art faces left, so flipX = facing right)
        foreach (BoxCollider2D box in GetComponents<BoxCollider2D>())
        {
            if (box.isTrigger)
            {
                float side = -1;
                if (sr.flipX) side = 1;
                box.offset = new Vector2(Mathf.Abs(box.offset.x) * side, box.offset.y);
            }
        }

        // thrust the spear when Icarus is close and in front of him
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            float toPlayer = player.transform.position.x - transform.position.x;
            float upDown = Mathf.Abs(player.transform.position.y - transform.position.y);
            bool inFront = (toPlayer > 0) == sr.flipX;   // art faces left: flipX true = facing right

            // Icarus is close and on the same level: turn round to face him
            // (not when Icarus is right on top of him, or he'd flip back and forth every frame)
            if (!inFront && Mathf.Abs(toPlayer) > 0.4f && Mathf.Abs(toPlayer) < 4f && upDown < 1.5f && Time.time >= attackingUntil)
            {
                Flip();
                inFront = true;
            }

            if (inFront && upDown < 1.5f && Mathf.Abs(toPlayer) < attackRange && Time.time > nextAttack)
            {
                GetComponent<Animator>().Play("HopliteAttack", 0, 0f);
                nextAttack = Time.time + attackCooldown;
                attackingUntil = Time.time + 0.5f;       // roughly how long the thrust takes
            }
        }
        // when the thrust is over, go back to walking
        if (Time.time >= attackingUntil)
        {
            GetComponent<Animator>().Play("HopliteWalk");
        }

        // standing still while thrusting: no ledge check needed
        if (Time.time < attackingUntil) return;

        // turn around if there is no ground just in front of his feet
        float dir = -1;
        if (sr.flipX) dir = 1;
        Bounds b = GetComponent<Collider2D>().bounds;
        Vector2 ahead = new Vector2(b.center.x + dir * (b.extents.x + 0.05f), b.min.y + 0.1f);
        if (!Physics2D.Raycast(ahead, Vector2.down, 0.4f, LayerMask.GetMask("Ground")))
        {
            Flip();
        }
    }

    // replaces EnemyController's version: the spear hurts Icarus but the
    // Hoplite no longer turns his back after a hit
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
        }
        else if (other.tag == "Enemy")
        {
            Flip();
        }
    }
}
