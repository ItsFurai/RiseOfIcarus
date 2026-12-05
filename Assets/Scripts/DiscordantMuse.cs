using System.Collections;
using UnityEngine;

public class DiscordantMuse : MonoBehaviour
{
    public int health = 6;
    public float inhaleTime = 2f;
    public GameObject ringPrefab;
    public Transform ringPoint;
    public Collider2D cavern;
    public GameObject speech;

    bool busy;
    bool fighting;
    bool freed;
    bool canBeHit;
    SpriteRenderer sr;
    Animator anim;
    PlayerController player;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        player = FindObjectOfType<PlayerController>();
        speech.SetActive(false);

        foreach (Collider2D his in player.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), his);
        }
    }

    void Update()
    {
        if (freed || player == null) return;

        bool inside = cavern.bounds.Intersects(player.GetComponent<Collider2D>().bounds);
        float distance = Vector2.Distance(player.transform.position, transform.position);

        if (inside && !fighting)
        {
            fighting = true;
            AudioManager.BossFight(true);
        }
        if (fighting && distance > 8f)
        {
            fighting = false;
            AudioManager.BossFight(false);
        }

        if (inside && !busy)
        {
            StartCoroutine(Song());
        }
    }

    IEnumerator Song()
    {
        busy = true;
        for (int i = 0; i < 3; i++)
        {
            anim.Play("MuseSing", 0, 0f);
            yield return new WaitForSeconds(0.6f);
            AudioManager.Play("sfx_lyre_chord");
            GameObject ring = Instantiate(ringPrefab, ringPoint.position, Quaternion.identity);
            ring.transform.right = Vector2.left;
            yield return new WaitForSeconds(0.6f);
        }

        anim.Play("MuseInhale");
        canBeHit = true;
        yield return new WaitForSeconds(inhaleTime);
        canBeHit = false;

        anim.Play("MuseIdle");
        yield return new WaitForSeconds(0.5f);
        busy = false;
    }

    public void TakeHit()
    {
        if (!canBeHit) return;

        health -= 1;
        sr.color = Color.red;
        Invoke("StopFlash", 0.1f);

        if (health <= 0)
        {
            freed = true;
            canBeHit = false;
            StopAllCoroutines();
            anim.Play("MuseFreed");
            speech.SetActive(true);
            AudioManager.BossFight(false);
            AudioManager.Play("sfx_victory");
        }
    }

    void StopFlash()
    {
        sr.color = Color.white;
    }
}
