using System.Collections;
using UnityEngine;

public class PythonSpawn : MonoBehaviour
{
    public float range = 3.5f;
    public float warnTime = 0.5f;
    public float lungeDistance = 3f;
    public float lungeSpeed = 8f;
    public float restTime = 1.2f;
    public float maxFromHome = 4f;
    public Sprite rearSprite;
    public Sprite lungeSprite;
    public Sprite restSprite;
    public Sprite deadSprite;

    bool awake;
    bool busy;
    bool dead;
    Vector3 home;
    SpriteRenderer sr;
    Collider2D box;
    PlayerController player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        box = GetComponent<Collider2D>();
        player = FindObjectOfType<PlayerController>();
        home = transform.position;

        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(box, his);
        }
    }

    void Update()
    {
        if (dead || player == null) return;

        if (awake && box.bounds.Intersects(player.GetComponent<Collider2D>().bounds))
        {
            player.GetComponent<PlayerStats>().TakeDamage(1);
        }

        float distance = Vector2.Distance(player.transform.position, transform.position);
        if (distance < range && !busy) StartCoroutine(Lunge());
    }

    IEnumerator Lunge()
    {
        busy = true;
        sr.flipX = player.transform.position.x > transform.position.x;
        sr.sprite = rearSprite;
        yield return new WaitForSeconds(warnTime);

        awake = true;
        sr.sprite = lungeSprite;
        AudioManager.Play("sfx_dash");
        Vector3 target = transform.position;
        if (sr.flipX) target.x += lungeDistance;
        else target.x -= lungeDistance;
        target.x = Mathf.Clamp(target.x, home.x - maxFromHome, home.x + maxFromHome);
        while (transform.position != target)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, lungeSpeed * Time.deltaTime);
            yield return null;
        }

        sr.sprite = restSprite;
        yield return new WaitForSeconds(restTime);
        busy = false;
    }

    public void TakeHit()
    {
        if (dead) return;
        dead = true;
        StopAllCoroutines();
        sr.sprite = deadSprite;
        AudioManager.Play("sfx_enemy_defeated");
        Destroy(gameObject, 0.8f);
    }
}
