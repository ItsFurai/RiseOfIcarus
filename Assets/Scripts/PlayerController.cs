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

    // ---------- Wing abilities ----------
    [Header("Unlocked abilities")]
    public bool hasDoubleJump = true;   // Level 1 reward
    public bool hasAirDash;             // Level 2 reward
    public bool hasWindSlash;           // Level 3 reward
    public bool hasGlide;               // Level 4 reward
    public bool hasWingBeat;            // Level 5 reward
    public bool hasCrownPiece;          // Level 6: no new move, the wings are complete

    [Header("Ability keys")]
    public KeyCode dashKey = KeyCode.LeftShift;
    public KeyCode windSlashKey = KeyCode.L;
    public KeyCode upKey = KeyCode.W;   // hold W + Space in the air = wing beat

    [Header("Ability settings")]
    public float dashSpeed = 18f;
    public float dashTime = 0.15f;
    public float glideFallSpeed = 1.5f;  // the fastest the player falls while gliding
    public float wingBeatSpeed = 16f;
    public float wingBeatTime = 0.25f;

    [Header("Wind Slash")]
    public Transform shootingPoint;      // empty child of the player, placed near the hand
    public GameObject windSlashPrefab;   // the projectile prefab (has the WindSlash script)
    public float windSlashCooldown = 0.5f;

    public SpriteRenderer sr;            // public so the Wind Slash bullet can read flipX
    private Rigidbody2D rb;
    private PlayerStats stats;
    private float normalGravity;

    private bool canDash = true;
    private bool canWingBeat = true;
    private bool isDashing;
    private bool isWingBeating;
    private bool isGliding;
    private float actionTimer;           // counts down during a dash or wing beat
    private float windSlashTimer;        // counts down the Wind Slash cooldown

    // Start is called before the first frame update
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

    // Update is called once per frame
    void Update()
    {
        anim.SetFloat ( "Height", GetComponent<Rigidbody2D>().velocity.y);
        anim.SetBool("isGrounded", isGrounded);
        windSlashTimer -= Time.deltaTime;

        if (isGrounded) usedDoubleJump = false;

        // touching the ground refills the dash and the wing beat
        if (isGrounded && !isDashing && !isWingBeating)
        {
            canDash = true;
            canWingBeat = true;
        }

        // while dashing or wing beating the player can't steer, so just wait for it to end
        if (isDashing || isWingBeating)
        {
            anim.SetFloat("Height", 0);   // so the Jump arrow doesn't cut the animation off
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
        // wing beat: W + Space in the air (checked before the double jump so it never wastes it)
        else if (Input.GetKeyDown(Spacebar) && hasWingBeat && canWingBeat && Input.GetKey(upKey))
        {
            StartWingBeat();
            return;
        }
        // double jump: one extra jump in the air
        else if (Input.GetKeyDown(Spacebar) && hasDoubleJump && !usedDoubleJump)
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

        // ----- Air dash -----
        if (Input.GetKeyDown(dashKey) && hasAirDash && canDash)
        {
            StartDash();
            return;
        }

        // ----- Wind Slash -----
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

        // ----- Glide: hold Space while falling -----
        bool glideNow = hasGlide && !isGrounded && Input.GetKey(Spacebar) && rb.velocity.y < 0;
        if (glideNow)
        {
            // never fall faster than glideFallSpeed
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -glideFallSpeed));
            anim.SetFloat("Height", 0);
            if (!isGliding) PlayAnim("IcarusGlide");
        }
        else if (isGliding && !isGrounded)
        {
            PlayAnim("Jump");   // glide just ended in the air
        }
        isGliding = glideNow;

        // sword attack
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

    // ---------- Abilities ----------

    void StartDash()
    {
        AudioManager.Play("sfx_dash");
        canDash = false;          // refilled when touching the ground
        isDashing = true;
        if (stats != null) stats.dashInvincible = true;   // the dash dodges hits
        actionTimer = dashTime;
        rb.gravityScale = 0;      // fly straight, no falling
        float direction = 1;
        if (sr.flipX) direction = -1;
        rb.velocity = new Vector2(direction * dashSpeed, 0);
        PlayAnim("IcarusDash");
    }

    void StartWingBeat()
    {
        AudioManager.Play("sfx_dash");
        canWingBeat = false;      // refilled when touching the ground
        isWingBeating = true;
        actionTimer = wingBeatTime;
        rb.gravityScale = 0;
        rb.velocity = new Vector2(0, wingBeatSpeed);
        PlayAnim("IcarusWingBeat");
    }

    // called when a dash or wing beat runs out of time
    void EndAction()
    {
        isDashing = false;
        isWingBeating = false;
        if (stats != null) stats.dashInvincible = false;
        rb.gravityScale = normalGravity;
        rb.velocity = Vector2.zero;
        if (isGrounded) PlayAnim("Idle");
        else PlayAnim("Jump");
    }

    void WindSlash()
    {
        windSlashTimer = windSlashCooldown;
        AudioManager.Play("sfx_sword_slash");

        // keep the shooting point on the side the player is facing
        Vector3 point = shootingPoint.localPosition;
        point.x = Mathf.Abs(point.x);
        if (sr.flipX) point.x = -point.x;
        shootingPoint.localPosition = point;

        // bullet prefab + position and rotation of the shooting point
        Instantiate(windSlashPrefab, shootingPoint.position, shootingPoint.rotation);

        // reuses the attack timer so the animation goes back to Idle afterwards
        PlayAnim("IcarusWindSlash");
        attackingUntil = Time.time + 0.3f;
    }

    // plays an animation only if the Animator has a state with that name,
    // so there are no warnings for animations you haven't made yet
    void PlayAnim(string stateName)
    {
        if (anim.HasState(0, Animator.StringToHash(stateName)))
        {
            anim.Play(stateName, 0, 0f);
        }
    }

    // Call this when a wing piece is picked up, e.g. player.UnlockAbility("glide");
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
