using UnityEngine;

public class Gems : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Victory.instance.totalGems++;
            Destroy(gameObject);
        }
    }
}
