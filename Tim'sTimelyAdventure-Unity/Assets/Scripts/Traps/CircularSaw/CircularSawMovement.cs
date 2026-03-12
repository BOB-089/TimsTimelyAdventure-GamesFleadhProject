using UnityEngine;

public class CircularSawMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float stickForce = 0.5f;

    private Collider2D groundCheck;
    private Collider2D ceilingCheck;
    private Collider2D leftWallCheck;
    private Collider2D rightWallCheck;
    private Collider2D innerCornerCheck;
    private Rigidbody2D rb;
    private int groundMask;
    private bool released = false;
    private int directionSign = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        groundCheck = transform.Find("GroundCheck").GetComponent<Collider2D>();
        ceilingCheck = transform.Find("CeilingCheck").GetComponent<Collider2D>();
        leftWallCheck = transform.Find("LeftWallCheck").GetComponent<Collider2D>();
        rightWallCheck = transform.Find("RightWallCheck").GetComponent<Collider2D>();
        innerCornerCheck = transform.Find("InnerCornerCheck").GetComponent<Collider2D>();
        groundMask = LayerMask.GetMask("Ground");
    }

    void FixedUpdate()
    {
        directionSign = transform.localScale.x >= 0 ? 1 : -1;
        Collider2D actualLeftWallCheck = directionSign == 1 ? leftWallCheck : rightWallCheck;
        Collider2D actualRightWallCheck = directionSign == 1 ? rightWallCheck : leftWallCheck;

        Vector2 velocity = Vector2.zero;

        bool collidingGround = groundCheck.IsTouchingLayers(groundMask);
        bool collidingCeiling = ceilingCheck.IsTouchingLayers(groundMask);
        bool collidingLeft = actualLeftWallCheck.IsTouchingLayers(groundMask);
        bool collidingRight = actualRightWallCheck.IsTouchingLayers(groundMask);
        bool collidingInnerCorner = innerCornerCheck.IsTouchingLayers(groundMask);

        bool colliding = collidingGround || collidingCeiling || collidingLeft || collidingRight;

        rb.gravityScale = colliding ? 0f : 1f;

        if (collidingGround)
        {
            velocity += Vector2.right * directionSign;
            velocity += Vector2.down * stickForce;
        }

        if (collidingCeiling)
        {
            velocity += Vector2.left * directionSign;
            velocity += Vector2.up * stickForce;
        }

        if (collidingRight)
        {
            velocity += Vector2.up * directionSign;
            velocity += Vector2.right * stickForce;
        }

        if (collidingLeft)
        {
            velocity += Vector2.down * directionSign;
            velocity += Vector2.left * stickForce;
        }

        if (collidingInnerCorner)
        {
            if (directionSign == 1)
            {
                if (collidingGround && collidingLeft) velocity = Vector2.right;
                if (collidingGround && collidingRight) velocity = Vector2.up;
                if (collidingCeiling && collidingRight) velocity = Vector2.left;
                if (collidingCeiling && collidingLeft) velocity = Vector2.down;
            }
            else
            {
                if (collidingGround && collidingLeft) velocity = Vector2.up;
                if (collidingGround && collidingRight) velocity = Vector2.left;
                if (collidingCeiling && collidingRight) velocity = Vector2.down;
                if (collidingCeiling && collidingLeft) velocity = Vector2.right;
            }
        }

        if (velocity != Vector2.zero)
        {
            released = false;
            //rb.linearVelocity = velocity.normalized * moveSpeed;
            rb.AddForce(velocity.normalized * moveSpeed, ForceMode2D.Force);

            if (rb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
        else if (!released)
        {
            rb.linearVelocity = new Vector2(0f, 0f);
            released = true;
        }
    }
}