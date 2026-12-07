using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadlyFall : MonoBehaviour
{
    void Start()
    {
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            AudioManager.Play("sfx_hurt");
            FindObjectOfType<LevelManager>().RespawnPlayer();
        }
    }

    void Update()
    {
    }
}
