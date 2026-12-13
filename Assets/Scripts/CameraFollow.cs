
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Camera Settings")]
    public float distance = 6f;
    public float height = 1.5f;
    public float sensitivity = 3f;

    [Header("Camera Rotation")]
    public float minPitch = 5f;
    public float maxPitch = 65f;
    public float pitch = 15f;

    [Header("Auto Recenter")]
    public float recenterSpeed = 4f;

    private float yaw;
    private Vector3 lastTargetPosition;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("Camera target is missing!");
            enabled = false;
            return;
        }

        yaw = target.eulerAngles.y;
        lastTargetPosition = target.position;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Hold right mouse button to rotate camera
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
        else
        {
            // Detect player movement
            float movement = Vector3.Distance(
                target.position,
                lastTargetPosition
            );

            // Return camera behind player when moving
            if (movement > 0.001f)
            {
                yaw = Mathf.LerpAngle(
                    yaw,
                    target.eulerAngles.y,
                    recenterSpeed * Time.deltaTime
                );
            }
        }

        // Calculate camera position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 focusPoint =
            target.position + Vector3.up * height;

        Vector3 cameraPosition =
            focusPoint - rotation * Vector3.forward * distance;

        transform.position = cameraPosition;
        transform.rotation = rotation;

        lastTargetPosition = target.position;
    }
}
