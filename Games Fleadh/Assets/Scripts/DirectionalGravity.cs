using UnityEngine;

public class DirectionalGravity : MonoBehaviour
{
    private PlayerManager playerManager;
    private PlayerJump playerJump;
    private Rigidbody2D rb;

    private float gravityStrength = 9.81f;
    private Vector2 gravityDirection = Vector2.down;

    private void Start()
    {
        playerManager = GetComponent<PlayerManager>();
        playerJump = GetComponent<PlayerJump>();
        rb = GetComponent<Rigidbody2D>();

        
        gravityStrength *= rb.gravityScale;
        rb.gravityScale = 0f; // Disable built-in gravity for this rigidbody
    }

    private void FixedUpdate()
    {
        rb.AddForce(gravityDirection * gravityStrength, ForceMode2D.Force); // Apply custom gravity ONLY to the player
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GravityCeiling")) SetGravity(Vector2.up);
        if (collision.CompareTag("GravityLeftWall")) SetGravity(Vector2.left);
        if (collision.CompareTag("GravityRightWall")) SetGravity(Vector2.right);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("GravityCeiling") ||
            collision.CompareTag("GravityLeftWall") ||
            collision.CompareTag("GravityRightWall"))
        {
            SetGravity(Vector2.down);
        }
    }

    private void SetGravity(Vector2 direction)
    {
        gravityDirection = direction.normalized;
        playerManager.gravityDirection = gravityDirection;
        transform.rotation = Quaternion.FromToRotation(Vector2.down, gravityDirection); // Rotate player to match gravity
        if (direction != Vector2.up) // Update movement axis
        {
            playerManager.moveAxis = new Vector2(
                -gravityDirection.y,
                gravityDirection.x
            );
        }
    }
}