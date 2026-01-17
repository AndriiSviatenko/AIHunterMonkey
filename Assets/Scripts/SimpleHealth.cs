using System;
using UnityEngine;

public sealed class SimpleHealth : MonoBehaviour, ITarget
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool destroyOnDeath = true;
    [SerializeField] private float destroyDelay = 0.1f;

    private float current;
    public event Action<float> OnDamageTaken;
    public event Action OnDeath;

    public Transform Transform => transform;
    public bool IsAlive => current > 0f;
    public float HealthPercentage => current / maxHealth;

    private void Awake()
    {
        current = maxHealth;
    }

    public void ApplyDamage(float value)
    {
        if (!IsAlive) return;

        current = Mathf.Max(0, current - value);
        OnDamageTaken?.Invoke(value);

        if (current <= 0f)
        {
            OnDeath?.Invoke();

            if (destroyOnDeath)
            {
                if (TryGetComponent<Collider>(out var collider))
                    collider.enabled = false;

                Destroy(gameObject, destroyDelay);
            }
        }
    }

    public void ResetHealth()
    {
        current = maxHealth;
    }
}