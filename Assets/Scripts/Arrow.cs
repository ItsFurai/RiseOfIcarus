using UnityEngine;

// Flies straight. Hurts Icarus on touch, breaks on the ground, vanishes after 3 seconds.
public class Arrow : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 1;
    public float direction = -1;   // set by the archer: -1 left, 1 right

    void Start()
    {
        GetComponent<SpriteRenderer>().flipX = direction > 0;   // the art points left
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
