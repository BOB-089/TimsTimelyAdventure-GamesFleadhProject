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

    void Start()
    {
        health = maxHealth;
        audioSource = transform.Find("audioSource").GetComponent<AudioSource>();
    }

    public void Heal()
    {
        if (health < maxHealth) { health += 1; }
    }

    public void Damage()
    {
        Vector3 bloodSpawnPos = transform.Find("audioSource").position;
        bloodSpawnPos.z = 1f; // audioSource z is the same as the camera for volume
        Instantiate(blood, bloodSpawnPos, Quaternion.identity);
        health--;
        //audioSource.Play();
        if (health <= 0 && !dead) { dead = true; Die.Invoke(); }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Health") && health < maxHealth)
        {
            Heal();
            Destroy(collision.gameObject);
        }
    }
}