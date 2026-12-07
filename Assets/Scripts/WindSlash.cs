using UnityEngine;

public class WindSlash : MonoBehaviour
{
    public float speed = 12f;
    public float lifeTime = 1f;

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
        if (other.isTrigger) return;

        HopliteEnemy hoplite = other.GetComponent<HopliteEnemy>();
        LaurelArcher archer = other.GetComponent<LaurelArcher>();
        HelionBoss helion = other.GetComponent<HelionBoss>();
        ApolloBoss apollo = other.GetComponent<ApolloBoss>();
        GildedSentinel sentinel = other.GetComponent<GildedSentinel>();
        ColossusCore core = other.GetComponent<ColossusCore>();
        EmberHarpy harpy = other.GetComponent<EmberHarpy>();
        Chorister chorister = other.GetComponent<Chorister>();
        DiscordantMuse muse = other.GetComponent<DiscordantMuse>();
        BroodMother brood = other.GetComponent<BroodMother>();
        PythonSpawn snake = other.GetComponent<PythonSpawn>();

        if (hoplite != null) hoplite.TakeHit(transform.position);
        if (archer != null) archer.TakeHit();
        if (helion != null) helion.TakeHit();
        if (apollo != null) apollo.TakeHit();
        if (sentinel != null) sentinel.TakeHit(transform.position);
        if (core != null) core.TakeHit();
        if (harpy != null) harpy.TakeHit();
        if (chorister != null) chorister.TakeHit();
        if (muse != null) muse.TakeHit();
        if (brood != null) brood.TakeHit();
        if (snake != null) snake.TakeHit();

        if (harpy != null || chorister != null || muse != null || brood != null || snake != null) Destroy(gameObject);

        bool hitEnemy = hoplite != null || archer != null || helion != null || apollo != null || sentinel != null || core != null;
        if (hitEnemy || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
