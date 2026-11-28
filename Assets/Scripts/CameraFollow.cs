using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{

    [Header("Follow Settings")]
    public bool is_Follow = true;
    [Tooltip("Speed at which the camera moves toward the target position.")]
    public float lerp_Speed = 5f;
    [Tooltip("Base offset relative to the target center point.")]
    public Vector3 offset = new Vector3(0f, 15f, -15f);

    [Header("Zoom Settings")]
    [Tooltip("Minimum camera distance/size when targets are close.")]
    public float min_Zoom = 5f;
    [Tooltip("Maximum camera distance/size when targets move apart.")]
    public float max_Zoom = 15f;
    [Tooltip("Sensitivity divisor to map distance to zoom level.")]
    public float zoom_Limiter = 25f;

    [Header("Targets")]
    public List<Transform> target_List;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    private void LateUpdate()
    {
        FollowAndZoom();
    }

    private void FollowAndZoom()
    {
        // Safety check: skip logic if follow is disabled or list is empty/null
        if (!is_Follow || target_List == null || target_List.Count == 0 || target_List[0] == null)
        {
            return;
        }

        // 1. Calculate the center position between targets
        Vector3 centerPosition = GetCenterPoint();
        Vector3 targetPosition = centerPosition + offset;

        // 2. Adjust camera zoom based on distance between targets
        if (target_List.Count >= 2 && target_List[1] != null)
        {
            float targetDistance = GetGreatestDistance();

            if (cam.orthographic)
            {
                // Handle orthographic camera zoom by adjusting orthographicSize
                float newSize = Mathf.Lerp(min_Zoom, max_Zoom, targetDistance / zoom_Limiter);
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, newSize, lerp_Speed * Time.deltaTime);
            }
            else
            {
                // Handle perspective camera zoom by pulling back along the forward axis
                float zoomOffset = Mathf.Lerp(min_Zoom, max_Zoom, targetDistance / zoom_Limiter);
                targetPosition -= transform.forward * zoomOffset;
            }
        }

        // 3. Smoothly move the camera to the target position
        transform.position = Vector3.Lerp(transform.position, targetPosition, lerp_Speed * Time.deltaTime);
    }

    /// <summary>
    /// Calculates the midpoint encompassing all active targets.
    /// </summary>
    private Vector3 GetCenterPoint()
    {
        if (target_List.Count == 1 || target_List[1] == null)
        {
            return target_List[0].position;
        }

        var bounds = new Bounds(target_List[0].position, Vector3.zero);
        for (int i = 0; i < target_List.Count; i++)
        {
            if (target_List[i] != null)
            {
                bounds.Encapsulate(target_List[i].position);
            }
        }

        return bounds.center;
    }

    /// <summary>
    /// Calculates the maximum distance spanning across targets.
    /// </summary>
    private float GetGreatestDistance()
    {
        var bounds = new Bounds(target_List[0].position, Vector3.zero);
        for (int i = 0; i < target_List.Count; i++)
        {
            if (target_List[i] != null)
            {
                bounds.Encapsulate(target_List[i].position);
            }
        }

        // Return the largest dimension of the bounding box
        return Mathf.Max(bounds.size.x, bounds.size.z);
    }
}