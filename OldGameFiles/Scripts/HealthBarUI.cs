using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class HealthBarUI : MonoBehaviour
{
    private GameObject player;
    private Health HealthScript;
    private float fillAmount;
    [SerializeField] private float offSet;

    private void Start()
    {
        player = GameObject.Find("Player");
        HealthScript = player.GetComponent<Health>();
    }

    void Update()
    {
        fillAmount = (HealthScript.health / 100f) * offSet;
        GetComponent<Image>().fillAmount = fillAmount;
    }
}
