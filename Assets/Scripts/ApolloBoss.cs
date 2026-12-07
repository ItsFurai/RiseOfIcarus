using System.Collections;
using UnityEngine;

public class ApolloBoss : MonoBehaviour
{
    public int hitsPerPhase = 3;
    public float openTime = 2.5f;
    public float moveSpeed = 14f;
    public float diveSpeed = 12f;
    public Vector2[] spots = { new Vector2(51.5f, 0), new Vector2(59, 0), new Vector2(67, 0), new Vector2(76.5f, 0.64f) };

    [Header("Prefabs and sprites")]
    public GameObject sunArrowPrefab;
    public GameObject soundRingPrefab;
    public GameObject wingPiecePrefab;
    public Sprite fallSprite;

    [Header("Scene objects")]
    public Transform arenaStart;
    public GameObject arenaWall;
    public GameObject mirrorBeam;
    public Transform crownSpawn;
    public Transform skyStart;

    int phase;
    int health;
    bool canBeHit;
    bool wasHit;
    bool diving;
    bool lifting;

    SpriteRenderer sr;
    Animator anim;
    BoxCollider2D box;
    PlayerController player;
    CameraFollow cam;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        box = GetComponent<BoxCollider2D>();
        player = FindObjectOfType<PlayerController>();
        cam = FindObjectOfType<CameraFollow>();
        PassThroughIcarus();
    }

    void Update()
    {
        if (player == null)
        {
            StopAllCoroutines();
            return;
        }

        if (phase == 0 && player.transform.position.x > arenaStart.position.x)
        {
            phase = 1;
            StartCoroutine(Fight());
        }

        if (phase > 0) cam.minX = Mathf.MoveTowards(cam.minX, 57, 5 * Time.deltaTime);
        if (phase >= 3) cam.minY = Mathf.MoveTowards(cam.minY, 13.4f, 10 * Time.deltaTime);

        if (diving && box.bounds.Intersects(player.GetComponent<Collider2D>().bounds))
        {
            player.GetComponent<PlayerStats>().TakeDamage(1);
        }

        if (phase >= 3 && !lifting && player.transform.position.y < 7)
        {
            if (phase == 3) player.GetComponent<PlayerStats>().TakeDamage(1);
            StartCoroutine(LiftIcarus());
        }
    }

    IEnumerator Fight()
    {
        arenaWall.SetActive(true);
        cam.minX = cam.transform.position.x;
        cam.maxX = 71;
        FindObjectOfType<LevelManager>().currentCheckpoint = arenaStart.gameObject;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayMusic(AudioManager.Instance.apolloMusic);

        health = hitsPerPhase;
        while (health > 0) yield return BowTurn();

        phase = 2;
        health = hitsPerPhase;
        while (health > 0) yield return LyreTurn();

        anim.Play("ApolloCrown");
        GameObject piece = Instantiate(wingPiecePrefab, crownSpawn.position, Quaternion.identity);
        piece.GetComponent<WingPiece>().unlocks = "crown";
        while (piece != null) yield return null;

        phase = 3;
        health = hitsPerPhase;
        anim.Play("Chariot");
        transform.localScale = new Vector3(0.7f, 0.7f, 1);
        box.offset = Vector2.zero;
        box.size = new Vector2(5, 3);
        StartCoroutine(LiftIcarus());
        yield return MoveTo(new Vector2(70, 14), moveSpeed);
        while (health > 0) yield return ChariotTurn();

        yield return Defeated();
    }

    IEnumerator BowTurn()
    {
        yield return MoveNearIcarus();
        anim.speed = 0.5f;
        anim.Play("ApolloBow", 0, 0f);
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.67f);
            FaceIcarus();
            Shoot(sunArrowPrefab, "sfx_arrow");
            yield return new WaitForSeconds(0.33f);
        }
        anim.speed = 1;
        anim.Play("Apollo_Idle");
        yield return Opening();
    }

    IEnumerator LyreTurn()
    {
        yield return MoveNearIcarus();
        anim.Play("ApolloLyre");
        yield return new WaitForSeconds(0.5f);
        Shoot(soundRingPrefab, "sfx_lyre_chord");

        SpriteRenderer beam = mirrorBeam.GetComponent<SpriteRenderer>();
        Collider2D beamBox = mirrorBeam.GetComponent<Collider2D>();
        beam.color = new Color(1, 1, 1, 0.4f);
        beamBox.enabled = false;
        mirrorBeam.SetActive(true);
        yield return new WaitForSeconds(1.2f);
        beam.color = Color.white;
        beamBox.enabled = true;
        AudioManager.Play("sfx_lyre_chord");
        yield return new WaitForSeconds(1.2f);
        mirrorBeam.SetActive(false);

        anim.Play("Apollo_Idle");
        yield return Opening();
    }

    IEnumerator ChariotTurn()
    {
        float side = 6;
        if (player.transform.position.x > 64) side = -6;
        yield return MoveTo(new Vector2(player.transform.position.x + side, 14), moveSpeed);
        FaceIcarus();
        yield return new WaitForSeconds(1.2f);

        Vector2 target = player.transform.position + Vector3.up * 0.7f;
        target.y = Mathf.Clamp(target.y, 9.5f, 11f);
        AudioManager.Play("sfx_dash");
        diving = true;
        yield return MoveTo(target, diveSpeed);
        diving = false;

        yield return MoveTo(target + Vector2.up * 3.5f, moveSpeed);
        yield return Opening();
    }

    IEnumerator Opening()
    {
        wasHit = false;
        canBeHit = true;
        sr.color = new Color(0.6f, 0.75f, 1f);
        float end = Time.time + openTime;
        while (Time.time < end && !wasHit) yield return null;
        canBeHit = false;

        if (wasHit)
        {
            sr.color = Color.red;
            if (phase < 3) anim.Play("ApolloHurt");
            yield return new WaitForSeconds(0.15f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.5f);
        }
        sr.color = Color.white;
    }

    public void TakeHit()
    {
        if (!canBeHit) return;
        canBeHit = false;
        wasHit = true;
        health -= 1;
        AudioManager.Play("sfx_crash");
    }

    IEnumerator Defeated()
    {
        phase = 4;
        anim.enabled = false;
        sr.sprite = fallSprite;
        transform.localScale = Vector3.one;
        AudioManager.BossFight(false);
        AudioManager.Play("sfx_victory");
        yield return MoveTo(new Vector2(transform.position.x, -8), 7);
        arenaWall.SetActive(false);
        sr.enabled = false;
        gameObject.AddComponent<FadeOut>();
    }

    void Shoot(GameObject prefab, string sound)
    {
        AudioManager.Play(sound);
        float dir = 1;
        if (sr.flipX) dir = -1;
        Vector3 from = transform.position + new Vector3(dir, 1.7f, 0);
        Vector3 to = player.transform.position + Vector3.up * 0.7f;
        GameObject shot = Instantiate(prefab, from, Quaternion.identity);
        shot.transform.right = (Vector2)(to - from);
    }

    void FaceIcarus()
    {
        sr.flipX = player.transform.position.x < transform.position.x;
    }

    IEnumerator MoveNearIcarus()
    {
        anim.Play("Apollo_Idle");
        Vector2 best = spots[0];
        float bestDifference = 100;
        foreach (Vector2 spot in spots)
        {
            float distance = Mathf.Abs(spot.x - player.transform.position.x);
            float difference = Mathf.Abs(distance - 7.5f);
            if (difference < bestDifference)
            {
                best = spot;
                bestDifference = difference;
            }
        }
        yield return MoveTo(best, moveSpeed);
        FaceIcarus();
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator MoveTo(Vector2 target, float speed)
    {
        if (phase < 4 && target.x != transform.position.x) sr.flipX = target.x < transform.position.x;
        while ((Vector2)transform.position != target)
        {
            transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator LiftIcarus()
    {
        lifting = true;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        player.enabled = false;
        rb.velocity = Vector2.zero;
        rb.simulated = false;
        cam.maxY = 13.4f;
        while (player.transform.position != skyStart.position)
        {
            player.transform.position = Vector3.MoveTowards(player.transform.position, skyStart.position, 9 * Time.deltaTime);
            yield return null;
        }
        rb.simulated = true;
        player.enabled = true;
        PassThroughIcarus();
        lifting = false;
    }

    void PassThroughIcarus()
    {
        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(box, his);
        }
    }
}
