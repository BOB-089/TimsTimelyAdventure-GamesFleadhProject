using UnityEngine;

public class TimeProjectile : MonoBehaviour
{
    public float force = 20f;
    public float lifetime = 5f;
    [HideInInspector] public GameObject timeStaff;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.AddForce(transform.up * force, ForceMode2D.Impulse);
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger) return;
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("Enemy"))
        {
            timeStaff.GetComponent<TimeStaff>().FreezeObject(collision.gameObject.GetComponent<Rigidbody2D>());
            Destroy(gameObject);
        }

        if (collision.CompareTag("Trap"))
        {
            timeStaff.GetComponent<TimeStaff>().FreezeObject(collision.gameObject.GetComponent<Rigidbody2D>());
            Destroy(gameObject);
        }
    }
}