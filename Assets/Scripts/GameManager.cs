using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>Quản lý điểm số, số mạng, trạng thái kết thúc và chơi lại.</summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Giao diện")]
    public Text scoreText;
    public Text livesText;
    public Text gameOverText;

    [Header("Thiết lập")]
    public int startingLives = 3;
    public KeyCode restartKey = KeyCode.R;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        Score = 0;
        Lives = startingLives;
        IsGameOver = false;

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        UpdateUI();
    }

    private void Update()
    {
        if (IsGameOver && Input.GetKeyDown(restartKey))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        Score += Mathf.Max(0, amount);
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        if (IsGameOver) return;
        Lives = Mathf.Max(0, Lives - Mathf.Max(1, amount));
        UpdateUI();

        if (Lives <= 0)
            EndGame();
    }

    private void EndGame()
    {
        IsGameOver = true;
        Time.timeScale = 0f; // Tạm dừng chuyển động của đạn và kẻ địch khi kết thúc.
        if (gameOverText != null)
            gameOverText.gameObject.SetActive(true);
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + Score;
        if (livesText != null)
            livesText.text = "Lives: " + Lives;
    }
}
