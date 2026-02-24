using UnityEngine;

public class CircularSawManager : MonoBehaviour, IFreezable
{
    [HideInInspector] public bool frozen { get; set; }
    private CircularSawMovement circularSawMovement;
    private GameObject damageZone;


    private void Start()
    {
        circularSawMovement = GetComponent<CircularSawMovement>();
        damageZone = transform.Find("DamageZone").gameObject;
    }

    public void OnFreeze()
    {
        frozen = true;
        circularSawMovement.enabled = false;
        damageZone.SetActive(false);
    }

    public void OnUnfreeze()
    {
        frozen = false;
        circularSawMovement.enabled = true;
        damageZone.SetActive(true);
    }
}
