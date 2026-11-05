using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public bool is_Follow;
    public float lerp_Speed = 0.5f;
    public List<Transform> target_List;

    void Update()
    {
        Follow();
    }
    private void Follow()
    {
        if (target_List[0] == null || !is_Follow) { return; }

        if(target_List.Count == 1)
        {
            Vector3 target_Position = new Vector3(target_List[0].position.x + 15, transform.position.y, target_List[0].position.z + -15);
            Vector3 current_Position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            transform.position = Vector3.Lerp(current_Position, target_Position, 0.5f * Time.deltaTime);
        }
        if (target_List.Count == 2)
        {
            Vector3 target_Position = new Vector3(target_List[0].position.x + 15, transform.position.y, target_List[0].position.z + -15);
            Vector3 current_Position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            Vector3 middle_Position = new Vector3(target_Position.x - current_Position.x, transform.position.y, target_Position.z - current_Position.z);
            transform.position = Vector3.Lerp(current_Position, middle_Position, 0.5f * Time.deltaTime);
        }
    }
}
