using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject victoryPanel;
    public TextMeshProUGUI statsText;

    private float elapsedTime = 0f;
    private int pulseCount = 0;
    private bool isPlaying = false;

    void Start()
    {
        // Only show Start Menu on Level 1; go straight into gameplay on Level 2+
        if (ProgrammedMaze.currentLevel == 1)
        {
            startPanel.SetActive(true);
            victoryPanel.SetActive(false);
            Time.timeScale = 0f;
            isPlaying = false;
        }
        else
        {
            StartGame();
        }
    }

    void Update()
    {
        // Allow quitting anytime with Escape
        if (Input.GetKeyDown(KeyCode.Escape))
            QuitGame();

        if (isPlaying)
        {
            elapsedTime += Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.Space))
                pulseCount++;
        }
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        victoryPanel.SetActive(false);
        Time.timeScale = 1f;
        elapsedTime = 0f;
        pulseCount = 0;
        isPlaying = true;
    }

    public void ShowVictory()
    {
        isPlaying = false;
        Time.timeScale = 0f;
        victoryPanel.SetActive(true);

        if (statsText != null)
        {
            statsText.text = $"Level {ProgrammedMaze.currentLevel} Cleared!\nTime: {elapsedTime:F1}s\nPulses Used: {pulseCount}";
        }
    }

    public void NextLevel()
    {
        ProgrammedMaze.currentLevel++;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartGame()
    {
        ProgrammedMaze.currentLevel = 1;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}