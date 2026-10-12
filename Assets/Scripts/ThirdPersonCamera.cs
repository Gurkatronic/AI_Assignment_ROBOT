using System;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public struct CameraSettings
{
    public Vector3 Offset;
    public float Distance;
    public float Zoom;
}

public class ThirdPersonCamera : MonoBehaviour
{
    private const float YMin = -50.0f;
    private const float YMax = 50.0f;

    public Transform lookAt;

    private float currentX = 0.0f;
    private float currentY = 0.0f;
    public float sensivity = 4.0f;

    public float zoomSpeed;

    [SerializeField] CameraSettings FreeRoamSettings;
    [SerializeField] CameraSettings WeaponDrawnSettings;

    Vector3 currentOffset = Vector3.zero;
    float currentDistance = 0.0f;

    [SerializeField] float OffsetSpeed;
    [SerializeField] float DistanceSpeed;
    [SerializeField] Vector3 Camera_offset;
    [SerializeField] float Camera_distance;
    [SerializeField] float Camera_zoom;

    float defaultZoom = 0.0f;


    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        defaultZoom = Camera.main.fieldOfView;
        currentDistance = FreeRoamSettings.Distance;
        currentOffset = FreeRoamSettings.Offset;
    }
    private void Update()
    {
        UpdateThirdPersonCamera();
    }
    public void UpdateThirdPersonCamera()
    {

        currentOffset = Vector3.MoveTowards(currentOffset, Camera_offset, OffsetSpeed * Time.deltaTime);
        currentDistance = Mathf.MoveTowards(currentDistance, Camera_distance, DistanceSpeed * Time.deltaTime);

        bool isZooming = Input.GetMouseButton(1);

        if (isZooming)
        {
            Camera.main.fieldOfView = Mathf.MoveTowards(Camera.main.fieldOfView, Camera_zoom, zoomSpeed * Time.deltaTime);
        }
        else
        {
            Camera.main.fieldOfView = Mathf.MoveTowards(Camera.main.fieldOfView, defaultZoom, zoomSpeed * Time.deltaTime);
        }

        Vector3 finalOffset = Vector3.zero;
        finalOffset += transform.right * currentOffset.x;
        finalOffset += transform.up * currentOffset.y;
        finalOffset += transform.forward * currentOffset.z;

        currentX += Input.GetAxis("Mouse X") * sensivity * Time.deltaTime;
        currentY -= Input.GetAxis("Mouse Y") * sensivity * Time.deltaTime;

        currentY = Mathf.Clamp(currentY, YMin, YMax);

        Vector3 Direction = new Vector3(0, 0, -currentDistance);
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        transform.position = lookAt.position + finalOffset + rotation * Direction;

        transform.LookAt(lookAt.position + finalOffset);
    }
}
