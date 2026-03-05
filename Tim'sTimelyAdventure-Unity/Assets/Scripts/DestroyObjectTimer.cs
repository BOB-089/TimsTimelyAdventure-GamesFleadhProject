using UnityEngine;

public class DestroyObjectTimer : MonoBehaviour
{
    [SerializeField] private float time = 2f;

    void Start()
    {
        Destroy(gameObject, time);
    }
}
