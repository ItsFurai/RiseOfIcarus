using UnityEngine;

// Lab 9 bullet: flies the way Icarus is facing and damages the first enemy it hits
public class WindSlash : MonoBehaviour
{
    public float speed = 12f;
    public float lifeTime = 1f;   // seconds before it disappears

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = FindObjectOfType<PlayerController>().sr.flipX;

        if (sr.flipX) rb.velocity = new Vector2(-speed, 0);
        else rb.velocity = new Vector2(speed, 0);

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;   // ignore spears, heat zones and checkpoints

        HopliteEnemy hoplite = other.GetComponent<HopliteEnemy>();
        LaurelArcher archer = other.GetComponent<LaurelArcher>();
        HelionBoss helion = other.GetComponent<HelionBoss>();
        ApolloBoss apollo = other.GetComponent<ApolloBoss>();

        if (hoplite != null) hoplite.TakeHit(transform.position);
        if (archer != null) archer.TakeHit();
        if (helion != null) helion.TakeHit();
        if (apollo != null) apollo.TakeHit();

        // gone after hitting an enemy, a wall or a pillar
        bool hitEnemy = hoplite != null || archer != null || helion != null || apollo != null;
        if (hitEnemy || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
