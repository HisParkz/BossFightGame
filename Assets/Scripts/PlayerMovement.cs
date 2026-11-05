using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Camera mainCamera;

    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float rotationSpeed = 15f;

    [Header("Jumpping")]
    public KeyCode jump_Key = KeyCode.Space;
    public float jumpForce = 3.5f;

    [Header("Gravity")]
    public float gravity = -9.81f; //In game Set as -50
    private Vector3 playerVelocity;


    [Header("Target")]
    public KeyCode lock_Key = KeyCode.Q;
    public Transform target;
    private bool is_LockTarget;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        MovementHandler();
        LockTarget();
    }
    private void MovementHandler()
    {
        Move();
        if (Input.GetKeyDown(jump_Key) && controller.isGrounded)
        {
            Jump();
        }
        if (Input.GetKeyDown(lock_Key))
        {
            is_LockTarget = !is_LockTarget;
        }
    }
    private void Move()
    {
        if (controller.isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDirection.magnitude >= 0.1f)
        {
            Vector3 camForward = mainCamera.transform.forward;
            Vector3 camRight = mainCamera.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = (camForward * inputDirection.z) + (camRight * inputDirection.x);

            if(!is_LockTarget)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler);
            }
            
            controller.Move(moveDirection * moveSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler);
        }

        playerVelocity.y += gravity * Time.deltaTime * TimeManager.Instance.time_Scaler;
        controller.Move(playerVelocity * Time.deltaTime * TimeManager.Instance.time_Scaler);
    }
    private void Jump()
    {
        playerVelocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
    }

    private void LockTarget()
    {
        if (!is_LockTarget || target == null) { return; }
        Vector3 targetDirection = target.position - transform.position;
        targetDirection.y = 0f;

        if (targetDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 15f * Time.deltaTime);
        }

    }
}
