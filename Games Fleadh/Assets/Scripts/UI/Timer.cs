using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI finalTimeText; // Assign "Your Time" text here in Inspector
    public TextMeshProUGUI personalBestText;

    float elapsedTime;
    bool isRunning = true;
    float personalBest = -1f;
    string pbKey;

    void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        pbKey = "PB_" + sceneName;

        if (PlayerPrefs.HasKey(pbKey))
        {
            personalBest = PlayerPrefs.GetFloat(pbKey);
            personalBestText.text = "Personal Best: " + FormatTime(personalBest);
        }
        else
        {
            personalBest = -1f;
            personalBestText.text = "Personal Best: --:--:---";
        }
    }

    void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;

        UpdateTimerUI(timerText, elapsedTime);
        timerText.text = FormatTime(elapsedTime);
    }

    void UpdateTimerUI(TextMeshProUGUI textUI, float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        textUI.text = string.Format("{0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);
    }

    public void StopTimer()
    {
        isRunning = false;
        finalTimeText.text = "Your Time: " + FormatTime(elapsedTime);

        // Check for new PB
        if (personalBest < 0 || elapsedTime < personalBest)
        {
            personalBest = elapsedTime;

            PlayerPrefs.SetFloat(pbKey, personalBest);
            PlayerPrefs.Save();

            personalBestText.text = "Personal Best: " + FormatTime(personalBest);
        }
        // Optional freeze
        Time.timeScale = 0f;
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        return string.Format("{0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);
    }

    /*public void ResetAllPBs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        personalBest = -1f;
        personalBestText.text = "Personal Best: --:--:---";
    }*/
}