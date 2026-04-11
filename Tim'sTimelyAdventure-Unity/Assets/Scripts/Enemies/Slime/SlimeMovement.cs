using UnityEditor.VersionControl;
using UnityEngine;

public class SlimeMovement : MonoBehaviour
{
    [SerializeField] private float jumpUpwardForce = 6f;
    [SerializeField] private float jumpHorizontalForce = 2f;
    [SerializeField] private float jumpInterval = 2f;
    private float jumpTimer;
    private bool grounded = false;
    private bool wasGrounded = true;
    [HideInInspector] public bool dead;

    private GameObject player;
    private SlimeManager slimeManager;
    private Rigidbody2D rb;
    private Collider2D groundCheck;
    private Collider2D groundAheadCheck;
    private Collider2D wallCheck; 
    private Collider2D agroZone;
    private Animator animator;
    private AudioSource audioSource;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip land;

    void Start()
    {
        player = GameObject.Find("Player");
        slimeManager = GetComponent<SlimeManager>();
        rb = GetComponent<Rigidbody2D>();
        jumpTimer = jumpInterval;
        groundCheck = transform.Find("GroundCheck").GetComponent<Collider2D>();
        groundAheadCheck = transform.Find("GroundAheadCheck").GetComponent<Collider2D>();
        wallCheck = transform.Find("WallCheck").GetComponent<Collider2D>();
        agroZone = transform.Find("AgroZone").GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        audioSource = transform.Find("AudioSource").GetComponent<AudioSource>();
    }

    void Update()
    {
        if (dead || slimeManager.frozen) return;

        if (agroZone.IsTouchingLayers(LayerMask.GetMask("Player"))) { Chase(); }

        grounded = groundCheck.IsTouchingLayers(LayerMask.GetMask("Ground"));

        if (!wasGrounded && grounded)
        {
            animator.SetTrigger("Land");
            audioSource.PlayOneShot(land);
        }

        wasGrounded = grounded;

        if (grounded) { jumpTimer -= Time.deltaTime; }

        if (jumpTimer <= 0f)
        {
            bool groundAhead = groundAheadCheck.IsTouchingLayers(LayerMask.GetMask("Ground"));
            bool wallAhead = wallCheck.IsTouchingLayers(LayerMask.GetMask("Ground"));

            if (grounded && groundAhead && !wallAhead)
            {
                Jump();
            }
            else
            {
                Vector3 scale = transform.localScale;
                scale.x *= -1f;
                transform.localScale = scale;
            }

            jumpTimer = jumpInterval;
        }
    }

    public void Jump()
    {
        animator.SetTrigger("Jump");
        audioSource.PlayOneShot(jump);
        Vector2 moveAxis = slimeManager.moveAxis;
        Vector2 gravityDir = slimeManager.gravityDirection;
        float facing = Mathf.Sign(transform.localScale.x);
        Vector2 horizontal = moveAxis * facing * jumpHorizontalForce;
        Vector2 vertical = -gravityDir * jumpUpwardForce;
        rb.AddForce(horizontal + vertical, ForceMode2D.Impulse);
    }

    void Chase()
    {
        if (dead || slimeManager.frozen) return;

        Vector2 toPlayer = (player.transform.position - transform.position).normalized;
        float playerDirectionOnAxis = Vector2.Dot(toPlayer, slimeManager.moveAxis);
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Sign(playerDirectionOnAxis) * Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (dead || slimeManager.frozen) return;

        if (collision.collider.CompareTag("Player"))
        {
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (dead || slimeManager.frozen) return;

        if (collision.collider.CompareTag("Player"))
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
}
