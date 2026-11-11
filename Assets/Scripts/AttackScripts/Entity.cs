using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class Entity : MonoBehaviour
{
    public FactionType faction;
    public float damage = 10f;

    private Vector3 direction = Vector3.zero;
    [SerializeField]private float moveSpeed = 10f;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if(rb != null)
        {
            rb.AddForce(direction * moveSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler, ForceMode.Acceleration);
            Debug.Log(rb.linearVelocity);
        }
        
    }

    public void SetDirection(Transform target)
    {
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;


        Vector3 newDirection = (target.position - transform.position).normalized;
        newDirection.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(newDirection);
        transform.rotation = targetRotation;

        rb.AddForce(newDirection * moveSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler, ForceMode.Impulse);
    }
}
