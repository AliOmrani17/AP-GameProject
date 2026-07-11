using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject optionsMenu;
    public GameObject graphicsMenu;
    public GameObject languageMenu;

    void Start()
    {
        mainMenu.SetActive(true);
        optionsMenu.SetActive(false);
        graphicsMenu.SetActive(false);
        languageMenu.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenOptions()
    {
        mainMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void OpenGraphics()
    {
        optionsMenu.SetActive(false);
        graphicsMenu.SetActive(true);
    }

    public void CloseGraphics()
    {
        graphicsMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }

    public void OpenLanguage()
    {
        optionsMenu.SetActive(false);
        languageMenu.SetActive(true);
    }

    public void CloseLanguage()
    {
        languageMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }
}
