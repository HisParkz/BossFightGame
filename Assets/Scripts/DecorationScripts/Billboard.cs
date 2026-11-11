using UnityEngine;
public class Billboard : MonoBehaviour
{
    private Camera mainCamera;
    [SerializeField] private bool lockYAxis = false;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCamera == null) return;

        if (lockYAxis)
        {
            Vector3 targetPosition = new Vector3(mainCamera.transform.position.x, transform.position.y, mainCamera.transform.position.z);
            transform.LookAt(targetPosition);
        }
        else
        {
            transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,mainCamera.transform.rotation * Vector3.up);
        }
    }
}