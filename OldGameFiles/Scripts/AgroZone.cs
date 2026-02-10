using UnityEngine;

public class AgroZone : MonoBehaviour
{
    private GameObject target;
    [SerializeField] private GameObject enemy;
    [SerializeField] public float movementSpeed = 2F;
    private Rigidbody2D enemyRigidBody;
    Vector2 calculatedDirection;
    Vector2 facingDirection;
    private bool targetDetected = false;
    [SerializeField] private float stayTargetedRange = 8f;
    bool turned = false;
    [SerializeField] private float minIdleTime = 1f;
    [SerializeField] private float maxIdleTime = 5f;
    [SerializeField] private float maxWalkTime = 3f;
    private float idleTime;
    private float walkTime;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;
    private Transform groundCheck;
    private Animator animator;

    void Start()
    {
        groundCheck = enemy.transform.Find("GroundCheck").transform;
        target = GameObject.Find("Player");
        enemyRigidBody = enemy.GetComponent<Rigidbody2D>();
        animator = enemy.GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        facingDirection = new Vector2(enemy.transform.localScale.x, 0f).normalized;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Vector2.Distance(enemy.transform.position, target.transform.position) > stayTargetedRange) 
        { 
            targetDetected = false;
            calculatedDirection = facingDirection; 
        }

        if (targetDetected)
        {
            calculatedDirection = new Vector2((target.transform.position - enemy.transform.position).x, 0f).normalized;
            if (calculatedDirection.x < 0)
            {
                enemy.transform.localScale = new Vector3(-Mathf.Abs(enemy.transform.localScale.x), enemy.transform.localScale.y, 1);
            }
            else
            {
                enemy.transform.localScale = new Vector3(Mathf.Abs(enemy.transform.localScale.x), enemy.transform.localScale.y, 1);
            }

            if (isGrounded)
            {
                animator.SetBool("Walking", true);
                enemyRigidBody.linearVelocity = calculatedDirection * movementSpeed;
            }
            else { animator.SetBool("Walking", false); }
        }
        else
        {
            idleTime -= Time.deltaTime;
            if (idleTime < 0)
            {
                if (!turned) { enemy.transform.localScale = new Vector3(-enemy.transform.localScale.x, enemy.transform.localScale.y, 1); turned = true; }
                walkTime -= Time.deltaTime;
                animator.SetBool("Walking", true);
                if (isGrounded)
                {
                    enemyRigidBody.linearVelocity = facingDirection * movementSpeed;
                }
                else
                {
                    enemy.transform.localScale = new Vector3(-enemy.transform.localScale.x, enemy.transform.localScale.y, 1);
                }

                if (walkTime < 0) 
                { 
                    idleTime = Random.Range(minIdleTime, maxIdleTime); 
                    walkTime = Random.Range(1f, maxWalkTime); 
                    turned = false; animator.SetBool("Walking", false); 
                }
            }
            else { animator.SetBool("Walking", false); }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name.Equals(target.name))
        {
            targetDetected = true;
        }
    }
}
