using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public Timer timer;
    public GameObject levelEnd;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            timer.StopTimer();
            levelEnd.SetActive(true);
        }
    }
}
