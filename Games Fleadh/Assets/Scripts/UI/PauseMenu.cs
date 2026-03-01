using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class PauseMenu : MonoBehaviour 
{
    private GameObject player;
    private PlayerManager playerManager;
    private GameObject pauseMenu;
    private AudioSource menuAudioSource;
    public AudioMixer mixer;

    private void Start()
    {
        player = GameObject.Find("Player");
        playerManager = player?.GetComponent<PlayerManager>();
        menuAudioSource = GameObject.Find("MenuAudioSource").GetComponent<AudioSource>();
        pauseMenu = transform.Find("PauseMenu")?.gameObject;
    }

    private void Update()
    {
        mixer.SetFloat("Pitch", Time.timeScale);
    }

    private void ClearBlood()
    {
        foreach (GameObject bloodParticles in GameObject.FindGameObjectsWithTag("Blood"))
        {
            Destroy(bloodParticles);
        }
    }

    public void Level1() { ClearBlood(); SceneManager.LoadScene("Level1"); }
    public void Level2() { ClearBlood(); SceneManager.LoadScene("Level2"); }
    public void Level3() { ClearBlood(); SceneManager.LoadScene("Level3"); }

    public void Pause()
    {
        menuAudioSource.Play();
        pauseMenu.SetActive(true);
        playerManager.paused = true;
        player.GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
        player.GetComponent<TimeStaff>().enabled = false;
        Time.timeScale = 0;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        ClearBlood();
        Time.timeScale = 1;
        SceneManager.LoadScene("StartMenu");
    }

    public void Unpause()
    {
        if (SceneManager.GetActiveScene().name == "End") { Destroy(player); SceneManager.LoadScene("StartMenu"); }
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
