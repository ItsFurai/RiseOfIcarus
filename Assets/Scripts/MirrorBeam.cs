using UnityEngine;

// Hurts Icarus for as long as he touches the beam (his immunity spaces out the hits)
public class MirrorBeam : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerStats>().TakeDamage(1);
        }
    }
}
