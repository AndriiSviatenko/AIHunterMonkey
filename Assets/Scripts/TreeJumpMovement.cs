using UnityEngine;

public sealed class TreeJumpMovement : IMovementAgent
{
    private readonly Transform transform;
    private readonly Vector3[] points;
    private readonly float speed;
    private int currentIndex;

    public TreeJumpMovement(Transform transform, Vector3[] points, float speed)
    {
        this.transform = transform;
        this.points = points;
        this.speed = speed;
        currentIndex = Random.Range(0, points.Length);
    }

    public void Tick(float deltaTime)
    {
        if (points == null || points.Length == 0) return;

        Vector3 target = points[currentIndex];
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * deltaTime
        );
        transform.forward = target;

        if (Vector3.Distance(transform.position, target) < 0.2f)
        {
            currentIndex = (currentIndex + Random.Range(1, points.Length)) % points.Length;
        }
    }
}