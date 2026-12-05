using System.Collections;
using UnityEngine;

public class Spawners : MonoBehaviour
{
    public GameObject enemy1;
    public GameObject enemy2;
    public GameObject enemy3;

    public IEnumerator spawnEnemy(int enemysToSpawn)
    {
        for (int i = 0; i < enemysToSpawn; i++)
        {
            int randomNum = Random.Range(0,3);
            GameObject randomEnemy = null;
            switch (randomNum)
            {
                case 0:
                    randomEnemy = enemy1;
                    break;
                case 1:
                    randomEnemy = enemy2;
                    break;
                case 2:
                    randomEnemy = enemy3;
                    break;
            }
            Instantiate(randomEnemy, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(1f);
        }
    }
}