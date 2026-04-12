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
    [SerializeField, Range(1, 100)] private float timeProjectilePercantageCost = 1f;
    private bool slowTime = false;
    private float slowMeter;
    private Vector3 savedVelocity;
    private float savedGravity;
    private Color savedColor;
    private RigidbodyConstraints2D savedConstraints;
    [SerializeField] private GameObject freezeCirclePrefab;
    [SerializeField] private float startScale = 3f;
    [SerializeField] private float endScale = 1f;
    private GameObject activeFreezeCircle;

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
        if (slowTime && slowMeter > 0)
        {
            Time.timeScale = Mathf.MoveTowards(Time.timeScale, (slowSpeed), Time.unscaledDeltaTime * slowRate);
            slowMeter -= Time.unscaledDeltaTime;
        }
        else
        {
            Time.timeScale = Mathf.MoveTowards(Time.timeScale, (1f), Time.unscaledDeltaTime * slowRate);
            slowMeter += Time.unscaledDeltaTime / slowMeterChargeRate;
        }
        if (slowTime && slowMeter <= 0) { slowMeter = -emptyMeterPenalty; }
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        slowMeter = Mathf.Min(slowMeter, slowMeterMax);
        if (slowMeter >= 0)
        {
            slowMeterBar.fillAmount = Mathf.InverseLerp(0f, slowMeterMax, slowMeter);
            slowMeterBar.color = new Color(0f, 1f, 1f, 0.4f);
        }
        else
        {
            slowMeterBar.fillAmount = Mathf.InverseLerp(-emptyMeterPenalty, 0f, slowMeter);
            slowMeterBar.color = new Color(1f, 0f, 0f, 0.6f);
        }

        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3 direction = mousePos - timeStaff.transform.position;
        timeStaff.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 45);
    }

    public void OnFire()
    {
        if (slowMeter > 0)
        {
            GameObject projectileInstance = Instantiate(projectile, firingPoint.transform.position, firingPoint.transform.rotation);
            projectileInstance.GetComponent<TimeProjectile>().timeStaff = gameObject;
            slowMeter -= slowMeterMax * (timeProjectilePercantageCost / 100f);
            if (slowMeter < 0) { slowMeter = -emptyMeterPenalty; }
        }
        else { slowMeter = -emptyMeterPenalty; }
    }

    public void FreezeObject(Rigidbody2D objRb)
    {
        if (frozenObjRb == objRb) // keep same object frozen
        {
            StopAllCoroutines();
            StartCoroutine(UnFreezeTimer(objRb));
            return;
        }
        UnFreezeObject();
        frozenObjRb = objRb;
        savedVelocity = frozenObjRb.linearVelocity;
        savedGravity = objRb.gravityScale;
        savedConstraints = objRb.constraints;
        savedColor = objRb.GetComponent<SpriteRenderer>().color;
        objRb.linearVelocity = Vector2.zero;
        objRb.gravityScale = 0f;
        objRb.constraints = RigidbodyConstraints2D.FreezeAll;
        objRb.GetComponent<Animator>().speed = 0f;
        objRb.GetComponent<IFreezable>().OnFreeze();
        objRb.GetComponent<SpriteRenderer>().color = Color.cyan;
        activeFreezeCircle = Instantiate(freezeCirclePrefab, objRb.transform.position, Quaternion.identity);
        activeFreezeCircle.transform.SetParent(objRb.transform, worldPositionStays: true);
        Vector3 p = objRb.transform.lossyScale;
        activeFreezeCircle.transform.localScale = new Vector3(startScale / p.x, startScale / p.y, 1f);
        StartCoroutine(UnFreezeTimer(objRb));
    }

    private void UnFreezeObject()
    {
        if (frozenObjRb != null)
        {
            StopAllCoroutines();
            frozenObjRb.linearVelocity = savedVelocity;
            frozenObjRb.gravityScale = savedGravity;
            frozenObjRb.constraints = savedConstraints;
            frozenObjRb.GetComponent<Animator>().speed = 1f;
            frozenObjRb.GetComponent<IFreezable>().OnUnfreeze();
            frozenObjRb.GetComponent<SpriteRenderer>().color = savedColor;
            Destroy(activeFreezeCircle);
            activeFreezeCircle = null;
            frozenObjRb = null;
        }
    }

    private System.Collections.IEnumerator UnFreezeTimer(Rigidbody2D objRb)
    {
        float timer = freezeDuration;
        SpriteRenderer renderer = activeFreezeCircle.GetComponent<SpriteRenderer>();

        while (timer > 0f)
        {
            timer -= Time.unscaledDeltaTime;
            float timeLeft = 1f - (timer / freezeDuration);
            float newScale = Mathf.Lerp(startScale, endScale, timeLeft);
            Vector3 p = objRb.transform.lossyScale;
            activeFreezeCircle.transform.localScale = new Vector3(newScale / p.x, newScale / p.y, 1f);
            Color color = renderer.color;
            color.a = Mathf.Lerp(1f, 0f, timeLeft);
            renderer.color = color;
            yield return null;
        }

        if (frozenObjRb == objRb)
        {
            UnFreezeObject();
        }
    }
}
