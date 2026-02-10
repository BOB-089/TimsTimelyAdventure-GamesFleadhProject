using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.Rendering.DebugUI;
using System.Collections;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private bool swordEquiped = true;
    private bool firstSlash = true;

    [SerializeField] private float playerSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 2f;
    private float activePlayerSpeed;
    private bool running = false;
    private Vector2 movement;

    [HideInInspector] public bool rolling = false;
    [SerializeField] private float rollForce = 10f;

    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float jumpReleaseMultiplier = 0.5f;
    private bool isJumping = false;
    private bool jumpPressed = false;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;
    [SerializeField] private float coyoteTime = 0.1f;
    private float coyoteTimeCounter;
    private bool justLanded = false;
    
    [SerializeField] private int slashDamage = 5;
    [SerializeField] private int thrustDamage = 10;
    private Collider2D[] inAttackHitBox = new Collider2D[50];
    private int amountInAttackHitBox;
    private ContactFilter2D filter = new ContactFilter2D();
    private Health Health;
    private Collider2D slash1HitBox;
    private Collider2D slash2HitBox;
    private Collider2D thrustHitBox;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer playerSR;
    private Transform groundCheck;

    private float regenTimer;
    [HideInInspector] public bool regenGem;

    private GameObject pauseMenu;
    public PauseMenu pauseMenuScript;
    [HideInInspector] public bool paused;

    [HideInInspector] public bool boughtDash;
    private bool dashing = false;
    [SerializeField] private float dashForce = 5f;

    private AudioSource mainAudioSource;
    [SerializeField] private AudioClip[] steps;
    [SerializeField] private AudioClip[] slash;
    [SerializeField] private AudioClip thrust;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip land;

    private Vector2 mousePos;

    public static Player Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // kill duplicate
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    void Start()
    {
        mainAudioSource = transform.Find("MainAudioSource").GetComponent<AudioSource>();
        activePlayerSpeed = playerSpeed;
        slash1HitBox = transform.Find("Slash1HitBox").GetComponent<Collider2D>();
        slash2HitBox = transform.Find("Slash2HitBox").GetComponent<Collider2D>();
        thrustHitBox = transform.Find("ThrustHitBox").GetComponent<Collider2D>();
        groundCheck = transform.Find("GroundCheck").transform;
        rb = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        playerSR = gameObject.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        pauseMenuScript = GameObject.Find("PlayerUI").GetComponent<PauseMenu>();
        if (paused) { return; }
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        /*if (mousePos.x < this.transform.position.x)
        {
            playerSR.flipX = true;
        }
        else
        {
            playerSR.flipX = false;
        }*/

        if (movement.x != 0) { playerSR.flipX = movement.x < 0; }

        if (movement != Vector2.zero)
        {
            if (running)
            {
                animator.SetBool("Running", true);
                animator.SetBool("Walking", false);
            }
            else
            {
                animator.SetBool("Walking", true);
                animator.SetBool("Running", false);
            }
        }
        else
        {
            animator.SetBool("Walking", false);
            animator.SetBool("Running", false);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping && coyoteTimeCounter > 0f) 
        { jumpPressed = true; }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame && isJumping)
        {
            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpReleaseMultiplier);
            }
            isJumping = false;
        }
    }

    private void FixedUpdate()
    {
        if (paused) { return; }
        if (!rolling)
        {
            rb.linearVelocity = new Vector2(movement.x * activePlayerSpeed, rb.linearVelocity.y);

            if (Keyboard.current.shiftKey.isPressed)
            {
                if (!running)
                {
                    activePlayerSpeed *= sprintMultiplier;
                    running = true;
                }
            }
            else
            {
                if (running)
                {
                    activePlayerSpeed /= sprintMultiplier;
                    running = false;
                }
            }
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded) 
        {
            if (justLanded && coyoteTimeCounter < -0.1f) { mainAudioSource.PlayOneShot(steps[Random.Range(0, 3)]); justLanded = false; } //movementAudioSource.PlayOneShot(land);
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
            justLanded = true;
        }

        if (jumpPressed && !isJumping && coyoteTimeCounter > 0f)
        {
            mainAudioSource.PlayOneShot(jump, 2f);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isJumping = true;
            animator.SetTrigger("Jump");
            coyoteTimeCounter = 0;
            jumpPressed = false;
        }

        if (regenGem && (regenTimer += Time.deltaTime) >= 1f) { GetComponent<Health>().health++; regenTimer = 0f; }
    }

    void OnMove(InputValue movePosition) { if (paused) { return; } movement = new Vector2(movePosition.Get<Vector2>().x, 0f); }

    void step() { if (isGrounded) { mainAudioSource.PlayOneShot(steps[Random.Range(0, 3)]); } }

    void OnAttack()
    {
        if (paused) { return; }
        if (swordEquiped && !rolling)
        {
            if (firstSlash)
            {
                animator.SetTrigger("Slash1");
                firstSlash = false;
            }
            else
            {
                animator.SetTrigger("Slash2");
                firstSlash = true;
            }
        }
    }

    void SlashDamage() 
    {

        if (firstSlash)
        {
            mainAudioSource.PlayOneShot(slash[0]);
            amountInAttackHitBox = slash1HitBox.Overlap(filter, inAttackHitBox);
        }
        else
        {
            mainAudioSource.PlayOneShot(slash[1]);
            amountInAttackHitBox = slash2HitBox.Overlap(filter, inAttackHitBox);
        }

        for (int i = 0; i < amountInAttackHitBox; i++)
        {
            Health = inAttackHitBox[i].GetComponent<Health>();
            if (Health != null) { Health.Hit(slashDamage); }
        }
    }

    void ThrustDamage()
    {
        mainAudioSource.PlayOneShot(thrust);
        amountInAttackHitBox = thrustHitBox.Overlap(filter, inAttackHitBox);

        for (int i = 0; i < amountInAttackHitBox; i++)
        {
            Health = inAttackHitBox[i].GetComponent<Health>();
            if (Health != null) { Health.Hit(thrustDamage); }
        }
    }

    void OnDash() // Right Mouse Button
    {
        if (paused) { return; }
        if (boughtDash) 
        {
            if (!dashing)
            {
                dashing = true;
                rolling = true;
                mainAudioSource.PlayOneShot(jump, 5f);
                float direction = playerSR.flipX ? -1f : 1f;
                rb.AddForce(Vector2.right * direction * dashForce, ForceMode2D.Impulse);
                animator.SetTrigger("Dash");
            }
        }
    }

    void DashEnd() { dashing = false; rolling = false; }

    void OnRoll() //Left Alt
    {
        if (paused) { return; }
        if (!rolling)
        {
            rolling = true;
            mainAudioSource.PlayOneShot(jump, 2f);
            rb.AddForce(movement * rollForce, ForceMode2D.Impulse);
            if (rb.linearVelocity == Vector2.zero)
            {
                float direction = playerSR.flipX ? -1f : 1f;
                rb.AddForce(Vector2.right * direction * playerSpeed, ForceMode2D.Impulse);
            }
            animator.SetTrigger("Roll");
        }
    }

    void RollEnd() { rolling = false; }

    void OnPause() { if (!paused) { pauseMenuScript.pause(); } else { pauseMenuScript.unpause(); } }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag.Equals("EndGame") && (GameObject.Find("ExecutionerBoss") == null || GameObject.Find("ExecutionerBoss").GetComponent<Health>().health <= 0))
        {
            StartCoroutine(EndGame());
            GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
            GetComponent<PlayerInventory>().enabled = false;
        }
    }

    IEnumerator EndGame()
    {
        yield return 5f;
        SceneManager.LoadScene("End");
    }
}