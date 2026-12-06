using System.Collections;
using UnityEngine;

// Apollo, the final boss (GDD): three phases, 3 hits each.
//   1 Bow:     shoots 3 sun arrows (hide behind a pillar), then reloads  -> hit him
//   2 Lyre:    sound ring, then the mirror beam (jump over it)           -> hit him after the chord
//   3 Chariot: hovers up high, dives at Icarus, then rests low           -> jump up and hit him
// He can only be hit while he is tinted blue.
public class ApolloBoss : MonoBehaviour
{
    public int hitsPerPhase = 3;
    public float openTime = 2.5f;        // how long he can be hit after each attack
    public float moveSpeed = 14f;
    public float diveSpeed = 12f;
    public Vector2[] spots = { new Vector2(51.5f, 0), new Vector2(59, 0), new Vector2(67, 0), new Vector2(76.5f, 0.64f) };

    [Header("Prefabs and sprites")]
    public GameObject sunArrowPrefab;
    public GameObject soundRingPrefab;
    public GameObject wingPiecePrefab;
    public Sprite fallSprite;            // apollo_defeated_fall

    [Header("Scene objects")]
    public Transform arenaStart;         // the fight starts when Icarus passes it, he respawns here
    public GameObject arenaWall;         // closes behind Icarus
    public GameObject mirrorBeam;
    public Transform crownSpawn;         // where wing piece 6 appears
    public Transform skyStart;           // the platform Icarus is lifted to in phase 3

    int phase;                           // 0 = still on the throne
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
        if (player == null)              // game over
        {
            StopAllCoroutines();
            return;
        }

        if (phase == 0 && player.transform.position.x > arenaStart.position.x)
        {
            phase = 1;
            StartCoroutine(Fight());
        }

        // slide the camera limits: whole arena on screen, then up to the sky in phase 3
        if (phase > 0) cam.minX = Mathf.MoveTowards(cam.minX, 57, 5 * Time.deltaTime);
        if (phase >= 3) cam.minY = Mathf.MoveTowards(cam.minY, 13.4f, 10 * Time.deltaTime);

        // the dive hurts
        if (diving && box.bounds.Intersects(player.GetComponent<Collider2D>().bounds))
        {
            player.GetComponent<PlayerStats>().TakeDamage(1);
        }

        // fell off the sky platforms: lose 1 health and get lifted back up
        if (phase >= 3 && !lifting && player.transform.position.y < 7)
        {
            if (phase == 3) player.GetComponent<PlayerStats>().TakeDamage(1);
            StartCoroutine(LiftIcarus());
        }
    }

    // the whole fight, from top to bottom
    IEnumerator Fight()
    {
        arenaWall.SetActive(true);
        cam.minX = cam.transform.position.x;
        cam.maxX = 71;
        FindObjectOfType<LevelManager>().currentCheckpoint = arenaStart.gameObject;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayMusic(AudioManager.Instance.apolloMusic);

        // ---------- Phase 1: Bow ----------
        health = hitsPerPhase;
        while (health > 0) yield return BowTurn();

        // ---------- Phase 2: Lyre ----------
        phase = 2;
        health = hitsPerPhase;
        while (health > 0) yield return LyreTurn();

        // the crown breaks: wait until Icarus takes the last wing piece
        anim.Play("ApolloCrown");
        GameObject piece = Instantiate(wingPiecePrefab, crownSpawn.position, Quaternion.identity);
        piece.GetComponent<WingPiece>().unlocks = "crown";   // no new move, the wings are complete
        while (piece != null) yield return null;

        // ---------- Phase 3: Sun Chariot ----------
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
        anim.speed = 0.5f;                              // one shot per second
        anim.Play("ApolloBow", 0, 0f);
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.67f);     // drawing the bow
            FaceIcarus();
            Shoot(sunArrowPrefab, "sfx_arrow");
            yield return new WaitForSeconds(0.33f);
        }
        anim.speed = 1;
        anim.Play("Apollo_Idle");                       // reloading
        yield return Opening();
    }

    IEnumerator LyreTurn()
    {
        yield return MoveNearIcarus();
        anim.Play("ApolloLyre");
        yield return new WaitForSeconds(0.5f);
        Shoot(soundRingPrefab, "sfx_lyre_chord");

        // see-through beam = warning, full beam = hurts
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
        // fly up high, to the side of Icarus with more room
        float side = 6;
        if (player.transform.position.x > 64) side = -6;
        yield return MoveTo(new Vector2(player.transform.position.x + side, 14), moveSpeed);
        FaceIcarus();
        yield return new WaitForSeconds(1.2f);          // warning

        // dive at where Icarus is now
        Vector2 target = player.transform.position + Vector3.up * 0.7f;
        target.y = Mathf.Clamp(target.y, 9.5f, 11f);
        AudioManager.Play("sfx_dash");
        diving = true;
        yield return MoveTo(target, diveSpeed);
        diving = false;

        // rest just above the platforms
        yield return MoveTo(target + Vector2.up * 3.5f, moveSpeed);
        yield return Opening();
    }

    // he is tired: one sword hit counts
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

    // called by Icarus's sword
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
        yield return MoveTo(new Vector2(transform.position.x, -8), 7);   // falls into the clouds
        arenaWall.SetActive(false);
        sr.enabled = false;
        gameObject.AddComponent<FadeOut>();             // ending scene, if there is one
    }

    // ---------- helpers ----------

    void Shoot(GameObject prefab, string sound)
    {
        AudioManager.Play(sound);
        float dir = 1;
        if (sr.flipX) dir = -1;
        Vector3 from = transform.position + new Vector3(dir, 1.7f, 0);
        Vector3 to = player.transform.position + Vector3.up * 0.7f;
        GameObject shot = Instantiate(prefab, from, Quaternion.identity);
        shot.transform.right = (Vector2)(to - from);    // point it at Icarus
    }

    // the art faces right, so flipX = true means facing left
    void FaceIcarus()
    {
        sr.flipX = player.transform.position.x < transform.position.x;
    }

    // goes to the spot about 7.5 away from Icarus: on screen, with a pillar in between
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

    // carries Icarus up to the sky platforms, the camera follows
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

    // Apollo and Icarus don't push each other
    void PassThroughIcarus()
    {
        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(box, his);
        }
    }
}
