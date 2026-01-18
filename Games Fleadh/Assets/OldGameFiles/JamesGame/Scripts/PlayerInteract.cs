using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerInteract : MonoBehaviour
{
    [HideInInspector] public bool atShopDoor, atMerchant, atShopChest, atLadder, atCaveDoor;
    [HideInInspector] public GameObject shopMenu;
    private PauseMenu pauseMenuScript;
    private TextMeshProUGUI merchantText;
    private PlayerInventory inventory;
    private GameObject player;
    private static bool chestOpened;

    private void Update()
    {
        player = GameObject.Find("Player");
        inventory = GetComponent<PlayerInventory>();
        pauseMenuScript = GameObject.Find("PlayerUI").GetComponent<PauseMenu>();
        shopMenu = FindFirstObjectByType<ShopMenu>(FindObjectsInactive.Include)?.gameObject;
        merchantText = GameObject.Find("MerchantText")?.GetComponent<TextMeshProUGUI>();
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Merchant")) { atMerchant = true; }
        if (collision.CompareTag("ShopDoor")) { atShopDoor = true; }
        if (collision.CompareTag("ShopChest")) { atShopChest = true; }
        if (collision.CompareTag("Ladder")) { atLadder = true; }
        if (collision.CompareTag("CaveDoor")) { atCaveDoor = true; }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("ShopDoor")) { atShopDoor = false; }
        if (collision.CompareTag("Merchant")) { atMerchant = false; }
        if (collision.CompareTag("ShopChest")) { atShopChest = false; }
        if (collision.CompareTag("Ladder")) { atLadder = false; }
        if (collision.CompareTag("CaveDoor")) { atCaveDoor = false; }
    }


    void OnInteract()
    {
        if (atShopDoor) { SceneManager.LoadScene(SceneManager.GetActiveScene().name == "Shop" ? "MistyForest" : "Shop"); }
        if (atMerchant) { pauseMenuScript.pause(atMerchant); merchantText.text = "See something you like?"; }
        if (atShopChest) 
        { 
            if (chestOpened)
            {
                merchantText.text = "Nothing left in there";
            }
            else if (inventory.keys >= 1)
            {
                chestOpened = true;
                player.GetComponent<Player>().regenGem = true;
                transform.Find("RegenGem").gameObject.SetActive(true);
                merchantText.text = "I guess that's more than junk... enjoy";
                GameObject.Find("InteractableChest").GetComponent<Animator>().SetTrigger("Open");
            }
            else { merchantText.text = "That's just some junk, if you can open it you can have the spoils"; }
        }
        if (atLadder) { SceneManager.LoadScene(SceneManager.GetActiveScene().name == "Cave" ? "MistyForest" : "Cave"); }
        if (atCaveDoor) { SceneManager.LoadScene(SceneManager.GetActiveScene().name == "Cave" ? "Forest" : "Cave"); }
    }
}
