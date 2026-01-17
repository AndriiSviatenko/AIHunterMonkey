using UnityEngine;

public sealed class HitScanWeapon : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Camera viewCamera;
    [SerializeField] private float range = 200f;
    [SerializeField] private float damage = 50f;
    [SerializeField] private LayerMask targetMask = -1;

    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem hitEffectPrefab;
    [SerializeField] private AudioClip shootSound;

    private AudioSource audioSource;

    private void Start()
    {
        if (viewCamera == null)
            viewCamera = GetComponentInChildren<Camera>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ExecuteShot();
        }
    }

    private void ExecuteShot()
    {
        PlayShootSound();

        Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range, targetMask))
        {
            SpawnHitEffect(hit);

            if (hit.collider.TryGetComponent<ITarget>(out var target))
            {
                target.ApplyDamage(damage);
            }
        }
    }

    private void SpawnHitEffect(RaycastHit hit)
    {
        if (hitEffectPrefab == null) return;

        Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
    }

    private void PlayShootSound()
    {
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
    }
}