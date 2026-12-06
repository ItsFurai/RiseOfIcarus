using UnityEngine;

// Laurel Archer: stands still, turns to face Icarus,
// aims for half a second, then shoots an arrow. One sword hit kills him.
public class LaurelArcher : MonoBehaviour
{
    public GameObject arrowPrefab;
    public float range = 11f;          // how far away he notices Icarus
    public float aimTime = 0.5f;       // GDD: aims for half a second before each arrow
    public float shootCooldown = 2f;   // seconds between arrows
    public int health = 1;

    float nextShot;
    float shootAt;                     // 0 = not aiming
    SpriteRenderer sr;
    Animator anim;
    Transform player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        player = FindObjectOfType<PlayerController>().transform;
    }

    void Update()
    {
        if (player == null) return;

        // the art faces left, so flipX = true means facing right
        float toPlayer = player.position.x - transform.position.x;
        sr.flipX = toPlayer > 0;

        bool close = Mathf.Abs(toPlayer) < range;

        // start aiming
        if (shootAt == 0 && close && Time.time >= nextShot)
        {
            anim.Play("ArcherAim");
            shootAt = Time.time + aimTime;
        }

        // finished aiming: shoot
        if (shootAt > 0 && Time.time >= shootAt)
        {
            Shoot();
            shootAt = 0;
            nextShot = Time.time + shootCooldown;
        }
    }

    void Shoot()
    {
        anim.Play("ArcherShoot", 0, 0f);
        AudioManager.Play("sfx_arrow");
        float dir = -1;
        if (sr.flipX) dir = 1;
        Vector3 bow = transform.position + new Vector3(dir * 0.6f, 0.87f, 0);
        GameObject arrow = Instantiate(arrowPrefab, bow, Quaternion.identity);
        arrow.GetComponent<Arrow>().direction = dir;
        Invoke("BackToIdle", 0.3f);
    }

    void BackToIdle()
    {
        anim.Play("ArcherIdle");
    }

    // called by Icarus's sword
    public void TakeHit()
    {
        health -= 1;
        if (health <= 0)
        {
            AudioManager.Play("sfx_enemy_defeated");
            Destroy(gameObject);
        }
    }
}
