using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 1;
    [HideInInspector] public int health;
    [HideInInspector] public bool dead = false;
    [SerializeField] private GameObject blood;
    [HideInInspector] public event Action Die;

    private AudioSource audioSource;
    private float healCooldown = 0f;

    void Start()
    {
        health = maxHealth;
        audioSource = transform.Find("audioSource").GetComponent<AudioSource>();
    }

    void Update()
    {
        if (healCooldown > 0f) healCooldown -= Time.deltaTime;
    }

    public void Heal()
    {
        if (health < maxHealth) { health += 1; }
    }

    public void Damage()
    {
        Vector3 bloodSpawnPos = transform.Find("audioSource").position;
        bloodSpawnPos.z = 1f;
        Instantiate(blood, bloodSpawnPos, Quaternion.identity);
        health--;
        if (health <= 0 && !dead) { dead = true; Die.Invoke(); }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Health") && health < maxHealth && healCooldown <= 0f)
        {
            healCooldown = 0.1f;
            Destroy(collision.gameObject);
            Heal();
        }
    }
}
