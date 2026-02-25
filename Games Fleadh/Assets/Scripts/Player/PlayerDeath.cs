using System.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    private Health healthScript;
    private Animator animator;
    private PlayerInput input;
    private Rigidbody2D rb;
    // Timer
    public float pauseTimer = 2;
    public int nextSceneID;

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
        animator.SetBool("Sprinting", false);
        animator.SetBool("Die", true);
        input.SwitchCurrentActionMap("UI");
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerJump>().enabled = false;
        GetComponent<TimeStaff>().enabled = false;
        GameObject timeStaff = GameObject.Find("TimeStaff");
        timeStaff.GetComponent<ParentConstraint>().enabled = false;
        timeStaff.GetComponent<Rigidbody2D>().simulated = true;
        rb.linearDamping = 2f;
        // Start the Timer to pause
        StartCoroutine(Restart(pauseTimer));
    }

    // Create a Timer using the Coroutine - Suspend Execution
    IEnumerator Restart(float delayTime)
    {
        // Wait before running the next line of code
        yield return new WaitForSeconds(delayTime);
        GameObject.Find("Design").GetComponentInChildren<PauseMenu>(true).Pause();
    }
}