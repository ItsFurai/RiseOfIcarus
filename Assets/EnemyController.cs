using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float maxSpeed = 2;
    public int damage = 1;
    public SpriteRenderer sr;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    public void Flip()
    {
        sr.flipX = !sr.flipX;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
            Flip();
        }
        else if(other.tag == "Enemy")
        {
            Flip();
        }
    }

    // Update is called once per frame
    void Update()
    {
        float dir = sr.flipX ? -1 : 1;
        transform.Translate(dir * maxSpeed * Time.deltaTime, 0, 0);

        // Look just ahead of the front-bottom edge; if there's no ground, turn around
        Bounds b = GetComponent<Collider2D>().bounds;
        Vector2 ahead = new Vector2(dir > 0 ? b.max.x + 0.05f : b.min.x - 0.05f, b.min.y);
        if (!Physics2D.Raycast(ahead, Vector2.down, 0.2f))
        {
            Flip();
        }
    }
}
