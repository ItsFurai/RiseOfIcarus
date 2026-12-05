using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint; // so we can update the current checkpoint from within Unity

    private Vector3 startPosition;

    // Use this for initialization
    void Start()
    {
        // if no workbench was used yet, the player respawns where the level began
        CurrentCheckpoint = null;
        startPosition = FindObjectOfType<PlayerController>().transform.position;
    }

    public void RespawnPlayer()
    {
        PlayerController player = FindObjectOfType<PlayerController>();

        // move the player to the last workbench he used
        if (CurrentCheckpoint != null)
        {
            player.transform.position = CurrentCheckpoint.transform.position;
        }
        else
        {
            player.transform.position = startPosition;
        }

        // stop any leftover movement
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
    }
}
