using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class PlayerDeath : MonoBehaviour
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
        animator.SetTrigger("Die");
        input.SwitchCurrentActionMap("UI"); //needs pause menu and ability to press pause in UI action map
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerJump>().enabled = false;
        GetComponent<TimeStaff>().enabled = false;
        GameObject timeStaff = GameObject.Find("TimeStaff");
        timeStaff.GetComponent<ParentConstraint>().enabled = false;
        timeStaff.GetComponent<Rigidbody2D>().simulated = true;
        rb.linearDamping = 2f;
    }
}