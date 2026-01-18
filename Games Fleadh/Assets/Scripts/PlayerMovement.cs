using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float sprintMultiplier = 2f;
    private bool sprinting = false;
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
        if (moveDirection.x != 0) { transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * (moveDirection.x < 0 ? -1 : 1), transform.localScale.y, transform.localScale.z); }
        bool moving = moveDirection != Vector2.zero;
        animator.SetBool("Walking", moving && !sprinting);
        animator.SetBool("Sprinting", moving && sprinting);
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame) { sprinting = true; }
        if (Keyboard.current.leftShiftKey.wasReleasedThisFrame) { sprinting = false; }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2((sprinting ? sprintMultiplier: 1) * speed * moveDirection.x, rb.linearVelocity.y);
    }

    public void OnMove(InputValue movePosition) 
    { 
        moveDirection = new Vector2(movePosition.Get<Vector2>().x, 0f); 
    }

    public void step() { if (playerManager.grounded) { mainAudioSource.PlayOneShot(steps[Random.Range(0, 3)]); } }
}
