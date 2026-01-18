using UnityEngine;

public class Enemy : MonoBehaviour
{
    AgroZone AgroZone;
    AttackZone AttackZone;
    private AudioSource mainAudioSource;
    [SerializeField] private AudioClip[] steps;

    void Start()
    {
        mainAudioSource = transform.Find("MainAudioSource").GetComponent<AudioSource>();
        AgroZone = gameObject.transform.Find("AgroZone").gameObject.GetComponent<AgroZone>();
        AttackZone = gameObject.transform.Find("AttackZone").gameObject.GetComponent<AttackZone>();
    }

    void step() { mainAudioSource.PlayOneShot(steps[Random.Range(0, 1)]); }

    public void AttackOverRelay() { AttackZone.AttackOver(); }

    public void DamageRelay()  { AttackZone.Damage(); }
}
