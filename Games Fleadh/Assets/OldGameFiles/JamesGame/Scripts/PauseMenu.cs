using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour 
{
    private GameObject player;
    private Player playerScript;
    private PlayerInteract playerInteractScript;
    private TextMeshProUGUI merchantText;
    private GameObject pauseMenu;
    private AudioSource menuAudioSource;

    private void Start()
    {
        menuAudioSource = GameObject.Find("MenuAudioSource").GetComponent<AudioSource>();
        pauseMenu = transform.Find("PauseMenu").gameObject;
        player = GameObject.Find("Player");
        playerScript = player.GetComponent<Player>();
        playerInteractScript = player.GetComponent<PlayerInteract>();
        merchantText = GameObject.Find("MerchantText")?.GetComponent<TextMeshProUGUI>();
    }


    public void pause(bool atMerchant = false)
    {
        menuAudioSource.Play();
        if (atMerchant)
        {
            playerInteractScript.shopMenu?.SetActive(true);
        }
        else { pauseMenu.SetActive(true); }
        playerScript.paused = true;
        player.GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
        Time.timeScale = 0;
    }

    public void unpause()
    {
        menuAudioSource.Play();
        if (SceneManager.GetActiveScene().name == "StartMenu") { SceneManager.LoadScene("MistyForest"); }
        if (SceneManager.GetActiveScene().name == "End") { Destroy(player); SceneManager.LoadScene("StartMenu"); }
        if (player.GetComponent<Health>().health <= 0) { Destroy(player); SceneManager.LoadScene("StartMenu"); }
        playerScript.paused = false;
        player.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
        if (playerInteractScript.shopMenu?.activeSelf == true) { merchantText.text = "Come Again!"; }
        playerInteractScript.shopMenu?.SetActive(false);
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void ExitGame()
    {
        menuAudioSource.Play();
        Time.timeScale = 1;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
