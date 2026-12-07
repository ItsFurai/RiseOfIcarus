using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject currentCheckpoint;
    private Vector3 startPosition;
    void Start()
    {
        currentCheckpoint = null;
        startPosition = FindObjectOfType<PlayerController>().transform.position;
    }

    void Update()
    {
    }
    public void RespawnPlayer()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (currentCheckpoint != null)
        {
            player.transform.position = currentCheckpoint.transform.position;
        }
        else
        {
            player.transform.position = startPosition;   
        }
    }
}
