using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TimeStaff : MonoBehaviour
{
    private Vector3 mousePos;
    private UnityEngine.UI.Image slowMeterBar;
    private GameObject timeStaff;
    private GameObject firingPoint;
    private Rigidbody2D frozenObjRb;
    [SerializeField] private GameObject projectile;
    [SerializeField] private float freezeDuration = 2f;
    [SerializeField] private float slowSpeed = 0.5f;
    [SerializeField] private float slowRate = 2f;
    [SerializeField] private float slowMeterMax = 2f;
    [SerializeField] private float slowMeterChargeRate = 2f;
    [SerializeField] private float emptyMeterPenalty = 1f;
    private bool slowTime = false;
    private float slowMeter;
    private Vector3 savedVelocity;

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

    public void FreezeObject(Rigidbody2D objRb)
    {
        if (frozenObjRb != null) { } // unfreeze
        frozenObjRb = objRb;
        savedVelocity = frozenObjRb.linearVelocity;
        frozenObjRb.bodyType = RigidbodyType2D.Static;
        StartCoroutine(unFreeze());
    }

    private System.Collections.IEnumerator unFreeze()
    {
        yield return new WaitForSeconds(freezeDuration);
        frozenObjRb.linearVelocity = savedVelocity;
        frozenObjRb.bodyType = RigidbodyType2D.Static; //Opposite
    }
}