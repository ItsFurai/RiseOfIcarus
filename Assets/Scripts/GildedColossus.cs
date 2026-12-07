using System.Collections;
using UnityEngine;

public class GildedColossus : MonoBehaviour
{
    public int cores = 3;
    public float raisedTime = 1.5f;
    public float downTime = 6f;
    public Sprite idleSprite;
    public Sprite raisedSprite;
    public Sprite defeatedSprite;
    public GameObject armDown;
    public GameObject armRaised;
    public Collider2D slamZone;
    public Transform fightStart;
    public GameObject wingPiecePrefab;
    public Transform wingPieceSpawn;
    public SkyGate gate;
    public float sinkSpeed = 4f;

    bool fighting;
    SpriteRenderer sr;
    PlayerController player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        player = FindObjectOfType<PlayerController>();
        armRaised.SetActive(false);
    }

    void Update()
    {
        if (player == null)
        {
            StopAllCoroutines();
            return;
        }

        if (!fighting && player.transform.position.x > fightStart.position.x)
        {
            fighting = true;
            AudioManager.BossFight(true);
            StartCoroutine(Fight());
        }
    }

    IEnumerator Fight()
    {
        while (cores > 0)
        {
            sr.sprite = raisedSprite;
            armDown.SetActive(false);
            armRaised.SetActive(true);
            yield return new WaitForSeconds(raisedTime);

            sr.sprite = idleSprite;
            armDown.SetActive(true);
            armRaised.SetActive(false);
            AudioManager.Play("sfx_crash");
            if (slamZone.bounds.Intersects(player.GetComponent<Collider2D>().bounds))
            {
                player.GetComponent<PlayerStats>().TakeDamage(1);
            }
            yield return new WaitForSeconds(downTime);
        }
    }

    public void CoreBroken()
    {
        cores -= 1;
        AudioManager.Play("sfx_crash");
        if (cores == 0)
        {
            StopAllCoroutines();
            StartCoroutine(Defeated());
        }
    }

    IEnumerator Defeated()
    {
        foreach (ColossusCore core in GetComponentsInChildren<ColossusCore>())
        {
            core.gameObject.SetActive(false);
        }
        sr.sprite = defeatedSprite;
        armDown.SetActive(false);
        armRaised.SetActive(false);
        AudioManager.BossFight(false);
        AudioManager.Play("sfx_victory");

        GameObject piece = Instantiate(wingPiecePrefab, wingPieceSpawn.position, Quaternion.identity);
        piece.GetComponent<WingPiece>().unlocks = "wingBeat";
        while (piece != null) yield return null;

        yield return new WaitForSeconds(1f);
        AudioManager.Play("sfx_crash");
        while (transform.position.y > -10)
        {
            transform.position += Vector3.down * sinkSpeed * Time.deltaTime;
            yield return null;
        }
        gate.Open();
        gameObject.SetActive(false);
    }
}
