using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    [SerializeField] private float damageInterval = 3f;
    private float currentDamageInterval;
    [SerializeField] private float reentryCooldownDuration = 0.1f;
    private float reentryCooldown;
    private bool colliding = false;
    private Transform owner;
    private Health healthScript;

    void Start()
    {
        owner = transform.parent;
        healthScript = owner.GetComponent<Health>();
        currentDamageInterval = damageInterval;
    }

    void Update()
    {
        reentryCooldown -= Time.deltaTime;

        if (colliding)
        {
            currentDamageInterval -= Time.deltaTime;

            if (currentDamageInterval <= 0f)
            {
                healthScript.Damage();
                currentDamageInterval = damageInterval;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Traps"))
        {
            if (!colliding && reentryCooldown <= 0f)
            {
                colliding = true;
                healthScript.Damage();
                currentDamageInterval = damageInterval;
                reentryCooldown = reentryCooldownDuration;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Traps"))
        {
            colliding = false;
            reentryCooldown = reentryCooldownDuration;
        }
    }
}