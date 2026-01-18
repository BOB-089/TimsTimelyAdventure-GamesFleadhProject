using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TrapDamage : MonoBehaviour
{
    private GameObject player;
    private Health Health;
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageInterval = 1f;
    private float currentDamageInterval;
    private bool playerColliding = false;

    void Start()
    {
        player = GameObject.Find("Player");
        Health = player.GetComponent<Health>();
        currentDamageInterval = damageInterval;
    }

    void Update()
    {
        if (playerColliding) { currentDamageInterval -= Time.deltaTime; }
        if (currentDamageInterval <= 0) { Health.Hit(damage); currentDamageInterval = damageInterval; }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name.Equals(player.name)) { playerColliding = true; Health.Hit(damage); }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name.Equals(player.name)) { playerColliding = false; currentDamageInterval = damageInterval; }
    }
}
