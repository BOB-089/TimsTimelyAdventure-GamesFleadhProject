using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GoldUI : MonoBehaviour
{
    private GameObject player;
    private Health HealthScript;
    private TMP_Text goldText;

    void Start()
    {
        player = GameObject.Find("Player");
        HealthScript = player.GetComponent<Health>();
        goldText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        goldText.text = "Gold: " + HealthScript.gold.ToString();
    }
}
