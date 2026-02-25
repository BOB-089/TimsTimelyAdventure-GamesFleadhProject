using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour 
{
    private GameObject player;
    private PlayerManager playerManager;
    private GameObject pauseMenu;
    private AudioSource menuAudioSource;

    private void Start()
    {
        player = GameObject.Find("Player");
        playerManager = player?.GetComponent<PlayerManager>();
        menuAudioSource = GameObject.Find("MenuAudioSource").GetComponent<AudioSource>();
        pauseMenu = transform.Find("PauseMenu")?.gameObject;
    }

    public void level1() { SceneManager.LoadScene("Level1"); }
    public void level2() { SceneManager.LoadScene("Level2"); }
    public void level3() { SceneManager.LoadScene("Level3"); }

    public void pause()
    {
        menuAudioSource.Play();
        pauseMenu.SetActive(true);
        playerManager.paused = true;
        player.GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
        player.GetComponent<TimeStaff>().enabled = false;
        Time.timeScale = 0;
    }

    public void unpause()
    {
        if (SceneManager.GetActiveScene().name == "End") { Destroy(player); SceneManager.LoadScene("StartMenu"); }
        if (player.GetComponent<Health>().dead) { Destroy(player); SceneManager.LoadScene("StartMenu"); }
        menuAudioSource.Play();
        pauseMenu.SetActive(false);
        playerManager.paused = false;
        player.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
        player.GetComponent<TimeStaff>().enabled = true;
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
