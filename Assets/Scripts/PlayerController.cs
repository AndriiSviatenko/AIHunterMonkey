using UnityEngine;

public sealed class PlayerController : MonoBehaviour
{
    [Header("Look Settings")]
    [SerializeField] private float sensitivity = 3f;
    [SerializeField] private Camera viewCamera;
    [SerializeField] private float minXRotation = -80f;
    [SerializeField] private float maxXRotation = 80f;

    private float xRotation = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (viewCamera == null)
            viewCamera = GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        HandleLook();
    }

    private void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minXRotation, maxXRotation);

        viewCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}