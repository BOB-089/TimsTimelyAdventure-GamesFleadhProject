using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour, IUseDirectionalGravity
{
    [HideInInspector] public static PlayerManager Instance;
    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public Animator animator;

    [HideInInspector] public bool paused;
    private Collider2D baseCollider;
    private Collider2D baseBodyCollider;
    [SerializeField] private Collider2D footCollider;
    [HideInInspector] public bool sprinting = false;
    [HideInInspector] public Collider2D groundCheck;
    private Collider2D baseGroundCheck;
    private Collider2D sprintGroundCheck;
    [HideInInspector] public bool grounded;
    [HideInInspector] public Vector2 gravityDirection;
    [HideInInspector] public Vector2 moveAxis;
    private PauseMenu pauseMenu;


    [HideInInspector] public AudioSource audioSource;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        audioSource = transform.Find("AudioSource").GetComponent<AudioSource>();
        pauseMenu = FindFirstObjectByType<PauseMenu>(FindObjectsInactive.Include);
        baseCollider = GetComponent<PolygonCollider2D>();
        baseBodyCollider = transform.Find("BodyChecks").GetComponent<PolygonCollider2D>();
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
            footCollider.enabled = false;
            baseCollider.enabled = false;
            baseBodyCollider.enabled = false;
            groundCheck = sprintGroundCheck;
        }
        else
        {
            footCollider.enabled = true;
            baseCollider.enabled = true;
            baseBodyCollider.enabled = true;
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