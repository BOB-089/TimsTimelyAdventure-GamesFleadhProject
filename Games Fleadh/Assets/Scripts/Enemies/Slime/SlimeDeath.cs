using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class SlimeDeath : MonoBehaviour
{
    private Health healthScript;
    private Animator animator;
    private PlayerInput input;
    private Rigidbody2D rb;

    void Awake()
    {
        healthScript = GetComponent<Health>();
        animator = GetComponent<Animator>();
        input = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable() { healthScript.Die += HandleDeath; }

    void OnDisable() { healthScript.Die -= HandleDeath; }

    private void HandleDeath()
    {
        animator.SetBool("Die", true);
        GetComponent<SlimeMovement>().enabled = false;
        rb.linearDamping = 2f;
    }
}
