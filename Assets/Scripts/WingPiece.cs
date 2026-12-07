using UnityEngine;

public class WingPiece : MonoBehaviour
{
    public string unlocks = "airDash";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerController>().UnlockAbility(unlocks);
            FindObjectOfType<HUD>().ShowAbility(unlocks);
            AudioManager.Play("sfx_wing_piece");
            Destroy(gameObject);
        }
    }
}
