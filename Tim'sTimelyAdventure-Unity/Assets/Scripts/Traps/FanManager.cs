using UnityEngine;
using static UnityEngine.ParticleSystem;

public class FanManager : MonoBehaviour, IFreezable
{
    [HideInInspector] public bool frozen { get; set; }
    private Effector2D effector;
    private GameObject damageZone;
    private AudioSource audioSource;
    public ParticleSystem particles;

    private void Start()
    {
        effector = transform.Find("WindEffector").GetComponent<Effector2D>();
        particles = transform.Find("Particle System").GetComponent<ParticleSystem>();
        audioSource = GetComponent<AudioSource>();
        damageZone = transform.Find("DamageZone").gameObject;
    }

    public void OnFreeze()
    {
        frozen = true;
        effector.enabled = false;
        particles.Stop();
        damageZone.SetActive(false);
        audioSource.Pause();
    }

    public void OnUnfreeze()
    {
        frozen = false;
        effector.enabled = true;
        particles.Play();
        damageZone.SetActive(true);
        audioSource.Play();
    }
}