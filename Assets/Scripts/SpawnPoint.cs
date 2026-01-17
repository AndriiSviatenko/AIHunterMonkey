using UnityEngine;

public sealed class SpawnPoint : MonoBehaviour
{
    [SerializeField] private bool visualizeInEditor = true;

    public Vector3 Position => transform.position;
    public Quaternion Rotation => transform.rotation;

    private void OnDrawGizmos()
    {
        if (!visualizeInEditor) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 2f);
    }
}