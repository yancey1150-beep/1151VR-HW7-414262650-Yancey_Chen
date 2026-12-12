using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Manages the game session: tracks collected money notified by the player,
/// runs the countdown timer, updates HUD text, and stops gameplay when time runs out.
/// </summary>
public class GameDirector : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField, Min(1f)] private float gameDuration = 60f;
    [SerializeField] private float lowTimeThreshold = 10f;
    [SerializeField] private bool pauseTimeScaleOnGameOver = true;

    [Header("Scene References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private CoinFactory coinFactory;

    [Header("UI References")]
    [SerializeField] private Text moneyText;
    [SerializeField] private Text timerText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalMoneyText;

    [Header("Timer Colors")]
    [SerializeField] private Color normalTimerColor = Color.white;
    [SerializeField] private Color lowTimerColor = new Color(1f, 0.42f, 0.42f, 1f);

    public int Money => money;
    public float RemainingTime => remainingTime;
    public bool IsGameOver => isGameOver;

    private int money;
    private float remainingTime;
    private bool isGameOver;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (player == null)
        {
            player = FindAnyObjectByType<PlayerController>();
        }

        if (coinFactory == null)
        {
            coinFactory = FindAnyObjectByType<CoinFactory>();
        }
    }

    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        if (isGameOver)
        {
            if (WasRestartKeyPressed())
            {
                RestartGame();
            }
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            EndGame();
            return;
        }

        UpdateTimerUI();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        money = 0;
        remainingTime = Mathf.Max(0f, gameDuration);
        isGameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (player != null)
        {
            player.ResetPosition();
            player.SetCanMove(true);
        }

        if (coinFactory != null)
        {
            coinFactory.ClearSpawnedCoins();
            coinFactory.StartSpawning();
        }

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    /// <summary>
    /// Receives score updates from <see cref="PlayerController"/> when a coin is caught.
    /// </summary>
    public void AddMoney(int amount)
    {
        if (isGameOver || amount == 0)
        {
            return;
        }

        money += amount;
        UpdateMoneyUI();
    }

    public void EndGame()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        if (player != null)
        {
            player.SetCanMove(false);
        }

        if (coinFactory != null)
        {
            coinFactory.StopSpawning();
            coinFactory.FreezeSpawnedCoins();
        }

        FallingCoin[] remainingCoins = FindObjectsByType<FallingCoin>();
        for (int i = 0; i < remainingCoins.Length; i++)
        {
            remainingCoins[i].SetFalling(false);
        }

        if (finalMoneyText != null)
        {
            finalMoneyText.text = $"Final Money: ${money:N0}";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (pauseTimeScaleOnGameOver)
        {
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${money:N0}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Timer: {remainingTime:0.0}s";
            timerText.color = remainingTime <= lowTimeThreshold ? lowTimerColor : normalTimerColor;
        }
    }

    private static bool WasRestartKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }
}
