using System.Collections;
using UnityEngine;

public class Chorister : MonoBehaviour
{
    public int health = 3;
    public float range = 6f;
    public float stunTime = 2f;
    public GameObject ringPrefab;

    bool busy;
    bool dead;
    SpriteRenderer sr;
    Animator anim;
    PlayerController player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        player = FindObjectOfType<PlayerController>();

        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), his);
        }
    }

    void Update()
    {
        if (dead || busy || player == null) return;

        float toPlayer = player.transform.position.x - transform.position.x;
        float upDown = Mathf.Abs(player.transform.position.y - transform.position.y);
        if (Mathf.Abs(toPlayer) < range && upDown < 2.5f)
        {
            sr.flipX = toPlayer > 0;
            StartCoroutine(Sing());
        }
    }

    IEnumerator Sing()
    {
        busy = true;
        for (int i = 0; i < 2; i++)
        {
            anim.Play("ChoristerSing", 0, 0f);
            yield return new WaitForSeconds(0.6f);
            AudioManager.Play("sfx_lyre_chord");
            GameObject ring = Instantiate(ringPrefab, transform.position + Vector3.up * 0.8f, Quaternion.identity);
            if (!sr.flipX) ring.transform.right = Vector2.left;
            yield return new WaitForSeconds(0.6f);
        }
        anim.Play("ChoristerIdle");
        yield return new WaitForSeconds(1.5f);
        busy = false;
    }

    IEnumerator Stunned()
    {
        busy = true;
        anim.Play("ChoristerStunned");
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
        yield return new WaitForSeconds(stunTime);
        anim.Play("ChoristerIdle");
        busy = false;
    }

    public void TakeHit()
    {
        if (dead) return;

        health -= 1;
        StopAllCoroutines();
        if (health > 0)
        {
            StartCoroutine(Stunned());
        }
        else
        {
            dead = true;
            sr.color = Color.white;
            anim.Play("ChoristerDeath");
            AudioManager.Play("sfx_enemy_defeated");
            Destroy(gameObject, 1.5f);
        }
    }
}
