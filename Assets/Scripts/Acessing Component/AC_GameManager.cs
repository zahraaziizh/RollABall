using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI poinText;
    public GameObject winText;

    [Header("Main Menu")]
    public GameObject mainMenuUI; // Canvas main menu
    public GameObject gameUI;     // Canvas UI in-game (timer, health, dll)

    [Header("Game Settings")]
    public float timeLimit = 60f;   // durasi permainan
    public int maxHealth = 3;       // nyawa awal
    public int totalPickups = 10;   // jumlah pickup untuk menang

    [HideInInspector] public float currentTime;
    [HideInInspector] public int currentHealth;
    [HideInInspector] public int currentPickupCount = 0;
    [HideInInspector] public bool gameEnded = false;

    void Start()
    {
        // Setup awal
        currentTime = timeLimit;
        currentHealth = maxHealth;
        winText.SetActive(false);
        UpdateUI();

        // Game belum jalan di awal (pause)
        Time.timeScale = 0f;
        if (mainMenuUI != null) mainMenuUI.SetActive(true);
        if (gameUI != null) gameUI.SetActive(false);
    }

    void Update()
    {
        if (!gameEnded && Time.timeScale > 0f)
        {
            // Timer jalan hanya kalau game aktif
            currentTime -= Time.deltaTime;
            if (currentTime < 0) currentTime = 0;
            timerText.text = "Time: " + Mathf.CeilToInt(currentTime);

            if (currentTime <= 0f)
            {
                GameOver("Time's Up!");
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (gameEnded) return;

        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;
        UpdateUI();

        if (currentHealth <= 0)
        {
            GameOver("You Lose!");
        }
    }

    public void CollectPickup()
    {
        if (gameEnded) return;

        currentPickupCount++;
        UpdateUI();
        if (currentPickupCount >= totalPickups)
        {
            GameOver("You Win!");
        }
    }

    void UpdateUI()
    {
        healthText.text = "Health: " + currentHealth;
        if (poinText != null)
        {
            poinText.text = "Count : " + currentPickupCount;
        }
    }

    void GameOver(string message)
    {
        gameEnded = true;
        winText.SetActive(true);
        winText.GetComponent<TextMeshProUGUI>().text = message;
        Time.timeScale = 0f; // pause game
    }

    public void StartGame()
    {
        // Mulai permainan dari main menu
        if (mainMenuUI != null) mainMenuUI.SetActive(false);
        if (gameUI != null) gameUI.SetActive(true);

        Time.timeScale = 1f; // resume game
        Debug.Log("Game dimulai!");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Keluar dari game (tidak tertutup di editor)");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
