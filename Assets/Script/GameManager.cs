using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] GameObject winCanvas;
    [SerializeField] GameObject loseCanvas;

    int enemiesAlive;
    int totalWaves = 3;
    int currentWave = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
    }

    public void RegisterEnemy()
    {
        enemiesAlive++;
    }

    public void UnregisterEnemy()
    {
        enemiesAlive--;

        if (enemiesAlive <= 0)
        {
            CheckWaveCompletion();
        }
    }

    void CheckWaveCompletion()
    {
        currentWave++;
        
        if (currentWave >= totalWaves)
        {
            WinGame();
        }
    }

    public void PlayerDied()
    {
        loseCanvas.SetActive(true);
        Time.timeScale = 0;
    }

    public void WinGame()
    {
        winCanvas.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
