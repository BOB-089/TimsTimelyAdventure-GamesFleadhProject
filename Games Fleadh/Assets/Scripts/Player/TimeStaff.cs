using UnityEngine;
using UnityEngine.InputSystem;

public class TimeStaff : MonoBehaviour
{
    private Vector3 mousePos;
    private GameObject timeStaff;
    private bool slowTime = false;
    [SerializeField] private float slowSpeed = 0.5f;
    [SerializeField] private float slowRate = 2f;

    void Start()
    {
        timeStaff = GameObject.Find("TimeStaff");
        //mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }

    void Update()
    {
        slowTime = Mouse.current.rightButton.isPressed;
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3 direction = mousePos - timeStaff.transform.position;
        timeStaff.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 45);
    }

    void FixedUpdate()
    {
        Time.timeScale = Mathf.MoveTowards(Time.timeScale, (slowTime ? slowSpeed : 1f), Time.unscaledDeltaTime * slowRate);
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }

    public void Fire()
    {
        //...
    }
}
