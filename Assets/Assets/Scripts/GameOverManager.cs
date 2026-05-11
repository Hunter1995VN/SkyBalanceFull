using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI currentScoreText; 
    [SerializeField] private TextMeshProUGUI highScoreText;    
    private bool isGameOver = false;


    public void ShowGameOver(float score)
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // Dừng thời gian

        currentScoreText.text = "Score: " + Mathf.RoundToInt(score).ToString();

        // Lưu điểm cao theo tên Scene để mỗi màn có High Score riêng
        string highScoreKey = "HighScore_" + SceneManager.GetActiveScene().name;
        float highScore = PlayerPrefs.GetFloat(highScoreKey, 0f);

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetFloat(highScoreKey, highScore);
            PlayerPrefs.Save();
        }

        highScoreText.text = "High Score: " + Mathf.RoundToInt(highScore).ToString();
    }
    // ... (Restart và MainMenu functions)
    public void RestartGame()
    {
        Time.timeScale = 1f; // Reset thời gian trước khi load lại
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Reset thời gian trước khi về Menu
        SceneManager.LoadScene("MainMenu");
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}
