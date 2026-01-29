using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float accelerationTime = 2f;
    [SerializeField] private float sprintMultiplier = 2f;
    [SerializeField] private float decelerationMultiplier = 2f;
    private bool sprinting = false;
    private Vector2 moveDirection;
    private float input;

    private PlayerManager playerManager;
    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource mainAudioSource;
    [SerializeField] public AudioClip[] steps;

    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
        rb = playerManager.rb;
        animator = playerManager.animator;
        mainAudioSource = playerManager.mainAudioSource;
    }

    void Update()
    {
        float axisInput = Vector2.Dot(moveDirection, playerManager.moveAxis);
        if (axisInput != 0) { transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * Mathf.Sign(axisInput), transform.localScale.y, transform.localScale.z); } // uses Vector3 to preserve camera z
        bool moving = moveDirection != Vector2.zero;
        if (playerManager.grounded)
        {
            animator.SetBool("Walking", moving && !sprinting);
            animator.SetBool("Sprinting", moving && sprinting);
        }
        sprinting = Keyboard.current.leftShiftKey.isPressed;
    }

    private void FixedUpdate()
    {
        float acceleration = (maxSpeed / accelerationTime) * (sprinting ? sprintMultiplier : 1);
        float moveVelocity = Vector2.Dot(rb.linearVelocity, playerManager.moveAxis);
        float gravityVelocity = Vector2.Dot(rb.linearVelocity, playerManager.gravityDirection);
        float targetVelocity = input * maxSpeed * (sprinting ? sprintMultiplier : 1);
        rb.linearVelocity = playerManager.moveAxis * Mathf.MoveTowards(moveVelocity, targetVelocity, acceleration * Time.fixedDeltaTime) + playerManager.gravityDirection * gravityVelocity;
        if (playerManager.grounded && Mathf.Abs(moveVelocity) > 0f && input == 0) 
        {
            float decelerationRate = maxSpeed * decelerationMultiplier;
            rb.linearVelocity = playerManager.moveAxis * Mathf.MoveTowards(moveVelocity, 0f, decelerationRate * Time.fixedDeltaTime) + playerManager.gravityDirection * gravityVelocity;
        }
    }

    public void OnMove(InputValue movePosition)
    {
        input = movePosition.Get<Vector2>().x;
        moveDirection = playerManager.moveAxis * input;
    }

    public void step() { if (playerManager.grounded) { mainAudioSource.PlayOneShot(steps[Random.Range(0, steps.Length)]); } }
}