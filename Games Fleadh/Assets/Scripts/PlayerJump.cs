using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float jumpReleaseMultiplier = 0.5f;
    [SerializeField] private float coyoteTime = 0.1f;
    private float coyoteTimeCounter;
    [SerializeField] private float jumpBufferTime = 0.1f;
    private float jumpBufferCounter;
    private bool isJumping = false;
    private bool jumpReleased = false;
    private bool jumpShortened = false;
    private bool wasAirborne = false;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundLayer;
    private Transform groundCheck;
    private PlayerManager playerManager;
    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource mainAudioSource;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip land;

    private void Start()
    {
        groundCheck = transform.Find("GroundCheck").transform;
        playerManager = GetComponent<PlayerManager>();
        rb = playerManager.rb;
        animator = playerManager.animator;
        mainAudioSource = playerManager.mainAudioSource;
    }

    private void Update()
    {
        
        if (Keyboard.current.spaceKey.wasPressedThisFrame) //Jump buffering
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else if (jumpBufferCounter > 0) { jumpBufferCounter -= Time.deltaTime; }
        
        if (Keyboard.current.spaceKey.wasReleasedThisFrame) { jumpReleased = true; } //Jump Release
    }

    private void FixedUpdate()
    {
        playerManager.grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (playerManager.grounded) //Landing
        {
            isJumping = false; 
            jumpReleased = false; 
            jumpShortened = false;
            coyoteTimeCounter = coyoteTime;
            if (wasAirborne) 
            {
                mainAudioSource.PlayOneShot(land, Mathf.InverseLerp(0f, 10f, Mathf.Abs(rb.linearVelocity.y)));
                wasAirborne = false; 
            }
        }
        else //Coyote CountDown while airborne
        {
            if (coyoteTimeCounter > 0) { coyoteTimeCounter -= Time.deltaTime; }
            wasAirborne = true;
        }
        
        if (!isJumping && coyoteTimeCounter > 0f && jumpBufferCounter > 0) //Jump
        {
            mainAudioSource.PlayOneShot(jump, 2f);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isJumping = true;
            animator.SetTrigger("Jump");
            coyoteTimeCounter = 0;
        }
        
        if(jumpReleased && isJumping && !jumpShortened) //Shorten Jump
        {
            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpReleaseMultiplier);
            }
            jumpShortened = true;
            jumpReleased = false;
        }
    }

    private void OnDrawGizmos() //Show groundCheck radius in SceneView
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}