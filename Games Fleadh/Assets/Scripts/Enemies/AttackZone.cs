using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using static UnityEngine.GraphicsBuffer;

public class AttackZone : MonoBehaviour
{
    private bool playerInRange = false;
    private bool attacking = false;
    [SerializeField] private float attackDelay = 0.5f;
    private GameObject owner;
    private GameObject player;
    private Health Health;
    private Animator animator;
    private AudioSource audioSource;
    [SerializeField] private AudioClip attack;
    [HideInInspector] public bool dead;

    void Start()
    {
        player = GameObject.Find("Player");
        owner = transform.parent.gameObject;
        Health = player.GetComponent<Health>();
        animator = owner.GetComponent<Animator>();
        audioSource = owner.transform.Find("audioSource").GetComponent<AudioSource>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (dead || transform.parent.GetComponent<IFreezable>().frozen) { return; }

        if (collision.name.Equals(player.name))
        {
            playerInRange = true;
            if (!attacking)
            {
                attacking = true;
                animator.SetTrigger("Attack");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision) return;
        if (collision.gameObject == player) { playerInRange = false; }
    }


    public void AttackOver()
    {
        //if (!this || !gameObject) return;
        StartCoroutine(AttackDelay());
    }

    private IEnumerator AttackDelay()
    {
        yield return new WaitForSeconds(attackDelay);
        attacking = false;
    }

    public void Damage() 
    {
        if (dead || transform.parent.GetComponent<IFreezable>().frozen) { return; }

        audioSource.PlayOneShot(attack, 5f);
        if (playerInRange) 
        { 
            Health.Damage(); 
        } 
    }
}