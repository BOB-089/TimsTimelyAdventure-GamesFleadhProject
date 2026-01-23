using UnityEngine;
using UnityEngine.EventSystems;

public class DirectionalGravity : MonoBehaviour
{
    private PlayerManager playerManager;
    private PlayerJump playerJump;

    private void Start()
    {
        playerManager = GetComponent<PlayerManager>();
        playerJump = GetComponent<PlayerJump>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GravityCeiling")) { SetGravity(Vector2.up); }
        if (collision.CompareTag("GravityLeftWall")) { SetGravity(Vector2.left); }
        if (collision.CompareTag("GravityRightWall")) { SetGravity(Vector2.right); }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("GravityCeiling") || collision.CompareTag("GravityLeftWall") || collision.CompareTag("GravityRightWall")) { SetGravity(Vector2.down); }
    }

    private void SetGravity(Vector2 direction)
    {
        Physics2D.gravity = direction.normalized * Physics2D.gravity.magnitude;
        playerManager.gravityDirection = Physics2D.gravity.normalized;
        transform.rotation = Quaternion.FromToRotation(Vector2.down, playerManager.gravityDirection); // rotate distace between current representation of down and gravity direction
        if (direction == Vector2.up) { return; }
        playerManager.moveAxis = new Vector2(-playerManager.gravityDirection.y, playerManager.gravityDirection.x); // sets axis for player movement depending on gravity
    }
}