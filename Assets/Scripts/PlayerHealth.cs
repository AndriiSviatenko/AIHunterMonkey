using UnityEngine;
using UnityEngine.Events;

public sealed class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Events")]
    public UnityEvent<float> OnHealthChanged;
    public UnityEvent OnPlayerDeath;

    private SimpleHealth health;
    private float currentHealth;

    private void Awake()
    {
        health = GetComponent<SimpleHealth>();
        if (health == null)
        {
            health = gameObject.AddComponent<SimpleHealth>();
        }

        currentHealth = maxHealth;

        health.OnDamageTaken += HandleDamage;
        health.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.OnDamageTaken -= HandleDamage;
            health.OnDeath -= HandleDeath;
        }
    }

    private void HandleDamage(float damage)
    {
        currentHealth = Mathf.Max(0, currentHealth - damage);
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }

    private void HandleDeath()
    {
        OnPlayerDeath?.Invoke();
        Debug.Log("[PlayerHealth] Player died! Game Over.");
    }
}