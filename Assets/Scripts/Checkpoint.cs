using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Sprite litSprite;

    void Start()
    {
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            LevelManager level = FindObjectOfType<LevelManager>();
            if (level.currentCheckpoint != gameObject) AudioManager.Play("sfx_checkpoint");
            level.currentCheckpoint = gameObject;
            if (litSprite != null)
            {
                GetComponent<SpriteRenderer>().sprite = litSprite;
            }
        }
    }

    void Update()
    {
    }
}
