using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Sprite litSprite;   // workbench_lit: shown once Icarus reaches the bench

    // Start is called before the first frame update
    void Start()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            FindObjectOfType<LevelManager>().currentCheckpoint = gameObject;
            if (litSprite != null)
            {
                GetComponent<SpriteRenderer>().sprite = litSprite;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
