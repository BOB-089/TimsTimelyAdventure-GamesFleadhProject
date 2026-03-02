using UnityEngine;
using UnityEngine.UI;

public class HeartsUI : MonoBehaviour
{
    private Health playerHealthScript;

    [SerializeField] private GameObject[] hearts;
    private int health;

    private void Start()
    {
        playerHealthScript = GameObject.Find("Player").GetComponent<Health>();
    }

    public void Update()
    {
        if (health != playerHealthScript.health)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].SetActive(i < playerHealthScript.health);
            }
        }
        health = playerHealthScript.health;
    }
}