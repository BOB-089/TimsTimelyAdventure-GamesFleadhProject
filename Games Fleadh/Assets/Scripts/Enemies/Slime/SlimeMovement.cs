using UnityEngine;

public class SlimeMovement : MonoBehaviour
{
    [SerializeField] private float jumpUpwardForce = 6f;
    [SerializeField] private float jumpHorizontalForce = 2f;
    [SerializeField] private float jumpInterval = 2f;
    private float jumpTimer;
    private SlimeManager slimeManager;
    private Rigidbody2D rb;
    private Collider2D groundCheck;
    private Collider2D groundAheadCheck;

    void Start()
    {
        slimeManager = GetComponent<SlimeManager>();
        rb = GetComponent<Rigidbody2D>();
        jumpTimer = jumpInterval;
        groundAheadCheck = transform.Find("GroundAheadCheck").GetComponent<Collider2D>();
        groundCheck = transform.Find("GroundCheck").GetComponent<Collider2D>();
    }

    void Update()
    {
        if (slimeManager.frozen) { return; }
        if (groundCheck.IsTouchingLayers(LayerMask.GetMask("Ground"))) { jumpTimer -= Time.deltaTime; }
        if (jumpTimer <= 0f)
        {
            if (groundAheadCheck.IsTouchingLayers(LayerMask.GetMask("Ground")))
            {
                Jump();
            }
            else 
            {
                transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
            }
            jumpTimer = jumpInterval;
        }
    }

    public void Jump()
    {
        float direction = transform.localScale.x;
        Vector2 jumpForce = new Vector2(direction * jumpHorizontalForce, jumpUpwardForce);
        rb.AddForce(jumpForce, ForceMode2D.Impulse);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (slimeManager.frozen) { return; }
        if (collision.CompareTag("Player"))
        {
            Vector3 scale = transform.localScale;
            scale.x = collision.transform.position.x > transform.position.x ? 1f : -1f;
            transform.localScale = scale;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (slimeManager.frozen) { return; }
        if (collision.collider.CompareTag("Player"))
        {
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (slimeManager.frozen) { return; }
        if (collision.collider.CompareTag("Player"))
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
}