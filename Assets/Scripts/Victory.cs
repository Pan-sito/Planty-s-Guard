using TMPro;
using UnityEngine;

public class Victory : MonoBehaviour
{
    public GameObject victoryScreen;

    public float enemysDefeated;

    private float totalEnemys;

    private float actualHorde;

    private float totalHordes;

    public TextMeshProUGUI enemysDefeatedText;
    public TextMeshProUGUI hordeText;

    public static Victory instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        actualHorde = 1;
        totalHordes = 3;
        totalEnemys = GameObject.FindGameObjectsWithTag("Enemy").Length;
        enemysDefeatedText.text = $"Enemys defeated: {enemysDefeated}/{totalEnemys}";
        hordeText.text = $"Hordes: {actualHorde}/{totalHordes}";
    }

  
    void Update()
    {
        if (enemysDefeated == totalEnemys)
        {
            if(actualHorde != 3)
            {
                actualHorde += 1;
                enemysDefeated = 0;
                totalEnemys = GameObject.FindGameObjectsWithTag("Enemy").Length;
                enemysDefeatedText.text = $"Enemys defeated: {enemysDefeated}/{totalEnemys}";
                hordeText.text = $"Hordes: {actualHorde}/{totalHordes}";
            }
            else
            {
                enemysDefeatedText.text = $"Enemys defeated: {enemysDefeated}/{totalEnemys}";
                hordeText.text = $"Hordes: {actualHorde}/{totalHordes}";
            }
        }
        if (actualHorde == totalHordes)
        {
            victoryScreen.SetActive(true);
            Time.timeScale = 0f;
        }
        enemysDefeatedText.text = $"Enemys defeated: {enemysDefeated}/{totalEnemys}";
        hordeText.text = $"Hordes: {actualHorde}/{totalHordes}";
    }
}