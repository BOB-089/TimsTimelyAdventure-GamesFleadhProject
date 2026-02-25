using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour, IUseDirectionalGravity
{
    [HideInInspector] public static PlayerManager Instance;
    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public Animator animator;

    [HideInInspector] public bool paused;
    private Collider2D baseCollider;
    private Collider2D sprintCollider;
    [HideInInspector] public bool sprinting = false;
    [HideInInspector] public Collider2D groundCheck;
    private Collider2D baseGroundCheck;
    private Collider2D sprintGroundCheck;
    [HideInInspector] public bool grounded;
    [HideInInspector] public Vector2 gravityDirection;
    [HideInInspector] public Vector2 moveAxis;
    private PauseMenu pauseMenu;


    [HideInInspector] public AudioSource mainAudioSource;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        mainAudioSource = transform.Find("audioSource").GetComponent<AudioSource>();
        pauseMenu = FindFirstObjectByType<PauseMenu>(FindObjectsInactive.Include);
        baseCollider = GetComponent<PolygonCollider2D>();
        sprintCollider = GetComponent<CapsuleCollider2D>();
        baseGroundCheck = transform.Find("GroundCheck").GetComponent<CapsuleCollider2D>();
        sprintGroundCheck = transform.Find("GroundCheck").GetComponent<CircleCollider2D>();
        groundCheck = baseGroundCheck;
        gravityDirection = Physics2D.gravity.normalized;
        moveAxis = new Vector2(-gravityDirection.y, gravityDirection.x); // swapping x and y values to flip the axis
    }

    private void Update()
    {
        sprinting = Keyboard.current.leftShiftKey.isPressed;
    }

    private void FixedUpdate()
    {
        if (sprinting)
        {
            //sprintCollider.enabled = true;
            baseCollider.enabled = false;
            groundCheck = sprintGroundCheck;
        }
        else
        {
            //sprintCollider.enabled = false;
            baseCollider.enabled = true;
            groundCheck = baseGroundCheck;
        }

        animator.SetBool("notMoving", rb.linearVelocity == Vector2.zero);
    }

    public void ApplyGravityDirection(Vector2 newGravityDirection, Vector2 direction)
    {
        gravityDirection = newGravityDirection;
        if (direction != Vector2.up)
        {
            moveAxis = new Vector2(-gravityDirection.y, gravityDirection.x);
        }
    }

    public void OnPause()
    {
        if (!paused) { pauseMenu.Pause(); } else { pauseMenu.Unpause(); }
    }
}