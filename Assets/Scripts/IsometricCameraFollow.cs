
using UnityEngine;

public class IsometricCameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField]
    private Vector3 offset =
        new Vector3(-10f, 12f, -10f);

    [SerializeField]
    private Vector3 cameraRotation =
        new Vector3(40f, 45f, 0f);

    [SerializeField] private float smoothSpeed = 5f;

    private void Start()
    {
        if (target == null) return;

        transform.position = target.position + offset;
        transform.rotation = Quaternion.Euler(cameraRotation);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime)
        );

        transform.rotation = Quaternion.Euler(cameraRotation);
    }
}
