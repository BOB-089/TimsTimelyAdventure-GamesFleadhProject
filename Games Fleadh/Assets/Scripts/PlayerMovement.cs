using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float accelerationTime = 2f;
    [SerializeField] private float sprintMultiplier = 2f;
    private bool sprinting = false;
    private float acceleration;
    private Vector2 moveDirection;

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
        if (moveDirection.x != 0) { transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * Mathf.Sign(moveDirection.x), transform.localScale.y, transform.localScale.z); }
        bool moving = moveDirection != Vector2.zero;
        animator.SetBool("Walking", moving && !sprinting);
        animator.SetBool("Sprinting", moving && sprinting);
        sprinting = Keyboard.current.leftShiftKey.isPressed;
        Debug.Log(sprinting);
    }

    private void FixedUpdate()
    {
        acceleration = (maxSpeed / accelerationTime) * (sprinting ? sprintMultiplier : 1);
        rb.linearVelocity = new Vector2(Mathf.MoveTowards(rb.linearVelocity.x, moveDirection.x * maxSpeed * (sprinting ? sprintMultiplier : 1), acceleration * Time.fixedDeltaTime), rb.linearVelocity.y);
    }

    public void OnMove(InputValue movePosition)
    {
        moveDirection = new Vector2(movePosition.Get<Vector2>().x, 0f);
    }

    public void step() { if (playerManager.grounded) { mainAudioSource.PlayOneShot(steps[Random.Range(0, steps.Length)]); } }
}