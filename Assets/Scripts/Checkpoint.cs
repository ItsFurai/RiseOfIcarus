using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Sprite litSprite;
    public GameObject hint;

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
            if (hint != null) hint.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player" && hint != null) hint.SetActive(false);
    }

    void Update()
    {
    }
}
