using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public string enemyID;

    private void Awake()
    {
        if (string.IsNullOrEmpty(enemyID)) { enemyID = gameObject.scene.name + "_" + gameObject.name; }
    }

    private void Start()
    {
        if (EnemiesManager.deadEnemies.Contains(enemyID)) { Destroy(gameObject); }
    }
}

