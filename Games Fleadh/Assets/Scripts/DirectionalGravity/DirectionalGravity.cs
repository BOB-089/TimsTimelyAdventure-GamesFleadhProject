using UnityEngine;

public class DirectionalGravity : MonoBehaviour
{
    private float gravityStrength = 9.81f;
    private Vector2 gravityDirection = Vector2.down;

    private Rigidbody2D rb;
    private Transform owner;

    private void Start()
    {
        owner = transform.parent;
        rb = owner.GetComponent<Rigidbody2D>();
        gravityStrength *= rb.gravityScale;
        rb.gravityScale = 0f;
    }

    private void FixedUpdate()
    {
        rb.AddForce(gravityDirection * gravityStrength, ForceMode2D.Force);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("GravityCeiling")) SetGravity(Vector2.up);
        else if (collision.CompareTag("GravityLeftWall")) SetGravity(Vector2.left);
        else if (collision.CompareTag("GravityRightWall")) SetGravity(Vector2.right);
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
        owner.GetComponent<IUseDirectionalGravity>().ApplyGravityDirection(gravityDirection, direction);
        owner.rotation = Quaternion.FromToRotation(Vector2.down, gravityDirection);
        owner.Find("AudioSource").localPosition = new Vector3(owner.Find("AudioSource").localPosition.x, owner.Find("AudioSource").localPosition.y, direction == Vector2.up ? 20f : -20f);
    }
}