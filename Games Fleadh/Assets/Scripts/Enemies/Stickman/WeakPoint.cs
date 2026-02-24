using UnityEngine;

public class WeakPoint : MonoBehaviour
{
    public EnemyAI enemy;
    public float bounceForce = 6f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
        }

        transform.parent.GetComponent<Health>().Damage();
    }
}
