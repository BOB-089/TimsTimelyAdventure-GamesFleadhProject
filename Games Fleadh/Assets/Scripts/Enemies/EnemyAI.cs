using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float attackRange = 0.6f;

    [Header("Attack")]
    public float attackCooldown = 1f;
    public int damage = 1;

    private Transform player;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Animator animator;

    private bool playerInAggro;
    private bool isAttacking;
    private float attackTimer;
    private Vector3 originalScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;

    }

    void Update()
    {
        if (!playerInAggro || player == null || isAttacking)
        {
            animator.SetBool("Run", false);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            TryAttack();
        }
        else
        {
            ChasePlayer();
        }
    }

    void ChasePlayer()
    {
        animator.SetBool("Run", true);

        float direction = Mathf.Sign(player.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        spriteRenderer.flipX = player.position.x < transform.position.x;
    }

    void TryAttack()
    {
        attackTimer -= Time.deltaTime;
        rb.linearVelocity = Vector2.zero;

        if (attackTimer <= 0f)
        {
            animator.SetTrigger("Attack");
            isAttacking = true;
            attackTimer = attackCooldown;
        }
    }

    // Called via Animation Event
    public void DealDamage()
    {
        if (player == null) return;

        Health health = player.GetComponent<Health>();
        if (health != null)
        {
            health.Damage();
        }
    }

    // Called via Animation Event
    public void EndAttack()
    {
        isAttacking = false;
    }

    public void SetPlayer(Transform target)
    {
        player = target;
        playerInAggro = true;
    }

    public void ClearPlayer()
    {
        playerInAggro = false;
        player = null;
    }

    public void Die()
    {
        animator.SetTrigger("Death");
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 1.2f);
    }
}
