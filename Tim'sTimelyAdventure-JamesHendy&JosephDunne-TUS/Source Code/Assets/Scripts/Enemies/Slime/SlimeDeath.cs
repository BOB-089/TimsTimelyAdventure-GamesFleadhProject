using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class SlimeDeath : MonoBehaviour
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
        animator.SetBool("Die", true);
        GetComponent<SlimeMovement>().dead = true;
        GetComponent<SlimeMovement>().enabled = false;
        transform.Find("AttackZone").GetComponent<AttackZone>().dead = true;
        transform.Find("AttackZone").GetComponent<AttackZone>().enabled = false;
        rb.linearDamping = 2f;
        Destroy(gameObject, 1.2f);
    }
}