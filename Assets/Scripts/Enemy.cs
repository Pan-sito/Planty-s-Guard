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

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        InvokeRepeating("FollowPlayer", 1f, 0.5f);
        maxHealth = health;
        animator = GetComponentInChildren<Animator>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(collision);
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
            Instantiate(item, new Vector3(transform.position.x, 1, transform.position.z),Quaternion.identity);
            Destroy(gameObject, 5f);
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Planty"))
        {
            animator.SetTrigger("Attack");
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