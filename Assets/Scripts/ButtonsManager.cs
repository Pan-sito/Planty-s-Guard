using StarterAssets;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonsManager : MonoBehaviour
{
    public GameObject Screen;

    public GameObject menu;

    private StarterAssetsInputs inputs;

    void Start()
    {
        inputs = GameObject.FindGameObjectWithTag("Player").GetComponent<StarterAssetsInputs>();  
    }

 
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            menu.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            inputs.cursorInputForLook = false;
        }
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene(("MainMenu"));
        Time.timeScale = 1f;
    }
    public void StartGame()
    {
        SceneManager.LoadScene(("Level"));
        Time.timeScale = 1f;
    }
    public void Continue()
    {
        menu.SetActive(false);
        Time.timeScale = 1f;
        inputs.cursorInputForLook = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void RetryButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }

    public void Quit()
    {
        Application.Quit();
    }

}