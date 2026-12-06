using UnityEngine;

// Wing piece pickup. Level 2's piece unlocks the air dash.
public class WingPiece : MonoBehaviour
{
    public string unlocks = "airDash";   // doubleJump, airDash, windSlash, glide or wingBeat

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<PlayerController>().UnlockAbility(unlocks);
            AudioManager.Play("sfx_wing_piece");
            Destroy(gameObject);
        }
    }
}
