using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameWinManager : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameWinUi;
    [SerializeField] private TextMeshProUGUI highScoreText;
    private bool isGameWin = false;

    private void Start()
    {
        if (gameWinUi != null)
        {
            gameWinUi.SetActive(false); // Phải ẩn đi khi bắt đầu game
        }
    }

    public void AddScore(int points)
    {
        // Chỉ cộng điểm nếu chưa thắng
        if (!isGameWin)
        {
            score += points;
        }
    }

    public void GameWin(float finalScore)
    {
        if (isGameWin) return;

        isGameWin = true;
        if (gameWinUi != null)
        {
            gameWinUi.SetActive(true);
        }

        // Cập nhật text hiển thị (Thêm chữ Total Score)
        if (scoreText != null)
        {
            scoreText.text = "Total Score: " + Mathf.RoundToInt(finalScore).ToString();
        }

        // Lưu High Score tương tự GameOverManager
        string highScoreKey = "HighScore_" + SceneManager.GetActiveScene().name;
        float highScore = PlayerPrefs.GetFloat(highScoreKey, 0f);

        if (finalScore > highScore)
        {
            highScore = finalScore;
            PlayerPrefs.SetFloat(highScoreKey, highScore);
            PlayerPrefs.Save();
        }

        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + Mathf.RoundToInt(highScore).ToString();
        }

        PlayerPrefs.SetFloat("CurrentSessionScore", finalScore);
        PlayerPrefs.Save();

        Time.timeScale = 0;
        Debug.Log($"Game Win! Total Score: {finalScore} (Saved to Session)");
    }

    private void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Total Score: " + score.ToString();
        }
    }
    public void NextRound()
    {
        Time.timeScale = 1f;

        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        SceneManager.LoadScene(nextScene);
    }

    public void Restart()
    {
        Time.timeScale = 1f; // Reset thời gian trước khi load lại
        // Khi Restart thì load lại Scene này, điểm sẽ lấy từ đầu màn (đã được lưu khi thắng màn trước)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        // Reset điểm của cả quá trình chơi khi quay về Menu chính
        PlayerPrefs.DeleteKey("CurrentSessionScore");

        SceneManager.LoadScene("MainMenu");
    }
    public bool IsGameWin()
    {
        return isGameWin;
    }
}