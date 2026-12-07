using System.Collections;
using UnityEngine;

public class FallingColumn : MonoBehaviour
{
    public float range = 7f;
    public float shakeTime = 0.4f;
    public float fallTime = 0.5f;

    bool started;
    bool falling;
    PlayerController player;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        if (started || player == null) return;

        if (Mathf.Abs(player.transform.position.x - transform.position.x) < range)
        {
            started = true;
            StartCoroutine(Fall());
        }
    }

    IEnumerator Fall()
    {
        float time = 0;
        while (time < shakeTime)
        {
            time += Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, Random.Range(-2f, 2f));
            yield return null;
        }

        falling = true;
        time = 0;
        while (time < fallTime)
        {
            time += Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Min(90, 90 * time / fallTime));
            yield return null;
        }
        AudioManager.Play("sfx_crash");
        yield return new WaitForSeconds(0.1f);
        falling = false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (falling && other.tag == "Player")
        {
            other.GetComponent<PlayerStats>().TakeDamage(1);
        }
    }
}
