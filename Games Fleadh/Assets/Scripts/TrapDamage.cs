using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TrapDamage : MonoBehaviour
{
    private Health healthScript;
    [SerializeField] private float damageInterval = 3f;
    private float currentDamageInterval;
    private bool colliding = false;

    void Start()
    {
        healthScript = GetComponent<Health>();
        currentDamageInterval = damageInterval;
    }

    void Update()
    {
        if (colliding) { currentDamageInterval -= Time.deltaTime; }
        if (currentDamageInterval <= 0)
        {
            healthScript.Damage();
            currentDamageInterval = damageInterval;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Traps"))
        {
            colliding = true;
            healthScript.Damage();
            currentDamageInterval = damageInterval;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Traps"))
        {
            colliding = false;
            currentDamageInterval = damageInterval;
        }
    }
}