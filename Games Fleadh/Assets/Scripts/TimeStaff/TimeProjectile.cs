using UnityEngine;

public class TimeProjectile : MonoBehaviour
{
    public float force = 20f;
    public float lifetime = 5f;
    public float freezeDuration = 2f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.AddForce(transform.up * force, ForceMode2D.Impulse);
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("Enemy"))
        {
            /*EnemyTimeFreeze freeze = collision.GetComponent<EnemyTimeFreeze>();
            if (freeze != null)
            {
                freeze.Freeze(freezeDuration); // send enemy and duration to freeze script
            }
            Destroy(gameObject);*/
        }

    }
}

/*public class EnemyTimeFreeze : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 savedVelocity;
    private bool frozen = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Freeze(float duration)
    {
        if (!frozen)
            StartCoroutine(FreezeRoutine(duration));
    }

    private System.Collections.IEnumerator FreezeRoutine(float duration)
    {
        frozen = true;

        // Save current velocity
        savedVelocity = rb.velocity;

        // Stop movement
        rb.velocity = Vector2.zero;
        rb.isKinematic = true; // fully freezes physics

        // Wait
        yield return new WaitForSeconds(duration);

        // Restore movement
        rb.isKinematic = false;
        rb.velocity = savedVelocity;

        frozen = false;
    }
}*/
