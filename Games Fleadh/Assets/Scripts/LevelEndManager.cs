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

    public void RetryLevel()
    {
        ClearBlood();
        SceneManager.LoadScene(currentScene);
    }

    public void NextLevel()
    {
        ClearBlood();
        SceneManager.LoadScene(nextSceneID);
    }

    public void MainMenu()
    {
        ClearBlood();
        SceneManager.LoadScene(menuID);
    }

    private void ClearBlood()
    {
        foreach (GameObject bloodParticles in GameObject.FindGameObjectsWithTag("Blood"))
        {
            Destroy(bloodParticles);
        }
    }
}
