using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Put this on each workbench (needs a trigger Collider2D).
public class Checkpoint : MonoBehaviour
{
    public KeyCode interactKey = KeyCode.E;
    private bool playerInRange = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playerInRange = false;
        }
    }

    void Update()
    {
        // pressing E at the workbench saves the checkpoint and refills health
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            FindObjectOfType<LevelManager>().CurrentCheckpoint = gameObject;
            PlayerStats.health = PlayerStats.maxHealth;
            Debug.Log("Checkpoint saved, health refilled");
        }
    }
}
