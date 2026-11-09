using UnityEngine;
using System.Collections;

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

    [Header("Dash Settings")]
    public KeyCode dash_Key = KeyCode.LeftShift;
    public float dashSpeed = 25f;                
    public float dashDuration = 0.2f;           
    public float dashCooldown = 1.0f;           
    private bool isDashing = false;
    private float dashCooldownTimer = 0f;
    private Vector3 dashDirection;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
        MovementHandler();
        LockTarget();
    }
    private void MovementHandler()
    {
        if (isDashing) return;
        Move();
        if (Input.GetKeyDown(jump_Key) && controller.isGrounded)
        {
            Jump();
        }
        if (Input.GetKeyDown(lock_Key))
        {
            is_LockTarget = !is_LockTarget;
        }

        if (Input.GetKeyDown(dash_Key) && dashCooldownTimer <= 0)
        {
            StartCoroutine(DashRoutine());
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

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        dashCooldownTimer = dashCooldown;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized; // Dash Direction

        if (inputDir.magnitude >= 0.1f)
        {
            Vector3 camF = mainCamera.transform.forward;
            Vector3 camR = mainCamera.transform.right;
            camF.y = 0f; camR.y = 0f;
            dashDirection = (camF * inputDir.z + camR * inputDir.x).normalized;
        }
        else // If not Move Then Dash Forward
        {
            dashDirection = transform.forward;
        }

        float startTime = Time.time;

        while (Time.time < startTime + dashDuration) // while Dashing
        {
            controller.Move(dashDirection * dashSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler);

            playerVelocity.y = gravity * 0.2f * Time.deltaTime;
            controller.Move(playerVelocity * Time.deltaTime);

            yield return null; 
        }

        isDashing = false;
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
