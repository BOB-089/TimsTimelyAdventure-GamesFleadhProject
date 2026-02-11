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
