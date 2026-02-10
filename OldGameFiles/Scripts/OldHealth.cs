/*using System.Xml.XPath;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using static UnityEngine.GraphicsBuffer;

public class OldHealth : MonoBehaviour
{
    bool dead = false;
    private EnemyManager enemyManager;
    //[SerializeField] public int health = 100;
    [SerializeField] public int gold = 0;
    [SerializeField] private GameObject goldCoin;
    [SerializeField] private GameObject blood;
    private int rotation;
    private int currentRotation;

    private AudioSource audioSource;
    private Animator animator;

    private void Start()
    {
        enemyManager = GetComponent<EnemyManager>();
        animator = GetComponent<Animator>();
        audioSource = transform.Find("PainAudioSource").GetComponent<AudioSource>();
    }

    public void Heal()
    {
        health += 25;
        if (health > 100) { health = 100; } 
    }

    public void Hit(int damage)
    {
        Instantiate(blood, new Vector3(transform.Find("PainAudioSource").transform.position.x, transform.Find("PainAudioSource").transform.position.y, 1), Quaternion.identity);
        if (health > 0 && !dead)
        {
            health -= damage;
            audioSource.Play();
            Debug.Log(gameObject.name + " hp = " + health);
            if (health <= 0)
            { 
                dead = true;
                if (animator != null) { animator?.SetTrigger("Die"); }
                if (name == "Player")
                {
                    GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
                    GetComponent<PlayerInventory>().enabled = false;
                    GetComponent<PlayerInventory>().canPickUp = false;
                    GetComponent<Player>().enabled = false;
                    GetComponent<Rigidbody2D>().linearDamping = 2f;
                }
                else if (tag == "Enemy")
                {
                    EnemiesManager.deadEnemies.Add(enemyManager.enemyID);
                    StartCoroutine(DestroyZonesNextFrame());
                    transform.Find("AgroZone").gameObject.GetComponent<AgroZone>().enabled = false;
                    transform.Find("AttackZone").gameObject.GetComponent<AttackZone>().enabled = false;
                }
                else { Destroy(gameObject); }

                if (gold == 1)
                {
                    Instantiate(goldCoin, transform.position, Quaternion.identity);
                }
                else if (gold > 1)
                {
                    rotation = 180 / gold;
                    currentRotation = -90;
                    for (int i = 0; i < gold; i++)
                    {
                        currentRotation += rotation;
                        var currentGoldcoin = Instantiate(goldCoin, new Vector3(transform.Find("PainAudioSource").transform.position.x, transform.Find("PainAudioSource").transform.position.y, 1), Quaternion.identity);
                        currentGoldcoin.transform.Rotate(new Vector3(0, 0, currentRotation));
                        currentGoldcoin.GetComponent<Rigidbody2D>().linearVelocity = currentGoldcoin.transform.up * 2f;
                    }
                    if (name == "Player") { gold = 0; }
                }
            }
        }
    }

    private IEnumerator DestroyZonesNextFrame()
    {
        yield return null; // one frame
        Destroy(transform.Find("AgroZone").gameObject.GetComponent<AgroZone>());
        Destroy(transform.Find("AttackZone").gameObject.GetComponent<AttackZone>());
    }
}
*/