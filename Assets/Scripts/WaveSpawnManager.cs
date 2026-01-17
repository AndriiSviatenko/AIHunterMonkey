using System.Collections.Generic;
using UnityEngine;

public sealed class WaveSpawnManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private WaveConfiguration config;
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private SpawnPoint[] spawnPoints;
    [SerializeField] private Transform[] navigationPoints;
    [SerializeField] private Transform enemyContainer;

    [Header("Game State")]
    [SerializeField] private bool autoStart = true;
    [SerializeField] private int currentWaveIndex = 0;
    [SerializeField] private int enemiesAlive = 0;

    private enum WaveState { Idle, Spawning, Active, Complete }
    private WaveState state = WaveState.Idle;

    private float timer = 0f;
    private int enemiesToSpawn = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();

    public int CurrentWave => currentWaveIndex + 1;
    public int TotalWaves => config.WaveCount;
    public int EnemiesAlive => enemiesAlive;
    public bool IsWaveActive => state == WaveState.Active;
    public bool IsComplete => state == WaveState.Complete;

    private void Start()
    {
        ValidateReferences();

        if (enemyContainer == null)
        {
            enemyContainer = new GameObject("_EnemyContainer").transform;
        }

        if (autoStart)
        {
            StartNextWave();
        }
    }

    private void Update()
    {
        switch (state)
        {
            case WaveState.Spawning:
                UpdateSpawning();
                break;

            case WaveState.Active:
                UpdateActiveWave();
                break;
        }
    }

    private void UpdateSpawning()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f && enemiesToSpawn > 0)
        {
            SpawnEnemy();
            enemiesToSpawn--;

            if (enemiesToSpawn > 0)
            {
                var wave = config.GetWave(currentWaveIndex);
                timer = wave.spawnInterval;
            }
            else
            {
                state = WaveState.Active;
            }
        }
    }

    private void UpdateActiveWave()
    {
        // Remove destroyed enemies
        activeEnemies.RemoveAll(e => e == null);
        enemiesAlive = activeEnemies.Count;

        if (enemiesAlive == 0)
        {
            CompleteWave();
        }
    }

    private void SpawnEnemy()
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points available!");
            return;
        }

        SpawnPoint spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.Position,
            spawnPoint.Rotation,
            enemyContainer
        );

        // Configure enemy
        if (enemy.TryGetComponent<AutonomousAgent>(out var agent))
        {
            agent.SetNavigationPoints(navigationPoints);
        }

        // Scale health based on wave
        if (enemy.TryGetComponent<SimpleHealth>(out var health))
        {
            var wave = config.GetWave(currentWaveIndex);
            health.ResetHealth(); // Assumes SimpleHealth has ResetHealth method
        }

        activeEnemies.Add(enemy);
        enemiesAlive++;
    }

    private void CompleteWave()
    {
        Debug.Log($"[WaveSpawnManager] Wave {CurrentWave} completed!");

        currentWaveIndex++;

        if (currentWaveIndex < config.WaveCount)
        {
            var wave = config.GetWave(currentWaveIndex - 1);
            timer = wave.delayAfterWave;
            state = WaveState.Spawning;
            enemiesToSpawn = wave.enemyCount;
        }
        else
        {
            state = WaveState.Complete;
            Debug.Log("[WaveSpawnManager] All waves completed! Victory!");
        }
    }

    public void StartNextWave()
    {
        if (state != WaveState.Idle && state != WaveState.Complete) return;

        if (currentWaveIndex >= config.WaveCount)
        {
            Debug.Log("All waves already completed!");
            return;
        }

        var wave = config.GetWave(currentWaveIndex);
        enemiesToSpawn = wave.enemyCount;
        timer = 0f;
        state = WaveState.Spawning;

        Debug.Log($"[WaveSpawnManager] Starting wave {CurrentWave} ({enemiesToSpawn} enemies)");
    }

    private void ValidateReferences()
    {
        if (config == null)
        {
            Debug.LogError("[WaveSpawnManager] WaveConfiguration is missing!");
            enabled = false;
            return;
        }

        if (enemyPrefab == null)
        {
            Debug.LogError("[WaveSpawnManager] Enemy prefab is missing!");
            enabled = false;
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("[WaveSpawnManager] No spawn points assigned!");
            enabled = false;
            return;
        }
    }

    public void ResetWaves()
    {
        currentWaveIndex = 0;
        enemiesAlive = 0;
        state = WaveState.Idle;

        // Clear existing enemies
        foreach (var enemy in activeEnemies)
        {
            if (enemy != null) Destroy(enemy);
        }
        activeEnemies.Clear();
    }
}