using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpHeight;
    public KeyCode Spacebar;
    public KeyCode L;
    public KeyCode R;
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask WhatIsGround;
    private  bool isGrounded;
    private Animator anim;
    public KeyCode AttackKey = KeyCode.K;
    public float attackRange = 0.9f;   // reach of the sword in front of Icarus
    private float attackingUntil;
    private bool usedDoubleJump;
    private float doubleJumpUntil;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, WhatIsGround);
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetFloat ( "Height", GetComponent<Rigidbody2D>().velocity.y);
        anim.SetBool("isGrounded", isGrounded);
        if (isGrounded) usedDoubleJump = false;
        if(Input.GetKeyDown(Spacebar)&& isGrounded){
            Jump();

        }
        // double jump: one extra jump in the air
        else if (Input.GetKeyDown(Spacebar) && !usedDoubleJump)
        {
            Jump();
            usedDoubleJump = true;
            anim.Play("IcarusDoubleJump", 0, 0f);
            doubleJumpUntil = Time.time + 0.3f;
        }
        // while the flip plays, hide Height so the Jump arrow doesn't cut it off
        if (Time.time < doubleJumpUntil)
        {
            anim.SetFloat("Height", 0);
        }
        // flip finished: back to the normal jump/fall animation
        if (doubleJumpUntil > 0 && Time.time >= doubleJumpUntil)
        {
            doubleJumpUntil = 0;
            anim.Play("Jump");
        }
        if (Input.GetKey(L))
        {
            anim.SetFloat ("Speed", Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));
            GetComponent<Rigidbody2D>().velocity = new Vector2(-moveSpeed, GetComponent<Rigidbody2D>().velocity.y);
            if(GetComponent<SpriteRenderer>()!=null)
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }
        }
        if (Input.GetKey(R))
        {
            anim.SetFloat ("Speed", Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));
            GetComponent<Rigidbody2D>().velocity = new Vector2(moveSpeed, GetComponent<Rigidbody2D>().velocity.y);
            if(GetComponent<SpriteRenderer>()!=null)
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }
        }
        if (!Input.GetKey(L) && !Input.GetKey(R))
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(0, GetComponent<Rigidbody2D>().velocity.y);
        }
        anim.SetFloat("Speed", Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));

        // sword attack
        if (Input.GetKeyDown(AttackKey) && Time.time >= attackingUntil)
        {
            anim.Play("IcarusAttack", 0, 0f);
            attackingUntil = Time.time + 0.3f;
            float facing = GetComponent<SpriteRenderer>().flipX ? -1 : 1;
            Vector2 swordPoint = (Vector2)transform.position + new Vector2(facing * 0.8f, 0.75f);
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(swordPoint, attackRange))
            {
                if (hit.isTrigger) continue;   
                HopliteEnemy hoplite = hit.GetComponent<HopliteEnemy>();
                if (hoplite != null) hoplite.TakeHit(transform.position);
                LaurelArcher archer = hit.GetComponent<LaurelArcher>();
                if (archer != null) archer.TakeHit();
            }
        }
      
        if (attackingUntil > 0 && Time.time >= attackingUntil)
        {
            attackingUntil = 0;
            anim.Play("Idle");
        }
    }
    void Jump()
    {
        GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jumpHeight);
    }

}
