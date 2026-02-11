using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TrapDamage : MonoBehaviour
{
    private GameObject player;
    private Health healthScript;
    [SerializeField] private float damageInterval = 1f;
    private float currentDamageInterval;
    private bool playerColliding = false;

    void Start()
    {
        player = GameObject.Find("Player");
        healthScript = player.GetComponent<Health>();
        currentDamageInterval = damageInterval;
    }

    void Update()
    {
        if (playerColliding) { currentDamageInterval -= Time.deltaTime; }
        if (currentDamageInterval <= 0) { healthScript.Damage(); currentDamageInterval = damageInterval; }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name.Equals(player.name) && !gameObject.name.Equals("Enemy")) { playerColliding = true; healthScript.Damage(); }
    } //remove temp &&

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name.Equals(player.name)) { playerColliding = false; currentDamageInterval = damageInterval; }
    }
}