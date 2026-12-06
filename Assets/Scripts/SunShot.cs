using UnityEngine;

// Apollo's sun arrow and sound ring. Flies the way it points and hurts Icarus.
public class SunShot : MonoBehaviour
{
    public float speed = 12f;
    public bool stoppedByPillars = true;   // arrows yes, sound rings no

    void Start()
    {
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        transform.Translate(speed * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(1);
            Destroy(gameObject);
        }
        else if (stoppedByPillars && other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
