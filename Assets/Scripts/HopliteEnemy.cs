using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HopliteEnemy : EnemyController
{
    public float attackRange = 2.2f;
    public float attackCooldown = 1.5f;
    public int health = 2;
    float nextAttack;
    float attackingUntil;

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

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = false;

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
        if (Time.time < attackingUntil)
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(0, GetComponent<Rigidbody2D>().velocity.y);
            return;
        }
        if (sr.flipX == true)
        {
            this.GetComponent<Rigidbody2D>().velocity = new Vector2(maxSpeed, this.GetComponent<Rigidbody2D>().velocity.y);
        }
        else
        {
            this.GetComponent<Rigidbody2D>().velocity = new Vector2(-maxSpeed, this.GetComponent<Rigidbody2D>().velocity.y);
        }
    }

    void Update()
    {
        foreach (BoxCollider2D box in GetComponents<BoxCollider2D>())
        {
            if (box.isTrigger)
            {
                float side = -1;
                if (sr.flipX) side = 1;
                box.offset = new Vector2(Mathf.Abs(box.offset.x) * side, box.offset.y);
            }
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            float toPlayer = player.transform.position.x - transform.position.x;
            float upDown = Mathf.Abs(player.transform.position.y - transform.position.y);
            bool inFront = (toPlayer > 0) == sr.flipX;

            if (!inFront && Mathf.Abs(toPlayer) > 0.4f && Mathf.Abs(toPlayer) < 4f && upDown < 1.5f && Time.time >= attackingUntil)
            {
                Flip();
                inFront = true;
            }

            if (inFront && upDown < 1.5f && Mathf.Abs(toPlayer) < attackRange && Time.time > nextAttack)
            {
                GetComponent<Animator>().Play("HopliteAttack", 0, 0f);
                nextAttack = Time.time + attackCooldown;
                attackingUntil = Time.time + 0.5f;
            }
        }
        if (Time.time >= attackingUntil)
        {
            GetComponent<Animator>().Play("HopliteWalk");
        }

        if (Time.time < attackingUntil) return;

        float dir = -1;
        if (sr.flipX) dir = 1;
        Bounds b = GetComponent<Collider2D>().bounds;
        Vector2 ahead = new Vector2(b.center.x + dir * (b.extents.x + 0.05f), b.min.y + 0.1f);
        if (!Physics2D.Raycast(ahead, Vector2.down, 0.4f, LayerMask.GetMask("Ground")))
        {
            Flip();
        }
    }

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
