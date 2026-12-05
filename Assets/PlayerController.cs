using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // ---------- Your original fields ----------
    public float moveSpeed;
    public float jumpHeight;
    public KeyCode Spacebar;
    public KeyCode L;   // move left key (set to A in the Inspector)
    public KeyCode R;   // move right key (set to D in the Inspector)
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask WhatIsGround;
    private bool isGrounded;
    private Animator anim;

    // ---------- Abilities (tick these in the Inspector to test, or unlock them in-game) ----------
    [Header("Unlocked abilities")]
    public bool hasDoubleJump;   // Level 1 reward
    public bool hasAirDash;      // Level 2 reward
    public bool hasWindSlash;    // Level 3 reward
    public bool hasGlide;        // Level 4 reward
    public bool hasWingBeat;     // Level 5 reward

    // ---------- New keys ----------
    [Header("Ability keys")]
    public KeyCode dashKey = KeyCode.LeftShift;
    public KeyCode windSlashKey = KeyCode.L;
    public KeyCode upKey = KeyCode.W;   // hold W + Space in the air = wing beat

    // ---------- Ability settings ----------
    [Header("Ability settings")]
    public int maxExtraJumps = 1;        // double jump = 1 extra jump
    public float dashSpeed = 18f;
    public float dashTime = 0.15f;
    public float glideFallSpeed = 1.5f;  // the slowest the player falls while gliding
    public float wingBeatSpeed = 16f;
    public float wingBeatTime = 0.25f;

    [Header("Wind Slash")]
    public Transform shootingPoint;      // empty child of the player, placed near the hand
    public GameObject windSlashPrefab;   // the projectile prefab (has the WindSlash script)
    public float windSlashCooldown = 0.5f;

    // ---------- Private state ----------
    private Rigidbody2D rb;
    private PlayerStats stats;
    public SpriteRenderer sr;            // public so the projectile can read flipX
    private bool facingRight = true;
    private float normalGravity;

    private int extraJumpsLeft;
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
        stats = GetComponent<PlayerStats>();
        sr = GetComponent<SpriteRenderer>();
        normalGravity = rb.gravityScale;
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, WhatIsGround);
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetFloat("Height", rb.velocity.y);
        anim.SetBool("isGrounded", isGrounded);

        windSlashTimer -= Time.deltaTime;

        // touching the ground refills the air moves
        if (isGrounded && !isDashing && !isWingBeating)
        {
            extraJumpsLeft = maxExtraJumps;
            canDash = true;
            canWingBeat = true;
        }

        // while dashing or wing beating the player can't steer, so just wait for it to end
        if (isDashing || isWingBeating)
        {
            actionTimer -= Time.deltaTime;
            if (actionTimer <= 0)
            {
                EndAction();
            }
            return;
        }

        // ----- Jump / double jump / wing beat (all use Space) -----
        if (Input.GetKeyDown(Spacebar))
        {
            if (isGrounded)
            {
                Jump();
            }
            else if (hasWingBeat && canWingBeat && Input.GetKey(upKey))
            {
                // W + Space in the air: wing beat comes first so it never wastes a double jump
                StartWingBeat();
                return;
            }
            else if (hasDoubleJump && extraJumpsLeft > 0)
            {
                extraJumpsLeft--;
                Jump();
            }
        }

        // ----- Dash -----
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

        // ----- Walking (your original code) -----
        if (Input.GetKey(L))
        {
            anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
            facingRight = false;
            if (sr != null)
            {
                sr.flipX = true;
            }
        }
        if (Input.GetKey(R))
        {
            anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
            facingRight = true;
            if (sr != null)
            {
                sr.flipX = false;
            }
        }
        // no key held: stop moving sideways
        if (!Input.GetKey(L) && !Input.GetKey(R))
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }

        // ----- Glide: hold Space while falling -----
        isGliding = hasGlide && !isGrounded && Input.GetKey(Spacebar) && rb.velocity.y < 0;
        if (isGliding)
        {
            // never fall faster than glideFallSpeed
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -glideFallSpeed));
        }
        anim.SetBool("isGliding", isGliding);

        // update Speed every frame so Running can go back to Idle
        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
    }

    // ---------- Abilities ----------

    void StartDash()
    {
        canDash = false;          // refilled when touching the ground
        isDashing = true;
        stats.dashInvincible = true;   // the dash dodges hits
        actionTimer = dashTime;
        rb.gravityScale = 0;      // fly straight, no falling
        float direction = facingRight ? 1 : -1;
        rb.velocity = new Vector2(direction * dashSpeed, 0);
        anim.SetTrigger("Dash");
    }

    void StartWingBeat()
    {
        canWingBeat = false;      // refilled when touching the ground
        isWingBeating = true;
        actionTimer = wingBeatTime;
        rb.gravityScale = 0;
        rb.velocity = new Vector2(0, wingBeatSpeed);
        anim.SetTrigger("WingBeat");
    }

    // called when a dash or wing beat runs out of time
    void EndAction()
    {
        isDashing = false;
        isWingBeating = false;
        stats.dashInvincible = false;
        rb.gravityScale = normalGravity;
        rb.velocity = Vector2.zero;
    }

    void WindSlash()
    {
        windSlashTimer = windSlashCooldown;

        // keep the shooting point on the side the player is facing
        Vector3 point = shootingPoint.localPosition;
        point.x = Mathf.Abs(point.x) * (facingRight ? 1 : -1);
        shootingPoint.localPosition = point;

        // same as the lab: bullet prefab + position and rotation of the shooting point
        Instantiate(windSlashPrefab, shootingPoint.position, shootingPoint.rotation);
        anim.SetTrigger("WindSlash");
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
        }
    }
}
