using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] public int gold = 0;
    [SerializeField] public int keys = 0;
    private Health HealthScript;
    private AudioSource mainAudioSource;
    [SerializeField] private AudioClip coinPickUp;
    [SerializeField] private AudioClip keyPickUp;
    public bool canPickUp = true;

    void Start()
    {
        HealthScript = GetComponent<Health>();
        mainAudioSource = transform.Find("MainAudioSource").GetComponent<AudioSource>();
    }

    void Update()
    {
        HealthScript.gold = gold;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin")) 
        {
            if (!canPickUp) return;
            gold++;
            mainAudioSource.PlayOneShot(coinPickUp);
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Key"))
        {
            keys++;
            mainAudioSource.PlayOneShot(keyPickUp);
            Destroy(collision.gameObject);
        }
    }
}
