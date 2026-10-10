using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject gameOverPanel;
    public GameObject resumePanel;
    public GameObject winPanel;

    private bool isGameOver = false;
    private bool isPaused = false;

    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (resumePanel != null) resumePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            if (isPaused) 
                ResumeGame();
            else 
                PauseGame();
        }
        
    }

    public void ShowGameOverMenu()
    {
        isGameOver = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowWinMenu()
    {
        isGameOver = true;
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void PauseGame()
    {
        if (isGameOver) return;

        isPaused = true;
        if (resumePanel != null) resumePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (resumePanel != null) resumePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        if (UpgradeUI.Instance != null)
        {
            UpgradeUI.Instance.CloseMenu();
        }
        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}