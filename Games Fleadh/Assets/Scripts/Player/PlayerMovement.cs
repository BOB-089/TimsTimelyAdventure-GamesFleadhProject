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
    private Collider2D baseCollider;
    private Collider2D sprintCollider;
    private Animator animator;
    private AudioSource mainAudioSource;
    [SerializeField] public AudioClip[] steps;

    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
        rb = playerManager.rb;
        baseCollider = GetComponent<PolygonCollider2D>();
        sprintCollider = GetComponent<CapsuleCollider2D>();
        animator = playerManager.animator;
        mainAudioSource = playerManager.mainAudioSource;
    }

    void Update()
    {
        float axisInput = Vector2.Dot(moveDirection, playerManager.moveAxis);
        if (axisInput != 0) { transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * Mathf.Sign(axisInput), transform.localScale.y, transform.localScale.z); } // uses Vector3 to preserve camera z
        bool moving = moveDirection != Vector2.zero;
        if (playerManager.grounded) { animator.SetBool("Walking", moving && !sprinting); }
        animator.SetBool("Sprinting", moving && sprinting);
        sprinting = Keyboard.current.leftShiftKey.isPressed;
    }

    private void FixedUpdate()
    {
        if (sprinting) 
        { 
            sprintCollider.enabled = true; 
            baseCollider.enabled = false; 
        } 
        else 
        { 
            sprintCollider.enabled = false; 
            baseCollider.enabled = true; 
        }
        float acceleration = (maxSpeed / accelerationTime) * (sprinting ? sprintMultiplier : 1);
        float moveVelocity = Vector2.Dot(rb.linearVelocity, playerManager.moveAxis);
        float targetVelocity = input * maxSpeed * (sprinting ? sprintMultiplier : 1);
        float nextVelocity = Mathf.MoveTowards(moveVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        float velocityChange = nextVelocity - moveVelocity;
        Vector2 force = playerManager.moveAxis * (velocityChange * rb.mass / Time.fixedDeltaTime);
        rb.AddForce(force, ForceMode2D.Force);
        if (playerManager.grounded && input == 0 && Mathf.Abs(moveVelocity) > 0f)
        {
            float decelRate = decelerationMultiplier;
            Vector2 decelForce = -playerManager.moveAxis * moveVelocity * decelRate * rb.mass;
            rb.AddForce(decelForce, ForceMode2D.Force);
        }
    }

    public void OnMove(InputValue movePosition)
    {
        input = movePosition.Get<Vector2>().x;
        moveDirection = playerManager.moveAxis * input;
    }

    public void step() { if (playerManager.grounded) { mainAudioSource.PlayOneShot(steps[Random.Range(0, steps.Length)]); } }
}