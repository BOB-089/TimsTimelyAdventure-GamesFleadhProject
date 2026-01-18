using UnityEngine;
using TMPro;

public class ShopMenu : MonoBehaviour 
{
    private GameObject player;
    private PlayerInventory Inventory;
    private Player playerScript;
    private Health health;
    private TextMeshProUGUI merchantText;
    private AudioSource menuAudioSource;
    [SerializeField] private AudioClip accept;
    [SerializeField] private AudioClip decline;

    private void Start()
    {
        player = GameObject.Find("Player");
        Inventory = player.GetComponent<PlayerInventory>();
        playerScript = player.GetComponent<Player>();
        health = player.GetComponent<Health>();
        merchantText = GameObject.Find("MerchantText").GetComponent<TextMeshProUGUI>();
        menuAudioSource = GameObject.Find("MenuAudioSource").GetComponent<AudioSource>();
    }

    public void BuyDash()
    {
        if (Inventory.gold >= 50) 
        {
            menuAudioSource.PlayOneShot(accept, 2f);
            playerScript.boughtDash = true;
            Inventory.gold -= 50;
            merchantText.text = "Enjoy!";
        }
        else { merchantText.text = "Maybe try again when you have enough gold..."; menuAudioSource.PlayOneShot(decline, 2f); }
    }

    public void BuyHealth()
    {
        if (Inventory.gold >= 25)
        {
            menuAudioSource.PlayOneShot(accept, 2f);
            health.Heal();
            Inventory.gold -= 25;
            merchantText.text = "That should fix you up!";
        }
        else { merchantText.text = "Maybe try again when you have enough gold..."; menuAudioSource.PlayOneShot(decline, 2f); }
    }
}
