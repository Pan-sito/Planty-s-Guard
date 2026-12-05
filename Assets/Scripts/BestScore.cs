using TMPro;
using UnityEngine;

public class BesrScore : MonoBehaviour
{
    public TextMeshProUGUI BestScoreText;
    void Start()
    {
        BestScoreText.text = $"Best Score: {PlayerPrefs.GetInt("Best Score", 0)}";
    }
}