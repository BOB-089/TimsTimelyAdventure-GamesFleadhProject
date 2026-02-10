using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using static UnityEngine.GraphicsBuffer;

public class AttackZone : MonoBehaviour
{
    private GameObject target;
    [SerializeField] private GameObject enemy;
    private AgroZone AgroZone;
    private Animator animator;
    private float movementSpeed = 0f;
    private bool attacking = false;
    [SerializeField] private float attackDelay = 0.5f;
    private Health Health;
    [SerializeField] private int damage = 10;
    private bool playerInRange = false;
    private AudioSource mainAudioSource;
    [SerializeField] private AudioClip attack;

    void Start()
    {
        mainAudioSource = enemy.transform.Find("MainAudioSource").GetComponent<AudioSource>();
        AgroZone = enemy.transform.Find("AgroZone").gameObject.GetComponent<AgroZone>();
        target = GameObject.Find("Player");
        Health = target.GetComponent<Health>();
        animator = enemy.GetComponent<Animator>();
        movementSpeed = AgroZone.movementSpeed;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.name.Equals(target.name))
        {
            playerInRange = true;
            if (!attacking)
            {
                attacking = true;
                animator.SetTrigger("Attack");
                animator.SetBool("Attacking", true);
                AgroZone.movementSpeed = 0f;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision) return;
        if (collision.gameObject == target) { playerInRange = false; }
    }


    public void AttackOver()
    {
        if (!this || !gameObject) return;
        attacking = false;
        StartCoroutine(AttackDelay());
    }

    private IEnumerator AttackDelay()
    {
        yield return new WaitForSeconds(attackDelay);
        if (!attacking ) 
        {
            animator.SetBool("Attacking", false);
            AgroZone.movementSpeed = movementSpeed;
        }
    }

    public void Damage() 
    {
        mainAudioSource.PlayOneShot(attack, 5f);
        if (playerInRange && !target.GetComponent<Player>().rolling) 
        { 
            Health.Hit(damage); 
        } 
    }
}