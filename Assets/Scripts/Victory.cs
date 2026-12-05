using TMPro;
using UnityEngine;

public class Victory : MonoBehaviour
{
    public GameObject victoryScreen;

    public float enemysDefeated;

    public float totalEnemys;

    private float actualHorde;

    private float totalHordes;
    public int totalGems;

    public TextMeshProUGUI enemysDefeatedText;
    public TextMeshProUGUI hordeText;

    public TextMeshProUGUI gemsText;

    public static Victory instance;

    public Spawners[] spawners;

    private int enemysToSpawn = 3;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        actualHorde = 1;
        totalHordes = 3;
        UpdateText();
    }

  
    void Update()
    {
        gemsText.text = $"x {totalGems}";
        if (enemysDefeated == totalEnemys)
        {
            if(actualHorde != 4)
            {
                actualHorde += 1;
                totalEnemys = 0;
                foreach (Spawners spawner in spawners) 
                {
                    spawner.StartCoroutine(spawner.spawnEnemy(enemysToSpawn));
                }
                enemysToSpawn += 3;
                enemysDefeated = 0;
                UpdateText();
            }
            else
            {
                UpdateText();
            }
        }
        if (actualHorde == totalHordes + 1)
        {
            victoryScreen.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            int bestScore = PlayerPrefs.GetInt("Best Score", 0);
            if(totalGems > bestScore)
            {
                PlayerPrefs.SetInt("Best Score", totalGems);
            }
        }
        UpdateText();
    }
    public void UpdateText() 
    {
        enemysDefeatedText.text = $"Enemys defeated: {enemysDefeated}/{totalEnemys}";
        hordeText.text = $"Hordes: {actualHorde}/{totalHordes}";
        gemsText.text = $"x {totalGems}";
    }
}