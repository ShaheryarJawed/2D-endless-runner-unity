using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private UIManager uiManager;

    private int totalScore;
    private int coinsCollected;
    private bool isGameActive;
    private bool isGameStarted;
    private float gameTime;
    private static bool shouldAutoStart = false;

    public int TotalScore => totalScore;
    public bool IsGameActive => isGameActive;
    public bool IsGameStarted => isGameStarted;
    public static bool ShouldAutoStart => shouldAutoStart;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        isGameStarted = false;
        isGameActive = false;
        
        if (shouldAutoStart)
        {
            shouldAutoStart = false;
            StartGameFromMenu();
        }
    }

    private void Update()
    {
        if (isGameActive)
        {
            gameTime += Time.deltaTime;
            totalScore = (int)gameTime + (coinsCollected * 10);
            uiManager.UpdateScore(totalScore);
        }
    }

    public void StartGameFromMenu()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.RestartAudio();
        }
        StartGame();
    }

    private void StartGame()
    {
        totalScore = 0;
        coinsCollected = 0;
        gameTime = 0f;
        isGameActive = true;
        isGameStarted = true;
        uiManager.HideGameOver();
    }

    public void AddCoin()
    {
        coinsCollected++;
    }

    public void GameOver()
    {
        isGameActive = false;
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOverSound();
        }
        
        uiManager.ShowGameOver();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        shouldAutoStart = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
