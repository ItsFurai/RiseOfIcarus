using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // static so the values carry over between levels (Lab 7)
    public static int health = 5;
    public static int maxHealth = 5;
    public static int score = 0;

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
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (isImmune == true)
        {
            SpriteFlicker();
            immunityTime = immunityTime + Time.deltaTime;
            if (immunityTime >= immunityDuration)
            {
                isImmune = false;
                sr.enabled = true;
            }
        }
    }

    void SpriteFlicker()
    {
        if (flickerTime < flickerDuration)
        {
            flickerTime = flickerTime + Time.deltaTime;
        }
        else if (flickerTime >= flickerDuration)
        {
            sr.enabled = !(sr.enabled);
            flickerTime = 0;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isImmune == false && dashInvincible == false)
        {
            health = health - damage;
            if (health < 0)
                health = 0;

            if (health == 0)
            {
                // out of health: go back to the last workbench with full health
                FindObjectOfType<LevelManager>().RespawnPlayer();
                health = maxHealth;
            }

            Debug.Log("Player Health:" + health.ToString());

            isImmune = true;
            immunityTime = 0f;
        }
    }
}
