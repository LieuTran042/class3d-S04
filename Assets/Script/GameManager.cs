using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    private int score = 0;
    private int totalEnemies;
    private bool gameOver = false;   // NEW — has the game already ended?
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }
    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;
        if (score >= totalEnemies)
        {
            WinGame();
        }
    }
     public void UpdateHealth(int health)
    {
        healthText.text = "Health: " + health;
    }
    void WinGame()
    {

        if (gameOver) return;    // NEW — already ended? do nothing
        gameOver = true;         // NEW — the game has ended now
        winPanel.SetActive(true);
        Time.timeScale = 0f;     // NEW — freeze after winning too
    }
    public void LoseGame()
    {

        if (gameOver) return;    // NEW — already ended? do nothing
        gameOver = true;         // NEW
        losePanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        Debug.Log("RestartGame was called!");

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}