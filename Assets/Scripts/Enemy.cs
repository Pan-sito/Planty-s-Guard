using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent agent;

    public float health;

    private float maxHealth;

    public Image healthBar;

    public float damage;

    public float speed;

    private Animator animator;

    public GameObject item;
    public AudioSource audioSource;
    public AudioClip hitSound;
    public AudioClip damageSound;
    public AudioClip deathSound;
    private float timer = 2f;
    public Transform gemOrigin;
    private enum enemyState
    {
        tracking,
        attacking
        
    }
    private enemyState state;

    void Start()
    {
        state = enemyState.tracking;
        audioSource = GetComponent<AudioSource>();
        agent = GetComponent<NavMeshAgent>();
        InvokeRepeating("FollowPlayer", 1f, 0.5f);
        maxHealth = health;
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (state == enemyState.attacking) 
        {
            timer += Time.deltaTime;        
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Planty"))
        {
            state = enemyState.attacking;
        }
        if (collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(collision);
            audioSource.PlayOneShot(hitSound);
        }
    }

    private void OnDestroy()
    {
        Victory.instance.enemysDefeated += 1;
    }

    private void TakeDamage(Collision collision)
    {
        health -= 25;
        Destroy(collision.gameObject);
        healthBar.fillAmount = health / maxHealth;
        if(health <= 0)
        {
            GetComponent<CapsuleCollider>().enabled = false;
            animator.SetTrigger("Death");
            agent.isStopped = true;
            Instantiate(item, gemOrigin.position,Quaternion.identity);
            Destroy(gameObject, 5f);
            audioSource.PlayOneShot(deathSound);
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Planty"))
        {
            if (timer > 2f)
            {
                timer = 0;
                animator.SetTrigger("Attack");
                audioSource.PlayOneShot(damageSound);
            }   
        }
    }

    private void FollowPlayer()
    {
        agent.destination = GameObject.FindGameObjectWithTag("Planty").transform.position;      
    }

    private void OnEnable()
    {
        Victory.instance.totalEnemys++;
        Victory.instance.UpdateText();
    }
}