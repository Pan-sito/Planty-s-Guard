using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Planty : MonoBehaviour
{
    public float health;

    private float maxHealth;

    public float invulnerabilityTime;

    private float invulnerabilityTimer;

    public Image healthBar;

    public AudioSource audioSource;
    public AudioClip plantyDamage;

    public Renderer[] plantyRenderers;
    private Material[][] plantyMaterials;
    private Color[][] originalColors;
    public int flashCount;
    public float flashDuration;
    private Coroutine flashCoroutine;
    public GameObject deathParticle;
    void Start()
    {
        maxHealth = health;
        plantyMaterials = new Material[plantyRenderers.Length][];
        originalColors = new Color[plantyRenderers.Length][];
        for (int i = 0; i < plantyRenderers.Length; i++)
        {
            plantyMaterials[i] = plantyRenderers[i].materials;
            originalColors[i] = new Color[plantyMaterials[i].Length];
            for (int j = 0; j < plantyMaterials[i].Length; j++)
            {
                originalColors[i][j] = plantyMaterials[i][j].color;
            }
        }
    }

    
    void Update()
    {
        invulnerabilityTimer -= Time.deltaTime;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && invulnerabilityTimer <= 0)
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            health -= enemy.damage;
            healthBar.fillAmount = health / maxHealth;
            audioSource.PlayOneShot(plantyDamage);
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            RestoreOriginalColors();
            flashCoroutine = StartCoroutine(FlashRed());
            if (health <= 0)
            {
                if (flashCoroutine != null)
                {
                    StopCoroutine(flashCoroutine);
                }
                RestoreOriginalColors();
                StartCoroutine(Explode());
            }
            invulnerabilityTimer = invulnerabilityTime;
        }
    }

    private IEnumerator FlashRed()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetPlantyColor(Color.red);
            yield return new WaitForSeconds(flashDuration);
            RestoreOriginalColors();
            yield return new WaitForSeconds(flashDuration);
        }
        flashCoroutine = null;
    }
    private void SetPlantyColor(Color color)
    {
        foreach (Material[] materials in plantyMaterials)
        {
            foreach (Material material in materials)
            {
                material.color = color;
            }
        }
    }

    private void RestoreOriginalColors()
    {
        for (int i = 0; i < plantyMaterials.Length; i++)
        {
            for (int j = 0; j < plantyMaterials[i].Length; j++)
            {
                plantyMaterials[i][j].color = originalColors[i][j];
            }
        }
    }

    private IEnumerator Explode()
    {
        GameObject newParticle = Instantiate(deathParticle, transform.position, Quaternion.identity);
        Destroy(newParticle, 2f);
        GetComponent<Planty>().enabled = false;
        foreach(Renderer renderers in plantyRenderers)
        {
            renderers.enabled = false;
        }
        yield return new WaitForSeconds(1f);
        GameOver.instance.Defeat();
    }
}