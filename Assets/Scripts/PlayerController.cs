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
    public float attackRange = 0.9f;
    private float attackingUntil;
    private bool usedDoubleJump;
    private float doubleJumpUntil;

    public bool hasDoubleJump = true;
    public bool hasAirDash;
    public bool hasWindSlash;
    public bool hasGlide;
    public bool hasWingBeat;
    public bool hasCrownPiece;

    public KeyCode dashKey = KeyCode.LeftShift;
    public KeyCode windSlashKey = KeyCode.L;
    public KeyCode upKey = KeyCode.W;

    public float dashSpeed = 18f;
    public float dashTime = 0.15f;
    public float dashCooldown = 0.6f;
    public float glideFallSpeed = 1.5f;
    public float updraftSpeed = 5f;
    public bool inUpdraft;
    public float wingBeatSpeed = 16f;
    public float wingBeatTime = 0.25f;

    public Transform shootingPoint;
    public GameObject windSlashPrefab;
    public float windSlashCooldown = 0.5f;

    public SpriteRenderer sr;
    private Rigidbody2D rb;
    private PlayerStats stats;
    private float normalGravity;

    private bool canDash = true;
    private bool canWingBeat = true;
    private bool isDashing;
    private bool isWingBeating;
    private bool isGliding;
    private float actionTimer;
    private float windSlashTimer;
    private float dashTimer;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        stats = GetComponent<PlayerStats>();
        normalGravity = rb.gravityScale;
    }
    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, WhatIsGround);
    }

    void Update()
    {
        anim.SetFloat ( "Height", GetComponent<Rigidbody2D>().velocity.y);
        anim.SetBool("isGrounded", isGrounded);
        windSlashTimer -= Time.deltaTime;
        dashTimer -= Time.deltaTime;

        if (isGrounded) usedDoubleJump = false;

        if (isGrounded && !isDashing && !isWingBeating)
        {
            canDash = true;
            canWingBeat = true;
        }

        if (isDashing || isWingBeating)
        {
            anim.SetFloat("Height", 0);
            actionTimer -= Time.deltaTime;
            if (actionTimer <= 0)
            {
                EndAction();
            }
            return;
        }

        if(Input.GetKeyDown(Spacebar)&& isGrounded){
            Jump();
        }
        else if (Input.GetKeyDown(Spacebar) && hasWingBeat && canWingBeat && Input.GetKey(upKey))
        {
            StartWingBeat();
            return;
        }
        else if (Input.GetKeyDown(Spacebar) && hasDoubleJump && !usedDoubleJump)
        {
            Jump();
            usedDoubleJump = true;
            anim.Play("IcarusDoubleJump", 0, 0f);
            doubleJumpUntil = Time.time + 0.3f;
        }
        if (Time.time < doubleJumpUntil)
        {
            anim.SetFloat("Height", 0);
        }
        if (doubleJumpUntil > 0 && Time.time >= doubleJumpUntil)
        {
            doubleJumpUntil = 0;
            anim.Play("Jump");
        }

        if (Input.GetKeyDown(dashKey) && hasAirDash && canDash && dashTimer <= 0)
        {
            StartDash();
            return;
        }

        if (Input.GetKeyDown(windSlashKey) && hasWindSlash && windSlashTimer <= 0)
        {
            WindSlash();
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

        bool glideNow = hasGlide && !isGrounded && Input.GetKey(Spacebar) && (rb.velocity.y < 0 || inUpdraft);
        if (glideNow)
        {
            if (inUpdraft) rb.velocity = new Vector2(rb.velocity.x, updraftSpeed);
            else rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -glideFallSpeed));
            anim.SetFloat("Height", 0);
            if (Time.time >= attackingUntil) anim.Play("IcarusGlide");
        }
        else if (isGliding)
        {
            anim.Play("Jump", 0, 0f);
        }
        isGliding = glideNow;

        if (Input.GetKeyDown(AttackKey) && Time.time >= attackingUntil)
        {
            anim.Play("IcarusAttack", 0, 0f);
            AudioManager.Play("sfx_sword_slash");
            attackingUntil = Time.time + 0.3f;
            float facing = 1;
            if (sr.flipX) facing = -1;
            Vector2 swordPoint = (Vector2)transform.position + new Vector2(facing * 0.8f, 0.75f);
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(swordPoint, attackRange))
            {
                if (hit.isTrigger) continue;   
                HopliteEnemy hoplite = hit.GetComponent<HopliteEnemy>();
                if (hoplite != null) hoplite.TakeHit(transform.position);
                LaurelArcher archer = hit.GetComponent<LaurelArcher>();
                if (archer != null) archer.TakeHit();
                HelionBoss helion = hit.GetComponent<HelionBoss>();
                if (helion != null) helion.TakeHit();
                ApolloBoss apollo = hit.GetComponent<ApolloBoss>();
                if (apollo != null) apollo.TakeHit();
                GildedSentinel sentinel = hit.GetComponent<GildedSentinel>();
                if (sentinel != null) sentinel.TakeHit(transform.position);
                ColossusCore core = hit.GetComponent<ColossusCore>();
                if (core != null) core.TakeHit();
                EmberHarpy harpy = hit.GetComponent<EmberHarpy>();
                if (harpy != null) harpy.TakeHit();
                Chorister chorister = hit.GetComponent<Chorister>();
                if (chorister != null) chorister.TakeHit();
                DiscordantMuse muse = hit.GetComponent<DiscordantMuse>();
                if (muse != null) muse.TakeHit();
                BroodMother brood = hit.GetComponent<BroodMother>();
                if (brood != null) brood.TakeHit();
                PythonSpawn snake = hit.GetComponent<PythonSpawn>();
                if (snake != null) snake.TakeHit();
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
        AudioManager.Play("sfx_jump");
        GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jumpHeight);
    }

    void StartDash()
    {
        AudioManager.Play("sfx_dash");
        canDash = false;
        dashTimer = dashCooldown;
        isDashing = true;
        if (stats != null) stats.dashInvincible = true;
        actionTimer = dashTime;
        rb.gravityScale = 0;
        float direction = 1;
        if (sr.flipX) direction = -1;
        rb.velocity = new Vector2(direction * dashSpeed, 0);
        anim.Play("IcarusDash", 0, 0f);
    }

    void StartWingBeat()
    {
        AudioManager.Play("sfx_dash");
        canWingBeat = false;
        isWingBeating = true;
        actionTimer = wingBeatTime;
        rb.gravityScale = 0;
        rb.velocity = new Vector2(0, wingBeatSpeed);
        anim.Play("IcarusWingBeat", 0, 0f);
    }

    void EndAction()
    {
        isDashing = false;
        isWingBeating = false;
        if (stats != null) stats.dashInvincible = false;
        rb.gravityScale = normalGravity;
        rb.velocity = Vector2.zero;
        if (isGrounded) anim.Play("Idle", 0, 0f);
        else anim.Play("Jump", 0, 0f);
    }

    void WindSlash()
    {
        windSlashTimer = windSlashCooldown;
        AudioManager.Play("sfx_sword_slash");

        Vector3 point = shootingPoint.localPosition;
        point.x = Mathf.Abs(point.x);
        if (sr.flipX) point.x = -point.x;
        shootingPoint.localPosition = point;

        Instantiate(windSlashPrefab, shootingPoint.position, shootingPoint.rotation);

        anim.Play("IcarusAttack", 0, 0f);
        attackingUntil = Time.time + 0.3f;
    }

    public void UnlockAbility(string abilityName)
    {
        switch (abilityName)
        {
            case "doubleJump": hasDoubleJump = true; break;
            case "airDash":    hasAirDash = true;    break;
            case "windSlash":  hasWindSlash = true;  break;
            case "glide":      hasGlide = true;      break;
            case "wingBeat":   hasWingBeat = true;   break;
            case "crown":      hasCrownPiece = true; break;
        }
    }
}
