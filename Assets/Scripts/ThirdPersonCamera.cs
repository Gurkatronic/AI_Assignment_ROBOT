using System;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    private const float YMin = -50.0f;
    private const float YMax = 50.0f;

    public Transform lookAt;

    [SerializeField] private float cameraSensitivity = 4.0f;
    [SerializeField] private float speedZoom = 15.0f;
    [SerializeField] private float speedOffset = 15.0f;
    [SerializeField] private float speedDistance = 15.0f;

    [SerializeField] private Vector3 roamingOffset;
    [SerializeField] private float roamingDistance = 5.0f;
    [SerializeField] private float roamingZoom = 60.0f;

    [SerializeField] private Vector3 aimingOffset;
    [SerializeField] private float aimingDistance = 2.0f;
    [SerializeField] private float aimingZoom = 40.0f;

    private float currentX = 0.0f;
    private float currentY = 0.0f;
    private Vector3 currentOffset = Vector3.zero;
    private float currentDistance = 0.0f;
    private float currentZoom = 0.0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        currentOffset = roamingOffset;
        currentDistance = roamingDistance;
        currentZoom = roamingZoom;

        Camera.main.fieldOfView = roamingZoom;
    }

    private void LateUpdate()
    {
        if (lookAt == null) return;
        UpdateThirdPersonCamera();
    }

    public void UpdateThirdPersonCamera()
    {
        bool isAiming = Input.GetMouseButton(1);

        Vector3 targetOffset = isAiming ? aimingOffset : roamingOffset;
        float targetDistance = isAiming ? aimingDistance : roamingDistance;
        float targetZoom = isAiming ? aimingZoom : roamingZoom;

        currentOffset = Vector3.MoveTowards(currentOffset, targetOffset, speedOffset * Time.deltaTime);
        currentDistance = Mathf.MoveTowards(currentDistance, targetDistance, speedDistance * Time.deltaTime);
        currentZoom = Mathf.MoveTowards(currentZoom, targetZoom, speedZoom * Time.deltaTime);

        if (Camera.main != null)
        {
            Camera.main.fieldOfView = currentZoom;
        }

        currentX += Input.GetAxis("Mouse X") * cameraSensitivity;
        currentY -= Input.GetAxis("Mouse Y") * cameraSensitivity;
        currentY = Mathf.Clamp(currentY, YMin, YMax);

        Vector3 finalOffset = (transform.right * currentOffset.x) +
                              (transform.up * currentOffset.y) +
                              (transform.forward * currentOffset.z);

        Vector3 direction = new Vector3(0, 0, -currentDistance);
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        transform.position = lookAt.position + finalOffset + (rotation * direction);
        transform.LookAt(lookAt.position + finalOffset);
    }
}