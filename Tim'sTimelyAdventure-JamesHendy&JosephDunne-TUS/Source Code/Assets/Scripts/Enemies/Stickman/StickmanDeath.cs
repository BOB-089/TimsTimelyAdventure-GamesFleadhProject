using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class StickmanDeath : MonoBehaviour
{
    private Health healthScript;
    private Animator animator;
    private Rigidbody2D rb;

    void Awake()
    {
        healthScript = GetComponent<Health>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable() { healthScript.Die += HandleDeath; }

    void OnDisable() { healthScript.Die -= HandleDeath; }

    private void HandleDeath()
    {
        animator.SetTrigger("Death");
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 1.2f);
    }
}