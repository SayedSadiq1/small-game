using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public bool gameOver = false;
    public GameObject gameOverText;
    public GameObject restartButton;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    public void EndGame()
    {
        if (gameOver) return;

        Debug.Log("EndGame called");
        gameOver = true;

        if (gameOverText != null)
        {
            Debug.Log("Showing gameOverText");
            gameOverText.SetActive(true);
        }
        else
        {
            Debug.Log("gameOverText is NULL");
        }

        if (restartButton != null)
        {
            Debug.Log("Showing restartButton");
            restartButton.SetActive(true);
        }
        else
        {
            Debug.Log("restartButton is NULL");
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
{
    Debug.Log("Restart clicked");
    Time.timeScale = 1f;
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
}