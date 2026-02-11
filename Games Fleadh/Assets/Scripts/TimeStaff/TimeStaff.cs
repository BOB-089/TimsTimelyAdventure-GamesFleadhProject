using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TimeStaff : MonoBehaviour
{
    private Vector3 mousePos;
    private UnityEngine.UI.Image slowMeterBar;
    private GameObject timeStaff;
    private GameObject firingPoint;
    private GameObject frozenObj;
    [SerializeField] private GameObject projectile;
    [SerializeField] private float freezeDuration = 2f;
    [SerializeField] private float slowSpeed = 0.5f;
    [SerializeField] private float slowRate = 2f;
    [SerializeField] private float slowMeterMax = 2f;
    [SerializeField] private float slowMeterChargeRate = 2f;
    [SerializeField] private float emptyMeterPenalty = 1f;
    private bool slowTime = false;
    private float slowMeter;

    void Start()
    {
        slowMeter = slowMeterMax;
        timeStaff = GameObject.Find("TimeStaff");
        slowMeterBar = GameObject.Find("SlowMeterBar").GetComponent<Image>();
        firingPoint = timeStaff.transform.Find("FiringPoint").gameObject;
    }

    void Update()
    {
        slowTime = Mouse.current.rightButton.isPressed;
        if (slowTime && slowMeter > 0) // slow time
        {
            Time.timeScale = Mathf.MoveTowards(Time.timeScale, (slowSpeed), Time.unscaledDeltaTime * slowRate);
            slowMeter -= Time.unscaledDeltaTime;
        }
        else // return time to normal
        {
            Time.timeScale = Mathf.MoveTowards(Time.timeScale, (1f), Time.unscaledDeltaTime * slowRate);
            slowMeter += Time.unscaledDeltaTime / slowMeterChargeRate;
        }
        if (slowTime && slowMeter <= 0) { slowMeter = -emptyMeterPenalty; } // apply penalty
        Time.fixedDeltaTime = 0.02f * Time.timeScale; // keeps physics running at 50 frames a second
        slowMeter = Mathf.Min(slowMeter, slowMeterMax); // clamp
        if (slowMeter >= 0)
        {
            slowMeterBar.fillAmount = Mathf.InverseLerp(0f, slowMeterMax, slowMeter);
            slowMeterBar.color = new Color(0f, 1f, 1f, 0.4f); // cyan
        }
        else
        {
            slowMeterBar.fillAmount = Mathf.InverseLerp(-emptyMeterPenalty, 0f, slowMeter);
            slowMeterBar.color = new Color(1f, 0f, 0f, 0.6f); // red
        }

        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3 direction = mousePos - timeStaff.transform.position;
        timeStaff.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 45);
    }

    public void OnFire()
    {
        GameObject projectileInstance = Instantiate(projectile, firingPoint.transform.position, firingPoint.transform.rotation);
        projectileInstance.GetComponent<TimeProjectile>().timeStaff = gameObject;
    }

    public void FreezeObject(GameObject obj)
    {
        if (frozenObj != null) { }
        var rb = obj.GetComponent<Rigidbody2D>();
        Vector3 velocity = rb.linearVelocity;
        rb.bodyType = RigidbodyType2D.Static;

    }
}
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Freeze(float duration)
    {
        if (!frozen)
            StartCoroutine(FreezeRoutine(duration));
    }

    private System.Collections.IEnumerator FreezeRoutine(float duration)
    {
        frozen = true;

        // Save current velocity
        savedVelocity = rb.velocity;

        // Stop movement
        rb.velocity = Vector2.zero;
        rb.isKinematic = true; // fully freezes physics

        // Wait
        yield return new WaitForSeconds(duration);

        // Restore movement
        rb.isKinematic = false;
        rb.velocity = savedVelocity;

        frozen = false;
    }
}*/