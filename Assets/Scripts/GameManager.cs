using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.GraphicsBuffer;

public sealed class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveSpawnManager waveManager;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Game Events")]
    public UnityEvent OnGameStart;
    public UnityEvent OnGameOver;
    public UnityEvent OnVictory;

    private bool isGameActive = false;

    private void Start()
    {
        if (waveManager == null)
            waveManager = FindObjectOfType<WaveSpawnManager>();

        if (playerHealth == null)
            playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.OnPlayerDeath.AddListener(HandleGameOver);
        }

        StartGame();
    }

    private void Update()
    {
        if (!isGameActive) return;

        // Check for victory
        if (waveManager != null && waveManager.IsComplete)
        {
            HandleVictory();
        }
    }

    public void StartGame()
    {
        isGameActive = true;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;

        waveManager?.ResetWaves();
        waveManager?.StartNextWave();

        OnGameStart?.Invoke();
    }

    private void HandleGameOver()
    {
        isGameActive = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;

        OnGameOver?.Invoke();
    }

    private void HandleVictory()
    {
        isGameActive = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;

        OnVictory?.Invoke();
    }

    public void RestartGame()
    {
        // Reload scene or reset state
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
