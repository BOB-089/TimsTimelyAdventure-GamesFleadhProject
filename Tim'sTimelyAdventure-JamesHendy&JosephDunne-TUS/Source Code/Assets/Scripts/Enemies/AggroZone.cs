using UnityEngine;

public class AggroZone : MonoBehaviour
{
    private EnemyAI enemy;

    void Awake()
    {
        enemy = GetComponentInParent<EnemyAI>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemy.SetPlayer(other.transform);

            // if (Mathf.Abs(calculatedDirection.x) <= 0)
            // {
            //     // Play Attack Animation and Audio
            //     animator.SetTrigger("Attack");
            //     enemyAudio.PlayAttackAudio();
                
            //     // Get reference to Player Health
            //     ItemLife itemLife = collision.gameObject.GetComponent<ItemLife>();

            //     // Call Hit and remove HP
            //     itemLife.Hit(15);
            // }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemy.ClearPlayer();
        }
    }
}
