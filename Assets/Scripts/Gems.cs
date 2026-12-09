using UnityEngine;

public class Gems : MonoBehaviour
{
    public AudioClip gemSound;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Victory.instance.totalGems++;
            Destroy(gameObject);
            AudioSource.PlayClipAtPoint(gemSound, transform.position);
        }
    }
}
