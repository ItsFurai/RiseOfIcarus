using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int health = 5;
    public int lives = 3;
    private float flickerTime = 0f;
    public float flickerDuration = 0.1f;
    private SpriteRenderer sr;
    public bool isImmune = false;
    private float immunityTime = 0f;
    public float immunityDuration = 1.5f;

    // set by PlayerController while dashing, so the dash dodges hits
    public bool dashInvincible = false;

    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    void SpriteFlicker()
    {
        if(flickerTime < flickerDuration)
        {
            flickerTime = flickerTime + Time.deltaTime;
        }
        else if (flickerTime >= flickerDuration)
        {
            sr.enabled = !sr.enabled;
            flickerTime = 0f;
        }
    }
    public void TakeDamage(int damage)
    {
        if(!isImmune && !dashInvincible)
        {
            health -= damage;
            AudioManager.Play("sfx_hurt");
            if(health <=0)
            health = 0;
            if(lives>0 && health == 0)
            {
                FindObjectOfType<LevelManager>().RespawnPlayer();
                health = 5;
                lives -= 1;
            }
            else if (lives ==0 && health == 0)
            {
                Debug.Log("Game Over");
                Destroy(this.gameObject);
            }

            // only start the immunity after a real hit (not when the dash dodged it)
            isImmune = true;
            immunityTime = 0f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(isImmune)
        {
            SpriteFlicker();
            immunityTime = immunityTime + Time.deltaTime;
            if(immunityTime >= immunityDuration)
            {
                isImmune = false;
                sr.enabled = true;
            }
        }
    }
}
