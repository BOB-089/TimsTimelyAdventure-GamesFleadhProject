using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEndManager : MonoBehaviour
{
    // Scene ID
    public int currentScene;
    public int nextSceneID;
    public int menuID = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RetryLevel()
    {
        SceneManager.LoadScene(currentScene);
    }

    public void NextLevel()
    {
        // Load Scene
        SceneManager.LoadScene(nextSceneID);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(menuID);
    }
}
