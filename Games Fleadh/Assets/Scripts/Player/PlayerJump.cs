using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] public float jumpForce = 8f;
    [SerializeField] private float jumpReleaseMultiplier = 0.5f;
    [SerializeField] private float coyoteTime = 0.1f;
    private float coyoteTimeCounter;
    [SerializeField] private float jumpBufferTime = 0.1f;
    private float jumpBufferCounter;
    private bool isJumping = false;
    private bool jumpReleased = false;
    private bool jumpShortened = false;
    private bool wasAirborne = false;
    private float gravityAxisVelocity;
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
        gravityAxisVelocity = Vector2.Dot(rb.linearVelocity, playerManager.gravityDirection); // Vector.Dot returns -1 if moving against gravity otherwise returns 1
        if (playerManager.grounded) //Landing
        {
            isJumping = false;
            jumpReleased = false;
            jumpShortened = false;
            coyoteTimeCounter = coyoteTime;
            if (wasAirborne)
            {
                animator.SetTrigger("Land");
                animator.ResetTrigger("Jump");
                mainAudioSource.PlayOneShot(land, Mathf.InverseLerp(0f, 10f, Mathf.Abs(gravityAxisVelocity)));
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
            rb.linearVelocity -= playerManager.gravityDirection * gravityAxisVelocity; // removes velocity along gravity axis for pure jump
            rb.AddForce(jumpForce * -playerManager.gravityDirection, ForceMode2D.Impulse);
            isJumping = true;
            animator.SetTrigger("Jump");
            coyoteTimeCounter = 0;
        }

        if (jumpReleased && isJumping && !jumpShortened) //Shorten Jump
        {
            if (gravityAxisVelocity < 0)
            {
                gravityAxisVelocity = Vector2.Dot(rb.linearVelocity, playerManager.gravityDirection); // update incase same frame jump and release
                rb.linearVelocity -= playerManager.gravityDirection * gravityAxisVelocity * jumpReleaseMultiplier;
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