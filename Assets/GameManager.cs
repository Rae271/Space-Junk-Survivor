using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int lives = 3;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI powerupText;

    public GameObject gameOverPanel;
    public GameObject shieldVisual;

    public bool hasShield = false;
    public bool slowMotionActive = false;

    public string mainMenuSceneName = "MainMenu";

    private bool isGameOver = false;
    private float scoreTimer = 0f;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;

        gameOverPanel.SetActive(false);

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }

        UpdateScoreText();
        UpdateLivesText();

        if (powerupText != null)
        {
            powerupText.text = "";
        }
    }

    void Update()
    {
        if (!isGameOver)
        {
            scoreTimer += Time.deltaTime;

            if (scoreTimer >= 1f)
            {
                score += 5;
                scoreTimer = 0f;
                UpdateScoreText();
            }
        }
    }

    public void AddScore(int amount)
    {
        if (!isGameOver)
        {
            score += amount;
            UpdateScoreText();
        }
    }

    public void LoseLife()
    {
        if (isGameOver)
            return;

        if (hasShield)
        {
            hasShield = false;

            if (shieldVisual != null)
            {
                shieldVisual.SetActive(false);
            }

            if (powerupText != null)
            {
                powerupText.text = "";
            }

            return;
        }

        lives--;
        UpdateLivesText();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void ActivateShield()
    {
        hasShield = true;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
        }

        if (powerupText != null)
        {
            powerupText.text = "Shield Active";
        }
    }

    public void ActivateSlowMotion(float duration)
    {
        if (!slowMotionActive)
        {
            StartCoroutine(SlowMotionRoutine(duration));
        }
    }

    IEnumerator SlowMotionRoutine(float duration)
    {
        slowMotionActive = true;

        if (powerupText != null)
        {
            powerupText.text = "Slow Motion Active";
        }

        Asteroid[] asteroids = FindObjectsByType<Asteroid>(FindObjectsSortMode.None);
        Scrap[] scraps = FindObjectsByType<Scrap>(FindObjectsSortMode.None);

        foreach (Asteroid asteroid in asteroids)
        {
            asteroid.speed *= 0.5f;
        }

        foreach (Scrap scrap in scraps)
        {
            scrap.speed *= 0.5f;
        }

        yield return new WaitForSeconds(duration);

        asteroids = FindObjectsByType<Asteroid>(FindObjectsSortMode.None);
        scraps = FindObjectsByType<Scrap>(FindObjectsSortMode.None);

        foreach (Asteroid asteroid in asteroids)
        {
            asteroid.speed *= 2f;
        }

        foreach (Scrap scrap in scraps)
        {
            scrap.speed *= 2f;
        }

        slowMotionActive = false;

        if (powerupText != null)
        {
            powerupText.text = "";
        }
    }

    public void GameOver()
    {
        isGameOver = true;

        SaveBestScore();

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void SaveBestScore()
    {
        int currentBest = PlayerPrefs.GetInt("BestScore", 0);

        if (score > currentBest)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }

    void UpdateLivesText()
    {
        livesText.text = "Lives: " + lives;
    }
}