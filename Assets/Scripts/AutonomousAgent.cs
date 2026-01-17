using UnityEngine;

public sealed class AutonomousAgent : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 6f;
    [SerializeField] private Transform[] navigationPoints;

    [Header("Components")]
    [SerializeField] private SimpleHealth health;
    [SerializeField] private GameObject visualRoot;

    private IMovementAgent movement;
    private Vector3[] pointPositions;

    private void Awake()
    {
        if (health == null)
            health = GetComponent<SimpleHealth>();

        if (visualRoot == null)
            visualRoot = transform.GetChild(0).gameObject;

        InitializeMovement();
    }

    private void Update()
    {
        movement?.Tick(Time.deltaTime);
    }

    private void InitializeMovement()
    {
        if (navigationPoints == null || navigationPoints.Length == 0)
        {
            Debug.LogWarning($"[AutonomousAgent] No navigation points assigned to {gameObject.name}");
            return;
        }

        pointPositions = new Vector3[navigationPoints.Length];
        for (int i = 0; i < pointPositions.Length; i++)
        {
            pointPositions[i] = navigationPoints[i].position;
        }

        movement = new TreeJumpMovement(transform, pointPositions, speed);
    }

    public void SetNavigationPoints(Transform[] points)
    {
        navigationPoints = points;
        InitializeMovement();
    }
}