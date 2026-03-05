using UnityEngine;

public class CircularSawManager : MonoBehaviour, IFreezable
{
    [HideInInspector] public bool frozen { get; set; }
    private CircularSawMovement circularSawMovement;
    private GameObject damageZone;
     private AudioSource audioSource;

    private void Start()
    {
        circularSawMovement = GetComponent<CircularSawMovement>();
        audioSource = GetComponent<AudioSource>();
        damageZone = transform.Find("DamageZone").gameObject;
    }

    public void OnFreeze()
    {
        frozen = true;
        circularSawMovement.enabled = false;
        damageZone.SetActive(false);
        audioSource.Pause();
    }

    public void OnUnfreeze()
    {
        frozen = false;
        circularSawMovement.enabled = true;
        damageZone.SetActive(true);
        audioSource.Play();
    }
}
