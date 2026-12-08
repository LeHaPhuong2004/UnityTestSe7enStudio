
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Camera Distance")]
    [SerializeField] private float distance = 5f;

    [Header("Camera Rotation")]
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField] private float minVerticalAngle = -30f;
    [SerializeField] private float maxVerticalAngle = 70f;

    private MovementManager movementManager;

    private float yaw;
    private float pitch = 15f;

    private void Awake()
    {
        // Automatically find MovementManager on parent
        movementManager = GetComponentInParent<MovementManager>();

        if (movementManager != null)
        {
            // Use the object containing MovementManager as target
            target = movementManager.transform;
        }
        else
        {
            Debug.LogError("MovementManager not found in parent!");
        }
    }

    private void Start()
    {
        if (target == null) return;

        // Initialize camera rotation
        Vector3 direction = transform.position -
                            (target.position + targetOffset);

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion initialRotation =
                Quaternion.LookRotation(-direction.normalized);

            yaw = initialRotation.eulerAngles.y;
            pitch = initialRotation.eulerAngles.x;

            if (pitch > 180f)
                pitch -= 360f;
        }
        else
        {
            yaw = target.eulerAngles.y;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Rotate camera while holding left mouse button
        if (Input.GetMouseButton(0))
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            pitch = Mathf.Clamp(
                pitch,
                minVerticalAngle,
                maxVerticalAngle
            );
        }

        // Rotate parent object with camera yaw
        if (movementManager == null || !movementManager.IsDead)
        {
            target.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        // Calculate camera position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 targetPosition = target.position + targetOffset;

        Vector3 offset =
            rotation * new Vector3(0f, 0f, -distance);

        transform.SetPositionAndRotation(
            targetPosition + offset,
            rotation
        );
    }
}
