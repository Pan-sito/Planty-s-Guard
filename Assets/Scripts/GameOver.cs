using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

public class GameOver : MonoBehaviour
{
    public GameObject defeatScreen;

    public static GameOver instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        defeatScreen.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Defeat()
    {
        defeatScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }
}