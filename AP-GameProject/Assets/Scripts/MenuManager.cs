using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject optionsMenu;
    public GameObject graphicsMenu;
    public GameObject languageMenu;
    public GameObject Sound;

    public Button continueButton;

    private string saveFilePath;

    void Start()
    {
        Time.timeScale = 1f;
        saveFilePath = Application.persistentDataPath + "/gamesave.json";

        mainMenu.SetActive(true);
        optionsMenu.SetActive(false);
        graphicsMenu.SetActive(false);
        languageMenu.SetActive(false);
        Sound.SetActive(false);

        if (continueButton != null)
        {
            continueButton.interactable = File.Exists(saveFilePath);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            DeleteSaveData();
        }
    }

    public void StartNewGame()
    {
        Time.timeScale = 1f;
        DeleteSaveData();
        SceneManager.LoadScene("Level 1");
    }

    public void ContinueGame()
    {
        if (File.Exists(saveFilePath))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Level 1");
        }
    }

    public void StartGame()
    {
        StartNewGame();
    }

    private void DeleteSaveData()
    {
        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
        }

        if (continueButton != null)
        {
            continueButton.interactable = false;
        }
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
    public void OpenSound()
    {
        optionsMenu.SetActive(false);
        Sound.SetActive(true);
    }
    public void CloseSound()
    {
        Sound.SetActive(false);
        optionsMenu.SetActive(true);
    }
}