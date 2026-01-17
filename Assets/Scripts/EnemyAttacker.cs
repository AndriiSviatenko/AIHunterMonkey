using UnityEngine;

[RequireComponent(typeof(SimpleHealth))]
public sealed class EnemyAttacker : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem attackVFXPrefab;
    [SerializeField] private GameObject deathVFXPrefab;

    private Transform player;
    private SimpleHealth health;
    private float cooldownTimer;
    private bool isDead;

    private void Awake()
    {
        health = GetComponent<SimpleHealth>();
        health.OnDeath += HandleDeath;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (player == null)
        {
            Debug.LogWarning("[EnemyAttacker] Player not found!");
            enabled = false;
        }
    }

    private void Update()
    {
        if (isDead || player == null) return;

        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer <= 0f)
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance <= attackRange)
            {
                ExecuteAttack();
                cooldownTimer = attackCooldown;
            }
        }
    }

    private void ExecuteAttack()
    {
        if (player.TryGetComponent<ITarget>(out var target) && target.IsAlive)
        {
            target.ApplyDamage(attackDamage);
            SpawnAttackVFX();
        }
    }

    private void SpawnAttackVFX()
    {
        if (attackVFXPrefab == null || player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        Instantiate(attackVFXPrefab, transform.position + Vector3.up, Quaternion.LookRotation(direction));
    }

    private void HandleDeath()
    {
        isDead = true;

        if (deathVFXPrefab != null)
        {
            Instantiate(deathVFXPrefab, transform.position + Vector3.up, Quaternion.identity);
        }

        if (TryGetComponent<Collider>(out var collider))
            collider.enabled = false;

        if (TryGetComponent<Renderer>(out var renderer))
            renderer.enabled = false;
    }

    private void OnDestroy()
    {
        if (health != null)
            health.OnDeath -= HandleDeath;
    }
}