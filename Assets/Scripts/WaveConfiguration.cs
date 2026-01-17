using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "Game/Wave Configuration")]
public sealed class WaveConfiguration : ScriptableObject
{
    [System.Serializable]
    public struct WaveData
    {
        [Tooltip("Кількість ворогів у хвилі")]
        public int enemyCount;

        [Tooltip("Затримка між спаунами (сек)")]
        public float spawnInterval;

        [Tooltip("Затримка перед наступною хвилею (сек)")]
        public float delayAfterWave;

        [Tooltip("Множник здоров'я ворогів")]
        public float healthMultiplier;
    }

    [SerializeField]
    private WaveData[] waves = new WaveData[]
    {
        new WaveData { enemyCount = 3, spawnInterval = 1f, delayAfterWave = 5f, healthMultiplier = 1f },
        new WaveData { enemyCount = 5, spawnInterval = 0.8f, delayAfterWave = 5f, healthMultiplier = 1.2f },
        new WaveData { enemyCount = 8, spawnInterval = 0.6f, delayAfterWave = 5f, healthMultiplier = 1.5f }
    };

    public int WaveCount => waves.Length;

    public WaveData GetWave(int index)
    {
        if (index < 0 || index >= waves.Length)
        {
            Debug.LogWarning($"Wave index {index} out of range. Returning first wave.");
            return waves[0];
        }
        return waves[index];
    }
}