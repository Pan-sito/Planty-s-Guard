using System.Collections;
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

    public Renderer[] enemyRenderers;
    private Material[][] enemyMaterials;
    private Color[][] originalColors;
    public int flashCount;
    public float flashDuration;
    private Coroutine flashCoroutine;
    public GameObject deathParticle;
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
        enemyMaterials = new Material[enemyRenderers.Length][];
        originalColors = new Color[enemyRenderers.Length][];
        for (int i = 0; i < enemyRenderers.Length; i++)
        {
            enemyMaterials[i] = enemyRenderers[i].materials;
            originalColors[i] = new Color[enemyMaterials[i].Length];
            for (int j = 0; j < enemyMaterials[i].Length; j++)
            {
                originalColors[i][j] = enemyMaterials[i][j].color;
            }
        }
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
        if (collision.gameObject.CompareTag("Planty"))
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
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        RestoreOriginalColors();
        flashCoroutine = StartCoroutine(FlashRed());
        health -= 25;
        Destroy(collision.gameObject);
        healthBar.fillAmount = health / maxHealth;
        if (health <= 0)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            RestoreOriginalColors();
            GetComponent<CapsuleCollider>().enabled = false;
            animator.SetTrigger("Death");
            agent.isStopped = true;
            Instantiate(item, gemOrigin.position, Quaternion.identity);
            GameObject newParticle = Instantiate(deathParticle, gemOrigin.position, Quaternion.identity);
            Destroy(newParticle, 2f);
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

    private IEnumerator FlashRed()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetEnemyColor(Color.red);
            yield return new WaitForSeconds(flashDuration);
            RestoreOriginalColors();
            yield return new WaitForSeconds(flashDuration);
        }
        flashCoroutine = null;
    }

    private void SetEnemyColor(Color color)
    {
        foreach (Material[] materials in enemyMaterials)
        {
            foreach (Material material in materials)
            {
                material.color = color;
            }
        }
    }

    private void RestoreOriginalColors()
    {
        for (int i = 0; i < enemyMaterials.Length; i++)
        {
            for (int j = 0; j < enemyMaterials[i].Length; j++)
            {
                enemyMaterials[i][j].color = originalColors[i][j];
            }
        }
    }
}